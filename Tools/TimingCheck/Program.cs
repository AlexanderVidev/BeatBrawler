using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

static void Require(bool condition, string failure)
{
    if (!condition) throw new InvalidOperationException(failure);
}

static bool Near(double actual, double expected) => Math.Abs(actual - expected) < 0.00001;

static void CheckMetadata()
{
    static SongData Valid() => new SongData
    {
        schema_version = 1, duration_seconds = 2,
        energy_curve = new List<float> { 0, 1 },
        sections = new List<SongSection>
        {
            new SongSection { start = 0, end = 1, label = "low_energy" },
            new SongSection { start = 1, end = 2, label = "high_energy" }
        }
    };

    Require(Valid().HasValidMetadata(2), "Rejected valid metadata.");
    Require(new SongData().HasValidMetadata(2), "Legacy maps must still load.");
    foreach (double duration in new[] { double.NaN, double.PositiveInfinity, 0, -1 })
    {
        Require(!Valid().HasValidMetadata(duration), $"Accepted invalid clip duration {duration}.");
        Require(!new SongData().HasValidMetadata(duration), "Legacy map accepted an invalid clip.");
    }

    static void Reject(string reason, Action<SongData> corrupt)
    {
        var song = Valid();
        corrupt(song);
        Require(!song.HasValidMetadata(2), "Accepted " + reason);
    }
    Reject("unknown schema", s => s.schema_version = 2);
    Reject("missing energy", s => s.energy_curve = null);
    Reject("NaN energy", s => s.energy_curve[0] = float.NaN);
    Reject("out-of-range energy", s => s.energy_curve[1] = 1.01f);
    Reject("missing sections", s => s.sections.Clear());
    Reject("null section", s => s.sections[1] = null);
    Reject("section gap", s => s.sections[1].start = 1.1f);
    Reject("section overlap", s => s.sections[1].start = .9f);
    Reject("incomplete coverage", s => s.sections[1].end = 1.9f);
    Reject("unknown label", s => s.sections[0].label = "unknown");
}

static void CheckClockContract()
{
    foreach (var invalid in new[] { Array.Empty<float>(), new[] { -1f }, new[] { 0.5f, 0.5f },
        new[] { 0.75f, 0.5f }, new[] { float.NaN }, new[] { float.PositiveInfinity }, new[] { 2f } })
        Require(!BeatSchedule.Validate(invalid, 120, 2, out _), "Accepted invalid timestamps.");

    Require(!BeatSchedule.Validate(new[] { 0f }, float.NaN, 2, out _), "Accepted invalid BPM.");
    Require(!BeatSchedule.Validate(new[] { 0f }, 120, 0, out _), "Accepted invalid duration.");

    var oneBeat = new BeatSchedule(new[] { 0f }, 120, 10, 0);
    Require(oneBeat.TryDispatch(10, out var first) && Near(first.IntervalSeconds, 0.5), "Single-beat interval.");

    var schedule = new BeatSchedule(new[] { 0.25f, 0.75f, 1f, 1.75f }, 120, 10, -0.125);
    Require(!schedule.TryGetInputBeat(9.5, 0.25f, out _), "Accepted input too early.");
    Require(schedule.TryGetInputBeat(10, 0.25f, out int index) && index == 0, "Missed early input.");
    Require(!schedule.TryGetInputBeat(10.125, 0.25f, out _), "Accepted late input.");
    Require(!schedule.TryDispatch(10, out _), "Dispatched before the calibrated time.");
    Require(schedule.TryDispatch(10.125, out var beat) && beat.Index == 0 &&
        Near(beat.PlannedDspTime, 10.125) && Near(beat.IntervalSeconds, 0.5), "Calibrated dispatch.");
    Require(!schedule.TryDispatch(10.125, out _), "Duplicated a frame.");
    Require(schedule.TryDispatch(11, out beat) && beat.Index == 2 && beat.SkippedBeats == 1 &&
        Near(beat.PlannedDspTime, 10.875) && Near(beat.IntervalSeconds, 0.75),
        "Hitch should dispatch the newest due beat and report the skip.");
    schedule.DelayBy(3);
    Require(!schedule.TryDispatch(11.625, out _), "Dispatched using the pre-pause deadline.");
    Require(schedule.TryDispatch(14.625, out beat) && beat.Index == 3 && Near(beat.IntervalSeconds, 0.75),
        "Pause should shift the remaining deadlines and preserve the beat index.");
    Require(!schedule.TryDispatch(20, out _), "Dispatched after the map ended.");
}

static void CheckSingleHitch(IReadOnlyList<float> beats, float bpm)
{
    const double start = 10;
    var schedule = new BeatSchedule(beats, bpm, start, 0);
    Require(schedule.TryDispatch(start + beats[0] + 0.001, out var first) && first.Index == 0,
        "First track beat missing before the hitch.");
    Require(!schedule.TryDispatch(start + beats[1] - 0.001, out _), "Track dispatched a beat early.");
    Require(schedule.TryDispatch(start + beats[2] + 0.001, out var afterHitch) &&
        afterHitch.Index == 2 && afterHitch.SkippedBeats == 1,
        "The scheduled hitch must coalesce exactly the first missed beat into the newest due beat.");
    for (int index = 3; index < beats.Count; index++)
        Require(schedule.TryDispatch(start + beats[index] + 0.001, out var next) &&
            next.Index == index && next.SkippedBeats == 0, "The track did not recover after the hitch.");
}

static object RunTiming(string name, float[] beats, float bpm, int fps, bool hitch)
{
    const double start = 51.007;
    var schedule = new BeatSchedule(beats, bpm, start, 0);
    var seen = new HashSet<int>();
    var errors = new List<double>();
    int skipped = 0;
    double? previousError = null;
    double? firstError = null;
    int frameCount = (int)Math.Ceiling((beats[^1] + 1) * fps);
    for (int frame = 0; frame <= frameCount; frame++)
    {
        double elapsed = (double)frame / fps;
        if (hitch && elapsed >= 3 && elapsed < 5.1) continue;
        double now = 51 + elapsed;
        if (!schedule.TryDispatch(now, out var beat)) continue;
        Require(seen.Add(beat.Index), "Duplicate dispatch.");
        Require(Near(beat.PlannedDspTime, start + beats[beat.Index]), "Planned time drifted.");
        double error = (beat.DispatchedDspTime - beat.PlannedDspTime) * 1000;
        Require(error >= 0, "Beat dispatched early.");
        if (!hitch) Require(error <= 1000d / fps + 0.001, "Exceeded a simulated frame of dispatch delay.");
        errors.Add(error);
        firstError ??= error;
        previousError = error;
        skipped += beat.SkippedBeats;
    }

    Require(seen.Count + skipped == beats.Length, "Missing beat without a skip count.");
    if (hitch) Require(skipped > 0, "The hitch fixture did not skip beats.");
    else Require(skipped == 0, "Unexpected skip during uniform frames.");
    errors.Sort();
    return new
    {
        fixture = name, fps, hitch, scheduled = beats.Length, dispatched = seen.Count, skipped,
        duplicate = 0, p95_ms = Math.Round(errors[(int)Math.Ceiling(errors.Count * 0.95) - 1], 3),
        max_ms = Math.Round(errors[^1], 3), end_minus_start_ms = Math.Round(previousError.Value - firstError.Value, 3)
    };
}

CheckMetadata();
CheckClockContract();
var results = new List<object>();
foreach (int bpm in new[] { 96, 120, 150 })
{
    var beats = Enumerable.Range(0, 360).Select(i => 0.125f + i * 60f / bpm).ToArray();
    foreach (int fps in new[] { 30, 60, 120 })
        results.Add(RunTiming($"{bpm} BPM grid", beats, bpm, fps, false));
}

float[] variable = { 0.12f, 0.65f, 1.14f, 1.71f, 2.15f, 2.91f, 3.31f, 3.89f, 4.27f, 4.79f, 5.33f, 6.12f };
results.Add(RunTiming("variable intervals", variable, 120, 60, true));
foreach (string path in args)
{
    using var map = JsonDocument.Parse(File.ReadAllText(path));
    var root = map.RootElement;
    double duration = root.GetProperty("duration_seconds").GetDouble();
    var song = root.Deserialize<SongData>(new JsonSerializerOptions { IncludeFields = true });
    Require(song.HasValidMetadata(duration), $"Invalid metadata in {path}.");
    Require(!song.HasValidMetadata(duration + 1), $"Accepted mismatched duration in {path}.");
    var beats = song.beats.ToArray();
    Require(BeatSchedule.Validate(beats, song.bpm, duration, out var error), error);
    if (beats.Length >= 3 && beats.Zip(beats.Skip(1), (first, second) => second - first).All(gap => gap > 0.002f))
        CheckSingleHitch(beats, song.bpm);
    results.Add(RunTiming(Path.GetFileNameWithoutExtension(path), beats, song.bpm, 60, false));
}
Console.WriteLine(JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true }));

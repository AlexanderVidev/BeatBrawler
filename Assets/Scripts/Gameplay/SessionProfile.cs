#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using System.Globalization;
using System.IO;
using UnityEngine;
using Unity.Profiling;

// Opt in with -bbProfile. Buffer samples until exit to avoid disk I/O during play.
internal sealed class SessionProfile : MonoBehaviour
{
    struct Frame
    {
        internal float ms;
        internal int round;
        internal long allocated;
    }

    readonly Frame[] frames = new Frame[180000];
    readonly BeatDispatch[] beats = new BeatDispatch[12000];
    int count, round, beatCount, duplicates;
    AudioSync previousClock;
    int lastIndex = -1;
    bool wasPlaying;
    ProfilerRecorder allocations;
    System.Diagnostics.Process process;
    double startCpu, startTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        if (Array.IndexOf(Environment.GetCommandLineArgs(), "-bbProfile") < 0) return;
        var host = new GameObject("Private session profile");
        DontDestroyOnLoad(host);
        host.AddComponent<SessionProfile>();
    }

    void Start()
    {
        process = System.Diagnostics.Process.GetCurrentProcess();
        startCpu = process.TotalProcessorTime.TotalSeconds;
        startTime = Time.realtimeSinceStartupAsDouble;
        AudioSync.OnDecisionBeat += CaptureBeat;
        allocations = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
    }

    void CaptureBeat()
    {
        var clock = AudioSync.Instance;
        if (!clock || !clock.CurrentBeat.HasValue || beatCount >= beats.Length) return;
        var beat = clock.CurrentBeat.Value;
        if (clock == previousClock && beat.Index == lastIndex) duplicates++;
        previousClock = clock;
        lastIndex = beat.Index;
        beats[beatCount++] = beat;
    }

    void LateUpdate()
    {
        var clock = AudioSync.Instance;
        bool playing = clock && clock.IsPlaying;
        if (playing && !wasPlaying) round++;
        if (!playing || clock.CurrentBeatIndex < 0) lastIndex = -1;
        wasPlaying = playing;
        if (!playing || clock.IsPaused || count >= frames.Length) return;
        frames[count++] = new Frame {
            ms = Time.unscaledDeltaTime * 1000f, round = round,
            allocated = allocations.Valid && allocations.Count > 0 ? allocations.LastValue : -1
        };
    }

    void OnDestroy()
    {
        AudioSync.OnDecisionBeat -= CaptureBeat;
        allocations.Dispose();
        if (process == null) return;
        using (process)
        {
            process.Refresh();
            var duration = Time.realtimeSinceStartupAsDouble - startTime;
            var cpu = process.TotalProcessorTime.TotalSeconds - startCpu;
            var path = Path.Combine(Application.persistentDataPath,
                "profile-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff") + ".csv");
            var culture = CultureInfo.InvariantCulture;
            using (var file = new StreamWriter(path))
            {
                file.WriteLine(string.Format(culture,
                    "# resolution={0}x{1} seconds={2:F3} cpuSeconds={3:F3} peakWorkingSetBytes={4} bufferFull={5}",
                    Screen.width, Screen.height, duration, cpu, process.PeakWorkingSet64, count == frames.Length));
                file.WriteLine("round,frame_ms,gc_bytes");
                for (int i = 0; i < count; i++)
                    file.WriteLine(string.Format(culture, "{0},{1:F4},{2}",
                        frames[i].round, frames[i].ms, frames[i].allocated));
            }
            using (var file = new StreamWriter(Path.ChangeExtension(path, "beats.csv")))
            {
                file.WriteLine("# duplicates=" + duplicates + " bufferFull=" + (beatCount == beats.Length));
                file.WriteLine("index,skipped,delay_ms");
                for (int i = 0; i < beatCount; i++)
                {
                    var beat = beats[i];
                    file.WriteLine(string.Format(culture, "{0},{1},{2:F4}", beat.Index, beat.SkippedBeats,
                        (beat.DispatchedDspTime - beat.PlannedDspTime) * 1000));
                }
            }
            Debug.Log("Session profile saved to " + path);
        }
    }
}
#endif

using System;
using System.Collections.Generic;

public readonly struct BeatDispatch
{
    public int Index { get; }
    public double PlannedDspTime { get; }
    public double DispatchedDspTime { get; }
    public float IntervalSeconds { get; }
    public int SkippedBeats { get; }

    internal BeatDispatch(int index, double planned, double dispatched, float interval, int skipped)
    {
        Index = index;
        PlannedDspTime = planned;
        DispatchedDspTime = dispatched;
        IntervalSeconds = interval;
        SkippedBeats = skipped;
    }
}

internal sealed class BeatSchedule
{
    private readonly IReadOnlyList<float> beats;
    private readonly float singleBeatInterval;
    private readonly double offset;
    private double startDsp;
    private int nextIndex;
    private readonly double loopDuration;
    private readonly int firstSourceBeat;
    private bool HasNext => loopDuration > 0 || nextIndex < beats.Count;

    public BeatSchedule(IReadOnlyList<float> beats, float bpm, double startDsp, double offset, double loopDuration = 0, int firstSourceBeat = 0)
    {
        this.beats = beats;
        this.startDsp = startDsp;
        this.offset = offset;
        this.loopDuration = loopDuration;
        this.firstSourceBeat = firstSourceBeat;
        singleBeatInterval = 60f / bpm;
    }

    internal double UntilNext(double dsp) => HasNext ?
        PlannedDspTime(nextIndex)-dsp : double.PositiveInfinity;
    public float InitialInterval => IntervalAt(0);
    public float NextBeatTime => HasNext ? beats[nextIndex % beats.Count] : 0f;
    internal int SourceIndex(int index) => index < 0 ? -1 : loopDuration>0 ? firstSourceBeat + index % beats.Count : index;

    public static bool Validate(IReadOnlyList<float> beats, float bpm, double duration, out string error)
    {
        if (!(duration > 0) || double.IsInfinity(duration))
        {
            error = "Track duration must be finite and positive.";
            return false;
        }
        if (!(bpm > 0) || float.IsInfinity(bpm) || float.IsInfinity(60f / bpm))
        {
            error = "Beat map BPM must have a finite, positive beat interval.";
            return false;
        }
        if (beats == null || beats.Count == 0)
        {
            error = "Selected song has no beats.";
            return false;
        }
        for (int i = 0; i < beats.Count; i++)
        {
            if (!(beats[i] >= 0 && beats[i] < duration) || (i > 0 && beats[i] <= beats[i - 1]))
            {
                error = "Beat timestamps must be finite, strictly increasing, and within the audio duration.";
                return false;
            }
        }
        error = null;
        return true;
    }

    public void DelayBy(double seconds) => startDsp += seconds;

    public bool TryGetInputBeat(double dspTime, float leadSeconds, out int beatIndex)
    {
        beatIndex = nextIndex;
        if (!HasNext) return false;
        double leadTime = PlannedDspTime(nextIndex) - dspTime;
        return leadTime > 0 && leadTime <= leadSeconds;
    }

    public bool TryDispatch(double dspTime, out BeatDispatch beat)
    {
        beat = default;
        if (!HasNext || dspTime < PlannedDspTime(nextIndex)) return false;

        int index = nextIndex;
        // Jump over complete cycles after a long hitch, then find only the latest due beat.
        if (loopDuration > 0)
        {
            int cycle = (int)Math.Max(0, Math.Floor((dspTime - PlannedDspTime(index))/loopDuration));
            index += cycle * beats.Count;
        }
        while ((loopDuration > 0 || index + 1 < beats.Count) && dspTime >= PlannedDspTime(index + 1))
            index++;

        beat = new BeatDispatch(index, PlannedDspTime(index), dspTime, IntervalAt(index), index - nextIndex);
        nextIndex = index + 1;
        return true;
    }

    private double PlannedDspTime(int index) => startDsp + offset + beats[index % beats.Count] +
        (loopDuration > 0 ? (index / beats.Count) * loopDuration : 0);

    private float IntervalAt(int index)
    {
        if (loopDuration > 0) return (float)(PlannedDspTime(index+1)-PlannedDspTime(index));
        if (index + 1 < beats.Count) return beats[index + 1] - beats[index];
        return index > 0 ? beats[index] - beats[index - 1] : singleBeatInterval;
    }
}

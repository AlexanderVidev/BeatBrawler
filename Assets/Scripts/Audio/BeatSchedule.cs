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

    public BeatSchedule(IReadOnlyList<float> beats, float bpm, double startDsp, double offset)
    {
        this.beats = beats;
        this.startDsp = startDsp;
        this.offset = offset;
        singleBeatInterval = 60f / bpm;
    }

    internal double UntilNext(double dsp) => nextIndex < beats.Count ?
        PlannedDspTime(nextIndex)-dsp : double.PositiveInfinity;
    public float InitialInterval => IntervalAt(0);
    public float NextBeatTime => nextIndex < beats.Count ? beats[nextIndex] : 0f;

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
        if (nextIndex == beats.Count) return false;
        double leadTime = PlannedDspTime(nextIndex) - dspTime;
        return leadTime > 0 && leadTime <= leadSeconds;
    }

    public bool TryDispatch(double dspTime, out BeatDispatch beat)
    {
        beat = default;
        if (nextIndex == beats.Count || dspTime < PlannedDspTime(nextIndex)) return false;

        int index = nextIndex;
        while (index + 1 < beats.Count && dspTime >= PlannedDspTime(index + 1))
            index++;

        beat = new BeatDispatch(index, PlannedDspTime(index), dspTime, IntervalAt(index), index - nextIndex);
        nextIndex = index + 1;
        return true;
    }

    private double PlannedDspTime(int index) => startDsp + offset + beats[index];

    private float IntervalAt(int index)
    {
        if (index + 1 < beats.Count) return beats[index + 1] - beats[index];
        return index > 0 ? beats[index] - beats[index - 1] : singleBeatInterval;
    }
}

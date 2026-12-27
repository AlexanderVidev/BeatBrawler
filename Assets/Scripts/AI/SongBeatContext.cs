using System;

internal sealed class SongBeatContext
{
    private readonly SongData song;
    private readonly float minimum;
    private readonly float maximum;
    private readonly float duration;

    internal SongBeatContext(SongData song)
    {
        this.song = song;
        if (song == null) return;
        duration = song.schema_version == 1 ? song.duration_seconds :
            song.sections?.Count > 0 ? song.sections[song.sections.Count - 1].end :
            song.beats?.Count > 0 ? song.beats[song.beats.Count - 1] : 0f;

        if (song.energy_curve?.Count > 0)
        {
            minimum = maximum = song.energy_curve[0];
            foreach (float value in song.energy_curve)
            {
                minimum = Math.Min(minimum, value);
                maximum = Math.Max(maximum, value);
            }
        }
    }

    internal (double energy, double sectionBias) At(int beat)
    {
        if (song?.beats == null || beat < 0 || beat >= song.beats.Count) return (0.5, 0);
        float time = song.beats[beat];
        double energy = 0.5;
        var curve = song.energy_curve;
        if (duration > 0 && curve?.Count > 0 && maximum > minimum)
        {
            int span = song.schema_version == 1 ? curve.Count - 1 : curve.Count;
            int index = Math.Clamp((int)Math.Round(time / duration * span), 0, curve.Count - 1);
            energy = Math.Clamp((curve[index] - minimum) / (maximum - minimum), 0, 1);
        }

        if (song.sections != null)
        {
            foreach (var section in song.sections)
            {
                if (section == null || time < section.start || time >= section.end) continue;
                string label = section.label?.ToLowerInvariant() ?? "";
                if (label == "high_energy" || label.Contains("chorus")) return (energy, 0.10);
                if (label == "low_energy" || label.Contains("break")) return (energy, -0.10);
                break;
            }
        }
        return (energy, 0);
    }
}

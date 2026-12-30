using System;
using System.Collections.Generic;

// A data structure for the "sections" array in your JSON.
[Serializable]
public class SongSection
{
    public float start;
    public float end;
    public string label;
}

// This class now matches the full structure of your MusicAnalysis.json file.
[Serializable]
public class SongData
{
    public int schema_version;
    public float duration_seconds;
    public float bpm;
    public List<float> beats;
    public List<float> energy_curve;
    public List<SongSection> sections;

    public bool HasValidMetadata(double clipDuration)
    {
        if (!(clipDuration > 0) || double.IsInfinity(clipDuration)) return false;
        // Historical maps predate version and duration fields.
        if (schema_version == 0) return true;
        if (schema_version != 1 || !(duration_seconds > 0) ||
            Math.Abs(clipDuration - duration_seconds) > 0.10 ||
            energy_curve == null || energy_curve.Count == 0 || sections == null || sections.Count == 0)
            return false;

        foreach (float energy in energy_curve)
        {
            if (!(energy >= 0 && energy <= 1)) return false;
        }

        float cursor = 0;
        foreach (var section in sections)
        {
            if (section == null || section.start != cursor || !(section.end > cursor) ||
                (section.label != "low_energy" && section.label != "mid_energy" && section.label != "high_energy"))
                return false;
            cursor = section.end;
        }
        return cursor == duration_seconds;
    }
}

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
    public float bpm;
    public List<float> beats;
    public List<float> energy_curve;
    public List<SongSection> sections;
}

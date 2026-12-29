using UnityEngine;
using System;

[Serializable]
public class SongChoice
{
    public string songName;
    [NonSerialized] public float playbackGain=1f;
    // Optional full-track loop region: source beat indices, end exclusive.
    [NonSerialized] public int loopFirstBeat=-1, loopEndBeat=-1;
    public AudioClip audioClip;
    public TextAsset beatMapJson;
}

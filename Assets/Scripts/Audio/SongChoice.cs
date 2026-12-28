using UnityEngine;
using System;

[Serializable]
public class SongChoice
{
    public string songName;
    [NonSerialized] public float playbackGain=1f;
    public AudioClip audioClip;
    public TextAsset beatMapJson;
}

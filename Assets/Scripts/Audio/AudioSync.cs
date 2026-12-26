using UnityEngine;
using System;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class AudioSync : MonoBehaviour
{
    public static AudioSync Instance { get; private set; }

    [Header("Playback")]
    public float startDelay = 2.0f;
    public float globalOffset = 0.0f;

    // The AI sees completed player history, never the action committed on this beat.
    public static event Action OnDecisionBeat;
    public static event Action OnBeat;
    public static event Action OnSongEnded;

    public float BeatInterval { get; private set; }
    public float NextBeatTime { get; private set; }
    public int CurrentBeatIndex { get; private set; } = -1;
    public SongData CurrentSongData { get; private set; }
    public bool IsPlaying { get; private set; }

    private AudioSource audioSource;

    void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public bool StartSongPlayback()
    {
        StopSongPlayback();
        var song = GameManager.selectedSong;
        if (song == null || song.beatMapJson == null || song.audioClip == null)
        {
            Debug.LogError("Select a song with audio and beat data.");
            return false;
        }

        try { CurrentSongData = JsonUtility.FromJson<SongData>(song.beatMapJson.text); }
        catch (Exception ex) { Debug.LogError("Invalid beat map: " + ex.Message); return false; }
        var beats = CurrentSongData?.beats;
        if (beats == null || beats.Count == 0)
        {
            Debug.LogError("Selected song has no beats.");
            return false;
        }
        for (int i = 0; i < beats.Count; i++)
        {
            if (float.IsNaN(beats[i]) || float.IsInfinity(beats[i]) || beats[i] < 0 ||
                (i > 0 && beats[i] <= beats[i - 1]))
            {
                Debug.LogError("Beat timestamps must be finite, nonnegative and strictly increasing.");
                return false;
            }
        }
        audioSource.clip = song.audioClip;
        audioSource.loop = false;
        double startDsp = AudioSettings.dspTime + Mathf.Max(0.05f, startDelay + globalOffset);
        audioSource.PlayScheduled(startDsp);
        IsPlaying = true;
        NextBeatTime = beats[0];
        BeatInterval = beats.Count > 1 ? beats[1] - beats[0] : 60f / Mathf.Max(1f, CurrentSongData.bpm);
        StartCoroutine(BeatCoroutine(startDsp));
        return true;
    }

    public void StopSongPlayback()
    {
        StopAllCoroutines();
        if (audioSource != null) audioSource.Stop();
        IsPlaying = false;
        CurrentBeatIndex = -1;
        NextBeatTime = 0;
        BeatInterval = 0;
        CurrentSongData = null;
    }

    private IEnumerator BeatCoroutine(double startDsp)
    {
        var beats = CurrentSongData.beats;
        int index = 0;
        // DSP-relative clock. If a frame misses several beats, commit only the latest
        // due beat rather than spawning multiple attacks in a burst.
        while (IsPlaying)
        {
            double elapsed = AudioSettings.dspTime - startDsp;
            if (elapsed >= audioSource.clip.length)
            {
                StopSongPlayback();
                OnSongEnded?.Invoke();
                yield break;
            }

            if (index < beats.Count && elapsed >= beats[index])
            {
                while (index + 1 < beats.Count && elapsed >= beats[index + 1]) index++;
                CurrentBeatIndex = index;
                BeatInterval = index + 1 < beats.Count ? beats[index + 1] - beats[index] :
                    (index > 0 ? beats[index] - beats[index - 1] : BeatInterval);
                NextBeatTime = index + 1 < beats.Count ? beats[index + 1] : beats[index] + BeatInterval;
                OnDecisionBeat?.Invoke();
                if (IsPlaying) OnBeat?.Invoke();
                index++;
            }
            yield return null;
        }
    }
}

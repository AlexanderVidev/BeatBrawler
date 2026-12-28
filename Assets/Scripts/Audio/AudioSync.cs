using UnityEngine;
using System;

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(AudioSource))]
public class AudioSync : MonoBehaviour
{
    public static AudioSync Instance { get; private set; }

    [Header("Playback")]
    public float startDelay = 2.0f;
    [Tooltip("Shift gameplay beats relative to the sound. Positive values make beats later.")]
    public float globalOffset = 0.0f;

    // The AI sees completed player history, before the player commits on this beat.
    public static event Action OnDecisionBeat;
    public static event Action OnBeat;
    public static event Action OnSongEnded;

    public float BeatInterval { get; private set; }
    public float NextBeatTime => schedule?.NextBeatTime ?? 0f;
    public BeatDispatch? CurrentBeat { get; private set; }
    public int CurrentBeatIndex => CurrentBeat?.Index ?? -1;
    public SongData CurrentSongData { get; private set; }
    public bool IsPlaying => schedule != null;
    internal double SecondsToBeat => schedule?.UntilNext(IsPaused ? pausedAt : AudioSettings.dspTime)
        ?? double.PositiveInfinity;
    public bool IsPaused { get; private set; }

    private AudioSource audioSource;
    private float initialVolume, trackGain=1f;
    private BeatSchedule schedule;
    private double startDsp;
    private double roundDuration;
    // A hitbox spawned on the final beat needs time for its physics contact.
    private const double FinalBeatGrace = 0.15;
    private double pausedAt;
    private bool pausedBeforeAudio;

    void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
        initialVolume = audioSource.volume;
    }

    void OnDisable() => StopSongPlayback();

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public bool StartSongPlayback()
    {
        StopSongPlayback();
        var song = GameManager.selectedSong;
        if (!isActiveAndEnabled || song == null || song.beatMapJson == null || song.audioClip == null)
        {
            Debug.LogError("Enable audio and select a song with audio and beat data.");
            return false;
        }

        SongData songData;
        try { songData = JsonUtility.FromJson<SongData>(song.beatMapJson.text); }
        catch (ArgumentException ex) { Debug.LogError("Invalid beat map: " + ex.Message); return false; }

        var clip = song.audioClip;
        double duration = (double)clip.samples / clip.frequency;
        if (songData == null)
        {
            Debug.LogError("Selected song has no beat map.");
            return false;
        }
        if (!songData.HasValidMetadata(duration) ||
            float.IsNaN(startDelay) || float.IsInfinity(startDelay) ||
            float.IsNaN(globalOffset) || float.IsInfinity(globalOffset))
        {
            Debug.LogError("Unsupported beat-map metadata, mismatched clip duration, or invalid playback settings.");
            return false;
        }
        if (!BeatSchedule.Validate(songData.beats, songData.bpm, duration, out string error))
        {
            Debug.LogError(error);
            return false;
        }

        trackGain=song.playbackGain>0 ? song.playbackGain : 1f;
        audioSource.volume = initialVolume * PresentationSettings.Music * trackGain;
        audioSource.clip = clip;
        audioSource.loop = false;
        audioSource.pitch = 1f;
        // Keep the final calibrated beat inside the audio and give the first one scheduling lead time.
        double finalBeat = songData.beats[songData.beats.Count - 1];
        double offset = Math.Min(globalOffset, Math.Max(0, duration - finalBeat - 0.001));
        roundDuration = Math.Max(duration, finalBeat + offset + FinalBeatGrace);
        double preroll = Math.Max(0, -(offset + songData.beats[0]));
        startDsp = AudioSettings.dspTime + Math.Max(0.05, startDelay) + preroll;
        schedule = new BeatSchedule(songData.beats, songData.bpm, startDsp, offset);
        CurrentSongData = songData;
        BeatInterval = schedule.InitialInterval;
        audioSource.PlayScheduled(startDsp);
        return true;
    }

    public void StopSongPlayback()
    {
        if (audioSource != null) audioSource.Stop();
        schedule = null;
        IsPaused = false;
        CurrentBeat = null;
        BeatInterval = 0;
        CurrentSongData = null;
    }

    internal bool TryGetInputBeat(float leadSeconds, out int beatIndex)
    {
        beatIndex = -1;
        return schedule != null && !IsPaused &&
            schedule.TryGetInputBeat(AudioSettings.dspTime, leadSeconds, out beatIndex);
    }

    internal bool PauseSongPlayback()
    {
        if (!IsPlaying || IsPaused) return false;
        pausedAt = AudioSettings.dspTime;
        pausedBeforeAudio = pausedAt < startDsp;
        if (pausedBeforeAudio) audioSource.Stop();
        else audioSource.Pause();
        IsPaused = true;
        return true;
    }

    internal void ResumeSongPlayback()
    {
        if (!IsPaused) return;
        double now = AudioSettings.dspTime;
        double delay = now - pausedAt;
        if (pausedBeforeAudio)
            delay += Math.Max(0, 0.05 - (startDsp - pausedAt));
        startDsp += delay;
        schedule.DelayBy(delay);

        if (pausedBeforeAudio) audioSource.PlayScheduled(startDsp);
        else audioSource.UnPause();
        IsPaused = false;
    }

    void Update()
    {
        audioSource.volume = initialVolume * PresentationSettings.Music * trackGain;
        var currentSchedule = schedule;
        if (currentSchedule == null || IsPaused) return;
        double now = AudioSettings.dspTime;
        if (now >= startDsp + roundDuration)
        {
            StopSongPlayback();
            OnSongEnded?.Invoke();
            return;
        }

        // A hitch dispatches only the last due beat, so no burst of gameplay actions can occur.
        if (!currentSchedule.TryDispatch(now, out var beat)) return;
        CurrentBeat = beat;
        BeatInterval = beat.IntervalSeconds;
        OnDecisionBeat?.Invoke();
        if (schedule == currentSchedule && !IsPaused) OnBeat?.Invoke();
    }
}

using UnityEngine;
using System;
using System.Collections.Generic;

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
    internal int SongBeatIndexFor(int matchBeat) => schedule?.SourceIndex(matchBeat) ?? matchBeat;
    internal double LoopDuration { get; private set; }
    internal int LoopBeatCount { get; private set; }

    private AudioSource audioSource;
    private float initialVolume, trackGain=1f;
    private BeatSchedule schedule;
    private double startDsp;
    private double roundDuration;
    // A hitbox spawned on the final beat needs time for its physics contact.
    private const double FinalBeatGrace = 0.15;
    private double pausedAt;
    private bool pausedBeforeAudio;
    private AudioClip loopClip, loopSource;
    private int cachedFirst, cachedEnd;
    private float[] loopBeats;

    void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
        initialVolume = audioSource.volume;
    }

    void OnDisable() => StopSongPlayback();

    void OnDestroy()
    {
        if (loopClip) Destroy(loopClip);
        if (Instance == this) Instance = null;
    }

    public bool StartSongPlayback(bool repeat = false)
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

        IReadOnlyList<float> beats = songData.beats;
        int firstSourceBeat=0;
        if(repeat && song.loopFirstBeat>=0)
        {
            if(!PrepareLoop(song,songData)) { Debug.LogError("Unable to prepare authored music loop."); return false; }
            clip=loopClip;
            beats=loopBeats;
            firstSourceBeat=song.loopFirstBeat;
            duration=(double)clip.samples/clip.frequency;
        }
        trackGain=song.playbackGain>0 ? song.playbackGain : 1f;
        audioSource.volume = initialVolume * PresentationSettings.Music * trackGain;
        audioSource.clip = clip;
        audioSource.loop = repeat;
        audioSource.pitch = 1f;
        // Keep the final calibrated beat inside the audio and give the first one scheduling lead time.
        double finalBeat = beats[beats.Count - 1];
        double offset = Math.Min(globalOffset, Math.Max(0, duration - finalBeat - 0.001));
        roundDuration = Math.Max(duration, finalBeat + offset + FinalBeatGrace);
        double preroll = Math.Max(0, -(offset + beats[0]));
        startDsp = AudioSettings.dspTime + Math.Max(0.05, startDelay) + preroll;
        LoopDuration=repeat?duration:0;
        LoopBeatCount=repeat?beats.Count:0;
        schedule = new BeatSchedule(beats, songData.bpm, startDsp, offset, LoopDuration, firstSourceBeat);
        CurrentSongData = songData;
        BeatInterval = schedule.InitialInterval;
        audioSource.PlayScheduled(startDsp);
        return true;
    }

    // Decode only the selected, already authorized local clip. Loop a whole PCM region:
    // sample-count period and beat timestamps share the same origin. A short pre-beat
    // tail blend approaches the samples immediately preceding the loop's first sample,
    // avoiding a hard waveform cut without overlapping two downbeats.
    bool PrepareLoop(SongChoice song,SongData data)
    {
        var source=song.audioClip;
        int first=song.loopFirstBeat,end=song.loopEndBeat;
        if(first<0 || end<=first || end>=data.beats.Count) return false;
        if(loopClip && loopSource==source && cachedFirst==first && cachedEnd==end) return true;
        if(loopClip) { Destroy(loopClip); loopClip=null; }
        loopSource=null;
        int rate=source.frequency, channels=source.channels;
        double lead=Math.Min(.10, data.beats[first]*.5);
        int begin=(int)Math.Round((data.beats[first]-lead)*rate);
        int finish=(int)Math.Round((data.beats[end]-lead)*rate);
        int length=finish-begin;
        if(begin<0 || finish>source.samples || length<=0 || channels<=0) return false;
        var pcm=new float[length*channels];
        if(!source.GetData(pcm,begin)) return false;
        int fade=Math.Min(Math.Min(begin,length/4),(int)(rate*.035));
        if(fade>1)
        {
            var prefix=new float[fade*channels];
            if(!source.GetData(prefix,begin-fade)) return false;
            for(int frame=0;frame<fade;frame++)
            {
                float t=(float)frame/(fade-1);
                t=t*t*(3-2*t);
                for(int c=0;c<channels;c++)
                {
                    int k=(length-fade+frame)*channels+c;
                    pcm[k]=Mathf.Lerp(pcm[k],prefix[frame*channels+c],t);
                }
            }
        }
        loopBeats=new float[end-first];
        for(int i=0;i<loopBeats.Length;i++) loopBeats[i]=(float)(data.beats[first+i]-(double)begin/rate);
        if(!BeatSchedule.Validate(loopBeats,data.bpm,(double)length/rate,out _)) return false;
        loopClip=AudioClip.Create(source.name+" continuous",length,channels,rate,false);
        if(!loopClip.SetData(pcm,0)) { Destroy(loopClip); loopClip=null; return false; }
        loopSource=source; cachedFirst=first; cachedEnd=end;
        return true;
    }

    public void StopSongPlayback()
    {
        if (audioSource != null) { audioSource.Stop(); audioSource.loop=false; }
        schedule = null;
        IsPaused = false;
        CurrentBeat = null;
        BeatInterval = 0;
        CurrentSongData = null;
        LoopDuration=0; LoopBeatCount=0;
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
        if (LoopDuration<=0 && now >= startDsp + roundDuration)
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

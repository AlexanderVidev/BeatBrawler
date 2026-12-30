using System;
using UnityEngine;

internal enum CombatCue { Swing, Hit, Block, PerfectBlock, Knockout, Charge, HeavySwing, ChargeCancel }

internal static class PresentationSettings
{
    internal static float Volume(float value, float fallback) =>
        float.IsNaN(value) || float.IsInfinity(value) ? fallback : Mathf.Clamp01(value);

    private static float music = Volume(PlayerPrefs.GetFloat("BB.music",.8f), .8f);
    private static float effects = Volume(PlayerPrefs.GetFloat("BB.effects",.52f), .52f);
    internal static bool Coaching {get;set;} = PlayerPrefs.GetInt("BB.coach",0)!=0;
    internal static void Save()
    {
        PlayerPrefs.SetFloat("BB.music",Music);
        PlayerPrefs.SetFloat("BB.effects",Effects);
        PlayerPrefs.SetInt("BB.coach",Coaching?1:0);
        PlayerPrefs.SetInt("BB.reduced",ReducedEffects?1:0);
        PlayerPrefs.Save();
    }
    internal static float Music { get => music; set => music = Volume(value, .8f); }
    internal static float Effects { get => effects; set => effects = Volume(value, .52f); }
    internal static bool ReducedEffects { get; set; } = PlayerPrefs.GetInt("BB.reduced",0)!=0;
}

// Original non-musical sound effects. No source recordings or song data are used.
internal static class CombatSoundDesign
{
    internal const int SampleRate = 48000;

    internal static float[] Build(CombatCue cue)
    {
        double duration = cue switch {
            CombatCue.Swing => .13, CombatCue.Hit => .16, CombatCue.Block => .19,
            CombatCue.PerfectBlock => .24, CombatCue.Charge => .23, CombatCue.HeavySwing => .20, CombatCue.ChargeCancel => .10, _ => .34
        };
        var wave = new float[(int)(duration*SampleRate)];
        var random = new System.Random(7919 + (int)cue*313);
        double low = 0, phase = 0, peak = 0;
        for (int i=0;i<wave.Length;i++)
        {
            double t = i/(double)SampleRate;
            double noise = random.NextDouble()*2-1;
            low += .13*(noise-low);
            double high = noise-low, sound;
            switch(cue)
            {
                case CombatCue.Charge:
                    phase += 2*Math.PI*(100+350*t/duration)/SampleRate;
                    sound=(.4*Math.Sin(phase)+.5*low)*Math.Sin(Math.PI*t/duration);
                    break;
                case CombatCue.HeavySwing:
                    phase += 2*Math.PI*(145-90*t/duration)/SampleRate;
                    sound=(.5*low+.5*high+.35*Math.Sin(phase))*Math.Sin(Math.PI*t/duration);
                    break;
                case CombatCue.ChargeCancel:
                    sound=(.5*high+.5*low)*Math.Exp(-t*40);
                    break;
                case CombatCue.Swing:
                    sound = (.75*high+.25*low)*Math.Pow(Math.Sin(Math.PI*t/duration),1.8);
                    break;
                case CombatCue.Hit:
                    phase += 2*Math.PI*(62+135*Math.Exp(-t*32))/SampleRate;
                    sound = .67*Math.Sin(phase)*Math.Exp(-t*24)+ .48*low*Math.Exp(-t*36)+
                        .22*high*Math.Exp(-t*110);
                    break;
                case CombatCue.Block:
                    sound = .38*high*Math.Exp(-t*70)+
                        (.46*Math.Sin(2*Math.PI*1073*t)+.24*Math.Sin(2*Math.PI*1711*t)+
                        .18*Math.Sin(2*Math.PI*2357*t))*Math.Exp(-t*29);
                    break;
                case CombatCue.PerfectBlock:
                    sound = .27*high*Math.Exp(-t*95)+
                        (.38*Math.Sin(2*Math.PI*1469*t)+.30*Math.Sin(2*Math.PI*2281*t)+
                        .15*Math.Sin(2*Math.PI*3527*t))*Math.Exp(-t*19);
                    break;
                default:
                    phase += 2*Math.PI*(42+88*Math.Exp(-t*12))/SampleRate;
                    sound = .8*Math.Sin(phase)*Math.Exp(-t*14)+ .55*low*Math.Exp(-t*23)+
                        .20*high*Math.Exp(-t*90);
                    break;
            }
            double attack = Math.Min(1,t/.0025);
            double release = Math.Min(1,(wave.Length-1-i)/(.012*SampleRate));
            wave[i] = (float)(sound*attack*release);
            peak = Math.Max(peak,Math.Abs(wave[i]));
        }
        float gain = (float)(.62/Math.Max(peak,.01));
        for(int i=0;i<wave.Length;i++) wave[i] *= gain;
        return wave;
    }
}

[RequireComponent(typeof(AudioSource))]
public sealed class CombatAudio : MonoBehaviour
{
    private static CombatAudio instance;
    private AudioSource source;
    private AudioClip[] clips;
    internal CombatCue? LastCue { get; private set; }
    internal int CueCount { get; private set; }

    void Awake()
    {
        instance = this;
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0;
        source.loop = false;
        clips = new AudioClip[Enum.GetValues(typeof(CombatCue)).Length];
        for(int i=0;i<clips.Length;i++)
        {
            var cue = (CombatCue)i;
            float[] samples = CombatSoundDesign.Build(cue);
            clips[i] = AudioClip.Create("BeatBrawler_"+cue,samples.Length,1,CombatSoundDesign.SampleRate,false);
            clips[i].SetData(samples,0);
        }
    }

    internal static void Emit(CombatCue cue)
    {
        if (!instance || !instance.isActiveAndEnabled) return;
        instance.LastCue = cue;
        instance.CueCount++;
        if (PresentationSettings.Effects > 0)
        {
            instance.source.volume = PresentationSettings.Effects;
            // Leave headroom when the whoosh and contact start together.
            instance.source.PlayOneShot(instance.clips[(int)cue],cue==CombatCue.Swing ? .62f : 1f);
        }
    }

    internal static void Silence()
    {
        if (instance && instance.source) instance.source.Stop();
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
        if (clips != null) foreach (var clip in clips) if (clip) Destroy(clip);
    }
}

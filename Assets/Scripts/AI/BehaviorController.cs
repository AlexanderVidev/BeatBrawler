/*Purpose: This is the decision-making brain of the enemy AI.

Responsibilities:

Implement the behavior tree or decision logic.

Decide the next move based on:

Player patterns (from PlayerModel).

Music structure (beats, energy, sections from AudioSync/JSON).

Internal state (e.g., health, last move, cooldowns).

Return the decision (attack, block, maybe later other moves) to EnemyController.

Essentially: Think of this as the “brain” of the enemy—it doesn’t actually move or attack itself, it just decides what to do.*/


using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

/*
 * BehaviorController
 *
 * This is the "brain” of the enemy. It listens for
 * beat events from AudioSync and, on every beat, decides whether the AI
 * should attack or block. Decisions are made:
 * • Music structure – the current beat timing, musical section (verse,
 * chorus, break), and overall energy of the track. Energetic
 * sections make the AI favor attacking while low‑energy or break
 * sections make it favor defending.
 * • Player patterns – uses playermodel to adapt. If the player has been
 * attacking frequently the AI will become more defensive; if the
 * player mostly blocks the AI will become more aggresive.
 * • Internal state – the AI tracks its last action and a simple
 * cooldown so it doesn’t attack on every single beat.
 *
 * Consumers subscribe to the OnDecision event to receive per‑beat
 * decisions. The ReactiveEnemyController listens for these events and
 * blends this behavior with its own heuristics before performing an
 * attack or block animation.
 */
public class BehaviorController : MonoBehaviour
{
    public enum EnemyAction { Attack, Block }
    public enum MoveIntent { Hold, Approach, Retreat, StrafeLeft, StrafeRight }
    
    // beatIndex, action, moveIntent, desiredStep, speedModifier, forceApproachThisBeat
    public event Action<int, EnemyAction, MoveIntent, float, float, bool> OnDecision;
    
    [Header("References")]
    [SerializeField] private PlayerModel playerModel;
    
    private global::SongData songData;
    
    [Header("Aggression Base")]
    [Range(0f, 1f)] [SerializeField] private float baseAggression = 0.5f;
    
    [Header("Song Influence")]
    [Range(0f, 2f)] [SerializeField] private float energyWeight = 1.0f;
    [Range(0f, 1f)] [SerializeField] private float chorusAggressionBoost = 0.25f;
    [Range(0f, 1f)] [SerializeField] private float breakAggressionPenalty = 0.25f;
    [Range(0f, 1f)] [SerializeField] private float songAggroWeight = 0.85f;
    [Range(0f, 1f)] [SerializeField] private float playerAggroWeight = 0.15f;
    
    [Header("Player Influence")]
    [Range(0f, 1f)] [SerializeField] private float playerBlockBonus = 0.2f;
    [Range(0f, 1f)] [SerializeField] private float playerAttackPenalty = 0.2f;
    [SerializeField] private int moveHistoryCount = 6;
    
    [Header("Attack Rhythm")]
    [SerializeField] private int attackCooldownBeats = 0;
    [SerializeField] private int anchorBeat = 2;
    [Range(0f, 1f)] [SerializeField] private float anchorBeatAggroBonus = 0.35f;
    [Range(0f, 1f)] [SerializeField] private float highEnergyThreshold = 0.55f;
    
    [Header("Anti-Bait & Inertia")]
    [SerializeField] private int repetitionThreshold = 5;
    [Range(0f, 1f)] [SerializeField] private float breakPatternChanceHighEnergy = 0.20f;
    [Range(0f, 1f)] [SerializeField] private float breakPatternChanceLowEnergy = 0.05f;
    [Range(0f, 1f)] [SerializeField] private float aggroInertia = 0.35f;
    [SerializeField] private int maxSameActionStreak = 3;
    
    [Header("Movement Suggestions (units/beat)")]
    [SerializeField] private float approachDistancePerBeat = 1.30f;
    [SerializeField] private float retreatDistancePerBeat  = 0.40f;
    [SerializeField] private float strafeDistancePerBeat   = 0.6f;
    
    [Header("Engage (commit) windows")]
    [Range(0f, 1f)] [SerializeField] private float engageChanceHighEnergy = 0.85f;
    [Range(0f, 1f)] [SerializeField] private float engageChanceLowEnergy  = 0.35f;
    
    // Internal
    private int currentBeatIndex;
    private int cooldownRemaining;
    private EnemyAction lastAction = EnemyAction.Block;
    private int sameActionStreak = 0;
    private float moodAggression; // smoothed 0..1
    
    private bool _cachedEnergyStatsComputed;
    private float _energyMin, _energyMax, _energyRange;
    
    private void Start()
    {
        ResetRound();
        AudioSync.OnDecisionBeat += HandleBeat;
    }
    
    private void OnDestroy() { AudioSync.OnDecisionBeat -= HandleBeat; }

    public void ResetRound()
    {
        songData = null;
        currentBeatIndex = 0;
        cooldownRemaining = 0;
        lastAction = EnemyAction.Block;
        sameActionStreak = 0;
        moodAggression = baseAggression;
        _cachedEnergyStatsComputed = false;
    }
    
    private void HandleBeat()
    {
        var sync = AudioSync.Instance;
        if (sync == null || !sync.IsPlaying) return;
        if (songData != sync.CurrentSongData)
        {
            ResetRound();
            songData = sync.CurrentSongData;
        }
        currentBeatIndex = sync.CurrentBeatIndex;
        float energyN = GetEnergyForBeat(currentBeatIndex); // 0..1
        
        float songAggro = Mathf.Clamp01(baseAggression + energyWeight * energyN + GetSectionModifier(currentBeatIndex));
        
        if (anchorBeat > 0 && (currentBeatIndex % anchorBeat) == 0 && energyN >= highEnergyThreshold)
            songAggro = Mathf.Clamp01(songAggro + anchorBeatAggroBonus);

        float playerPressure = GetPlayerPressure();
        
        float blended = Mathf.Clamp01(songAggroWeight   * songAggro + playerAggroWeight * (0.5f + 0.5f * playerPressure));
        moodAggression = Mathf.Lerp(moodAggression, blended, 1f - aggroInertia);

        EnemyAction action = DecideActionWithGuards(energyN);
        MoveIntent intent = DetermineMoveIntent(moodAggression, action, energyN);
        float speedMod = Mathf.Lerp(0.85f, 2.2f, energyN);

        float desiredStep = intent switch
        {
            MoveIntent.Approach    => approachDistancePerBeat * Mathf.Lerp(0.8f, 1.3f, energyN),
            MoveIntent.Retreat     => retreatDistancePerBeat  * Mathf.Lerp(0.8f, 1.1f, 1f - energyN),
            MoveIntent.StrafeLeft  => strafeDistancePerBeat,
            MoveIntent.StrafeRight => strafeDistancePerBeat,
            _ => 0f
        };
        
        // Tell the controller when to IGNORE comfy spacing and actually GO IN.
        bool forceApproachThisBeat = false;
        if (action == EnemyAction.Attack)
        {
            float engageChance = Mathf.Lerp(engageChanceLowEnergy, engageChanceHighEnergy, energyN);
            if (UnityEngine.Random.value < engageChance)
                forceApproachThisBeat = true;
        }
        if (!forceApproachThisBeat && anchorBeat > 0 && (currentBeatIndex % anchorBeat) == 0 && energyN >= highEnergyThreshold) 
        {
             forceApproachThisBeat = true;
        }
        
        OnDecision?.Invoke(currentBeatIndex, action, intent, desiredStep, speedMod, forceApproachThisBeat);
    }
    
    private EnemyAction DecideActionWithGuards(float energyN)
    {
        if (cooldownRemaining > 0)
        {
            cooldownRemaining--;
            TrackAction(EnemyAction.Block);
            return EnemyAction.Block;
        }
        
        float pAttack = Mathf.Clamp01(moodAggression);
        
        // Anti-bait: if player is spamming same move, sometimes invert our bias
        var recent = playerModel != null ? playerModel.GetLastNMoves(Mathf.Max(moveHistoryCount, repetitionThreshold)) : new List<string>();
        bool playerRepeating = IsRepeating(recent, repetitionThreshold);
        if (playerRepeating)
        {
            float breakChance = Mathf.Lerp(breakPatternChanceLowEnergy, breakPatternChanceHighEnergy, energyN);
            if (UnityEngine.Random.value < breakChance)
                pAttack = 1f - pAttack * 0.7f; // do the unexpected a bit
        }
        
        EnemyAction chosen = (UnityEngine.Random.value < pAttack) ? EnemyAction.Attack : EnemyAction.Block;
        
        // avoid getting stuck repeating the same action forever
        if (sameActionStreak >= maxSameActionStreak && chosen == lastAction)
            chosen = (lastAction == EnemyAction.Attack) ? EnemyAction.Block : EnemyAction.Attack;
        
        if (chosen == EnemyAction.Attack && attackCooldownBeats > 0)
            cooldownRemaining = attackCooldownBeats;
        
        TrackAction(chosen);
        return chosen;
    }
    
    private void TrackAction(EnemyAction a)
    {
        if (a == lastAction) sameActionStreak++;
        else sameActionStreak = 0;
        lastAction = a;
    }
    
    // Player pressure: -1..1 (negative => aggressive player; positive => blocking/turtling)
    private float GetPlayerPressure()
    {
        if (playerModel == null) return 0f;
        var recent = playerModel.GetLastNMoves(moveHistoryCount);
        int atk = 0, blk = 0, n = recent.Count;
        for (int i = 0; i < n; i++)
        {
            float w = (i + 1) / (float)n; // weight recent beats more
            string m = recent[i];
            if (string.Equals(m, "attack", StringComparison.OrdinalIgnoreCase)) atk += (int)Mathf.Ceil(2f * w);
            else if (string.Equals(m, "block", StringComparison.OrdinalIgnoreCase)) blk += (int)Mathf.Ceil(2f * w);
        }
        int sum = atk + blk;
        if (sum == 0) return 0f;
        float bias = (blk - atk) / (float)sum; // block-heavy => positive
        return Mathf.Clamp(bias, -0.6f, 0.6f);
    }
    
    private bool IsRepeating(List<string> recent, int threshold)
    {
        if (recent == null || recent.Count < threshold) return false;
        string last = recent[^1];
        if (string.IsNullOrEmpty(last)) return false;
        int run = 0;
        for (int i = recent.Count - 1; i >= 0 && run < threshold; i--)
        {
            if (string.Equals(recent[i], last, StringComparison.OrdinalIgnoreCase)) run++;
            else break;
        }
        return run >= threshold;
    }
    
    private MoveIntent DetermineMoveIntent(float mood, EnemyAction action, float energyN)
    {
        if (mood > 0.5f || (energyN > 0.55f && action == EnemyAction.Attack))
        {
            return (UnityEngine.Random.value < 0.25f)
                ? (UnityEngine.Random.value < 0.5f ? MoveIntent.StrafeLeft : MoveIntent.StrafeRight)
                : MoveIntent.Approach;
        }
        if (mood < 0.25f)
        {
            return (UnityEngine.Random.value < 0.6f) ? MoveIntent.Retreat
                 : (UnityEngine.Random.value < 0.5f ? MoveIntent.StrafeLeft : MoveIntent.StrafeRight);
        }
        float r = UnityEngine.Random.value;
        if (r < 0.4f) return MoveIntent.StrafeLeft;
        if (r < 0.8f) return MoveIntent.StrafeRight;
        return MoveIntent.Approach;
    }
    
    // ---------- energy/section helpers using IList<T> for List/Array compatibility ----------
    private float SongDuration
    {
        get
        {
            if (songData == null) return 0f;
            if (songData.schema_version == 1) return songData.duration_seconds;
            var sections = songData.sections;
            if (sections != null && sections.Count > 0) return sections[sections.Count - 1].end;
            var beats = songData.beats as IList<float>;
            if (beats != null && beats.Count > 0) return beats[beats.Count - 1];
            return 0f;
        }
    }
    
    private float GetEnergyForBeat(int beatIndex)
    {
        if (songData == null || songData.energy_curve == null) return 0f;
        
        var beats = songData.beats as IList<float>;
        var curve = songData.energy_curve as IList<float>;
        if (curve == null || curve.Count == 0) return 0f;
        
        float beatTime = 0f;
        if (beats != null && beatIndex < beats.Count) beatTime = beats[beatIndex];
        else
        {
            float duration = SongDuration;
            if (duration > 0f && beats != null && beats.Count > 0)
                beatTime = (beatIndex / (float)beats.Count) * duration;
        }
        
        float totalDuration = SongDuration;
        if (totalDuration <= 0f) return 0f;
        
        int sampleSpan = songData.schema_version == 1 ? curve.Count - 1 : curve.Count;
        int energyIndex = Mathf.Clamp(Mathf.RoundToInt((beatTime / totalDuration) * sampleSpan), 0, curve.Count - 1);
        float energyValue = curve[energyIndex];
        
        if (!_cachedEnergyStatsComputed) ComputeEnergyStats();
        if (_energyRange > 0f) return Mathf.Clamp01((energyValue - _energyMin) / _energyRange);
        return Mathf.Clamp01(energyValue);
    }
    
    private void ComputeEnergyStats()
    {
        _cachedEnergyStatsComputed = true;
        var curve = songData != null ? songData.energy_curve as IList<float> : null;
        if (curve == null || curve.Count == 0) { _energyMin = 0f; _energyMax = 1f; _energyRange = 1f; return; }
        float min = float.MaxValue, max = float.MinValue;
        for (int i = 0; i < curve.Count; i++) { float v = curve[i]; if (v < min) min = v; if (v > max) max = v; }
        _energyMin = min; _energyMax = max; _energyRange = Mathf.Max(1e-5f, max - min);
    }
    
    private float GetSectionModifier(int beatIndex)
    {
        if (songData == null || songData.sections == null) return 0f;
        var beats = songData.beats as IList<float>;
        var sections = songData.sections;
        if (sections == null || sections.Count == 0) return 0f;
        
        float time = 0f;
        if (beats != null && beatIndex < beats.Count) time = beats[beatIndex];
        else
        {
            float duration = SongDuration;
            if (duration > 0f && beats != null && beats.Count > 0)
                time = (beatIndex / (float)beats.Count) * duration;
        }
        
        for (int i = 0; i < sections.Count; i++)
        {
            var sec = sections[i];
            if (time >= sec.start && time < sec.end)
            {
                string label = (sec.label ?? "").ToLowerInvariant();
                if (label == "high_energy" || label.Contains("chorus")) return chorusAggressionBoost;
                if (label == "low_energy" || label.Contains("break"))  return -breakAggressionPenalty;
                return 0f;
            }
        }
        return 0f;
    }
}

using System;
using UnityEngine;

public class BehaviorController : MonoBehaviour
{
    [SerializeField] private PlayerModel playerModel;
    [SerializeField] private OpponentMode mode = OpponentMode.Adaptive;
    [SerializeField] private OpponentDifficulty difficulty = OpponentDifficulty.Standard;
    [SerializeField] private int seed = 42;
    [SerializeField] private bool logDecisions;

    internal OpponentDifficulty Difficulty => difficulty;
    // Apply difficulty between rounds; ResetRound rebuilds the seeded policy.
    internal void SetDifficulty(OpponentDifficulty value)
    {
        difficulty = value;
        ResetRound();
    }

    private EnemyController fighter;
    private SongData song;
    private SongBeatContext context;
    private OpponentPolicy policy;

    internal event Action<int, OpponentDecision, double> OnDecision;

    private void Awake() => ResetRound();

    private void OnEnable() => AudioSync.OnDecisionBeat += HandleBeat;
    private void OnDisable() => AudioSync.OnDecisionBeat -= HandleBeat;

    public void ResetRound()
    {
        song = null;
        context = null;
        policy = new OpponentPolicy(mode, difficulty, seed);
    }

    internal void ProcessBeat(SongData songData, int beat)
    {
        // RequireComponent can awaken this brain before adding the actual fighter.
        if (fighter == null && !TryGetComponent(out fighter)) return;
        if (!fighter.CanAct) return;
        if (context == null || song != songData)
        {
            ResetRound();
            song = songData;
            context = new SongBeatContext(songData);
        }

        var model = playerModel;
        if (model == null && fighter.opponent != null)
            model = fighter.opponent.GetComponent<PlayerModel>();
        if (model != null && model.LastObservation is { } observation && observation.beat < beat)
            policy.Observe(observation.beat, observation.action);

        var (energy, sectionBias) = context.At(beat);
        bool inRange = fighter.CanReachOpponent();
        bool available = fighter.CanCommitAction &&
            (!(fighter is ReactiveEnemyController reactive) || !reactive.HasReservedBeat(beat));
        var decision = policy.Decide(beat, energy, sectionBias, inRange, available,
            !inRange && fighter.IsInsideAttackCenter());
        if (logDecisions)
        {
            Debug.Log($"AI beat {beat} {mode}/{difficulty} {decision.State}: {decision.Action}, {decision.Movement}, " +
                $"energy {energy:F2}, aggression {decision.Aggression:F2}, P(attack) {decision.AttackChance:F2}, " +
                $"prediction attack/guard/idle {decision.Prediction.Attack:F2}/{decision.Prediction.Guard:F2}/" +
                $"{decision.Prediction.Idle:F2}, {decision.Reason}", this);
        }
        double movementEnergy = mode == OpponentMode.MusicOnly || mode == OpponentMode.Adaptive ? energy : 0.5;
        OnDecision?.Invoke(beat, decision, movementEnergy);
    }

    private void HandleBeat()
    {
        var sync = AudioSync.Instance;
        if (sync != null && sync.IsPlaying) ProcessBeat(sync.CurrentSongData, sync.CurrentBeatIndex);
    }
}

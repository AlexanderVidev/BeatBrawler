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
#if UNITY_EDITOR || DEVELOPMENT_BUILD
    internal static bool TraceEnabled { get; private set; }
    private string lastDecision;
    private static string lastContact;
    private void OnGUI()
    {
        if (!TraceEnabled || !fighter || !fighter.CanAct) return;
        int depth = GUI.depth;
        GUI.depth = -100;
        GUI.Box(new Rect(8,Screen.height-78,Screen.width-16,74),
            "F8   " + lastDecision + "\n" + lastContact);
        GUI.depth = depth;
    }

    internal static void TraceStrike(Fighter source, Fighter target, Bounds volume, string phase)
    {
        if (!TraceEnabled || !source || !target || !target.TryGetComponent<Collider2D>(out var body)) return;
        lastContact = $"{source.team} {phase}  gap {Mathf.Abs(source.MovementX-target.MovementX):F2}  " +
            $"facing {source.FacingSign}  guard {target.GuardActive}  perfect {target.PerfectActive}";
        Debug.Log($"COMBAT t={Time.time:F3} beat={AudioSync.Instance?.CurrentBeatIndex} {lastContact} " +
            $"origin={source.attackOrigin.position} active={volume} target={body.bounds}",source);
    }
#endif
    private SongData song;
    private SongBeatContext context;
    private OpponentPolicy policy;
    private int preparedBeat = -1, nextHeavyBeat;
    private OpponentDecision preparedDecision;
    private double preparedEnergy;
    internal const float TelegraphLead = .18f;
    internal const float MinimumWarning = .075f;

    private void Update()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (Input.GetKeyDown(KeyCode.F8)) TraceEnabled = !TraceEnabled;
#endif
        var sync = AudioSync.Instance;
        if (!sync || !sync.IsPlaying || sync.IsPaused || !sync.TryGetInputBeat(TelegraphLead, out int beat)) return;
        if (!fighter && !TryGetComponent(out fighter)) return;
        if (!fighter.CanAct || !(fighter is ReactiveEnemyController rival)) return;
        var match = GameManager.Instance;
        if (match && match.Lesson != null && match.enemy == fighter) return;
        if (preparedBeat == beat && song == sync.CurrentSongData) return;
        if (preparedBeat >= 0) rival.CancelPreparedStrike();
        preparedDecision = ChooseDecision(sync.CurrentSongData, beat, out preparedEnergy);
        preparedBeat = beat;
        if (preparedDecision.Action == CombatAction.Attack && sync.SecondsToBeat >= MinimumWarning)
            {
            // Only use observed guard history, never live opponent input. Limited cadence.
            if(mode==OpponentMode.Adaptive && difficulty!=OpponentDifficulty.Easy &&
                preparedDecision.Prediction.Guard>=.45 && beat>=nextHeavyBeat)
            {
                rival.PrepareCharge(beat,difficulty==OpponentDifficulty.Hard ? 2 : 1);
                nextHeavyBeat=beat+9;
            }
            else rival.PrepareStrike(beat);
        }
    }

    internal event Action<int, OpponentDecision, double> OnDecision;

    private void Awake() => ResetRound();

    private void OnEnable() => AudioSync.OnDecisionBeat += HandleBeat;
    private void OnDisable()
    {
        AudioSync.OnDecisionBeat -= HandleBeat;
        preparedBeat = -1;
        if (fighter is ReactiveEnemyController rival) rival.CancelPreparedStrike();
    }

    public void ResetRound()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        lastDecision = lastContact = "";
#endif
        song = null;
        context = null;
        preparedBeat = -1;
        nextHeavyBeat=0;
        policy = new OpponentPolicy(mode, difficulty, seed);
    }

    internal void ProcessBeat(SongData songData, int beat)
    {
        if (!fighter && !TryGetComponent(out fighter)) return;
        if (!fighter.CanAct) return;
        OpponentDecision decision;
        double movementEnergy;
        if (preparedBeat == beat && song == songData)
        {
            decision = preparedDecision;
            movementEnergy = preparedEnergy;
        }
        else
        {
            if (fighter is ReactiveEnemyController reactive) reactive.CancelPreparedStrike();
            // A hitch can skip the preparation window. Never turn that into a surprise strike.
            decision = ChooseDecision(songData, beat, out movementEnergy);
        }
        preparedBeat = -1;
        OnDecision?.Invoke(beat, decision, movementEnergy);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (TraceEnabled && fighter is ReactiveEnemyController rival)
        {
            string actual = rival.SwingActive ? "strike" : rival.WindingUp ? "windup" :
                rival.GuardActive ? "guard" : rival.Airborne ? "jump" : "idle";
            lastDecision = $"Beat {beat}   {decision.Action}/{decision.Movement}   {decision.Reason}   " +
                $"actual {actual}   recovery {rival.CounterWindow}";
            Debug.Log("COMBAT "+lastDecision,this);
        }
#endif
    }

    private OpponentDecision ChooseDecision(SongData songData, int beat, out double movementEnergy)
    {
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

        var sync=AudioSync.Instance;
        int sourceBeat=sync && sync.CurrentSongData==songData ? sync.SongBeatIndexFor(beat) : beat;
        var (energy, sectionBias) = context.At(sourceBeat);
        bool inRange = fighter.CanReachOpponent();
        bool strikeAvailable = !(fighter is ReactiveEnemyController reactive) || reactive.CanPlanStrike(beat);
        var decision = policy.Decide(beat, energy, sectionBias, inRange, fighter.CanCommitAction,
            !inRange && fighter.IsInsideAttackCenter(),strikeAvailable);
        if (logDecisions)
        {
            Debug.Log($"AI beat {beat} {mode}/{difficulty} {decision.State}: {decision.Action}, {decision.Movement}, " +
                $"energy {energy:F2}, aggression {decision.Aggression:F2}, P(attack) {decision.AttackChance:F2}, " +
                $"prediction attack/guard/idle {decision.Prediction.Attack:F2}/{decision.Prediction.Guard:F2}/" +
                $"{decision.Prediction.Idle:F2}, {decision.Reason}", this);
        }
        movementEnergy = mode == OpponentMode.MusicOnly || mode == OpponentMode.Adaptive || mode == OpponentMode.BaselineAdaptive ? energy : 0.5;
        return decision;
    }

    internal bool ExpectPressure(int beat) => policy != null && policy.ExpectPressure(beat);
    internal void RecordBlock() => policy?.RecordBlock();
    internal void RecordStrike(bool connected) => policy?.RecordStrike(connected);

    private void HandleBeat()
    {
        var sync = AudioSync.Instance;
        if (!sync || !sync.IsPlaying) return;
        var match=GameManager.Instance;
        if(match && match.Lesson!=null && match.enemy && match.enemy.gameObject==gameObject &&
            match.enemy is ReactiveEnemyController rival)
        {
            int beat=sync.CurrentBeatIndex;
            bool warn=match.Lesson.Warn(beat,rival.CanReachOpponent());
            rival.OnAIDecision(beat,new OpponentDecision(CombatAction.Idle,
                OpponentState.Neutral,MoveIntent.Hold,0,default,"lesson"),0);
            // The lesson intentionally gives a full-beat warning to teach guarding.
            if (warn) rival.PrepareStrike(beat+1);
            return;
        }
        ProcessBeat(sync.CurrentSongData,sync.CurrentBeatIndex);
    }
}

using UnityEngine;

[RequireComponent(typeof(BehaviorController))]
public class ReactiveEnemyController : EnemyController
{
    [SerializeField] private BehaviorController behavior;

    [Header("Movement")]
    [SerializeField] private float baseMoveSpeed = 1.3f;
    [SerializeField] private float maxMoveDistance = 3.0f;
    [SerializeField] private float boundsPaddingX = 0.15f;
    [SerializeField] private float closeGap = 0.6f;
    [SerializeField] private float approachDistancePerBeat = 1.3f;
    [SerializeField] private float retreatDistancePerBeat = 1f;

    [Header("Beat Slide")]
    [SerializeField, Range(0f, 1f)] private float slideBeatFraction = 0.90f;
    [SerializeField] private float slideMinDuration = 0.06f;
    [SerializeField] private bool cancelSlideOnBlock;

    private int nextJumpBeat, nextPrecisionBeat;
    private int lastDecisionBeat = -1;
    private int strikeBeat = -1;
    private int recoveryBeat = -1;
    int plannedChargeBeat = -1, plannedChargeDuration, chargeReleaseBeat = -1;
    internal bool WindingUp => strikeBeat >= 0;
    // recoveryBeat is the last reserved, unguarded beat.
    internal bool CounterWindow => recoveryBeat >= 0;
    internal bool HasReservedBeat(int beat) => beat == strikeBeat ||
        (recoveryBeat >= 0 && beat > lastDecisionBeat && beat <= recoveryBeat);
    internal int StrikeRecoveryBeats => Difficulty == OpponentDifficulty.Easy ? 2 : NormalRecoveryBeats;
    internal bool CanPlanStrike(int beat) => CanStrikeOnBeat(beat, StrikeRecoveryBeats);
    internal void PrepareStrike(int beat)
    {
        strikeBeat = CanPlanStrike(beat) ? beat : -1;
    }
    internal void PrepareCharge(int beat,int duration)
    {
        if (!CanPlanStrike(beat)) return;
        plannedChargeBeat=beat;
        plannedChargeDuration=Mathf.Clamp(duration,1,2);
        strikeBeat=-1;
    }
    internal void CancelPreparedStrike() { strikeBeat = plannedChargeBeat = -1; }
    internal override void CancelCharge()
    {
        base.CancelCharge();
        plannedChargeBeat=chargeReleaseBeat=-1;
    }
    internal float EffectiveEdgePadding(Camera cam) => EdgePadding(GetHalfWidth()+boundsPaddingX);
    private OpponentDifficulty Difficulty => behavior ? behavior.Difficulty : OpponentDifficulty.Standard;
    private Rigidbody2D rb2d;
    private float slideStart;
    private float slideTarget;
    private float slideDuration;
    private float slideElapsed;
    private bool trackingApproach;
    private float approachBudget;
    internal override float MovementX => rb2d != null ? rb2d.position.x : base.MovementX;

    void OnEnable()
    {
        if (behavior == null) behavior = GetComponent<BehaviorController>();
        if (behavior != null) behavior.OnDecision += OnAIDecision;
    }

    void OnDisable()
    {
        if (behavior != null) behavior.OnDecision -= OnAIDecision;
        StopSlide();
    }

    private void Start()
    {
        TryGetComponent(out rb2d);
        if (rb2d != null)
        {
            rb2d.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }

    protected override void ClearRoundState()
    {
        StopSlide();
        nextJumpBeat = nextPrecisionBeat = 0;
        lastDecisionBeat = strikeBeat = recoveryBeat = plannedChargeBeat = chargeReleaseBeat = -1;
        if (behavior != null) behavior.ResetRound();
    }

    // Difficulty sets a predictable precision-attempt cadence. Never consult live player input.
    protected override void LateUpdate()
    {
        base.LateUpdate();
        var clock = AudioSync.Instance;
        if (!CanCommitAction || WindingUp || !clock || clock.IsPaused) return;
        int cadence = Difficulty == OpponentDifficulty.Hard ? 3 :
            Difficulty == OpponentDifficulty.Standard ? 6 : 0;
        if (cadence > 0 && clock.TryGetInputBeat(PerfectWindow, out int next) &&
            next >= nextPrecisionBeat && (next % cadence == cadence-1 || (behavior && behavior.ExpectPressure(next))) &&
            !HasPrecisePress(next) && CanReachOpponent())
            SampleGuardPress(clock);
    }

    internal void OnAIDecision(int beatIndex, OpponentDecision decision, double energy)
    {
        if (beatIndex <= lastDecisionBeat) return;
        lastDecisionBeat = beatIndex;
        bool precise = HasPrecisePress(beatIndex);
        ClearPrecision();
        // Expire a missed/canceled warning; never deliver a late hit.
        bool strike = beatIndex == strikeBeat && CanPlanStrike(beatIndex);
        strikeBeat = -1;
        bool beginHeavy=plannedChargeBeat==beatIndex;
        plannedChargeBeat=-1;
        if (Charging)
        {
            StopSlide();
            if (beatIndex==chargeReleaseBeat && ReleaseCharge(beatIndex,attackDamage,hitboxSize,AttackOffset))
            {
                recoveryBeat=beatIndex+HeavyRecoveryBeats;
                chargeReleaseBeat=-1;
            }
            else ExpireCharge(beatIndex);
            return;
        }
        if (beatIndex >= recoveryBeat) recoveryBeat = -1;
        if (!CanCommitAction) return;
        if (beginHeavy && TryBeginCharge(beatIndex,StrikeRecoveryBeats))
        {
            StopSlide();
            chargeReleaseBeat=beatIndex+plannedChargeDuration;
            return;
        }
        if (strike)
        {
            StopSlide();
            MarkStrikeBeat(beatIndex,StrikeRecoveryBeats);
            Attack();
            recoveryBeat = beatIndex + StrikeRecoveryBeats;
            return;
        }
        if (precise && decision.Action == CombatAction.Guard)
        {
            StopSlide();
            nextPrecisionBeat = beatIndex + (Difficulty == OpponentDifficulty.Hard ? 2 : 3);
            StartCoroutine(GuardForBeat(.20f,true));
            return;
        }
        // A normal attack requires a timely warning for this exact beat.
        // A late/hitched decision becomes idle rather than an invisible swing.
        if (decision.Action == CombatAction.Attack) { StopSlide(); return; }
        // Occasionally jump on the approach against an established attack pattern.
        // The prediction only includes completed beats. Jump replaces guard for this beat.
        if (decision.Movement == MoveIntent.Approach && opponent && beatIndex >= nextJumpBeat &&
            Difficulty != OpponentDifficulty.Easy && decision.Prediction.Attack >= .6 &&
            !CanReachOpponent() && Mathf.Abs(opponent.position.x-MovementX) <= 3.5f && TryJump())
        {
            nextJumpBeat = beatIndex + 8;
            ApplyMovement(MoveIntent.Approach,(float)energy);
            return;
        }
        bool cancel = decision.Action == CombatAction.Guard && cancelSlideOnBlock;
        if (cancel) StopSlide();
        else ApplyMovement(decision.Movement, (float)energy);

        if (decision.Action == CombatAction.Guard) StartCoroutine(GuardForBeat(0.20f));
    }

    private void ApplyMovement(MoveIntent intent, float energy)
    {
        if (intent == MoveIntent.Hold || opponent == null || baseMoveSpeed <= 0f)
        {
            StopSlide();
            return;
        }

        float selfX = MovementX;
        float dx = opponent.position.x - selfX;
        float step = intent == MoveIntent.Approach ? approachDistancePerBeat : retreatDistancePerBeat;
        float direction = Mathf.Abs(dx) <= .0001f ? (facingRight ? 1 : -1) : Mathf.Sign(dx);
        step = Mathf.Min(maxMoveDistance, step * baseMoveSpeed * Mathf.Lerp(0.85f, 2.2f, energy));
        // A bounded approach follows the rival's visible position during the slide,
        // rather than aiming at the location from an entire beat ago.
        if (intent == MoveIntent.Approach)
        {
            BeginBeatSlide(selfX + direction * step);
            trackingApproach = slideDuration > 0;
            approachBudget = step;
            return;
        }
        direction = -direction;

        ComputeHorizontalBounds(out float minX, out float maxX);
        float destination = HorizontalContact.ClampToArena(selfX,selfX + direction * step, minX, maxX);
        // If trapped at the wall in the inner dead zone, step through into free space.
        if (intent == MoveIntent.Retreat && Mathf.Abs(destination-selfX) < .05f &&
            IsInsideAttackCenter() && !CanReachOpponent())
            destination = HorizontalContact.ClampToArena(selfX,selfX-direction*step,minX,maxX);
        BeginBeatSlide(destination);
    }

    private void ComputeHorizontalBounds(out float minX, out float maxX)
    {
        var cam = Camera.main;
        if (cam == null) { minX = float.NegativeInfinity; maxX = float.PositiveInfinity; return; }

        if (cam.orthographic)
        {
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;
            float radius = EffectiveEdgePadding(cam);
            float cx = cam.transform.position.x;
            minX = cx - halfWidth + radius;
            maxX = cx + halfWidth - radius;
        }
        else
        {
            float z = Mathf.Abs(transform.position.z - cam.transform.position.z);
            Vector3 L = cam.ViewportToWorldPoint(new Vector3(0f, 0.5f, z));
            Vector3 R = cam.ViewportToWorldPoint(new Vector3(1f, 0.5f, z));
            float radius = GetHalfWidth() + boundsPaddingX;
            minX = L.x + radius;
            maxX = R.x - radius;
        }
    }

    private float GetHalfWidth()
    {
        var col = GetComponent<Collider2D>(); if (col != null) return col.bounds.extents.x;
        if (spriteRenderer != null) return spriteRenderer.bounds.extents.x;
        return 0.5f;
    }

    private void BeginBeatSlide(float destination)
    {
        trackingApproach = false;
        slideStart = MovementX;
        slideTarget = destination;
        slideElapsed = 0f;
        if (Mathf.Abs(slideTarget - slideStart) <= 0.0001f)
        {
            StopSlide();
            return;
        }

        float beat = AudioSync.Instance != null ? Mathf.Max(0.01f, AudioSync.Instance.BeatInterval) : 0.5f;
        slideDuration = Mathf.Clamp(beat * slideBeatFraction, slideMinDuration, 2f);
        if (animator != null) animator.SetBool("isWalking", true);
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (!canAct || slideDuration <= 0f) return;
        if (HitReaction) { StopSlide(); return; }

        float previous = Mathf.Clamp01(slideElapsed / slideDuration);
        slideElapsed += Time.fixedDeltaTime;
        float fraction = Mathf.Clamp01(slideElapsed / slideDuration);
        float eased = fraction * fraction * (3f - 2f * fraction);
        ComputeHorizontalBounds(out float min, out float max);
        float proposed = Mathf.Lerp(slideStart, slideTarget, eased);
        if (trackingApproach && opponent)
        {
            float dx = opponent.position.x - MovementX;
            float otherRadius = opponent.TryGetComponent<Fighter>(out var target) ? target.BodyRadius : 0;
            float targetGap = Mathf.Max(BodyRadius + otherRadius + .02f, Mathf.Max(closeGap, PreferredAttackDistance));
            float previousEase = previous * previous * (3f - 2f * previous);
            float step = Mathf.Min(approachBudget * (eased - previousEase), Mathf.Max(0, Mathf.Abs(dx) - targetGap));
            proposed = MovementX + Mathf.Sign(dx) * step;
        }
        float x = HorizontalContact.ClampToArena(MovementX,proposed, min, max);

        SetHorizontalPosition(x);

        if (fraction >= 1f) StopSlide();
    }

    private void StopSlide()
    {
        slideDuration = 0f;
        trackingApproach = false;
        if (animator && animator.isActiveAndEnabled && animator.runtimeAnimatorController) animator.SetBool("isWalking", false);
    }
}

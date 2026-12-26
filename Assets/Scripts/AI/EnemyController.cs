using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ReactiveEnemyController : EnemyController
{
    [Header("AI")]
    public PlayerModel playerModel;

    [Header("AI Brain")]
    [SerializeField] private BehaviorController behavior;

    [SerializeField] private int moveHistoryCount = 3;

    [Header("Movement")]
    [SerializeField] private float baseMoveSpeed = 1.3f;
    [SerializeField] private float maxMoveDistance = 3.0f;
    [SerializeField] private float boundsPaddingX = 0.15f;
    [SerializeField] private float farGap = 1.8f;
    [SerializeField] private float closeGap = 0.6f;
    [SerializeField] private float spacingDeadzone = 0.15f;

    [Header("Combat Distance")]
    [SerializeField] private float attackRange = 0.65f;
    [SerializeField] private float engageOvershoot = 0.5f;

    [Header("Beat Slide")]
    [SerializeField, Range(0f, 1f)] private float slideBeatFraction = 0.90f;
    [SerializeField] private float slideMinDuration = 0.06f;
    [SerializeField] private bool slideInFixedUpdate = true;
    [SerializeField] private bool cancelSlideOnBlock = false;
    [SerializeField] private bool cancelSlideOnAttack = false;

    private Coroutine slideRoutine;

    private Rigidbody2D rb2d;

    void OnEnable()
    {
        if (behavior != null) behavior.OnDecision += OnAIDecision;
        else AudioSync.OnDecisionBeat += OnBeatAttack; // legacy fallback
    }

    void OnDisable()
    {
        if (behavior != null) behavior.OnDecision -= OnAIDecision;
        else AudioSync.OnDecisionBeat -= OnBeatAttack;
    }

    private void Start()
    {
        TryGetComponent(out rb2d);
        if (rb2d != null)
        {
            rb2d.constraints = RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;
            rb2d.interpolation = RigidbodyInterpolation2D.Interpolate;
        }
    }

    protected override void ClearRoundState()
    {
        slideRoutine = null;
        if (behavior != null) behavior.ResetRound();
    }

    private void OnAIDecision(int beatIndex, BehaviorController.EnemyAction action, BehaviorController.MoveIntent moveIntent, float desiredDistance, float speedModifier, bool forceApproachThisBeat)
    {
        if (!canAct) return;
        ApplyMovement(moveIntent, desiredDistance, speedModifier, forceApproachThisBeat);

        if (cancelSlideOnAttack && action == BehaviorController.EnemyAction.Attack && slideRoutine != null)
        {
            StopCoroutine(slideRoutine);
            slideRoutine = null;
        }
        if (cancelSlideOnBlock && action == BehaviorController.EnemyAction.Block && slideRoutine != null)
        {
            StopCoroutine(slideRoutine);
            slideRoutine = null;
        }

        switch (action)
        {
            case BehaviorController.EnemyAction.Attack: AttackWithNudge(forceApproachThisBeat); break;
            default: StartCoroutine(PerformBlock()); break;
        }
    }

    private void ApplyMovement(BehaviorController.MoveIntent intent, float desiredDistance, float speedMod, bool forceApproach)
    {
        if (desiredDistance <= 0f || baseMoveSpeed <= 0f) return;

        Vector2 selfPos = transform.position;

        float toPlayerX = 0f;
        if (playerModel != null)
            toPlayerX = playerModel.transform.position.x - selfPos.x;

        float dist = Mathf.Abs(toPlayerX);
        float idealGap = Mathf.Lerp(farGap, closeGap, Mathf.InverseLerp(0.85f, 2.2f, speedMod));
        float gapError = dist - idealGap;

        if (forceApproach)
            intent = BehaviorController.MoveIntent.Approach;
        else
        {
            if (Mathf.Abs(gapError) > spacingDeadzone)
                intent = (gapError > 0f) ? BehaviorController.MoveIntent.Approach
                                                                    : BehaviorController.MoveIntent.Retreat;
            else if (intent == BehaviorController.MoveIntent.Approach || intent == BehaviorController.MoveIntent.Retreat)
                intent = (Random.value < 0.5f) ? BehaviorController.MoveIntent.StrafeLeft
                                                                                : BehaviorController.MoveIntent.StrafeRight;
        }

        float dirX = 0f;
        switch (intent)
        {
            case BehaviorController.MoveIntent.Approach: dirX = Mathf.Sign(toPlayerX); break;
            case BehaviorController.MoveIntent.Retreat: dirX = -Mathf.Sign(toPlayerX); break;
            case BehaviorController.MoveIntent.StrafeLeft: dirX = -1f; break;
            case BehaviorController.MoveIntent.StrafeRight: dirX = 1f; break;
            default: dirX = 0f; break;
        }

        float step = Mathf.Min(maxMoveDistance, desiredDistance
                                * Mathf.Max(0f, baseMoveSpeed)
                                * Mathf.Max(0f, speedMod));

        if (intent == BehaviorController.MoveIntent.Approach && dirX != 0f)
        {
            float targetGap = Mathf.Max(closeGap, attackRange - engageOvershoot);
            step = Mathf.Min(step, Mathf.Max(0f, dist - targetGap));
        }

        ComputeHorizontalBounds(out float minX, out float maxX);
        float destX = selfPos.x + dirX * step;

        destX = ClampAgainstOpponent(Mathf.Clamp(destX, minX, maxX));

        Vector2 dest = new Vector2(destX, selfPos.y);
        BeginBeatSlide(dest);
    }

    private void ComputeHorizontalBounds(out float minX, out float maxX)
    {
        var cam = Camera.main;
        if (cam == null) { minX = float.NegativeInfinity; maxX = float.PositiveInfinity; return; }

        if (cam.orthographic)
        {
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;
            float radius = GetHalfWidth() + boundsPaddingX;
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

    private void BeginBeatSlide(Vector2 dest)
    {
        if (slideRoutine != null) StopCoroutine(slideRoutine);

        float beat = (AudioSync.Instance != null) ? Mathf.Max(0.01f, AudioSync.Instance.BeatInterval) : 0.5f;
        float duration = Mathf.Clamp(beat * slideBeatFraction, slideMinDuration, 2f);

        if (animator != null) animator.SetBool("isWalking", true); 

        slideRoutine = StartCoroutine(SlideTo(dest, duration));
    }

    private static float Smoothstep01(float t)
    {
        return t * t * (3f - 2f * t);
    }

    private IEnumerator SlideTo(Vector2 target, float duration)
    {
        Vector2 start = (rb2d != null) ? rb2d.position : (Vector2)transform.position;

        if ((target - start).sqrMagnitude < 0.0001f)
        {
            if (rb2d != null) rb2d.MovePosition(target);
            else transform.position = target;
            if (animator != null) animator.SetBool("isWalking", false);
            slideRoutine = null;
            yield break;
        }

        float t = 0f;
        if (slideInFixedUpdate)
        {
            while (t < duration)
            {
                t += Time.fixedDeltaTime;
                float k = Mathf.Clamp01(t / duration);
                k = Smoothstep01(k);
                Vector2 pos = Vector2.Lerp(start, target, k);
                pos.x = ClampAgainstOpponent(pos.x);
                if (rb2d != null) rb2d.MovePosition(pos);
                else transform.position = pos;
                yield return new WaitForFixedUpdate();
            }
        }
        else
        {
            while (t < duration)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / duration);
                k = Smoothstep01(k);
                Vector2 pos = Vector2.Lerp(start, target, k);
                pos.x = ClampAgainstOpponent(pos.x);
                if (rb2d != null) rb2d.MovePosition(pos);
                else transform.position = pos;
                yield return null;
            }
        }

        target.x = ClampAgainstOpponent(target.x);
        if (rb2d != null) rb2d.MovePosition(target);
        else transform.position = target;

        if (animator != null) animator.SetBool("isWalking", false); 

        slideRoutine = null;
    }

    private void AttackWithNudge(bool committed)
    {
        if (committed && playerModel != null)
        {
            var self = transform.position;
            var player = playerModel.transform.position;
            float dirX = Mathf.Sign(player.x - self.x);
            float nudge = Mathf.Min(0.10f, Mathf.Max(0f, Mathf.Abs(player.x - self.x) - closeGap));
            ComputeHorizontalBounds(out float minX, out float maxX);
            Vector2 dest = new Vector2(ClampAgainstOpponent(Mathf.Clamp(self.x + dirX * nudge, minX, maxX)), self.y);
            if (rb2d != null) rb2d.MovePosition(dest); else transform.position = dest;
        }
        Attack();
    }

    private void OnBeatAttack()
    {
        if (!canAct || playerModel == null) return;
        List<string> recentMoves = playerModel.GetLastNMoves(moveHistoryCount);
        int attacks = recentMoves.FindAll(m => m == "attack").Count;
        int blocks = recentMoves.FindAll(m => m == "block").Count;
        if (attacks > blocks)
        {
            StartCoroutine(PerformBlock());
        }
        else
        {
            Attack();
        }
    }

    private IEnumerator PerformBlock()
    {
        isBlocking = true;

        if (spriteRenderer != null) spriteRenderer.color = Color.gray;

        yield return new WaitForSeconds(0.2f);

        isBlocking = false;

        if (spriteRenderer != null) spriteRenderer.color = originalColor;
    }
}
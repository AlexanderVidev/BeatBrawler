using UnityEngine;
using System.Collections;

public enum Team { Player, Enemy }

public abstract class Fighter : MonoBehaviour
{
    [Header("Fighter")]
    public Team team;
    public Health health;
    public Transform spriteRoot;
    public Transform attackOrigin;

    [Range(0f, 1f)] public float blockDamageFactor = 0.2f;

    [Header("Facing")]
    public Transform opponent;          // set by GameManager
    public bool autoFaceOpponent = true;

    protected bool isBlocking;
    internal const float PerfectWindow = .075f;
    private bool perfectGuard;
    private int? preciseBeat;

    protected void SampleGuardPress(AudioSync clock)
    {
        if (clock && clock.TryGetInputBeat(PerfectWindow, out int beat)) preciseBeat = beat;
    }

    internal void ClearPrecision() => preciseBeat = null;
    protected bool HasPrecisePress(int beat) => preciseBeat == beat;
    protected bool canAct = true;
    public bool CanAct => canAct;
    internal bool CanCommitAction => canAct && !isBlocking && !Airborne && !Charging;
    // One full beat without another normal strike. Guard and footwork remain available.
    internal const int NormalRecoveryBeats = 1;
    int lastStrikeBeat = -100, lastRecoveryBeats = NormalRecoveryBeats;
    int chargeBeat = -1;
    internal bool Charging => chargeBeat >= 0;
    internal int ChargeBeat => chargeBeat;
    internal const int HeavyRecoveryBeats = 2;
    internal bool TryBeginCharge(int beat, int recovery = NormalRecoveryBeats)
    {
        if (beat < 0 || !attackOrigin || !CanStrikeOnBeat(beat,recovery)) return false;
        chargeBeat = beat;
        if (view) view.ChargeStarted();
        CombatAudio.Emit(CombatCue.Charge);
        return true;
    }
    internal bool ReleaseCharge(int beat, int baseDamage, Vector2 size, Vector2 offset)
    {
        int age = beat-chargeBeat;
        if (!Charging || age < 1 || age > 2 || !canAct || GuardActive || Airborne || SwingActive)
            return false;
        chargeBeat = -1;
        AutoFaceToOpponent();
        offset.x = Mathf.Abs(offset.x)*FacingSign;
        MarkStrikeBeat(beat,HeavyRecoveryBeats);
        SpawnHitbox(Mathf.RoundToInt(baseDamage*(age==1 ? 1.6f : 2.2f)),.12f,size,offset,true);
        return true;
    }
    internal void ExpireCharge(int beat)
    {
        if (Charging && beat >= chargeBeat+2) CancelCharge();
    }
    internal virtual void CancelCharge()
    {
        if (!Charging) return;
        chargeBeat = -1;
        if (view) view.ChargeCanceled();
        CombatAudio.Emit(CombatCue.ChargeCancel);
    }
    internal bool StrikeRecoveredForBeat(int beat, int recoveryBeats = NormalRecoveryBeats) =>
        beat < 0 || beat > lastStrikeBeat + Mathf.Max(recoveryBeats,lastRecoveryBeats);
    internal bool CanStrikeOnBeat(int beat, int recoveryBeats = NormalRecoveryBeats) =>
        CanCommitAction && !SwingActive && StrikeRecoveredForBeat(beat,recoveryBeats);
    protected void MarkStrikeBeat(int beat, int recovery = NormalRecoveryBeats) { if (beat >= 0) { lastStrikeBeat = beat; lastRecoveryBeats = recovery; } }
    internal virtual float MovementX => transform.position.x;
    protected bool facingRight = true;
    protected Animator animator; // <-- ADDED
    private Collider2D bodyCollider;

    private Coroutine activeFlashCoroutine;
    protected SpriteRenderer spriteRenderer;
    protected Color originalColor;
    private Vector3 startPosition;
    protected CombatView view;
    internal bool GuardActive => isBlocking;
    JumpArc flight;
    float flightHeight, landingUntil, jumpReadyAt, reactionUntil;
    Rigidbody2D movementBody;
    internal bool HitReaction => Time.time < reactionUntil;
    AttackHitbox activeStrike;
    internal bool Airborne => flight.Airborne;
    internal bool Rising => flight.Rising;
    internal bool Landing => !Airborne && Time.time < landingUntil;
    internal bool SwingActive => activeStrike && activeStrike.gameObject.activeSelf;
    internal float BodyRadius => bodyCollider ? bodyCollider.bounds.extents.x +
        Mathf.Abs(transform.TransformVector(bodyCollider.offset).x) : 0f;
    protected float EdgePadding(float minimum) =>
        HorizontalContact.EdgePadding(BodyRadius,minimum,view && view.HasReplacementArt);

    internal bool TryJump()
    {
        if (!CanCommitAction || HitReaction || SwingActive || Landing || Time.time < jumpReadyAt || Time.timeScale <= 0 ||
            (AudioSync.Instance && AudioSync.Instance.IsPaused) ||
            (this is ReactiveEnemyController ai && (ai.WindingUp || ai.CounterWindow))) return false;
        if (!flight.Begin()) return false;
        flightHeight = 0;
        SetHorizontalPosition(MovementX);
        ClearPrecision();
        if (this is PlayerController player) { player.ClearBufferedInput(); player.CancelCharge(); }
        return true;
    }

    protected virtual void FixedUpdate()
    {
        if (!canAct || Time.timeScale <= 0) return;
        if (Airborne)
        {
            flightHeight = flight.Advance(Time.fixedDeltaTime);
            if (!Airborne) landingUntil = Time.time + .08f;
        }
        // One height reference for movement, flight, and landing. Never sample
        // a potentially stale transform as a new floor when starting a jump.
        float y = startPosition.y + flightHeight;
        if (Mathf.Abs(transform.position.y - y) > .0001f ||
            (movementBody && Mathf.Abs(movementBody.position.y - y) > .0001f))
            SetHorizontalPosition(MovementX);
    }

    protected void SetHorizontalPosition(float x)
    {
        // Both axes are committed together; frame-based footwork must not
        // overwrite the height written by a fixed physics update.
        Vector3 position = new Vector3(x, startPosition.y + flightHeight, transform.position.z);
        if (movementBody) movementBody.position = position;
        transform.position = position;
    }

    protected virtual void LateUpdate()
    {
        if (canAct) AutoFaceToOpponent();
    }

    internal void ShowMiss() { if (canAct && view) view.Miss(); }

    protected virtual void Awake()
    {
        if (health == null) health = GetComponent<Health>();
        if (health != null) health.onDeath += OnDeath;

        if (spriteRoot != null)
        {
            spriteRenderer = spriteRoot.GetComponent<SpriteRenderer>();
            animator = spriteRoot.GetComponent<Animator>(); // <-- ADDED
            if (spriteRenderer != null) originalColor = spriteRenderer.color;
        }
        bodyCollider = GetComponent<Collider2D>();
        movementBody = GetComponent<Rigidbody2D>();
        if (movementBody) movementBody.interpolation = RigidbodyInterpolation2D.None;
        startPosition = transform.position;
        if (spriteRenderer && spriteRoot != transform)
        {
            view = gameObject.AddComponent<CombatView>();
            view.Bind(this, spriteRenderer, animator);
        }
    }

    protected virtual void OnDestroy()
    {
        if (health != null) health.onDeath -= OnDeath;
    }

    public void ResetFighter()
    {
        SetCanAct(false);
        if (view) view.ResetView();
        if (health != null) health.HealFull();
        transform.position = startPosition;
        if (TryGetComponent<Rigidbody2D>(out var body))
        {
            body.position = startPosition;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0;
        }
        AutoFaceToOpponent();
        SetCanAct(true);
    }

    public void SetCanAct(bool state)
    {
        canAct = state;
        if (state)
        {
            // Only the two body colliders pass through. Attack triggers remain independent.
            if (bodyCollider && opponent && opponent.TryGetComponent<Collider2D>(out var otherBody))
                Physics2D.IgnoreCollision(bodyCollider,otherBody,true);
            return;
        }
        flight = default;
        flightHeight = 0;
        SetHorizontalPosition(MovementX);
        landingUntil = 0;
        activeStrike = null;
        jumpReadyAt = reactionUntil = 0;
        lastStrikeBeat = -100;
        lastRecoveryBeats = NormalRecoveryBeats;
        chargeBeat = -1;
        perfectGuard = false;
        ClearPrecision();
        StopAllCoroutines();
        activeFlashCoroutine = null;
        isBlocking = false;
        if (spriteRenderer != null) spriteRenderer.color = originalColor;
        if (animator != null) animator.SetBool("isWalking", false);
        if (TryGetComponent<Rigidbody2D>(out var body))
        {
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0;
        }
        foreach (var hitbox in GetComponentsInChildren<AttackHitbox>())
        {
            hitbox.gameObject.SetActive(false);
            Destroy(hitbox.gameObject);
        }
        ClearRoundState();
    }

    protected virtual void ClearRoundState() { }

    public virtual void ReceiveHit(int damage)
    {
        if (health == null || health.currentHealth<=0 || !canAct || damage<=0) return;
        int final = isBlocking && perfectGuard ? 0 : isBlocking ? Mathf.RoundToInt(damage * blockDamageFactor) : damage;
        int removed = Mathf.Min(final, health.currentHealth);
        // Grounded stagger affects footwork only. Never erase a beat or trade.
        if (!isBlocking && removed > 0 && !Airborne) { reactionUntil = Time.time + .09f; CancelCharge(); }
        if (view) view.Impact(isBlocking, removed, isBlocking && perfectGuard);
        var match=GameManager.Instance;
        if(match) match.RecordImpact(this,removed,isBlocking,isBlocking && perfectGuard);
        CombatAudio.Emit(isBlocking && perfectGuard ? CombatCue.PerfectBlock :
            isBlocking ? CombatCue.Block : CombatCue.Hit);
        health.TAKE(final);
    }

    protected IEnumerator GuardForBeat(float maximumDuration, bool precise = false)
    {
        perfectGuard = precise;
        isBlocking = true;
        if (view) view.Guard();
        float interval = AudioSync.Instance != null ? AudioSync.Instance.BeatInterval : 0f;
        float duration = interval > 0f ? Mathf.Min(maximumDuration, interval * 0.9f) : maximumDuration;
        yield return new WaitForSeconds(duration);
        perfectGuard = false;
        isBlocking = false;
        if (spriteRenderer != null) spriteRenderer.color = originalColor;
    }

    public void PerformFlash(Color color, float duration)
    {
        if (spriteRenderer == null || PresentationSettings.ReducedEffects) return;
        if (activeFlashCoroutine != null) StopCoroutine(activeFlashCoroutine);
        activeFlashCoroutine = StartCoroutine(FlashColorCoroutine(color, duration));
    }

    private IEnumerator FlashColorCoroutine(Color color, float duration)
    {
        spriteRenderer.color = Color.Lerp(originalColor,color,.26f);
        yield return new WaitForSeconds(duration);
        spriteRenderer.color = isBlocking ? Color.gray : originalColor;
        activeFlashCoroutine = null;
    }

    protected void Face(float dx)
    {
        if (dx == 0) return;
        bool wantRight = dx > 0;
        if (facingRight != wantRight || (spriteRoot && Mathf.Sign(spriteRoot.localScale.x) != Mathf.Sign(dx)))
        {
            facingRight = wantRight;
            if (spriteRoot != null)
            {
                Vector3 s = spriteRoot.localScale;
                s.x = Mathf.Abs(s.x) * (facingRight ? 1 : -1);
                spriteRoot.localScale = s;
            }
        }
        // Origins are siblings of the sprite, so flipping the sprite alone does not mirror them.
        if (attackOrigin != null && attackOrigin.parent == transform)
        {
            Vector3 origin = attackOrigin.localPosition;
            origin.x = Mathf.Abs(origin.x) * (facingRight ? 1 : -1);
            attackOrigin.localPosition = origin;
        }
    }

    protected void AutoFaceToOpponent()
    {
        if (SwingActive || !autoFaceOpponent || opponent == null) return;
        var other = opponent.GetComponent<Fighter>();
        float dx = (other != null ? other.MovementX : opponent.position.x) - MovementX;
        Face(HorizontalContact.Facing(dx,facingRight ? 1 : -1));
    }

    internal void ShapeStrike(ref Vector2 size, ref Vector2 offset)
    {
        if (!attackOrigin || attackOrigin.parent != transform) return;
        float extension = HorizontalContact.InnerExtension(attackOrigin.localPosition.x,offset.x,size.x);
        offset.x -= Mathf.Sign(offset.x)*extension*.5f;
        size.x += extension;
    }

    internal int FacingSign => facingRight ? 1 : -1;
    internal bool PerfectActive => isBlocking && perfectGuard;

    protected AttackHitbox SpawnHitbox(int damage, float lifetime, Vector2 size, Vector2 localOffset, bool heavy = false)
    {
        if (view) view.Strike(heavy);
        CombatAudio.Emit(heavy ? CombatCue.HeavySwing : CombatCue.Swing);
        var go = new GameObject("Hitbox");
        var hb = go.AddComponent<AttackHitbox>();
        activeStrike = hb;
        jumpReadyAt = Time.time + Mathf.Max(lifetime,.27f);
        ShapeStrike(ref size, ref localOffset);
        hb.Initialize(this, damage, lifetime, size, localOffset,heavy);
        return hb;
    }

    protected virtual void OnDeath()
    {
        SetCanAct(false);
        if (view) view.Knockout();
        CombatAudio.Emit(CombatCue.Knockout);
        GameManager.Instance?.ReportKO(this);
    }
}

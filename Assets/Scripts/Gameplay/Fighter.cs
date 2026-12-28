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
    internal bool CanCommitAction => canAct && !isBlocking;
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
    // The full replacement attack silhouettes extend beyond the body colliders.
    internal float VisualMargin => view && view.HasReplacementArt ? 4f : 0f;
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
        if (state) return;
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
        if (health == null || !canAct) return;
        int final = isBlocking && perfectGuard ? 0 : isBlocking ? Mathf.RoundToInt(damage * blockDamageFactor) : damage;
        int removed = Mathf.Min(final, health.currentHealth);
        if (view) view.Impact(isBlocking, removed, isBlocking && perfectGuard);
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
        if (facingRight != wantRight)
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

    protected float ClampAgainstOpponent(float proposedX)
    {
        if (opponent == null || bodyCollider == null) return proposedX;
        var other = opponent.GetComponent<Collider2D>();
        if (other == null) return proposedX;
        // A Transform can move many times before Physics2D publishes new world bounds.
        // Body offsets are local geometry for the symmetric collider shapes used by the fighters.
        if (!HasSymmetricBody(bodyCollider) || !HasSymmetricBody(other))
            Physics2D.SyncTransforms();

        var otherFighter = opponent.GetComponent<Fighter>();
        float otherX = otherFighter != null ? otherFighter.MovementX : opponent.position.x;
        return HorizontalContact.Clamp(proposedX, MovementX,
            BodyCenterOffset(bodyCollider), bodyCollider.bounds.extents.x,
            otherX, BodyCenterOffset(other), other.bounds.extents.x);
    }

    private static bool HasSymmetricBody(Collider2D body) =>
        body is BoxCollider2D || body is CircleCollider2D || body is CapsuleCollider2D;

    private static float BodyCenterOffset(Collider2D body) => HasSymmetricBody(body)
        ? body.transform.TransformVector(body.offset).x
        : body.bounds.center.x - body.transform.position.x;

    protected void AutoFaceToOpponent()
    {
        if (!autoFaceOpponent || opponent == null) return;
        var other = opponent.GetComponent<Fighter>();
        float dx = (other != null ? other.MovementX : opponent.position.x) - MovementX;
        if (Mathf.Abs(dx) > 0.0001f) Face(dx);
    }

    protected AttackHitbox SpawnHitbox(int damage, float lifetime, Vector2 size, Vector2 localOffset)
    {
        if (view) view.Strike();
        CombatAudio.Emit(CombatCue.Swing);
        var go = new GameObject("Hitbox");
        var hb = go.AddComponent<AttackHitbox>();
        hb.Initialize(this, damage, lifetime, size, localOffset);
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
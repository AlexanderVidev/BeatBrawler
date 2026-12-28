using UnityEngine;

public class PlayerController : Fighter
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Arena Bounds")]
    public bool clampToCamera = true;
    public float clampPadding = 0.5f;
    public float minX = -8f;
    public float maxX = 8f;

    [Header("Combat")]
    public int attackDamage = 10;
    public Vector2 hitboxSize = new Vector2(1.2f, 1.0f);
    public Vector2 hitboxOffset = new Vector2(0.8f, 0f);
    public float timingRange = 0.25f;
    [Min(0f)] public float inputLeadSeconds = 0.20f;

    [Header("AI Tracking")]
    public PlayerModel playerModel;

    internal System.Func<(float Horizontal, bool Attack, bool Guard)> ReadInput { get; set; } = ReadLiveInput;

    internal System.Func<bool> GuardPressed { get; set; } = () => Input.GetKeyDown(KeyCode.K);
    private CombatAction bufferedAction;
    private int? bufferedBeatIndex;

    private Camera cam;
    internal CombatAction QueuedAction => bufferedBeatIndex.HasValue ? bufferedAction : CombatAction.Idle;
    internal float EffectiveClampPadding => EdgePadding(clampPadding);
    internal System.Func<bool> JumpPressed { get; set; } = () => Input.GetKeyDown(KeyCode.Space);

    protected override void Awake()
    {
        base.Awake();
        cam = Camera.main;
    }

    void OnEnable() { AudioSync.OnBeat += OnBeat; }
    void OnDisable() { AudioSync.OnBeat -= OnBeat; }

    internal void OnBeat()
    {
        if (!canAct) return;
        int beat = AudioSync.Instance != null ? AudioSync.Instance.CurrentBeatIndex : -1;
        var action = bufferedAction;
        var target = bufferedBeatIndex;
        bool precise = HasPrecisePress(beat);
        ClearBufferedInput();
        if (!CanCommitAction || (target.HasValue && beat != target.Value)) action = CombatAction.Idle;

        if (action == CombatAction.Attack) Attack();
        else if (action == CombatAction.Guard) StartCoroutine(GuardForBeat(timingRange, precise));
        if (playerModel != null) playerModel.ObserveBeat(beat, action);
    }

    internal void ClearBufferedInput()
    {
        ClearPrecision();
        bufferedAction = CombatAction.Idle;
        bufferedBeatIndex = null;
    }

    protected override void ClearRoundState()
    {
        ClearBufferedInput();
        if (playerModel != null) playerModel.ClearHistory();
    }

    void Update()
    {
        var audio = AudioSync.Instance;
        if (!canAct || (audio != null && audio.IsPaused)) return;

        var (horizontal, attack, guard) = ReadInput();
        MoveHorizontally(horizontal, Time.deltaTime);
        // Jump wins simultaneous input. Attacks and guards require a grounded fighter.
        if (JumpPressed() && TryJump()) return;
        if (Airborne) return;
        if (guard && GuardPressed()) SampleGuardPress(audio);
        if ((attack || guard) && audio != null && audio.TryGetInputBeat(inputLeadSeconds, out int beatIndex))
            BufferCombatInput(attack, guard, beatIndex);
        else if (attack && audio && audio.IsPlaying && view)
            view.OffBeat();
    }

    private static (float Horizontal, bool Attack, bool Guard) ReadLiveInput() =>
        (Input.GetAxisRaw("Horizontal"), Input.GetKeyDown(KeyCode.J), Input.GetKey(KeyCode.K));

    internal void MoveHorizontally(float direction, float deltaTime)
    {
        if (!canAct) return;
        if (animator != null)
            animator.SetBool("isWalking", direction != 0f);

        float dx = HitReaction ? 0 : direction * moveSpeed * deltaTime;
        float left = minX;
        float right = maxX;
        if (clampToCamera && cam != null)
        {
            float halfW = cam.orthographicSize * cam.aspect;
            left = cam.transform.position.x - halfW + EffectiveClampPadding;
            right = cam.transform.position.x + halfW - EffectiveClampPadding;
        }
        float currentX = transform.position.x;
        float nextX = HorizontalContact.ClampToArena(currentX, currentX + dx, left, right);
        dx = nextX - currentX;
        if (dx != 0f) transform.Translate(Vector3.right * dx, Space.World);

        AutoFaceToOpponent();
    }

    internal void BufferCombatInput(bool attackPressed, bool blockPressed, int? beatIndex = null)
    {
        if (!canAct || Airborne || (!attackPressed && !blockPressed)) return;
        // Latest input wins; block wins if both are pressed in the same frame.
        if (!blockPressed) ClearPrecision();
        bufferedAction = blockPressed ? CombatAction.Guard : CombatAction.Attack;
        bufferedBeatIndex = beatIndex;
    }

    void Attack()
    {
        AutoFaceToOpponent();
        PerformFlash(Color.yellow, 0.1f); 

        Vector2 off = hitboxOffset;
        off.x = Mathf.Abs(off.x) * (facingRight ? 1 : -1);
        SpawnHitbox(attackDamage, 0.12f, hitboxSize, off);

    }
}

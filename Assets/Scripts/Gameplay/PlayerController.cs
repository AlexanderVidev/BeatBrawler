using UnityEngine;
using System.Collections;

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

    [Header("AI Tracking")]
    public PlayerModel playerModel;

    private enum BufferedAction { None, Attack, Block }
    private BufferedAction bufferedAction;

    private Camera cam;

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
        var action = bufferedAction;
        bufferedAction = BufferedAction.None;
        if (action == BufferedAction.Attack && !isBlocking) Attack();
        else if (action == BufferedAction.Block && !isBlocking) StartCoroutine(BlockForBeat());
    }

    protected override void ClearRoundState()
    {
        bufferedAction = BufferedAction.None;
        if (playerModel != null) playerModel.ClearHistory();
    }

    void Update()
    {
        if (!canAct) return;

        MoveHorizontally(Input.GetAxisRaw("Horizontal"), Time.deltaTime);
        BufferCombatInput(Input.GetKeyDown(KeyCode.J), Input.GetKeyDown(KeyCode.K));
    }

    internal void MoveHorizontally(float direction, float deltaTime)
    {
        if (!canAct) return;
        if (animator != null)
            animator.SetBool("isWalking", direction != 0f);

        float dx = direction * moveSpeed * deltaTime;
        float left = minX;
        float right = maxX;
        if (clampToCamera && cam != null)
        {
            float halfW = cam.orthographicSize * cam.aspect;
            left = cam.transform.position.x - halfW + clampPadding;
            right = cam.transform.position.x + halfW - clampPadding;
        }
        float nextX = ClampAgainstOpponent(Mathf.Clamp(transform.position.x + dx, left, right));
        dx = nextX - transform.position.x;
        if (dx != 0f) transform.Translate(Vector3.right * dx, Space.World);

        AutoFaceToOpponent();
    }

    internal void BufferCombatInput(bool attackPressed, bool blockPressed)
    {
        if (!canAct) return;
        // Latest input wins; block wins if both are pressed in the same frame.
        if (blockPressed)
            bufferedAction = BufferedAction.Block;
        else if (attackPressed)
            bufferedAction = BufferedAction.Attack;
    }

    private IEnumerator BlockForBeat()
    {
        isBlocking = true;

        if (spriteRenderer != null)
            spriteRenderer.color = Color.gray;

        if (playerModel != null)
            playerModel.RecordMove("block");

        yield return new WaitForSeconds(Mathf.Min(timingRange, AudioSync.Instance != null ? AudioSync.Instance.BeatInterval * 0.9f : timingRange));

        isBlocking = false;

        // **MODIFIED:** Restore original color
        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;
    }

    void Attack()
    {

        PerformFlash(Color.yellow, 0.1f); 

        Vector2 off = hitboxOffset;
        off.x = Mathf.Abs(off.x) * (facingRight ? 1 : -1);
        SpawnHitbox(attackDamage, 0.12f, hitboxSize, off);

        if (playerModel != null) playerModel.RecordMove("attack");
    }
}
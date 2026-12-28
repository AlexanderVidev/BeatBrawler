using UnityEngine;

public class EnemyController : Fighter
{
    [Header("Combat")]
    public int attackDamage = 10;
    public Vector2 hitboxSize = new Vector2(1.2f, 1.0f);
    public Vector2 hitboxOffset = new Vector2(0.8f, 0f);

    private Vector2 AttackOffset => new Vector2(
        Mathf.Abs(hitboxOffset.x) * (facingRight ? 1 : -1), hitboxOffset.y);

    protected void Attack()
    {
        AutoFaceToOpponent();
        PerformFlash(Color.red, 0.1f);
        SpawnHitbox(attackDamage, 0.12f, hitboxSize, AttackOffset);
    }

    protected float PreferredAttackDistance => attackOrigin != null
        ? Mathf.Abs(attackOrigin.TransformPoint(AttackOffset).x - transform.position.x) : 0f;

    internal bool IsInsideAttackCenter() =>
        opponent != null && Mathf.Abs(opponent.position.x - MovementX) < PreferredAttackDistance;

    internal bool CanReachOpponent()
    {
        if (attackOrigin == null || opponent == null || !opponent.TryGetComponent<Collider2D>(out var collider))
            return false;

        AutoFaceToOpponent();
        Vector2 offset = AttackOffset, size = hitboxSize;
        ShapeStrike(ref size,ref offset);
        Vector2 center = attackOrigin.TransformPoint(offset);
        Vector2 halfSize = Vector2.Scale(size * 0.5f, attackOrigin.lossyScale);
        var bounds = collider.bounds;
        return Mathf.Abs(center.x - bounds.center.x) < Mathf.Abs(halfSize.x) + bounds.extents.x &&
               Mathf.Abs(center.y - bounds.center.y) < Mathf.Abs(halfSize.y) + bounds.extents.y;
    }

    void Update()
    {
        AutoFaceToOpponent();
    }
}

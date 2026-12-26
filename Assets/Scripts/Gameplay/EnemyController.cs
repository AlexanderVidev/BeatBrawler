using UnityEngine;

public class EnemyController : Fighter
{
    [Header("Combat")]
    public int attackDamage = 10;
    public Vector2 hitboxSize = new Vector2(1.2f, 1.0f);
    public Vector2 hitboxOffset = new Vector2(0.8f, 0f);

    protected void Attack()
    {
        PerformFlash(Color.red, 0.1f); // Enemy flashes red on attack

        Vector2 off = hitboxOffset;
        off.x = Mathf.Abs(off.x) * (facingRight ? 1 : -1);
        SpawnHitbox(attackDamage, 0.12f, hitboxSize, off);
    }

    void Update()
    {
        AutoFaceToOpponent();
    }
}
using UnityEngine;
using System.Collections.Generic;

public class AttackHitbox : MonoBehaviour
{
    private Fighter owner;
    private int damage;
    private float ttl;
    private BoxCollider2D col;
    private readonly HashSet<Fighter> hitSet = new HashSet<Fighter>();

    public void Initialize(Fighter owner, int damage, float lifetime, Vector2 size, Vector2 localOffset)
    {
        this.owner = owner;
        this.damage = damage;
        this.ttl = lifetime;

        transform.SetParent(owner.attackOrigin, worldPositionStays: false);
        transform.localPosition = new Vector3(localOffset.x, localOffset.y, 0f);

        var rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        col = gameObject.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = size;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (BehaviorController.TraceEnabled && owner.opponent)
            BehaviorController.TraceStrike(owner,owner.opponent.GetComponent<Fighter>(),col.bounds,"onset");
#endif
        Destroy(gameObject, ttl);
    }

    private void OnDestroy()
    {
        if (!owner || !owner.CanAct || !gameObject.activeSelf || hitSet.Count != 0) return;
        owner.ShowMiss();
        if (owner.TryGetComponent<BehaviorController>(out var brain)) brain.RecordStrike(false);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (BehaviorController.TraceEnabled && owner.opponent && col)
            BehaviorController.TraceStrike(owner,owner.opponent.GetComponent<Fighter>(),col.bounds,"whiff");
#endif
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (owner == null || !owner.CanAct) return;
        var f = other.GetComponentInParent<Fighter>();
        if (f == null || !f.CanAct || f == owner || f.team == owner.team) return;
        if (hitSet.Contains(f)) return;

        hitSet.Add(f);
        if (owner.TryGetComponent<BehaviorController>(out var brain)) brain.RecordStrike(true);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        BehaviorController.TraceStrike(owner,f,col.bounds,
            f.PerfectActive ? "perfect" : f.GuardActive ? "blocked" : "hit");
#endif
        if (f.GuardActive && f.TryGetComponent<BehaviorController>(out var defender))
            defender.RecordBlock();
        f.ReceiveHit(damage);
    }
}

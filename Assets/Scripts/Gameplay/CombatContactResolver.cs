using System.Collections.Generic;
using UnityEngine;

// Physics callbacks collect confirmed contacts. Drain before combat updates or the next
// physics step, so two already-confirmed lethal strikes cannot depend on callback order.
[DefaultExecutionOrder(-200)]
internal sealed class CombatContactResolver : MonoBehaviour
{
    readonly List<(Fighter target,int damage)> pending=new();
    GameManager match;
    internal void Bind(GameManager owner) { match=owner; }
    internal void Enqueue(Fighter target,int damage) { pending.Add((target,damage)); }
    internal void Clear() { pending.Clear(); }
    void FixedUpdate() => Flush();
    void Update() => Flush();
    internal void Flush()
    {
        if(pending.Count==0) return;
        if(!match || !match.isActiveAndEnabled) { Clear(); return; }
        match.BeginContacts();
        try
        {
            foreach(var contact in pending)
                if(contact.target && contact.target.CanAct) contact.target.ReceiveHit(contact.damage);
        }
        finally { Clear(); match.EndContacts(); }
    }
}

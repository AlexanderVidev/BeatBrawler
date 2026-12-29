internal static class HorizontalContact
{
    // Expand only the inner edge towards the owner. Keep the far edge unchanged.
    internal static float InnerExtension(float origin, float offset, float width) =>
        System.Math.Max(0f,System.Math.Abs(origin)+System.Math.Abs(offset)-width*.5f-.35f);

    internal static float ClampToArena(float current, float proposed, float left, float right)
    {
        // The camera can narrow around a fighter. Block outward motion and let input bring
        // the fighter back inside, without turning the viewport change into movement.
        if (proposed > current) return System.Math.Max(current, System.Math.Min(proposed, right));
        if (proposed < current) return System.Math.Min(current, System.Math.Max(proposed, left));
        return current;
    }

    // Body extent plus a small allowance for the standing stance. Never use slash width.
    internal static float EdgePadding(float bodyRadius, float minimum, bool stagedArt) =>
        System.Math.Max(bodyRadius, System.Math.Max(minimum, stagedArt ? 1.05f : 0f));

    internal static int Facing(float delta, int previous) =>
        System.Math.Abs(delta) <= .0001f ? previous : delta > 0 ? 1 : -1;
}

// A deterministic flight curve. Height is always relative to the fighter's spawn floor.
internal struct JumpArc
{
    internal const float Duration = .62f;
    internal const float Apex = 2.15f;
    float elapsed;
    internal bool Airborne { get; private set; }
    internal bool Rising => Airborne && elapsed < Duration*.5f;

    internal bool Begin()
    {
        if (Airborne) return false;
        elapsed = 0;
        Airborne = true;
        return true;
    }

    internal float Advance(float seconds)
    {
        if (!Airborne) return 0;
        elapsed += System.Math.Max(0,seconds);
        if (elapsed >= Duration) { Airborne = false; return 0; }
        float phase = elapsed / Duration;
        return 4*Apex*phase*(1-phase);
    }
}

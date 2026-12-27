internal static class HorizontalContact
{
    internal static float ClampToArena(float current, float proposed, float left, float right)
    {
        // The camera can narrow around a fighter. Block outward motion and let input bring
        // the fighter back inside, without turning the viewport change into movement.
        if (proposed > current) return System.Math.Max(current, System.Math.Min(proposed, right));
        if (proposed < current) return System.Math.Min(current, System.Math.Max(proposed, left));
        return current;
    }

    internal static float Clamp(float proposed, float self, float selfCenterOffset, float selfHalfWidth,
        float other, float otherCenterOffset, float otherHalfWidth)
    {
        float selfCenter = self + selfCenterOffset;
        float otherCenter = other + otherCenterOffset;
        float gap = selfHalfWidth + otherHalfWidth + 0.02f;
        float limit = otherCenter - selfCenterOffset;
        // Preserve the fighters' order, while allowing retreat from an existing overlap.
        if (selfCenter < otherCenter || (selfCenter == otherCenter && self <= other))
            return System.Math.Min(proposed, System.Math.Max(self, limit - gap));
        return System.Math.Max(proposed, System.Math.Min(self, limit + gap));
    }
}

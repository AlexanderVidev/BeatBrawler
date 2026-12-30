// Default prompt labels only. Unity owns key capture and persistence.
internal static class Bindings
{
    static readonly string[] Labels = { "A", "D", "SPACE", "J", "H", "K", "ESC" };
    internal static string Name(int action) => Labels[action];
}

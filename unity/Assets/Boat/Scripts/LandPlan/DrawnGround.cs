// The near ground drawn in tiles (C174): a big island's grid of n by n points cut into square tiles of at most Quads quads a side, neighbours sharing their edge row of points, so each tile is culled on its own from the view and from each shadow.
public static class DrawnGround
{
    public const int Quads = 128;

    public static int Across(int n) => (n - 1 + Quads - 1) / Quads;

    public static (int from, int to) Span(int n, int k) => (k * Quads, System.Math.Min((k + 1) * Quads, n - 1));
}

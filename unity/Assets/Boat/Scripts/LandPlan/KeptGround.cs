using UnityEngine;

// Ground kept clear (C66): a mask over a part of an island in its own frame, a byte a cell, marked by rectangles (a great city's buildings and the ground just round them, CityBare); Kept reads it as the grass's shader samples it (between the cells' corners, over a half), so the plants, the rocks and the grass keep off the same ground.
public sealed class KeptGround
{
    public readonly Vector2 from;
    public readonly float cell;
    public readonly int wide, deep;
    public readonly byte[] cells;

    public KeptGround(Vector2 lo, Vector2 hi, float cell)
    {
        this.cell = cell;
        from = lo - Vector2.one * (cell * 2f);
        wide = Mathf.CeilToInt((hi.x - lo.x) / cell) + 4;
        deep = Mathf.CeilToInt((hi.y - lo.y) / cell) + 4;
        cells = new byte[wide * deep];
    }

    KeptGround(KeptGround of) => (cell, from, wide, deep, cells) = (of.cell, of.from, of.wide, of.deep, (byte[])of.cells.Clone());

    public KeptGround Again() => new(this);

    public void Mark(Vector2 mid, Vector2 front, float across, float along)
    {
        front = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        float r = Mathf.Sqrt(across * across + along * along) * 0.5f + cell;
        int x0 = Mathf.Max(0, Mathf.FloorToInt((mid.x - r - from.x) / cell)), x1 = Mathf.Min(wide - 1, Mathf.CeilToInt((mid.x + r - from.x) / cell));
        int z0 = Mathf.Max(0, Mathf.FloorToInt((mid.y - r - from.y) / cell)), z1 = Mathf.Min(deep - 1, Mathf.CeilToInt((mid.y + r - from.y) / cell));
        for (int z = z0; z <= z1; z++)
            for (int x = x0; x <= x1; x++)
            {
                var d = from + new Vector2(x * cell, z * cell) - mid;
                if (Mathf.Abs(Vector2.Dot(d, side)) <= across * 0.5f && Mathf.Abs(Vector2.Dot(d, front)) <= along * 0.5f) cells[z * wide + x] = 255;
            }
    }

    float At(int x, int z) => x < 0 || z < 0 || x >= wide || z >= deep ? 0f : cells[z * wide + x] / 255f;

    public float Sampled(Vector2 local)
    {
        float fx = (local.x - from.x) / cell, fz = (local.y - from.y) / cell;
        int x = Mathf.FloorToInt(fx), z = Mathf.FloorToInt(fz);
        float u = fx - x, v = fz - z;
        return Mathf.Lerp(Mathf.Lerp(At(x, z), At(x + 1, z), u), Mathf.Lerp(At(x, z + 1), At(x + 1, z + 1), u), v);
    }

    public bool Kept(Vector2 local) => Sampled(local) > 0.5f;
}

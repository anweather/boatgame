using UnityEngine;

// Farmland laid over an island's gentle ground (D30): round a farmstead or a market town, plots of a few tens of metres, set at a slant to each other and bent a little so no two rows line up, each its own crop (wheat, barley, green crop, ploughed earth, hay, flax), with a hedgerow along every edge. The patch's edge is ragged, and fields stop where the ground grows steep or turns to beach.
public sealed class FieldPatch
{
    public const float SteepestField = 0.3f, HedgeWidth = 1.4f;

    public Vector2 at;
    public float radius, plotLong = 46f, plotShort = 28f, turn, hole;
    public int seed;
    public Hinterland only;

    float Ragged(Vector2 p)
    {
        var d = p - at;
        float a = Mathf.Atan2(d.y, d.x);
        return radius * (1f + 0.22f * Mathf.Sin(a * 3f + seed % 7) + 0.12f * Mathf.Sin(a * 7f + seed % 13));
    }

    public bool Holds(Vector2 p)
    {
        if ((p - at).sqrMagnitude > radius * radius * 1.8f) return false;
        if (only != null && only.UseNear(p) != HinterlandUse.Farmland) return false;
        float d = (p - at).magnitude;
        float ragged = Ragged(p);
        return d < ragged && d > hole * ragged / radius;
    }

    public bool Plot(Vector2 p, out int crop, out bool hedge)
    {
        crop = 0;
        hedge = false;
        if (!Holds(p)) return false;
        var d = p - at;
        float c = Mathf.Cos(turn), s = Mathf.Sin(turn);
        var q = new Vector2(d.x * c + d.y * s, -d.x * s + d.y * c);
        int row = Mathf.FloorToInt(q.y / plotShort);
        float slant = (Seeded.Grain(seed, row, 3) - 0.5f) * 0.5f;
        float along = q.x + q.y * slant + Mathf.Sin(q.y * 0.03f + row) * 6f;
        float width = plotLong * (0.7f + 0.6f * Seeded.Grain(seed, row, 5));
        int column = Mathf.FloorToInt(along / width);
        float fx = along / width - column, fy = q.y / plotShort - row;
        hedge = fx * width < HedgeWidth || fy * plotShort < HedgeWidth;
        crop = (int)(float)(Seeded.Grain(seed, column * 31 + 7, row) * 1000f);
        return true;
    }
}

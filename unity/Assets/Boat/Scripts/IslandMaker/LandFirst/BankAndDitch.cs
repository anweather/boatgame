using System.Collections.Generic;
using UnityEngine;

// A city's bank and ditch raised in the ground itself (#1794): the edge planned for a town of that kind (CityWalls, WallKind.Bank) has no pieces to be built of, so nobody ever saw it; on land made first it is earth, turf over it as over any slope, a bank with its ditch on the outer side, left out where a street, a house, a stream or the shore is. Kept as how much each square metre along it is raised or dug.
public sealed class BankAndDitch
{
    public const float Slope = 3.2f, Top = 0.8f, DitchFrom = 3.4f, StreetClear = 2f, HouseClear = 1.5f, Fades = 3f, ShoreFrom = 1.2f, ShoreWhole = 2.4f, SteepFrom = 0.5f, SteepMost = 0.8f, Least = 0.02f;

    readonly Dictionary<int, float> raised = new();
    Vector2 low = new(float.MaxValue, float.MaxValue), high = new(float.MinValue, float.MinValue);

    public int Cells => raised.Count;

    static int Key(int i, int j) => (i + 16384) * 32768 + j + 16384;

    public static BankAndDitch Of(IslandShape shape, CityPlan plan)
    {
        if (plan.wall == null || !plan.wall.Stands || plan.wall.style.kind != WallKind.Bank) return null;
        var b = new BankAndDitch();
        foreach (var run in plan.wall.runs)
            foreach (var (from, to) in run.Segments()) b.Along(shape, plan, from, to);
        return b.Cells > 0 ? b : null;
    }

    void Along(IslandShape shape, CityPlan plan, Vector2 from, Vector2 to)
    {
        float reach = DitchFrom + plan.wall.style.outer + 1f;
        for (int i = Mathf.FloorToInt(Mathf.Min(from.x, to.x) - reach); i <= Mathf.Max(from.x, to.x) + reach; i++)
            for (int j = Mathf.FloorToInt(Mathf.Min(from.y, to.y) - reach); j <= Mathf.Max(from.y, to.y) + reach; j++)
                if (!raised.ContainsKey(Key(i, j))) Cell(shape, plan, new Vector2(i, j), Key(i, j));
    }

    void Cell(IslandShape shape, CityPlan plan, Vector2 p, int key)
    {
        var style = plan.wall.style;
        float off = plan.wall.Nearest(p);
        float by = off < Slope ? style.high * (1f - IslandShape.Edge(Top, Slope, off)) : off > DitchFrom && off < DitchFrom + style.outer && !plan.wall.Inside(p) ? -style.outerDeep * Mathf.Sin((off - DitchFrom) / style.outer * Mathf.PI) : 0f;
        if (Mathf.Abs(by) < Least) return;
        by *= Free(shape, plan, p);
        if (Mathf.Abs(by) < Least) return;
        raised[key] = by;
        low = Vector2.Min(low, p - Vector2.one);
        high = Vector2.Max(high, p + Vector2.one);
    }

    static float Free(IslandShape shape, CityPlan plan, Vector2 p)
    {
        float h = shape.Height(p), free = IslandShape.Edge(ShoreFrom, ShoreWhole, h);
        if (free <= 0f || shape.worn.Wet(p)) return 0f;
        float steep = new Vector2(shape.Height(p + Vector2.right * 2f) - shape.Height(p - Vector2.right * 2f), shape.Height(p + Vector2.up * 2f) - shape.Height(p - Vector2.up * 2f)).magnitude * 0.25f;
        free *= 1f - IslandShape.Edge(SteepFrom, SteepMost, steep);
        foreach (var s in plan.streets)
            if (s.way.NearestWithin(p, s.way.halfWidth + StreetClear + Fades, out float d, out _)) free *= IslandShape.Edge(StreetClear, StreetClear + Fades, d - s.way.halfWidth);
        foreach (var q in plan.plots)
        {
            var d = p - q.at;
            float past = Mathf.Max(Mathf.Abs(Vector2.Dot(d, q.Side)) - q.width * 0.5f, Mathf.Abs(Vector2.Dot(d, q.front)) - q.depth * 0.5f);
            free *= IslandShape.Edge(HouseClear, HouseClear + Fades, past);
        }
        return free;
    }

    float At(int i, int j) => raised.TryGetValue(Key(i, j), out float v) ? v : 0f;

    public float By(Vector2 p)
    {
        if (p.x < low.x || p.y < low.y || p.x > high.x || p.y > high.y) return 0f;
        int i = Mathf.FloorToInt(p.x), j = Mathf.FloorToInt(p.y);
        return Mathf.Lerp(Mathf.Lerp(At(i, j), At(i + 1, j), p.x - i), Mathf.Lerp(At(i, j + 1), At(i + 1, j + 1), p.x - i), p.y - j);
    }
}

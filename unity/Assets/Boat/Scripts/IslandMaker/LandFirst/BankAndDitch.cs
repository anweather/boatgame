using System.Collections.Generic;
using UnityEngine;

// A city's bank and ditch raised in the ground itself (#1794): the edge planned for a town of that kind (CityWalls, WallKind.Bank) has no pieces to be built of, so nobody ever saw it; on land made first it is earth, turf over it as over any slope, a bank with its ditch on the outer side, left out where a street, a house, a stream or the shore is. Kept as how much each square metre along it is raised or dug. Which pieces of the wall lie near a place is known by squares (WallNear): farther off than the ditch's far side it answers that nothing is near.
public sealed class BankAndDitch
{
    public const float Slope = 3.2f, Top = 0.8f, DitchFrom = 3.4f, StreetClear = 2f, HouseClear = 1.5f, Fades = 3f, ShoreFrom = 1.2f, ShoreWhole = 2.4f, SteepFrom = 0.5f, SteepMost = 0.8f, Least = 0.02f, GrassKeeps = 0.8f;
    const int Passes = 24;

    readonly Dictionary<int, float> raised = new();
    Vector2 low = new(float.MaxValue, float.MaxValue), high = new(float.MinValue, float.MinValue);

    public int Cells => raised.Count;

    static int Key(int i, int j) => (i + 16384) * 32768 + j + 16384;

    public static BankAndDitch Of(IslandShape shape, CityPlan plan)
    {
        if (plan.wall == null || !plan.wall.Stands || plan.wall.style.kind != WallKind.Bank) return null;
        var b = new BankAndDitch();
        var seen = new HashSet<int>();
        var near = new WallNear(plan.wall, DitchFrom + plan.wall.style.outer + Slope);
        foreach (var run in plan.wall.runs)
            foreach (var (from, to) in run.Segments()) b.Along(shape, plan, from, to, near, seen);
        b.Grassed(shape);
        return b.Cells > 0 ? b : null;
    }

    void Along(IslandShape shape, CityPlan plan, Vector2 from, Vector2 to, WallNear near, HashSet<int> seen)
    {
        float reach = DitchFrom + plan.wall.style.outer + 1f;
        for (int i = Mathf.FloorToInt(Mathf.Min(from.x, to.x) - reach); i <= Mathf.Max(from.x, to.x) + reach; i++)
            for (int j = Mathf.FloorToInt(Mathf.Min(from.y, to.y) - reach); j <= Mathf.Max(from.y, to.y) + reach; j++)
                if (seen.Add(Key(i, j))) Cell(shape, plan, new Vector2(i, j), Key(i, j), near);
    }

    void Cell(IslandShape shape, CityPlan plan, Vector2 p, int key, WallNear near)
    {
        var style = plan.wall.style;
        float off = near.Off(p);
        float by = off < Slope ? style.high * (1f - IslandShape.Edge(Top, Slope, off)) : off > DitchFrom && off < DitchFrom + style.outer && !plan.wall.Inside(p) ? -style.outerDeep * Mathf.Sin((off - DitchFrom) / style.outer * Mathf.PI) : 0f;
        if (Mathf.Abs(by) < Least) return;
        by *= Free(shape, plan, p);
        if (Mathf.Abs(by) < Least) return;
        raised[key] = by;
        low = Vector2.Min(low, p - Vector2.one);
        high = Vector2.Max(high, p + Vector2.one);
    }

    void Grassed(IslandShape shape)
    {
        var keys = new List<int>(raised.Keys);
        keys.Sort();
        var land = new Dictionary<int, float>();
        float Land(int key)
        {
            if (!land.TryGetValue(key, out float h)) land[key] = h = shape.Height(At(key));
            return h;
        }
        bool moved = true;
        for (int pass = 0; pass < Passes && moved; pass++)
        {
            moved = false;
            for (int n = 0; n < keys.Count; n++)
            {
                int key = keys[pass % 2 == 0 ? n : keys.Count - 1 - n];
                float was = raised[key], own = Land(key), by = was;
                for (int k = 0; k < Round.Length; k++)
                {
                    int beside = key + Round[k];
                    float other = Land(beside), top = other + (raised.TryGetValue(beside, out float r) ? r : 0f), rise = Mathf.Max(GrassKeeps * (k < 4 ? 1f : 1.41421356f), Mathf.Abs(own - other));
                    by = was > 0f ? Mathf.Min(by, Mathf.Max(0f, top + rise - own)) : Mathf.Max(by, Mathf.Min(0f, top - rise - own));
                }
                if (Mathf.Abs(by - was) < Least) continue;
                raised[key] = by;
                moved = true;
            }
        }
    }

    static readonly int[] Round = { 1, -1, 32768, -32768, 32769, 32767, -32767, -32769 };

    static Vector2 At(int key) => new(key / 32768 - 16384, key % 32768 - 16384);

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
            float round = (q.width + q.depth) * 0.5f + HouseClear + Fades + LineBox.Slack;
            if (d.sqrMagnitude > round * round) continue;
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

public sealed class WallNear
{
    const float Side = 8f;

    readonly Dictionary<long, List<(Vector2 from, Vector2 to)>> cells = new();

    public WallNear(CityWall wall, float reach)
    {
        foreach (var run in wall.runs)
            foreach (var (a, b) in run.Segments()) Put(a, b, reach + LineBox.Slack);
    }

    void Put(Vector2 a, Vector2 b, float r)
    {
        for (int j = Of(Mathf.Min(a.y, b.y) - r); j <= Of(Mathf.Max(a.y, b.y) + r); j++)
            for (int i = Of(Mathf.Min(a.x, b.x) - r); i <= Of(Mathf.Max(a.x, b.x) + r); i++)
            {
                if (!cells.TryGetValue(Key(i, j), out var here)) cells[Key(i, j)] = here = new List<(Vector2, Vector2)>();
                here.Add((a, b));
            }
    }

    static int Of(float v) => Mathf.FloorToInt(v / Side);

    static long Key(int i, int j) => ((long)i << 32) ^ (uint)j;

    public float Off(Vector2 p)
    {
        float best = float.MaxValue;
        if (!cells.TryGetValue(Key(Of(p.x), Of(p.y)), out var here)) return best;
        foreach (var (a, b) in here) best = Mathf.Min(best, CityLines.Segment(p, a, b));
        return best;
    }
}

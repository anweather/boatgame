using UnityEngine;

// A great city's bare ground (C38): where its streets lie, as a mask over the island in its own frame at Cell, each street as wide as its way and Pad beside it (C53: 4.5 m, as the grass is drawn between the ground's 4 m grid points, so a grassy point 1.5 m off grew its blades over a lane's edge), so the grass, the rocks and the plants keep off its streets, BankPad beside each embankment (C41), where the fills' banks reach, and the market's square and SquareBeyond round it, where play paves it out to the buildings round it (C51), and each play green and open plot (C53, where play lays beaten sand and worn earth); given to the island's plan when the island maker makes it (IslandPlan.bare, MadeIslands). Since C54 a play green is bare only round its play things (CityOpen.PlayGround) and along its path (PlayPath), the rest left to the grass. Since C66 every building's footprint (but a market's or a yard's) and BuiltRound round it, BuiltStep more before its front (its doorsteps), is kept apart (built, a KeptGround at BuiltCell given to the island's plan as IslandPlan.built): the grass's shader cuts its blades there to the texel (the grass is drawn on the ground's 4 m grid, so a mask on its points could not keep a floor clear), and no rock or plant stands there. Since C84 each small square where streets meet (CityJoins) and Pad round it.
public sealed class CityBare
{
    public const float Cell = 1f, Pad = 4.5f, Step = 1f, BankPad = 5f, SquareBeyond = 20f, BuiltCell = 0.4f, BuiltRound = 0.3f, BuiltStep = 0.8f;

    public readonly KeptGround built;

    readonly bool[] mask;
    readonly int n;
    readonly float half;

    public int Marked { get; private set; }

    public CityBare(CityPlan plan, float half)
    {
        this.half = half;
        n = Mathf.CeilToInt(half * 2f / Cell) + 1;
        mask = new bool[n * n];
        bool worn = CityFloors.Earthen(plan);
        float pad = worn ? 0f : Pad;
        foreach (var s in plan.streets)
        {
            var pts = s.way.points;
            float r = Mathf.Max(0.6f, s.way.halfWidth) + pad;
            for (int i = 0; i < pts.Count; i++)
            {
                var a = new Vector2(pts[i].x, pts[i].z);
                if (i == 0) { Mark(a, r); continue; }
                var b = new Vector2(pts[i - 1].x, pts[i - 1].z);
                int steps = Mathf.Max(1, Mathf.CeilToInt((a - b).magnitude / Step));
                for (int j = 1; j <= steps; j++) Mark(Vector2.Lerp(b, a, j / (float)steps), r);
            }
        }
        Fills(plan);
        foreach (var a in plan.areas)
            if (a.kind == CityYard.Square && a.radius > 0f) Mark(a.at, a.radius + (worn ? 0f : SquareBeyond));
            else if (CityJoins.IsJoint(a) && a.radius > 0f) Mark(a.at, a.radius + pad);
            else if (a.kind == CityOpen.Green) Green(plan, a);
        foreach (var p in plan.open) Rect(p.at, p.front, p.width, p.depth);
        built = worn ? CityTrodden.Grassless(plan, Built(plan), null) : Built(plan);
    }

    static KeptGround Built(CityPlan plan)
    {
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = -lo;
        foreach (var q in plan.plots)
        {
            if (!Kept(q)) continue;
            float r = (q.BuildingWidth + q.BuildingDepth) * 0.5f + BuiltRound + BuiltStep;
            lo = Vector2.Min(lo, q.Building - Vector2.one * r);
            hi = Vector2.Max(hi, q.Building + Vector2.one * r);
        }
        if (lo.x > hi.x) return null;
        var kept = new KeptGround(lo, hi, BuiltCell);
        foreach (var q in plan.plots)
            if (Kept(q))
            {
                var front = q.front.sqrMagnitude > 1e-6f ? q.front.normalized : Vector2.up;
                kept.Mark(q.Building + front * (BuiltStep * 0.5f), front, q.BuildingWidth + BuiltRound * 2f, q.BuildingDepth + BuiltRound * 2f + BuiltStep);
            }
        return kept;
    }

    static bool Kept(CityPlot q) => CityClear.Drawn(q) && q.type.role != BuildingRole.Market && q.type.role != BuildingRole.Shipyard;

    void Green(CityPlan plan, CityArea a)
    {
        if (!CityOpen.PlayGround(plan, a, out var at, out var w, out var d))
        {
            Rect(a.at, a.front, a.width, a.depth);
            return;
        }
        Rect(at, a.front, w, d);
        var (from, to) = CityOpen.PlayPath(plan, a);
        var along = to - from;
        if (along.sqrMagnitude > 1e-4f) Rect((from + to) * 0.5f, new Vector2(-along.y, along.x).normalized, along.magnitude, CityOpen.PlayPathWide);
    }

    void Rect(Vector2 at, Vector2 front, float w, float d)
    {
        front = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        for (float z = -d * 0.5f; z <= d * 0.5f + 1e-3f; z += Cell * 0.5f)
            for (float x = -w * 0.5f; x <= w * 0.5f + 1e-3f; x += Cell * 0.5f)
                Mark(at + side * x + front * z, Cell);
    }

    void Fills(CityPlan plan)
    {
        foreach (var e in plan.waterfront)
        {
            if (e.kind != CityEdgeKind.Embankment) continue;
            for (int i = 0; i < e.line.Count; i++)
            {
                if (i == 0) { Mark(e.line[0], e.half + BankPad); continue; }
                int steps = Mathf.Max(1, Mathf.CeilToInt((e.line[i] - e.line[i - 1]).magnitude / Step));
                for (int j = 1; j <= steps; j++) Mark(Vector2.Lerp(e.line[i - 1], e.line[i], j / (float)steps), e.half + BankPad);
            }
        }
    }

    public bool Bare(Vector2 local)
    {
        int x = Mathf.FloorToInt((local.x + half) / Cell), z = Mathf.FloorToInt((local.y + half) / Cell);
        return x >= 0 && z >= 0 && x < n && z < n && mask[z * n + x];
    }

    void Mark(Vector2 at, float radius)
    {
        int x0 = Mathf.FloorToInt((at.x - radius + half) / Cell), x1 = Mathf.FloorToInt((at.x + radius + half) / Cell);
        int z0 = Mathf.FloorToInt((at.y - radius + half) / Cell), z1 = Mathf.FloorToInt((at.y + radius + half) / Cell);
        for (int z = Mathf.Max(0, z0); z <= Mathf.Min(n - 1, z1); z++)
            for (int x = Mathf.Max(0, x0); x <= Mathf.Min(n - 1, x1); x++)
            {
                var c = new Vector2((x + 0.5f) * Cell - half, (z + 0.5f) * Cell - half);
                if ((c - at).sqrMagnitude > radius * radius || mask[z * n + x]) continue;
                mask[z * n + x] = true;
                Marked++;
            }
    }
}

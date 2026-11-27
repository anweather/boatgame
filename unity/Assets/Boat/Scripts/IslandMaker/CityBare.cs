using UnityEngine;

// A great city's bare ground (C38): where its streets lie, as a mask over the island in its own frame at Cell, each street as wide as its way and Pad beside it, so the grass, the rocks and the plants keep off its streets, BankPad beside each embankment (C41), where the fills' banks reach, and the market's square and SquareBeyond round it, where play paves it out to the buildings round it (C51); given to the island's plan when the island maker makes it (IslandPlan.bare, MadeIslands).
public sealed class CityBare
{
    public const float Cell = 1f, Pad = 1.5f, Step = 1f, BankPad = 5f, SquareBeyond = 20f;

    readonly bool[] mask;
    readonly int n;
    readonly float half;

    public int Marked { get; private set; }

    public CityBare(CityPlan plan, float half)
    {
        this.half = half;
        n = Mathf.CeilToInt(half * 2f / Cell) + 1;
        mask = new bool[n * n];
        foreach (var s in plan.streets)
        {
            var pts = s.way.points;
            float r = Mathf.Max(0.6f, s.way.halfWidth) + Pad;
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
            if (a.kind == CityYard.Square && a.radius > 0f) Mark(a.at, a.radius + SquareBeyond);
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

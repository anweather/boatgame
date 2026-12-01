using System.Collections.Generic;
using UnityEngine;

// The ground a great city keeps as it was laid when its island is grown (C95, the user, 2026-11-30: "grow the island away from the city: the city's own ground stays exactly as it was"): its built extent, its wall, its slip and the water its ship swings in, on an 8 m grid; 1 within Pad of any of it, falling to 0 at Pad and IslandShape.KeepFade, so the grown land never stands over it.
public sealed class CityKeep
{
    public const float Step = 8f, Pad = 16f, WallPad = 20f;

    public Vector2 origin;
    public int across, down;
    public float[] kept;

    public float At(Vector2 p)
    {
        float fx = (p.x - origin.x) / Step, fy = (p.y - origin.y) / Step;
        int i = Mathf.FloorToInt(fx), j = Mathf.FloorToInt(fy);
        if (i < 0 || j < 0 || i >= across - 1 || j >= down - 1) return 0f;
        float tx = fx - i, ty = fy - j;
        float a = Mathf.Lerp(kept[j * across + i], kept[j * across + i + 1], tx);
        float b = Mathf.Lerp(kept[(j + 1) * across + i], kept[(j + 1) * across + i + 1], tx);
        return Mathf.Lerp(a, b, ty);
    }

    public static CityKeep Of(IslandShape shape, CityPlan plan)
    {
        var marks = new List<(Vector2 at, float pad)>();
        foreach (var c in CityExtent.Cells(shape, plan)) marks.Add((CityExtent.Centre(c), CityExtent.Step));
        foreach (var e in plan.waterfront)
            foreach (var q in e.edge) marks.Add((q, Pad));
        if (plan.wall != null)
        {
            foreach (var run in plan.wall.runs)
                foreach (var q in Along(run.line, 4f)) marks.Add((q, WallPad));
            foreach (var t in plan.wall.towers) marks.Add((t.at, t.wide + WallPad));
            foreach (var t in plan.wall.turrets) marks.Add((t.at, t.wide + WallPad));
        }
        if (plan.slip != null)
            foreach (var q in Along(new List<Vector2> { plan.slip.head, plan.slip.foot, plan.slip.foot + plan.slip.along * CityYard.Beyond }, 4f)) marks.Add((q, CityThemes.YardWide));
        marks.Add((plan.anchorage, ShipAccess.Swing));
        marks.Add((plan.quayEnd, ShipAccess.Swing));
        float reach = IslandShape.KeepFade + Pad + ShipAccess.Swing + Step;
        float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
        foreach (var (at, _) in marks)
        {
            x0 = Mathf.Min(x0, at.x);
            y0 = Mathf.Min(y0, at.y);
            x1 = Mathf.Max(x1, at.x);
            y1 = Mathf.Max(y1, at.y);
        }
        var keep = new CityKeep { origin = new Vector2(Mathf.Floor((x0 - reach) / Step) * Step, Mathf.Floor((y0 - reach) / Step) * Step) };
        keep.across = Mathf.CeilToInt((x1 + reach - keep.origin.x) / Step) + 1;
        keep.down = Mathf.CeilToInt((y1 + reach - keep.origin.y) / Step) + 1;
        var near = new float[keep.across * keep.down];
        for (int k = 0; k < near.Length; k++) near[k] = float.MaxValue;
        foreach (var (at, pad) in marks)
        {
            float most = pad + Pad + IslandShape.KeepFade;
            int i0 = Mathf.Max(0, Mathf.FloorToInt((at.x - most - keep.origin.x) / Step)), i1 = Mathf.Min(keep.across - 1, Mathf.CeilToInt((at.x + most - keep.origin.x) / Step));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((at.y - most - keep.origin.y) / Step)), j1 = Mathf.Min(keep.down - 1, Mathf.CeilToInt((at.y + most - keep.origin.y) / Step));
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    float d = (keep.origin + new Vector2(i * Step, j * Step) - at).magnitude - pad;
                    int k = j * keep.across + i;
                    if (d < near[k]) near[k] = d;
                }
        }
        keep.kept = new float[near.Length];
        for (int k = 0; k < near.Length; k++) keep.kept[k] = 1f - IslandShape.Edge(Pad, Pad + IslandShape.KeepFade, near[k]);
        return keep;
    }

    static IEnumerable<Vector2> Along(List<Vector2> line, float step)
    {
        for (int k = 0; k + 1 < line.Count; k++)
        {
            int m = Mathf.Max(1, Mathf.CeilToInt((line[k + 1] - line[k]).magnitude / step));
            for (int t = 0; t < m; t++) yield return Vector2.Lerp(line[k], line[k + 1], t / (float)m);
        }
        if (line.Count > 0) yield return line[line.Count - 1];
    }
}

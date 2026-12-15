// A village plan drawn over its ground's hillshade for the village maker experiment (#1120), after the fjord village tool's drawing: the ground tinted by its cover with 1 m and 5 m contours, plots, yards, ways, works, pads (pink where cut or filled past the earthwork's mark), buildings by use with their doors, and the readable cover the maker gave the unreachable ground; panels laid side by side into one picture.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class PlanPicture
{
    public readonly E1120Picture pic;
    readonly Vector2 min;
    readonly float step;

    public PlanPicture(MakerGround ground, Vector2 min, Vector2 max, float step)
    {
        this.min = min;
        this.step = step;
        int w = Mathf.RoundToInt((max.x - min.x) / step), h = Mathf.RoundToInt((max.y - min.y) / step);
        pic = new E1120Picture(w, h);
        var g = ground.ground;
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        System.Threading.Tasks.Parallel.For(0, h, j =>
        {
            for (int i = 0; i < w; i++)
            {
                float x = min.x + (i + 0.5f) * step, z = min.y + (j + 0.5f) * step;
                float y = g.Height(x, z);
                float dx = g.Height(x + 0.5f, z) - g.Height(x - 0.5f, z), dz = g.Height(x, z + 0.5f) - g.Height(x, z - 0.5f);
                var n = new Vector3(-dx, 1f, -dz).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(n, light)) * 0.7f + 0.3f;
                var c = Tint(ground.cover(x, z));
                if (y < g.Water) c = Color.Lerp(new Color(0.35f, 0.5f, 0.55f), new Color(0.1f, 0.2f, 0.3f), Mathf.Clamp01(-y / 5f));
                float yr = g.Height(x + step, z), yu = g.Height(x, z + step);
                bool contour = Mathf.Floor(y) != Mathf.Floor(yr) || Mathf.Floor(y) != Mathf.Floor(yu);
                bool five = Mathf.Floor(y / 5f) != Mathf.Floor(yr / 5f) || Mathf.Floor(y / 5f) != Mathf.Floor(yu / 5f);
                float k = five ? 0.55f : contour ? 0.85f : 1f;
                pic.Set(i, h - 1 - j, c.r * lit * k * 0.85f, c.g * lit * k * 0.85f, c.b * lit * k * 0.85f);
            }
        });
    }

    public static Color Tint(FjordCover cover) => cover switch
    {
        FjordCover.Water => new Color(0.2f, 0.32f, 0.42f),
        FjordCover.Mud => new Color(0.36f, 0.32f, 0.26f),
        FjordCover.Sand => new Color(0.72f, 0.66f, 0.5f),
        FjordCover.Shingle => new Color(0.58f, 0.56f, 0.52f),
        FjordCover.Grass => new Color(0.47f, 0.58f, 0.3f),
        FjordCover.Heather => new Color(0.42f, 0.36f, 0.3f),
        FjordCover.Moss => new Color(0.36f, 0.48f, 0.24f),
        FjordCover.Scree => new Color(0.62f, 0.6f, 0.57f),
        FjordCover.Rock => new Color(0.46f, 0.46f, 0.47f),
        FjordCover.Slab => new Color(0.56f, 0.55f, 0.53f),
        _ => new Color(0.93f, 0.95f, 0.98f),
    };

    static Color UseColour(FjordUse use) => use switch
    {
        FjordUse.Cottage => new Color(0.85f, 0.35f, 0.25f),
        FjordUse.House => new Color(0.95f, 0.85f, 0.3f),
        FjordUse.BoatShed => new Color(0.35f, 0.55f, 0.95f),
        FjordUse.FishStore => new Color(0.25f, 0.85f, 0.9f),
        FjordUse.Smokehouse => new Color(0.5f, 0.3f, 0.2f),
        FjordUse.Byre or FjordUse.HayBarn => new Color(0.6f, 0.45f, 0.75f),
        _ => new Color(0.9f, 0.6f, 0.2f),
    };

    static Color BoundColour(FjordBound b) => b switch
    {
        FjordBound.DryStoneWall => new Color(0.82f, 0.82f, 0.8f),
        FjordBound.RetainingWall => new Color(1f, 1f, 1f),
        FjordBound.WattleFence => new Color(0.55f, 0.38f, 0.2f),
        FjordBound.PalingFence => new Color(0.95f, 0.9f, 0.75f),
        FjordBound.Hedge => new Color(0.15f, 0.4f, 0.12f),
        _ => new Color(0f, 0f, 0f, 0f),
    };

    static Color CoverColour(MadeCover c) => c switch
    {
        MadeCover.Cliff => new Color(0.1f, 0.1f, 0.12f),
        MadeCover.Scree => new Color(0.85f, 0.85f, 0.82f),
        MadeCover.Bog => new Color(0.3f, 0.55f, 0.65f),
        _ => new Color(0.08f, 0.3f, 0.1f),
    };

    public void Cover(IEnumerable<(Vector2 at, MadeCover kind)> cover)
    {
        foreach (var (at, kind) in cover)
        {
            var c = CoverColour(kind);
            if (kind == MadeCover.Trees) Dot(at, 0.75f, c, 0.85f);
            else if (kind == MadeCover.Cliff) Line(at - new Vector2(0.9f, 0.9f), at + new Vector2(0.9f, 0.9f), 0.35f, c, 0.9f);
            else Dot(at, 0.45f, c, 0.9f);
        }
    }

    public void Plan(FjordVillagePlan plan)
    {
        foreach (var p in plan.plots) Fill(p.edge, p.use == FjordUse.HayBarn ? new Color(0.55f, 0.75f, 0.35f) : new Color(0.75f, 0.65f, 0.45f), 0.3f);
        foreach (var y in plan.yards) Fill(y.edge, y.surface == FjordSurface.Shingle ? new Color(0.7f, 0.7f, 0.68f) : new Color(0.55f, 0.42f, 0.3f), 0.55f);
        foreach (var l in plan.lanes)
            for (int i = 1; i < l.line.Length; i++) Line(l.line[i - 1], l.line[i], Mathf.Max(l.width, 1.2f), l.way == FjordWay.Track ? new Color(0.7f, 0.75f, 0.5f) : new Color(0.85f, 0.72f, 0.5f), 0.95f);
        foreach (var wk in plan.works)
        {
            var c = wk.kind switch
            {
                FjordWorkKind.Slipway => new Color(0.45f, 0.3f, 0.18f),
                FjordWorkKind.FishRack => new Color(0.95f, 0.95f, 0.95f),
                FjordWorkKind.NetRack => new Color(0.2f, 0.2f, 0.2f),
                FjordWorkKind.HayRack => new Color(0.85f, 0.8f, 0.3f),
                FjordWorkKind.Midden => new Color(0.4f, 0.35f, 0.2f),
                _ => new Color(0.6f, 0.55f, 0.45f),
            };
            Line(wk.from, wk.to, Mathf.Max(wk.width, 0.8f), c, 1f);
        }
        foreach (var pad in plan.Pads)
        {
            var c = pad.Scarred || pad.Walled ? new Color(1f, 0.2f, 0.6f) : new Color(0.9f, 0.9f, 0.9f);
            var big = new FjordPad(pad.centre, pad.size + new Vector2(1.2f, 1.2f), pad.turn, pad.floor, 0f, 0f, 0f, 0f, Vector2.zero);
            Outline(big.Corners, c);
        }
        foreach (var b in plan.buildings)
        {
            Fill(b.pad.Corners, UseColour(b.use), 1f);
            var ridge = b.pad.Along * (b.pad.size.x * 0.5f);
            Line(b.pad.centre - ridge, b.pad.centre + ridge, 0.3f, new Color(0.1f, 0.1f, 0.1f), 0.8f);
            Dot(b.door, 0.7f, new Color(1f, 1f, 1f), 1f);
        }
        foreach (var p in plan.plots)
            for (int i = 0; i < p.edge.Length; i++)
            {
                var c = BoundColour(p.bounds[i]);
                if (c.a > 0f) Line(p.edge[i], p.edge[(i + 1) % p.edge.Length], 0.6f, c, 1f);
            }
    }

    public void Gates(SettlementPlan settlement)
    {
        foreach (var (at, _, _, _) in settlement.gates) Ring(at, 1.4f, new Color(1f, 0.95f, 0.2f));
    }

    public void Ring(Vector2 at, float r, Color c)
    {
        for (float a = 0f; a < 360f; a += 6f)
        {
            var p = at + new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)) * r;
            Dot(p, 0.3f, c, 1f);
        }
    }

    public void Mark(Vector2 at, Color c)
    {
        Ring(at, 4f, c);
        Ring(at, 3.4f, c);
    }

    (int, int) Px(Vector2 p) => (Mathf.FloorToInt((p.x - min.x) / step), pic.height - 1 - Mathf.FloorToInt((p.y - min.y) / step));

    void Blend(int i, int j, Color c, float a)
    {
        if (i < 0 || j < 0 || i >= pic.width || j >= pic.height) return;
        int k = (j * pic.width + i) * 3;
        pic.Set(i, j, Mathf.Lerp(pic.rgb[k] / 255f, c.r, a), Mathf.Lerp(pic.rgb[k + 1] / 255f, c.g, a), Mathf.Lerp(pic.rgb[k + 2] / 255f, c.b, a));
    }

    void Fill(Vector2[] poly, Color c, float a)
    {
        float x0 = poly.Min(p => p.x), x1 = poly.Max(p => p.x), z0 = poly.Min(p => p.y), z1 = poly.Max(p => p.y);
        var done = new HashSet<(int, int)>();
        for (float z = z0; z <= z1; z += step * 0.5f)
            for (float x = x0; x <= x1; x += step * 0.5f)
                if (FjordVillage.Inside(poly, new Vector2(x, z)))
                {
                    var px = Px(new Vector2(x, z));
                    if (done.Add(px)) Blend(px.Item1, px.Item2, c, a);
                }
    }

    void Outline(Vector2[] poly, Color c)
    {
        for (int i = 0; i < poly.Length; i++) Line(poly[i], poly[(i + 1) % poly.Length], 0.3f, c, 1f);
    }

    void Line(Vector2 a, Vector2 b, float width, Color c, float alpha)
    {
        float len = Vector2.Distance(a, b);
        var d = len > 0f ? (b - a) / len : Vector2.right;
        var n = new Vector2(-d.y, d.x);
        var done = new HashSet<(int, int)>();
        for (float s = 0f; s <= len; s += step * 0.5f)
            for (float t = -width * 0.5f; t <= width * 0.5f; t += step * 0.5f)
            {
                var px = Px(a + d * s + n * t);
                if (done.Add(px)) Blend(px.Item1, px.Item2, c, alpha);
            }
    }

    void Dot(Vector2 p, float r, Color c, float alpha)
    {
        var done = new HashSet<(int, int)>();
        for (float z = -r; z <= r; z += step * 0.5f)
            for (float x = -r; x <= r; x += step * 0.5f)
                if (x * x + z * z <= r * r)
                {
                    var px = Px(p + new Vector2(x, z));
                    if (done.Add(px)) Blend(px.Item1, px.Item2, c, alpha);
                }
    }

    public static E1120Picture Beside(params E1120Picture[] panels)
    {
        const int gap = 8;
        int w = panels.Sum(p => p.width) + gap * (panels.Length - 1), h = panels.Max(p => p.height);
        var all = new E1120Picture(w, h);
        for (int k = 0; k < all.rgb.Length; k++) all.rgb[k] = 255;
        int x0 = 0;
        foreach (var p in panels)
        {
            for (int j = 0; j < p.height; j++) Array.Copy(p.rgb, j * p.width * 3, all.rgb, (j * w + x0) * 3, p.width * 3);
            x0 += p.width + gap;
        }
        return all;
    }
}

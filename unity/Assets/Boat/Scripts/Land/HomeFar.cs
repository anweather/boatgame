using System.Collections.Generic;
using UnityEngine;

// The islands from far off as they are from near (457). The grown home: its far shape's points given the ground's own colour as Land.shader has it (HomeGroundFar) and, beside it, the trees that still stand before it where the far shape takes the island's place: their own colour from the side (CrownSide) and how much of the ground they hide seen from the sea, which is their sides' area over the ground's own steepness; FarIsland.shader lights the two apart, the ground by its slope and the crowns as round things. The fall lies on it as white points. A made island's turf is told apart too (Made), so that a low sun behind it comes through its grass as it does near by. No point or triangle more.
public static class HomeFar
{
    public const float Around = 7f, SeenAcross = 0.8f, FlattestSeen = 0.06f, PalmSide = 0.35f, LiftKept = 0.8f, BareBelow = 0.42f, GrassyFrom = 0.58f, SteepFrom = 0.68f, LevelFrom = 0.86f, EarthOnSteep = 0.85f;
    public static readonly Color White = new(0.72f, 0.8f, 0.84f, 1f);

    struct Stood
    {
        public Vector2 at;
        public float area, high, crown;
        public Vector3 colour;
    }

    public static ForestFar.Shape OrTheDoors(IslandSeen seen, ForestFar.Shape s) => Of(seen, DoorFar.Of(seen, s) ?? s);

    public static ForestFar.Shape Of(IslandSeen seen, ForestFar.Shape s)
    {
        if (seen.plan is not IslandPlan plan || s.ground == null) return s;
        return plan.Grown != null ? Home(plan, s) : plan.made != null ? Made(plan, s) : s;
    }

    static ForestFar.Shape Made(IslandPlan plan, ForestFar.Shape s)
    {
        s.leaves = new Vector3[s.verts.Length];
        s.shares = new Vector3[s.verts.Length];
        GridRows.Each(s.n, j =>
        {
            for (int k = j * s.n; k < (j + 1) * s.n; k++)
            {
                float up = s.normals[k].y;
                if (s.ground[k] <= IslandFar.DryFrom || up <= BareBelow || !MadeLooks.Turf(plan.made, new Vector2(s.verts[k].x, s.verts[k].z))) continue;
                s.shares[k].y = Mathf.InverseLerp(BareBelow, GrassyFrom, up) * (1f - EarthOnSteep * Mathf.InverseLerp(LevelFrom, SteepFrom, up));
            }
        });
        return s;
    }

    static ForestFar.Shape Home(IslandPlan plan, ForestFar.Shape s)
    {
        int n = s.n;
        float step = s.step, half = plan.half;
        var map = GroundLayers.Make(s.ground, n, step, half, GroundLayers.WeatherFrom(plan.seed), plan.seed, plan.AnchorShift, GrownGroundLook.WetOf(plan));
        var home = plan.planted?.home;
        home?.Coloured(map, p => Between(s.ground, n, step, half, p));
        var crowns = HomePlanted.FarCrowns(plan);
        var palms = PalmGroves.Place(plan, plan.seed);
        HomePlanted.Thinned(plan, palms);
        var shade = Shaded(palms, crowns);
        var standing = Standing(palms, crowns);
        var ground = new HomeGroundFar(home != null ? GroundPalette.HomePlanted : GroundPalette.For(plan.kind), GrownGroundLook.Of(plan), map);
        var hid = Woods(standing, n, step, half, out var leaves);
        var lift = Lifted(standing, n, step, half);
        s.highest = 0f;
        s.leaves = new Vector3[n * n];
        s.shares = new Vector3[n * n];
        GridRows.Each(n, j =>
        {
            for (int k = j * n; k < (j + 1) * n; k++)
            {
                s.verts[k].y = Mathf.Max(s.ground[k], ForestFar.Under);
                if (s.ground[k] <= ForestFar.Under) continue;
                s.verts[k].y += lift[k];
                Coloured(s, k, half, ground, shade);
                float up = s.normals[k].y, steep = Mathf.Sqrt(Mathf.Max(1f / (up * up) - 1f, 0f)) * SeenAcross;
                s.shares[k].x = 1f - Mathf.Exp(-hid[k] / Mathf.Max(steep, FlattestSeen));
                s.leaves[k] = leaves[k];
            }
        });
        foreach (var v in s.verts) s.highest = Mathf.Max(s.highest, v.y);
        Fall(plan, s);
        return s;
    }

    static void Coloured(ForestFar.Shape s, int k, float half, HomeGroundFar ground, PalmPlan.ShadeMap shade)
    {
        int n = s.n;
        s.normals[k] = GrassPlan.GroundNormal(s.ground, n, s.step, k % n, k / n);
        float grassy = 0f, dark = 0f, r = 0f, g = 0f, b = 0f;
        for (int part = 0; part < 4; part++)
        {
            var p = new Vector2(s.verts[k].x, s.verts[k].z) + new Vector2((part & 1) - 0.5f, (part >> 1) - 0.5f) * (s.step * 0.5f);
            var under = shade?.At(p) ?? Vector2.zero;
            var here = ground.At(p, Between(s.ground, n, s.step, half, p), s.normals[k].y, s.rock[k], under);
            r += here.colour.r;
            g += here.colour.g;
            b += here.colour.b;
            grassy += here.grassy;
            dark += under.y;
        }
        s.colors[k] = new Color(r * 0.25f, g * 0.25f, b * 0.25f, 1f);
        s.shares[k] = new Vector3(0f, grassy * 0.25f, dark * 0.25f);
    }

    static float Between(float[] heights, int n, float step, float half, Vector2 p)
    {
        float x = Mathf.Clamp((p.x + half) / step, 0f, n - 1.001f), z = Mathf.Clamp((p.y + half) / step, 0f, n - 1.001f);
        int i = (int)x, j = (int)z, a = j * n + i;
        return Mathf.Lerp(Mathf.Lerp(heights[a], heights[a + 1], x - i), Mathf.Lerp(heights[a + n], heights[a + n + 1], x - i), z - j);
    }

    static PalmPlan.ShadeMap Shaded(List<PalmGroves.Palm> palms, List<HomePlanted.FarCrown> crowns)
    {
        var under = PalmGroves.Shade(palms);
        foreach (var c in crowns) under.Add(new PalmPlan.Standing { foot = c.at, crown = c.at, footReach = 0.6f, crownReach = c.crown });
        return PalmPlan.Map(under);
    }

    static List<Stood> Standing(List<PalmGroves.Palm> palms, List<HomePlanted.FarCrown> crowns)
    {
        var all = new List<Stood>(palms.Count + crowns.Count);
        foreach (var p in palms) all.Add(new Stood { at = p.Crown, area = PalmSide * p.crown * p.height, high = p.height, crown = p.crown, colour = new Vector3(IslandFar.Palms.r, IslandFar.Palms.g, IslandFar.Palms.b) });
        foreach (var c in crowns)
        {
            if (IslandPlantShapes.LevelsOf(c.kind).far < Reach.LowNear) continue;
            var side = CrownSide.Of(IslandPlantStand.ShapesOf(IslandPlantStand.Slot(c.kind, c.shape))[2]);
            all.Add(new Stood { at = c.at, area = side.area * c.size * c.size, high = c.high, crown = c.crown, colour = new Vector3(side.colour.r, side.colour.g, side.colour.b) });
        }
        return all;
    }

    static float[] Lifted(List<Stood> standing, int n, float step, float half)
    {
        var over = new float[n * n];
        foreach (var t in standing)
        {
            float x = (t.at.x + half) / step, z = (t.at.y + half) / step, reach = t.crown / step + 0.5f;
            int i0 = Mathf.Max(0, Mathf.CeilToInt(x - reach)), i1 = Mathf.Min(n - 1, Mathf.FloorToInt(x + reach));
            for (int j = Mathf.Max(0, Mathf.CeilToInt(z - reach)); j <= Mathf.Min(n - 1, Mathf.FloorToInt(z + reach)); j++)
                for (int i = i0; i <= i1; i++)
                    over[j * n + i] = Mathf.Max(over[j * n + i], (i - x) * (i - x) + (j - z) * (j - z) <= reach * reach ? t.high * LiftKept : 0f);
        }
        var lift = new float[n * n];
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++) lift[j * n + i] = Mingled(over, n, i, j);
        });
        return lift;
    }

    static float Mingled(float[] over, int n, int i, int j)
    {
        float sum = 0f, shares = 0f;
        for (int k = 0; k < 9; k++)
        {
            int u = k % 3 - 1, v = k / 3 - 1;
            float share = (2 - Mathf.Abs(u)) * (2 - Mathf.Abs(v));
            shares += share;
            if (i + u >= 0 && i + u < n && j + v >= 0 && j + v < n) sum += share * over[(j + v) * n + i + u];
        }
        return sum / shares;
    }

    static float[] Woods(List<Stood> standing, int n, float step, float half, out Vector3[] leaves)
    {
        var hid = new float[n * n];
        var sum = new Vector3[n * n];
        foreach (var c in standing)
        {
            float shares = 0f;
            float x = (c.at.x + half) / step, z = (c.at.y + half) / step, reach = Around / step;
            int i0 = Mathf.Max(0, Mathf.CeilToInt(x - reach)), i1 = Mathf.Min(n - 1, Mathf.FloorToInt(x + reach)), j0 = Mathf.Max(0, Mathf.CeilToInt(z - reach)), j1 = Mathf.Min(n - 1, Mathf.FloorToInt(z + reach));
            float Share(int i, int j) => Mathf.Max(0f, 1f - ((i - x) * (i - x) + (j - z) * (j - z)) / (reach * reach));
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++) shares += Share(i, j);
            void Laid(int i, int j)
            {
                float here = c.area * Share(i, j) / (shares * step * step);
                hid[j * n + i] += here;
                sum[j * n + i] += c.colour * here;
            }
            for (int j = j0; shares > 0f && j <= j1; j++)
                for (int i = i0; i <= i1; i++) Laid(i, j);
        }
        for (int k = 0; k < hid.Length; k++) if (hid[k] > 0f) sum[k] /= hid[k];
        leaves = sum;
        return hid;
    }

    static void Fall(IslandPlan plan, ForestFar.Shape s)
    {
        var falls = plan.Grown.falls;
        if (falls == null) return;
        int lip = Mathf.Clamp(plan.Grown.fallsLip, 0, falls.at.Count - 2);
        Vector2 from = falls.at[lip] - plan.centre, down = (falls.at[lip + 1] - falls.at[lip]).normalized;
        for (int k = 0; k < s.verts.Length; k++)
        {
            var off = new Vector2(s.verts[k].x, s.verts[k].z) - from;
            float along = Vector2.Dot(off, down), aside = Mathf.Abs(off.x * down.y - off.y * down.x);
            if (aside > s.step * 0.5f || along < -s.step * 0.5f || along > (falls.at[lip + 1] - falls.at[lip]).magnitude + s.step) continue;
            s.verts[k].y = Mathf.Max(s.ground[k], ForestFar.Under);
            s.colors[k] = White;
            s.shares[k] = Vector3.zero;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

// The islands from far off as they are from near (457). The grown home: its far shape's points given the ground's own colour as Land.shader has it (HomeGroundFar) and, beside it, the trees that still stand before it where the far shape takes the island's place: their own colour from the side (CrownSide) and how much of the ground they hide seen from the sea, which is their sides' area over the ground's own steepness; FarIsland.shader lights the two apart, the ground by its slope and the crowns as round things. The fall lies on it as white points. A made island's turf is told apart too (Made), so that a low sun behind it comes through its grass as it does near by. No point or triangle more.
public static class HomeFar
{
    public const float BareBelow = 0.42f, GrassyFrom = 0.58f, SteepFrom = 0.68f, LevelFrom = 0.86f, EarthOnSteep = 0.85f;
    public static readonly Color White = new(0.72f, 0.8f, 0.84f, 1f);
    static readonly Vector3 PalmsNear = new(0.06f, 0.12f, 0.035f);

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
        if (s.things == null || s.crownOf == null) return s;
        int n = s.n;
        float step = s.step, half = plan.half;
        var map = GroundLayers.Make(s.ground, n, step, half, GroundLayers.WeatherFrom(plan.seed), plan.seed, plan.AnchorShift, GrownGroundLook.WetOf(plan));
        plan.planted?.home?.Coloured(map, p => Between(s.ground, n, step, half, p));
        var crowns = HomePlanted.FarCrowns(plan);
        var palms = PalmGroves.Place(plan, plan.seed);
        HomePlanted.Thinned(plan, palms);
        var shade = Shaded(palms, crowns);
        var ground = new HomeGroundFar(GroundPalette.HomePlanted, GrownGroundLook.Of(plan), map);
        s.leaves = new Vector3[s.verts.Length];
        s.shares = new Vector3[s.verts.Length];
        GridRows.Each(n, j =>
        {
            for (int k = j * n; k < (j + 1) * n; k++)
                if (s.ground[k] > ForestFar.Under) Coloured(s, k, half, ground, shade);
        });
        LitAsNearCrowns(s, palms.Count, crowns);
        Fall(plan, s);
        return s;
    }

    static void LitAsNearCrowns(ForestFar.Shape s, int palms, List<HomePlanted.FarCrown> crowns)
    {
        int grid = s.n * s.n;
        for (int k = 0; k < s.crownOf.Length; k++)
        {
            int tree = s.crownOf[k];
            if (tree < 0) continue;
            var own = tree < palms ? IslandFar.Fronds : crowns[tree - palms].leaf;
            var near = tree < palms ? PalmsNear : SideOf(crowns[tree - palms]);
            s.leaves[grid + k] = near * (s.colors[grid + k].g / own.g);
            s.shares[grid + k] = Vector3.right;
        }
    }

    static Vector3 SideOf(HomePlanted.FarCrown c)
    {
        var colour = CrownSide.Of(IslandPlantStand.ShapesOf(IslandPlantStand.Slot(c.kind, c.shape))[2]).colour;
        return new Vector3(colour.r, colour.g, colour.b);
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

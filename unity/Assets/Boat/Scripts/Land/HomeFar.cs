using UnityEngine;

// The islands from far off as they are from near (457). Beside the colour of each point of a far shape: how much of the light behind it comes through, as FarIsland.shader lays it on, so that a slope before a low sun glows as its grass and leaves do near by and does not stand black: grass by its slope, on a made island (Made) and on the grown home (Home), and on home's shape, where every tree stands by itself (FarWoods), its crowns too, but no trunk and no roof. Where the fall itself is not drawn from the sea (HomeFall) it lies on home as white points. With it goes the moment at which each tree goes when the island itself takes its place (FarWoods). No point or triangle more.
public static class HomeFar
{
    public const float BareBelow = 0.42f, GrassyFrom = 0.58f, SteepFrom = 0.68f, LevelFrom = 0.86f, EarthOnSteep = 0.85f, CrownLets = 0.77f, WildCrownLets = 0.95f, SandTo = 1.7f, GrassFrom = 3.6f;
    public static readonly Color White = new(0.72f, 0.8f, 0.84f, 1f);

    public static ForestFar.Shape OrTheDoors(IslandSeen seen, ForestFar.Shape s) => Of(seen, DoorFar.Of(seen, s) ?? s);

    public static ForestFar.Shape Of(IslandSeen seen, ForestFar.Shape s)
    {
        if (seen.plan is not IslandPlan plan || s.ground == null) return s;
        return plan.Grown != null ? Home(plan, s) : plan.made != null ? Made(plan, s) : s;
    }

    static float Grassy(float up) => Mathf.InverseLerp(BareBelow, GrassyFrom, up) * (1f - EarthOnSteep * Mathf.InverseLerp(LevelFrom, SteepFrom, up));

    static ForestFar.Shape Made(IslandPlan plan, ForestFar.Shape s)
    {
        s.lets = new Vector2[s.verts.Length];
        GridRows.Each(s.n, j =>
        {
            for (int k = j * s.n; k < (j + 1) * s.n; k++)
            {
                float up = s.normals[k].y;
                if (s.ground[k] <= IslandFar.DryFrom || up <= BareBelow || !MadeLooks.Turf(plan.made, new Vector2(s.verts[k].x, s.verts[k].z))) continue;
                s.lets[k].x = Grassy(up);
            }
        });
        Crowns(s, WildCrownLets);
        return s;
    }

    static ForestFar.Shape Home(IslandPlan plan, ForestFar.Shape s)
    {
        if (s.things == null || s.crownOf == null) return s;
        int grid = s.n * s.n;
        s.lets = new Vector2[s.verts.Length];
        var grown = GrownGroundLook.Of(plan);
        for (int k = 0; k < grid; k++)
            s.lets[k].x = Grassy(s.normals[k].y + GrownGroundLook.SteeperAt(grown, s.ground[k])) * Mathf.InverseLerp(SandTo, GrassFrom, s.ground[k]) * (1f - s.rock[k]);
        Crowns(s, CrownLets);
        if (!HomeFall.On) Fall(plan, s);
        return s;
    }

    static void Crowns(ForestFar.Shape s, float lets)
    {
        for (int k = 0; s.crownOf != null && k < s.crownOf.Length; k++)
            s.lets[s.n * s.n + s.finerCorners + k] = new Vector2(s.crownOf[k] >= 0 ? lets : 0f, s.goesAt[k]);
    }

    static void Fall(IslandPlan plan, ForestFar.Shape s)
    {
        var falls = plan.Grown.falls;
        if (falls == null) return;
        int lip = Mathf.Clamp(plan.Grown.fallsLip, 0, falls.at.Count - 2);
        Vector2 from = falls.at[lip] - plan.centre, down = (falls.at[lip + 1] - falls.at[lip]).normalized;
        for (int k = 0; k < s.n * s.n; k++)
        {
            var off = new Vector2(s.verts[k].x, s.verts[k].z) - from;
            float along = Vector2.Dot(off, down), aside = Mathf.Abs(off.x * down.y - off.y * down.x);
            if (aside > s.step * 0.5f || along < -s.step * 0.5f || along > (falls.at[lip + 1] - falls.at[lip]).magnitude + s.step) continue;
            s.verts[k].y = Mathf.Max(s.ground[k], ForestFar.Under);
            s.colors[k] = White;
            s.lets[k] = Vector2.zero;
        }
    }
}

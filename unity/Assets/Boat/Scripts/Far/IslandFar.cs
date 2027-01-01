using System.Collections.Generic;
using UnityEngine;

// An island as it is seen from far off (B164, B168): every low island (the home island, the wreck island and every other) as numbers from its plan and its palms (IslandSeen.Palm); the forest island by ForestFar (For), on ForestFar's grid: the ground with each palm's crown laid over it as high as its top, coloured as the island is from afar: pale sand at the shore, green and dry gold-green grass, grey rock, the palms' crowns dark green. Nothing under the sea. Plain arithmetic for a worker thread; FarShapes draws it.
public static class IslandFar
{
    public const float Step = 4f, CrownDip = 2.5f, LowestCrown = 2.5f, DryFrom = 0.1f;
    public static readonly Color Sand = new(0.62f, 0.56f, 0.42f), Grass = new(0.16f, 0.26f, 0.09f), Dry = new(0.36f, 0.35f, 0.18f), Rock = new(0.3f, 0.29f, 0.26f), PalmsLit = new(0.1f, 0.18f, 0.05f);

    public delegate ForestFar.Shape Remade(IslandSeen plan, ForestFar.Shape shape);

    public static Remade Own;

    public static ForestFar.Shape For(IslandSeen plan, int worldSeed, bool woods = true)
    {
        plan = plan.AsSeenFromAfar;
        return plan.OwnGround ? plan.Kept(worldSeed, () => Worked(plan, worldSeed)) : Worked(plan, worldSeed, woods);
    }

    static ForestFar.Shape Worked(IslandSeen plan, int worldSeed, bool woods = true)
    {
        var shape = plan.Tall ? ForestFar.Make(plan, plan.Trees(), worldSeed) : Make(plan, plan.Palms(worldSeed, woods), worldSeed);
        if (!woods)
            for (int k = 0; k < shape.verts.Length - shape.standing; k++) shape.colors[k] = plan.WoodsFar(new Vector2(shape.verts[k].x, shape.verts[k].z), shape.colors[k]);
        if (Dulls(plan))
            for (int i = 0; i < shape.colors.Length; i++) shape.colors[i].a = DullsFar;
        shape.smoke = FarSights.Smoke(plan.Smoke, shape, plan.half, plan.seed);
        if (plan.BirdsWheel) shape.birds = FarSights.Birds(shape, plan.radius, plan.seed);
        return Own?.Invoke(plan, shape) ?? shape;
    }

    public static List<ForestFar.Top> Crowns(List<IslandSeen.Palm> palms)
    {
        var tops = new List<ForestFar.Top>(palms.Count);
        foreach (var p in palms)
        {
            var c = p.Crown;
            tops.Add(new ForestFar.Top { tip = new Vector3(c.x, p.at.y + p.height, c.y), crown = Mathf.Max(LowestCrown, p.crown), dip = p.dip > 0f ? p.dip : CrownDip, leaf = p.leaf, stem = p.height, round = p.round, stone = p.stone, heaps = p.heaps, bark = p.bark });
        }
        return tops;
    }

    public const int MadeMostPoints = 160;

    public const float OnItsOwnPoints = 1.0001f;

    public static float StepFor(IslandSeen plan) => plan.FarPoints > 1 ? plan.half * 2f / (plan.FarPoints - 1) * OnItsOwnPoints : plan.Made || plan.outline ? Mathf.Max(Step, plan.half * 2f / MadeMostPoints) : Step;

    public static ForestFar.Shape Make(IslandSeen plan, List<IslandSeen.Palm> palms, int worldSeed = 1) => plan.OwnGround ? Planted(plan, palms, worldSeed) : plan.Grown ? ForestFar.Lay(plan, StepFor(plan), Fronded(palms), ColourAt, DryFrom) : Standing(Walled(plan, ForestFar.Lay(plan, StepFor(plan), new List<ForestFar.Top>(), ColourAt, DryFrom)), Fronded(palms));

    public const float WallsUpright = 1.6f;

    static ForestFar.Shape Walled(IslandSeen plan, ForestFar.Shape on)
    {
        if (!plan.Made) return on;
        for (int k = 0; k < on.normals.Length; k++)
        {
            var n = on.normals[k];
            var local = new Vector2(on.verts[k].x, on.verts[k].z);
            var aside = plan.RockAside(local);
            on.verts[k] += new Vector3(aside.x, 0f, aside.y);
            float wall = 1f + WallsUpright * plan.RockShare(local);
            if (wall > 1f) on.normals[k] = new Vector3(n.x * wall, n.y, n.z * wall).normalized;
        }
        if (plan.RockFiner > 1) FarRockFiner.Lay(plan, on, plan.RockFiner);
        return on;
    }

    public const float PlantedStep = 8f;
    public static readonly Color Woods = new(0.066f, 0.105f, 0.035f), Slopes = new(0.075f, 0.055f, 0.03f), Fronds = new(0.094f, 0.138f, 0.046f, 1f);

    static List<ForestFar.Top> Fronded(List<IslandSeen.Palm> palms)
    {
        var tops = Crowns(palms);
        for (int k = 0; k < tops.Count; k++)
        {
            var t = tops[k];
            if (t.leaf.a <= 0f) (t.leaf, t.dip, t.palm) = (Fronds, FarWoods.PalmDip, true);
            tops[k] = t;
        }
        return tops;
    }

    static ForestFar.Shape Standing(ForestFar.Shape on, List<ForestFar.Top> tops)
    {
        if (tops.Count > 0) FarWoods.Stand(on, tops, new List<IslandSeen.Roof>());
        return on;
    }

    static ForestFar.Shape Planted(IslandSeen plan, List<IslandSeen.Palm> palms, int worldSeed)
    {
        float[] rock = null;
        int n = 0;
        var shape = ForestFar.Lay(plan, PlantedStep, new List<ForestFar.Top>(), (seen, local, ground, top, rocky, ashore, up) =>
        {
            n = n > 0 ? n : Mathf.CeilToInt(seen.half * 2f / PlantedStep) + 1;
            rock ??= new float[n * n];
            float step = seen.half * 2f / (n - 1);
            rock[Mathf.RoundToInt((local.z + seen.half) / step) * n + Mathf.RoundToInt((local.x + seen.half) / step)] = rocky;
            return ground < 1.6f || ashore < 6f ? Sand : rocky > 0.3f ? Rock : Color.Lerp(Slopes, Woods * (0.7f + 0.6f * ForestFar.Mottle(seen.seed, local.x, local.z)), Mathf.Clamp01((up - 0.42f) / 0.2f));
        }, DryFrom);
        if (palms.Count == 0) return shape;
        var tops = Fronded(palms);
        var heights = new float[n * n];
        for (int k = 0; k < heights.Length; k++) heights[k] = shape.verts[k].y;
        shape.colors = plan.GroundColours(worldSeed, heights, rock, FarWoods.Cover(tops, n, shape.step, plan.half), n, shape.step);
        FarWoods.Stand(shape, tops, plan.Roofs());
        return shape;
    }

    public const float DullsFar = 0f;

    public static bool Dulls(IslandSeen plan) => plan.Made || plan.outline;

    static Color ColourAt(IslandSeen plan, Vector3 local, float ground, float top, float rock, float ashore, float up)
    {
        float mottle = ForestFar.Mottle(plan.seed, local.x, local.z);
        if (plan.Made) return plan.RockFar(new Vector2(local.x, local.z), plan.MadeFar(new Vector2(local.x, local.z), 0.92f + 0.16f * mottle));
        if (rock > 0.3f) return Rock;
        if (ground < 1.6f || ashore < 6f) return Sand;
        float dry = Mathf.Clamp01((ground - 6f) / 18f + (1f - up) * 1.5f);
        return Color.Lerp(Grass, Dry, Mathf.Clamp01(dry * 0.7f + 0.3f * mottle));
    }
}

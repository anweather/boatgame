using System.Collections.Generic;
using UnityEngine;

// An island as it is seen from far off (B164, B168): every low island (the home island, the wreck island and every other) as numbers from its plan and its palms (IslandSeen.Palm); the forest island by ForestFar (For), on ForestFar's grid: the ground with each palm's crown laid over it as high as its top, coloured as the island is from afar: pale sand at the shore, green and dry gold-green grass, grey rock, the palms' crowns dark green. Nothing under the sea. Plain arithmetic for a worker thread; FarShapes draws it.
public static class IslandFar
{
    public const float Step = 4f, CrownDip = 2.5f, Canopied = 2f, LowestCrown = 2.5f, DryFrom = 0.1f;
    public static readonly Color Sand = new(0.62f, 0.56f, 0.42f), Grass = new(0.16f, 0.26f, 0.09f), Dry = new(0.36f, 0.35f, 0.18f), Rock = new(0.3f, 0.29f, 0.26f), Palms = new(0.06f, 0.12f, 0.035f), PalmsLit = new(0.1f, 0.18f, 0.05f), Slopes = new(0.11f, 0.15f, 0.03f), SlopesLit = new(0.2f, 0.24f, 0.06f), SlopesRock = new(0.17f, 0.15f, 0.08f);
    public const float SteepFrom = 0.62f, SteepWhole = 0.42f;

    public delegate ForestFar.Shape Remade(IslandSeen plan, ForestFar.Shape shape);

    public static Remade Own;

    public static ForestFar.Shape For(IslandSeen plan, int worldSeed)
    {
        plan = plan.AsSeenFromAfar;
        var shape = plan.Tall ? ForestFar.Make(plan, plan.Trees()) : Make(plan, plan.Palms(worldSeed));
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
            tops.Add(new ForestFar.Top { tip = new Vector3(c.x, p.at.y + p.height, c.y), crown = Mathf.Max(LowestCrown, p.crown), dip = p.dip > 0f ? p.dip : CrownDip, leaf = p.leaf });
        }
        return tops;
    }

    public const int MadeMostPoints = 160;

    public const float OnItsOwnPoints = 1.0001f;

    public static float StepFor(IslandSeen plan) => plan.FarPoints > 1 ? plan.half * 2f / (plan.FarPoints - 1) * OnItsOwnPoints : plan.Made || plan.outline ? Mathf.Max(Step, plan.half * 2f / MadeMostPoints) : Step;

    public static ForestFar.Shape Make(IslandSeen plan, List<IslandSeen.Palm> palms) => ForestFar.Lay(plan, StepFor(plan), Crowns(palms), ColourAt, DryFrom);

    public const float DullsFar = 0f;

    public static bool Dulls(IslandSeen plan) => plan.Made || plan.outline;

    static Color ColourAt(IslandSeen plan, Vector3 local, float ground, float top, float rock, float ashore, float up)
    {
        float mottle = ForestFar.Mottle(plan.seed, local.x, local.z);
        if (top > ground + Canopied) return Color.Lerp(Palms, PalmsLit, mottle);
        if (plan.Made) return plan.MadeFar(new Vector2(local.x, local.z), 0.92f + 0.16f * mottle);
        if (plan.Grown && ground >= ForestFar.MingledFrom && ashore >= 6f) return Color.Lerp(Color.Lerp(Slopes, SlopesLit, mottle), SlopesRock, Mathf.InverseLerp(SteepFrom, SteepWhole, up));
        if (rock > 0.3f) return Rock;
        if (ground < 1.6f || ashore < 6f) return Sand;
        float dry = Mathf.Clamp01((ground - 6f) / 18f + (1f - up) * 1.5f);
        return Color.Lerp(Grass, Dry, Mathf.Clamp01(dry * 0.7f + 0.3f * mottle));
    }
}

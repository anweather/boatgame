using System.Collections.Generic;
using UnityEngine;

// A low island as it is seen from far off (B164): the home island and the wreck island as numbers from their plans and their palms (PalmGroves), on ForestFar's grid: the ground with each palm's crown laid over it as high as its top, coloured as the island is from afar: pale sand at the shore, green and dry gold-green grass, grey rock, the palms' crowns dark green. Nothing under the sea. Plain arithmetic for a worker thread; FarIslands draws it.
public static class IslandFar
{
    public const float Step = 4f, CrownDip = 2.5f, Canopied = 2f, LowestCrown = 2.5f, DryFrom = 0.1f;
    public static readonly Color Sand = new(0.62f, 0.56f, 0.42f), Grass = new(0.16f, 0.26f, 0.09f), Dry = new(0.36f, 0.35f, 0.18f), Rock = new(0.3f, 0.29f, 0.26f), Palms = new(0.06f, 0.12f, 0.035f), PalmsLit = new(0.1f, 0.18f, 0.05f);

    public static List<IslandPlan> Seen(int worldSeed) => new() { IslandPlan.Home(worldSeed), IslandPlan.Wreck(worldSeed) };

    public static bool IsSeen(IslandPlan plan, int worldSeed)
    {
        if (plan.tall != null) return false;
        foreach (var p in Seen(worldSeed))
            if (p.centre == plan.centre) return true;
        return false;
    }

    public static List<ForestFar.Top> Crowns(List<PalmGroves.Palm> palms)
    {
        var tops = new List<ForestFar.Top>(palms.Count);
        foreach (var p in palms)
        {
            var c = p.Crown;
            tops.Add(new ForestFar.Top { tip = new Vector3(c.x, p.at.y + p.height, c.y), crown = Mathf.Max(LowestCrown, p.crown), dip = CrownDip });
        }
        return tops;
    }

    public static ForestFar.Shape Make(IslandPlan plan, List<PalmGroves.Palm> palms) => ForestFar.Lay(plan, Step, Crowns(palms), ColourAt, DryFrom);

    static Color ColourAt(IslandPlan plan, Vector3 local, float ground, float top, float rock, float ashore, float up)
    {
        float mottle = ForestFar.Mottle(plan.seed, local.x, local.z);
        if (top > ground + Canopied) return Color.Lerp(Palms, PalmsLit, mottle);
        if (rock > 0.3f) return Rock;
        if (ground < 1.6f || ashore < 6f) return Sand;
        float dry = Mathf.Clamp01((ground - 6f) / 18f + (1f - up) * 1.5f);
        return Color.Lerp(Grass, Dry, Mathf.Clamp01(dry * 0.7f + 0.3f * mottle));
    }
}

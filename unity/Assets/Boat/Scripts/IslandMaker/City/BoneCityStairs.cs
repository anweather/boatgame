using UnityEngine;
using static BoneCityParts;
using static BoneKit;

// The bone city's vertebra stair: a flight of single vertebrae with its head, foot and rib rail, and the landing between two flights.
public static class BoneCityStairs
{
    public const float StairTread = 0.55f, StairRiser = 0.3f, StairDisc = 0.62f, StairFan = 0.5f, StairCore = 0.45f, StairWide = 3f, LandingHigh = 0.42f;
    const int StairGrowth = 150;

    public static int StairSteps(float depth) => Mathf.FloorToInt(depth / StairTread);

    public static float FlightDepth(int steps) => steps * StairTread + 0.02f;

    public static void Stair(KitRecipe r) => FlightOf(r, true, true);

    public static KitRecipe Flight(int steps, int seed, bool head, bool foot, int rail = 0)
    {
        var r = new KitRecipe(Id, "vertebra stair", BuildingRole.Street, false, StairWide, FlightDepth(steps), seed);
        FlightOf(r, head, foot);
        if (rail != 0)
        {
            float x = rail < 0 ? RailIn : r.frontage - RailIn;
            var feet = new System.Collections.Generic.List<Vector3>();
            for (int k = 0; k < steps - 1; k += RailPostsEvery) feet.Add(new Vector3(x, k * StairRiser, (k + 0.5f) * StairTread));
            feet.Add(new Vector3(x, (steps - 1) * StairRiser, (steps - 0.5f) * StairTread));
            RibRail(r, feet);
        }
        return r;
    }

    public static KitRecipe Landing(float wide, float deep, int seed, bool rail = false)
    {
        var r = LandingOf(wide, deep, seed);
        if (rail)
        {
            var feet = new System.Collections.Generic.List<Vector3>();
            int n = Mathf.Max(1, Mathf.RoundToInt((deep - RailIn * 2f) / 1.3f));
            for (int i = 0; i <= n; i++) feet.Add(new Vector3(RailIn, LandingHigh - StairRiser, Mathf.Lerp(RailIn, deep - RailIn, i / (float)n)));
            RibRail(r, feet);
        }
        return r;
    }

    public const float RailIn = 0.18f, StairRailHigh = 0.95f;
    const int RailPostsEvery = 4;

    static void RibRail(KitRecipe r, System.Collections.Generic.List<Vector3> feet)
    {
        for (int i = 0; i < feet.Count; i++)
        {
            float u = Seeded.Unit(r.seed, StairGrowth + 60 + i), high = StairRailHigh + StairRiser + (u - 0.5f) * 0.1f;
            KitParts.Post(r, Rib, feet[i], high, 0.12f);
            r.Begin(KitPart.Footing, Vertebra);
            r.Add(SolidShape.Round, Vertebra, feet[i] + Vector3.up * (high + 0.06f), new Vector3(0.24f, 0.16f, 0.24f), Quaternion.identity);
        }
        for (int i = 1; i < feet.Count; i++)
            KitParts.Beam(r, Rib, feet[i - 1] + Vector3.up * (StairRailHigh + StairRiser * 0.5f), feet[i] + Vector3.up * (StairRailHigh + StairRiser * 0.5f), 0.08f);
    }

    static KitRecipe LandingOf(float wide, float deep, int seed)
    {
        var r = new KitRecipe(Id, "stair landing", BuildingRole.Street, false, wide, deep, seed);
        r.Bones = BoneForm.AlongY;
        r.Begin(KitPart.Stair, Vertebra);
        int across = Mathf.Max(1, Mathf.RoundToInt((wide - 0.2f) / 1.2f)), along = Mathf.Max(1, Mathf.RoundToInt((deep - 0.2f) / 1.2f));
        float w = (wide - 0.2f) / across, d = (deep - 0.2f) / along;
        for (int i = 0; i < across; i++)
            for (int j = 0; j < along; j++)
            {
                float u = Seeded.Unit(seed, StairGrowth + 200 + i * 17 + j);
                r.Add(SolidShape.Box, Vertebra, new Vector3(0.1f + (i + 0.5f) * w, LandingHigh * 0.5f, 0.1f + (j + 0.5f) * d), new Vector3(w * Mathf.Lerp(0.94f, 1.02f, u), LandingHigh, d * Mathf.Lerp(0.94f, 1.02f, u)), Quaternion.Euler(0f, (u - 0.5f) * 10f, 0f));
            }
        r.Bones = BoneForm.Fitted;
        r.Shut("a landing of a stair");
        return r;
    }

    static void FlightOf(KitRecipe r, bool head, bool foot)
    {
        int steps = StairSteps(r.depth);
        LaidTreads(r, steps);
        if (head) StairHead(r, steps);
        if (foot) StairFoot(r);
        r.Block(SolidShape.Prism, Vertebra, new Vector3(0.3f, 0f, 0f), new Vector3(r.frontage - 0.3f, steps * StairRiser, r.depth), 90f);
        r.Shut("a street of steps");
    }

    static void LaidTreads(KitRecipe r, int steps)
    {
        float mid = r.frontage * 0.5f, half = r.frontage * 0.5f - 0.3f;
        for (int k = 0; k < steps; k++)
        {
            float top = (k + 1) * StairRiser, z0 = k * StairTread;
            if (k > 0) KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(mid - StairCore, 0f, z0), new Vector3(mid + StairCore, top - StairRiser * 0.5f, z0 + StairTread));
            r.Bones = BoneForm.AlongY;
            r.Begin(KitPart.Stair, Vertebra);
            for (int side = 0; side < 2; side++)
            {
                float u = Seeded.Unit(r.seed, StairGrowth + k * 2 + side);
                float wide = half * Mathf.Lerp(0.92f, 1.04f, u), x = mid + (side == 0 ? -1f : 1f) * (wide * 0.5f - 0.02f);
                float deep = StairDisc * Mathf.Lerp(0.95f, 1.08f, u), z = Mathf.Max(z0 + StairTread * 0.5f + (u - 0.5f) * 0.06f, deep * 0.5f + 0.12f);
                z = Mathf.Min(z, r.depth - deep * 0.5f - 0.12f);
                r.Add(SolidShape.Box, Vertebra, new Vector3(x, top - StairRiser * 0.5f, z), new Vector3(wide, StairRiser, deep), Quaternion.Euler(0f, (u - 0.5f) * 8f, 0f));
            }
            r.Bones = BoneForm.Fitted;
        }
    }

    static void StairHead(KitRecipe r, int steps)
    {
        float top = steps * StairRiser, head = steps * StairTread;
        KitParts.Arch(r, Rib, Vertebra, 0.55f, r.frontage - 0.55f, Mathf.Max(head - 0.3f, 0.3f), 0.26f, top, 0.35f, 2.6f, 0.22f);
    }

    static void StairFoot(KitRecipe r)
    {
        r.Bones = BoneForm.AlongY;
        r.Begin(KitPart.Stair, Vertebra);
        for (int i = 0; i < 2; i++)
        {
            float s = i == 0 ? -1f : 1f, x = r.frontage * 0.5f + s * (r.frontage * 0.5f - 0.45f);
            r.Add(SolidShape.Box, Vertebra, new Vector3(x, 0.07f, StairFan * 0.5f + 0.12f), new Vector3(0.6f, 0.14f, StairFan), Quaternion.Euler(0f, -s * 20f, 0f));
        }
        r.Bones = BoneForm.Fitted;
        foreach (float x in new[] { 0.2f, r.frontage - 0.2f })
        {
            KitParts.Post(r, Rib, new Vector3(x, 0f, StairFan + 0.15f), 0.8f, 0.16f);
            r.Begin(KitPart.Footing, Vertebra);
            r.Add(SolidShape.Round, Vertebra, new Vector3(x, 0.92f, StairFan + 0.15f), new Vector3(0.36f, 0.25f, 0.36f), Quaternion.identity);
        }
    }
}

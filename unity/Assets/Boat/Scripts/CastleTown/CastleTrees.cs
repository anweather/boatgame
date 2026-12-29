using System.Collections.Generic;
using UnityEngine;

// The pines of the castle town's island (#1824), from before anybody came to today: where each stands, how tall it is, and in which step it was felled (0 never). A tree that came after a step carries that step and ninety.
public enum CastleWood : byte { Spruce, Pine, Young, Aspen, Snag, Windfall, Bush, Fern, Oak, Fruit }

public readonly struct CastleTree
{
    public readonly Vector2 at;
    public readonly float foot, high;
    public readonly CastleWood kind;
    public readonly int step;

    public CastleTree(Vector2 at, float foot, float high, CastleWood kind, int step)
    {
        this.at = at;
        this.foot = foot;
        this.high = high;
        this.kind = kind;
        this.step = step;
    }
}

public static class CastleTrees
{
    public const float Apart = 7.4f, Bowshot = 95f;
    public const int Stands = 90;

    public static List<CastleTree> Of(CastlePlan plan)
    {
        var made = new List<CastleTree>();
        for (float y = -640f; y < 730f; y += Apart)
            for (float x = -470f; x < 680f; x += Apart)
            {
                int i = Mathf.RoundToInt(x * 3f), j = Mathf.RoundToInt(y * 3f), seed = plan.recipe.seed;
                var p = new Vector2(x + (Seeded.Unit(seed, i, j, 1) - 0.5f) * Apart * 0.9f, y + (Seeded.Unit(seed, i, j, 2) - 0.5f) * Apart * 0.9f);
                if (plan.land.Inland(p) < 9f || plan.land.High(p) < 2.4f || plan.land.Steep(p) > 0.95f || plan.land.stream.Off(p) < 4.5f) continue;
                if (Seeded.Unit(seed, i, j, 4) > 0.55f + 0.7f * CastleNoise.Rolling(p, 70f, seed + 31)) continue;
                int felled = Felled(plan, p);
                float age = Seeded.Unit(seed, i, j, 3), edge = CastleNoise.Rolling(p, 26f, seed + 33), high = 11f + 9f * age + 4f * edge;
                if (felled == 5 && Cleared(plan, p) < 16f && age < 0.3f) made.Add(new CastleTree(p, plan.ground.High(p) - 0.1f, 2f + age * 6f, CastleWood.Young, 95));
                var kind = Kind(plan, p, Seeded.Unit(seed, i, j, 5));
                if (kind == CastleWood.Young) high *= 0.42f;
                if (kind == CastleWood.Aspen) high *= 0.72f;
                made.Add(new CastleTree(p, (felled == 0 ? plan.ground.High(p) : plan.land.High(p)) - 0.15f, high, kind, felled));
                if (felled == 0) Under(plan, made, p, i, j);
            }
        Planted(plan, made);
        return made;
    }

    static CastleWood Kind(CastlePlan plan, Vector2 p, float dice)
    {
        float open = CastleNoise.Rolling(p, 48f, plan.recipe.seed + 37), wet = Mathf.Clamp01(1f - plan.land.stream.Off(p) / 26f), high = Mathf.Clamp01((plan.land.High(p) - 55f) / 40f);
        if (dice < 0.035f) return CastleWood.Snag;
        if (dice < 0.05f + 0.35f * wet + 0.16f * Mathf.Clamp01((open - 0.55f) * 6f)) return CastleWood.Aspen;
        if (dice < 0.62f && open + 0.35f * high > 0.52f) return CastleWood.Pine;
        return dice > 0.84f ? CastleWood.Young : CastleWood.Spruce;
    }

    static void Under(CastlePlan plan, List<CastleTree> made, Vector2 p, int i, int j)
    {
        int seed = plan.recipe.seed;
        float edge = Mathf.Clamp01((Cleared(plan, p) + 34f) / 34f), light = Mathf.Max(edge, 0.6f * CastleNoise.Rolling(p, 21f, seed + 38));
        for (int k = 0; k < 3; k++)
        {
            float dice = Seeded.Unit(seed, i, j, 11 + k);
            if (dice > 0.12f + 0.5f * light) continue;
            Vector2 at = p + CastleMason.Round(1.6f + 2.4f * Seeded.Unit(seed, i, j, 21 + k), 360f * Seeded.Unit(seed, i, j, 31 + k));
            bool log = dice < 0.022f, bush = dice < 0.2f * edge + 0.05f;
            made.Add(new CastleTree(at, plan.ground.High(at) - 0.05f, log ? 0.5f + 16f * dice : bush ? 1f + 5f * dice : 0.7f + dice, log ? CastleWood.Windfall : bush ? CastleWood.Bush : CastleWood.Fern, 0));
        }
    }

    static int Felled(CastlePlan plan, Vector2 p)
    {
        if (p.x < -120f && Mathf.Abs(p.y) < 172f) return 1;
        foreach (var w in plan.ways)
        {
            if (w.main && w.line.Off(p) < 17f) return 2;
            if (w.track && w.line.Off(p) < 4.5f) return 5;
        }
        if (p.x > 395f && Mathf.Abs(p.y) < 122f) return 2;
        if (plan.InTown(p)) return 3;
        return Cleared(plan, p) > 0f ? 5 : 0;
    }

    public static float Cleared(CastlePlan plan, Vector2 p)
    {
        float ragged = (CastleNoise.Rolling(p, 42f, plan.recipe.seed + 35) - 0.5f) * 46f + (CastleNoise.Rolling(p, 13f, plan.recipe.seed + 36) - 0.5f) * 14f, most = 26f - plan.townWall.Off(p) - plan.recipe.town.ditch;
        if (plan.InTown(p)) return 99f;
        most = Mathf.Max(most, 34f - plan.holdWall.Off(p));
        foreach (var g in plan.gates)
            if (!g.ofCastle) most = Mathf.Max(most, Bowshot - (g.at + g.outward * 25f - p).magnitude + ragged * 0.4f);
        float south = Mathf.Min(Mathf.Min(p.x + 175f, 432f - p.x) * 0.8f, Mathf.Min(-118f - p.y, p.y + 398f + ragged * 0.6f));
        most = Mathf.Max(most, south + ragged * 0.7f);
        most = Mathf.Max(most, Mathf.Min(60f - Mathf.Abs(p.x - 402f), 150f - Mathf.Abs(p.y)) + ragged * 0.4f);
        return most - Mathf.Clamp01((plan.land.Steep(p) - 0.2f) / 0.15f) * 60f;
    }

    static void Planted(CastlePlan plan, List<CastleTree> made)
    {
        void One(Vector2 p, float high, int step, CastleWood kind = CastleWood.Oak) => made.Add(new CastleTree(p, plan.ground.High(p) - 0.1f, high, kind, step));
        for (int i = 0; i < 9; i++)
            for (int j = 0; j < 5; j++) One(new Vector2(196f + i * 8.5f + (Seeded.Unit(5, i, j, 1) - 0.5f) * 1.6f, -240f + j * 8.5f + (Seeded.Unit(5, i, j, 2) - 0.5f) * 1.6f), 4.4f + Seeded.Unit(5, i, j, 3) * 1.6f, 95, CastleWood.Fruit);
        for (int k = 0; k < 11; k++)
            for (int s = -1; s <= 1; s += 2) One(new Vector2(-172f - k * 13f, s * 10.5f), 8.4f + 1.4f * Seeded.Unit(6, k, s + 1), 91);
        foreach (var (x, z) in new[] { (-250f, 50f), (-262f, 58f), (-244f, -42f), (-300f, -78f), (-306f, 74f), (-196f, -30f), (-206f, 34f), (-312f, -48f), (-318f, 50f), (-208f, 108f), (-178f, 74f), (-250f, -116f) }) One(new Vector2(x, z), 7.5f + 3f * Seeded.Unit(8, (int)x, (int)z), 91);
        foreach (var (at, high) in plan.bushes) One(at, high, 95, CastleWood.Bush);
        foreach (var p in CastleLife.Gaps(plan))
            if (Seeded.Unit(9, (int)(p.x * 3f), (int)(p.y * 3f)) < 0.42f) One(p, 4.2f + 4f * Seeded.Unit(10, (int)(p.x * 3f), (int)(p.y * 3f)), 93, Seeded.Unit(11, (int)(p.x * 3f), (int)(p.y * 3f)) < 0.55f ? CastleWood.Fruit : CastleWood.Oak);
    }
}

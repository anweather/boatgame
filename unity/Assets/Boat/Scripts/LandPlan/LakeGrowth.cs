using System.Collections.Generic;
using UnityEngine;

// What grows in the water of a planted isle's lakes (#1770): lilies in patches on the quiet water of the bays, reeds from the wet edge out to where they can still stand. By place and seed.
public sealed class LakeGrowth
{
    public const float LilyEvery = 1.55f, LilyFrom = 0.3f, LilyTo = 1.7f, ReedEvery = 1.15f, ReedFrom = 0.03f, ReedTo = 0.75f;

    readonly RiverLand land;
    readonly RiverStill still;
    readonly List<LivingStood> into;

    LakeGrowth(RiverLand land, RiverStill still, List<LivingStood> into) => (this.land, this.still, this.into) = (land, still, into);

    public static void Grow(RiverLand land, List<LivingStood> into)
    {
        foreach (var still in land.stills)
        {
            if (still.kind != RiverStill.Kind.Lake) continue;
            var here = new LakeGrowth(land, still, into);
            here.Try(LilyEvery, here.Lily);
            here.Try(ReedEvery, here.Reed);
        }
    }

    void Try(float every, System.Action<Vector2, float, int, int> one)
    {
        int across = Mathf.CeilToInt((still.half.x + LakeSheet.Beyond) / every), up = Mathf.CeilToInt((still.half.y + LakeSheet.Beyond) / every);
        for (int k = 0; k < (2 * across + 1) * (2 * up + 1); k++)
        {
            int i = k % (2 * across + 1) - across, j = k / (2 * across + 1) - up;
            var p = still.at + new Vector2(i + U(i, j, 1), j + U(i, j, 2)) * every;
            if (still.Out(p) < 1.5f) one(p, still.level - land.At(p).ground, i, j);
        }
    }

    float U(int i, int j, int what) => RiverNoise.Hash(LakeSheet.Seed + 10 + what + still.seed * 7, i, j);

    void Lily(Vector2 p, float deep, int i, int j)
    {
        if (deep < LilyFrom || deep > LilyTo || LakeSheet.Bay(p) < 0.3f || RiverNoise.At(LakeSheet.Seed + 1, p.x / 7.5f, p.y / 7.5f) < 0.08f || U(i, j, 3) > 0.88f) return;
        Stand(IslandPlant.WaterLily, p, still.level + LakeSheet.Over + 0.015f, 0.8f + 0.7f * U(i, j, 4), i, j, 1f);
    }

    void Reed(Vector2 p, float deep, int i, int j)
    {
        if (deep < ReedFrom || deep > ReedTo || LakeSheet.Bay(p) * 0.8f + RiverNoise.At(LakeSheet.Seed + 2, p.x / 5.5f, p.y / 5.5f) * 0.7f < 0.42f) return;
        Stand(IslandPlant.SwordGrass, p, land.At(p).ground - 0.05f, 0.62f + 0.38f * U(i, j, 4), i, j, 1f + 0.7f * Mathf.Max(deep, 0f));
    }

    void Stand(IslandPlant kind, Vector2 p, float foot, float size, int i, int j, float tall) => into.Add(new LivingStood { kind = kind, shape = (byte)(U(i, j, 5) * 2.99f), at = p, size = size, high = size * tall, turn = 360f * U(i, j, 6), old = true, footed = true, foot = foot });
}

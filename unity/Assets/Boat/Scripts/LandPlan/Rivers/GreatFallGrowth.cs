// What grows on the moor round a great fall's rim (646, -great-fall): the ground there is the rock's own top, which the island's planting takes for a hollow and leaves bare, so heather, tussock and bilberry are laid on it here in the drifts the moor stands in, nearer to the edge than a metre only here and there, thin and low where the spray strips the ground beside the water, and never on the way.
using System.Collections.Generic;
using UnityEngine;

public static class GreatFallGrowth
{
    public const float Every = 0.62f, Back = 10.5f, Brink = 0.45f, Stripped = 1.2f, Grown = 6.5f;

    public static List<PlantedPiece> Grow(RiverLand land)
    {
        var into = new List<PlantedPiece>();
        var great = land.great;
        int seed = land.seed + 646, k = 0;
        for (float along = GreatFallRim.Ends + 1f; along < great.rim.Long - GreatFallRim.Ends - 1f; along += Every)
        {
            Vector2 rim = great.rim.Point(along), outs = great.rim.Out(along);
            for (float back = Brink; back < Back; back += Every)
            {
                k++;
                float U(int what) => RiverNoise.Hash(seed, k, what);
                var local = rim - outs * (back + Every * U(1)) + new Vector2(-outs.y, outs.x) * (Every * (U(2) - 0.5f));
                float aside = Mathf.Abs(local.x) - great.fall.half;
                if (local.y < 6f && aside < Stripped) continue;
                var p = great.Out(local);
                if (great.OffTheWay(p) < GreatFall.WayHalf + 0.35f) continue;
                var here = land.At(p);
                if (here.level > here.ground - 0.1f || Steep(land, p, here.ground, out var up)) continue;
                float spared = local.y < 6f ? RiverNoise.Ease(Stripped, Grown, aside) : 1f, edge = RiverNoise.Ease(0f, 2.2f, back), drift = RiverNoise.At(seed, p.x / 6.3f, p.y / 6.3f) + 0.45f * RiverNoise.At(seed + 1, p.x / 1.9f, p.y / 1.9f);
                if (U(3) > (0.25f + 0.6f * edge) * (0.25f + 0.75f * spared)) continue;
                var kind = drift > 0.02f ? IslandPlant.Heather : drift < -0.3f ? IslandPlant.Bilberry : IslandPlant.Tussock;
                if (kind == IslandPlant.Tussock && U(6) > 0.72f) continue;
                float size = Mathf.Lerp(0.6f, 1.2f, U(4)) * Mathf.Lerp(0.55f, 1f, spared) * Mathf.Lerp(0.7f, 1f, edge);
                into.Add(new PlantedPiece { kind = kind, shape = (byte)(U(5) * (kind == IslandPlant.Tussock ? 2.99f : 1.99f)), at = new Vector3(p.x, here.ground - 0.02f, p.y), size = size, high = size, turn = U(7) * 360f, up = up });
            }
        }
        return into;
    }

    static bool Steep(RiverLand land, Vector2 p, float ground, out Vector3 up)
    {
        float x = land.At(p + new Vector2(0.4f, 0f)).ground - ground, z = land.At(p + new Vector2(0f, 0.4f)).ground - ground;
        up = new Vector3(-x / 0.4f, 1f, -z / 0.4f).normalized;
        return Mathf.Abs(x) > 0.4f || Mathf.Abs(z) > 0.4f;
    }
}

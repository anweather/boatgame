// What grows at a brook (#1819): nothing in its bed, and thick at its edge, so that one half looks for the water: ferns and long grass leaning over it, moss on its banks, the great leaves of the warm islands, rushes where it lies easy, more by the falls and in the shade of its notch, thinner farther up the bank. On the cold island and the rusty one the long grass alone, on the other strange ones nothing.
using System.Collections.Generic;
using UnityEngine;

public static class BrookGrowth
{
    public const float Wide = 1.7f, Edge = 0.12f;

    static readonly string[] north = { "downs", "moor", "pines", "thorn" }, warm = { "jungle", "palms", "bamboo", "mangrove", "birdmount", "organ", "cone" }, dry = { "ice", "rust" };

    public static RiverClad CladOf(string biome) => System.Array.IndexOf(north, biome) >= 0 ? RiverClad.North : System.Array.IndexOf(warm, biome) >= 0 ? RiverClad.Warm : RiverClad.Bare;
    public static List<PlantedPiece> Grow(BrookLand land)
    {
        var into = new List<PlantedPiece>();
        var clad = CladOf(land.biome);
        if (clad == RiverClad.Bare && System.Array.IndexOf(dry, land.biome) < 0) return into;
        for (int b = 0; b < land.brooks.Count; b++)
        {
            var steps = land.brooks[b].steps;
            for (int k = 1; k < steps.Length - 1; k++)
                for (int side = -1; side <= 1; side += 2)
                {
                    One(land, clad, b, k, side, 0, into);
                    One(land, clad, b, k, side, 1, into);
                }
        }
        return into;
    }

    static void One(BrookLand land, RiverClad clad, int b, int k, int side, int again, List<PlantedPiece> into)
    {
        var s = land.brooks[b].steps[k];
        if (s.crossed || s.sand > 0.4f) return;
        int salt = b * 100003 + k * 2 + (side + 1) / 2 + again * 7000003;
        float U(int what) => RiverNoise.Hash(land.seed + 80 + what, salt, 3);
        float along = k * Brook.Every, clump = RiverNoise.Along(land.seed + 41 + b * 2 + (side + 1) / 2, along / 1.9f), drift = RiverNoise.Along(land.seed + 71 + b, along / 7f), far = U(0), off = Edge + (Wide - Edge) * far * far;
        var p = s.at + new Vector2(-s.way.y, s.way.x) * (side * (s.half + off)) + s.way * ((U(1) - 0.5f) * 0.25f);
        if (!land.Beside(p, out var beside) || beside.beyond < Edge * 0.8f) return;
        var here = land.At(p);
        if (land.DownTheFace(p, here)) return;
        float pick = U(2), grown = U(3), turn = U(4), thick = Mathf.Clamp01(0.62f + 0.75f * clump) * Mathf.Lerp(1f, 0.4f, far * far);
        var lean = -new Vector2(-s.way.y, s.way.x) * side;
        void Put(IslandPlant kind, int shapes, float size, float high, float leans)
        {
            var up = new Vector3(lean.x * leans, 1f, lean.y * leans).normalized;
            into.Add(new PlantedPiece { kind = kind, shape = (byte)(kind == IslandPlant.SwordGrass && turn < 0.93f ? 2 : (int)(turn * 97f) % shapes), at = new Vector3(p.x, here.ground - 0.03f, p.y), size = size, high = size * high, turn = turn * 360f, up = up });
        }
        if (pick > thick * 0.8f) return;
        float kind_ = U(5), over = Mathf.Lerp(0.5f, 0.12f, far), wet = s.still * 0.5f + s.churn;
        if (clad == RiverClad.Bare)
        {
            if (pick < thick * 0.4f) Put(IslandPlant.SwordGrass, 3, 0.24f + 0.24f * grown, 1f, over * 1.2f);
        }
        else if (clad == RiverClad.Warm && kind_ < 0.07f && off > 0.45f && drift > -0.2f) Put(IslandPlant.Taro, 3, 0.4f + 0.35f * grown, 1f, over * 0.6f);
        else if (kind_ < 0.34f + 0.25f * drift + 0.1f * wet) Put(IslandPlant.WoodFern, 3, 0.34f + 0.42f * grown * grown, 0.95f, over);
        else if (kind_ < 0.93f) Put(IslandPlant.SwordGrass, 3, 0.24f + 0.26f * grown, 1f, over * 1.2f);
        else if (clad == RiverClad.North && off > 0.5f) Put(drift > 0f ? IslandPlant.Foxglove : IslandPlant.Bluebell, 2, 0.6f + 0.35f * grown, 1f, over * 0.4f);
        else Put(IslandPlant.MossCushion, 2, 0.3f + 0.3f * grown, 0.8f, over * 0.3f);
    }
}

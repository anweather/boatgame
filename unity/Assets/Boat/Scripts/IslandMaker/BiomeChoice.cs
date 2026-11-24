using System.Collections.Generic;
using UnityEngine;

// How a square's biome is chosen (D31). Each biome's fit to the square's warmth, wetness and strangeness is sharpened, so climate decides where a biome lives, and then scaled by a balance worked out once for the world: over every square's climate, the balances are adjusted a few rounds until each biome's expected part of the world is its share (ordinary biomes a little more, the bizarre a little less). One biome is then drawn by the seed (D2). So no biome whose climate is the sea's middle takes the sea, and every biome still lives where its climate is.
public static class BiomeChoice
{
    public const float Sharp = 12f;
    public const int Rounds = 12;

    static readonly Dictionary<int, float[]> balances = new();

    public static float Weight(int worldSeed, int b, float warm, float wet, float strange) => Raw(b, warm, wet, strange) * Balance(worldSeed)[b];

    static float Raw(int b, float warm, float wet, float strange) => Mathf.Pow(Biomes.All[b].Fit(warm, wet, strange), Sharp);

    public static Biome Draw(int worldSeed, float warm, float wet, float strange, float roll)
    {
        var balance = Balance(worldSeed);
        float total = 0f;
        for (int b = 0; b < Biomes.All.Length; b++) total += Raw(b, warm, wet, strange) * balance[b];
        float pick = roll * total;
        for (int b = 0; b < Biomes.All.Length; b++)
        {
            pick -= Raw(b, warm, wet, strange) * balance[b];
            if (pick < 0f) return Biomes.All[b];
        }
        return Biomes.All[Biomes.All.Length - 1];
    }

    public static float[] Balance(int worldSeed)
    {
        lock (balances)
        {
            if (balances.TryGetValue(worldSeed, out var known)) return known;
            int count = Biomes.All.Length;
            var climates = new List<Vector3>();
            int west = -World.SquaresAround / 2, south = -World.SquaresNorthSouth / 2;
            for (int j = south; j < south + World.SquaresNorthSouth; j++)
                for (int i = west; i < west + World.SquaresAround; i++) climates.Add(IslandRecipe.ClimateOf(worldSeed, i, j));
            var raw = new float[climates.Count * count];
            for (int c = 0; c < climates.Count; c++)
                for (int b = 0; b < count; b++) raw[c * count + b] = Raw(b, climates[c].x, climates[c].y, climates[c].z) + 1e-12f;
            float shares = 0f;
            foreach (var biome in Biomes.All) shares += biome.share;
            var balance = new float[count];
            for (int b = 0; b < count; b++) balance[b] = 1f;
            for (int round = 0; round < Rounds; round++)
            {
                var expected = new float[count];
                for (int c = 0; c < climates.Count; c++)
                {
                    float total = 0f;
                    for (int b = 0; b < count; b++) total += raw[c * count + b] * balance[b];
                    for (int b = 0; b < count; b++) expected[b] += raw[c * count + b] * balance[b] / total;
                }
                for (int b = 0; b < count; b++)
                {
                    float want = Biomes.All[b].share / shares * climates.Count;
                    balance[b] *= Mathf.Clamp(want / Mathf.Max(expected[b], 1e-6f), 0.2f, 5f);
                }
            }
            balances[worldSeed] = balance;
            return balance;
        }
    }
}

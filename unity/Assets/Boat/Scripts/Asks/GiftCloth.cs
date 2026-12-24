using System.Collections.Generic;
using UnityEngine;

// The cloth the village leaves on its board (#1655, VillageGift): a square of saffron cloth hung by a cord from a wooden peg driven in PegOut behind it, its four corners drawn up into one knot over a heap of bronze coins that show in the gaps between them, as a building kit recipe in shared looks; the origin the peg, hanging down, +z toward whoever stands before the board. No more coins are drawn than Shown, however many there are.
public static class GiftCloth
{
    public const float Cord = 0.05f, Deep = 0.24f, Round = 0.105f, CoinRound = 0.017f, CoinThick = 0.005f, PegOut = 0.05f, Reaches = 0.22f;
    public const int Shown = 11, Corners = 4;
    public static readonly Vector3 Middle = new(0f, -Cord - Deep * 0.55f, 0f);

    static float Rises(float around) => Mathf.Pow(Mathf.Abs(Mathf.Cos(around * Corners * 0.5f)), 2.4f);

    static Vector3 Cloth(float around, float up)
    {
        float corner = Rises(around), rim = Mathf.Lerp(-Cord - Deep * 0.5f, -Cord - 0.012f, corner), foot = -Cord - Deep;
        float belly = Mathf.Sin(Mathf.Min(1f, up * 1.35f) * Mathf.PI * 0.5f) * Round, drawnIn = Mathf.Max(0f, up - 0.55f) / 0.45f;
        float round = Mathf.Lerp(belly, Mathf.Lerp(Round * 0.96f, 0.011f, corner), drawnIn * drawnIn) * (1f + 0.05f * Mathf.Sin(around * 9f) * up);
        float high = Mathf.Lerp(foot, rim, up * up * 0.55f + up * 0.45f);
        return new Vector3(Mathf.Sin(around) * round, high, Mathf.Cos(around) * round);
    }

    public static KitRecipe Of(int coins, int seed)
    {
        var r = KitRecipe.Thing("home", "a cloth on the board", 0f, 0f, seed);
        var g = new Grown(r);
        const int around = 28, rows = 9;
        g.Sheet(around, rows, (i, j) => Cloth(2f * Mathf.PI * i / around, j / (float)rows), (_, _) => CityLooks.Saffron, true);
        g.Sheet(around, rows, (i, j) => Cloth(-2f * Mathf.PI * i / around, j / (float)rows) * 0.985f + Vector3.down * 0.0015f, (_, _) => CityLooks.Saffron, true);
        var knot = new Vector3(0f, -Cord - 0.008f, 0f);
        g.Tube(new[] { knot + Vector3.down * 0.016f, knot, knot + Vector3.up * 0.014f }, t => 0.013f + 0.007f * Mathf.Sin(t * Mathf.PI), 10, (_, _) => CityLooks.Saffron);
        for (int k = 0; k < Corners; k++)
        {
            float a = 2f * Mathf.PI * (k + 0.12f * (Seeded.Short(seed, k) - 0.5f)) / Corners;
            var out_ = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
            var side = new Vector3(out_.z, 0f, -out_.x);
            g.Leaf(3, 5, (i, j) =>
            {
                float t = j / 5f, wide = 0.026f * Mathf.Sin(Mathf.Min(1f, t * 1.6f) * Mathf.PI * 0.5f) * (1f - 0.75f * t * t);
                return knot + out_ * (0.075f * t) + Vector3.up * (0.03f * Mathf.Sin(t * 2.6f) - 0.018f * t * t) + side * ((i / 3f - 0.5f) * 2f * wide);
            }, CityLooks.Saffron, CityLooks.Saffron);
        }
        g.Tube(new[] { new Vector3(0f, -0.004f, -PegOut), new Vector3(0f, 0.004f, 0.014f) }, _ => 0.006f, 7, (_, _) => CityLooks.DarkWood);
        g.Tube(new[] { knot, new Vector3(0.004f, -Cord * 0.5f, 0.002f), Vector3.zero }, _ => 0.004f, 6, (_, _) => CityLooks.BarkCord);
        foreach (var (at, turn) in CoinsAt(coins, seed))
            g.Tube(new[] { at - turn * Vector3.up * (CoinThick * 0.5f), at + turn * Vector3.up * (CoinThick * 0.5f) }, _ => CoinRound, 12, (_, _) => CityLooks.Bronze);
        return r;
    }

    public static List<(Vector3 at, Quaternion turn)> CoinsAt(int coins, int seed)
    {
        var all = new List<(Vector3, Quaternion)>();
        for (int k = 0; k < Mathf.Min(coins, Shown); k++)
        {
            float a = (k * 137.5f + 40f * Seeded.Short(seed, 20 + k)) * Mathf.Deg2Rad, off = k == 0 ? 0f : Round * (0.34f + 0.3f * (k % 3) / 2f);
            float high = -Cord - Deep * 0.52f + 0.03f * (1f - off / Round) + CoinThick * (k % 2);
            all.Add((new Vector3(Mathf.Sin(a) * off, high, Mathf.Cos(a) * off), Quaternion.Euler(20f * (Seeded.Short(seed, 40 + k) - 0.5f) + 16f * Mathf.Cos(a), 0f, -16f * Mathf.Sin(a))));
        }
        return all;
    }
}

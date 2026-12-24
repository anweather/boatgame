using System.Collections.Generic;
using UnityEngine;

// What a purse, an open palm and a chest of coins look like (#1563), as building kit recipes, so that the game and the picture bench draw the same. A purse is a woven bag on a cord, its mouth at the origin's belt and the bag below it, flat when it holds little and round when it holds much, in four steps (Fill). How a palm is held is OpenPalm's. A palm's coins lie on the origin, +y out of the palm and +z along the fingers, laid open so that nine of a kind are counted at arm's length (InPalm): each metal in a row of five and a row of what is left, bronze nearest the fingers, side by side as a hand spreads them; past 999 the gold only grows by its stacks (CoinsLaid). A chest stands on the origin with its front to +z, its lid shut or leaning back on its hinge, and what is in it lies on a cloth close under its rim, where light comes to it.
public static class PurseThings
{
    public const float BagLong = 0.17f, PalmSize = 1.08f, OverPalm = 0.009f, InChest = 2f, ChestWide = 0.56f, ChestDeep = 0.36f, ChestHigh = 0.34f, LidHigh = 0.05f, CoinsUnder = 0.075f, LidLeans = 108f;
    public static readonly int[] Fuller = { 1, 10, 50, 150 };
    public static readonly Vector3 AtHip = new(0.15f, 0.05f, 0.155f), OwnAtHip = new(0.17f, 0.02f, 0.31f);

    public static int Fill(int coins)
    {
        int step = 0;
        while (step < Fuller.Length && coins >= Fuller[step]) step++;
        return step;
    }

    public static void Purse(KitRecipe r, int fill)
    {
        if (fill <= 0) return;
        float full = (fill - 1) / 3f, half = Mathf.Lerp(0.05f, 0.078f, full), thick = Mathf.Lerp(0.015f, 0.07f, full), sags = Mathf.Lerp(0.62f, 0.7f, full);
        float[] down = { 0f, 0.1f, 0.2f, 0.38f, sags, 0.88f, 1f }, wide = { 0.62f, 0.34f, 0.5f, 0.86f, 1f, 0.74f, 0.12f };
        const int around = 14;
        var g = new Grown(r) { shown = GrownShown.Always };
        Vector3 P(int i, int j)
        {
            float a = i * Mathf.PI * 2f / around, neck = j <= 1 ? 1f + 0.13f * Mathf.Cos(a * 5f) : 1f;
            float deep = j <= 2 ? Mathf.Max(thick, 0.016f) * wide[j] : thick * wide[j];
            return new Vector3(Mathf.Cos(a) * half * wide[j] * neck, -0.028f - BagLong * down[j], Mathf.Sin(a) * deep * neck);
        }
        g.Sheet(around, down.Length - 1, P, (_, j) => j == 3 || j == 4 ? CityLooks.OldRope : CityLooks.Linen, true, true);
        float tied = -0.028f - BagLong * 0.1f;
        r.near.Add(new KitSolid(SolidShape.Round, CityLooks.Madder, -1, new Vector3(0f, tied, 0f), new Vector3(half * 0.86f, 0.009f, Mathf.Max(thick, 0.016f) * 0.86f), Quaternion.identity, 0, 0f, r.Bones));
        foreach (int side in new[] { -1, 1 }) r.near.Add(new KitSolid(SolidShape.Box, CityLooks.Madder, -1, new Vector3(side * half * 0.22f, tied * 0.5f + 0.004f, 0f), new Vector3(0.006f, -tied + 0.012f, 0.005f), Quaternion.Euler(0f, 0f, side * -9f), 0, 0f, r.Bones));
        r.near.Add(new KitSolid(SolidShape.Box, CityLooks.Madder, -1, new Vector3(half * 0.42f, tied - 0.022f, Mathf.Max(thick, 0.016f) * 0.5f + 0.004f), new Vector3(0.006f, 0.04f, 0.004f), Quaternion.Euler(8f, 0f, 14f), 0, 0f, r.Bones));
    }

    public static void Palm(KitRecipe r, int sum, float size = PalmSize)
    {
        foreach (var (metal, at) in InPalm(sum))
        {
            float wide = CoinsLaid.WideOf(metal);
            TradeThings.Lay(r, new[] { new BuiltParts.Part(BuiltParts.Kind.Collar, KitLook.Stone, BuiltParts.Shape.Cask, at, new Vector3(wide, wide, CoinsLaid.Thick), Quaternion.Euler(-90f, 0f, 0f), "coins in a palm") }, Vector3.zero, Quaternion.identity, TradeThings.LookOf(metal), size);
        }
    }

    public const int ARow = 5;
    public const float Across = 0.0158f, Along = 0.0185f;

    public static List<(CoinMetal metal, Vector3 at)> InPalm(int sum)
    {
        var laid = new CoinsLaid(sum);
        var rows = new List<(CoinMetal metal, int count)>();
        foreach (var (metal, count) in new[] { (CoinMetal.Gold, Mathf.Min(laid.gold, CoinsLaid.AStack)), (CoinMetal.Silver, laid.silver), (CoinMetal.Bronze, laid.bronze) })
            for (int left = count; left > 0; left -= ARow) rows.Add((metal, Mathf.Min(left, ARow)));
        var coins = new List<(CoinMetal, Vector3)>();
        for (int r = 0; r < rows.Count; r++)
            for (int k = 0; k < rows[r].count; k++)
                coins.Add((rows[r].metal, new Vector3((k - (rows[r].count - 1) * 0.5f) * Across, CoinsLaid.Thick * (0.5f + k % 2 + 2 * (r % 2)), (r - (rows.Count - 1) * 0.5f) * Along)));
        return coins;
    }

    public static void Chest(KitRecipe r, int sum, bool up, string wood, string bands)
    {
        const float wall = 0.028f;
        float body = ChestHigh - LidHigh;
        void Box(string look, Vector3 at, Vector3 size, Quaternion turn) => r.near.Add(new KitSolid(SolidShape.Box, look, -1, at, size, turn, 0, 0f, r.Bones));
        void Solid(string look, Vector3 at, Vector3 size) => Box(look, at, size, Quaternion.identity);
        Solid(wood, new Vector3(0f, wall * 0.5f + 0.012f, 0f), new Vector3(ChestWide - wall, wall, ChestDeep - wall));
        foreach (int s in new[] { -1, 1 })
        {
            Solid(wood, new Vector3(0f, body * 0.5f + 0.012f, s * (ChestDeep - wall) * 0.5f), new Vector3(ChestWide, body, wall));
            Solid(wood, new Vector3(s * (ChestWide - wall) * 0.5f, body * 0.5f + 0.012f, 0f), new Vector3(wall, body, ChestDeep - wall * 2f));
            foreach (int f in new[] { -1, 1 }) Solid(bands, new Vector3(s * ChestWide * 0.32f, body * 0.5f + 0.012f, f * (ChestDeep * 0.5f + 0.003f)), new Vector3(0.036f, body + 0.004f, 0.006f));
            Solid(CityLooks.Rope, new Vector3(s * (ChestWide * 0.5f + 0.014f), body * 0.66f, 0f), new Vector3(0.022f, 0.024f, 0.12f));
        }
        var hinge = new Vector3(0f, body + 0.014f, -ChestDeep * 0.5f);
        var lid = Quaternion.Euler(up ? -LidLeans : 0f, 0f, 0f);
        Box(wood, hinge + lid * new Vector3(0f, LidHigh * 0.5f, ChestDeep * 0.5f + 0.006f), new Vector3(ChestWide + 0.024f, LidHigh, ChestDeep + 0.024f), lid);
        foreach (int s in new[] { -1, 1 }) Box(bands, hinge + lid * new Vector3(s * ChestWide * 0.32f, LidHigh * 0.5f + 0.003f, ChestDeep * 0.5f + 0.006f), new Vector3(0.036f, LidHigh + 0.006f, ChestDeep + 0.032f), lid);
        if (!up) return;
        float cloth = body - CoinsUnder;
        Solid(CityLooks.Madder, new Vector3(0f, cloth * 0.5f + wall * 0.5f, 0f), new Vector3(ChestWide - wall * 2f, cloth - wall, ChestDeep - wall * 2f));
        if (sum > 0) Lying(r, sum, new Vector3(0f, cloth + 0.003f, 0f));
    }

    static void Lying(KitRecipe r, int sum, Vector3 at)
    {
        var way = Quaternion.Euler(0f, 180f, 0f);
        foreach (var d in new CoinsLaid(sum).discs) TradeThings.Lay(r, new[] { d.part }, at, way, TradeThings.LookOf(d.metal), InChest);
    }

    public static Vector3 CoinsAt => new(0f, ChestHigh - LidHigh - CoinsUnder, 0f);
}

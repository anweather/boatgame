using System.Collections.Generic;
using UnityEngine;

// What a board and a stall in use look like (#1560, #1564), as building kit recipes in their own frames (TradePlaces), so that the game and the picture bench draw the same: the pegs with the day's tokens and a ribbon on each one taken, the sill with its dish and the coins of what is done, the giving mat and what has been given; the things for sale with their coins before them, the trading mat and the coins that answer; a heap of fallen coins on its scrap of cloth; the gull. What lies on a mat may lie under the frame's own foot where the ground falls, so it is laid as given (Solid) and not lifted to the foot as KitRecipe.Add would. A thing's parts are laid as the carried thing's own (CarriedParts), a coin in the look of its metal, on a pale slip so that it is found and counted. A token is drawn half as big again as its own numbers and a coin more (TradePlaces.TokenSize, CoinSize), to be read from where one stands.
public static class TradeThings
{
    public static KitRecipe New(string what) => KitRecipe.Made("plain", what, 0f, 0f);

    public static string LookOf(CoinMetal metal) => metal switch { CoinMetal.Gold => CityLooks.CoinGold, CoinMetal.Silver => CityLooks.CoinSilver, _ => CityLooks.CoinBronze };

    public static string LookOf(KitLook look) => look switch
    {
        KitLook.Rope => CityLooks.Rope,
        KitLook.Cloth => CityLooks.Cloth,
        KitLook.FreshPlank => CityLooks.FreshPlank,
        KitLook.WornPlank => CityLooks.WornPlank,
        KitLook.Log => CityLooks.Log,
        KitLook.Pole => CityLooks.Pole,
        KitLook.Mat => CityLooks.Mat,
        KitLook.Thatch => CityLooks.PalmLeaf,
        KitLook.Shell => CityLooks.OldBone,
        KitLook.Opening => CityLooks.Opening,
        KitLook.Flax => CityLooks.FlaxLeaf,
        KitLook.Resin => CityLooks.ResinLump,
        KitLook.Fish => CityLooks.FishSkin,
        _ => CityLooks.Stone,
    };

    public static void Lay(KitRecipe r, IEnumerable<BuiltParts.Part> parts, Vector3 at, Quaternion turn, string over = null, float size = 1f)
    {
        foreach (var (key, piece) in PartsMesh.Build(parts))
        {
            var skin = new Grown(r) { shown = GrownShown.Always }.Of(over ?? LookOf(key.look));
            int from = skin.vertices.Count;
            foreach (var v in piece.vertices) skin.vertices.Add(at + turn * (v * size));
            foreach (var n in piece.normals) skin.normals.Add(turn * n);
            foreach (int t in piece.triangles) skin.triangles.Add(from + t);
        }
    }

    static void Solid(KitRecipe r, SolidShape shape, string look, Vector3 at, Vector3 size, Quaternion turn) => r.near.Add(new KitSolid(shape, look, -1, at, size, turn, 0, 0f, r.Bones));

    public static void Coins(KitRecipe r, int sum, Vector3 at, float turn = 180f)
    {
        var way = Quaternion.Euler(0f, turn, 0f);
        var laid = new CoinsLaid(sum);
        int stacks = (laid.gold + CoinsLaid.AStack - 1) / CoinsLaid.AStack + (laid.silver > 0 ? 1 : 0) + (laid.bronze > 0 ? 1 : 0);
        Solid(r, SolidShape.Box, CityLooks.OldBone, at + Vector3.up * 0.002f, new Vector3(0.06f + stacks * CoinsLaid.StackPitch * TradePlaces.CoinSize, 0.004f, 0.15f), way);
        foreach (var d in laid.discs) Lay(r, new[] { d.part }, at + Vector3.up * 0.004f, way, LookOf(d.metal), TradePlaces.CoinSize);
    }

    public static void Board(KitRecipe r, IReadOnlyList<(AskToken token, string ribbon)> tokens)
    {
        for (int k = 0; k < TradePlaces.Pegs; k++) r.Add(SolidShape.Round, CityLooks.DarkWood, TradePlaces.Peg(k) + new Vector3(0f, 0.004f, -0.03f), new Vector3(0.018f, 0.1f, 0.018f), Quaternion.Euler(80f, 0f, 0f));
        for (int k = 0; k < tokens.Count && k < TradePlaces.Pegs; k++)
        {
            var (token, ribbon) = tokens[k];
            var tilt = Quaternion.Euler(0f, 0f, 2.4f * Mathf.Sin(k * 2.1f));
            foreach (var part in token.parts) Lay(r, new[] { part }, TradePlaces.Peg(k), tilt, part.look == KitLook.FreshPlank ? CityLooks.OldBone : null, TradePlaces.TokenSize);
            foreach (var d in token.discs) Lay(r, new[] { d.part }, TradePlaces.Peg(k), tilt, LookOf(d.metal), TradePlaces.TokenSize);
            if (ribbon != null) Ribbon(r, TradePlaces.Peg(k), ribbon);
        }
    }

    public const float InHandSize = 0.8f;

    public static void InAPalm(KitRecipe r, AskToken token)
    {
        var laid = Quaternion.Euler(-90f, 0f, 0f);
        var at = laid * (Vector3.up * ((AskToken.Drop + AskToken.High * 0.5f) * InHandSize));
        foreach (var part in token.parts) Lay(r, new[] { part }, at, laid, part.look == KitLook.FreshPlank ? CityLooks.OldBone : null, InHandSize);
        foreach (var d in token.discs) Lay(r, new[] { d.part }, at, laid, LookOf(d.metal), InHandSize);
    }

    public static void Ribbon(KitRecipe r, Vector3 peg, string look)
    {
        r.Add(SolidShape.Box, look, peg + new Vector3(0f, -0.012f, 0.012f), new Vector3(0.05f, 0.026f, 0.022f), Quaternion.identity);
        r.Add(SolidShape.Box, look, peg + new Vector3(-0.034f, -0.1f, 0.016f), new Vector3(0.022f, 0.17f, 0.004f), Quaternion.Euler(0f, 0f, -9f));
        r.Add(SolidShape.Box, look, peg + new Vector3(0.038f, -0.082f, 0.018f), new Vector3(0.022f, 0.135f, 0.004f), Quaternion.Euler(0f, 0f, 12f));
    }

    public static void Dish(KitRecipe r, int sum)
    {
        var at = TradePlaces.Dish;
        r.Add(SolidShape.Box, CityLooks.Drift, new Vector3(at.x, at.y - 0.03f, 0.2f), new Vector3(0.5f, 0.035f, 0.34f), Quaternion.identity);
        foreach (float x in new[] { -0.2f, 0.2f }) r.Add(SolidShape.Box, CityLooks.DarkWood, new Vector3(at.x + x, at.y - 0.13f, 0.12f), new Vector3(0.04f, 0.24f, 0.05f), Quaternion.Euler(-32f, 0f, 0f));
        var g = new Grown(r);
        g.Sheet(16, 3, (i, j) => at + Quaternion.Euler(0f, 22.5f * i, 0f) * new Vector3(0f, j switch { 0 => -0.008f, 1 => -0.004f, 2 => 0.02f, _ => 0.032f }, j switch { 0 => 0.004f, 1 => 0.1f, 2 => 0.14f, _ => 0.152f }), (_, _) => CityLooks.OldBone, true, true);
        if (sum > 0) Coins(r, sum, at + Vector3.up * 0.002f);
    }

    public static void Mat(KitRecipe r, TradeMat mat, string look, string edge, int seed)
    {
        const int across = 9, along = 7;
        var g = new Grown(r) { shown = GrownShown.Always };
        Vector3 P(float u, float v) => mat.middle + new Vector3((u - 0.5f) * mat.wide, 0.006f * KitNoise.Noise(u * 4f + seed, v * 4f, 1560) + 0.004f, (v - 0.5f) * mat.deep) + Vector3.up * mat.Up(mat.middle.x + (u - 0.5f) * mat.wide, mat.middle.z + (v - 0.5f) * mat.deep);
        g.Leaf(across, along, (i, j) => P((float)i / across, (float)j / along), look);
        foreach (float v in new[] { 0.06f, 0.94f }) g.Leaf(across, 1, (i, j) => P((float)i / across, v + (j - 0.5f) * 0.05f) + Vector3.up * 0.004f, edge);
        foreach (float u in new[] { 0.045f, 0.955f }) g.Leaf(1, along, (i, j) => P(u + (i - 0.5f) * 0.035f, (float)j / along) + Vector3.up * 0.004f, edge);
    }

    public const float NutSize = CarriedParts.NutSize, BundleLong = CarriedParts.BundleLong, MatLong = CarriedParts.MatLong, FishLong = 0.48f, FishThick = 0.12f, SailThick = 0.24f, SailLong = 1.6f, FlaxLong = 1.1f, FlaxThick = 0.13f;

    public static List<BuiltParts.Part> Of(string good) => good switch
    {
        HomeStall.Sail => CarriedParts.SailRoll(SailThick, SailLong),
        RaftEarned.RackGood => CarriedParts.RackPoles(BundleLong),
        RaftEarned.ShelterGood => CarriedParts.ShelterRoll(BundleLong),
        RaftEarned.MatGood => CarriedParts.MatRoll(MatLong),
        AskPlaces.CoconutGood => CarriedParts.Coconut(NutSize),
        AskPlaces.FlaxGood => CarriedParts.FlaxBundle(FlaxThick, FlaxThick * 0.8f, FlaxLong),
        AskPlaces.ResinGood => CarriedParts.ResinLump(0.14f),
        Parcels.Good => CarriedParts.Parcel(),
        _ => CarriedParts.Fish(FishLong, FishThick),
    };

    public static Quaternion Lies(string good, float yaw) => Quaternion.Euler(0f, yaw, 0f) * (good is AskPlaces.FishGood ? Quaternion.Euler(0f, 0f, 86f) : Quaternion.identity);

    public static float RestsAt(string good) => good switch
    {
        HomeStall.Sail => SailThick * 0.5f,
        AskPlaces.CoconutGood => NutSize * 0.42f,
        AskPlaces.FlaxGood => FlaxThick * 0.42f,
        AskPlaces.ResinGood => 0.05f,
        AskPlaces.FishGood => FishThick * 0.3f,
        Parcels.Good => CarriedParts.ParcelHigh * 0.5f,
        _ => 0.1f,
    };

    public static void ForSale(KitRecipe r, IReadOnlyList<StallOffer> offers, int flaxLying, TradeMat mat)
    {
        foreach (var o in offers)
        {
            var (at, turn, coins) = TradePlaces.OfferAt(o.good, mat);
            bool stands = TradePlaces.Stands(o.good);
            Lay(r, Of(o.good), at, stands ? Quaternion.Euler(-82f, 0f, at.x > 0f ? 5f : -5f) : Lies(o.good, turn));
            if (stands) Solid(r, SolidShape.Round, CityLooks.Drift, new Vector3(coins.x, coins.y - TradePlaces.PostBlock * 0.5f, coins.z - 0.04f), new Vector3(0.34f, TradePlaces.PostBlock, 0.34f), Quaternion.identity);
            Coins(r, o.coins, coins);
            for (int k = 0; k < o.withCount; k++) Lay(r, CarriedParts.FlaxBundle(0.02f, 0.016f, 0.1f), TradePlaces.WithAt(coins, k), Quaternion.identity, k < flaxLying ? null : CityLooks.Soot);
        }
    }

    public static void Fallen(KitRecipe r, int sum)
    {
        var g = new Grown(r) { shown = GrownShown.Always };
        g.Leaf(5, 5, (i, j) => new Vector3((i / 5f - 0.5f) * 0.42f + 0.02f * Mathf.Sin(j * 1.7f), 0.012f + 0.018f * Mathf.Abs(Mathf.Sin(i * 1.3f + j * 2.1f)) * (i % 5 == 0 || j % 5 == 0 ? 1f : 0.2f), (j / 5f - 0.5f) * 0.36f + 0.02f * Mathf.Sin(i * 2.3f)), CityLooks.Madder);
        Coins(r, sum, Vector3.up * 0.022f);
    }

    public static void Gull(KitRecipe r, GullNow gull, bool still)
    {
        var way = Quaternion.Euler(0f, gull.turn, 0f);
        bool stands = gull.does == GullDoes.Stands;
        float up = stands ? 0.2f : 0f;
        void Part(SolidShape shape, string look, Vector3 at, Vector3 size, Quaternion turn) => Solid(r, shape, look, gull.at + way * (at + Vector3.up * up), size, way * turn);
        Part(SolidShape.Dome, CityLooks.WhiteFeather, new Vector3(0f, 0.03f, 0f), new Vector3(0.13f, 0.09f, 0.34f), Quaternion.identity);
        Part(SolidShape.Dome, CityLooks.WhiteFeather, new Vector3(0f, 0.03f, 0f), new Vector3(0.13f, 0.09f, 0.34f), Quaternion.Euler(0f, 0f, 180f));
        Part(SolidShape.Smooth, CityLooks.WhiteFeather, new Vector3(0f, 0.09f, 0.19f), new Vector3(0.085f, 0.09f, 0.09f), Quaternion.Euler(20f, 0f, 0f));
        Part(SolidShape.Box, CityLooks.BillOrange, new Vector3(0f, 0.085f, 0.265f), new Vector3(0.022f, 0.026f, 0.07f), Quaternion.Euler(8f, 0f, 0f));
        Part(SolidShape.Box, CityLooks.WhiteFeather, new Vector3(0f, 0.03f, -0.21f), new Vector3(0.1f, 0.018f, 0.12f), Quaternion.identity);
        if (stands) Part(SolidShape.Round, CityLooks.BillOrange, new Vector3(0.02f, -0.1f, 0.01f), new Vector3(0.016f, 0.2f, 0.016f), Quaternion.identity);
        float beat = still || stands ? 0f : 24f * Mathf.Sin(gull.beat * 2f * Mathf.PI);
        foreach (int side in new[] { -1, 1 })
        {
            if (stands)
            {
                Part(SolidShape.Box, CityLooks.ScaleGrey, new Vector3(side * 0.066f, 0.05f, -0.06f), new Vector3(0.02f, 0.075f, 0.32f), Quaternion.Euler(-6f, side * 4f, 0f));
                continue;
            }
            var root = Quaternion.Euler(0f, 0f, side * (12f + beat));
            Part(SolidShape.Box, CityLooks.ScaleGrey, new Vector3(0f, 0.06f, 0.03f) + root * new Vector3(side * 0.18f, 0f, 0f), new Vector3(0.32f, 0.016f, 0.15f), root);
            var tip = Quaternion.Euler(0f, side * 16f, side * (beat * 0.4f - 10f));
            var elbow = new Vector3(0f, 0.06f, 0.03f) + root * new Vector3(side * 0.34f, 0f, 0f);
            Part(SolidShape.Box, CityLooks.ScaleGrey, elbow + tip * new Vector3(side * 0.16f, 0f, 0f), new Vector3(0.32f, 0.013f, 0.11f), tip);
            Part(SolidShape.Box, CityLooks.Soot, elbow + tip * new Vector3(side * 0.35f, 0f, -0.01f), new Vector3(0.09f, 0.011f, 0.07f), tip);
        }
        if (gull.fish) Lay(r, CarriedParts.Fish(FishLong * 0.8f, FishThick * 0.8f), gull.at + way * new Vector3(0f, up + 0.05f, 0.31f), way * Quaternion.Euler(0f, 90f, 0f));
    }
}

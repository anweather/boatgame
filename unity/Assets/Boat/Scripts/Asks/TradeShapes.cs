using System.Collections.Generic;
using UnityEngine;

// What a board, a stall, their mats and a heap of fallen coins look like at a moment, whole and in their places in the world, for a worker to make (KitComing, brief 638).
public static class TradeShapes
{
    public static KitMesh One(string what, System.Action<KitRecipe> make)
    {
        var r = TradeThings.New(what);
        make(r);
        var mesh = KitMesh.Made();
        mesh.Add(r, Vector3.zero, Quaternion.identity);
        return mesh;
    }

    public static KitMesh Mats(TradeFrame stall, TradeMat trading, TradeFrame? board, TradeMat giving)
    {
        var mat = TradeThings.New("the trading mat");
        TradeThings.Mat(mat, trading, CityLooks.OldPlait, CityLooks.Saffron, 5);
        var laid = KitMesh.Made();
        laid.Add(mat, stall.at, stall.Way);
        if (board is not { } b) return laid;
        mat = TradeThings.New("the giving mat");
        TradeThings.Mat(mat, giving, CityLooks.Pandanus, CityLooks.Indigo, 3);
        laid.Add(mat, b.at, b.Way);
        return laid;
    }

    public static KitMesh Things(TradeFrame stall, IReadOnlyList<StallOffer> offers, int flax, TradeMat trading, IReadOnlyList<(int coins, Vector3 at)> answers,
        TradeFrame? board, IReadOnlyList<(AskToken token, string ribbon)> tokens, int done, IReadOnlyList<(string good, Vector3 at, float yaw)> given)
    {
        var mesh = KitMesh.Made();
        var r = TradeThings.New("for sale");
        TradeThings.ForSale(r, offers, flax, trading);
        foreach (var (coins, at) in answers) TradeThings.Coins(r, coins, at);
        mesh.Add(r, stall.at, stall.Way);
        if (board is not { } up) return mesh;
        var b = TradeThings.New("the board's tokens");
        TradeThings.Board(b, tokens);
        TradeThings.Dish(b, done);
        foreach (var g in given) TradeThings.Lay(b, TradeThings.Of(g.good), up.Local(g.at), TradeThings.Lies(g.good, g.yaw - up.turn));
        mesh.Add(b, up.at, up.Way);
        return mesh;
    }

    public static KitMesh Heaps(IReadOnlyList<(int number, int coins, Vector3 at)> heaps)
    {
        var mesh = KitMesh.Made();
        foreach (var p in heaps)
        {
            var r = TradeThings.New("fallen coins");
            TradeThings.Fallen(r, p.coins);
            mesh.Add(r, p.at, Quaternion.Euler(0f, p.number * 67f, 0f));
        }
        return mesh;
    }
}

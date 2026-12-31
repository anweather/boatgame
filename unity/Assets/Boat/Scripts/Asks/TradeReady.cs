using System.Collections.Generic;
using UnityEngine;

// Home's board, stall, purses and jobs gone through once by a worker before the first of them stands (brief 638): nearly all of the tenth of a second they took, a minute after every start, was code and tables met for the first time. The asks and the shapes made here are its own, and nobody ever sees them.
public static class TradeReady
{
    const double Noon = 600.0;

    public static CrewAsks GoneThrough(int seed, HomeSea sea, TradeFrame stall, TradeMat trading, TradeFrame board, TradeMat giving)
    {
        var asks = new CrewAsks(seed, sea) { eachToAnotherShore = true };
        asks.Advance(Noon);
        var tokens = asks.Hanging().ConvertAll(a => asks.Token(a, Noon));
        KitComing.Made(() => TradeShapes.Mats(stall, trading, board, giving));
        KitComing.Made(() => TradeShapes.Things(stall, asks.stall.ForSale(), 0, trading, new[] { (30, trading.middle) }, board, tokens.ConvertAll(t => (t, (string)null)), 12, new List<(string, Vector3, float)>()));
        foreach (var make in new System.Action<KitRecipe>[]
        {
            r => PurseThings.Chest(r, 0, false, CityLooks.WornPlank, CityLooks.Drift),
            r => PurseThings.Chest(r, 40, true, CityLooks.WornPlank, CityLooks.Drift),
            r => PurseThings.Purse(r, 1),
            r => PurseThings.Palm(r, 12),
            r => { if (tokens.Count > 0) TradeThings.InAPalm(r, tokens[0]); },
        }) KitComing.Made(() => TradeShapes.One("made ready", make));
        var written = new System.Text.StringBuilder();
        AsksSaved.Into(asks, written, true);
        AsksSaved.Parse(written.ToString(), seed, sea, out _);
        return asks;
    }
}

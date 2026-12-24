// The home village's board and stall in use, laid into the bench's scene of the village (`--trade <what>`, #1560, #1564) by the game's own plain code (TradeThings, VillageTrade): the first day's tokens and the stall's things with their prices always; `asked` with one token taken and nuts on the giving mat, `paid` with it done and its coins in the dish, `sold` with a fish on the trading mat and the coins that answer it, `gull` with the gull standing over that fish; `purse:`, `palm:`, `chest:` and `shut:` are PurseScene's; several joined by +.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class TradeScene
{
    public static void Bare(bool traded) => HomeVillageWorks.Traded = traded;

    public static IEnumerable<(KitRecipe recipe, Vector3 corner, float turn)> Of(string words)
    {
        var said = words.Split('+');
        foreach (string word in said.Where(PurseScene.Is))
            foreach (var laid in PurseScene.Of(word)) yield return laid;
        foreach (string word in said.Where(HeardScene.Is)) yield return HeardScene.Of(word);
        if (said.All(w => PurseScene.Is(w) || HeardScene.Is(w))) yield break;
        var plan = HomeVillageMade.Plan;
        var asks = new CrewAsks(1, new HomeSea(AskPlaces.Of(1, p => Flax.Stands(p).Count > 0))) { givesTheRaft = true, jobs = 2 };
        for (int day = 0; day <= 3; day++) asks.Advance((day + 0.05) * asks.pace.DaySeconds);
        double now = 3.05 * asks.pace.DaySeconds;
        var board = VillageTrade.Board(plan);
        var stall = VillageTrade.Stall(plan);
        TradeMat giving = VillageTrade.Laid(plan, board, TradePlaces.Giving), trading = VillageTrade.Laid(plan, stall, TradePlaces.Trading);
        var ask = asks.board.Find(a => a.archetype == "gather") ?? asks.board[0];
        string good = ask.steps[^1].what;
        int need = ask.steps[^1].need, give = said.Contains("paid") ? need : said.Contains("asked") ? need / 2 + 1 : 0;
        if (give > 0) asks.Take(ask, "ann", now);
        var r = TradeThings.New("the trade");
        TradeThings.Mat(r, giving, CityLooks.Pandanus, CityLooks.Indigo, 3);
        for (int k = 0; k < give; k++)
        {
            var at = giving.middle + new Vector3(-0.5f + 0.27f * (k % 4), TradeThings.RestsAt(good), -0.25f + 0.31f * (k / 4) + 0.06f * (k % 2));
            at.y += giving.Up(at.x, at.z);
            asks.Give(good, now, now, board.Point(at), 40f * k);
            TradeThings.Lay(r, TradeThings.Of(good), at, TradeThings.Lies(good, 40f * k));
        }
        TradeThings.Board(r, asks.Tokens(now).Select(t => (t, asks.TakerOf(asks.Find(t.ask)) != null ? CityLooks.Madder : null)).ToList());
        TradeThings.Dish(r, asks.Hanging().Where(a => a.state == AskState.Done).Sum(a => a.reward.coins));
        yield return (r, board.at, board.turn);
        r = TradeThings.New("the stall's things");
        TradeThings.Mat(r, trading, CityLooks.OldPlait, CityLooks.Saffron, 5);
        TradeThings.ForSale(r, asks.stall.ForSale(), 0, trading);
        if (said.Contains("sold") || said.Contains("gull"))
        {
            var fish = trading.middle + new Vector3(0.12f, TradeThings.RestsAt("fish"), -0.12f);
            fish.y += trading.Up(fish.x, fish.z);
            TradeThings.Lay(r, TradeThings.Of("fish"), fish, TradeThings.Lies("fish", 70f));
            asks.stall.Lay(1, "fish", now);
            foreach (var answer in asks.stall.Answers(now)) TradeThings.Coins(r, answer.coins, TradePlaces.AnswerAt(trading, new[] { fish }));
            if (said.Contains("gull")) TradeThings.Gull(r, GullTax.At(GullTax.CirclesFor + GullTax.StoopsFor + 1f, fish, false), true);
        }
        yield return (r, stall.at, stall.turn);
        Console.WriteLine($"trade: {string.Join("; ", asks.stall.ForSale())}; board at {board.at.x:0.00},{board.at.y:0.00},{board.at.z:0.00} facing {board.turn:0}; stall at {stall.at.x:0.00},{stall.at.y:0.00},{stall.at.z:0.00} facing {stall.turn:0}");
    }
}

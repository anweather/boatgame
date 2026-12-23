// The first hour with the asks and the stall in play, played by a crew of two in the core (#1560, #1564, `first-hour <folder> [seconds of the world as they step on the dock]`): on seeds 1 to 5, along the made village's own ways, with the coconuts where the game lays them, the board, the mats, the prices and the raft's steps as the game has them (TradeRound). One reads and gathers, both carry two at a time, one hand closes on every token since a purse is one player's; with the shore's asks done they trail a line from the raft and sell what the board does not want. Walking, looking and fishing go at the paces named below. Writes first-hour.md, a line a deed with its minute, and prints when the first coin came and what was bought.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class FirstHourTool
{
    const float Walks = 1.9f, Reads = 25f, Picks = 3f, Lays = 3f, Closes = 2f, CastsOff = 90f, AFish = 360f, SeesNut = 6f, Hour = 3600f;
    const string Ann = "ann";

    sealed class Crew
    {
        public CrewAsks asks;
        public HomeVillagePlan plan;
        public List<Vector3> nuts;
        public double now, began;
        public Vector2 at;
        public readonly List<string> lines = new();
        public double firstCoin = -1, firstThing = -1;
        public string firstBought, bought = "";
        public int laid = 1000, taken;
        public bool afloat;

        public double Minute => (now - began) / 60.0;

        public void Say(string what) => lines.Add($"| {Minute:0.0} | {what} | {Coins.Say(asks.Purse(Ann).coins)} |");

        public void To(Vector2 to)
        {
            now += HomeVillageWalks.Walk(plan, at, to) / Walks;
            at = to;
            asks.Advance(now);
        }

        public void Takes(float seconds)
        {
            now += seconds;
            asks.Advance(now);
        }

        public TradeDone Do(TradeDeed deed)
        {
            Takes(Closes);
            var did = TradeRound.Do(asks, deed, Ann, now);
            if (did.done && did.coins > 0 && firstCoin < 0) firstCoin = Minute;
            return did;
        }
    }

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : "first-hour";
        double began = args.Length > 2 ? double.Parse(args[2]) : 600.0;
        Directory.CreateDirectory(folder);
        IslandWorld.Current.GrowHome(true);
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        var text = new StringBuilder("# The first hour with the board and the stall\n");
        for (int seed = 1; seed <= 5; seed++)
        {
            var c = Played(seed, began);
            text.Append($"\n## World {seed}\n\n| minute | what | the purse |\n|---|---|---|\n{string.Join("\n", c.lines)}\n");
            Console.WriteLine($"world {seed}: first coin at {c.firstCoin:0.0} min, first thing bought at {c.firstThing:0.0} min ({c.firstBought ?? "nothing"}); in the hour: {c.bought.TrimEnd(',', ' ')}; {c.nuts.Count} nuts lie, the nearest {(c.nuts.Count > 0 ? (new Vector2(c.nuts[0].x, c.nuts[0].z) - c.plan.site.middle).magnitude : 0f):0} m from the fire");
        }
        File.WriteAllText(Path.Combine(folder, "first-hour.md"), text.ToString());
        return 0;
    }

    static Crew Played(int seed, double began)
    {
        var island = IslandPlan.Home(seed);
        var c = new Crew
        {
            asks = new CrewAsks(seed, new HomeSea(AskPlaces.Of(seed, p => Flax.Stands(p).Count > 0))) { givesTheRaft = true },
            plan = HomeVillageLaid.PlanOf(island), nuts = Coconuts.Lying(island, seed), now = began, began = began,
        };
        c.at = c.plan.site.DockHead;
        c.asks.Advance(c.now);
        Vector2 board = Flat(VillageTrade.Board(c.plan).Point(new Vector3(0f, 0f, 1.6f))), stall = Flat(VillageTrade.Stall(c.plan).Point(new Vector3(0f, 0f, 2.6f))), dock = c.at;
        c.Say("they step on the dock");
        while (c.now - began < Hour)
        {
            int before = c.lines.Count;
            Shore(c, board);
            Shop(c, stall);
            if (c.now - began >= Hour) break;
            if (Fishing(c, board, stall, dock)) continue;
            if (c.lines.Count == before) c.Takes(60f);
        }
        return c;
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static void Shore(Crew c, Vector2 board)
    {
        foreach (var ask in c.asks.board.Where(a => a.archetype == "gather" && a.state == AskState.Offered).ToList())
        {
            int need = ask.steps[^1].need;
            if (c.nuts.Count - c.taken < need) return;
            c.To(board);
            c.Takes(Reads);
            if (!c.Do(new TradeDeed(TradeAct.Token, HomeSea.Home, ask.id, 0, 0, 0, 0)).done) continue;
            c.Say($"take the ask off the board: {need} coconuts, {Coins.Say(ask.reward.coins)}");
            for (int left = need; left > 0; left -= 4)
            {
                var far = c.nuts[Math.Min(c.taken + 3, c.nuts.Count - 1)];
                c.taken += Math.Min(4, left);
                c.To(Flat(far));
                c.Takes(2f * (Picks + SeesNut));
                c.To(board);
                c.Takes(Lays * 2f);
                for (int k = 0; k < Math.Min(4, left); k++) c.asks.Give(ask.steps[^1].what, c.now, c.now, Vector3.zero, 0f);
            }
            c.Say($"the {(need > 1 ? $"{need} nuts lie" : "nut lies")} on the mat, the notches full");
            Paid(c, ask);
        }
    }

    static void Paid(Crew c, Ask ask)
    {
        if (ask.state != AskState.Done) return;
        var did = c.Do(new TradeDeed(TradeAct.Token, HomeSea.Home, ask.id, 0, 0, 0, 0));
        c.Say($"close a hand on the token: {Coins.Say(did.coins)}{(did.handed != null ? "; the village lays a woven mat for the raft beside it" : "")}");
        if (did.handed != null) c.asks.raft.Fit(RaftEarned.Mat);
    }

    static void Shop(Crew c, Vector2 stall)
    {
        while (true)
        {
            var purse = c.asks.Purse(Ann);
            var offer = c.asks.stall.ForSale().Where(o => (o.good == HomeStall.Sail || o.good == RaftEarned.RackGood) && o.coins <= purse.coins).OrderBy(o => o.coins).FirstOrDefault();
            if (offer.good == null) return;
            c.To(stall);
            var did = c.Do(TradeDeed.Of(TradeAct.Buy, HomeSea.Home, offer, 0));
            if (!did.done) return;
            if (c.firstThing < 0) (c.firstThing, c.firstBought) = (c.Minute, offer.good);
            c.bought += $"{offer.good} at {c.Minute:0} min, ";
            int step = RaftEarned.StepOf(offer.good);
            if (step >= 0) c.asks.raft.Fit(step);
            c.Say($"buy the {offer.good} for {Coins.Say(offer.coins)}");
        }
    }

    static bool Fishing(Crew c, Vector2 board, Vector2 stall, Vector2 dock)
    {
        var ask = c.asks.board.Find(a => a.archetype == "catch" && a.state == AskState.Offered && c.now + AFish * a.steps[^1].need + 300.0 < a.until);
        int need = ask?.steps[^1].need ?? 2;
        if (c.now - c.began + need * AFish + CastsOff * 2f > Hour) return false;
        if (ask != null)
        {
            c.To(board);
            c.Do(new TradeDeed(TradeAct.Token, HomeSea.Home, ask.id, 0, 0, 0, 0));
            c.Say($"take the feast's ask: {need} fish, {Coins.Say(ask.reward.coins)}");
        }
        c.To(dock);
        c.Takes(CastsOff + need * AFish + CastsOff);
        c.Say($"back at the dock with {need} fish on the line's hook, one after another");
        if (ask != null)
        {
            c.To(board);
            c.Takes(Lays * 2f);
            for (int k = 0; k < need; k++) c.asks.Give(AskPlaces.FishGood, c.now - AFish, c.now, Vector3.zero, 0f);
            Paid(c, ask);
            return true;
        }
        c.To(stall);
        for (int k = 0; k < need; k++) c.asks.stall.Lay(c.laid++, AskPlaces.FishGood, c.now - AFish);
        c.Takes(Lays * 2f);
        var answer = c.asks.stall.Answers(c.now).Find(a => a.good == AskPlaces.FishGood);
        if (answer.good == null)
        {
            c.Say("the stall wants no fish today");
            return true;
        }
        var did = c.Do(TradeDeed.Of(TradeAct.Sell, HomeSea.Home, answer, 0));
        c.Say($"sell {answer.count} fish off the stall's mat for {Coins.Say(did.coins)}");
        return true;
    }
}

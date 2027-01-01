// What the thread that draws works out as home's board and stall first stand (brief 638), a part a line, the first time and the second: dotnet run -c Release --project core/Experiments/NoStops -- trade [worker: once a worker has gone through it before]
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class TradeStands
{
    static T Took<T>(string what, Func<T> make)
    {
        const string Name = "a part";
        double from = Cost.SpentSince(Array.Empty<long>(), name => name == Name);
        T made;
        using (Cost.Of(Name)) made = make();
        Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0,-46} {1,8:0.00} ms", what, Cost.SpentSince(Array.Empty<long>(), name => name == Name) - from));
        return made;
    }

    static List<KitTogether.Group> Skins(string what, Action<KitRecipe> make)
    {
        var recipe = Took(what + ": the recipe", () => { var r = TradeThings.New(what); make(r); return r; });
        var mesh = Took(what + ": its corners", () => { var m = KitMesh.Made(); m.Add(recipe, Vector3.zero, Quaternion.identity); return m; });
        var groups = Took(what + ": its grain, and what is drawn together", () => KitTogether.Of(mesh.skins.Select(HomeGrain.Laid), true));
        long most = 0;
        foreach (var g in groups) most = Math.Max(most, g.skins.Sum(k => k.vertices.Count * 32L + k.triangles.Count * 4L));
        Console.WriteLine($"{what}: {groups.Count} meshes, the largest {most / 1024} KB");
        return groups;
    }

    public static int Say()
    {
        const int seed = 1;
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        var home = IslandPlan.Home(seed);
        var places = AskPlaces.Of(seed, null);
        var plan = Took("the village's plan", () => HomeVillageLaid.PlanOf(home));
        if (Array.IndexOf(Environment.GetCommandLineArgs(), "worker") > 0) System.Threading.Tasks.Task.Run(() => TradeReady.GoneThrough(seed, HomeSea.Of(places), VillageTrade.Stall(plan), VillageTrade.Laid(plan, VillageTrade.Stall(plan), TradePlaces.Trading), VillageTrade.Board(plan), VillageTrade.Laid(plan, VillageTrade.Board(plan), TradePlaces.Giving))).Wait();
        for (int again = 0; again < 2; again++)
        {
            Console.WriteLine(again == 0 ? "the first time" : "the second time");
            var sea = Took("home's sea", () => HomeSea.Of(places));
            var (board, stall) = Took("the frames", () => (VillageTrade.Board(plan), VillageTrade.Stall(plan)));
            var (trading, giving) = Took("the mats' places", () => (VillageTrade.Laid(plan, stall, TradePlaces.Trading), VillageTrade.Laid(plan, board, TradePlaces.Giving)));
            Skins("the trading mat", r => TradeThings.Mat(r, trading, CityLooks.OldPlait, CityLooks.Saffron, 5));
            Skins("the giving mat", r => TradeThings.Mat(r, giving, CityLooks.Pandanus, CityLooks.Indigo, 3));
            var asks = Took("the crew's asks begun", () => CrewBook.Here.Begun(seed, sea));
            Took("the board is laid", () => asks.Advance(600.0));
            var folk = Took("the folk", () => new Folk(TalkTowns.Home(plan, null)));
            Took("the errands", () => asks.hands.Lay(asks.day, Errands.Of(folk, asks.day, 600.0, asks.pace.DaySeconds, asks.NotFromAHand(), p => false)));
            var offers = Took("the offers", () => asks.stall.ForSale());
            Skins("for sale", r => TradeThings.ForSale(r, offers, 0, trading));
            var tokens = Took("the tokens", () => asks.AsksOf(HomeSea.Home).Hanging().ConvertAll(a => asks.Token(a, 600.0)));
            Skins("the board's tokens", r => { TradeThings.Board(r, tokens.ConvertAll(t => (t, (string)null))); TradeThings.Dish(r, 0); });
            Skins("the crew's chest", r => PurseThings.Chest(r, 0, false, CityLooks.WornPlank, CityLooks.Drift));
            Skins("the crew's chest, open and full", r => PurseThings.Chest(r, 260, true, CityLooks.WornPlank, CityLooks.Drift));
            Skins("a purse", r => PurseThings.Purse(r, 2));
            Skins("a palm of coins", r => PurseThings.Palm(r, 30));
            Skins("a token in a palm", r => TradeThings.InAPalm(r, tokens[0]));
            Took("where the chest stands", () => HoardPlaces.Chest(plan));
            Took("the asks written", () => { var into = new System.Text.StringBuilder(); AsksSaved.Into(asks, into, true); return into; });
        }
        return 0;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The home village as one settlement plan (D56), made from the starting village's plan (HomeVillagePlan) wherever its island stands: its nine houses and the sail house as buildings of its own kit (HomeVillageKit), what stands between them (HomeVillageWorks), its ways and the dock's deck. Plan is the plan being drawn, handed in by whoever knows the island (City/Game's HomeIslandGround), so nothing here names the islands.
public static class HomeVillageMade
{
    public const string Key = "home-village";
    public const int SailHouse = -1;

    static HomeVillagePlan plan;
    static Func<HomeVillagePlan> from;
    static ITestGround ground;

    public static readonly MadePlace[] Places =
    {
        new(Key, () => Settlement(Plan), () => ground, new PlaceKit(HomeVillageKit.Kinds, HomeVillageKit.Make, Said, b => new[] { b.household.name })) { trodden = () => HomeVillageTrodden.Of(Plan), ready = () => ground != null, people = () => Plan.huts.Sum(h => h.household.People), folk = Folk, glows = new PlaceGlow[] { new(CityLooks.HomeFlameLow, 1.15f, burns: true), new(CityLooks.HomeFlameHigh, 0.95f, burns: true), new(CityLooks.HomeFire, 10f * FlamePaint.Burns, burns: true) } },
    };

    public static HomeVillagePlan Plan => plan ??= from?.Invoke() ?? throw new InvalidOperationException("the home village has been handed no plan: HomeIslandGround.Fill first");

    static HomeStorm storm = HomeStorm.Calm;
    [ThreadStatic] static HomeStorm here;

    public static HomeStorm Storm
    {
        get => here ?? storm;
        set => storm = value;
    }

    public static T In<T>(HomeStorm state, Func<T> makes)
    {
        var was = here;
        here = state;
        try
        {
            return makes();
        }
        finally
        {
            here = was;
        }
    }

    public static void Handed(HomeVillagePlan p)
    {
        if (plan == null && from == null) plan = p;
    }

    public static void Hand(Func<HomeVillagePlan> laid, ITestGround drawn)
    {
        from = laid;
        ground = drawn;
        plan = null;
    }

    public static List<SettlementBuilding> Buildings(HomeVillagePlan p)
    {
        var all = new List<SettlementBuilding>();
        foreach (var h in p.huts)
        {
            var front = h.form == HomeForm.Shed ? h.Front : h.Front;
            all.Add(new SettlementBuilding(h.at, front, h.wide, h.deep, h.floor, h.wall, h.peak - h.eaves, CityLooks.Pandanus, CityLooks.HomeThatch, false, false, h.index,
                new SettlementHousehold("home", h.name, h.form != HomeForm.Shed, CottageTrade.Fisher, Standing.Middle), VillageWalling.Plank, HomeVillageKit.KindOf(h)));
        }
        var loom = p.Piece(HomePieceKind.Loom);
        all.Add(new SettlementBuilding(loom.at, p.site.toSea, HomeVillageKit.SailsWide, HomeVillageKit.SailsDeep, p.Ground(loom.at) + HomeVillageKit.SailsFloor, 2.75f, 3f, CityLooks.Pandanus, CityLooks.HomeThatch, false, false, SailHouse,
            new SettlementHousehold("works", "the sail house over the loom", false, CottageTrade.Fisher, Standing.Middle), VillageWalling.Plank, HomeVillageKit.Sails));
        return all;
    }

    public static SettlementPlan Settlement(HomeVillagePlan p)
    {
        var s = new SettlementPlan(Key);
        s.buildings.AddRange(Buildings(p));
        foreach (var pad in p.pads) s.pads.Add(pad.pad);
        foreach (var w in p.ways) s.ways.Add((w.line, w.wide * 0.5f));
        s.pieces.AddRange(HomeVillageWorks.Of(p, Storm));
        var end = p.site.dockFrom + p.site.toSea * (p.site.dockLength + HomeVillageSite.HeadLong);
        s.decks.Add((new[] { p.site.dockFrom - p.site.toSea * 0.5f, end }, HomeVillageSite.DockWide * 0.5f, new[] { HomeVillageSite.DeckUp, HomeVillageSite.DeckUp }));
        var head = p.site.DockHead;
        s.decks.Add((new[] { head - p.site.Side * (HomeVillageSite.HeadHalfWide - 1.3f), head + p.site.Side * (HomeVillageSite.HeadHalfWide - 1.3f) }, HomeVillageSite.HeadLong * 0.5f, new[] { HomeVillageSite.DeckUp, HomeVillageSite.DeckUp }));
        return s;
    }

    public static IEnumerable<PlacePerson> Folk(PlaceHour hour) => HomeVillageFolk.At(hour).Select((f, n) =>
    {
        var foot = Plan.site.At(f.at.x, f.at.y);
        float floor = Mathf.Max(0f, Mathf.Max(Plan.Ground(foot), Places[0].Plan.DeckAt(foot)));
        return new PlacePerson(new Vector3(foot.x, floor + f.up, foot.y), f.turn + Plan.site.Facing, f.pose, n, f.tall, KitMesh.ColourOf(f.cloth), f.Old);
    });

    public static string Said(SettlementBuilding b) => b.household.name;
}

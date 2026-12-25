using System.Collections.Generic;
using UnityEngine;

// The near village (#1571, D61): the island people's second village, five homes and twelve people on the near isle's beach, laid by the starting village's own maker (HomeVillage) from a layout of its own on the ground it is handed: the salters' long house on stilts over the low ground by their pans, the flax growers' round hut by their fenced plot, a rope-maker's and a reef gleaners' round huts, and the long house of the one who keeps the stall and the ask board, both on the way up from the landing. Its trades are none of home's. Lay gives the huts, ways and things as the starting village's plan has them; Settlement the one settlement plan (D56) of it, its flax plot's fence with a gate where the way goes in.
public static class NearVillage
{
    public const string Key = "near-village", Fire = "fire", SeaWay = "sea way", Level = "level", Round = "round", Landing = "landing", Pans = "salt pans";
    public const int Salters = 0, FlaxGrowers = 1, RopeMaker = 2, Gleaners = 3, StallKeeper = 4;
    public const float PlotGap = 0.3f, PlotWay = 0.45f;

    public static readonly HomeHutPlace[] Huts =
    {
        new("the salters' house", HomeForm.Long, HomeWalls.Woven, -23f, 11f, 6.8f, 4.6f, 0f, HomeTrade.Salter, 2, 0, 2, "a family who make salt"),
        new("the flax growers' hut", HomeForm.Round, HomeWalls.Reed, 15.5f, -10.5f, 6.4f, 6.4f, 0f, HomeTrade.FlaxGrower, 2, 0, 1, "a flax grower's family"),
        new("the rope-maker's hut", HomeForm.Round, HomeWalls.Reed, -14.5f, -10f, 6.4f, 6.4f, 0f, HomeTrade.RopeMaker, 1, 1, 0, "a rope-maker and an old father"),
        new("the reef gleaners' hut", HomeForm.Round, HomeWalls.Reed, 17f, 7.5f, 5.8f, 5.8f, 0f, HomeTrade.Gleaner, 2, 0, 0, "two who walk the reef at low water"),
        new("the stall-keeper's house", HomeForm.Long, HomeWalls.Woven, 0f, -22f, 6f, 4.4f, 0f, HomeTrade.StallKeeper, 1, 0, 0, "the one who keeps the stall and the board"),
    };

    public static readonly HomeShorePlace[] Shore =
    {
        new(HomeShoreKind.Canoe, "the gleaners' outrigger canoe", 21f, 25f, 6f, Gleaners),
        new(HomeShoreKind.Canoe, "the salters' small canoe", -11f, 27f, 4.6f, Salters),
    };

    static List<HomePiece> Pieces(HomeVillageSite site)
    {
        float f = site.Facing;
        var list = new List<HomePiece> { new(HomePieceKind.Fire, "the fire", site.middle, new Vector2(0.9f, 0.9f), f, 1.2f) };
        for (int i = 0; i < 4; i++)
        {
            float a = f + HomeVillageSite.LogsTurn + i * 90f;
            list.Add(new HomePiece(HomePieceKind.Seat, "a log seat", site.middle + HomeVillageSite.Compass(a) * HomeVillageSite.LogOut, new Vector2(0.2f, HomeVillageSite.LogHalf), HomeVillageSite.LogLies(a), 0.6f));
        }
        list.Add(new HomePiece(HomePieceKind.Landing, "the landing", site.dockFrom, new Vector2(1.5f, 1.5f), f, 0f));
        list.Add(new HomePiece(HomePieceKind.AskBoard, "the ask board", site.At(-4.5f, 12f), new Vector2(0.8f, 0.15f), f, 0.8f));
        list.Add(new HomePiece(HomePieceKind.Stall, "the stall", site.At(5.5f, 12.5f), new Vector2(1.5f, 0.9f), f, 0.8f));
        list.Add(new HomePiece(HomePieceKind.FlaxRack, "the flax rack", site.At(25.5f, -6f), new Vector2(0.4f, 1.9f), f, 0.8f));
        list.Add(new HomePiece(HomePieceKind.FlaxPlot, "the flax plot", site.At(33f, -17f), new Vector2(6f, 5f), f, 0.6f));
        return list;
    }

    public static HomeVillagePlan Lay(ISettlementGround ground)
    {
        var marks = ground.Marks;
        var site = HomeVillageSite.Of(ground.Seed, marks.PointOf(Fire), marks.PointOf(SeaWay), marks.NumberOf(Level), marks.NumberOf(Round), marks.PointOf(Landing), 0f, ground.Height);
        var layout = new HomeVillageLayout(Huts, Shore, s =>
        {
            var list = Pieces(s);
            list.Add(new HomePiece(HomePieceKind.SaltPans, "the salt pans", marks.PointOf(Pans), new Vector2(4.6f, 3.6f), s.Facing, 0.6f));
            return list;
        });
        return HomeVillage.Lay(site, layout);
    }

    public static SettlementPlan Settlement(ISettlementGround ground) => Settlement(Lay(ground));

    public static SettlementPlan Settlement(HomeVillagePlan plan, string key = Key)
    {
        var v = new SettlementPlan(key);
        foreach (var p in plan.pads) v.pads.Add(p.pad);
        foreach (var h in plan.huts)
            v.buildings.Add(new SettlementBuilding(h.at, h.Front, h.wide, h.deep, h.floor, h.eaves, h.peak - h.eaves, h.walls == HomeWalls.Reed ? CityLooks.Mat : CityLooks.Plait, CityLooks.Thatch, false, false, plan.site.seed * 131 + h.index,
                new SettlementHousehold(h.Round ? "a round hut" : "a long house", h.name, h.household.People > 0, TradeOf(h.household.trade), Standing.Middle), VillageWalling.Plank));
        foreach (var w in plan.ways) v.ways.Add((w.line, w.wide * 0.5f));
        if (plan.Has(HomePieceKind.FlaxPlot))
        {
            var plot = plan.Piece(HomePieceKind.FlaxPlot);
            foreach (var w in plan.ways)
                if (w.kind == HomeWayKind.Work && plot.Outside(w.line[^1]) < plot.keep + HomeVillage.WorkWay) v.ways.Add((new[] { w.line[^1], plot.at }, PlotWay));
            var a = plot.Across * (plot.half.x + PlotGap);
            var b = plot.Along * (plot.half.y + PlotGap);
            v.bounds.Add((new[] { plot.at - a - b, plot.at + a - b, plot.at + a + b, plot.at - a + b, plot.at - a - b }, VillageBound.Wattle));
        }
        foreach (var s in plan.shore)
            if (s.kind == HomeShoreKind.Canoe) v.boats.Add((s.at, s.turn, s.upturned));
        foreach (var p in plan.pieces)
            if (p.kind == HomePieceKind.FlaxRack) v.racks.Add((p.at - p.Along * p.half.y, p.at + p.Along * p.half.y));
        foreach (var t in plan.things)
            if (!t.inside && Drawn(t.kind, out var kind)) v.things.Add((kind, t.at, t.turn));
        return v.Gated();
    }

    static CottageTrade TradeOf(HomeTrade trade) => trade switch
    {
        HomeTrade.FlaxGrower => CottageTrade.Farmer,
        HomeTrade.Gleaner => CottageTrade.Fisher,
        _ => CottageTrade.Labourer,
    };

    static bool Drawn(ThingKind kind, out QuarterThing drawn)
    {
        drawn = kind switch
        {
            ThingKind.Woodpile => QuarterThing.Woodpile,
            ThingKind.Crock => QuarterThing.Pot,
            ThingKind.Paddle => QuarterThing.Oars,
            _ => QuarterThing.Basket,
        };
        return kind is ThingKind.Woodpile or ThingKind.Crock or ThingKind.Paddle or ThingKind.Basket or ThingKind.FishBasket;
    }
}

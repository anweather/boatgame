using System;
using UnityEngine;

// What is done on the starting village's ground (TroddenSite), read from its own plan: its fire and seats, its loom and racks, the canoes and nets on its shore, each home's door with the step and the water thrown out at it, the spring, and in the village made to be looked at the swing and the flame tree's fallen petals.
public static class HomeVillageTrodden
{
    public const int RoundSides = 12, Salt = 877;
    public const float PetalReach = 9.5f;

    static TroddenWork? Of(HomePieceKind kind) => kind switch
    {
        HomePieceKind.Fire or HomePieceKind.SignalFire => TroddenWork.Fire,
        HomePieceKind.Seat or HomePieceKind.Bench => TroddenWork.Bench,
        HomePieceKind.Loom or HomePieceKind.LoomHouse => TroddenWork.Loom,
        HomePieceKind.FlaxRack or HomePieceKind.FlaxPlot => TroddenWork.Straw,
        HomePieceKind.CanoeYard or HomePieceKind.ShipwrightsShed or HomePieceKind.NewMast => TroddenWork.Chop,
        HomePieceKind.Landing or HomePieceKind.CanoeLaunch => TroddenWork.Landing,
        HomePieceKind.Stall => TroddenWork.Stall,
        HomePieceKind.Smokehouse => TroddenWork.Fish,
        HomePieceKind.Gong or HomePieceKind.Bell or HomePieceKind.GamePost or HomePieceKind.RaceStake or HomePieceKind.AskBoard => TroddenWork.Door,
        _ => null,
    };

    public static TroddenSite Of(HomeVillagePlan plan)
    {
        var s = new TroddenSite { seed = plan.site.seed * 613 + Salt, windFrom = plan.site.windBlows.sqrMagnitude > 0f ? -plan.site.windBlows : new Vector2(0f, 1f) };
        foreach (var piece in plan.pieces)
            if (Of(piece.kind) is { } work)
            {
                bool fire = work == TroddenWork.Fire;
                float turn = piece.turn * Mathf.Deg2Rad;
                s.Mark(work, piece.at, fire ? -plan.site.toSea : new Vector2(Mathf.Sin(turn), Mathf.Cos(turn)), fire ? 0.7f : Mathf.Min(piece.half.x, 2f), fire ? 0.7f : Mathf.Min(piece.half.y, 5f));
            }
        foreach (var shore in plan.shore) s.Mark(shore.kind == HomeShoreKind.Canoe ? TroddenWork.Boat : TroddenWork.Net, shore.at, shore.Along, shore.wide * 0.5f, shore.lng * 0.5f);
        foreach (var h in plan.huts)
        {
            if (h.form == HomeForm.Shed)
            {
                s.Mark(TroddenWork.Chop, h.at, h.Front, h.wide * 0.4f, h.deep * 0.4f);
                continue;
            }
            if (h.raise != HomeRaise.Stilts)
            {
                if (h.Round)
                    for (int k = 0; k < RoundSides; k++)
                    {
                        Vector2 On(int j) => h.at + HomeVillageSite.Compass(360f * j / RoundSides) * h.Radius;
                        s.walls.Add(new TroddenWall(On(k), On(k + 1), HomeVillageSite.Compass(360f * (k + 0.5f) / RoundSides), true));
                    }
                else s.House(h.at, h.Front, h.wide, h.deep);
            }
            var front = h.raise == HomeRaise.Stilts ? (h.DoorOut - h.Door).normalized : h.Front;
            TroddenPlaces.Doorway(s, h.raise == HomeRaise.Stilts ? h.stepFoot : h.Door, front, h.index + 1);
            var beside = h.DoorOut + new Vector2(front.y, -front.x) * 2f;
            if (h.household == null) continue;
            if (h.household.trade == HomeTrade.NetMender || h.household.trade == HomeTrade.Fisher) s.Mark(h.household.trade == HomeTrade.Fisher ? TroddenWork.Fish : TroddenWork.Net, beside, front, 0.3f, 0.3f);
            if (h.household.trade == HomeTrade.Boatwright) s.Mark(TroddenWork.Chop, beside, front, 0.3f, 0.3f);
            if (h.household.trade == HomeTrade.Weaver) s.Mark(TroddenWork.Loom, beside, front, 0.3f, 0.3f);
        }
        foreach (var w in plan.ways)
            if (w.line is { Length: > 1 }) s.ways.Add(new TroddenWay(w.line, w.wide * 0.5f, Mathf.Clamp01(0.6f + 0.4f * w.worn), w.kind is HomeWayKind.Shed or HomeWayKind.Yard));
        s.ways.Add(new TroddenWay(new[] { plan.site.middle - plan.site.toSea * 1.5f, plan.site.middle + plan.site.toSea * 1.5f }, 4.4f, 0.95f));
        foreach (var c in plan.clearings) s.ways.Add(new TroddenWay(new[] { c.at, c.at + plan.site.Side * 0.3f }, Mathf.Max(c.round, TroddenMap.Yard + 0.1f)));
        if (plan.layout.made) Made(s, plan);
        TroddenPlaces.Carried(s);
        return s;
    }

    static void Made(TroddenSite s, HomeVillagePlan plan)
    {
        var tree = plan.site.At(HomeVillageWorks.Tree.x, HomeVillageWorks.Tree.y);
        s.Mark(TroddenWork.Petals, tree, Vector2.up, PetalReach, PetalReach);
        var swing = HomeFlameTree.OnLimb(4, 0.88f);
        s.Mark(TroddenWork.Swing, plan.site.At(HomeVillageWorks.Tree.x + swing.x, HomeVillageWorks.Tree.y + swing.z), plan.site.Side, 0.1f, 0.3f);
        s.Mark(TroddenWork.Well, plan.site.At(HomeVillageWorks.SpringAt.x, HomeVillageWorks.SpringAt.y), plan.site.toSea, 0.5f, 0.5f);
        s.Mark(TroddenWork.Stall, plan.site.At(HomeVillageWorks.StallAt.x, HomeVillageWorks.StallAt.y), plan.site.toSea, 1f, 0.8f);
    }

    public static Func<Vector2, bool> Closed(HomeVillagePlan plan, Func<Vector2, float> groundAt, float water) => p =>
    {
        if (groundAt(p) < water + 0.06f) return true;
        foreach (var h in plan.huts)
            if (h.form != HomeForm.Shed && h.Outside(p) < 0f) return true;
        return false;
    };
}

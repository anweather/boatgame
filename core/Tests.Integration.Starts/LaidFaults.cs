// What is wrong with the things of one world as it starts, in words: the raft one builds and the camp on the island one wakes on, home's houses, dock, board, stall and coconuts, the day's first asks, the village drawn from its kit and the near village's people.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class LaidFaults
{
    const float Dry = 0.1f, LogThick = 0.4f, MastForward = 0.3f;

    static readonly HomePieceKind[] onLand = { HomePieceKind.Fire, HomePieceKind.Seat, HomePieceKind.GamePost, HomePieceKind.RaceStake, HomePieceKind.Bench, HomePieceKind.Shelter, HomePieceKind.TorchRack, HomePieceKind.Gong, HomePieceKind.NewMast, HomePieceKind.FlaxRack, HomePieceKind.MouldShelf, HomePieceKind.CanoeYard, HomePieceKind.Landing };

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static void Try(List<string> bad, string what, Action makes)
    {
        try
        {
            makes();
        }
        catch (Exception e)
        {
            bad.Add($"{what} threw {e.GetType().Name}, {e.Message} {e.StackTrace?.Split('\n').FirstOrDefault()?.Trim()}");
        }
    }

    public static List<string> Of(StartedWorld w)
    {
        var bad = new List<string>();
        Try(bad, "the raft and the camp", () => WhereOneWakes(w, bad));
        Try(bad, "home's pieces", () => Pieces(w, bad));
        Try(bad, "the board and the stall", () => Trade(w, bad));
        Try(bad, "the coconuts", () => Nuts(w, bad));
        Try(bad, "the village drawn", () => Drawn(w, bad));
        Try(bad, "the near village", () => Near(w, bad));
        return bad;
    }

    static void WhereOneWakes(StartedWorld w, List<string> bad)
    {
        var cay = w.wreck;
        if (cay.cay == null) bad.Add("the island one wakes on is not the made one");
        if (cay.Height(cay.village) < 0.8f) bad.Add($"one wakes {cay.Height(cay.village):0.0} m up");
        if (cay.Height(cay.dockFrom) is < -1.6f or > -0.5f) bad.Add($"the raft is built in {-cay.Height(cay.dockFrom):0.0} m of water");
        var island = new RaisedIsland(cay, w.seed);
        foreach (var step in RaisingStep.ByMake)
            if (step is GroundStep or PalmsStep or RocksStep or PlantsStep or CayStep) step.Make(island);
        if (island.Of<CayStep.Made>().wreck == null) bad.Add("no wreck on the cay");
        if (CayPlan.LogsLie.Length != RaftBuilding.Logs - RaftBuilding.AtStart) bad.Add($"{CayPlan.LogsLie.Length} logs lie for the raft");
        foreach (var spot in CayPlan.LogsLie.Append(CayPlan.MastLies))
            if (cay.Height(cay.centre + cay.cay.Local(cay.cay.Dry(spot, l => cay.Height(cay.centre + l)))) < 0.5f) bad.Add("a part of the raft lies in the water");
        var raft = new RaftBuilding();
        for (int k = RaftBuilding.AtStart; k < RaftBuilding.Logs; k++)
            if (!raft.Lay(LooseKind.Log)) bad.Add($"the raft takes no log {k + 1}");
        if (!raft.Lay(LooseKind.Mast) || !raft.Whole) bad.Add("the raft is never whole");
        if (Coconuts.OfTheCay(cay).Count == 0) bad.Add("no coconuts where one wakes");
    }

    static void Pieces(StartedWorld w, List<string> bad)
    {
        var plan = w.plan;
        foreach (var kind in onLand)
        {
            var all = plan.pieces.FindAll(p => p.kind == kind);
            if (all.Count == 0) bad.Add($"no {kind}");
            foreach (var p in all)
            {
                if (plan.Ground(p.at) < Dry) bad.Add($"{p.name} in the sea, {plan.Ground(p.at):0.0} m");
                if (kind != HomePieceKind.Shelter && kind != HomePieceKind.CanoeYard && plan.huts.Find(h => h.Outside(p.at) < 0f) is { } hut) bad.Add($"{p.name} in {hut.name}");
            }
        }
        foreach (var h in plan.huts)
            if (h.groundLow < Dry) bad.Add($"{h.name} stands in the sea, {h.groundLow:0.0} m");
        foreach (var s in plan.shore)
            if (s.ground < Dry) bad.Add($"{s.name} lies in the sea, {s.ground:0.0} m");
        if (plan.site.dockLength is < 6f or > 40f) bad.Add($"the dock is {plan.site.dockLength:0.0} m long");
        float head = plan.Ground(plan.site.DockHead);
        if (head > -1f) bad.Add($"the dock's head stands in {-head:0.0} m of water");
    }

    static void Trade(StartedWorld w, List<string> bad)
    {
        TradeFrame board = VillageTrade.Board(w.plan), stall = VillageTrade.Stall(w.plan);
        foreach (var (what, at) in new[] { ("the board", board), ("the stall", stall) })
        {
            if (at.at.y < Dry) bad.Add($"{what} in the sea");
            if (w.plan.huts.Find(h => h.Outside(Flat(at.at)) < 0f) is { } hut) bad.Add($"{what} in {hut.name}");
        }
        VillageTrade.Laid(w.plan, board, TradePlaces.Giving);
        VillageTrade.Laid(w.plan, stall, TradePlaces.Trading);
        var asks = new CrewAsks(w.seed, HomeSea.Of(AskPlaces.Of(w.seed, p => Flax.Stands(p).Count > 0))) { givesTheRaft = true };
        asks.Advance(600.0);
        if (asks.board.Count == 0) bad.Add("nobody asks for anything on the first day");
    }

    static void Nuts(StartedWorld w, List<string> bad)
    {
        var nuts = Coconuts.Lying(w.home, w.seed);
        if (nuts.Count < 6) bad.Add($"{nuts.Count} coconuts lie at home");
        if (nuts.Exists(n => n.y < Dry)) bad.Add("a coconut lies in the sea");
    }

    static void Drawn(StartedWorld w, List<string> bad)
    {
        var alive = w.Alive(EveryWorldStartsTests.Day, DaySky.Fair());
        if (HomeVillageMade.Settlement(w.plan) == null) bad.Add("no village is drawn");
        if (LivingVillage.Of(alive) == null) bad.Add("nobody of the village is heard");
        foreach (var kinds in new[] { new[] { "stilt", "hulks", "cone", "giant" }, new[] { "cliff", "grid", "chalk", "caps" }, new[] { "bone" } }) HomeGuests.Places(alive, kinds);
        if (alive.WaysGround() == null) bad.Add("no ground to make way on");
    }

    static void Near(StartedWorld w, List<string> bad)
    {
        var near = w.NearVillage(EveryWorldStartsTests.Day);
        if (near.life.people.Count != NearVillageFolk.People.Length) bad.Add($"{near.life.people.Count} people in the near village");
        foreach (var p in near.life.people)
            if (p.stays.Count == 0) bad.Add($"{p.name} of the near village is never seen");
    }
}

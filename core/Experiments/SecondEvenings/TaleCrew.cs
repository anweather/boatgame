// The rules tried on the second evening and those after it, in the crews' own play (EveningCrew's fourth part): what somebody tells at each peopled place (Tales) hung first on its board as an ask, what is met half way to a shore never seen (HalfWay), and what the counts need: each trip, and what lay in reach unwalked at each evening's end.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class EveningCrew
{
    readonly HashSet<string> walkedKinds = new() { "palms" }, metHalfWay = new(), metFolk = new();
    readonly HashSet<(int, int)> heard = new();
    int bound = -1, boundFrom = -1;
    double boundAt, boundKm, boundWay;

    bool Stormy(Isle i) => Storms.Seas(i.centre, Storms.SeasMiddle(e.seed, PaceSettings.Default), PaceSettings.Default) > 0f;

    static string KindOf(Isle i) => i.legend == "dinosaurs" ? i.legend : i.biome;

    float KmByBoat(int from, int to)
    {
        if (sea.sighted.Contains(to)) return sea.WayKm(from, to, Reach);
        float best = float.PositiveInfinity;
        foreach (var by in sea.sighted)
            if (sea.LegKm(by, to) is var leg && leg <= Reach && leg < best) best = Math.Min(best, sea.WayKm(from, by, Reach) + leg);
        return best;
    }

    List<TalePlace> PlacesFrom(int from) => world.isles.Where(i => i.key != from && i.key != City && !i.HandMade).Select(i => new TalePlace
    {
        place = i.key, stormy = Stormy(i), sign = HalfWay.SignOf(i.Biome.signs, metHalfWay), metresAway = i.centre - sea.Of(from).centre, walked = sea.visited.Contains(i.key),
        kmByBoat = sea.visited.Contains(i.key) ? 0f : KmByBoat(from, i.key),
    }).ToList();

    partial void Cares(ref float forCoins, ref int forNew)
    {
        if (!shipPaid) return;
        forCoins = 0f;
        forNew = Temper.Wandering.novelty;
    }

    partial void RidesOut(ref float metresASecond, SeaNow s, Vector2 heading)
    {
        if (boat != AskBoat.Ship || s.level < BoatWay.Gale) return;
        var under = new SeaNow(new WeatherAhead.Moment { strength = 3f, wind = s.toward, see = s.see }, false, 0f, false, Hurry.Why.None);
        metresASecond = (1f - CrewPace.Default.shipRideOutTimes) * BoatWay.MetresASecond(boat, under, heading);
    }

    partial void Terms(AskTerms terms)
    {
        if (!way.leads) return;
        terms.walked = p => sea.visited.Contains(p) || p == City || Stormy(sea.Of(p));
        terms.leadsKm = boat == AskBoat.Ship ? 60f : raftReach;
    }

    partial void Pointed(List<Ask> board)
    {
        if (!way.leads || board.Count == 0) return;
        foreach (var s in board[0].steps.Where(s => s.where >= 0)) sea.sighted.Add(s.where);
    }

    partial void Dares(ref float km)
    {
        if (shipPaid) km = float.PositiveInfinity;
    }

    const double Patience = 25 * 60.0;

    double SinceNew => played - e.seen.Where(s => Judged.Told(s.kind)).Select(s => s.played).DefaultIfEmpty(0.0).Max();

    int Known()
    {
        if (temper.name == "greedy" && !shipPaid) return -1;
        if (way.tales)
        {
            var tale = Tales.Next(PlacesFrom(at), boat, boat == AskBoat.Ship ? 60f : 25f, TalkSettings.Default);
            if (tale == null) return -1;
            if (sea.sighted.Add(tale.of.place) | heard.Add((at, tale.of.place))) Say($"{(economy.At(at) == null ? "The seat at the view looks out to a shore not walked" : "Somebody knows")}: \"{tale.words}\"");
            return way.everyOther && tale.of.place % 2 != 0 ? -1 : tale.of.place;
        }
        if (!way.curious) return -1;
        return world.isles.Where(i => i.key != at && i.key != City && !sea.visited.Contains(i.key) && sea.sighted.Contains(i.key)).Select(i => (i.key, m: WayMinutes(at, i.key))).Where(x => !double.IsInfinity(x.m)).OrderBy(x => x.m).ThenBy(x => x.key).Select(x => x.key).DefaultIfEmpty(-1).First();
    }

    partial void Restless(ref bool none)
    {
        if (SinceNew >= Patience && Known() >= 0) none = true;
    }

    partial void Next(ref bool gone)
    {
        if (SinceNew < Patience || Known() is var to && to < 0) return;
        gone = Set(to);
    }

    partial void OnTheWay(int to)
    {
        bound = to;
        boundFrom = at;
        boundAt = played;
        boundKm = e.km;
        boundWay = sea.WayKm(at, to, Reach);
    }

    partial void AtSea()
    {
        if (!way.halfWay || bound < 0 || sea.visited.Contains(bound) || e.km - boundKm < boundWay / 2f) return;
        var thing = HalfWay.Meets(e.seed, boundFrom, bound, (float)boundWay, sea.Of(bound).Biome.signs, metHalfWay);
        bound = -1;
        if (thing == null) return;
        metHalfWay.Add(thing);
        New("half way", thing);
        Say($"Half way: {thing}.");
    }

    partial void AtLast(int to) => told_?.trips.Add((boundAt, played, to));

    partial void WentAshore(Isle i)
    {
        if (walkedKinds.Add(KindOf(i))) New("kind", KindOf(i));
        if (i.people != null && i.people != SettlementKind.City && metFolk.Add(i.folk)) New("people", i.folk);
    }

    partial void Shelters(ref bool heeds) => heeds &= boat != AskBoat.Ship;

    partial void Climbs(ref bool climbs) => climbs |= temper.name != "greedy" || shipPaid;

    partial void CameUp(Isle i)
    {
        bool lived = i.people == SettlementKind.City || i.draw is "a small village" or "a farmstead and its fields" or "";
        New("view", lived ? $"the view on {i.name}" : i.draw);
        Say($"Up the path to the view{(lived ? "" : $", and there {i.draw}")}.");
    }

    partial void Snapped(Cut cut)
    {
        var near = world.isles.Where(i => i.key != at && !sea.visited.Contains(i.key) && sea.sighted.Contains(i.key) && !float.IsInfinity(sea.WayKm(at, i.key, Reach))).ToList();
        cut.unseen = near.Count;
        cut.unseenKinds = near.Select(KindOf).Where(k => !walkedKinds.Contains(k)).Distinct().Count();
    }
}

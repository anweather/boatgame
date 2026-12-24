// The rules of the second evening and those after it as the game has them, in the crews' own play (EveningCrew's fourth part): what somebody tells where the crew lands (Tales), with the sign that shore shows at the hour (ShoreSigns); on a way so told, that sign seen in its hours, a moment the first time a crew meets its kind, and one of the six small things half way (HalfWay, KnownShores: laid in open water, each once, a whale only where a whale's road is crossed); and what the counts need: each trip, and what lay in reach unwalked at each evening's end.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class EveningCrew
{
    readonly HashSet<string> walkedKinds = new() { "palms" }, metHalfWay = new(), signsMet = new(), metFolk = new();
    readonly HashSet<(int, int)> heard = new();
    int bound = -1, boundFrom = -1;
    double boundAt, boundKm, boundWay;
    readonly Dictionary<int, (int to, ShoreSign sign)> tales = new();
    static readonly Dictionary<int, WhaleRoads> whaleRoads = new();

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
        place = i.key, stormy = Stormy(i), biome = i.biome, signs = i.Biome.signs, lived = i.people != null, metresAway = i.centre - sea.Of(from).centre, walked = sea.visited.Contains(i.key),
        kmByBoat = sea.visited.Contains(i.key) ? 0f : KmByBoat(from, i.key),
    }).ToList();

    float OpenWater(Vector2 at) => world.isles.Min(i => (i.centre - at).magnitude - i.land);

    bool CrossesAWhalesRoad(Vector2 a, Vector2 b)
    {
        WhaleRoads roads;
        lock (whaleRoads)
            if (!whaleRoads.TryGetValue(e.seed, out roads)) whaleRoads[e.seed] = roads = new WhaleRoads(e.seed, GameDay.Seconds);
        lock (roads) return HalfWay.CrossesARoad(roads.Nearest, a, b, out _);
    }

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

    partial void Dares(ref float km)
    {
        if (shipPaid) km = float.PositiveInfinity;
    }

    const double Patience = 25 * 60.0;

    bool Wonders()
    {
        bool wonders = false;
        WantsToGo(ref wonders);
        return wonders;
    }

    double SinceNew => played - e.seen.Where(s => Judged.Told(s.kind)).Select(s => s.played).DefaultIfEmpty(0.0).Max();

    int Known()
    {
        if (temper.name == "greedy" && !shipPaid && !way.greedyHeeds) return -1;
        if (way.tales)
        {
            var tale = Tales.Next(PlacesFrom(at), boat, boat == AskBoat.Ship ? 60f : 25f, Hour, TalkSettings.Default);
            if (tale == null) return -1;
            int to = (int)tale.of.place;
            tales[at] = (to, tale.sign);
            if (sea.sighted.Add(to) | heard.Add((at, to))) Say($"{(economy.At(at) == null ? "The seat at the view looks out to a shore not walked" : $"Somebody knows: \"{tale.Words(world.At(at)?.folk)}\"")}");
            return way.everyOther && to % 2 != 0 ? -1 : to;
        }
        if (!way.curious) return -1;
        return world.isles.Where(i => i.key != at && i.key != City && !sea.visited.Contains(i.key) && sea.sighted.Contains(i.key)).Select(i => (i.key, m: WayMinutes(at, i.key))).Where(x => !double.IsInfinity(x.m)).OrderBy(x => x.m).ThenBy(x => x.key).Select(x => x.key).DefaultIfEmpty(-1).First();
    }

    partial void Restless(ref bool none)
    {
        TakesTheCloth();
        if (HomeOrYard() >= 0 || Wonders() || SinceNew >= Patience && Known() >= 0) none = true;
    }

    partial void Next(ref bool gone)
    {
        if (HomeOrYard() is var there && there >= 0)
        {
            gone = Set(there);
            return;
        }
        Follows(ref gone);
        if (gone || SinceNew < Patience || Known() is var to && to < 0) return;
        gone = Set(to);
    }

    partial void OnTheWay(int to)
    {
        bound = to;
        boundFrom = at;
        boundAt = played;
        boundKm = e.km;
        boundWay = sea.WayKm(at, to, Reach);
        ThingOnTheWay();
    }

    partial void AtSea()
    {
        if (!way.halfWay || bound < 0 || sea.visited.Contains(bound)) return;
        bool toldOf = tales.TryGetValue(boundFrom, out var tale) && tale.to == bound;
        double left = boundWay - (e.km - boundKm);
        if (toldOf && left <= tale.sign.km && left >= ShoreSigns.Close && tale.sign.Shows(Hour) && tale.sign.look != ShoreLook.Land && signsMet.Add(tale.sign.sign))
        {
            New("half way", tale.sign.sign);
            Say($"There it is: {tale.sign.seen}.");
        }
        if (thingAt < 0 || e.km - boundKm < thingAt) return;
        thingAt = -1;
        metHalfWay.Add(thing);
        Brings();
        New("half way", thing);
        Say($"Half way: {thing}.");
    }

    double thingAt = -1;
    string thing;

    void ThingOnTheWay()
    {
        thingAt = -1;
        if (!way.halfWay || !tales.TryGetValue(boundFrom, out var tale) || tale.to != bound) return;
        Vector2 a = sea.Of(boundFrom).centre, b = sea.Of(bound).centre;
        thing = HalfWay.Meets(e.seed, boundFrom, bound, (b - a).magnitude / 1000f, CrossesAWhalesRoad(a, b), metHalfWay);
        if (thing != null && (HalfWay.Where(e.seed, boundFrom, bound, a, b, OpenWater, out _) || thing == HalfWay.Whale)) thingAt = boundWay / 2f;
    }

    partial void AtLast(int to) => told_?.trips.Add((boundAt, played, to));

    partial void WentAshore(Isle i)
    {
        if (walkedKinds.Add(KindOf(i))) New("kind", KindOf(i));
        if (tales.Values.Any(t => t.to == i.key)) Brings();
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

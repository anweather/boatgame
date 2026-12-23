// The talk on seed 1's city nearest home (Rik, its bone city since C67, chalk before) and its giant's city (D50), laid by the island maker: the town the talk is given is the plan's (its people, homes, streets and places); from two dozen homes the way to every place a person gives directions by follows the plan's streets, each leg on the plan's streets and named by the street most of it runs on, each leg joined to the next, and ends at the place; a way longer than two legs says the two, then to ask again at the landmark where the second ends; the way is found from every home; the same seed lays the same town and the same people.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class TalkCityTests
{
    static readonly TalkSettings S = TalkSettings.Default;
    static Dictionary<string, (TalkTown town, CityPlan plan)> towns;

    static (TalkTown town, CityPlan plan) Town(string theme)
    {
        towns ??= new Dictionary<string, (TalkTown, CityPlan)>();
        if (towns.TryGetValue(theme, out var t)) return t;
        var (shape, sites) = CityPlanTests.Settle(1, theme);
        var (placed, ws) = CityThemesTests.World1(1);
        int key = ws.cityKeys.First(k => ws.ThemeOf(k).id == theme);
        t = (TalkTowns.From(1, key, sites.city), sites.city);
        towns[theme] = t;
        return t;
    }

    static readonly string[] Themes = new[] { WorldSites.GameSeedsNearestCity, "giant" }.Where(CityPlanTests.InPlay).ToArray();

    [Test]
    public void AnAskAtMawasInItsAfternoonIsSaidByItsOwnSky()
    {
        var (_, sites) = CityPlanTests.Settle(13, "bone");
        var (placed, ws) = CityThemesTests.World1(13);
        int key = ws.cityKeys.First(k => ws.ThemeOf(k).id == "bone");
        var island = placed.First(p => p.key == key).centre;
        var town = TalkTowns.From(13, key, sites.city, island);
        double now = S.TimeOf(3, 17.1f) - Warmth.DaysEast(island.x) * S.daySeconds;
        var ask = new Ask { id = "4242:3:0", archetype = "carry", giver = key, offered = 0, until = now + 6.0 / 24.0 * S.daySeconds };
        ask.steps.Add(new AskStep { kind = DeedKind.Got, what = "parcel", where = key, need = 1 });
        Assert.AreEqual(17.1f, S.HourAt(now, town.centre), 0.05f, "the talk reads the hour where the city is");
        Assert.AreEqual("dusk", SpokenAsk.Of(ask, town, now, S).byKey);
    }

    [Test]
    public void TheTownIsThePlans()
    {
        foreach (var theme in Themes)
        {
            var (town, plan) = Town(theme);
            Assert.AreEqual(plan.people, town.people, theme);
            Assert.AreEqual(plan.plots.Count(p => p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse), town.homes.Count, theme);
            Assert.AreEqual(plan.streets.Count, town.streets.Count, theme);
            Assert.IsNotNull(town.Spot(TalkSpotKind.Market), theme);
            Assert.IsNotNull(town.Spot(TalkSpotKind.Quay), theme);
            Assert.IsNotNull(town.CityVoice, theme);
            var people = Townsfolk.Of(town);
            Assert.AreEqual(plan.people, people.Count(p => !p.lodger), theme);
            Assert.AreEqual(Townsfolk.LodgersAt(town, PeopleSettings.Default), people.Count(p => p.lodger), $"{theme}: the travellers lodging at the inn");
            foreach (var shop in plan.plots.Where(p => p.type.role == BuildingRole.Shop && p.name != null && p.name.Contains("'s ")))
                Assert.IsTrue(people.Any(p => p.keeper && shop.name.StartsWith(p.name + "'s ")), $"{theme}: {shop.name} has its keeper");
            var again = Townsfolk.Of(TalkTowns.From(1, town.place, plan));
            CollectionAssert.AreEqual(people.Select(p => p.name + p.trade), again.Select(p => p.name + p.trade), theme);
        }
    }

    [Test]
    public void TheWayFollowsThePlansStreetsToThePlace()
    {
        foreach (var theme in Themes)
        {
            var (town, plan) = Town(theme);
            var graph = new StreetGraph(town, S);
            var people = Townsfolk.Of(town);
            var places = town.spots.Where(s => s.kind != TalkSpotKind.Quarter).ToList();
            var near = new StreetsNear(town);
            int routes = 0, legs = 0, long_ = 0;
            var markOff = new List<float>();
            float worst = 0f;
            for (int h = 0; h < town.homes.Count; h += System.Math.Max(1, town.homes.Count / 24))
            {
                var home = town.homes[h];
                var who = people[(int)((long)h * people.Count / town.homes.Count)];
                foreach (var to in places)
                {
                    var line = Speech.Way(who, graph, home.at, to, 1000.0, S);
                    var r = line.route;
                    Assert.IsTrue(r.found, $"{theme}: no way from the home at {home.at} to {to.name} at {to.at}: \"{line}\"");
                    if (r.here) continue;
                    routes++;
                    Assert.That((r.End - to.at).magnitude, Is.LessThanOrEqualTo(S.arriveMetres), $"{theme}: to {to.name}");
                    Assert.That((r.legs[0].From - home.at).magnitude, Is.LessThan(60f), $"{theme}: the way starts near the door");
                    for (int k = 0; k < r.legs.Count; k++)
                    {
                        var leg = r.legs[k];
                        legs++;
                        if (k > 0) Assert.AreEqual(r.legs[k - 1].To, leg.From, $"{theme}: legs {k - 1} and {k} to {to.name} join");
                        for (int j = 0; j < leg.path.Count; j++)
                        {
                            float off = near.Distance(leg.path[j]);
                            worst = Mathf.Max(worst, off);
                            Assert.That(off, Is.LessThan(0.05f), $"{theme}: a point of the way to {to.name} off every street");
                            if (j > 0) Assert.That((leg.path[j] - leg.path[j - 1]).magnitude, Is.LessThanOrEqualTo(S.apartJoinMetres + 0.01f), $"{theme}: a step of the way to {to.name}");
                        }
                        var most = new Dictionary<TalkStreet, float>();
                        for (int j = 1; j < leg.path.Count; j++)
                            foreach (var st in near.Around((leg.path[j] + leg.path[j - 1]) * 0.5f))
                                if (st.Distance((leg.path[j] + leg.path[j - 1]) * 0.5f) < 0.05f) most[st] = (most.TryGetValue(st, out var m) ? m : 0f) + (leg.path[j] - leg.path[j - 1]).magnitude;
                        if (most.Count == 0)
                        {
                            Assert.That(leg.Metres, Is.LessThanOrEqualTo(S.apartJoinMetres), $"{theme}: leg {k} to {to.name} runs on no street");
                            continue;
                        }
                        float named = most.TryGetValue(leg.street, out var n) ? n : 0f;
                        Assert.That(named, Is.GreaterThanOrEqualTo(most.Values.Max() - 0.02f), $"{theme}: leg {k} to {to.name} is named {leg.street.TalkSaid}, which is not the street most of it runs on");
                    }
                    for (int k = 0; k < r.legs.Count && k < S.mostLegs; k++)
                    {
                        StringAssert.Contains(r.legs[k].street.TalkSaid, line.words, theme);
                        if (r.legs[k].mark != null) StringAssert.Contains(r.legs[k].mark.TalkSaid(town.CityVoice), line.words, theme);
                    }
                    Assert.That(line.Sentences, Is.LessThanOrEqualTo(S.mostSentences), $"{theme}: \"{line}\"");
                    if (r.legs.Count > S.mostLegs)
                    {
                        long_++;
                        var v = town.CityVoice;
                        string head = v.askAgain.Substring(0, v.askAgain.IndexOf("{mark}"));
                        StringAssert.Contains(head, line.words, $"{theme}: a longer way says two legs, then ask again: \"{line}\"");
                        var end = r.legs[S.mostLegs - 1];
                        var mark = end.mark != null && Speech.Landmark(end.mark) ? end.mark : town.NearestSpot(end.To, float.PositiveInfinity, Speech.Landmark);
                        StringAssert.EndsWith(TalkWords.Fill(v.askAgain, new Dictionary<string, string> { ["mark"] = mark.TalkSaid(v) }), line.words, $"{theme}: asked again at the landmark nearest where the second leg ends");
                        markOff.Add((mark.at - end.To).magnitude);
                    }
                }
            }
            Assert.That(long_, Is.GreaterThan(10), $"{theme}: some ways are longer than two legs");
            TestContext.Out?.WriteLine($"{theme}: {routes} ways ({long_} longer than {S.mostLegs} legs, each ending \"ask again at\" a landmark, {markOff.OrderBy(x => x).ElementAt(markOff.Count / 2):0} m from the second leg's end at the middle, {markOff.Max():0} m at the most), {legs} legs, every point within {worst:0.000} m of a street; the plan's streets in {graph.Joins + 1} pieces joined by the talk across at most {graph.LongestJoin:0} m, {graph.Unjoined} points of street (no home and no place on them) farther off");
            Assert.That(routes, Is.GreaterThan(100), theme);
        }
    }

    sealed class StreetsNear
    {
        const float Cell = 8f, Margin = 0.1f;
        readonly TalkTown town;
        readonly Dictionary<(int, int), HashSet<TalkStreet>> cells = new();

        public StreetsNear(TalkTown town)
        {
            this.town = town;
            foreach (var st in town.streets)
                for (int k = 0; k < st.points.Count; k++)
                {
                    var a = st.points[k];
                    var b = st.points[System.Math.Min(k + 1, st.points.Count - 1)];
                    for (int x = Key(Mathf.Min(a.x, b.x) - Margin); x <= Key(Mathf.Max(a.x, b.x) + Margin); x++)
                        for (int y = Key(Mathf.Min(a.y, b.y) - Margin); y <= Key(Mathf.Max(a.y, b.y) + Margin); y++)
                        {
                            if (!cells.TryGetValue((x, y), out var set)) cells[(x, y)] = set = new HashSet<TalkStreet>();
                            set.Add(st);
                        }
                }
        }

        static int Key(float v) => Mathf.FloorToInt(v / Cell);

        public IEnumerable<TalkStreet> Around(Vector2 p) => cells.TryGetValue((Key(p.x), Key(p.y)), out var set) ? set : Enumerable.Empty<TalkStreet>();

        public float Distance(Vector2 p)
        {
            float best = float.PositiveInfinity;
            foreach (var st in Around(p)) best = Mathf.Min(best, st.Distance(p));
            return best <= Margin ? best : town.streets.Min(st => st.Distance(p));
        }
    }
}

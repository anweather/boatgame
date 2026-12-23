using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The starting village's firewood out of the wind (#1607, experiment #1247): over thirty seeds, laid as play lays it, each round hut's woodpile against the side its belt's steady wind does not blow on, none on the windward side, against what the lee taken from the sea gave; and every other thing of the household where it stood with that old lee, but the few that moved for room, counted.
public class HomeWoodpileTests
{
    const float InTheLee = 60f, Windward = 120f;

    static readonly Lazy<List<(int seed, HomeVillagePlan was, HomeVillagePlan now)>> villages = new(() => Enumerable.Range(1, 30).AsParallel().AsOrdered().Select(seed =>
    {
        var site = HomeVillageLaid.Site(IslandPlan.Home(seed));
        var now = HomeVillage.Lay(site);
        var old = HomeVillageLaid.Site(IslandPlan.Home(seed));
        old.windBlows = Vector2.zero;
        return (seed, HomeVillage.Lay(old), now);
    }).ToList());

    static void Say(string line) => TestContext.Out?.WriteLine(line);

    static bool Firewood(HomeThing t) => t.kind == ThingKind.Woodpile && t.onWall;

    static List<float> OffTheLee(HomeVillagePlan plan, Vector2 blows) => plan.things.Where(t => Firewood(t) && plan.huts[t.hut].Round).Select(t => Vector2.Angle(t.at - plan.huts[t.hut].at, blows)).ToList();

    [Test]
    public void TheVillageIsHandedItsBeltsSteadyWind()
    {
        foreach (var (seed, was, now) in villages.Value)
        {
            var blows = new WindBelts(seed).Wind(now.site.middle);
            Assert.Greater(blows.magnitude, 0f, $"seed {seed}");
            Assert.Less(Vector2.Angle(blows, now.site.Lee), 0.1f, $"seed {seed}");
        }
    }

    [Test]
    public void NoRoundHutsFirewoodStandsOnTheWindwardSideAndNearlyAllStandsInTheLee()
    {
        int piles = 0, lee = 0, windward = 0, oldPiles = 0, oldLee = 0, oldWindward = 0;
        foreach (var (seed, was, now) in villages.Value)
        {
            var off = OffTheLee(now, now.site.Lee);
            var before = OffTheLee(was, now.site.Lee);
            piles += off.Count;
            lee += off.Count(a => a <= InTheLee);
            windward += off.Count(a => a >= Windward);
            oldPiles += before.Count;
            oldLee += before.Count(a => a <= InTheLee);
            oldWindward += before.Count(a => a >= Windward);
            if (seed == 1)
                foreach (var t in now.things.Where(Firewood)) Say($"seed 1's firewood: {now.huts[t.hut].name} at {t.at.x:F1},{t.at.y:F1}, {Vector2.Angle(t.at - now.huts[t.hut].at, now.site.Lee):F0} off the lee");
            Say($"seed {seed}: off the lee {string.Join(", ", off.Select(a => a.ToString("F0")))}; before {string.Join(", ", before.Select(a => a.ToString("F0")))}");
        }
        Say($"round huts' firewood: {lee} of {piles} in the lee, {windward} on the windward side; before, {oldLee} of {oldPiles} and {oldWindward}");
        Assert.AreEqual(0, windward);
        Assert.GreaterOrEqual(lee, piles * 95 / 100);
        Assert.GreaterOrEqual(piles, oldPiles - 2);
    }

    [Test]
    public void EveryOtherThingStandsWhereItDidButTheFewThatMovedForRoom()
    {
        int things = 0, moved = 0, lost = 0, found = 0;
        foreach (var (seed, was, now) in villages.Value)
        {
            Assert.That(now.huts.Select(h => (h.at, h.doorTo)), Is.EqualTo(was.huts.Select(h => (h.at, h.doorTo))), $"seed {seed}");
            Assert.That(now.pieces.Select(p => (p.at, p.turn)), Is.EqualTo(was.pieces.Select(p => (p.at, p.turn))), $"seed {seed}");
            var after = now.things.Where(t => !Firewood(t)).GroupBy(t => (t.hut, t.why)).ToDictionary(g => g.Key, g => g.ToList());
            foreach (var g in was.things.Where(t => !Firewood(t)).GroupBy(t => (t.hut, t.why)))
            {
                var theirs = after.TryGetValue(g.Key, out var l) ? l : new List<HomeThing>();
                foreach (var t in g)
                {
                    things++;
                    if (theirs.Any(o => o.at == t.at && o.turn == t.turn)) continue;
                    if (theirs.Count < g.Count()) lost++;
                    else moved++;
                    var to = theirs.OrderBy(o => (o.at - t.at).magnitude).FirstOrDefault();
                    Say($"seed {seed}: {now.huts[t.hut].name}, {t.why}: {(to == null ? "found no room" : $"moved {(to.at - t.at).magnitude:F1} m")}");
                }
            }
            foreach (var m in was.missed.Where(m => !now.missed.Contains(m))) { found++; Say($"seed {seed}: {now.huts[m.Item1].name}, {m.Item3}: found room it had not"); }
        }
        Say($"{things} other things: {moved} moved for room, {lost} found no room, {found} found room they had not; missed in all {villages.Value.Sum(v => v.now.missed.Count)}, before {villages.Value.Sum(v => v.was.missed.Count)}; faults {villages.Value.Sum(v => v.now.Faults().Count)}, before {villages.Value.Sum(v => v.was.Faults().Count)}");
        Assert.LessOrEqual(moved, things * 7 / 100);
        Assert.LessOrEqual(lost, 2);
    }
}

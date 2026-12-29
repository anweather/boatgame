// The city of ships walked as the game lays it (#1794): a body of the player's own measures (core/Islands/TownWalk.cs) sent over the solids the game makes of every ship, deck, plank and brow, from the landing and again from the beach, to every door, into the room behind it, along every way and over the decks; and somebody in the water anywhere in the city finds a place to get out near by.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[TestFixture, NonParallelizable]
public sealed class ShipCityWalkedTests
{
    sealed class Laid
    {
        public IslandShape shape;
        public CityPlan plan;
        public HulkCity city;
        public ShipsLaid ships;
        public TownWalk fromTheLanding, fromTheBeach;

        public Vector3 On(HulkWay w, float along)
        {
            var p = city.place.World(HulkLanding.Along(w.line, along, out _));
            return new Vector3(p.x, HulkLandingWorks.Level(w, along), p.y);
        }
    }

    static readonly Lazy<Laid> laid = new(() =>
    {
        LandFirst.By = ShipCityFirstTests.Cities(true);
        var (shape, sites, _, _) = ShipCityFirstTests.Settled(1);
        var plan = sites.city;
        var l = new Laid { shape = shape, plan = plan, ships = new ShipsLaid(LandFirst.By.Ships(plan), false), city = new HulkCity(HulkRecipe.Kept("hulks"), plan.ships) };
        LandFirst.By = null;
        var drawn = l.ships.bodies.Select((b, k) => (source: k, triangles: b.solidTriangles.Select(i => b.body.at + b.body.turn * b.solid[i]).ToList())).ToList();
        var all = l.city.Plan.ways.SelectMany(w => w.line).Select(l.city.place.World).ToList();
        Vector2 lo = new(all.Min(p => p.x) - 45f, all.Min(p => p.y) - 45f), hi = new(all.Max(p => p.x) + 45f, all.Max(p => p.y) + 45f);
        TownWalk From(Vector3 at)
        {
            var walk = new TownWalk(drawn, new[] { (lo, hi) }, (x, z) => shape.Height(new Vector2(x, z)), 0f);
            Assert.IsTrue(walk.SetDown(at, 0.6f, 0.4f), $"somebody stands at {at}");
            walk.Walk();
            return walk;
        }
        var finger = l.city.Plan.Way(HulkLanding.FingerName);
        var ashore = l.city.Plan.Way(HulkShoreWalk.Name);
        l.fromTheLanding = From(l.On(finger, 24f));
        if (ashore != null)
        {
            Vector2 end = l.city.place.World(ashore.line[^1]), on = end + (end - l.city.place.World(ashore.line[^2])).normalized * 5f;
            l.fromTheBeach = From(new Vector3(on.x, shape.Height(on), on.y));
        }
        return l;
    });

    static IEnumerable<(string what, Vector3 at, float within, float up)> Places(Laid l)
    {
        foreach (var w in l.city.Plan.ways.Where(w => w.kind != HulkWayKind.Door))
        {
            float length = HulkLanding.LengthOf(w.line);
            for (float s = l.city.pack.yards.Any(y => y.way == w && y.kind == HulkYardKind.Play) ? 3f : Mathf.Min(1f, length * 0.5f); s < length; s += 3f) yield return ($"{w.name} at {s:0} m", l.On(w, s), Mathf.Max(0.6f, w.clear), 0.55f);
        }
        foreach (var b in l.ships.bodies.Where(b => b.body.plot != null))
        {
            var q = b.body.parts[0];
            Vector3 World(float x, float y, float z) => b.body.at + b.body.turn * (q.corner + q.turn * new Vector3(q.mirrored ? q.recipe.frontage - x : x, y, z));
            foreach (var d in q.recipe.doors.Take(1)) yield return ($"before the door of {b.body.name}", World(d.at.x, d.at.y, d.at.z - 0.5f), 0.7f, 0.5f);
            foreach (var r in q.recipe.rooms.Where(r => r.walled && r.lo.y < 0.6f).Take(1)) yield return ($"inside {b.body.name}", World((r.lo.x + r.hi.x) * 0.5f, r.lo.y, (r.lo.z + r.hi.z) * 0.5f), 1.6f, 0.5f);
        }
    }

    static void Reached(TownWalk walk)
    {
        var missed = Places(laid.Value).Where(p => !walk.Been(p.at, p.within, p.up)).Select(p => $"{p.what} ({p.at.x:0.0}, {p.at.y:0.0}, {p.at.z:0.0}): {walk.Stopped(p.at)}").ToList();
        TestContext.Out.WriteLine($"{Places(laid.Value).Count()} places, {missed.Count} missed; {walk.Area:0} m2 walked");
        Assert.IsEmpty(string.Join("\n", missed));
    }

    [Test]
    public void FromTheLandingToEveryDoorAndRoomAndAlongEveryWay() => Reached(laid.Value.fromTheLanding);

    [Test]
    public void FromTheBeachToEveryDoorAndRoomAndAlongEveryWay() => Reached(laid.Value.fromTheBeach);

    [Test]
    public void OneComesUpOnDeckThroughTheHouses()
    {
        var l = laid.Value;
        var shut = new List<string>();
        var spanned = l.city.Plan.spans.SelectMany(s => new[] { s.from.hull, s.to.hull }).ToHashSet();
        int up = 0, over = 0;
        foreach (var b in l.ships.bodies.Where(b => b.body.plot != null && b.body.parts[0].recipe.ladders.Count > 0))
        {
            var q = b.body.parts[0];
            var (foot, head, _) = q.recipe.ladders[0];
            var way = new Vector3(head.x - foot.x, 0f, head.z - foot.z).normalized;
            Vector3 World(Vector3 p) => b.body.at + b.body.turn * (q.corner + q.turn * new Vector3(q.mirrored ? q.recipe.frontage - p.x : p.x, p.y, p.z));
            if (l.fromTheLanding.Been(World(head + way * 0.4f), 0.5f, 0.4f))
            {
                up++;
                if (spanned.Contains(b.body.plot.use)) over++;
            }
            else shut.Add($"{b.body.name}: {l.fromTheLanding.Stopped(World(head + way * 0.4f))}");
        }
        TestContext.Out?.WriteLine($"{up} ships' decks come up on through the house, {over} of them on the ways over the decks");
        Assert.IsEmpty(shut);
        Assert.GreaterOrEqual(over, 6);
    }

    static List<Vector2> OutOfTheWater(Laid l)
    {
        const float reaches = 0.55f, high = 1.9f, swims = 0.3f;
        var outs = new List<Vector2>();
        var p = l.city.Plan;
        foreach (var w in p.ways.Where(w => w.Afloat))
            for (float s = 0.5f; s < HulkLanding.LengthOf(w.line); s += 1f)
            {
                var on = HulkLanding.Along(w.line, s, out var way);
                foreach (float hand in new[] { -1f, 1f })
                {
                    var side = new Vector2(way.y, -way.x) * hand;
                    Vector2 swum = on + side * (w.half + swims), stood = l.city.place.World(on + side * (w.half + swims - reaches));
                    if (p.OffDeck(swum) < swims - 0.05f || p.OffHulls(swum) < swims) continue;
                    if (l.fromTheLanding.Near(new Vector3(stood.x, HulkLandingWorks.Level(w, s), stood.y), 0.06f, 0.3f, 0.3f).Any(q => q.reached && q.at.y <= high)) outs.Add(l.city.place.World(swum));
                }
            }
        return outs;
    }

    [Test]
    public void WhoeverFallsInGetsOutNearBy()
    {
        var l = laid.Value;
        var outs = OutOfTheWater(l);
        var far = new List<(float away, Vector2 at)>();
        foreach (var w in l.city.Plan.ways.Where(w => w.Afloat))
            for (float s = 1f; s < HulkLanding.LengthOf(w.line); s += 2f)
            {
                var on = HulkLanding.Along(w.line, s, out var way);
                foreach (float hand in new[] { -1f, 1f })
                {
                    var local = on + new Vector2(way.y, -way.x) * (hand * (w.half + 0.7f));
                    if (l.city.Plan.OffDeck(local) < 0.2f || l.city.Plan.OffHulls(local) < 0.2f || l.city.pack.dock is { } dock && dock.OffPlot(local) < 0.2f) continue;
                    var at = l.city.place.World(local);
                    if (l.shape.Height(at) > -1f) continue;
                    far.Add((outs.Min(o => (o - at).magnitude), at));
                }
            }
        TestContext.Out.WriteLine($"{outs.Count} places to get out, asked at {far.Count} places in the water: {far.Average(f => f.away):0.0} m on average, {far.Max(f => f.away):0.0} at most");
        Assert.Less(far.Max(f => f.away), 15f, $"at {far.OrderByDescending(f => f.away).First().at}");
    }
}

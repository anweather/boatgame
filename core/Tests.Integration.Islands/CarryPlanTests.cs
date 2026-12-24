// Where the village's twenty-four sit in the ship that carries them (CarryPlan), held against her own plan and her own look: nobody in what lies on her decks, at a handle, a ladder's foot, a pin rail, a door or on a stair, nor in each other; a way left past them on every deck by the player's own walking; every place reached from the gangway and from every other (DeckWays); and what they weigh in her.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CarryPlanTests
{
    static readonly DeckHours[] all = { DeckHours.Day, DeckHours.Night, DeckHours.Below };

    static readonly HashSet<string> onSomething = new() { "Neth", "Zer", "Famer", "Riramu", "Sano", "Tarith", "Sugon" };

    static string Name(int who) => CarryPlan.Guest(who) ? $"singer {who - CarryPlan.People}" : typeof(HomeCast).GetFields().First(f => f.IsLiteral && f.Name != "Count" && (int)f.GetRawConstantValue() == who).Name;

    static readonly Lazy<Dictionary<(ShipPlan.Deck, int, int), float>> lies = new(() =>
    {
        var on = new Dictionary<(ShipPlan.Deck, int, int), float>();
        var decks = new[] { ShipPlan.LowerDeck, ShipPlan.MainDeck, ShipPlan.ForeDeck, ShipPlan.WheelDeck };
        foreach (var p in ShipMade.Pieces(new ShipDress { age = ShipAge.LastNight, played = true, sailsSet = false, oarsDrawn = false }))
        {
            if (p.sail || p.turns || p.flies) continue;
            foreach (var k in KitMesh.Of(p.recipe).skins)
                for (int i = 0; i < k.triangles.Count; i += 3)
                {
                    Vector3 a = k.vertices[k.triangles[i]], b = k.vertices[k.triangles[i + 1]], c = k.vertices[k.triangles[i + 2]];
                    foreach (float y in decks)
                    {
                        if (Mathf.Max(a.y, b.y, c.y) < y + 0.12f || Mathf.Min(a.y, b.y, c.y) > y + 0.9f) continue;
                        int n = Mathf.CeilToInt(Mathf.Max((a - b).magnitude, (b - c).magnitude, (a - c).magnitude) / 0.08f) + 1;
                        for (int u = 0; u <= n; u++)
                            for (int v = 0; v <= n - u; v++)
                            {
                                var q = a + (b - a) * (u / (float)n) + (c - a) * (v / (float)n);
                                if (q.y < y + 0.12f || q.y > y + 0.9f) continue;
                                on[(DeckWays.DeckAt(y), Mathf.FloorToInt(q.x * 10f), Mathf.FloorToInt(q.z * 10f))] = q.y - y;
                            }
                    }
                }
        }
        return on;
    });

    static IEnumerable<Vector3> Body(DeckSeat s)
    {
        yield return s.at;
        if (!s.Lies) yield break;
        var head = Quaternion.Euler(0f, s.turn, 0f) * Vector3.forward;
        yield return s.at + head * 0.3f;
        yield return s.at + head * 0.55f;
    }

    static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

    [Test]
    public void EverybodyHasAPlaceByDayByNightAndBelow()
    {
        Assert.AreEqual(8, CarryPlan.Households.Length);
        Assert.AreEqual(24, CarryPlan.Households.Sum(h => h.Length));
        var faults = new List<string>();
        foreach (var g in all)
            for (int i = 0; i < CarryPlan.Everybody; i++)
            {
                var s = CarryPlan.SeatOf(i, g);
                Assert.IsNotNull(s.acts, $"{Name(i)} {g}");
                foreach (string a in s.acts) Assert.IsNotNull(VillageLife.ActFor(a, s.posture), $"{Name(i)} {g}: {a}, {s.posture}");
                foreach (var p in Body(s))
                {
                    if (!ShipWalk.SurfaceAt(p, out float y) || Mathf.Abs(y - p.y) > 0.11f) faults.Add($"{Name(i)} {g}: no deck at {p}");
                    var deck = DeckWays.DeckAt(p.y);
                    if (onSomething.Contains(Name(i)) && s.seat > 0f) continue;
                    for (float x = p.x - 0.14f; x <= p.x + 0.141f; x += 0.1f)
                        for (float z = p.z - 0.14f; z <= p.z + 0.141f; z += 0.1f)
                            if (new Vector2(x - p.x, z - p.z).magnitude < 0.17f && lies.Value.TryGetValue((deck, Mathf.FloorToInt(x * 10f), Mathf.FloorToInt(z * 10f)), out float high)) faults.Add($"{Name(i)} {g}: sits in something {high:0.00} m high at ({x:0.0}, {z:0.0})");
                }
            }
        Assert.IsEmpty(faults.Distinct(), string.Join("\n", faults.Distinct()));
    }

    static IEnumerable<(string what, Vector3 at, float clear)> Kept()
    {
        yield return ("the wheel", ShipPlan.Helm, 0.75f);
        yield return ("the navigator's place", ShipPlan.Navigator, 0.6f);
        foreach (var l in ShipPlan.Ladders) yield return ("a ladder's foot", l.stand, 0.5f);
        foreach (var s in ShipPlan.Stairs)
        {
            yield return (s.name + "'s foot", s.Below, 0.55f);
            yield return (s.name + "'s head", s.Above, 0.55f);
        }
        foreach (var d in ShipPlan.Doors)
        {
            yield return (d.name, d.Side(d.one), 0.6f);
            yield return (d.name, d.Side(d.other), 0.6f);
        }
        foreach (var m in ShipPlan.Masts) yield return ($"the {m.name}'s halyard", new Vector3(0f, ShipPlan.MainDeck, m.z - 1f), 0.6f);
        foreach (float side in new[] { -1f, 1f }) yield return ("the gangway's port", new Vector3(side * 2.6f, ShipPlan.MainDeck, ShipPlan.GangwayPort), 0.7f);
        yield return ("the windlass", new Vector3(-0.95f, ShipPlan.ForeDeck, 10.05f), 0.6f);
        yield return ("the gun", new Vector3(0f, ShipPlan.ForeDeck, 10.8f), 0.55f);
        foreach (var p in ShipPlan.RowingPlaces) yield return ("a rowing place", p, 0.75f);
    }

    [Test]
    public void NobodyIsInAHandsWayOrInAnother()
    {
        var faults = new List<string>();
        foreach (var g in all)
            for (int i = 0; i < CarryPlan.Everybody; i++)
            {
                var s = CarryPlan.SeatOf(i, g);
                foreach (var p in Body(s))
                    foreach (var (what, at, clear) in Kept())
                        if (Mathf.Abs(at.y - p.y) < 1f && Flat(at, p) < clear) faults.Add($"{Name(i)} {g}: {Flat(at, p):0.00} m from {what}");
                for (int k = 0; k < i; k++)
                {
                    var o = CarryPlan.SeatOf(k, g);
                    if (Mathf.Abs(o.at.y - s.at.y) < 0.5f && Flat(o.at, s.at) < (s.Lies && o.Lies ? 0.33f : 0.45f)) faults.Add($"{Name(i)} and {Name(k)} {g}: {Flat(o.at, s.at):0.00} m apart");
                }
            }
        Assert.IsEmpty(faults, string.Join("\n", faults));
    }

    static List<Vector3> Bodies(DeckHours g) => Enumerable.Range(0, CarryPlan.Everybody).SelectMany(i => Body(CarryPlan.SeatOf(i, g))).ToList();

    [Test]
    public void APlayerWalksTheLengthOfEveryDeckPastThem()
    {
        var ends = new[]
        {
            ("the main deck", new Vector3(0f, ShipPlan.MainDeck, -8f), new Vector3(0f, ShipPlan.MainDeck, 7.9f)), ("the lower deck", new Vector3(0f, ShipPlan.LowerDeck, -4.1f), new Vector3(1.2f, ShipPlan.LowerDeck, 6.6f)),
            ("the wheel deck", new Vector3(1.85f, ShipPlan.WheelDeck, -8.8f), ShipPlan.Helm), ("the fore deck", new Vector3(1.85f, ShipPlan.ForeDeck, 8.8f), new Vector3(0.5f, ShipPlan.ForeDeck, 11.3f)), ("the gangway to the wheel", new Vector3(-2.5f, ShipPlan.MainDeck, 2.5f), ShipPlan.Helm),
        };
        foreach (var g in all)
        {
            var bodies = Bodies(g);
            var ways = new DeckWays(bodies);
            foreach (var (what, from, to) in ends)
            {
                var way = ways.Way(from, to);
                Assert.IsNotNull(way, $"{g}: {what}");
                float least = float.PositiveInfinity, length = DeckWays.Length(way);
                Vector3 where = default;
                for (float m = 0f; m <= length; m += 0.05f)
                {
                    var p = DeckWays.Along(way, m, out _);
                    foreach (var b in bodies)
                        if (Mathf.Abs(b.y - p.y) < 0.6f && Flat(b, p) < least) (least, where) = (Flat(b, p), p);
                }
                TestContext.Out?.WriteLine($"{g}, {what}: {length:0.0} m, nearest anybody {least:0.00} m at {where}");
                Assert.GreaterOrEqual(least, 0.42f, $"{g}: {what} at {where}");
            }
        }
    }

    [Test]
    public void EveryPlaceIsWalkedToFromTheGangwayAndFromTheOthers()
    {
        float longest = 0f;
        var ways = new DeckWays(Bodies(DeckHours.Day));
        foreach (float side in new[] { -1f, 1f })
            for (int i = 0; i < CarryPlan.Everybody; i++)
            {
                var way = ways.Way(new Vector3(side * 2.55f, ShipPlan.MainDeck, ShipPlan.GangwayPort), CarryPlan.SeatOf(i, DeckHours.Day).at);
                Assert.IsNotNull(way, $"{Name(i)} from the gangway");
                longest = Mathf.Max(longest, DeckWays.Length(way));
            }
        for (int i = 0; i < CarryPlan.Everybody; i++)
        {
            Assert.IsNotNull(ways.Way(CarryPlan.SeatOf(i, DeckHours.Day).at, CarryPlan.SeatOf(i, DeckHours.Night).at), $"{Name(i)} to bed");
            Assert.IsNotNull(ways.Way(CarryPlan.SeatOf(i, DeckHours.Day).at, CarryPlan.SeatOf(i, DeckHours.Below).at), $"{Name(i)} below by day");
            Assert.IsNotNull(ways.Way(CarryPlan.SeatOf(i, DeckHours.Night).at, CarryPlan.SeatOf(i, DeckHours.Below).at), $"{Name(i)} below by night");
        }
        TestContext.Out?.WriteLine($"the longest way from the gangway {longest:0.0} m");
        Assert.Less(longest, 32f);
    }

    [Test]
    public void TheyAndTheirThingsLieLowAndLevelInHer()
    {
        foreach (var g in all)
        {
            var (mass, middle) = CarryPlan.Sum(_ => true, g);
            float lower = mass / (ShipPlan.Water * 28f * 7f * 0.75f);
            TestContext.Out?.WriteLine($"{g}: {mass:0} kg at {middle}; she lies about {lower * 100f:0.0} cm deeper");
            Assert.That(mass, Is.InRange(1200f, 1700f));
            Assert.Less(Mathf.Abs(middle.x), 0.35f, $"{g}: she would list");
            Assert.Less(Mathf.Abs(middle.z), 2.5f, $"{g}: down by an end");
        }
    }
}

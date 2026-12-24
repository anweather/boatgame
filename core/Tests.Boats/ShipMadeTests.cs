using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The ship made as a home (ShipMade): her plan and the numbers she sails by as they were before her (their one sum kept here), every dress of her within the triangles allowed outside and in, no look of hers missing, her five pieces on the slip each more than the last, a keepsake only from a city she has called at, a berth for each of the crew, and nothing of hers standing where feet go, where hands climb or where her yards swing.
public class ShipMadeTests
{
    static readonly ShipAge[] Ages = { ShipAge.New, ShipAge.LivedIn, ShipAge.LastNight };

    static int Sum(IEnumerable<ShipMadePiece> pieces, bool within) => pieces.Sum(p => p.Triangles(within));

    static string PlanSaid()
    {
        var said = new List<string>();
        void N(string what, params float[] v) => said.Add(what + " " + string.Join(" ", v.Select(x => Mathf.RoundToInt(x * 1000f))));
        void V(string what, Vector3 v) => N(what, v.x, v.y, v.z);
        var d = BoatDesign.Ship;
        N("design", d.length, d.beam, d.depth, d.mass, d.centreOfMassHeight, d.sailArea, d.sailHeight, d.mastForward, d.mastSpread, d.rudderArea, d.keelDepth, d.waterline, d.placePower * 0.001f, d.bladeArea, d.windage);
        N("levels", ShipPlan.MainDeck, ShipPlan.LowerDeck, ShipPlan.ForeDeck, ShipPlan.WheelDeck, ShipPlan.Waterline, ShipPlan.NestFloor);
        V("wheel", ShipPlan.WheelGrip(0f));
        V("helm", ShipPlan.Helm);
        V("peg", ShipPlan.Peg);
        V("chart", ShipPlan.ChartTable);
        N("gangway", ShipPlan.GangwayPort, ShipPlan.GangwayPortHalf);
        N("hatch", ShipPlan.HatchAft, ShipPlan.HatchFore, ShipPlan.HatchHalf);
        N("cleat", d.AnchorPostForward);
        foreach (var p in ShipPlan.OarPorts()) V("port", p);
        foreach (var p in ShipPlan.RowingPlaces) V("place", p);
        foreach (var l in ShipPlan.Ladders)
        {
            V("ladder", l.foot);
            V("head", l.head);
            V("stand", l.stand);
        }
        foreach (var s in ShipPlan.Stairs)
        {
            V("stair", s.foot);
            V("to", s.head);
        }
        foreach (var o in ShipPlan.Doors) N("door", o.x, o.z, o.width, o.high);
        foreach (var o in ShipPlan.SternWindows.Concat(ShipPlan.Portholes)) V("light", o.middle);
        foreach (var b in ShipPlan.Beds) N("bed", b.xMin, b.zMin, b.xMax, b.zMax);
        foreach (var m in ShipPlan.Masts)
        {
            N("mast", m.z, m.diameter, m.truck, m.bracedShort, m.shrouds);
            foreach (var (high, length) in m.yards) N("yard", high, length);
        }
        foreach (var w in ShipParts.Walls) N("wall", w.a.x, w.a.y, w.b.x, w.b.y, w.bottom, w.top);
        foreach (var o in ShipParts.Openings) V("opening", o.middle);
        return string.Join("\n", said);
    }

    static uint SumOf(string text)
    {
        uint sum = 2166136261;
        foreach (char c in text) sum = unchecked((sum ^ c) * 16777619u);
        return sum;
    }

    const uint PlanBefore = 2702186336u;

    [Test]
    public void HerPlanHerHandlesAndTheNumbersSheSailsByAreAsTheyWere()
    {
        string before = PlanSaid();
        foreach (var a in Ages) ShipMade.Pieces(new ShipDress { age = a });
        Assert.AreEqual(before, PlanSaid(), "drawing her moved her plan");
        Assert.AreEqual(PlanBefore, SumOf(before), "her plan, her handles or her sailing numbers are not those of before she was made a home:\n" + before);
    }

    [Test]
    public void EveryDressOfHerIsWithinItsTriangles()
    {
        foreach (var a in Ages)
            foreach (bool set in new[] { true, false })
            {
                var pieces = ShipMade.Pieces(new ShipDress { age = a, sailsSet = set, hammocksSlung = !set });
                int outside = Sum(pieces, false), inside = Sum(pieces, true);
                TestContext.Out?.WriteLine($"{a}, sails {(set ? "set" : "furled")}: {outside} outside, {inside} inside");
                Assert.Less(outside, ShipMade.OutsideMost, $"{a} from outside");
                Assert.Less(inside, ShipMade.InsideMost, $"{a} inside");
            }
    }

    [Test]
    public void EveryLookOfHersIsKnownAndEveryNumberSound()
    {
        foreach (var p in ShipMade.Pieces(new ShipDress { age = ShipAge.LastNight }))
        {
            foreach (var g in p.recipe.grown)
            {
                Assert.IsTrue(CityLooks.Known(g.look), g.look + " is no look of the kit's");
                Assert.LessOrEqual(g.uvs.Count, g.vertices.Count);
                foreach (var v in g.vertices) Assert.IsTrue(v.sqrMagnitude < 1600f, $"{p.name}, {g.look}: a corner at {v}");
                foreach (var n in g.normals) Assert.IsTrue(n.sqrMagnitude < 1.1f, $"{p.name}, {g.look}: a facing of {n}");
            }
            foreach (var g in p.recipe.glows) Assert.IsTrue(CityLooks.Known(g.look), g.look);
        }
    }

    [Test]
    public void OnTheSlipEachOfHerFivePiecesAddsToTheLast()
    {
        var stages = (ShipStage[])Enum.GetValues(typeof(ShipStage));
        Assert.AreEqual(5, stages.Length);
        int last = 0;
        foreach (var s in stages)
        {
            var pieces = ShipMade.Pieces(new ShipDress { age = ShipAge.New, stage = s });
            int n = Sum(pieces, false);
            Assert.Greater(n, last, $"{s} is no more than the piece before it");
            last = n;
            Assert.AreEqual(s >= ShipStage.SailsAndName, pieces.Exists(p => p.sail), $"{s}: her sails");
            Assert.AreEqual(s >= ShipStage.DeckAndMasts, pieces.Exists(p => p.name == "mast 0"), $"{s}: her masts");
        }
    }

    [Test]
    public void AKeepsakeHangsOnlyFromACitySheHasCalledAt()
    {
        CollectionAssert.AreEquivalent(new[] { "bells", "fireglass", "saltlamp", "ribs", "scale", "floats", "grownlamp", "bird", "knot" }, ShipMade.Keepsakes.Select(k => k.gift));
        int Of(ShipDress d) => ShipMade.Pieces(d).Sum(p => p.Triangles(true) + p.Triangles(false));
        int bare = Of(new ShipDress { keepsakes = new string[0] });
        foreach (var k in ShipMade.Keepsakes)
        {
            Assert.IsTrue(new ShipDress().Has(k.gift));
            Assert.IsFalse(new ShipDress { age = ShipAge.New }.Has(k.gift), "a new ship has been nowhere");
            Assert.Greater(Of(new ShipDress { keepsakes = new[] { k.gift } }), bare, $"nothing hangs from {k.gift}");
        }
    }

    [Test]
    public void EachBerthIsOnePersons()
    {
        Assert.AreEqual(4, ShipMade.Berths.Length);
        Assert.AreEqual(4, ShipMade.Berths.Select(b => (b.bed, b.high)).Distinct().Count(), "two in one berth");
        Assert.AreEqual(4, ShipMade.Berths.Select(b => b.who).Distinct().Count());
        Assert.AreEqual(4, ShipMade.Berths.Select(b => b.blanket).Distinct().Count());
    }

    static IEnumerable<Vector3> Points(KitRecipe r, float every = 0.12f)
    {
        foreach (var g in r.grown)
            for (int t = 0; t < g.triangles.Count; t += 3)
            {
                Vector3 a = g.vertices[g.triangles[t]], b = g.vertices[g.triangles[t + 1]], c = g.vertices[g.triangles[t + 2]];
                int n = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max((b - a).magnitude, Mathf.Max((c - a).magnitude, (c - b).magnitude)) / every), 1, 60);
                for (int i = 0; i <= n; i++)
                    for (int j = 0; j <= n - i; j++) yield return a + (b - a) * (i / (float)n) + (c - a) * (j / (float)n);
            }
    }

    static List<(string what, Vector3 a, Vector3 b)> Ways()
    {
        const float m = ShipPlan.MainDeck, l = ShipPlan.LowerDeck, w = ShipPlan.WheelDeck, f = ShipPlan.ForeDeck;
        var ways = new List<(string, Vector3, Vector3)>
        {
            ("the wheel", ShipPlan.Helm, ShipPlan.Helm),
            ("aft of the wheel to the stair", ShipPlan.Helm + Vector3.back * 0.25f, new Vector3(1.5f, w, -11.4f)),
            ("the navigator's place", ShipPlan.Navigator, ShipPlan.Navigator),
            ("the cabin", new Vector3(0f, m, 8.7f), new Vector3(0f, m, 10.9f)),
            ("the cabin's door", new Vector3(0f, m, 7.7f), new Vector3(0f, m, 8.8f)),
            ("the stern room's door", new Vector3(0f, m, -7.9f), new Vector3(0f, m, -9.4f)),
            ("the fore deck", new Vector3(1.85f, f, 8.9f), new Vector3(0f, f, 11.1f)),
        };
        foreach (float s in new[] { -1f, 1f })
        {
            ways.Add(("the main deck along the hatch", new Vector3(s * 1.25f, m, -4.6f), new Vector3(s * 1.25f, m, 1.2f)));
            ways.Add(("the lower deck past the oars", new Vector3(s * 1.15f, l, -6.6f), new Vector3(s * 1.15f, l, 1.2f)));
            ways.Add(("the gangway's port", new Vector3(s * 2.6f, m, ShipPlan.GangwayPort), new Vector3(s * 1.6f, m, ShipPlan.GangwayPort)));
        }
        foreach (var s in ShipPlan.Stairs) ways.Add((s.name, s.Below, s.Below));
        foreach (var o in ShipPlan.Ladders) ways.Add(($"the foot of the {o.mast.name}'s ladder", o.stand, o.stand));
        return ways;
    }

    [Test]
    public void NothingOfHersStandsWhereFeetGo()
    {
        const float body = 0.2f, low = 0.2f, high = 1.6f;
        var ways = Ways();
        var met = new Dictionary<string, string>();
        foreach (var a in Ages)
            foreach (var p in ShipMade.Pieces(new ShipDress { age = a, sailsSet = false, oarsDrawn = false }))
            {
                if (p.turns) continue;
                foreach (var at in Points(p.recipe))
                    foreach (var (what, from, to) in ways)
                    {
                        float up = at.y - from.y;
                        if (up < low || up > high) continue;
                        Vector2 q = new(at.x - from.x, at.z - from.z), way = new(to.x - from.x, to.z - from.z);
                        float t = way.sqrMagnitude < 1e-6f ? 0f : Mathf.Clamp01(Vector2.Dot(q, way) / way.sqrMagnitude);
                        if ((q - way * t).magnitude < body) met[$"{a}: {what}"] = $"{p.name} at {at.x:0.00}, {at.y:0.00}, {at.z:0.00}";
                    }
            }
        Assert.IsEmpty(met, string.Join("\n", met.Select(k => k.Key + ": " + k.Value)));
    }

    [Test]
    public void NothingHungOnHerIsMetByAYardOrASailAsTheySwing()
    {
        var hung = new HashSet<(int, int, int)>();
        (int, int, int) Cell(Vector3 p) => (Mathf.FloorToInt(p.x / 0.1f), Mathf.FloorToInt(p.y / 0.1f), Mathf.FloorToInt(p.z / 0.1f));
        foreach (var a in Ages)
        {
            var w = new ShipWright("what hangs on her decks");
            ShipMadeThings.OnDeck(w, new ShipDress { age = a });
            foreach (var p in Points(w.r, 0.08f)) hung.Add(Cell(p));
        }
        foreach (var p in ShipMade.Pieces(new ShipDress()))
        {
            if (!p.turns) continue;
            var points = Points(p.recipe, 0.09f).ToList();
            var mast = ShipPlan.Masts[p.mast];
            float most = 90f - mast.bracedShort;
            for (float turn = -most; turn <= most + 0.1f; turn += most / 6f)
            {
                var q = Quaternion.Euler(0f, turn, 0f);
                var foot = new Vector3(0f, 0f, mast.z);
                foreach (var at in points)
                {
                    var c = foot + q * (at - foot);
                    Assert.IsFalse(hung.Contains(Cell(c)), $"{p.name} braced {turn:0} meets a thing hung at {c}");
                }
            }
        }
    }

    [Test]
    public void EveryPointOfHerIsANumber()
    {
        foreach (var a in Ages)
            foreach (var p in ShipMade.Pieces(new ShipDress { age = a }))
                foreach (var g in p.recipe.grown) Assert.IsTrue(g.vertices.Concat(g.normals).All(v => float.IsFinite(v.x + v.y + v.z)), $"{a}: {p.recipe.type}, its {g.look}");
    }
}

// The castle island (#1823) as a visitor finds it: as large as was asked, every place reached by two ways, every way walked by a body of the game's own size with nothing in its line, bridges and ways level where they meet, every storey of the keep climbed, a raft under sail through the sea gate at high water and feet to it at low; and the land's own reasons: fields on the contour, water in at their top, pines behind the beach, wild cherries where it is sunny.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CastleIsleTests
{
    static CastleIsle isle;
    static CastleWalker walker;

    [OneTimeSetUp]
    public void Raised()
    {
        isle = new CastleIsle();
        walker = new CastleWalker(isle.land.feet, CastleIsle.Told(isle.Solids()));
    }

    static string Walks(IEnumerable<Vector3> through, float reach = 0.45f)
    {
        var all = through.ToList();
        walker.Put(all[0].x, all[0].y + 0.1f, all[0].z);
        for (int k = 0; k < 20; k++) walker.Step(0f, 0f, 0.05f);
        for (int k = 1; k < all.Count; k++)
        {
            float best = float.MaxValue;
            int slow = 0;
            while (true)
            {
                float x = all[k].x - walker.x, z = all[k].z - walker.z, d = Mathf.Sqrt(x * x + z * z);
                if (d < reach) break;
                if (d < best - 0.01f) (best, slow) = (d, 0);
                else if (++slow > 45) return $"[{walker.Ground(walker.x, walker.z):0.0} then {walker.Ground(walker.x + x / d * 0.5f, walker.z + z / d * 0.5f):0.0} and {walker.Under(walker.x + x / d * 0.1f, walker.z + z / d * 0.1f, walker.y):0.0}] stuck at {walker.x:0.0}, {walker.y:0.0}, {walker.z:0.0} on the way to {all[k]} ({k} of {all.Count}), stopped by {walker.stopped}{Who(walker.stopped)}";
                walker.Step(x / d * 2f, z / d * 2f, 1f / 30f);
            }
        }
        return null;
    }

    static string Who(int solid)
    {
        if (solid < 0) return "";
        foreach (var (name, shape) in isle.built)
        {
            if (solid < shape.solids.Count) return $" of {name} at {shape.solids[solid].x:0.0}, {shape.solids[solid].z:0.0} from {shape.solids[solid].low:0.0} to {shape.solids[solid].high:0.0}";
            solid -= shape.solids.Count;
        }
        return "";
    }

    static float In(CastleIslePlan.Plot p) => CastleHouses.Shop(p.seed) ? p.halfX * 0.5f : -p.halfX * 0.42f;

    static IEnumerable<Vector3> Line(CastleIsleWay w, bool back, float aside = 0f)
    {
        for (int i = 0; i < w.at.Length; i += 2)
        {
            int k = back ? w.at.Length - 1 - i : i;
            var p = w.Beside(k, aside);
            yield return new Vector3(p.x, w.high[k], p.y);
        }
    }

    [Test]
    public void ItIsAsLargeAsWasAsked()
    {
        int w = CastleIsleRaised.Wide;
        var land = Enumerable.Range(0, w * w).Where(c => isle.land.high[c] > 0.2f).ToArray();
        int wide = land.Max(c => c % w) - land.Min(c => c % w), deep = land.Max(c => c / w) - land.Min(c => c / w);
        Assert.That(wide, Is.InRange(600, 900));
        Assert.That(deep, Is.InRange(600, 900));
        Assert.That(isle.land.high.Max(), Is.InRange(110f, 170f));
    }

    [Test]
    public void NoWayEndsNowhereAndEveryPlaceHasTwo()
    {
        var plan = isle.land.plan;
        foreach (var w in plan.ways)
        {
            foreach (string end in new[] { w.from, w.to }) Assert.IsTrue(plan.Of(end) != null || plan.Way(end) != null, $"{w.name} ends at {end}");
            foreach (var (p, high) in new[] { (w.at[0], w.high[0]), (w.at[^1], w.high[^1]) })
            {
                bool met = plan.places.Any(q => q.radius > 0f && (q.at - p).magnitude < q.radius + 4f && Mathf.Abs(q.high - high) < 0.3f) || plan.ways.Any(o => o != w && o.Off(p, out float s) < o.half + 0.5f && Mathf.Abs(o.HighAt(s) - high) < 0.4f);
                Assert.IsTrue(met, $"{w.name} ends in the air or in the grass at {p}");
            }
        }
        foreach (var q in plan.places)
        {
            if (q.radius <= 0f) continue;
            int many = plan.ways.Sum(w => (w.from == q.name ? 1 : 0) + (w.to == q.name ? 1 : 0));
            int least = q.name is "the landing" or "the back gate" ? 1 : 2;
            Assert.GreaterOrEqual(many, least, $"{q.name} is a dead end");
        }
    }

    [Test]
    public void EveryWayIsWalkedBothWays()
    {
        var wrong = new List<string>();
        foreach (var w in isle.land.plan.ways)
            foreach (bool back in new[] { false, true })
                if (Walks(Line(w, back)) is { } said) wrong.Add($"{w.name}{(back ? " back" : "")}: {said}");
        Assert.IsEmpty(wrong, string.Join("\n", wrong));
    }

    [Test]
    public void NothingStandsInAWalkingLine()
    {
        var wrong = new List<string>();
        foreach (var w in isle.land.plan.ways)
            for (int k = 0; k < w.at.Length; k++)
                foreach (float s in new[] { -0.55f, 0f, 0.55f })
                {
                    var p = w.Beside(k, s);
                    float under = walker.Under(p.x, p.y, w.high[k] + 0.2f);
                    int by = walker.Stops(p.x, p.y, under);
                    if (by >= 0) wrong.Add($"{w.name} at {k}:{Who(by)}");
                }
        foreach (var t in isle.woods.all)
            if (t.when != CastleIsleWoods.Before && t.tree < CastleIsleTree.Azalea)
                foreach (var w in isle.land.plan.ways)
                    if (w.Off(new Vector2(t.at.x, t.at.z), out float s) < w.half + 0.25f) wrong.Add($"a {t.tree} in {w.name} at {s:0}");
        Assert.IsEmpty(wrong, string.Join("\n", wrong.Take(30)));
    }

    [Test]
    public void WaysAndBridgesLieLevel()
    {
        foreach (var w in isle.land.plan.ways)
            for (int k = 1; k < w.at.Length; k++)
            {
                Assert.LessOrEqual(Mathf.Abs(w.high[k] - w.high[k - 1]) / (w.at[k] - w.at[k - 1]).magnitude, w.steepest * 1.12f, $"{w.name} at {k}");
                float under = walker.Under(w.at[k].x, w.at[k].y, w.high[k] + 0.25f);
                Assert.AreEqual(w.high[k], under, 0.42f, $"{w.name} at {k}, {w.at[k]}");
            }
        foreach (var c in isle.land.waters.crossings)
            foreach (float s in new[] { -2.7f, 2.7f })
            {
                var p = c.at + c.along * s;
                float high = c.way.HighAt(Mathf.Clamp(c.station + s, 0f, c.way.at.Length - 1f));
                Assert.AreEqual(high, walker.Under(p.x, p.y, high + 0.4f), 0.25f, $"the bridge of {c.way.name} at {p}");
            }
    }

    [Test]
    public void ThePondIsCrossedByItsBridgesAndItsStones()
    {
        var mid = CastlePond.At;
        Vector3 At(Vector2 p) => new(p.x, CastlePond.High, p.y);
        Assert.IsNull(Walks(new[] { At(mid + CastleSites.West * 25f), At(mid + CastleSites.West * 19f), At(mid + CastleSites.West * 4f), At(mid + new Vector2(-1.5f, -2.4f)), At(mid + new Vector2(1.5f, -2.4f)), At(mid + CastleSites.East * 4f), At(mid + CastleSites.East * 19f), At(mid + CastleSites.East * 23f) }));
        Assert.IsNull(Walks(new[] { At(mid + CastleSites.North * 4f), At(mid + CastleSites.North * 20f) }));
    }

    [Test]
    public void EveryStoreyOfTheKeepIsClimbedFromTheGate()
    {
        Vector3 C(float x, float y, float z) => new(CastleKeep.Middle.x + x, CastleIslePlan.CourtHigh + y, CastleKeep.Middle.y + z);
        Vector3 K(float x, float y, float z) => C(CastleKeep.KeepAt.x + x, y, CastleKeep.KeepAt.z + z);
        var way = new List<Vector3> { C(-CastleKeep.Court.x - 5f, CastleKeep.GateDown, CastleKeep.GateZ), C(-CastleKeep.Court.x + 1f, CastleKeep.GateDown, CastleKeep.GateZ), C(-CastleKeep.Court.x + 14.6f, 0f, CastleKeep.GateZ), C(-20f, 0f, 0f), K(-21f, 0f, 0f), K(-11f, CastleKeep.Foot, 0f), K(-8f, CastleKeep.Foot, 0f) };
        for (int l = 0; l < 3; l++)
        {
            float e = l % 2 == 0 ? 1f : -1f, z = e * (CastleKeep.Hall + 0.75f), x = -e * (CastleKeep.Hall + 0.7f);
            way.Add(K(l == 0 ? -5f : x, CastleKeep.Floor(l), l == 0 ? 2f : -z));
            way.Add(K(x, CastleKeep.Floor(l), z));
            way.Add(K(-x, CastleKeep.Floor(l + 1), z));
        }
        way.Add(K(CastleKeep.Hall + 0.7f, CastleKeep.Floor(3), 0f));
        way.Add(K(0f, CastleKeep.Floor(3), 0f));
        Assert.IsNull(Walks(way));
        Assert.AreEqual(CastleIslePlan.CourtHigh + CastleKeep.Floor(3), walker.y, 0.1f);
        float a = CastleKeep.HalfA[3] + 0.6f, b = CastleKeep.HalfB[3] + 0.6f, y = CastleKeep.Floor(3);
        Assert.IsNull(Walks(new[] { K(0f, y, 0f), K(0f, y, -b), K(-a, y, -b), K(-a, y, b), K(a, y, b), K(a, y, -b), K(0f, y, -b), K(0f, y, 0f) }));
        way.Reverse();
        Assert.IsNull(Walks(way));
    }

    [Test]
    public void OneGoesOutByTheBackGate()
    {
        Vector3 C(float x, float z) => new(CastleKeep.Middle.x + x, CastleIslePlan.CourtHigh, CastleKeep.Middle.y + z);
        Assert.IsNull(Walks(new[] { C(-20f, 0f), C(-20f, 21f), C(24f, 21f), C(29f, CastleKeep.BackZ), C(36f, CastleKeep.BackZ), C(39f, CastleKeep.BackZ) }));
    }

    [Test]
    public void EveryDoorIsGoneInByAndOutAgain()
    {
        var wrong = new List<string>();
        foreach (var p in isle.land.plan.plots)
        {
            float c = Mathf.Cos(p.degrees * Mathf.Deg2Rad), s = Mathf.Sin(p.degrees * Mathf.Deg2Rad);
            Vector3 At(float x, float z, float up) => new(p.at.x + x * c - z * s, p.high + up, p.at.y + x * s + z * c);
            var line = p.retainer
                ? new[] { At(0f, -p.halfZ - 1f, 0f), At(0f, -p.halfZ + 1.2f, 0f), At(0f, p.halfZ - 9.1f, 0.2f), At(0f, p.halfZ - 8.2f, 0.4f), At(-(p.halfX - 2.6f) * 0.5f, p.halfZ - 8.2f, 0.4f), At(-(p.halfX - 2.6f) * 0.5f, 2.2f, 0.5f) }
                : new[] { At(In(p), -p.halfZ - 1.5f, 0f), At(In(p), -p.halfZ - 0.2f, 0.3f), At(In(p), -p.halfZ + 0.8f, 0.36f), At(In(p), 1.6f, 0.36f) };
            if (Walks(line) is { } said) wrong.Add($"{(p.retainer ? "a lord's man's" : "a village")} house {p.seed}: {said}");
            else if (Walks(line.Reverse()) is { } out_) wrong.Add($"out of house {p.seed}: {out_}");
        }
        Assert.GreaterOrEqual(isle.land.plan.plots.Count(p => p.retainer), 2);
        Assert.GreaterOrEqual(isle.land.plan.plots.Count(p => !p.retainer), 9);
        Assert.IsEmpty(wrong, string.Join("\n", wrong));
    }

    [Test]
    public void ARaftSailsThroughTheSeaGateAndFeetReachItAtLowWater()
    {
        var raft = BoatDesign.Raft;
        float mast = raft.sailHeight + Mathf.Sqrt(raft.sailArea) + 1f;
        Assert.Greater(CastleSites.RaftMast, raft.sailHeight + 1.2f, "the raft at the jetty carries the game's own mast");
        Assert.AreEqual(raft.length, CastleSites.RaftLong, 0.6f);
        Assert.AreEqual(raft.beam, 2f * CastleSites.RaftHalf, 0.4f);
        Assert.Greater(CastleIsleGates.SeaClear, mast + 2f, "the raft's mast under the beam");
        Assert.Greater(2f * (CastleIsleGates.SeaHalf - 0.8f), raft.beam * 1.8f, "the raft between the legs");
        Assert.AreEqual(16f, CastleIsleGates.SeaHigh);
        for (int k = 0; k <= 20; k++)
        {
            var p = Vector2.Lerp(CastleIslePlan.SeaGate, isle.land.plan.Of("the landing").at + new Vector2(-14f, 0f), k / 20f);
            Assert.Greater(isle.land.Height(p), CastleIslePlan.Low - 0.4f, $"too deep to wade at low water at {p}");
        }
        Assert.Less(isle.land.Height(CastleIslePlan.SeaGate), -0.9f, "too shallow for the raft at high water");
    }

    [Test]
    public void TheSeaGateStandsOnTheLineFromTheBayToTheShrine()
    {
        var gate = isle.built.First(b => b.name == "seagate").shape.solids;
        Vector2 one = new(gate[0].x, gate[0].z), two = new(gate[gate.Count / 2].x, gate[gate.Count / 2].z), through = new(-(two - one).normalized.y, (two - one).normalized.x), to = (isle.land.plan.Of("the shrine").at - CastleIslePlan.SeaGate).normalized;
        Assert.Greater(Mathf.Abs(Vector2.Dot(through, to)), 0.999f);
    }

    [Test]
    public void TheFieldsFollowTheGroundAndTheWaterComesInAtTheirTop()
    {
        var f = isle.land.fields;
        var levels = f.water.at.Select(p => Mathf.RoundToInt((p.y - 3f - CastleIsleFields.Wet) / CastleIsleFields.Step)).Distinct().ToArray();
        Assert.GreaterOrEqual(levels.Length, 14, "steps of the terraces");
        foreach (var p in f.water.at) Assert.AreEqual(0f, Mathf.Repeat(p.y - 3f - CastleIsleFields.Wet + 0.01f, CastleIsleFields.Step) - 0.01f, 0.02f, "water lies level");
        float top = isle.land.plan.Way("the channel path").high.Max();
        Assert.Greater(top, f.water.at.Max(p => p.y), "the channel lies over the topmost field");
        Assert.Greater(f.notches.Triangles, 40, "the water steps from field to field");
        Assert.Greater(f.seedlings.Count, 60, "the seedlings' bed");
    }

    [Test]
    public void TheIslandBeforePeopleHasItsOwnReasons()
    {
        var before = isle.woods.all.Where(t => t.when != CastleIsleWoods.After).ToArray();
        var shore = before.Where(t => t.tree < CastleIsleTree.Azalea && t.at.y < 9f && CastleIsleRock.Inland(new Vector2(t.at.x, t.at.z)) < 26f).ToArray();
        Assert.Greater(shore.Count(t => t.tree == CastleIsleTree.BlackPine), shore.Length * 0.8f, "pines behind the beach");
        var cherries = before.Where(t => t.tree == CastleIsleTree.WildCherry).Select(t => CastleIsleWoods.Sunny(isle.land.before, new Vector2(t.at.x, t.at.z))).ToArray();
        Assert.That(cherries.Length, Is.InRange(90, 400));
        Assert.Greater(cherries.Count(s => s > 0f), cherries.Length * 0.6f, "wild cherries where it is sunny");
        Assert.IsFalse(before.Any(t => t.tree is CastleIsleTree.Cherry or CastleIsleTree.CherryTall or CastleIsleTree.CherryBud or CastleIsleTree.Bamboo));
    }

    [Test]
    public void TheGrovesFlowerFromTheFootUp()
    {
        float Mean(CastleIsleTree t) => isle.woods.all.Where(s => s.tree == t).Average(s => s.at.y);
        Assert.Less(Mean(CastleIsleTree.Cherry), Mean(CastleIsleTree.CherryTall));
        Assert.Less(Mean(CastleIsleTree.CherryTall), Mean(CastleIsleTree.CherryBud));
        foreach (var t in new[] { CastleIsleTree.Cherry, CastleIsleTree.CherryTall, CastleIsleTree.CherryBud }) Assert.GreaterOrEqual(isle.woods.all.Count(s => s.tree == t), 15, t.ToString());
    }

    [Test]
    public void TheKoiComeToWhoeverStandsStillAndKeepToTheWater()
    {
        var koi = new CastleKoi();
        float x = -38.8f, z = 3.4f;
        int Near() => Enumerable.Range(0, CastleKoi.Many).Count(k => new Vector2(koi.x[k] - x, koi.z[k] - z).magnitude < 5.5f);
        for (int k = 0; k < 900; k++) koi.Step(x + k * 0.1f % 3f, z, 0f, 1f / 30f);
        int before = Near();
        for (int k = 0; k < 900; k++)
        {
            koi.Step(x, z, k / 30f, 1f / 30f);
            for (int j = 0; j < CastleKoi.Many; j++) Assert.Less(CastlePond.Off(new Vector2(koi.x[j], koi.z[j])), 0f, $"koi {j} on the bank");
        }
        Assert.GreaterOrEqual(Near(), before + 4);
    }

    [Test]
    public void WhatIsBuiltStandsOnTheGround()
    {
        foreach (var (name, shape) in isle.built)
        {
            if (name is "castle" or "castlefine" or "rooms" or "seagate" or "landing" or "rocks" or "bridges" or "spouts" || name.StartsWith("steps") || name.StartsWith("farsteps") || name.Contains("terraces")) continue;
            float over = shape.at.Min(p => p.y - isle.land.Height(new Vector2(p.x, p.z)));
            Assert.Less(over, 0.05f, name);
        }
    }

    [Test]
    public void EveryCornerFacesAsItsNormalSaysAndTheWholeIsLight()
    {
        int all = 0;
        foreach (var (name, shape) in isle.built.Concat(isle.waters))
        {
            if (name.StartsWith("steps")) Assert.Less(shape.Triangles, 14000, name);
            else if (!name.StartsWith("far")) all += shape.Triangles;
            foreach (var n in shape.up) Assert.AreEqual(1f, n.magnitude, 0.01f, name);
        }
        Assert.Less(all, 245000);
    }

    [Test]
    public void EveryStepIsAHandHighWornInTheMiddleAndHasItsEarthBehindIt()
    {
        var steps = isle.steps.all;
        TestContext.Out?.WriteLine($"{steps.Count} steps");
        Assert.Greater(steps.Count, 300);
        foreach (var s in steps)
        {
            float up = Mathf.Sign(s.till - s.station), before = s.way.HighAt(s.station - up * CastleSteps.Before) + CastleSteps.Over;
            Assert.That(s.top - before, Is.InRange(0.08f, 0.24f), $"{s.way.name} at {s.station:0.0}");
            Assert.Greater(s.way.HighAt(s.till), s.way.HighAt(s.station), "it climbs");
            var held = CastleSteps.Held(s).ToArray();
            foreach (var row in held)
                for (int k = 1; k < 4; k++) Assert.Greater(row[k].at.y, s.way.HighAt(s.station + (s.till - s.station) * System.Array.IndexOf(held, row) / 3f) + 0.01f, "the earth lies over the way");
        }
        foreach (var w in isle.land.plan.ways)
            for (float at = 3f; at < w.at.Length - 3f; at += 0.7f) Assert.That(isle.steps.Under(w, at) - w.HighAt(at), Is.InRange(0f, 0.25f), $"{w.name} at {at}");
        var shape = new CastleShape();
        isle.steps.Draw(_ => shape);
        Assert.IsTrue(shape.stuff.TrueForAll(s => s == CastleIsleStuff.Rock));
    }

    static float[] Told(CastleIsleFolk folk) => folk.all.SelectMany(o => new[] { o.line?.Length ?? 1, o.pace, o.at.x, o.at.y, o.at.z, o.facing }.Concat((o.line ?? new[] { o.at }).SelectMany(p => new[] { p.x, p.y, p.z }))).ToArray();

    [Test]
    public void EverybodyStandsOnFirmGroundAndThePlantersInTheirWater()
    {
        var folk = new CastleIsleFolk(isle.land);
        var wrong = new List<string>();
        foreach (var o in folk.all)
            foreach (var p in o.line ?? new[] { o.at })
            {
                float under = walker.Under(p.x, p.z, p.y + 0.35f);
                if (Mathf.Abs(under - p.y) > 0.3f) wrong.Add($"{o.act} at {p.x:0.0}, {p.z:0.0}: feet {p.y:0.00}, floor {under:0.00}");
            }
        Assert.IsEmpty(wrong, string.Join("\n", wrong.Take(20)));
        var rows = folk.all.Where(o => o.act == "planting rice").ToArray();
        Assert.AreEqual(5, rows.Length);
        foreach (var o in rows) Assert.That((o.at.y - CastleIsleFields.From - CastleIsleFields.Wet) / CastleIsleFields.Step, Is.EqualTo(Mathf.Round((o.at.y - CastleIsleFields.From) / CastleIsleFields.Step)).Within(0.2f), "in the mud under the water");
        for (int a = 0; a < rows.Length; a++)
            for (int b = 0; b < a; b++) Assert.Greater((rows[a].at - rows[b].at).magnitude, 1.5f, "room to plant");
    }

    [Test]
    public void WhoeverWalksComesBackAndStopsForAVisitor()
    {
        var folk = new CastleIsleFolk(isle.land);
        var goes = new CastleFolkGoes(Told(folk), folk.all.Count);
        int k = folk.all.FindIndex(o => o.act == "carrying on a yoke");
        var line = folk.all[k].line;
        float first = 1e9f, last = 1e9f, jump = 0f;
        for (int t = 0; t < 20 * 700; t++)
        {
            float x = goes.x[k], z = goes.z[k];
            goes.Step(900f, 900f, 0.05f);
            jump = Mathf.Max(jump, new Vector2(goes.x[k] - x, goes.z[k] - z).magnitude);
            first = Mathf.Min(first, new Vector2(goes.x[k] - line[0].x, goes.z[k] - line[0].z).magnitude);
            last = Mathf.Min(last, new Vector2(goes.x[k] - line[^1].x, goes.z[k] - line[^1].z).magnitude);
        }
        Assert.Less(first, 0.3f);
        Assert.Less(last, 0.3f);
        Assert.Less(jump, 0.1f, "nobody jumps");
        while (goes.going[k] < 1f) goes.Step(900f, 900f, 0.05f);
        for (int t = 0; t < 60; t++) goes.Step(900f, 900f, 0.05f);
        goes.Step(goes.x[k] + 0.9f * Mathf.Sin(goes.way[k]), goes.z[k] + 0.9f * Mathf.Cos(goes.way[k]), 0.05f);
        Assert.AreEqual(0f, goes.going[k], "stops for a visitor in the way");
    }

    [Test]
    public void AHeronFliesUpAndComesHomeAndADeerLiftsItsHead()
    {
        var wild = new CastleWild(new[] { 0f, 1f, 0f, 60f, 1f, 0f }, 2, new[] { 10f, 0f, 0f }, 1);
        wild.Step(200f, 200f, 0.05f);
        Assert.AreEqual(0f, wild.flying[0]);
        float most = 0f, jump = 0f;
        for (int t = 0; t < 40 * 60; t++)
        {
            float x = wild.x[0], y = wild.y[0], z = wild.z[0], eye = t < 40 ? 4f : 300f;
            wild.Step(eye, 0f, 0.025f);
            most = Mathf.Max(most, wild.y[0]);
            jump = Mathf.Max(jump, new Vector3(wild.x[0] - x, wild.y[0] - y, wild.z[0] - z).magnitude);
            if (t == 39) Assert.Greater(wild.lifted[0], 0.8f);
        }
        Assert.Greater(most, 8f);
        Assert.Less(jump, 0.75f, "no jump");
        Assert.AreEqual(0f, wild.flying[0], "down again");
        Assert.Less(new Vector2(wild.x[0], wild.z[0]).magnitude, 0.5f, "where it stood");
        Assert.AreEqual(1f, wild.y[0], 0.1f);
        Assert.AreEqual(0f, wild.flying[1], "the far one never left");
        Assert.Less(wild.lifted[0], 0.05f);
    }
}

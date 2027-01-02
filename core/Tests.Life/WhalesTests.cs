using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The whales met on a crossing (Whales, -whales, #1502), as plain sums: their roads keep to deep water clear of every island and go over the world's seam, whoever looks from wherever finds the same ones, and they pass a place at the same hour each day; a round's breaths clear the water, only the deep dive lifts the tail, higher than a raft's mast, and nothing jumps; turning aside to a boat they pass under it and touch nothing, alike on every machine that heard the same sightings; the water lifts a raft a hand's breadth, by the same numbers as the shader; and how often a crew's first three crossings meet one, a table over 20 seeds.
public class WhalesTests
{
    const float Mast = 3.4f, RaftUnder = 0.35f;
    static readonly double Day = GameDay.Seconds;

    static WhaleRoads Roads(int seed) => new(seed, Day);

    static WhaleGroup AGroup(WhaleRoads roads, WhaleCompany company, int road = 9)
    {
        for (int place = 0; ; place++)
            if (roads.Filled(road, place) && roads.Group(road, place).company == company) return roads.Group(road, place);
    }

    [Test]
    public void AWhaleHarpoonedBeforeAFriendComesIsGoneForThemTooAndTheirOwnSwimsAgain()
    {
        WhalesStruck host = new(), late = new();
        host.Strikes(7, 100.0);
        late.Strikes(9, 50.0);
        Assert.IsTrue(late.Joins(false));
        Assert.IsFalse(late.Has(9), "she was struck in the friend's own world, not in the host's");
        Assert.IsTrue(host.ToTellAgain(10.0));
        foreach (var (group, at) in host.All) late.Strikes(group, at);
        Assert.AreEqual(100.0, late.At(7));
        Assert.IsFalse(host.ToTellAgain(12.0));
        Assert.IsTrue(host.ToTellAgain(15.0), "whoever comes at any hour is told");
        Assert.IsFalse(late.Joins(true), "the host gone, the friend's world stays as it is");
        Assert.IsTrue(late.Has(7));
        late.WentBack(90.0);
        Assert.IsFalse(late.Has(7), "an earlier save opened");
    }

    [Test]
    public void TheRoadsKeepToDeepWater()
    {
        float nearest = float.PositiveInfinity, steepest = 0f;
        var islands = new List<IslandPlan>();
        for (int seed = 1; seed <= 20; seed++)
        {
            var roads = Roads(seed);
            foreach (int road in new[] { 8, 9, 10, 11, 19 + 18, 19 + 19, 19 + 20, 19 + 21, 19 + 22 })
                for (double e = road < 19 ? 18.0 : 6.0; e < (road < 19 ? 24.0 : 12.0); e += 0.05)
                {
                    var at = roads.At(road, e);
                    IslandPlan.NearInWorld(seed, at, 600f, islands);
                    foreach (var isle in islands) nearest = Math.Min(nearest, (isle.centre - at).magnitude - isle.half);
                    steepest = Math.Max(steepest, (roads.At(road, e + 0.01) - at).magnitude / 60f);
                }
        }
        TestContext.Out?.WriteLine($"no road comes within {Math.Min(nearest, 600f):0} m of an island's own waters; the longest way a pace covers {steepest:0.00} times the plain one");
        Assert.Greater(nearest, 60f);
        Assert.Less(steepest, 2.6f);
    }

    [Test]
    public void ARoadGoesOverTheSeamAndEveryoneFindsTheSameWhales()
    {
        var a = Roads(3);
        var b = Roads(3);
        for (int road = 2; road < 16; road += 5)
            for (double e = 39.9; e < 40.1; e += 0.01)
            {
                Assert.Less(World.Distance(a.At(road, e), a.At(road, e + 0.01)), 200f);
                Assert.Less(World.Distance(a.At(road, e), a.At(road, e - 40.0)), 0.1f);
            }
        var found = new List<WhaleGroup>();
        var other = new List<WhaleGroup>();
        foreach (var place in new[] { new Vector2(500f, 3000f), new Vector2(World.East - 200f, 9000f), new Vector2(World.West + 300f, 9000f) })
        {
            a.Near(place, 9000f, 5000.0, found);
            b.Near(place + new Vector2(700f, 0f), 9000f, 5000.0, other);
            Assert.IsNotEmpty(found);
            foreach (var g in found.Where(g => World.Distance(g.LeaderAt(5000.0), place) < 8000f))
            {
                var same = other.Find(o => o.Key == g.Key);
                Assert.IsNotNull(same, $"group {g.Key}");
                Assert.AreEqual(g.LeaderAt(5000.0).x, same.LeaderAt(5000.0).x);
                Assert.AreEqual(g.company, same.company);
            }
            int all = 0;
            for (int road = 0; road < 59; road++)
                for (int p = 0; p < a.PlacesOn(road); p++)
                    if (a.Filled(road, p) && World.Distance(a.PlaceAt(road, p, 5000.0), place) <= 9000f) all++;
            Assert.AreEqual(all, found.Count, $"at {place.x}, {place.y}");
        }
    }

    [Test]
    public void TheyPassAPlaceAtTheSameHourEveryDay()
    {
        var roads = Roads(5);
        for (int road = 7; road < 12; road++)
        {
            var at = roads.PlaceAt(road, 4, 1000.0);
            for (int day = 1; day < 5; day++) Assert.Less(World.Distance(at, roads.PlaceAt(road, 4 - day + roads.PlacesOn(road), 1000.0 + day * Day)), 1f);
        }
        string said = WhaleSaid.Line(roads, World.HomeCentre, 0.0, PaceSettings.Default);
        Assert.AreEqual(said, WhaleSaid.Line(roads, World.HomeCentre, 7.0 * Day, PaceSettings.Default));
        TestContext.Out?.WriteLine(said);
    }

    [Test]
    public void ABreathClearsTheWaterAndOnlyTheDeepDiveLiftsTheTail()
    {
        var g = AGroup(Roads(1), WhaleCompany.OldOne);
        var p = new WhalePose();
        var was = new Vector3[WhalePose.Joints];
        double from = g.Begins(30);
        float tail = float.NegativeInfinity, tailAt = 0f, shallow = float.NegativeInfinity, jump = 0f;
        for (float t = 0f; t < 2f * WhaleRound.Seconds; t += 0.05f)
        {
            p.Set(g, 0, null, from + t);
            if (t > 0f)
                for (int i = 0; i < WhalePose.Joints; i++) jump = Math.Max(jump, (p.at[i] - was[i]).magnitude / 0.05f);
            p.at.CopyTo(was, 0);
            if (p.into > 92f && p.into < 110f && p.Notch.y > tail) (tail, tailAt) = (p.Notch.y, p.into);
            if (p.into < 90f) shallow = Math.Max(shallow, p.Notch.y);
        }
        TestContext.Out?.WriteLine($"her tail stands {tail:0.0} m over the sea at {tailAt:0} s, {shallow:0.0} m at the most between breaths; no part of her goes faster than {jump:0.0} m/s");
        Assert.Greater(tail, Mast);
        Assert.Less(shallow, 0.7f);
        Assert.Less(jump, 9f);
        foreach (float b in WhaleRound.Breaths)
        {
            p.Set(g, 0, null, from + b);
            Assert.Greater(p.Blowhole.y, 0.05f, $"at the breath at {b} s");
            Assert.AreEqual(0f, p.sinceBreath, 0.02f);
        }
        foreach (var company in new[] { WhaleCompany.CowAndCalf, WhaleCompany.Three })
        {
            var some = AGroup(Roads(1), company);
            for (int m = 0; m < some.Count; m++)
                foreach (float b in WhaleRound.Breaths)
                {
                    p.Set(some, m, null, some.Begins(30) + b + some.LateBy(m));
                    Assert.Greater(p.Blowhole.y, 0f, $"{company} {m}");
                }
        }
    }

    static WhaleVisit Met(WhaleGroup g, Func<double, Vector2> boat, float draught, out double begins)
    {
        begins = g.Begins(40);
        var v = new WhaleVisit(g.Key, begins, new Vector2(0f, 1f), 1f, draught, Sighted(boat, begins));
        for (double t = begins + WhaleVisit.Every; t < v.meets + WhaleVisit.LastSighting; t += WhaleVisit.Every) v.Seen(Sighted(boat, t));
        return v;
    }

    static WhaleSighting Sighted(Func<double, Vector2> boat, double t) => new(t, boat(t), boat(t + 0.5) - boat(t - 0.5));

    [Test]
    public void TurnedAsideSheComesBesideTheBoatGoesUnderItAndTouchesNothing()
    {
        foreach (var company in new[] { WhaleCompany.OldOne, WhaleCompany.CowAndCalf, WhaleCompany.Three })
        {
            var g = AGroup(Roads(2), company);
            var start = g.LeaderAt(g.Begins(41) + WhaleVisit.UnderAt) + new Vector2(180f, -260f);
            Vector2 Boat(double t)
            {
                double s = t - g.Begins(41);
                return start + new Vector2((float)(9.0 * Math.Sin(s / 60.0)), (float)(1.7 * s));
            }
            var v = Met(g, Boat, 0.2f, out double begins);
            var p = new WhalePose();
            float least = float.PositiveInfinity, over = float.PositiveInfinity, beside = float.PositiveInfinity, quick = 0f;
            var was = Vector2.zero;
            for (double t = begins; t < v.Ends + 5.0; t += 0.1)
            {
                for (int m = 0; m < g.Count; m++)
                {
                    p.Set(g, m, v, t);
                    if (m == 0 && t > begins) quick = Math.Max(quick, (p.middle - was).magnitude / 0.1f);
                    if (m == 0) was = p.middle;
                    var boat = Boat(t);
                    if ((p.middle - boat).magnitude > 40f) continue;
                    for (int i = 0; i < WhalePose.Joints; i++)
                    {
                        float s = WhalePose.JointAt(i), half = WhaleShape.Ring(s).wide * p.scale, top = p.at[i].y + WhaleShape.Ring(s).top * p.scale;
                        float off = new Vector2(p.at[i].x - boat.x, p.at[i].z - boat.y).magnitude - half - 2.4f;
                        if (off < 0f) over = Math.Min(over, -RaftUnder - top);
                        else if (top > -RaftUnder) least = Math.Min(least, off);
                    }
                    double into = t - v.meets;
                    if (m == 0 && into > WhaleVisit.LooksFrom && into < WhaleVisit.LooksTo - 4f) beside = Math.Min(beside, new Vector2(p.Eye(-1f).x - boat.x, p.Eye(-1f).z - boat.y).magnitude);
                }
            }
            TestContext.Out?.WriteLine($"{company}: her eye passes {beside:0.0} m from the raft's middle; her back goes {over:0.0} m under its logs; awash she keeps {least:0.0} m off its corners; at the most {quick:0.0} m/s");
            Assert.Less(beside, 7f);
            Assert.That(over, Is.InRange(0.6f, 3.5f));
            Assert.Greater(least, 0.3f);
            Assert.Less(quick, 9f);
            Assert.AreEqual(0f, World.Distance(WhalePose.Leader(g, v, v.Ends + 1.0), g.LeaderAt(v.Ends + 1.0)), 1e-3f);
        }
    }

    [Test]
    public void TheSameSightingsInAnyOrderAreTheSameWhale()
    {
        var g = AGroup(Roads(2), WhaleCompany.OldOne);
        var start = g.LeaderAt(g.Begins(41));
        Vector2 Boat(double t) => start + new Vector2(120f, (float)(1.2 * (t - g.Begins(41))));
        var one = Met(g, Boat, 0.2f, out double begins);
        var two = new WhaleVisit(one.group, one.begins, one.way, one.side, one.draught, one.Sightings[0]);
        foreach (var s in one.Sightings.Skip(1).Reverse().Concat(one.Sightings)) two.Seen(s);
        WhalePose a = new(), b = new();
        for (double t = begins; t < one.Ends; t += 1.3)
        {
            a.Set(g, 0, one, t);
            b.Set(g, 0, two, t);
            for (int i = 0; i < WhalePose.Joints; i++) Assert.AreEqual(a.at[i], b.at[i]);
        }
        var late = new WhaleVisit(one.group, one.begins, one.way, one.side, one.draught, one.Sightings[one.Sightings.Count - 8]);
        foreach (var s in one.Sightings.Skip(one.Sightings.Count - 7)) late.Seen(s);
        a.Set(g, 0, one, one.meets + 70.0);
        b.Set(g, 0, late, one.meets + 70.0);
        Assert.Less((a.at[0] - b.at[0]).magnitude, 0.5f);
    }

    [Test]
    public void StruckSheSoundsAndStaysDown()
    {
        var g = AGroup(Roads(1), WhaleCompany.OldOne);
        var p = new WhalePose();
        double struck = g.Begins(30) + WhaleRound.Breaths[1];
        p.Set(g, 0, null, struck);
        var back = p.Point(5f, 0f, 1f);
        Assert.IsTrue(p.Hit(back + new Vector3(-1f, 3f, 0f), back + new Vector3(0.2f, -0.5f, 0f), Reach));
        Assert.IsFalse(p.Hit(back + new Vector3(-9f, 3f, 0f), back + new Vector3(-8f, 2f, 0f), Reach));
        for (float t = 14f; t < 900f; t += 3f)
        {
            p.Set(g, 0, null, struck + t, struck);
            Assert.Less(p.Highest, -5f, $"{t} s after");
            Assert.AreEqual(-1, p.blow);
        }
    }

    const float Reach = 1.5f;

    [Test]
    public void TheWaterLiftsARaftAHandsBreadthByTheShadersOwnNumbers()
    {
        var g = AGroup(Roads(1), WhaleCompany.OldOne);
        var p = new WhalePose();
        var water = new WhaleWater();
        var boat = g.LeaderAt(g.Begins(41)) + new Vector2(40f, 0f);
        var v = Met(g, _ => boat, 0.2f, out _);
        float most = 0f, least = 0f;
        for (float t = 50f; t < 110f; t += 0.1f)
        {
            p.Set(g, 0, v, v.meets + t);
            water.Begin(Vector2.zero);
            water.Add(p);
            float high = water.HeightAt(boat);
            most = Math.Max(most, high);
            least = Math.Min(least, high);
            Assert.AreEqual(0f, water.HeightAt(boat + new Vector2(200f, 0f)));
        }
        TestContext.Out?.WriteLine($"a raft rises {most * 100f:0} cm as she goes under and sinks {-least * 100f:0} cm beside her");
        Assert.That(most, Is.InRange(0.07f, 0.3f));
        string hlsl = File.ReadAllText(Path.Combine(Root(), "unity/Assets/Boat/Scripts/Sea/Shaders/SeaWhale.hlsl"));
        foreach (var (name, value) in new[] { ("WhaleHeaps", WhaleWater.Heaps), ("WhaleHeapFades", WhaleWater.HeapFades), ("WhaleHeapWide", WhaleWater.HeapWide), ("WhaleDips", WhaleWater.Dips), ("WhaleDipWide", WhaleWater.DipWide), ("WhaleDipOut", WhaleWater.DipOut) })
            StringAssert.IsMatch($@"\b{name} = {value.ToString(System.Globalization.CultureInfo.InvariantCulture)}[,;]", hlsl);
        StringAssert.Contains($"SEA_MOST_WHALES {WhaleWater.MostWhales}\n", hlsl);
        StringAssert.Contains($"SEA_WHALE_JOINTS {WhalePose.Joints}\n", hlsl);
        StringAssert.Contains($"SEA_MOST_WHALE_PRINTS {WhaleWater.MostPrints}\n", hlsl);
    }

    static string Root()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (d != null && !Directory.Exists(Path.Combine(d.FullName, "unity/Assets"))) d = d.Parent;
        return d!.FullName;
    }

    [Test]
    public void HerBodyIsWholeAndSmallEnoughToDraw()
    {
        foreach (bool near in new[] { true, false })
        {
            var s = WhaleShape.Build(near);
            Assert.AreEqual(s.points.Count, s.normals.Count);
            Assert.AreEqual(s.points.Count, s.parts.Count);
            Assert.Less(s.tris.Max(), s.points.Count);
            foreach (var p in s.points) Assert.IsFalse(float.IsNaN(p.x + p.y + p.z));
            for (int i = 0; i < s.points.Count; i++)
                if (s.parts[i].x < 0.5f && s.points[i].z > 1f && s.points[i].z < 12f && Mathf.Abs(s.points[i].x) > 0.3f) Assert.Greater(s.normals[i].x * s.points[i].x, 0f, "a normal points out of her");
            TestContext.Out?.WriteLine($"{(near ? "near" : "far")}: {s.points.Count} points, {s.tris.Count / 3} triangles");
            Assert.Less(s.tris.Count / 3, near ? 12000 : 1200);
        }
        Assert.IsTrue(CommandLine.Switches.Any(w => w.name == WhalesSwitch.Flag && w.byDefault.StartsWith("on")));
        Assert.IsFalse(WhalesSwitch.On);
    }

    [Test]
    public void AFirstThreeCrossingsMeetOne()
    {
        var pace = PaceSettings.Default;
        int seen = 0, met = 0, crossings = 0, crossingsSeen = 0, crossingsMet = 0, firstSeen = 0;
        var rows = new List<string>();
        for (int seed = 1; seed <= 20; seed++)
        {
            var roads = Roads(seed);
            var home = World.HomeCentre;
            var islands = new List<IslandPlan>();
            IslandPlan.NearInWorld(seed, home, 16000f, islands);
            var to = islands.Where(i => (i.centre - home).magnitude is > 4000f).OrderBy(i => (i.centre - home).magnitude).Take(3).ToList();
            double world = Day * 0.05;
            bool any = false, close = false;
            string row = $"seed {seed,2}:";
            for (int c = 0; c < to.Count; c++)
            {
                var (sawAt, metAt, long_) = Crossing(roads, home, to[c].centre, world, pace);
                crossings++;
                if (sawAt >= 0) crossingsSeen++;
                if (metAt >= 0) crossingsMet++;
                if (c == 0 && sawAt >= 0) firstSeen++;
                any |= sawAt >= 0;
                close |= metAt >= 0;
                row += $"  {long_ / 1000f:0.0} km {(sawAt >= 0 ? $"spout at {sawAt / 60:0} min" : "no spout")}, {(metAt >= 0 ? $"beside her at {metAt / 60:0} min" : "not beside")};";
                world += long_ / BoatPace.Raft + Day * 0.7;
            }
            if (any) seen++;
            if (close) met++;
            rows.Add(row);
        }
        TestContext.Out?.WriteLine(string.Join("\n", rows));
        TestContext.Out?.WriteLine($"of 20 crews: a spout by day within 2 km on the first crossing {firstSeen}, within three {seen}; one beside or under the raft within three {met}; of {crossings} crossings {crossingsSeen} with a spout, {crossingsMet} with a whale beside");
        Assert.GreaterOrEqual(seen, 18);
        Assert.GreaterOrEqual(met, 16);
    }

    static (double saw, double met, float metres) Crossing(WhaleRoads roads, Vector2 from, Vector2 to, double world, PaceSettings pace)
    {
        var way = World.Offset(from, to);
        float metres = way.magnitude;
        way /= metres;
        double saw = -1, met = -1;
        var near = new List<WhaleGroup>();
        var islands = new List<IslandPlan>();
        for (double t = 0; t < metres / BoatPace.Raft; t += WhaleVisit.Every)
        {
            var at = from + way * (float)(t * BoatPace.Raft);
            float hour = pace.HourAt(world + t, 0f, at);
            roads.Near(at, 2000f, world + t, near);
            foreach (var g in near)
            {
                g.RoundOf(world + t, out float into);
                if (saw < 0 && hour > 6f && hour < 18.5f && WhaleRound.Breaths.Any(b => into >= b && into < b + WhaleVisit.Every)) saw = t;
                if (met >= 0 || into > WhaleVisit.Every) continue;
                IslandPlan.NearInWorld(roads.Seed, at, WhaleVisit.OpenWater, islands);
                if (islands.Count > 0 || WhaleVisit.Would(g, world + t, at, way * BoatPace.Raft, 0.2f, WhaleVisit.OpenWater) == null) continue;
                double meets = t + WhaleRound.Seconds + WhaleVisit.UnderAt;
                float then = pace.HourAt(world + meets, 0f, at);
                if (meets * BoatPace.Raft < metres && then > 5.5f && then < 19f) met = meets;
            }
        }
        return (saw, met, metres);
    }

    sealed class NoIslandsMade : IIslandSource
    {
        public void In(int worldSeed, int i, int j, List<IslandPlan> into) { }
    }

    [Test]
    public void ARoadKeepsItsPlacesWhenTheLandChangesAndANewOneIsAskedFor()
    {
        var before = IslandWorld.Use(new IslandWorld());
        try
        {
            var was = Roads(1);
            var at = was.At(9, 4.5);
            Assert.AreSame(was, was.AsTheLandIs);
            IslandWorld.Current.Source = new NoIslandsMade();
            Assert.AreEqual(at, was.At(9, 4.5));
            var now = was.AsTheLandIs;
            Assert.AreNotSame(was, now);
            Assert.IsTrue(now.Like(was));
            Assert.IsFalse(Roads(2).Like(was));
        }
        finally { IslandWorld.Use(before); }
    }
}

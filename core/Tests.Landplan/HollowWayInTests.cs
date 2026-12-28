// The way in to the city in the cave: a body that swims, crawls, squeezes and climbs goes the right way in and out again, down each wrong way and round the loop, and is never stuck, in rock or without breath; it cannot leave but by the sea and the ledge; two passages always have rock between them; and whoever knows the signs is through in eight minutes.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HollowWayInTests
{
    static readonly Lazy<PassageRock> Rock = new(() => new PassageRock(HollowWayIn.Make()));

    static PassageWalker At(Vector3 at) => new(Rock.Value, new PassageBody(Rock.Value, at) { torch = true });

    static float Goes(PassageWalker w, string what, float most, float dt = 1f / 30f)
    {
        float time = 0f, still = 0f, highest = 0f;
        var was = w.body.at;
        while (!w.Done)
        {
            w.body.Step(dt, w.Asks(dt));
            time += dt;
            still = Vector3.Distance(was, w.body.at) > 0.25f ? 0f : still + dt;
            if (still == 0f) was = w.body.at;
            var b = w.body;
            float air = Rock.Value.Air(b.at.x, b.at.y + b.high * 0.55f, b.at.z);
            highest = Math.Max(highest, b.hurt);
            Assert.Greater(air, 0.02f, $"{what}: in rock at {b.at}, {b.high} high, on the way to {w.way[Math.Min(w.next, w.way.Count - 1)]}");
            Assert.Less(still, 9f, $"{what}: stuck at {b.at}, {b.high} high, on the way to {w.way[Math.Min(w.next, w.way.Count - 1)]}, {b.turned} turned, hold {b.holds?.name}");
            Assert.Less(time, most, $"{what}: too long, at {b.at}");
        }
        Assert.AreEqual(0, w.body.washed, $"{what}: out of breath");
        Assert.AreEqual(0f, highest, $"{what}: fell");
        TestContext.Out?.WriteLine($"{what}: {time:0} s, {w.body.gone:0} m");
        return time;
    }

    [Test, Category("Smoke")]
    public void TheRightWayIsWalkedInUnderEightMinutes()
    {
        var w = At(new Vector3(4f, 1.2f, 0f));
        foreach (string leg in HollowWayIn.RightWay) w.Through(leg, false);
        Assert.Less(Goes(w, "in", 700f), 480f);
    }

    [Test]
    public void TheClimbsAreTheSameOnASlowMachine()
    {
        foreach (float dt in new[] { 1f / 12f, 1f / 24f, 1f / 60f }) Goes(At(new Vector3(249f, 1.5f, 56.4f)).Through("the chimney", false).Through("the upper chimney", false).Through("the breathing crack", false), "up", 200f, dt);
    }

    [Test]
    public void WhoeverOnlyWalksOnGoesUnderTheRockAndComesUpBehindIt()
    {
        foreach (float yaw in new[] { 1.45f, 1.57f, 1.7f })
        foreach (float dt in new[] { 1f / 20f, 1f / 130f })
        {
            var body = new PassageBody(Rock.Value, new Vector3(3.5f, 1.4f, 0.2f));
            float time = 0f;
            while (body.at.x < 46f && time < 90f)
            {
                body.Step(dt, new BodyAsks { yaw = yaw, ahead = 1f });
                time += dt;
            }
            TestContext.Out?.WriteLine($"only walks on, {yaw}: {time:0} s, {body.breath:0} s of breath left");
            Assert.Less(time, 90f, $"at {body.at}, {yaw}");
            Assert.AreEqual(0, body.washed);
        }
    }

    [Test]
    public void WhoeverLetsGoUnderWaterComesUpAgain()
    {
        var body = new PassageBody(Rock.Value, new Vector3(20f, 0f, 0f));
        for (int i = 0; i < 1200 && !body.under; i++) body.Step(1f / 60f, new BodyAsks { yaw = 1.57f, ahead = 1f });
        Assert.IsTrue(body.under);
        for (int i = 0; i < 600 && body.under; i++) body.Step(1f / 60f, new BodyAsks { yaw = 1.57f });
        Assert.IsFalse(body.under);
    }

    [Test]
    public void WhoeverRunsIntoTheWallsWithoutLookingIsNeverHeldFast()
    {
        var net = Rock.Value.net;
        foreach (string name in new[] { "the canyon", "the long way", "the ring", "the low arch", "the wide way", "the high way", "the breathing crack", "under the pit" })
        {
            var points = net.Named(name).points;
            for (int i = 2; i < points.Length - 2; i += 3)
                foreach (float yaw in new[] { 0.4f, 2f, 3.6f, 5.2f })
                {
                    var body = new PassageBody(Rock.Value, points[i].at + Vector3.up * 0.1f);
                    for (int k = 0; k < 90; k++) body.Step(1f / 30f, new BodyAsks { yaw = yaw, ahead = 1f });
                    var held = body.at;
                    float far = 0f;
                    for (int turn = 0; turn < 8; turn++)
                        for (int k = 0; k < 75; k++)
                        {
                            body.Step(1f / 30f, new BodyAsks { yaw = yaw + 3.14f + turn * 0.785f, ahead = 1f });
                            far = Math.Max(far, Vector3.Distance(held, body.at));
                        }
                    Assert.Greater(far, 0.6f, $"{name}: held fast at {held}, having gone {yaw}");
                }
        }
    }

    [Test]
    public void WhereStrangersWereHeldFastOneGoesOnNow()
    {
        foreach (var p in new[] { new Vector3(225.42f, 1.96f, 93.15f), new Vector3(270.62f, 5.05f, 118.02f), new Vector3(189.36f, 1.96f, 50.33f), new Vector3(250.78f, 4.68f, 95.56f), new Vector3(205.3f, 5.64f, 114.12f), new Vector3(67.3f, 3.77f, 23.49f) })
        {
            int ways = 0;
            for (int k = 0; k < 12; k++)
            {
                var body = new PassageBody(Rock.Value, p);
                for (int i = 0; i < 90; i++) body.Step(1f / 30f, new BodyAsks { yaw = k * 0.5236f, ahead = 1f });
                if (Vector3.Distance(p, body.at) > 1f) ways++;
            }
            Assert.GreaterOrEqual(ways, 8, $"at {p}");
        }
    }

    [Test]
    public void AndOutAgain()
    {
        var w = At(new Vector3(308f, 30.1f, 50f));
        foreach (string leg in HollowWayIn.RightWay.Reverse()) w.Through(leg, true);
        Goes(w, "out", 800f);
    }

    [Test]
    public void EachWrongWayIsWalkedToItsEndAndBack()
    {
        var wide = At(new Vector3(214f, 1.2f, 83f)).Through("the wide way", false).To(241.5f, 0.8f, 146f).Through("the wide way", true).To(214f, 1.2f, 83f);
        Goes(wide, "the wide way", 400f);
        var high = At(new Vector3(214f, 1.2f, 83f)).Through("the high way", false).To(182f, 10.3f, 158f).Through("the high way", true).To(214f, 1.2f, 83f);
        Goes(high, "the high way", 500f);
    }

    [Test]
    public void TheLongWrongWayComesBackToTheForkFromAnotherSide()
    {
        Goes(At(new Vector3(214f, 1.2f, 83f)).To(217f, 1.2f, 86f).To(224f, 1.5f, 93f).To(228.5f, 2f, 102.5f).Through("the long way", false).To(214f, 1.2f, 83f), "the long way", 500f);
        Goes(At(new Vector3(214f, 1.2f, 83f)).Through("the long way", true).To(228.5f, 2f, 102.5f), "the long way, backwards", 500f);
    }

    [Test]
    public void ItsRingBringsOneBackToWhereOneWas()
    {
        var points = Rock.Value.net.Named("the long way").points;
        var w = At(new Vector3(256f, 3f, 108f)).Through("the ring", false);
        for (int i = points.Length - 1; i >= 0; i--) if (points[i].at.z > 115.5f) w.To(points[i].at + Vector3.up * 0.6f);
        Goes(w, "round the ring", 200f);
        Assert.Less(Vector3.Distance(w.body.at, new Vector3(262f, 3.4f, 117f)), 3f);
    }

    [Test]
    public void OneBedLiesAtOneHeightEverywhereAndNoneIsThinnerThanAHand()
    {
        for (float y = -10f; y < 60f; y += 0.013f)
        {
            int bed = CaveBeds.At(y, HollowWayIn.Seed);
            Assert.GreaterOrEqual(y, CaveBeds.Under(bed, HollowWayIn.Seed) - 1e-4f);
            Assert.Less(y, CaveBeds.Under(bed + 1, HollowWayIn.Seed) + 1e-4f);
            Assert.Greater(CaveBeds.Under(bed + 1, HollowWayIn.Seed) - CaveBeds.Under(bed, HollowWayIn.Seed), 0.1f);
        }
    }

    [Test]
    public void TheWayRoundComesBackToTheBlackHallFromAbove()
    {
        var w = At(new Vector3(202f, 6.5f, 118f)).Through("the way round", false).Through("the balcony", true).To(166f, 1.4f, 86f).To(168f, 1.4f, 74f);
        Goes(w, "round", 300f);
        var back = At(new Vector3(166f, 2.2f, 85f)).To(164f, 1.6f, 91f).Through("the balcony", false).Through("the way round", true);
        Goes(back, "round from below", 300f);
    }

    [Test]
    public void TheWayEndsOnTheLedgeOfTheTown()
    {
        var ledge = HollowWayIn.InTheHall(new Vector3(309.5f, HollowWayIn.LedgeHigh, 50f));
        Assert.Less(Vector3.Distance(ledge, new Vector3(-108f, 30f, -58f)), 0.01f);
        var on = HollowWayIn.InTheHall(new Vector3(319.5f, HollowWayIn.LedgeHigh, 50f));
        Assert.Greater(on.x, ledge.x + 7f);
        Assert.Greater(on.z, ledge.z + 7f);
    }

    [Test]
    public void SomeNineHundredMetresOfPassage()
    {
        var net = Rock.Value.net;
        float all = net.passages.Where(p => p.name != "the slit" && p.name != "the rill").Sum(p => p.Length) + 200f;
        TestContext.Out?.WriteLine($"{all:0} m with the halls, the right way's passages {net.passages.Where(p => p.right).Sum(p => p.Length):0} m");
        Assert.That(all, Is.InRange(780f, 1000f));
    }

    [Test]
    public void TwoPassagesAlwaysHaveAHandOfRockBetweenThem()
    {
        var rock = Rock.Value;
        var net = rock.net;
        foreach (var a in net.passages)
            foreach (var b in net.passages)
            {
                if (string.CompareOrdinal(a.name, b.name) >= 0 || HollowWayIn.Join(a.name, b.name)) continue;
                foreach (var p in a.points)
                    foreach (var q in b.points)
                    {
                        float flat = new Vector2(p.at.x - q.at.x, p.at.z - q.at.z).magnitude, up = Math.Max(p.at.y - q.at.y - q.high, q.at.y - p.at.y - p.high);
                        Assert.IsTrue(flat > (p.wide + q.wide) * 0.6f + 0.7f || up > 0.8f, $"{a.name} and {b.name} at {p.at}");
                    }
            }
    }

    [Test]
    public void OneCannotLeaveButByTheSeaAndTheLedge()
    {
        var rock = Rock.Value;
        const float cell = 0.25f;
        const int wide = 1320, high = 200, deep = 860;
        var seen = new bool[wide * high * deep];
        var left = new Stack<int>();
        int Key(float x, float y, float z) => ((int)Math.Round((z + 25f) / cell) * high + (int)Math.Round((y + 12f) / cell)) * wide + (int)Math.Round((x + 5f) / cell);
        bool Seen(float x, float y, float z, float near)
        {
            for (float i = -near; i <= near; i += cell)
                for (float j = -near; j <= near; j += cell)
                    for (float k = -near; k <= near; k += cell)
                        if (seen[Key(x + i, y + j, z + k)]) return true;
            return false;
        }
        int from = Key(8f, 2.5f, 0f);
        left.Push(from);
        seen[from] = true;
        var ways = new[] { 1, -1, wide, -wide, wide * high, -wide * high };
        while (left.Count > 0)
        {
            int at = left.Pop();
            float x = at % wide * cell - 5f, y = at / wide % high * cell - 12f, z = at / wide / high * cell - 25f;
            if (x < 1f || x > 309f || y > 36f) continue;
            Assert.IsTrue(x < 305f || Math.Abs(z - 50f) < 6f, $"out at {x} {y} {z}");
            Assert.Greater(y, -9f, $"below at {x} {y} {z}");
            foreach (int way in ways)
            {
                int n = at + way;
                if (seen[n] || rock.Air(n % wide * cell - 5f, n / wide % high * cell - 12f, n / wide / high * cell - 25f) <= 0.02f) continue;
                seen[n] = true;
                left.Push(n);
            }
        }
        foreach (var hall in rock.net.halls) if (hall.at.x < 309f) Assert.IsTrue(Seen(hall.at.x, hall.at.y + 1f, hall.at.z, 0.6f), hall.name);
        foreach (string leg in new[] { "the breathing crack", "the long way", "the way round", "the high way", "the wide way", "the crawl" })
        {
            var p = rock.net.Named(leg).points;
            var mid = p[p.Length / 2].at;
            Assert.IsTrue(Seen(mid.x, mid.y + 0.5f, mid.z, 0.6f), leg);
        }
    }

    [Test]
    public void TheFlameLeansTheRightWayAndStandsStillInTheWrongOnes()
    {
        var rock = Rock.Value;
        var net = rock.net;
        foreach (var p in net.passages.Where(p => !p.right)) Assert.AreEqual(0f, p.draught, p.name);
        var crack = net.Named("the breathing crack").points;
        var on = crack[crack.Length / 2].at;
        var air = rock.Draught(on.x, on.y + 1f, on.z);
        Assert.Greater(air.x, 0.4f);
        var arch = net.Named("the low arch").points[12].at;
        Assert.Greater(rock.Draught(arch.x, arch.y + 0.6f, arch.z).magnitude, 0.4f);
        Assert.Less(rock.Draught(178f, 3f, 74f).magnitude, 0.01f);
    }
}

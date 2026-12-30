// The two ways to the city in the cave as the game has them (-hollow-ways): each gone to its end and back on nothing but the shapes the game collides with, no hole under anybody; the game's own raft carried down the black river by the sea that answers with it, by the pages' pilot, by nobody, and out of every corner she is set in; what leads one on in the dark; and what is kept in the file read back the same.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class HollowWaysTests
{
    static readonly HollowWays Ways = new();
    static readonly Lazy<WaysKept> Kept = new(() => WaysKeepTool.Made(Ways));
    static readonly Lazy<List<HollowRockPiece>> City = new(() =>
    {
        var city = WaysTryTool.City();
        Assert.Greater(CityOpened.Open(Ways, city), 500);
        return city;
    });
    static readonly Lazy<PassageShape> Shape = new(() => WaysWalked.Shape(Ways, Kept.Value.rock, City.Value));

    [TearDown]
    public void NoCaveIsLeft()
    {
        CavesHere.Give(null);
        CavesHere.Await(null);
    }

    [Test]
    public void EveryLegIsGoneToItsEndAndBackOnTheShapesTheGameCollidesWith()
    {
        var walked = new WaysWalked(Ways, Kept.Value.rock, City.Value);
        var legs = walked.Legs().ToList();
        Parallel.ForEach(legs, l => walked.Goes(l.what, l.walker(), l.most));
        foreach (string s in walked.told) TestContext.Out?.WriteLine(s);
        Assert.AreEqual(11, legs.Count);
        Assert.IsEmpty(walked.faults);
    }

    [Test]
    public void WithTheWaysOpenOneBeginsOnTheLedgeAndGoesToEveryEyeOfTheCityAndBack()
    {
        var kept = new HollowMade(() => 0.0).Kept();
        Assert.Greater(CityOpened.Open(Ways, kept.rock), 500);
        var walked = new HollowWalked(kept, Kept.Value.rock);
        foreach (var (kind, (tried, wrong)) in walked.counted)
        {
            TestContext.Out?.WriteLine($"{kind}: {tried - wrong} of {tried}");
            if (kind != "somebody's place") Assert.AreEqual(0, wrong, string.Join("\n", walked.faults.Where(f => f.StartsWith(kind)).Take(6)));
        }
        foreach (var (eye, x, up, z) in Eyes) Assert.IsTrue(walked.feet.Been(new Vector3(x, up, z), 0.9f, 1.2f), $"{eye} is not come to");
    }

    static readonly (string eye, float x, float up, float z)[] Eyes =
    {
        ("the first sight", -105.4f, 30f, -57.4f), ("the first street", -89f, 1.6f, 42.2f), ("the market", 14.6f, 3f, 11.9f), ("the narrowest lane", -8.2f, 7f, 59.6f), ("a home from its door", -89.8f, 1.7f, 47.2f), ("a hung house", 86.5f, 18f, 61f),
        ("the smithy", 27.2f, 9f, -42.4f), ("the school", 45.6f, 7f, 35.4f), ("the lane nobody lights", -17f, 12f, 85.6f), ("under the hole", 8f, 3f, 12f), ("the pans", -54.6f, 3f, 54.6f), ("down the year stair", 8f, 12f, 79f), ("the lamp house from the market", 0f, 3f, 18f),
        ("the hung row", 31f, 33.1f, 87.2f), ("the highest row", -20f, 39.8f, 128.4f),
    };

    [Test]
    public void ThePillarsOfTheCityAreDrawnByTheCityAlone()
    {
        foreach (var (x, z, wide) in HollowPlan.Pillars)
        {
            int own = Kept.Value.rock.Sum(p => new[] { p.near, p.far }.Sum(part => part.tris.Count(t => new Vector2(part.at[t].x + p.foot.x - x, part.at[t].z + p.foot.z - z).magnitude < wide * 1.5f)));
            Assert.AreEqual(0, own, $"the ways have a second pillar at {x}, {z}, in the same place as the city's");
        }
    }

    [Test]
    public void FromTheLedgeTheWholeTownIsSeenAndNoRockOfTheWayStandsBeforeIt()
    {
        var eye = HollowLaying.OnTheLedge + Vector3.up * 1.62f;
        int stopped = 0, looks = 0;
        string first = null;
        for (float x = -90f; x <= 60f; x += 10f)
            for (float z = 0f; z <= 130f; z += 10f)
                foreach (float y in new[] { 4f, 20f, 40f })
                {
                    looks++;
                    Vector3 to = new Vector3(x, y, z) - eye, along = to.normalized;
                    for (float far = 2.5f; far < 30f; far += 0.25f)
                    {
                        var at = HollowWays.ToWays(eye + along * far);
                        if (Ways.InTheCity(at) < 0.3f || Ways.Air(at) > 0f) continue;
                        stopped++;
                        first ??= $"{far} m off toward {x}, {y}, {z}, at {at} of the ways";
                        break;
                    }
                }
        Assert.AreEqual(0, stopped, $"of {looks} looks over the town, the first {first}");
    }

    [Test]
    public void ThereIsNoHoleUnderAnybodyAndWhatIsSeenIsShown()
    {
        WaysLit.Sees(Ways, Kept.Value);
        var shut = new WaysShut(Ways, Kept.Value, 500, 1200);
        TestContext.Out?.WriteLine($"{shut.looks} looks, {shut.holes} through a crack, {shut.falls} of them down, {shut.unseen} at rock that is not shown");
        Assert.AreEqual(0, shut.falls);
        Assert.Less(shut.holes, shut.looks / 5000);
        Assert.Less(shut.unseen, shut.looks / 5000);
    }

    [Test]
    public void TheGamesRaftGoesDownTheRiverByThePagesPilot()
    {
        var raft = new WaysFloated(Ways, Shape.Value, BlackRiver.Begin, 1.5f);
        var pilot = new RiverPilot(raft.crew, BlackRiver.RightWay);
        while (raft.time < 600f && raft.At.x < 330f && raft.At.y > -3f) raft.Step((_, dt) => pilot.Asks(dt), 1f / 40f);
        TestContext.Out?.WriteLine($"{raft.time:0} s, touched rock {raft.touched:0} s, the hardest {raft.hardest:0.0} m/s");
        Assert.Greater(raft.At.x, 329f, $"at {raft.At} after {raft.time} s");
        Assert.IsFalse(raft.asks.mastBroken);
        Assert.Less(raft.boat.Heel, 20f);
    }

    [Test]
    public void WhoeverTouchesNothingLosesTheMastToTheRoofAndGoesOverTheFall()
    {
        var raft = new WaysFloated(Ways, Shape.Value, BlackRiver.Begin, 1.5f);
        while (raft.time < 900f && raft.At.y > -3f) raft.Step((c, _) => new BodyAsks { yaw = c.yaw }, 1f / 40f);
        TestContext.Out?.WriteLine($"{raft.time:0} s, the mast met the roof after {raft.mastMet:0} s");
        Assert.IsTrue(raft.asks.mastBroken);
        Assert.Less(raft.At.y, -3f, $"at {raft.At}");
        Assert.Less(Vector3.Distance(raft.At, new Vector3(162f, -4.5f, -39f)), 12f);
    }

    [Test]
    public void SheIsHeldFastNowhereForGood()
    {
        foreach (var (arm, along, turned) in new[] { (BlackRiver.Main, 100f, 90f), (BlackRiver.Main, 170f, 180f), ("the low roof", 9f, 80f), ("the bay", 20f, 200f), (BlackRiver.Quiet, 8f, 100f), ("the race", 30f, 90f), ("the rain", 20f, 150f), ("the last water", 25f, 90f) })
        {
            var (at, yaw) = WaysFloatTool.On(Ways.run, arm, along);
            var raft = new WaysFloated(Ways, Shape.Value, at, yaw + turned * Mathf.Deg2Rad);
            raft.asks.mast = 0f;
            var through = BlackRiver.RightWay.SkipWhile(n => n != arm).ToArray();
            var pilot = new RiverPilot(raft.crew, through);
            var from = raft.At;
            while (raft.time < 240f && Vector3.Distance(from, raft.At) < 30f) raft.Step((_, dt) => pilot.Asks(dt), 1f / 40f);
            TestContext.Out?.WriteLine($"{arm} at {along}, turned {turned}: 30 m on after {raft.time:0} s, touched {raft.touched:0} s");
            Assert.Less(raft.time, 240f, $"{arm} at {along}: held at {raft.At}");
        }
    }

    [Test]
    public void TheSeaAnswersWithTheRiverOnlyWhereItIs()
    {
        var waves = new SeaWaves();
        waves.Build(1, SeaWeather.Default);
        var sea = new OpenSea(waves);
        var middle = new Vector3(3300f, 60f, 31300f);
        var here = new WaysHere(Ways, middle, () => 0.0);
        var on = here.Out(new Vector3(-30f, 3.9f, -97.5f));
        float before = sea.HeightAt(on), far = sea.HeightAt(Vector3.zero);
        CavesHere.Give(here);
        Assert.AreEqual(63.8f, sea.HeightAt(on), 0.15f);
        Assert.Greater(sea.SteadyFlow(on).magnitude, 0.7f);
        Assert.AreEqual(far, sea.HeightAt(Vector3.zero));
        var (height, flow) = (new float[1], new Vector3[1]);
        sea.SampleMany(new[] { on }, 1, height, flow);
        Assert.AreEqual(sea.HeightAt(on), height[0], 1e-4f);
        Assert.Less(Vector3.Distance(flow[0], sea.SteadyFlow(on)), 1e-4f);
        CavesHere.Take(here);
        Assert.AreEqual(before, sea.HeightAt(on));
    }

    [Test]
    public void ARaftLeftAnywhereOnTheRiverWaitsWhileItIsNotThere([Values(true, false)] bool steered)
    {
        var raft = new WaysFloated(Ways, Shape.Value, BlackRiver.Begin, 1.5f);
        var pilot = new RiverPilot(raft.crew, BlackRiver.RightWay);
        var been = new List<Vector3>();
        while (raft.time < (steered ? 600f : 900f) && raft.At.x < 330f && raft.At.y > -3f)
        {
            raft.Step((c, dt) => steered ? pilot.Asks(dt) : new BodyAsks { yaw = c.yaw }, 1f / 40f);
            been.Add(raft.boat.body.position);
        }
        TestContext.Out?.WriteLine($"{been.Count} places, the last {raft.At}");
        Assert.Greater(been.Count, 2000);
        CavesHere.Await(new WaysHere(Ways, Vector3.zero, () => 0.0));
        const float drops = 0.6f / 40f;
        var lost = been.Where((p, i) => i > 0 && been[i - 1].y - p.y < drops && !CavesHere.Awaited(p)).ToList();
        Assert.IsEmpty(lost.Take(5), $"{lost.Count} of {been.Count}, those in the air over the fall left out");
        CavesHere.Await(null);
        Assert.IsFalse(been.Any(CavesHere.Awaited), "with the river there again she floats");
    }

    [Test]
    public void NothingOnTheOpenSeaWaitsForTheRiver()
    {
        var middle = new Vector3(3300f, 60f, 31300f);
        var here = new WaysHere(Ways, middle, () => 0.0);
        CavesHere.Await(here);
        var on = here.Out(new Vector3(-30f, 3.9f, -97.5f));
        Assert.IsTrue(CavesHere.Awaited(on));
        Assert.IsFalse(CavesHere.Awaited(new Vector3(on.x, 0f, on.z)), "under it, on the sea's own level");
        Assert.IsFalse(CavesHere.Awaited(on + Vector3.up * 12f));
        Assert.IsFalse(CavesHere.Awaited(Vector3.zero));
        Assert.IsFalse(CavesHere.Awaited(middle + new Vector3(900f, -60f, 0f)));
        Assert.IsNull(CavesHere.At(on), "a river that is only awaited carries nothing");
    }

    [Test]
    public void TheFlameLeansOnwardBeforeTheOpeningIsSeen()
    {
        var here = new WaysHere(Ways, Vector3.zero, () => 0.0);
        foreach (string leg in new[] { "the low arch", "the breathing crack" })
        {
            var points = Ways.rock.net.Named(leg).points;
            int mid = points.Length / 2;
            var onward = HollowWays.TurnedToHall(points[mid + 1].at - points[mid].at).normalized;
            var air = here.Air(here.Out(points[mid].at + Vector3.up * points[mid].high * 0.4f));
            TestContext.Out?.WriteLine($"{leg}: {air.magnitude:0.00} m/s");
            Assert.Greater(Vector3.Dot(air, onward), 0.4f, leg);
        }
        var blind = Ways.rock.net.Named("the wide way").points;
        Assert.AreEqual(0f, here.Air(here.Out(blind[blind.Length / 2].at + Vector3.up)).magnitude);
    }

    [Test]
    public void TheRoofComesDownOverTheRaftAStepAtATime()
    {
        float was = 9f, least = 9f;
        for (float x = 40f; x < 62f; x += 2f)
        {
            Ways.run.At(x, 3.6f, -118f, out var here);
            float z = Ways.rock.net.Named("the low roof").points.OrderBy(p => Mathf.Abs(p.at.x - x)).First().at.z, up = 0f;
            while (up < 9f && Shape.Value.Air(x, here.level + 0.1f + up, x < 46f ? -122f : z) > 0.03f) up += 0.02f;
            TestContext.Out?.WriteLine($"{x}: {up:0.00} m over the water");
            Assert.Less(up, was + 0.8f, $"at {x}");
            (was, least) = (up, Mathf.Min(least, up));
        }
        Assert.That(least, Is.InRange(0.25f, 0.6f));
    }

    [Test]
    public void ABareHandPushesHerOffTheWallAndTheMastMeetsTheRoof()
    {
        var hands = new RiverHands(Shape.Value);
        Vector3 eye = default, off = default;
        bool wall = false;
        for (float x = -48f; x < -30f && !wall; x += 1f)
            for (float up = 1.1f; up < 1.8f && !wall; up += 0.2f)
                for (float z = -94f; z < -85f && !wall; z += 0.05f)
                {
                    eye = new Vector3(x, 3.9f + up, z);
                    off = Shape.Value.Out(x, eye.y, z, 0.05f);
                    wall = Shape.Value.Air(x, eye.y, z) < 0.6f && Mathf.Abs(off.y) < 0.4f;
                }
        Assert.IsTrue(wall);
        var push = hands.Pushes(eye, -off, 2);
        Assert.IsTrue(push.HasValue, $"no wall at {eye}, out is {off}");
        Assert.Greater(Vector3.Dot(push.Value, off), 200f);
        Assert.IsNull(hands.Pushes(eye, off, 2));
        Assert.IsTrue(hands.MeetsTheRoof(new Vector3(-52f, 3.9f, -94.5f), Vector3.up, 4.2f));
        Assert.IsFalse(hands.MeetsTheRoof(new Vector3(-100f, 4f, -96f), Vector3.up, 4.2f));
    }

    [Test]
    public void WhatIsKeptIsReadBackTheSame()
    {
        var one = Kept.Value;
        var some = new WaysKept { rock = one.rock.Take(12).ToList(), water = one.water.Take(3).Append(one.water[^1]).ToList(), cells = new(), box = new DarkBox(Vector3.zero, Vector3.one * 6f, 2, 2, 2, new LaidCorner[8]), seen = new WaysSeen(new[] { Vector3.up }, new[] { new[] { 1, 4, 7 } }, new[] { true }) };
        foreach (var p in some.rock) (p.near.light, p.far.light) = (new LaidCorner[p.near.at.Length], new LaidCorner[p.far.at.Length]);
        string file = Path.Combine(Path.GetTempPath(), $"ways-{Guid.NewGuid():N}.town");
        try
        {
            some.Write(file);
            var read = WaysKept.Read(file, () => 0.0);
            for (int i = 0; i < some.rock.Count; i++)
            {
                CollectionAssert.AreEqual(some.rock[i].near.tris, read.rock[i].near.tris);
                CollectionAssert.AreEqual(some.rock[i].bed.tris, read.rock[i].bed.tris);
                for (int k = 0; k < some.rock[i].near.at.Length; k++)
                {
                    Assert.Less(Vector3.Distance(some.rock[i].near.at[k], read.rock[i].near.at[k]), 0.002f);
                    Assert.Less(Mathf.Abs(some.rock[i].near.work[k].a - read.rock[i].near.work[k].a), 5);
                }
            }
            for (int i = 0; i < some.water.Count; i++)
            {
                CollectionAssert.AreEqual(some.water[i].tris, read.water[i].tris);
                for (int k = 0; k < some.water[i].corners.Length; k++) Assert.Less(Vector3.Distance(some.water[i].corners[k].at, read.water[i].corners[k].at), 0.02f);
            }
            CollectionAssert.AreEqual(new[] { 1, 4, 7 }, read.seen.pieces[0]);
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Test]
    public void NoIslandOfTheFirstWorldsStandsInThem([Values(1, 2, 3, 4, 7)] int seed)
    {
        var near = new List<IslandPlan>();
        var at = new Vector2(HollowLaying.Middle.x, HollowLaying.Middle.z);
        float reach = Ways.rock.net.passages.SelectMany(p => p.points).Max(p => HollowWays.ToHall(p.at) is var h ? new Vector2(h.x, h.z).magnitude : 0f) + 30f;
        new IslandWorld().NearInWorld(seed, at, 1800f, near);
        foreach (var p in near) Assert.Greater((p.centre - at).magnitude - p.half, reach, $"an island at {p.centre}");
    }

    [Test]
    public void ACornersFieldsLieAsUnityLaysThem()
    {
        int At<T>(string field) => (int)System.Runtime.InteropServices.Marshal.OffsetOf<T>(field);
        Assert.AreEqual((0, 12, 16, 20), (At<WaysCorner>("at"), At<WaysCorner>("look"), At<WaysCorner>("way"), At<WaysCorner>("work")));
        Assert.AreEqual((0, 12, 28), (At<WaterCorner>("at"), At<WaterCorner>("uv"), At<WaterCorner>("more")));
    }

    [Test]
    public void TheCoveAndTheRiversMouthStandInTheirWaterUpsideDownAndTheDiveIsSeenInto()
    {
        var mirrored = Kept.Value.rock.Where(p => WaysPlace.Mirror(p.foot, p.size) != null).ToList();
        TestContext.Out?.WriteLine($"{mirrored.Count} of {Kept.Value.rock.Count} cubes");
        Assert.That(mirrored.Count, Is.InRange(20, 200));
        foreach (var w in Kept.Value.water)
            foreach (var c in w.corners)
            {
                var p = HollowWays.ToWays(c.at + w.foot);
                if (p.x < -72f) Assert.AreEqual((-1f, BlackRiver.Sea), (c.uv.x, Mathf.Round(p.y * 10f) / 10f), $"in the cove at {p}");
                if (p.x > 306f && p.y > -1f && p.z < 0f)
                {
                    Assert.AreEqual(1f, c.uv.x, 1e-4f, $"at the mouth at {p}");
                    Assert.AreEqual(BlackRiver.Lake, p.y, 0.15f);
                }
                if (p.x is > -12f and < 48f && p.z > -30f) Assert.AreEqual((0f, 1f), (c.uv.x, c.uv.y), $"in the sea cave at {p}");
            }
        Assert.AreEqual(WaysPlace.HandShare, WaysPlace.HandShareAt(HollowWays.ToHall(WaysPlace.Aboard)), 1e-5f);
        Assert.Greater(WaysPlace.HandShareAt(HollowWays.ToHall(new Vector3(316f, 1.5f, -45f))), 0.7f);
    }

    [Test]
    public void TheStonesPatternsRepeatWithoutASeam()
    {
        foreach (CavePatterns.Sheet sheet in Enum.GetValues(typeof(CavePatterns.Sheet)))
        {
            var px = CavePatterns.Made(sheet, 128);
            float Step(int a, int b) => Enumerable.Range(0, 128).Average(j => (float)Math.Abs(px[j * 128 + a].b - px[j * 128 + b].b));
            Assert.Less(Step(127, 0), 2.5f * Enumerable.Range(20, 40).Average(i => Step(i, i + 1)) + 2f, sheet.ToString());
        }
    }
}

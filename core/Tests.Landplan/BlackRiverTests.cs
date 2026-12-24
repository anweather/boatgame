// The way into the mountain on one's own raft: the current, the raft's touch on rock, how long before each danger its sign is there; that it can be gone in eight to twelve minutes and by nobody in fewer than the river takes, that one can stop, tie up, go wrong and come back, that the fall kills nobody and leads out on foot, and that nothing here runs into the way on foot.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BlackRiverTests
{
    static readonly Lazy<PassageRock> Rock = new(() => new PassageRock(BlackRiver.Make()));
    static readonly Lazy<RiverRun> Run = new(() => new RiverRun(Rock.Value, BlackRiver.Rivers));

    static RiverCrew Crew(Vector3 at, float yaw)
    {
        var raft = new RiverRaft(Run.Value, at, yaw);
        return new RiverCrew(raft, new RiverLamp(), new Vector3(0f, 0f, -0.6f)) { yaw = yaw };
    }

    static RiverCrew AtTheCove() => Crew(BlackRiver.Begin, 1.5f);

    static RiverCrew On(string arm, float along, float aside = 0f)
    {
        var a = Run.Value.arms[Run.Value.ArmNamed(arm)];
        float sum = 0f;
        for (int i = 1; i < a.points.Length; i++)
        {
            var from = a.points[i - 1].at;
            var to = a.points[i].at;
            float m = new Vector2(to.x - from.x, to.z - from.z).magnitude;
            if (sum + m < along) { sum += m; continue; }
            var way = new Vector2(to.x - from.x, to.z - from.z) / m;
            var at = Vector3.Lerp(from, to, (along - sum) / m) + new Vector3(way.y, 0f, -way.x) * aside + Vector3.up * a.points[i].deep;
            var crew = Crew(at, Mathf.Atan2(way.x, way.y));
            crew.raft.mast = 0f;
            return crew;
        }
        throw new ArgumentException(arm);
    }

    static float Drift(RiverCrew crew, Func<RiverCrew, bool> until, float most, Func<RiverCrew, float, BodyAsks> asks = null, Action<RiverCrew, float> each = null, float dt = 1f / 30f)
    {
        float time = 0f;
        while (time < most && !until(crew))
        {
            crew.Step(dt, asks?.Invoke(crew, dt) ?? new BodyAsks { yaw = crew.yaw });
            crew.raft.Step(dt);
            each?.Invoke(crew, time);
            time += dt;
        }
        return time;
    }

    static string Place(RiverCrew c) => Run.Value.At(c.raft.at.x, c.raft.at.y, c.raft.at.z, out var here) ? $"{Run.Value.arms[here.passage].name} {here.along:0} of {Run.Value.LongOf(here.passage):0}, off {here.off:0.0} of {here.half:0.0}, {c.raft.at}, v {c.raft.vel.magnitude:0.00}, {c.does}" : $"{c.raft.at}";

    [Test, Category("Smoke")]
    public void TheWholeWayIsGoneInEightToTwelveMinutes()
    {
        var crew = AtTheCove();
        var pilot = new RiverPilot(crew, BlackRiver.RightWay);
        string was = "";
        float hardest = 0f, still = 0f;
        var last = crew.raft.at;
        bool dark = false;
        float time = Drift(crew, _ => pilot.ends, 900f, (_, dt) => pilot.Asks(dt), (c, t) =>
        {
            string at = pilot.through[Math.Min(pilot.leg, pilot.through.Length - 1)];
            if (at != was) TestContext.Out?.WriteLine($"{t:0} s: {Place(c)}");
            was = at;
            dark |= !c.lamp.lit;
            hardest = Math.Max(hardest, c.raft.knocked);
            if (c.raft.at.x > 334f) Assert.Greater(c.high, 1.6f, $"nobody stoops under the open hall: {Place(c)}");
            if (Vector3.Distance(last, c.raft.at) > 0.5f) (last, still) = (c.raft.at, 0f);
            still += 1f / 30f;
            Assert.Less(still, 25f, $"stuck at {t:0} s: {Place(c)}");
        });
        TestContext.Out?.WriteLine($"{time:0} s, hardest knock {hardest:0.00}, {Place(crew)}");
        Assert.That(time, Is.InRange(480f, 720f));
        Assert.IsFalse(crew.raft.mastBroken);
        Assert.IsTrue(dark, "the last wave put the lamp out");
        Assert.IsTrue(crew.lamp.lit, "and it was lit again");
    }

    [Test]
    public void WhoeverDoesNothingIsTakenInLosesTheMastAndGoesOverTheFallUnhurt()
    {
        var crew = AtTheCove();
        float time = Drift(crew, c => c.raft.over && c.where == RiverWhere.Ashore, 1500f, (c, _) => c.raft.over ? Swim(c, new Vector3(171f, -4f, -34f)) : new BodyAsks { yaw = 1.5f });
        TestContext.Out?.WriteLine($"{time:0} s, {Place(crew)}, feet {crew.Feet}");
        Assert.IsTrue(crew.raft.mastBroken && crew.raft.half && crew.lamp.lost, Place(crew));
        Assert.AreEqual(RiverWhere.Ashore, crew.where);
        Assert.AreEqual(0, crew.body.washed);
        Assert.AreEqual(0f, crew.body.hurt);
    }

    static BodyAsks Swim(RiverCrew c, Vector3 to)
    {
        var way = to - c.body.at;
        return new BodyAsks { yaw = Mathf.Atan2(way.x, way.z), pitch = c.body.under ? 0.8f : 0f, ahead = 1f };
    }

    [Test]
    public void FromThePoolUnderTheFallOneWalksToTheStillPoolAndOnToTheLedge()
    {
        var rock = Rock.Value;
        var w = new PassageWalker(rock, new PassageBody(rock, new Vector3(170f, -4f, -34f)) { torch = true });
        w.Through(BlackRiver.OnFoot, false).To(257f, -5f, 8f).Through("the way up under the arch", false).To(249f, 0.8f, 146f).To(243f, 0.8f, 147.5f).Through("the wide way", true).Through("the low arch", false).Through("the chimney", false).Through("the upper chimney", false).Through("the breathing crack", false).Through("the glow", false);
        float time = 0f, still = 0f;
        var was = w.body.at;
        while (!w.Done)
        {
            w.body.Step(1f / 30f, w.Asks(1f / 30f));
            time += 1f / 30f;
            still = Vector3.Distance(was, w.body.at) > 0.25f ? 0f : still + 1f / 30f;
            if (still == 0f) was = w.body.at;
            Assert.Less(still, 9f, $"stuck at {w.body.at} on the way to {w.way[Math.Min(w.next, w.way.Count - 1)]}, {w.next} of {w.way.Count}");
        }
        TestContext.Out?.WriteLine($"{time:0} s to the ledge");
        foreach (var mark in rock.net.marks.Where(m => m.mark == CaveMark.Torches && m.at.y < -3f))
            Assert.IsTrue(rock.WaterAt(mark.at.x, mark.at.y, mark.at.z) <= mark.at.y, $"torches in the water at {mark.at}");
        Assert.AreEqual(0, w.body.washed);
    }

    [Test]
    public void WhoeverOnlyStandsAndLooksIsAtTheMouthWithinFiftySecondsAndComesRoundTheFirstBendUnhurt()
    {
        var crew = Crew(BlackRiver.Begin, 1.1f);
        crew.raft.mast = 0f;
        Assert.Greater(crew.raft.vel.magnitude, 0.2f, "one feels the pull at once");
        float mouth = Drift(crew, c => c.raft.at.x > -61f, 120f), hardest = 0f, beside = 0f;
        float bend = Drift(crew, c => c.raft.at.x > 0f, 160f, null, (c, _) =>
        {
            hardest = Math.Max(hardest, c.raft.knocked);
            if (c.raft.scrapes > 0.2f) beside += 1f / 30f;
        });
        TestContext.Out?.WriteLine($"at the mouth after {mouth:0} s, round the bend {bend:0} s later, hardest {hardest:0.00}, beside the wall {beside:0.0} s");
        Assert.Less(mouth, 50f);
        Assert.Less(hardest, 0.5f);
        Assert.Less(beside, 3f);
    }

    [Test]
    public void EveryDangerHasItsSignsLongBefore()
    {
        foreach (var danger in BlackRiver.Dangers)
        {
            var kinds = BlackRiver.Signs.Where(s => s.of == danger.name).ToList();
            Assert.GreaterOrEqual(kinds.Select(s => s.kind).Distinct().Count(), 2, danger.name);
            foreach (var sign in kinds) Assert.Less(sign.from, danger.at, $"{danger.name}: {sign.kind}");
            float first = kinds.Min(s => s.from), time = Seconds(danger.way, first, danger.at);
            TestContext.Out?.WriteLine($"{danger.name}: the first sign {time:0} s before, by the current alone ({string.Join(", ", kinds.Select(s => $"{s.kind} {Seconds(danger.way, s.from, danger.at):0}"))})");
            Assert.Greater(time, danger.name == "the last wave" ? 8f : 20f, danger.name);
            Assert.GreaterOrEqual(kinds.Count(s => Seconds(danger.way, s.from, danger.at) > (danger.name == "the last wave" ? 6f : 9f)), 2, danger.name);
        }
    }

    static float Seconds(string way, float from, float to)
    {
        int arm = Run.Value.ArmNamed(way);
        var points = Run.Value.arms[arm].points;
        float sum = 0f, on = 0f;
        if (from < 0f)
        {
            int before = way == BlackRiver.Loud ? Run.Value.ArmNamed("the bay") : way == "the race" ? Run.Value.ArmNamed(BlackRiver.Quiet) : Run.Value.ArmNamed(BlackRiver.Main);
            sum = Seconds(Run.Value.arms[before].name, Run.Value.LongOf(before) + from, Run.Value.LongOf(before));
        }
        for (int i = 1; i < points.Length; i++)
        {
            float m = new Vector2(points[i].at.x - points[i - 1].at.x, points[i].at.z - points[i - 1].at.z).magnitude;
            if (on >= from && on < to) sum += m / (Run.Value.arms[arm].flow / (points[i].wide * points[i].deep * RiverRun.Shape) * RiverRun.Middle);
            on += m;
        }
        return sum;
    }

    [Test]
    public void InTheCoveOnePolesBackForAWhileAndThenNot()
    {
        BodyAsks Back(RiverCrew c, float _)
        {
            bool has = c.Has(RiverHeld.Pole);
            return new BodyAsks { yaw = -Mathf.PI * 0.5f, pitch = has ? 0f : -1.1f, ahead = has ? 1f : 0f, left = has, right = has };
        }
        RiverCrew At(float along)
        {
            var c = On(BlackRiver.Main, along);
            c.left = c.right = RiverHeld.Pole;
            c.polesFree = false;
            return c;
        }
        var early = At(56f);
        float from = early.raft.at.x;
        Drift(early, _ => false, 40f, Back);
        Assert.Less(early.raft.at.x, from - 1.5f, Place(early));
        var late = At(76f);
        late.raft.vel = Run.Value.Current(late.raft.at.x, late.raft.at.y, late.raft.at.z);
        Drift(late, _ => false, 25f, Back);
        Assert.Greater(late.raft.at.x, -62f, Place(late));
    }

    [Test]
    public void TheCurrentIsSlowWhereItIsWideAndQuickWhereItIsNarrow()
    {
        var run = Run.Value;
        float At(float x, float y, float z) => run.Current(x, y, z).magnitude;
        float glass = At(20f, 3.6f, -127f), throat = At(-28f, 3.8f, -98f), race = At(192f, 1.85f, -104f), rain = At(246f, 0.43f, -84.5f), cove = At(-104f, 4f, -96f), low = At(60f, 3.55f, -115.5f);
        TestContext.Out?.WriteLine($"cove {cove:0.00}, throat {throat:0.00}, glass {glass:0.00}, low {low:0.00}, race {race:0.00}, rain {rain:0.00}");
        Assert.Less(cove, 0.3f);
        Assert.Less(glass, 0.5f);
        Assert.Less(rain, 0.25f);
        Assert.Greater(throat, 1f);
        Assert.Greater(race, 2f);
        Assert.Greater(run.Current(-80f, 4f, -99f).y, 0.05f, "what floats beside the stream is drawn in");
        Assert.Less(Vector2.Dot(run.Current(20f, 3.6f, -108f), new Vector2(1f, 0f)), 0.05f, "and by the shore it stands or turns back");
    }

    [Test]
    public void PastTheBeachTheRaftNeverStandsInRockAndNeverStopsForGood()
    {
        for (int seed = 0; seed < 8; seed++)
        {
            var crew = On(seed % 2 == 0 ? BlackRiver.Quiet : "the race", (seed % 2 == 0 ? 14f : 2f) + seed, (seed % 3 - 1) * 1.2f);
            crew.raft.yaw += (seed - 4) * 0.5f;
            float worst = 1f;
            Drift(crew, c => c.raft.at.x > 226f, 420f, null, (c, _) =>
            {
                for (int k = 0; k < 4; k++)
                {
                    var p = c.raft.Out(k % 2 == 0 ? -0.9f : 0.9f, 0f, k / 2 == 0 ? -1.6f : 1.6f);
                    worst = Math.Min(worst, Rock.Value.Air(p.x, c.raft.at.y, p.z));
                }
            });
            Assert.Greater(worst, -0.35f, $"{seed}: {Place(crew)}");
            Assert.Greater(crew.raft.at.x, 226f, $"{seed}: {Place(crew)}");
        }
    }

    [Test]
    public void ThePostHoldsHerUnderTheLowRoofUntilHandsPressIt()
    {
        BodyAsks Press(RiverCrew c, float _) => new() { yaw = 1.3f, pitch = 0.6f, ahead = 1f, left = true, right = true };
        var idle = On("the low roof", 1f);
        int caught = 0;
        float alone = Drift(idle, c => c.raft.at.x > 72f, 400f, null, (c, _) => caught += c.raft.pinned ? 1 : 0);
        var hands = On("the low roof", 1f);
        int pinned = 0;
        bool lay = false;
        float helped = Drift(hands, c => c.raft.at.x > 72f, 400f, Press, (c, _) => { lay |= c.high < 0.75f; if (c.raft.pinned) pinned++; });
        TestContext.Out?.WriteLine($"alone {alone:0} s, by hands {helped:0} s, lay down {lay}, pinned {pinned} steps, alone {caught}; {Place(idle)}");
        Assert.IsTrue(lay);
        Assert.Less(helped, 60f);
        Assert.Greater(caught, 60);
        Assert.Greater(alone, helped * 1.4f);
    }

    [Test]
    public void OneCanLandTieUpAndCastOffAtEveryLanding()
    {
        foreach (var landing in BlackRiver.Landings)
        {
            var body = new PassageBody(Rock.Value, landing.at + Vector3.up * 0.2f);
            body.Step(1.5f, new BodyAsks());
            Assert.IsTrue(body.grounded && !body.swims && Vector3.Distance(body.at, landing.at) < 0.9f, $"{landing.name}: {body.at}");
            float horn = Rock.Value.Air(landing.horn.x, landing.horn.y, landing.horn.z);
            Assert.That(horn, Is.InRange(0.05f, 2.2f), landing.name);
            float level = Run.Value.Level(landing.at.x, landing.at.y, landing.at.z);
            Assert.That(landing.at.y - level, Is.InRange(0.05f, 1.2f), $"{landing.name} over the water");
        }
        foreach (bool tied in new[] { true, false })
        {
            var crew = On(BlackRiver.Loud, 13f);
            crew.raft.tied = tied;
            crew.raft.horn = BlackRiver.Landings[2].horn;
            Drift(crew, c => c.raft.falls > 0f, 150f);
            Assert.AreEqual(!tied, crew.raft.falls > 0f, Place(crew));
        }
    }

    [Test]
    public void ByTheLongLineOneComesBackOutOfTheLoudArm()
    {
        var crew = On(BlackRiver.Loud, 16f);
        crew.raft.vel = Run.Value.Current(crew.raft.at.x, crew.raft.at.y, crew.raft.at.z);
        bool held = false;
        BodyAsks Back(RiverCrew c, float _)
        {
            var way = BlackRiver.LineFrom - BlackRiver.LineTo;
            return new BodyAsks { yaw = Mathf.Atan2(way.x, way.z), pitch = 0f, ahead = 1f, left = true, right = true };
        }
        float time = Drift(crew, c => c.raft.falls > 0f || c.raft.at.z < -79f, 200f, Back, (c, _) => held |= c.does == RiverDoes.HoldsTheLine);
        TestContext.Out?.WriteLine($"{time:0} s, {Place(crew)}");
        Assert.IsTrue(held);
        Assert.IsFalse(crew.raft.falls > 0f || crew.raft.over, Place(crew));
        Assert.Less(crew.raft.at.z, -78.9f, Place(crew));
    }

    [Test]
    public void TheLampHeldHighIsNotPutOutByTheLastWave()
    {
        var crew = On("the race", 48f);
        crew.right = RiverHeld.Lamp;
        crew.lamp.holder = crew;
        crew.lamp.hangs = false;
        Drift(crew, c => c.raft.at.x > 228f, 120f);
        Assert.IsTrue(crew.lamp.lit, Place(crew));
        var low = On("the race", 48f);
        Drift(low, c => c.raft.at.x > 228f, 120f);
        Assert.IsFalse(low.lamp.lit, Place(low));
    }

    [Test]
    public void TheRiverNeverBreaksIntoTheWayOnFoot()
    {
        var net = Rock.Value.net;
        var mine = BlackRiver.Rivers.Append(BlackRiver.OnFoot).Append("the way up under the arch").ToArray();
        foreach (string name in mine)
            foreach (var other in net.passages.Where(p => !mine.Contains(p.name)))
                foreach (var p in net.Named(name).points)
                    foreach (var q in other.points)
                    {
                        if (name == "the way up under the arch" && other.name == "the wide way" && p.at.z > 135f || p.at.x > 318f) continue;
                        float flat = new Vector2(p.at.x - q.at.x, p.at.z - q.at.z).magnitude, up = Math.Max(p.at.y - q.at.y - q.high, q.at.y - p.at.y - p.high);
                        Assert.IsTrue(flat > (p.wide + q.wide) * 0.6f + 0.7f || up > 0.8f, $"{name} and {other.name} at {p.at}");
                    }
    }

    [Test]
    public void ItComesOutOfTheRockBehindItsPillarAtTheLakesHeight()
    {
        var last = Rock.Value.net.Named("the last water").points;
        var mouth = HollowWayIn.InTheHall(new Vector3(326f, BlackRiver.Lake, -38.6f));
        var pillar = new Vector2(-22f, -72f) - new Vector2(mouth.x, mouth.z);
        var goes = HollowWayIn.InTheHall(last[^1].at) - HollowWayIn.InTheHall(last[^5].at);
        TestContext.Out?.WriteLine($"out at {mouth}, the pillar {pillar.magnitude:0} m off");
        Assert.That(pillar.magnitude, Is.InRange(15f, 45f));
        Assert.Greater(Vector2.Dot(pillar.normalized, new Vector2(goes.x, goes.z).normalized), 0.8f, "the pillar stands before one");
    }
}

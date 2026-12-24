// A raft on the sand (#1705, -pulled-up): heaved by one or two up a plain beach she comes in tugs, drops, and lies still through anything until hands take her down; left half in the water she knocks and slips a hand's breadth a wave for a minute before the sea has her, dry or on the waking cay never; and round every wild island of three worlds the way she goes stays off the land, ends on dry sand that can be walked to, and is short enough.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PulledUpTests
{
    const float Dt = 0.02f, Slope = 1f / 6f;
    static readonly BoatDesign raft = BoatDesign.Raft;
    static float time;

    static float Beach(Vector2 p) => p.y * Slope;

    static PulledUp.Sand Calm(float waves = 0f, System.Func<Vector2, bool> blocked = null) =>
        new(Beach, p => Mathf.Max(waves * Mathf.Sin(time * 2f * Mathf.PI / 5f), -5f), 0f, raft.depth - 0.09f, blocked);

    static Vector3 Landed(float middle = 0f) => new(0f, Mathf.Max(Beach(new Vector2(0f, middle)), -0.09f) + raft.depth, middle);

    static (float seconds, float metres, PulledUp rules) Heave(int people, Vector2 way, PulledUp rules, Vector3 from, float most = 60f)
    {
        time = 0f;
        var at = from;
        for (float t = 0f; t < most; t += Dt, time += Dt)
        {
            rules.Step(at, Quaternion.identity, people, way, Calm(), Dt);
            if (!rules.Kinematic) return (t, (at - from).magnitude, rules);
            at = rules.At;
            if (rules.Now == PulledUp.Lies.Up && rules.Thuds > 0 && way.y > 0f) return (t, (at - from).magnitude, rules);
        }
        return (-1f, (at - from).magnitude, rules);
    }

    [Test]
    public void OneHeavesHerUpInAFewSecondsAndTwoInHalfTheTime()
    {
        var one = Heave(1, Vector2.up, new PulledUp(raft), Landed());
        var two = Heave(2, Vector2.up, new PulledUp(raft), Landed());
        TestContext.Out?.WriteLine($"one {one.seconds:0.0} s, {one.metres:0.0} m, {one.rules.Tugs} tugs; two {two.seconds:0.0} s");
        Assert.That(one.seconds, Is.InRange(4f, 14f));
        Assert.That(two.seconds / one.seconds, Is.InRange(0.35f, 0.7f));
        Assert.AreEqual(1, one.rules.Thuds, "she drops once and the hands let go");
        Assert.Greater(Beach(new Vector2(0f, one.rules.At.z - 2f)), PulledUp.Clear - 0.01f, "her lower end is clear of the wash");
    }

    [Test]
    public void AskedEveryStepHowHighSheFloatsSheIsCutAgainOnlyForANewWeight()
    {
        var rules = new PulledUp(raft);
        var water = BoatFireTests.WaterOf(raft);
        float high = rules.Floats(water, raft.mass);
        Assert.AreEqual(water.Afloat(raft.mass), high);
        water.Step(new PlainBody { mass = raft.mass, position = Vector3.up * high }, new OpenSea(new SeaWaves()), true, Dt);
        int wet = water.PieceCount;
        Assert.Greater(wet, 0);
        Assert.AreEqual(high, rules.Floats(water, raft.mass + PulledUp.SameWeight));
        Assert.AreEqual(wet, water.PieceCount, "she was cut again, and what the last step found of her in the water is gone");
        Assert.AreEqual(high, water.Afloat(raft.mass + PulledUp.SameWeight), 1e-3f, "the weight taken for the same floats her as high, to the millimetre");
        Assert.Less(rules.Floats(water, raft.mass + 80f), high - 5e-3f, "somebody stepped aboard");
    }

    [Test]
    public void PulledUpSheDoesNotMoveInAnySeaUntilHandsTakeHerDown()
    {
        var up = Heave(1, Vector2.up, new PulledUp(raft), Landed()).rules;
        var lay = (up.At, up.Turned);
        for (int i = 0; i < 20000; i++, time += Dt) up.Step(up.At, up.Turned, 0, Vector2.zero, Calm(4f), Dt);
        Assert.AreEqual(lay, (up.At, up.Turned));
        Assert.Less(up.Wet, 0.5f, "her logs dry");
        int before = up.Tugs;
        var down = Heave(1, Vector2.down, up, up.At);
        Assert.AreEqual(PulledUp.Lies.Free, up.Now, "she floats, and the sea has her as any boat");
        Assert.Greater(down.seconds, 0f);
        Assert.Less(up.Tugs - before, 12);
    }

    [Test]
    public void LyingUpAlreadySheCanBeMovedAlongTheBeachWithoutDroppingAtEveryTug()
    {
        var up = Heave(1, Vector2.up, new PulledUp(raft), Landed()).rules;
        float from = up.At.x;
        for (float t = 0f; t < 8f; t += Dt) up.Step(up.At, up.Turned, 1, Vector2.right, Calm(), Dt);
        Assert.AreEqual(1, up.Thuds);
        Assert.Greater(up.At.x - from, 2f);
        for (float t = 0f; t < 2f; t += Dt) up.Step(up.At, up.Turned, 0, Vector2.zero, Calm(), Dt);
        Assert.AreEqual(PulledUp.Lies.Up, up.Now);
    }

    [Test]
    public void SavedAndLoadedSheLiesWhereSheLay()
    {
        var up = Heave(1, Vector2.up, new PulledUp(raft), Landed()).rules;
        var loaded = new PulledUp(raft);
        loaded.Lay(up.Now, up.At, up.Turned);
        for (int i = 0; i < 500; i++) loaded.Step(loaded.At, loaded.Turned, 0, Vector2.zero, Calm(3f), Dt);
        Assert.AreEqual((up.At, up.Turned, PulledUp.Lies.Up), (loaded.At, loaded.Turned, loaded.Now));
    }

    [Test]
    public void WetLogsAreHeavierDownhillIsEasierAndATreeStopsHer()
    {
        Assert.Less(PulledUp.StrideFor(1, 1f, 0.15f), PulledUp.StrideFor(1, 0f, 0.15f));
        Assert.Greater(PulledUp.StrideFor(1, 1f, -0.15f), PulledUp.StrideFor(1, 1f, 0.15f) * 1.5f);
        Assert.AreEqual(PulledUp.StrideFor(2, 0f, 0f), PulledUp.StrideFor(5, 0f, 0f), "no more than two find room for their hands");
        var rules = new PulledUp(raft);
        for (int i = 0; i < 200; i++) rules.Step(Landed(), Quaternion.identity, 1, Vector2.up, Calm(0f, _ => true), Dt);
        Assert.AreEqual(0, rules.Tugs);
        Assert.IsFalse(PulledUp.Can(BoatDesign.Ship) || PulledUp.Can(BoatDesign.Canoe));
    }

    static (float knock, float taken, float slipped, int knocks) Left(float waves, bool never, float minutes)
    {
        var rules = new PulledUp(raft);
        var at = Landed(0.5f);
        var from = at;
        var going = Vector3.zero;
        time = 0f;
        float knock = -1f;
        for (; time < minutes * 60f; time += Dt)
        {
            rules.Step(at, Quaternion.identity, 0, Vector2.zero, Calm(waves), Dt);
            var (push, _) = rules.HalfIn(at, Quaternion.identity, going, 0f, true, true, never, Calm(waves), Dt);
            if (knock < 0f && rules.Knocks > 0) knock = time;
            if (rules.Now == PulledUp.Lies.Taken) return (knock, time, (at - from).magnitude, rules.Knocks);
            going += push * Dt;
            at += going * Dt;
        }
        return (knock, -1f, (at - from).magnitude, rules.Knocks);
    }

    [Test]
    public void HalfInTheWaterSheWarnsForAMinuteBeforeTheSeaHasHer()
    {
        var left = Left(0.3f, false, 10f);
        TestContext.Out?.WriteLine($"first knock {left.knock:0} s, taken {left.taken:0} s, slipped {left.slipped:0.0} m in {left.knocks} knocks");
        Assert.That(left.knock, Is.InRange(0f, 10f));
        Assert.GreaterOrEqual(left.taken - left.knock, PulledUp.WarnsFor - 0.1f);
        Assert.GreaterOrEqual(left.knocks, PulledUp.WarnsWaves);
        Assert.That(left.slipped / left.knocks, Is.InRange(0.05f, 0.13f), "a hand's breadth a wave");
    }

    [Test]
    public void DryOrOnTheWakingCayTheSeaNeverHasHer()
    {
        Assert.AreEqual((-1f, -1f, 0), (Left(0f, false, 5f).knock, Left(0f, false, 5f).taken, Left(0f, false, 5f).knocks));
        var cay = Left(0.3f, true, 20f);
        Assert.Less(cay.taken, 0f);
        Assert.Greater(cay.knocks, 100, "it is seen and heard there");
        Assert.Less(cay.slipped, PulledUp.NeverPast + 0.15f);
    }

    [Test]
    public void HeavedToTheWaterSheTakesHerStoneAlongAndTheTugsKeepTheirPace()
    {
        var post = new Vector3(0f, 0.6f, 0f);
        Assert.AreEqual(new Vector3(0f, 0.15f, 2f), PulledUp.StoneFollows(new Vector3(0f, 0.15f, 2f), post, 3f, _ => 0f), "slack, it lies");
        var after = PulledUp.StoneFollows(new Vector3(0f, 0.15f, 8f), post, 3f, _ => 0f);
        Assert.AreEqual(3f, (after - post).magnitude, 0.02f);
        var rules = new PulledUp(raft);
        time = 0f;
        for (; time < 20f; time += Dt) rules.Step(Landed(-1.2f), Quaternion.identity, 1, Vector2.down, Calm(0.3f), Dt);
        Assert.LessOrEqual(rules.Tugs, 21, "no more than one a second where she only just floats");
    }

    [Test]
    public void AfloatTheHandsHoldHerAndLetGoAloneSheSetsOffRoundTheIsland()
    {
        var rules = new PulledUp(raft);
        var off = Landed(-20f);
        Assert.Less(rules.Step(off, Quaternion.identity, 1, Vector2.zero, Calm(), Dt, new Vector3(0f, 0f, -1f)).z * -1f, -100f, "held, she is stopped");
        var led = rules.Step(off, Quaternion.identity, 2, Vector2.up, Calm(), Dt, new Vector3(0f, 0f, PulledUp.Wading));
        Assert.AreEqual(0f, led.magnitude, 1e-3f, "led no faster than one wades");
        bool Goes(bool alone, bool aground, bool swims, float seconds)
        {
            bool goes = false;
            for (float t = 0f; t < seconds; t += Dt) goes |= rules.GoesRound(alone, aground, swims, Vector2.zero, Calm(), Dt);
            return goes;
        }
        Assert.IsFalse(Goes(false, false, false, 100f), "aboard, held, or at her stone");
        Assert.IsFalse(Goes(true, true, false, 100f), "on the sand");
        Assert.IsFalse(Goes(true, false, true, 100f), "a swimmer is after her");
        Assert.IsFalse(Goes(true, false, false, PulledUp.SetsOff - 1f));
        Assert.IsTrue(Goes(true, false, false, 2f));
    }

    [Test]
    public void TheHandsTellAHeaveFromAClimbAboard()
    {
        var two = new TwoHandsOn();
        Assert.AreEqual(TwoHandsOn.Does.Nothing, two.Step(true, false, true, true, 0.02f));
        Assert.AreEqual(TwoHandsOn.Does.Heaves, two.Step(true, true, true, true, 0.1f));
        two.Spend();
        Assert.AreEqual(TwoHandsOn.Does.Nothing, two.Step(true, true, false, true, 1f), "both must open first");
        two.Step(false, false, false, true, 0.02f);
        two.Step(false, true, true, true, 0.02f);
        Assert.AreEqual(TwoHandsOn.Does.Boards, two.Step(false, false, false, true, 0.02f), "a tap climbs aboard");
        two.Step(false, false, false, true, 0.02f);
        two.Step(false, true, true, true, 0.02f);
        Assert.AreEqual(TwoHandsOn.Does.Boards, two.Step(false, true, false, true, TwoHandsOn.Together), "so does one hand held");
        two.Step(false, false, false, true, 0.02f);
        Assert.AreEqual(TwoHandsOn.Does.Nothing, two.Step(true, true, true, false, 0.02f), "not looking at her");
        Assert.AreEqual(TwoHandsOn.Does.Heaves, two.Step(true, true, true, true, 0.02f));
        Assert.AreEqual(TwoHandsOn.Does.Boards, two.Step(true, false, false, true, 0.02f, true), "launched, one lets one hand go and climbs aboard");
        two.Step(false, false, false, true, 0.02f);
        two.Step(true, true, true, true, 0.02f);
        Assert.AreEqual(TwoHandsOn.Does.Nothing, two.Step(true, false, false, true, 0.02f), "on the sand one only lets go");
    }

    [Test]
    public void RoundEveryWildIslandSheComesToSandThatCanBeWalkedTo([Values(1, 2, 3)] int seed)
    {
        var plans = new List<IslandPlan>();
        IslandPlan.Near(seed, World.HomeCentre, 30000f, plans);
        plans = plans.Where(p => p.kind is IslandKind.High or IslandKind.Cay).Take(16).ToList();
        int asked = 0, elsewhere = 0, dry = 0;
        float longest = 0f;
        foreach (var plan in plans)
        {
            var shore = RaftRound.ShoreOf(plan, 0f);
            for (int k = 0; k < shore.Length; k += 60)
            {
                if (!shore[k].sand) continue;
                var from = shore[k].edge + shore[k].way * 12f;
                var round = RaftRound.From(plan, from, Vector2.zero);
                asked++;
                longest = Mathf.Max(longest, round.Takes);
                if (round.Walk > 0f) elsewhere++;
                if (plan.Height(round.Ends) > 0.6f) dry++;
                Assert.Less((round.After(0f).at - from).magnitude, 0.01f, "from where she was");
                Assert.IsTrue(round.After(round.Takes).there && round.After(round.Takes).at == round.Ends);
                for (float t = 0f; t < round.Takes; t += 2f)
                    Assert.Less((round.After(t + 2f).at - round.After(t).at).magnitude, 6f, "she goes, she does not jump");
                for (float t = 0f; t < round.Takes * 0.8f; t += 5f) Assert.Less(plan.Height(round.After(t).at), 2f);
            }
        }
        TestContext.Out?.WriteLine($"seed {seed}: {asked} asked, {elsewhere} elsewhere, {dry} dry, longest {longest:0} s");
        Assert.Greater(asked, 10);
        Assert.AreEqual(asked, dry);
        Assert.LessOrEqual(longest, RaftRound.MostTime);
        Assert.Greater(elsewhere, asked * 6 / 10);
    }

    [Test]
    public void AfloatOrSailedNobodyAsksWhereTheSandIs()
    {
        int asked = 0;
        var sand = new PulledUp.Sand(p => { asked++; return Beach(p); }, _ => 0f, 0f, raft.depth - 0.09f);
        var rules = new PulledUp(raft);
        foreach (var at in new[] { Landed(-20f), Landed(-1.2f), Landed(3f) })
        {
            rules.Step(at, Quaternion.identity, 0, Vector2.zero, sand, Dt);
            rules.HalfIn(at, Quaternion.identity, Vector3.zero, 0f, false, true, false, sand, Dt);
            rules.GoesRound(true, false, false, Vector2.zero, sand, Dt);
        }
        Assert.AreEqual(0, asked, "with no hand on her the ground under her changes nothing");
        Assert.AreEqual((PulledUp.Lies.Free, 1f), (rules.Now, rules.Wet));
        rules.Lay(PulledUp.Lies.Taken, Landed(-20f), Quaternion.identity);
        Assert.IsTrue(rules.GoesRound(true, true, false, new Vector2(0f, -20f), sand, Dt), "taken into deep water she goes round at once");
        Assert.AreEqual(1, asked);
        rules.Lay(PulledUp.Lies.Taken, Landed(-2f), Quaternion.identity);
        Assert.IsFalse(rules.GoesRound(true, true, false, new Vector2(0f, -2f), sand, Dt), "but not from the shallows");
    }
}

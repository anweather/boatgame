using NUnit.Framework;
using UnityEngine;

// The way down under a wing of sailcloth in play (WingFlight, WingDay): the same at any frame rate, a leap with no wind that still flies, a pilot who does what the drops say and comes down beside the raft, a storm and a night that frighten and never kill, the nets over the cloud and the trees under it, a beach one stands on, and eyes that come level.
public class WingFlightTests
{
    const float Lip = 2245f, West = -Mathf.PI / 2f;

    static WingDay Day(float hour = 17f) => new() { hour = hour, wind = new Vector2(2f, 1f), overcast = 0.95f, humidity = 0.6f, wall = new Vector2(30f, 111f), intoWall = Vector2.right, mountain = new Vector2(400f, 560f), reach = 2700f };

    static WingFlight Leapt(WingDay day, float pace = 5.5f, float from = Lip, float land = float.MinValue)
    {
        var f = new WingFlight(new Vector3(22f, from, 111f), West, pace, day.Air);
        f.surface = (x, z) => Mathf.Max(0f, land);
        f.water = (x, z) => land <= 0f;
        f.rock = (a, b) => b.x > 40f;
        f.clear = WingDay.Sees(day.hour);
        return f;
    }

    static float Down(WingFlight f, System.Func<WingFlight, float, WingWish> wish, float dt = 1f / 60f, float most = 1800f)
    {
        float t = 0f;
        for (; t < most && f.Flies; t += dt) f.Goes(dt, wish(f, dt));
        return t;
    }

    static WingWish Easy(WingFlight f, float dt) => new(Vector2.zero, f.wing.heading, 2);

    [Test]
    public void TheWayIsTheSameAtAnyFrameRate()
    {
        Vector3 At(float dt)
        {
            var f = Leapt(Day());
            Down(f, (g, _) => new WingWish(new Vector2(g.Aloft < 20f ? 0f : g.Aloft < 26f ? 0.6f : 0f, 0.4f), g.wing.heading, 2), dt, 90f);
            return f.wing.at;
        }
        var often = At(1f / 144f);
        foreach (float dt in new[] { 1f / 60f, 1f / 30f, 1f / 20f }) Assert.Less((At(dt) - often).magnitude, 40f, $"{1f / dt:0} pictures a second");
    }

    [Test]
    public void WithNoWindAndAtAWalkTheLeapStillFlies()
    {
        var day = Day(3f);
        day.wind = Vector2.zero;
        var f = Leapt(day, 1.5f);
        float worst = 0f;
        Down(f, (g, dt) =>
        {
            worst = Mathf.Max(worst, g.wing.sinks);
            return Easy(g, dt);
        }, most: 20f);
        Assert.Less(Lip - f.Feet.y, 90f, "it falls like a stone");
        Assert.Less(worst, 14f);
        Assert.Less(f.wing.sinks, 4f, "it has not caught the air");
    }

    [Test]
    public void WhoDoesWhatTheDropsSayComesDownByTheRaft([Values(12f, 17f, 21f)] float hour, [Values(1, 2, 3)] int seed)
    {
        var day = Day(hour);
        day.seed = seed;
        var raft = new Vector2(-4200f, 300f);
        var pilot = new WingPilot { to = raft };
        var f = Leapt(day);
        float took = Down(f, pilot.Wishes);
        TestContext.Out?.WriteLine($"{hour}, seed {seed}: {took / 60f:0.0} minutes, {(new Vector2(f.wing.at.x, f.wing.at.z) - raft).magnitude:0} m off, {f.Ended}");
        Assert.That(f.Ended, Is.EqualTo(WingComesDown.AlongTheWaves).Or.EqualTo(WingComesDown.Plunged));
        Assert.Less((new Vector2(f.wing.at.x, f.wing.at.z) - raft).magnitude, 600f);
        Assert.That(took, Is.InRange(360f, 1300f));
    }

    [Test]
    public void AStormShakesAndTurnsOneAndNeverKills([Values(1, 2, 3, 4)] int seed, [Values(false, true)] bool holds)
    {
        var day = Day(15f);
        (day.seed, day.storm, day.wind) = (seed, 1f, new Vector2(9f, -7f));
        var f = Leapt(day);
        float most = 0f, worst = 0f;
        Down(f, (g, dt) =>
        {
            most = Mathf.Max(most, Mathf.Abs(g.wing.bank));
            if (g.Aloft > 12f) worst = Mathf.Max(worst, g.wing.sinks);
            return holds ? new WingWish(new Vector2(Mathf.Clamp(-g.DropsRun * 2f, -1f, 1f), 0.2f), g.wing.heading, 2) : Easy(g, dt);
        });
        Assert.IsFalse(f.Flies, "it never came down");
        Assert.LessOrEqual(most, ClothWing.MostBank + 1e-3f);
        Assert.Less(worst, 13f, "faster down than a dive into water one swims away from");
        if (f.Ended == WingComesDown.InTheNets) Assert.Greater(f.OverTheSea, WingFlight.NetsOver);
    }

    [Test]
    public void OverTheCloudTheNetsHoldAndUnderItTheTreesDo()
    {
        foreach (bool over in new[] { true, false })
        {
            var day = Day();
            day.wind = Vector2.zero;
            var f = Leapt(day, 5f, over ? Lip : 600f);
            f.wing.heading = -West;
            f.rock = (a, b) => b.x > 60f;
            Down(f, Easy, most: 60f);
            Assert.AreEqual(over ? WingComesDown.InTheNets : WingComesDown.InTheTrees, f.Ended);
            var at = f.wing.at;
            f.Goes(1f, Easy(f, 1f));
            Assert.AreEqual(at, f.wing.at, "it goes on when it is over");
        }
    }

    [Test]
    public void WhoComesInGentlyStandsOnTheBeach()
    {
        var day = Day();
        (day.wind, day.overcast, day.reach) = (new Vector2(4f, 0f), 0f, 0f);
        var f = Leapt(day, 6f, 120f, 1.5f);
        var pilot = new WingPilot { to = new Vector2(-3000f, 111f), glides = true };
        Down(f, pilot.Wishes);
        Assert.AreEqual(WingComesDown.OnItsFeet, f.Ended);
        Assert.AreEqual(1.5f, f.Feet.y, 0.01f);
    }

    [Test]
    public void OneIsOnlyWetInTheCloudAndSeesLittle()
    {
        var f = Leapt(Day());
        bool white = false;
        Down(f, (g, dt) =>
        {
            if (g.OverTheSea > 2150f) Assert.Less(g.Wet, 0.01f);
            if (g.Within > 0.9f) (white, _) = (true, 0);
            if (g.Within > 0.9f) Assert.Less(g.Sees, 0.05f);
            return Easy(g, dt);
        });
        Assert.IsTrue(white, "there was no cloud");
        Assert.Less(f.Within, 0.01f);
    }

    [Test]
    public void TheEyesLeanWithTheWingAndStandLevelWithoutIt()
    {
        var f = Leapt(Day());
        var (look, up) = f.Eyes(West, 0f);
        Assert.Greater(up.y, 0.95f);
        Assert.Less(Vector3.Dot(look, up), 1e-4f);
        f.wing.bank = 0.5f;
        var (_, leant) = f.Eyes(West, 0f);
        var right = new Vector3(Mathf.Cos(West), 0f, -Mathf.Sin(West));
        Assert.Greater(Vector3.Dot(leant, right), 0.15f, "banked right, the head leans right");
        var (r, u, a) = f.Frame;
        Assert.Less(Mathf.Abs(Vector3.Dot(r, u)) + Mathf.Abs(Vector3.Dot(u, a)), 1e-4f);
    }

    [Test]
    public void NightSeesLessThanDayAndTheWallIsWarmTowardsEvening()
    {
        Assert.Less(WingDay.Sees(1f), 0.5f);
        Assert.AreEqual(1f, WingDay.Sees(12f), 0.01f);
        Assert.Greater(WingDay.Warm(17f), 0.95f);
        Assert.AreEqual(0f, WingDay.Warm(6f), 0.01f);
    }

    [Test]
    public void AWindOntoTheWallHoldsNobodyThereAndCarriesThemUnderTheCloud([Values(4f, 8f, 13f)] float blows)
    {
        var day = Day(12f);
        day.wind = new Vector2(blows, 0f);
        var f = Leapt(day);
        var pilot = new WingPilot { to = new Vector2(-3000f, -5000f), glides = true };
        f.rock = (a, b) => b.x > 40f && Mathf.Abs(b.z - 111f) < 600f;
        var x60 = Vector3.zero;
        Down(f, (g, dt) =>
        {
            if (g.Aloft < 60f) x60 = g.wing.at;
            return pilot.Wishes(g, dt);
        });
        Assert.Greater(new Vector2(x60.x - 22f, x60.z - 111f).magnitude, 350f, "a minute on it hangs before the wall");
        Assert.AreNotEqual(WingComesDown.InTheNets, f.Ended);
        Assert.Less(day.Air.Blows(new Vector3(-3000f, 2200f, 0f)).magnitude, 3.2f);
        Assert.Greater(day.Air.Blows(new Vector3(-3000f, 900f, 0f)).x, 6f);
    }

    [Test]
    public void AlongTheWavesComesToAnEndInAnyWind()
    {
        var day = Day();
        (day.wind, day.reach) = (new Vector2(-13f, 0f), 0f);
        var f = Leapt(day, 6f, 60f);
        Assert.Less(Down(f, new WingPilot { to = new Vector2(-9000f, 111f), glides = true }.Wishes, most: 300f), 120f);
    }
}

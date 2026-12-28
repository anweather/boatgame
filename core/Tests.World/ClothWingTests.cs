using System;
using NUnit.Framework;
using UnityEngine;

// The wing of sailcloth (ClothWing) and the air it flies in (WingAir), brief 334: its polar beside the real ones, what the bar does, how a turn is told by drops and ribbon, and that nobody ever falls out of the sky.
public class ClothWingTests
{
    const float Dt = 1f / 60f;

    static ClothWing Aloft(float fast = 11f) => new(new Vector3(0f, 1000f, 0f), 0f) { stage = WingStage.Aloft, fast = fast };

    static void Fly(ClothWing w, float seconds, float pull = 0f, float lean = 0f, int hands = 2, float tilts = 0f, float look = 0f, float sees = 0f, Action each = null)
    {
        for (int i = 0; i < seconds / Dt; i++)
        {
            w.Flies(Dt, pull, lean, look, hands, Vector3.zero, tilts, sees, 1000f, 1000f);
            each?.Invoke();
        }
    }

    static WingAir Air(float ground = -9999f, float thick = 0.4f) => new() { ground = (_, _) => ground, thick = (_, _) => thick, top = (_, _) => 1800f, floor = 1500f, wind = new Vector2(0f, 5f), seed = 3 };

    [Test]
    public void ItGlidesAsWingsOfClothAndCaneDid()
    {
        float best = 0f;
        for (float a = 2f; a < 30f; a += 0.25f) best = Mathf.Max(best, ClothWing.Glide(a));
        Assert.That(best, Is.InRange(4f, 5.2f));
        Assert.That(ClothWing.SteadySpeed(ClothWing.Eased, ClothWing.Body, 0f), Is.InRange(9f, 12f));
        Assert.That(ClothWing.SteadySink(ClothWing.Eased, ClothWing.Body, 0f), Is.InRange(1.9f, 2.6f));
    }

    [Test]
    public void LeftAloneItSettlesAtItsOwnSpeedAndSink()
    {
        var w = Aloft(14f);
        Fly(w, 60f);
        Assert.That(w.fast, Is.EqualTo(ClothWing.SteadySpeed(ClothWing.Eased, ClothWing.Body, 1000f)).Within(0.2f));
        Assert.That(w.sinks, Is.EqualTo(ClothWing.SteadySink(ClothWing.Eased, ClothWing.Body, 1000f)).Within(0.1f));
    }

    [Test]
    public void PulledInIsFastAndSteepPushedOutIsSlow()
    {
        ClothWing eased = Aloft(), pulled = Aloft(), pushed = Aloft();
        Fly(eased, 40f);
        Fly(pulled, 40f, 1f);
        Fly(pushed, 40f, -0.25f);
        Assert.That(pulled.fast, Is.GreaterThan(eased.fast + 3f));
        Assert.That(pulled.sinks, Is.GreaterThan(eased.sinks + 1.5f));
        Assert.That(pushed.fast, Is.LessThan(eased.fast - 0.5f));
    }

    [Test]
    public void TooSlowIsAMushAndNeverAFall()
    {
        var w = Aloft();
        float worst = 0f;
        Fly(w, 15f, -1f);
        Fly(w, 45f, -1f, each: () => worst = Mathf.Max(worst, w.sinks));
        Assert.That(ClothWing.Stalled(w.steep), Is.EqualTo(1f));
        Assert.That(w.Flutters, Is.GreaterThan(0.9f));
        Assert.That(worst, Is.InRange(4f, 7.5f));
    }

    [Test]
    public void EasingTheBarEndsAStallAndCostsHeight()
    {
        var w = Aloft();
        Fly(w, 12f, -1f);
        float high = w.at.y;
        Fly(w, 12f, 0.3f);
        Assert.That(ClothWing.Stalled(w.steep), Is.LessThan(0.01f));
        Assert.That(w.fast, Is.GreaterThan(10f));
        Assert.That(high - w.at.y, Is.InRange(15f, 90f));
    }

    [Test]
    public void ALeanToTheRightTurnsToTheRight()
    {
        var w = Aloft();
        Fly(w, 2f, 0f, 1f);
        Assert.That(w.bank, Is.InRange(0.3f, ClothWing.MostBank));
        Assert.That(w.heading, Is.GreaterThan(0.05f));
        Fly(w, 30f, 0f, 1f);
        Assert.That(w.bank, Is.LessThanOrEqualTo(ClothWing.MostBank));
    }

    [Test]
    public void DropsRunToTheLowSideAndTheRibbonToTheHighOne()
    {
        foreach (float side in new[] { -1f, 1f })
        {
            var w = Aloft();
            Fly(w, 2f, 0f, side);
            Fly(w, 2f);
            Assert.That(w.DropsRun * side, Is.GreaterThan(0.02f));
            Assert.That(w.RibbonTo * side, Is.LessThan(-0.05f));
        }
        var level = Aloft();
        Fly(level, 10f);
        Assert.That(level.DropsRun, Is.EqualTo(0f).Within(1e-4f));
    }

    [Test]
    public void WhoDoesNothingInACloudComesOutTurnedRoundAndWhoTrustsTheDropsDoesNot()
    {
        var air = Air();
        ClothWing lost = Aloft(), trusts = Aloft();
        lost.at.y = trusts.at.y = 1750f;
        float lean = 0f;
        for (int i = 0; i < 90f / Dt; i++)
        {
            lost.at.y = trusts.at.y = Mathf.Lerp(1750f, 1540f, i * Dt / 90f);
            lost.Flies(Dt, 0f, 0f, 0f, 2, air.At(lost.at), air.Tilts(lost.at), 0f, 1000f, 1000f);
            if (i % 30 == 0) lean = Mathf.Abs(trusts.DropsRun) < 0.008f ? 0f : -Mathf.Sign(trusts.DropsRun) * 0.35f;
            trusts.Flies(Dt, 0f, lean, 0f, 2, air.At(trusts.at), air.Tilts(trusts.at), 0f, 1000f, 1000f);
        }
        Assert.That(Mathf.Abs(lost.heading), Is.GreaterThan(1.2f));
        Assert.That(Mathf.Abs(trusts.heading), Is.LessThan(0.35f * Mathf.Abs(lost.heading)));
        Assert.That(Mathf.Abs(trusts.bank), Is.LessThan(0.35f));
    }

    [Test]
    public void OneHandOffTheBarIsFelt()
    {
        var w = Aloft();
        Fly(w, 4f, hands: 1);
        Assert.That(w.bank, Is.LessThan(-0.1f));
        ClothWing two = Aloft(), one = Aloft();
        Fly(two, 1.5f, 0f, 1f);
        Fly(one, 1.5f, 0f, 1f, hands: 1);
        Assert.That(one.bank, Is.LessThan(0.5f * two.bank));
    }

    [Test]
    public void TheWaterCloseBelowTakesHalfTheDragOfLift()
    {
        Assert.That(ClothWing.NearTheGround(0.1f * ClothWing.Span), Is.EqualTo(0.52f).Within(0.03f));
        Assert.That(ClothWing.NearTheGround(ClothWing.Span), Is.EqualTo(1f));
    }

    [Test]
    public void TenStepsAndAnEveningWindCarryIt()
    {
        var w = new ClothWing(new Vector3(0f, 1f, 0f), 0f);
        var air = new Vector3(0f, 0f, -4.5f);
        while (w.stage == WingStage.Afoot) w.Runs(Dt, 1f, 0f, 0f, w.at.z < 8f, air, 2250f);
        Assert.That(w.steps, Is.InRange(9f, 11f));
        Assert.That(w.Carried(2250f), Is.GreaterThan(0.6f));
        float low = 0f, from = w.at.y;
        for (int i = 0; i < 6f / Dt; i++)
        {
            w.Flies(Dt, 0f, 0f, 0f, 2, air, 0f, 1f, 700f, 2250f);
            low = Mathf.Min(low, w.at.y - from + 2.2f * i * Dt);
        }
        Assert.That(low, Is.GreaterThan(-8f));
    }

    [Test]
    public void SteppingOffWithoutARunDropsAndThenFlies()
    {
        var w = new ClothWing(Vector3.zero, 0f) { stage = WingStage.Aloft, fast = 2f };
        Fly(w, 12f);
        Assert.That(w.fast, Is.GreaterThan(9f));
        Assert.That(w.at.y, Is.InRange(-90f, -20f));
    }

    static ClothWing Down(float pull, bool water, float flare, bool trees = false)
    {
        var w = Aloft();
        w.at.y = 25f;
        for (int i = 0; i < 60f / Dt && w.stage != WingStage.Down; i++)
        {
            float over = w.at.y - ClothWing.Head;
            if (w.stage == WingStage.Aloft) w.Flies(Dt, over < 2.2f ? -flare : pull, 0f, 0f, 2, Vector3.zero, 0f, 1f, over, over);
            w.Meets(Dt, 0f, water, trees, Vector3.zero);
        }
        return w;
    }

    [Test]
    public void PushedOutOverTheWavesOneRunsAlongThem()
    {
        var w = Down(0f, true, 0.3f);
        Assert.That(w.end, Is.EqualTo(WingEnd.RanTheWaves));
        Assert.That(w.steps, Is.GreaterThan(4f));
    }

    [Test]
    public void StraightInIsAPlungeAndLosesTheWing()
    {
        var w = Down(1f, true, -1f);
        Assert.That(w.end, Is.EqualTo(WingEnd.Plunged));
        Assert.That(w.lent, Is.False);
    }

    [Test]
    public void OnlyWhoStandsOnTheSandStillHasAWing()
    {
        var w = Down(0f, false, 0.3f);
        Assert.That(w.end, Is.EqualTo(WingEnd.Stood));
        Assert.That(w.lent, Is.True);
        Assert.That(Down(0f, false, 0.3f, true).end, Is.EqualTo(WingEnd.InTheTrees));
    }

    [Test]
    public void TwoUnderOneWingFlyFasterAndSinkFaster()
    {
        float one = ClothWing.Body, two = ClothWing.Body + ClothWing.Second;
        Assert.That(ClothWing.SteadySpeed(ClothWing.Eased, two, 0f) / ClothWing.SteadySpeed(ClothWing.Eased, one, 0f), Is.EqualTo(1.31f).Within(0.02f));
        Assert.That(ClothWing.SteadySink(ClothWing.Eased, two, 0f), Is.GreaterThan(1.25f * ClothWing.SteadySink(ClothWing.Eased, one, 0f)));
    }

    [Test]
    public void TheWindGrowsWithHeight()
    {
        Assert.That(WingAir.ByHeight(10f), Is.EqualTo(1f).Within(1e-4f));
        Assert.That(WingAir.ByHeight(600f), Is.EqualTo(1.8f).Within(0.05f));
        Assert.That(WingAir.ByHeight(3000f), Is.EqualTo(WingAir.ByHeight(600f)));
    }

    [Test]
    public void ASunlitWallDrawsTheAirToItselfAndNoFartherOff()
    {
        var air = Air();
        air.breath = new Vector2(3f, 0f);
        Assert.That(air.Blows(new Vector3(20f, 1500f, 0f)).x, Is.EqualTo(3f).Within(1e-3f));
        Assert.That(air.Blows(new Vector3(-600f, 1500f, 0f)).x, Is.EqualTo(0f).Within(1e-3f));
    }

    [Test]
    public void WhoSeesTheHorizonComesLevelWhenTheHandsAskForNothing()
    {
        var w = Aloft();
        Fly(w, 2.5f, lean: 1f, sees: 1f);
        Assert.That(w.bank, Is.GreaterThan(0.4f));
        Fly(w, 9f, sees: 1f);
        Assert.That(Mathf.Abs(w.bank), Is.LessThan(0.04f));
    }

    [Test]
    public void AHandlessWingCirclesAndDoesNotSpiralIn()
    {
        var w = Aloft();
        w.bank = 0.1f;
        Fly(w, 120f);
        Assert.That(w.bank, Is.InRange(0.2f, ClothWing.WindsTo));
        Assert.That(w.sinks, Is.LessThan(3.2f));
    }

    [Test]
    public void AirRisesBeforeAWallAndFallsBehindIt()
    {
        var air = Air();
        air.ground = (_, z) => z > 100f && z < 200f ? 900f : -9999f;
        Assert.That(air.SlopeAt(new Vector3(0f, 800f, 70f), new Vector2(0f, 8f)), Is.GreaterThan(2f));
        Assert.That(air.SlopeAt(new Vector3(0f, 800f, 260f), new Vector2(0f, 8f)), Is.LessThan(-1f));
        Assert.That(air.SlopeAt(new Vector3(0f, 800f, -400f), new Vector2(0f, 8f)), Is.EqualTo(0f));
        Assert.That(air.SlopeAt(new Vector3(0f, 1200f, 70f), new Vector2(0f, 8f)), Is.EqualTo(0f));
    }

    [Test]
    public void AirRisesUnderAThickCloudAndSinksBesideIt()
    {
        var p = new Vector3(0f, 1480f, 0f);
        Assert.That(Air(thick: 0.95f).CloudAt(p), Is.GreaterThan(1.4f));
        Assert.That(Air(thick: 0.05f).CloudAt(p), Is.LessThan(-0.7f));
        Assert.That(Mathf.Abs(Air(thick: 0.95f).CloudAt(new Vector3(0f, 600f, 0f))), Is.EqualTo(0f).Within(1e-4f));
    }

    [Test]
    public void AboveTheCloudNothingShakes()
    {
        Assert.That(Air().Tilts(new Vector3(40f, 2100f, 70f)), Is.EqualTo(0f));
        float most = 0f;
        for (int i = 0; i < 400; i++) most = Mathf.Max(most, Mathf.Abs(Air().Tilts(new Vector3(i * 3f, 1650f, i))));
        Assert.That(most, Is.InRange(0.04f, 0.09f));
    }
}

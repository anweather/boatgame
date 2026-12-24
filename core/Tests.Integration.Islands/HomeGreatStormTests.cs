// The great storm over home as one machine reads it (S10, HomeGreatStorm): two machines, one that joins the morning after and one that loads a save see the same village to the last thing lying in it; a save's own text wins; its signs are timed so that it strikes in the afternoon, its eye stands at midnight and its people come down at first light; the canoes are drawn up above the sea's reach the day before; the fire is small, then out, then mended; the wind throws somebody down in the open village and lets them sit in the lee where the people are; whoever it takes wakes on dry ground under the hill; and never begun, nothing is asked and nothing is so.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class HomeGreatStormTests
{
    static HomeGreatStorm storm;
    static PaceSettings pace;

    [OneTimeSetUp]
    public void Made()
    {
        _ = HomeIslandGround.Made;
        pace = HomeGreatStorm.Timed(RuiningStorm.Begin(PaceSettings.Default, 20.0 / 24.0 * PaceSettings.Default.DaySeconds + 40.0 * PaceSettings.Default.DaySeconds), RuiningStorm.Village(1));
        storm = HomeGreatStorm.Of(1, pace);
    }

    static string Said(HomeGreatStorm s) => s.ruin.Text + string.Join(";", s.morning.lain.Select(l => $"{l.what}{l.house}{l.a.x:R}{l.a.y:R}{l.b.x:R}{l.b.y:R}")) + s.Mended.ToString("R");

    [Test]
    public void TwoMachinesOneThatJoinsAfterAndOneThatLoadsSeeTheSame()
    {
        Assert.AreEqual(Said(storm), Said(HomeGreatStorm.Of(1, pace)));
        Assert.AreEqual(Said(storm), Said(HomeGreatStorm.Of(1, pace, storm.ruin.Text)), "from the text the host keeps");
        var again = RuiningStorm.Restored(PaceSettings.Default, RuinSaved.TryRead(RuiningStorm.Saved(pace, storm.ruin.Text).Text, out var saved) ? saved : default);
        Assert.AreEqual(RuiningStorm.OverheadAt(pace), RuiningStorm.OverheadAt(again));
        var loaded = HomeGreatStorm.Of(1, again, saved.village);
        foreach (float since in new[] { -900f, 200f, 550f, 800f, 2400f })
            for (int h = 0; h < 9; h++) Assert.AreEqual(storm.ShownOf(h, since), loaded.ShownOf(h, since));
        const string kept = "v1:333333330";
        var other = HomeGreatStorm.Of(1, pace, kept);
        Assert.AreEqual(kept, other.ruin.Text, "a save's village is the one it had, whatever the sums say now");
        Assert.AreEqual(HomeLeft.Whole, other.morning.stood.Find(s => s.building.seed == 8).broken.left);
    }

    [Test]
    public void ItStrikesInTheAfternoonItsEyeIsAtMidnightAndTheyComeDownAtFirstLight()
    {
        for (float began = 17f; began < 23f; began += 1f)
        {
            var p = HomeGreatStorm.Timed(RuiningStorm.Begin(PaceSettings.Default, (began / 24.0 + 12.0) * PaceSettings.Default.DaySeconds), RuiningStorm.Village(1));
            float Hour(double after) => p.HourAt(RuiningStorm.OverheadAt(p) + after, 0f, RuiningStorm.Village(1));
            Assert.AreEqual(HomeGreatStorm.StrikesAt, Hour(0.0), 0.3f);
            var shape = RuiningStorm.ShapeOf(p);
            float eye = Hour(shape.EyeFrom), down = Hour(storm.ruin.people.Min(x => x.comesDown));
            Assert.IsTrue(eye > 23f || eye < 1.5f, $"the eye at {eye}");
            Assert.That(down, Is.InRange(3.8f, 5.8f));
            Assert.That(p[RuiningStorm.RuinSignDays], Is.InRange(HomeGreatStorm.LeastSigns, 3.6f));
        }
    }

    [Test]
    public void TheCanoesAreDrawnUpHigherThanEverTheDayBefore()
    {
        var up = HomeGreatStorm.HauledUp(storm.plan);
        int moved = 0;
        for (int k = 0; k < up.Count; k++)
        {
            Assert.GreaterOrEqual(storm.plan.Ground(up[k].at), storm.plan.Ground(storm.plan.shore[k].at) - 0.05f, up[k].name);
            if ((up[k].at - storm.plan.shore[k].at).magnitude > 1f) moved++;
            foreach (var h in storm.plan.huts.Where(h => h.form != HomeForm.Shed)) Assert.Greater(h.Outside(up[k].at), 0.8f, up[k].name);
        }
        Assert.GreaterOrEqual(moved, 2);
        Assert.IsFalse(HomeGreatStorm.Hauled(pace, RuiningStorm.BegunAt(pace) + 1.0));
        Assert.IsTrue(HomeGreatStorm.Hauled(pace, RuiningStorm.OverheadAt(pace) - 60.0));
    }

    [Test]
    public void TheFireIsSmallThenOutThenMendedAndGrows()
    {
        double day = pace.DaySeconds;
        Assert.AreEqual(1f, storm.Fire(-2f * (float)day, 3f, day, true));
        Assert.AreEqual(HomeGreatStorm.SmallFire, storm.Fire(storm.LeavesFrom - 60f, 3f, day, true));
        Assert.AreEqual(0f, storm.Fire(100f, 3f, day, true));
        Assert.AreEqual(0f, storm.Fire(storm.Mended - 1f, 3f, day, true));
        Assert.Greater(storm.Fire(storm.Mended + 1f, 3f, day, false), 0.1f, "it burns by day too, once mended");
        Assert.AreEqual(1f, storm.Fire(storm.Mended + 400f, 3f, day, true));
        Assert.Greater(storm.Mended, storm.ruin.people.Min(p => p.comesDown));
    }

    static RuiningStorm.Now At(float since) => RuiningStorm.At(1, pace.Weather(RuiningStorm.OverheadAt(pace) + since), pace, RuiningStorm.Village(1));

    [Test]
    public void ItThrowsSomebodyInTheOpenAndLetsTheLeeBe()
    {
        var open = storm.plan.site.At(0f, 24f);
        float worst = 0f, lee = 0f, across = 0f;
        for (float s = 10f; s < storm.ruin.storm.Over; s += 4f)
        {
            var now = At(s);
            worst = Mathf.Max(worst, storm.Blows(open, now).magnitude);
            if (s < storm.ruin.storm.shape.EyeFrom)
                foreach (var p in storm.ruin.people) lee = Mathf.Max(lee, storm.Blows(p.refuge, now).magnitude);
            else if (s > storm.ruin.storm.shape.EyeTo + 5f)
                foreach (var p in storm.ruin.people) across = Mathf.Max(across, storm.Blows(p.across, now).magnitude);
        }
        TestContext.Out?.WriteLine($"in the open village {worst:0.0}, in the lee {lee:0.0}, over the ridge {across:0.0} m/s");
        Assert.Greater(worst, StormOnFoot.Throws + 2f);
        Assert.Less(lee, StormOnFoot.Throws);
        Assert.Less(across, StormOnFoot.Throws);
        Assert.AreEqual(Vector2.zero, storm.Blows(open, At(-200f)));
        Assert.AreEqual(Vector2.zero, storm.Blows(open, At(storm.ruin.storm.Over + 30f)));
    }

    [Test]
    public void WhoeverStaysBelowIsThrownAndThenTakenAndWakesUnderTheHill()
    {
        var foot = new StormOnFoot();
        var at = storm.plan.site.At(0f, 20f);
        int thrown = 0;
        float taken = -1f, down = 0f;
        for (float s = 0f; s < storm.ruin.storm.Over && taken < 0f; s += 0.1f)
        {
            down = Mathf.Max(0f, down - 0.1f);
            var does = foot.Step(0.1f, storm.Blows(at, At(s)).magnitude, storm.SeaOver(at, s), down > 0f, false);
            if (does == StormOnFoot.Does.Throws)
            {
                thrown++;
                down = StormOnFoot.DownFor;
            }
            if (does == StormOnFoot.Does.Takes) taken = s;
        }
        TestContext.Out?.WriteLine($"thrown {thrown} times and taken {taken:0} s in");
        Assert.AreEqual(2, thrown);
        Assert.That(taken, Is.InRange(10f, 300f));
        var (wakes, _) = storm.UnderTheHill;
        Assert.Greater(storm.plan.Ground(wakes), HomeVillageRuin.SeaReach + 1.5f);
        Assert.That((wakes - storm.ruin.refuge).magnitude, Is.InRange(6f, 60f));
    }

    [Test]
    public void NeverBegunNothingIsAskedAndNothingIsSo()
    {
        Assert.IsFalse(HomeGreatStorm.Hauled(PaceSettings.Default, 1e6));
        Assert.AreEqual(1f, RuiningStorm.BirdsHome(PaceSettings.Default, 1e6));
        Assert.IsNull(RuinKept.Blows);
        Assert.AreEqual("", RuinKept.Saved);
        for (int h = 0; h < 9; h++) Assert.AreEqual(0, storm.ShownOf(h, -5000f));
        Assert.AreEqual(1f, storm.Fire(-9000f, 3f, pace.DaySeconds, true));
        Assert.AreEqual(0f, storm.Fire(-9000f, 3f, pace.DaySeconds, false));
    }
}

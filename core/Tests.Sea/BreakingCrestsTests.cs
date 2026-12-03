// Breaking crests come aboard (B286): the sea breaks where the foam is laid, from the same number (Breakers, SeaFoam); a swell with no wind never breaks; where a crest breaks near a gunwale on the side the sea comes from it pours in, and its water surges into the hull's own. Lying three minutes with the sails down and the crew bailing: the dugout lives a fresh sea beam-on and is lost in a strong one, head to sea on its sea anchor it lives the strong one (held there by its turn alone, with the wind on it since B287, it goes over at about 150 s); the raft never fills; the ship in a gale with her ports shut takes under 1 m3. In a crossing's wind less pours in (B323): the village canoe held at any heading for three minutes with nobody bailing ships under a quarter of her hold, and in a strong sea one bailing keeps her up.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class BreakingCrestsTests
{
    static OpenSea Sea(float wind, float swell)
    {
        var w = new SeaWeather { windStrength = wind, windToward = new Vector2(0f, 1f), swellHeight = swell, swellLength = 100f, swellToward = new Vector2(0f, 1f) };
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, w);
        waves.Advance(QuickRun.TourClock);
        return new OpenSea(waves) { strength = wind };
    }

    static float FoamFolds(SeaWaves sea, Vector2 x0, float strength)
    {
        float jxx = 1f, jzz = 1f, jxz = 0f;
        for (int i = 0; i < sea.drawn; i++)
        {
            var w = sea.waves[i];
            float qaks = w.q * w.a * w.k * Mathf.Sin(w.k * Vector2.Dot(w.dir, x0) - sea.phase[i]);
            jxx -= qaks * w.dir.x * w.dir.x;
            jzz -= qaks * w.dir.y * w.dir.y;
            jxz -= qaks * w.dir.x * w.dir.y;
        }
        return Mathf.Clamp01((Breakers.FoldAt(strength) - (jxx * jzz - jxz * jxz)) / Breakers.FoldWidth);
    }

    [Test]
    public void WaterComesAboardWhereTheFoamIsLaid()
    {
        var sea = Sea(4f, 0f);
        int breaking = 0, n = 0;
        for (int i = 0; i < 50; i++)
            for (int j = 0; j < 50; j++)
            {
                var xz = new Vector2(i * 3.1f, j * 2.9f);
                float aboard = sea.BreakingAt(new Vector3(xz.x, 0f, xz.y));
                float foam = FoamFolds(sea.waves, Breakers.Rest(sea.waves, xz), 4f);
                Assert.AreEqual(foam > 0f, aboard > 0f, $"at {xz}");
                if (aboard > 0f) breaking++;
                n++;
            }
        TestContext.Out?.WriteLine($"a gale's sea: breaking at {breaking} of {n} places, foam at the same");
        Assert.Greater(breaking, 0);
    }

    [Test]
    public void ASwellWithNoWindNeverBreaks()
    {
        var sea = Sea(0f, 3f);
        for (int i = 0; i < 40; i++)
            for (int j = 0; j < 40; j++)
                Assert.AreEqual(0f, sea.BreakingAt(new Vector3(i * 4f, 0f, j * 4f)));
    }

    [Test]
    public void ASeaWithNoStrengthGivenBreaksNowhere()
    {
        var sea = Sea(4f, 0f);
        sea.strength = -1f;
        Assert.IsFalse(sea.Breaks);
        Assert.AreEqual(0f, sea.BreakingAt(Vector3.zero));
    }

    [Test, Category("Long")]
    public void TheDugoutLivesAFreshSeaBeamOnIsLostInAStrongOneAndLivesItHeadToSea()
    {
        var fresh = QuickRun.Lies(1, 0, 90f);
        var strong = QuickRun.Lies(1, 1, 90f);
        var head = QuickRun.Streams(1, 1, true);
        TestContext.Out?.WriteLine(fresh.line + "\n" + strong.line + "\n" + head.line);
        Assert.IsTrue(fresh.Lived, "fresh, beam-on");
        Assert.Greater(fresh.broke, 0.05f, "fresh, beam-on: the crests' water");
        Assert.IsFalse(strong.Lived, "strong, beam-on");
        Assert.IsTrue(head.Lived, "strong, head to sea");
    }

    [Test]
    public void ACrossingsWindPoursInLessThanAGaleAndAGaleAndAGreatStormPourAsBefore()
    {
        Assert.AreEqual(BreakingWater.Inflow * Breakers.CrossingInflow, Breakers.InflowAt(Breakers.CrossingStrength), 1e-6f);
        Assert.AreEqual(Breakers.InflowAt(Breakers.CrossingStrength), Breakers.InflowAt(2f), 1e-6f);
        Assert.Greater(Breakers.InflowAt(3f), Breakers.InflowAt(Breakers.CrossingStrength));
        Assert.Less(Breakers.InflowAt(3f), Breakers.InflowAt(Breakers.GaleStrength));
        Assert.AreEqual(BreakingWater.Inflow, Breakers.InflowAt(Breakers.GaleStrength), 1e-6f);
        Assert.AreEqual(BreakingWater.Inflow * Breakers.StormBreaks, Breakers.InflowAt(Breakers.StormStrength), 1e-5f);
        Assert.AreEqual(BreakingWater.Reach, Breakers.ReachAt(Breakers.CrossingStrength), 1e-6f);
    }

    [Test, Category("Long")]
    public void InACrossingsWindTheVillageCanoeHeldAtEachHeadingShipsUnderAQuarterOfHerHoldAndInAStrongSeaOneBailingKeepsHerUp()
    {
        var jobs = new List<Task<QuickRun.Held>>();
        for (int h = 0; h < QuickRun.Headings.Length; h++)
            foreach (int start in new[] { 0, 3 })
            {
                int hh = h, ss = start;
                jobs.Add(Task.Factory.StartNew(() => QuickRun.HeldInACrossing(true, hh, QuickRun.RollWind, ss), TaskCreationOptions.LongRunning));
                jobs.Add(Task.Factory.StartNew(() => QuickRun.HeldInACrossing(true, hh, 3f, ss, 1), TaskCreationOptions.LongRunning));
            }
        foreach (var r in jobs.Select(j => j.Result))
        {
            TestContext.Out?.WriteLine(r.line);
            Assert.IsTrue(r.Lived, r.line);
            if (r.bailers == 0) Assert.Less(r.Share, 0.25f, r.line);
        }
    }

    [Test, Category("Long")]
    public void TheRaftNeverFillsAndTheShipWithHerPortsShutTakesUnderACubicMetreInAGale()
    {
        for (int sea = 0; sea < QuickRun.Seas.Length; sea++)
        {
            var raft = QuickRun.Lies(0, sea, 90f);
            Assert.AreEqual(0f, raft.water, raft.line);
        }
        var ship = QuickRun.Lies(3, 2, 90f, QuickRun.LieSeconds, true);
        TestContext.Out?.WriteLine(ship.line);
        Assert.Less(ship.shipped, 1f);
    }
}

using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// Rules of the sea a crew relies on: it remembers the wind of the hurried world and never leaps as time runs on or back; a whirlpool's next strongest time is ahead and is its strongest, and there are whirlpools to meet, turning both ways; the swell bends in behind an island from both sides; a crest breaks where the surface over that place folds, the easier the stronger the wind; under a storm the sea stands higher, at most twice; and a leaning trunk is met where it leans.
public class SeaRulesTests
{
    sealed class Ramp : SeaMemory.IPasts
    {
        public double Ahead { get; set; }
        public float Runs => 1f;

        public void Remember(long tick, float[] into)
        {
            for (int i = 0; i < into.Length; i++) into[i] = tick;
        }
    }

    [Test]
    public void TheSeaFollowsTheWindsPastSmoothlyForwardBackAndHurried()
    {
        var memory = new SeaMemory();
        var waves = new SeaWaves();
        var past = new Ramp();
        void At(double now)
        {
            memory.Mix(waves, 5, default, true, now, now, true, past);
            Assert.AreEqual(now + past.Ahead, memory.energy[0], 1e-3, $"at {now} s, {past.Ahead} s ahead");
            Assert.AreEqual(memory.energy[0], memory.energy[SeaWaves.BankSize - 1]);
        }
        foreach (double now in new[] { 10.0, 10.4, 10.95, 11.02, 10.98, 11.5, 12.5, 30.25, 12.0, 11.99 }) At(now);
        past.Ahead = 600.0;
        At(12.0);
        At(12.7);
    }

    [Test]
    public void AWhirlpoolsNextStrongestTimeIsAheadAndIsItsStrongest()
    {
        for (int k = 0; k < 8; k++)
        {
            var pool = new Whirlpool { phase = k / 8f };
            for (double world = 0.0; world < 2.0 * Whirlpool.Period; world += 170.0)
            {
                double peak = pool.NextPeak(world);
                Assert.That(peak, Is.InRange(world - 1e-6, world + Whirlpool.Period + 1e-6), $"phase {pool.phase} at {world}");
                Assert.AreEqual(1f, pool.Strength(peak), 1e-4f);
            }
        }
    }

    [Test]
    public void ThereAreWhirlpoolsToMeetTurningBothWaysAndTheyAreKeptAsOneSails()
    {
        var found = new List<Whirlpool>();
        var home = IslandsSeen.Home(1).DockHead;
        Whirlpools.Near(1, home, 30000f, found);
        Assert.That(found.Count, Is.InRange(3, 60), "a few to be met in a day's sail");
        Assert.IsTrue(found.Exists(w => w.turning > 0f) && found.Exists(w => w.turning < 0f), "some turn one way and some the other");
        var there = found[0].centre;
        var waters = new WhirlpoolWaters();
        waters.Around(1, there);
        Assert.IsTrue(waters.pools.Exists(w => (w.centre - there).magnitude < 1f));
        double peak = waters.pools.Find(w => (w.centre - there).magnitude < 1f).NextPeak(0.0);
        Assert.Greater(waters.Flow(new Vector3(there.x + Whirlpool.Core, 0f, there.y), peak).magnitude, 5f, "at its strongest it pulls hard");
        waters.Around(1, there + new Vector2(500f, 0f));
        Assert.IsTrue(waters.pools.Exists(w => (w.centre - there).magnitude < 1f));
    }

    [Test]
    public void TheSwellBendsInBehindAnIslandFromBothSides()
    {
        foreach (var toward in new[] { new Vector2(1f, 0f), new Vector2(0.6f, 0.8f) })
        {
            var left = new Vector2(-toward.y, toward.x);
            Vector2 one = SwellBend.BentToward(toward, 1f), other = SwellBend.BentToward(toward, -1f);
            Assert.AreEqual(-0.5f, Vector2.Dot(one, left), 1e-4f, "the wave on the left turns right, thirty degrees");
            Assert.AreEqual(0.5f, Vector2.Dot(other, left), 1e-4f, "and the one on the right turns left");
            Assert.AreEqual(1f, one.magnitude, 1e-4f);
            var island = new SwellBend.Island { centre = new Vector2(1000f, 500f), width = 200f, lee = 3200f, reach = 4160f };
            var bend = new SwellBend();
            bend.Set(toward * 3f, island);
            var behind = island.centre + toward * 400f;
            Assert.Less(bend.Lee(behind), 0.35f, "quiet behind it");
            Assert.AreEqual(1f, bend.Lee(island.centre - toward * 400f), 1e-4f, "not before it");
            var beside = island.centre + toward * 400f + left * 350f;
            Assert.Greater(bend.Bent(0, 1f, beside), 0.15f, "the bent wave on its own side");
            Assert.Greater(bend.Bent(0, 1f, beside), bend.Bent(0, -1f, beside));
            var copy = new SwellBend();
            Assert.IsFalse(copy.Same(bend));
            copy.CopyFrom(bend);
            Assert.IsTrue(copy.Same(bend));
            Assert.AreEqual(bend.Lee(behind), copy.Lee(behind));
            island.centre += new Vector2(50f, 0f);
            copy.Set(toward * 3f, island);
            Assert.IsFalse(copy.Same(bend), "an island elsewhere is another bend");
        }
    }

    [Test]
    public void ACrestBreaksWhereTheSurfaceOverThatPlaceFoldsAndTheEasierTheStrongerTheWind()
    {
        for (int level = 0; level < 6; level++)
        {
            Assert.AreEqual(Breakers.BreaksUnder[level], Breakers.FoldAt(level), 1e-5f);
            Assert.AreEqual((Breakers.BreaksUnder[level] + Breakers.BreaksUnder[level + 1]) * 0.5f, Breakers.FoldAt(level + 0.5f), 1e-4f, $"between {level} and {level + 1}");
        }
        Assert.AreEqual(Breakers.BreaksUnder[6], Breakers.FoldAt(9f), 1e-3f);
        Assert.Less(Breakers.FoldAt(0f), Breakers.FoldAt(1f), "a calm hardly breaks at all");
        var sea = new SeaWaves();
        sea.Build(4, new SeaWeather { windStrength = 3f, windToward = new Vector2(0.6f, 0.8f) });
        sea.Advance(12.0);
        float moved = 0f;
        for (int i = 0; i < 40; i++)
        {
            var at = new Vector2(i * 7.3f, i * -4.1f);
            var rest = Breakers.Rest(sea, at, 8);
            var d = sea.Displacement(rest);
            Assert.Less((rest + new Vector2(d.x, d.z) - at).magnitude, 0.12f, "the water that rests there is over this place now");
            moved = Mathf.Max(moved, (rest - at).magnitude);
        }
        Assert.Greater(moved, 0.4f);
    }

    [Test]
    public void UnderAStormOutThereTheSeaStandsHigherAtMostTwice()
    {
        Assert.AreEqual(1f, SeaWaves.Higher(3f, 0f), 1e-5f);
        Assert.AreEqual(2f, SeaWaves.Higher(1f, 2.6f), "far over twice, held at twice");
        Assert.That(SeaWaves.Higher(5f, 0.5f), Is.InRange(1.1f, 1.6f));
        Assert.AreEqual(0.5f, SeaWaves.Higher(3f, -3f), "and no less than half");
        Assert.AreEqual(2f, SeaWaves.Higher(0f, 6f), "over a calm too");
    }

    [Test, NonParallelizable]
    public void ALeaningTrunkIsMetWhereItLeansAndNotOverItsFoot()
    {
        SolidTrunks.Clear();
        SolidTrunks.On = true;
        var owner = new object();
        try
        {
            SolidTrunks.Add(owner, 0, Vector3.zero, new Vector3(4f, 8f, 0f), 0.2f, "Palm");
            Assert.AreEqual(1, SolidTrunks.Feet("Palm", 5).Count, "one palm, one foot");
            Assert.AreEqual(0, SolidTrunks.Feet("Spruce", 5).Count);
            var low = SolidTrunks.Out(new Vector3(0.2f, 0f, 0f));
            Assert.Greater(new Vector2(low.x, low.z).magnitude, 0.45f, "walking into its foot");
            var passes = new Vector3(3f, 0f, 0.05f);
            Assert.AreEqual(passes, SolidTrunks.Out(passes), "walking under where it leans");
            var high = new Vector3(3f, 5.2f, 0.05f);
            Assert.Greater(Mathf.Abs(SolidTrunks.Out(high).z), 0.2f, "flying into it up there");
            var over = new Vector3(0f, 5.2f, 0f);
            Assert.AreEqual(over, SolidTrunks.Out(over), "over its foot there is only air");
        }
        finally
        {
            SolidTrunks.Drop(owner, 0);
            SolidTrunks.Clear();
        }
    }
}

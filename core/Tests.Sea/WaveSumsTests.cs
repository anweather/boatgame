// The wave field's rules as the sea's CLAUDE.md and docs/sea-and-waves.md say them: the significant height from the drawn waves, the floated sea a little under it, the wind sea's height and way, the edge of the drawn list with no step, the height found over a moved point, the remembered wind, the bank's whole counts round the world, the seam's share, and the same sea for the same seed.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[Category("Unit")]
public class WaveSumsTests
{
    const int Seed = 4127;

    static SeaWeather Wind(float strength) => new SeaWeather { windStrength = strength, windToward = new Vector2(0.6f, 0.8f) };

    static SeaWaves Built(float strength, int seed = Seed)
    {
        var sea = new SeaWaves();
        sea.Build(seed, Wind(strength));
        sea.Advance(1234.5);
        return sea;
    }

    static float Significant(float sumOfSquares) => 4f * Mathf.Sqrt(sumOfSquares * 0.5f);

    [TestCase(1f)]
    [TestCase(2.5f)]
    [TestCase(4f)]
    [TestCase(5.5f)]
    public void TheSignificantHeightIsFourTimesTheRootOfHalfTheDrawnWavesSquares(float strength)
    {
        var sea = Built(strength);
        float sum = 0f;
        for (int i = 0; i < sea.drawn; i++) sum += sea.waves[i].a * sea.waves[i].a;
        Assert.AreEqual(Significant(sum), sea.SignificantHeight, sea.SignificantHeight * 1e-4f);
    }

    [TestCase(1f)]
    [TestCase(3f)]
    [TestCase(4.5f)]
    [TestCase(6f)]
    public void TheFloatedSeaIsALittleUnderTheDrawnSea(float strength)
    {
        var sea = Built(strength);
        Assert.LessOrEqual(sea.FloatedHeight, sea.SignificantHeight * 1.0001f);
        Assert.Greater(sea.FloatedHeight, sea.SignificantHeight * 0.85f);
    }

    [Test]
    public void NoMoreThanSixtyFourWavesAreDrawn()
    {
        for (float s = 0.5f; s <= 6f; s += 0.5f)
        {
            var sea = Built(s);
            Assert.LessOrEqual(sea.drawn, SeaWaves.MaxDrawn, $"wind {s}");
            Assert.LessOrEqual(sea.count, sea.drawn, $"wind {s}");
        }
    }

    [Test]
    public void TheWindSeaRisesWithTheWindAndTheDrawnSeaIsMostOfIt()
    {
        var sea = new SeaWaves();
        sea.Bank(Seed);
        var energy = new float[SeaWaves.BankSize];
        float before = 0f;
        for (float s = 0f; s <= 6f; s += 0.25f)
        {
            sea.WindSea(Wind(s), energy);
            float sum = 0f;
            foreach (var e in energy) sum += e;
            float whole = Significant(sum);
            Assert.Greater(whole, before, $"wind {s}");
            before = whole;
            sea.Set(energy, Wind(s));
            Assert.LessOrEqual(sea.SignificantHeight, whole * 1.0001f, $"wind {s}");
            Assert.Greater(sea.SignificantHeight, whole * 0.8f, $"wind {s}: the 64 drawn are most of the sea");
        }
    }

    [TestCase(1f)]
    [TestCase(3f)]
    [TestCase(5f)]
    public void NoWindWaveRunsAgainstTheWind(float strength)
    {
        var sea = new SeaWaves();
        sea.Bank(Seed);
        var energy = new float[SeaWaves.BankSize];
        var weather = Wind(strength);
        sea.WindSea(weather, energy);
        int against = 0;
        for (int i = 0; i < SeaWaves.BankSize; i++)
        {
            if (Vector2.Dot(sea.BankWave(i).dir, weather.windToward) > -1e-3f) continue;
            against++;
            Assert.AreEqual(0f, energy[i], $"wave {i} runs against the wind");
        }
        Assert.Greater(against, SeaWaves.BankSize / 3);
    }

    static float HeightAt(SeaWaves sea, Vector2 at) => sea.Sample(at).height;

    [TestCase(4f)]
    [TestCase(5.5f)]
    public void AWaveCrossingTheEdgeOfTheDrawnListMakesNoStep(float strength)
    {
        var sea = new SeaWaves();
        sea.Bank(Seed);
        var energy = new float[SeaWaves.BankSize];
        var weather = Wind(strength);
        sea.WindSea(weather, energy);
        var order = new List<int>();
        for (int i = 0; i < SeaWaves.BankSize; i++) order.Add(i);
        order.Sort((x, y) => energy[y].CompareTo(energy[x]));
        int inside = order[SeaWaves.MaxDrawn - 1], outside = order[SeaWaves.MaxDrawn];
        float even = 0.5f * (energy[inside] + energy[outside]);
        var one = (float[])energy.Clone();
        var other = (float[])energy.Clone();
        one[inside] = even * 1.001f;
        one[outside] = even;
        other[inside] = even;
        other[outside] = even * 1.001f;
        var a = new SeaWaves();
        a.Bank(Seed);
        a.Set(one, weather);
        a.Advance(500.0);
        var b = new SeaWaves();
        b.Bank(Seed);
        b.Set(other, weather);
        b.Advance(500.0);
        float waveHeight = Mathf.Sqrt(even);
        Assert.Greater(waveHeight, 1e-3f, "the waves at the edge are worth a step if drawn whole");
        float most = 0f;
        for (int n = 0; n < 200; n++)
        {
            var at = new Vector2(n * 7.3f - 700f, n * 3.1f - 300f);
            most = Mathf.Max(most, Mathf.Abs(HeightAt(a, at) - HeightAt(b, at)));
        }
        Assert.Less(most, waveHeight * 0.05f, "swapping which of the two is drawn moves the sea by under a twentieth of either");
    }

    [TestCase(2f)]
    [TestCase(3.5f)]
    public void TheHeightAtAPlaceIsTheHeightOfThePointMovedThere(float strength)
    {
        var sea = Built(strength);
        float most = 0f;
        for (int n = 0; n < 300; n++)
        {
            var rest = new Vector2(Mathf.Sin(n * 1.7f) * 400f, Mathf.Cos(n * 2.3f) * 400f);
            var moved = sea.Displacement(rest);
            var there = rest + new Vector2(moved.x, moved.z);
            most = Mathf.Max(most, Mathf.Abs(sea.Sample(there).height - moved.y));
        }
        Assert.Less(most, 0.02f * Mathf.Max(1f, sea.SignificantHeight));
    }

    [TestCase(1.5f)]
    [TestCase(4f)]
    public void AWindHeldThroughTheWholeMemoryRaisesTheSeaOfThatWind(float strength)
    {
        var sea = new SeaWaves();
        sea.Bank(Seed);
        var now = new float[SeaWaves.BankSize];
        sea.WindSea(Wind(strength), now);
        var pasts = new SeaWeather[SeaWaves.Lags.Length];
        for (int j = 0; j < pasts.Length; j++) pasts[j] = Wind(strength);
        var remembered = new float[SeaWaves.BankSize];
        sea.Remembered(pasts, remembered, new float[SeaWaves.BankSize]);
        for (int i = 0; i < SeaWaves.BankSize; i++) Assert.AreEqual(now[i], remembered[i], now[i] * 1e-4f + 1e-9f, $"wave {i}");
    }

    [Test]
    public void ShortWavesFollowANewWindInSecondsAndLongOnesInMinutes()
    {
        var sea = new SeaWaves();
        sea.Bank(Seed);
        var fresh = new float[SeaWaves.BankSize];
        sea.WindSea(Wind(4f), fresh);
        var pasts = new SeaWeather[SeaWaves.Lags.Length];
        for (int j = 0; j < pasts.Length; j++) pasts[j] = SeaWaves.Lags[j] <= 15f ? Wind(4f) : Wind(0.5f);
        var mixed = new float[SeaWaves.BankSize];
        sea.Remembered(pasts, mixed, new float[SeaWaves.BankSize]);
        float Share(int band)
        {
            float got = 0f, whole = 0f;
            for (int w = 0; w < SeaWaves.BandWays(band); w++)
            {
                int i = SeaWaves.BandStart(band) + w;
                got += mixed[i];
                whole += fresh[i];
            }
            return got / whole;
        }
        float shortest = Share(0), longest = Share(SeaWaves.OpenBands - 1);
        Assert.Greater(shortest, 0.5f, "the shortest waves have grown most of the way 20 s after the wind rose");
        Assert.Less(longest, 0.2f, "the longest have hardly begun");
    }

    [Test]
    public void TheBankIsWholeCountsOfWavesRoundTheWorld()
    {
        var bank = new WaveBank(Seed);
        for (int i = 0; i < SeaWaves.BankSize; i++)
        {
            var w = bank.Waves[i];
            double turns = (double)w.k * w.dir.x * World.Around / (2.0 * System.Math.PI);
            Assert.AreEqual(System.Math.Round(turns), turns, 0.05, $"wave {i}");
        }
    }

    [Test]
    public void TheBankRunsFromAboutOneAndAHalfMetresToAFewHundred()
    {
        var bank = new WaveBank(Seed);
        float least = float.MaxValue, most = 0f;
        foreach (var l in bank.Lengths)
        {
            least = Mathf.Min(least, l);
            most = Mathf.Max(most, l);
        }
        Assert.AreEqual(560, SeaWaves.BankSize);
        Assert.That(least, Is.InRange(1.0f, 2.0f));
        Assert.That(most, Is.InRange(250f, 450f));
        for (int i = SeaWaves.OpenWaves; i < SeaWaves.BankSize; i++) Assert.That(bank.Lengths[i], Is.InRange(65f, 330f), $"set wave {i}");
    }

    [Test]
    public void TheSameSeedIsTheSameSeaAndAnotherSeedAnother()
    {
        var a = Built(3f);
        var b = Built(3f);
        var c = Built(3f, Seed + 1);
        Assert.AreEqual(a.drawn, b.drawn);
        bool differs = false;
        for (int i = 0; i < a.drawn; i++)
        {
            Assert.AreEqual(a.waves[i].dir, b.waves[i].dir);
            Assert.AreEqual(a.waves[i].a, b.waves[i].a);
            Assert.AreEqual(a.phase[i], b.phase[i]);
            differs |= a.waves[i].phase0 != c.waves[i].phase0;
        }
        Assert.IsTrue(differs);
        Assert.AreEqual(a.Sample(new Vector2(12f, 34f)).height, b.Sample(new Vector2(12f, 34f)).height);
    }

    [Test]
    public void ABankIsMadeOnceForItsSeedAndAnUnmadeOneIsRefused()
    {
        var sea = new SeaWaves();
        sea.Bank(Seed);
        var first = sea.TheBank;
        sea.Bank(Seed);
        Assert.AreSame(first, sea.TheBank);
        sea.Bank(Seed + 1);
        Assert.AreNotSame(first, sea.TheBank);
        Assert.AreEqual(Seed + 1, sea.TheBank.Seed);
        Assert.Throws<System.ArgumentException>(() => sea.Bank(WaveBank.Unmade()));
        Assert.Throws<System.ArgumentException>(() => sea.Bank((WaveBank)null));
    }

    [TestCase(0.0)]
    [TestCase(-1.0)]
    public void TheSeamsShareIsNoneOutsideTheBandAHalfAtTheSeamAndRisesAcross(double side)
    {
        var sea = Built(2f);
        double origin = side >= 0.0 ? World.East - 5000.0 : World.West + 5000.0;
        sea.Advance(10.0, origin);
        double seam = side >= 0.0 ? World.East : World.West;
        Assert.AreEqual(0f, sea.SeamShare(seam - World.SeamBand - 1.0) + sea.SeamShare(seam + World.SeamBand + 1.0) - 1f, 0f, "outside the band one sea or the other, exactly");
        Assert.AreEqual(side >= 0.0 ? 0f : 1f, sea.SeamShare(seam - World.SeamBand - 1.0));
        Assert.AreEqual(0.5f, sea.SeamShare(seam), 1e-6f);
        float before = sea.SeamShare(seam - World.SeamBand);
        for (double x = seam - World.SeamBand; x <= seam + World.SeamBand; x += 500.0)
        {
            float s = sea.SeamShare(x);
            if (side >= 0.0) Assert.GreaterOrEqual(s, before); else Assert.LessOrEqual(s, before);
            Assert.Less(Mathf.Abs(s - before), 0.05f, $"no step at {x}");
            before = s;
        }
    }

    [Test]
    public void UnderAStormTheSeaStandsFromHalfToTwiceAsHigh()
    {
        for (float s = 0f; s <= 6f; s += 0.25f)
        {
            Assert.AreEqual(1f, SeaWaves.Higher(s, 0f), 1e-6f, $"wind {s}");
            for (float by = -6f; by <= 6f; by += 0.5f) Assert.That(SeaWaves.Higher(s, by), Is.InRange(0.5f, 2f), $"wind {s} by {by}");
            Assert.GreaterOrEqual(SeaWaves.Higher(s, 2.6f), 1f, $"a storm counts as more wind at {s}");
        }
        Assert.AreEqual(2f, SeaWaves.Higher(1f, 2.6f));
    }

    [TestCase(156f, 10f)]
    [TestCase(1.56f, 1f)]
    public void AWavesPeriodIsDeepWaters(float length, float seconds)
    {
        Assert.AreEqual(seconds, SeaWaves.Period(length), 0.01f);
        var (_, k) = SeaWaves.AroundTheWorld(length, 30f);
        Assert.AreEqual(2f * Mathf.PI / length, k, k * 0.01f);
    }

    [Test]
    public void ACrestBreaksUnderTheDocsFoldAtEachWindLevel()
    {
        float[] docs = { 0.15f, 0.5f, 0.6f, 0.55f, 0.555f, 0.65f, 0.625f };
        for (int level = 0; level < docs.Length; level++) Assert.AreEqual(docs[level], Breakers.FoldAt(level), 2e-3f, $"level {level}");
        Assert.AreEqual(Breakers.FoldAt(6f), Breakers.FoldAt(9f), "past a hurricane as at one");
        Assert.AreEqual(Breakers.FoldAt(0f), Breakers.FoldAt(-1f));
    }
}

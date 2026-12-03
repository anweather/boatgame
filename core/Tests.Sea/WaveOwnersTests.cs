// Who owns the waves' state (R32): the wave bank (WaveBank) is a seed's data, made once and only read, so seas made from
// one bank, on threads of their own, give the same sea to the bit as seas that each made their own; the sea's waves now
// (SeaWaves) are each sea's own state, read by others through read-only views; and the sea's memory of the wind
// (SeaWaves.Memory, Lags) is a read-only table made once, the same to the bit as the lazily made one it replaced.
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class WaveOwnersTests
{
    const int Seed = 1;

    static readonly float[] OldLags = { 0f, 15f, 30f, 60f, 100f, 150f, 220f, 300f, 400f, 520f };

    static float[,] OldMemory()
    {
        var m = new float[SeaWaves.Bands, OldLags.Length];
        for (int b = 0; b < SeaWaves.Bands; b++)
        {
            float tau = Mathf.Clamp(b < SeaWaves.OpenBands ? 3f * 1.6f * Mathf.Pow(1.55f, b) : 3f * SeaWaves.BandLength(b), 20f, 300f);
            for (int j = 0; j < OldLags.Length; j++)
            {
                float from = j == 0 ? 0f : 0.5f * (OldLags[j - 1] + OldLags[j]);
                float upTo = j + 1 < OldLags.Length ? Mathf.Exp(-0.5f * (OldLags[j] + OldLags[j + 1]) / tau) : 0f;
                m[b, j] = Mathf.Exp(-from / tau) - upTo;
            }
        }
        return m;
    }

    [Test]
    public void TheMemoryAndItsLagsAreTheOldTablesToTheBit()
    {
        Assert.AreEqual(OldLags.Length, SeaWaves.Lags.Length);
        for (int j = 0; j < OldLags.Length; j++) Assert.AreEqual(OldLags[j], SeaWaves.Lags[j], $"lag {j}");
        var old = OldMemory();
        var memory = SeaWaves.Memory;
        Assert.AreEqual(SeaWaves.Bands, memory.Bands);
        Assert.AreEqual(OldLags.Length, memory.Lags);
        for (int b = 0; b < SeaWaves.Bands; b++)
        {
            float row = 0f;
            for (int j = 0; j < OldLags.Length; j++)
            {
                Assert.AreEqual(System.BitConverter.SingleToInt32Bits(old[b, j]), System.BitConverter.SingleToInt32Bits(memory[b, j]), $"band {b} lag {j}");
                row += memory[b, j];
            }
            Assert.AreEqual(1f, row, 1e-5f, $"band {b}'s row");
        }
    }

    [Test]
    public void TheBankIsTheSeedsAndTheSeaReadsIt()
    {
        var bank = new WaveBank(Seed);
        var sea = new SeaWaves();
        Assert.IsFalse(sea.TheBank.Made, "a new sea has no bank yet");
        sea.Bank(Seed);
        Assert.AreEqual(Seed, sea.TheBank.Seed);
        var before = sea.TheBank;
        sea.Bank(Seed);
        Assert.AreSame(before, sea.TheBank, "the same seed keeps its bank");
        for (int i = 0; i < SeaWaves.BankSize; i++)
        {
            Assert.AreEqual(bank.Waves[i], sea.BankWave(i), $"wave {i}");
            Assert.AreEqual(bank.Lengths[i], sea.TheBank.Lengths[i], $"wave {i}'s length");
            Assert.AreEqual(bank.Angles[i], sea.TheBank.Angles[i], $"wave {i}'s way");
        }
        sea.Bank(Seed + 1);
        Assert.AreEqual(Seed + 1, sea.TheBank.Seed);
        Assert.AreNotEqual(bank.Waves[0], sea.BankWave(0), "another seed, another bank");
        Assert.Throws<System.ArgumentException>(() => sea.Bank(WaveBank.Unmade()), "a sea is handed only a made bank");
    }

    static SeaWeather Weather(float strength) =>
        SeaWaves.WithFarSwell(new SeaWeather { windStrength = strength, windToward = new Vector2(0.6f, 0.8f) }, Seed, 4000.0, 1f);

    static float[] Sampled(SeaWaves sea, float strength, double time)
    {
        var energy = new float[SeaWaves.BankSize];
        var weather = Weather(strength);
        sea.WindSea(weather, energy);
        sea.Set(energy, weather);
        sea.Advance(time, 1234.5, -987.25);
        var at = new float[200];
        for (int i = 0; i < 100; i++)
        {
            var (h, v) = sea.Sample(new Vector2(i * 7.5f - 300f, i * 3.25f - 150f));
            at[2 * i] = h;
            at[2 * i + 1] = v.x + v.y + v.z;
        }
        return at;
    }

    [Test]
    public void SeasSharingOneBankOnThreadsOfTheirOwnAreSeasWithTheirOwn()
    {
        float[] strengths = { 1f, 2.5f, 4f, 5.05f, 6f };
        double[] times = { 0.0, 61.25, 4000.0, 86400.5 };
        int n = strengths.Length * times.Length;
        var own = new float[n][];
        for (int k = 0; k < n; k++)
        {
            var sea = new SeaWaves();
            sea.Bank(Seed);
            own[k] = Sampled(sea, strengths[k % strengths.Length], times[k / strengths.Length]);
        }
        var bank = new WaveBank(Seed);
        var shared = new float[n][];
        Parallel.For(0, n, new ParallelOptions { MaxDegreeOfParallelism = 8 }, k =>
        {
            var sea = new SeaWaves();
            sea.Bank(bank);
            shared[k] = Sampled(sea, strengths[k % strengths.Length], times[k / strengths.Length]);
        });
        for (int k = 0; k < n; k++)
            for (int i = 0; i < own[k].Length; i++)
                Assert.AreEqual(System.BitConverter.SingleToInt32Bits(own[k][i]), System.BitConverter.SingleToInt32Bits(shared[k][i]), $"sea {k}, value {i}");
        TestContext.Out?.WriteLine($"{n} seas on one bank on threads of their own, 100 places each, the same to the bit as seas with banks of their own");
    }

    [Test]
    public void TheViewsAreTheSeasOwnWavesAndPhases()
    {
        var sea = new SeaWaves();
        sea.Build(Seed, Weather(4f));
        sea.Advance(4000.0, 1234.5, -987.25);
        Assert.AreEqual(SeaWaves.MaxDrawn, sea.waves.Length);
        Assert.AreEqual(SeaWaves.MaxDrawn, sea.phase.Length);
        Assert.AreEqual(SeaWaves.MaxDrawn, sea.phaseOther.Length);
        Assert.Greater(sea.drawn, 0);
        float q = sea.waves[0].q;
        sea.SetSharpness(q * 0.5f);
        for (int i = 0; i < sea.drawn; i++) Assert.AreEqual(q * 0.5f, sea.waves[i].q, $"wave {i}'s sharpness, set by its own sea");
        sea.LayFlat();
        Assert.AreEqual(0, sea.count);
        Assert.AreEqual(0, sea.drawn);
        Assert.AreEqual(0f, sea.Sample(new Vector2(10f, 20f)).height, "a sea laid flat");
    }
}

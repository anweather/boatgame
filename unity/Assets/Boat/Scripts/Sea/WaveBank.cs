using UnityEngine;

// The wave bank (D12, GLOSSARY: wave bank): for a seed, the waves there will ever be, each with its way, length and phase,
// all flat until the sea gives them energy. Made once for its seed and never changed after, so any number of seas may read
// one; the sea's waves now (SeaWaves, the wave field) choose from it and give each its height.
public sealed class WaveBank
{
    const float Gravity = 9.81f;

    readonly SeaWaves.Wave[] waves = new SeaWaves.Wave[SeaWaves.BankSize];
    readonly float[] lengths = new float[SeaWaves.BankSize], angles = new float[SeaWaves.BankSize];

    public int Seed { get; }

    public bool Made { get; }

    public System.ReadOnlySpan<SeaWaves.Wave> Waves => waves;

    public System.ReadOnlySpan<float> Lengths => lengths;

    public System.ReadOnlySpan<float> Angles => angles;

    public static WaveBank Unmade() => new();

    WaveBank() { }

    public WaveBank(int seed)
    {
        for (int b = 0; b < SeaWaves.Bands; b++)
        {
            float turn = Seeded.Unit(seed, 1000 + b);
            int ways = SeaWaves.BandWays(b);
            for (int w = 0; w < ways; w++)
            {
                int i = SeaWaves.BandStart(b) + w;
                float length = SeaWaves.BandLength(b + (Seeded.Unit(seed, 2000 + i) - 0.5f) * 0.7f);
                float angle = (w + turn + (Seeded.Unit(seed, 3000 + i) - 0.5f) * 0.7f) * (360f / ways);
                var (dir, k) = SeaWaves.AroundTheWorld(length, angle);
                lengths[i] = 2f * Mathf.PI / k;
                angles[i] = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                waves[i] = new SeaWaves.Wave { dir = dir, k = k, omega = Mathf.Sqrt(Gravity * k), phase0 = Seeded.Unit(seed, 4000 + i) * 6.2831853f };
            }
        }
        Seed = seed;
        Made = true;
    }
}

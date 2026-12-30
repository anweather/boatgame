using System;

// Where everything lies that the water carried off a worn island (#1819, -dirt-stays): the land with its streams' beds in it, the sea's floor with what they brought, and at every cell how much of the boulders, the gravel, the mud and the sand. Sand is what the streams ground small on their way: a share of the gravel and the mud that reach the sea, brought back by the waves (Washed), which wear the low ground behind a beach down to one (Planed, where the asked say a beach is): away from a stream's mouth what had come down onto the low shore is carried off and sand lies there. At a mouth the stream goes on over its own fan to the sea (Reached; the streams as they run in the end are in streams). The budget closes to the bit for each: what broke is what lies on land, what lies in the sea and what went to deep water. Ask At what lies at a place.
public sealed partial class DirtLaid
{
    public const int Sand = LongAges.Sizes, Dirts = Sand + 1;
    const double OfGravel = 90.0, OfMud = 80.0;

    public readonly LongAges ages;
    public readonly StreamBeds streams;
    public readonly SeaFilled sea;
    public readonly int[] ground;
    public readonly int[][] lying;
    public readonly double[] cut = new double[Dirts], onLand = new double[Dirts], inSea = new double[Dirts], deep = new double[Dirts];
    readonly int[][] broken;
    readonly double[][] brought;
    readonly bool[] keptDeep;

    public DirtLaid(StreamBeds beds, bool[] keptDeep = null) : this(beds, beds.Whole(), keptDeep)
    {
    }

    public DirtLaid(StreamBeds beds, int[] island, bool[] keptDeep = null)
    {
        ages = beds.ages;
        ground = island;
        lying = new int[Dirts][];
        broken = new int[LongAges.Sizes][];
        brought = new double[Dirts][];
        lying[Sand] = new int[ground.Length];
        brought[Sand] = new double[ground.Length];
        for (int k = 0; k < LongAges.Sizes; k++)
        {
            lying[k] = (int[])ages.lying[k].Clone();
            broken[k] = (int[])ages.broken[k].Clone();
            brought[k] = new double[ground.Length];
        }
        Bedded();
        if (ages.asked.strand != null) Planed(beds);
        ToTheSea();
        Ground();
        sea = new SeaFilled(ages, ground, brought, keptDeep);
        Washed(beds);
        Filled(keptDeep);
        this.keptDeep = keptDeep;
        streams = Reached(beds);
    }

    void Ground()
    {
        for (int k = LongAges.Gravel; k <= LongAges.Mud; k++)
            for (int c = 0; c < ground.Length; c++)
            {
                double small = Math.Floor(brought[k][c] * (k == LongAges.Gravel ? OfGravel : OfMud) / 256.0);
                brought[k][c] -= small;
                brought[Sand][c] += small;
                cut[k] -= small;
                cut[Sand] += small;
            }
    }

    void Bedded()
    {
        for (int c = 0; c < ground.Length; c++)
        {
            double by = ground[c] - (double)ages.ground[c];
            if (by > 0.0)
            {
                int gravel = (int)Math.Floor(by * 150.0 / 256.0);
                lying[LongAges.Gravel][c] += gravel;
                lying[LongAges.Mud][c] += (int)by - gravel;
            }
            else if (by < 0.0) Dug(c, -by);
        }
    }

    void Dug(int c, double by)
    {
        for (int k = LongAges.Mud; k >= 0 && by > 0.0; k--)
        {
            double off = Math.Min(by, lying[k][c]);
            lying[k][c] -= (int)off;
            by -= off;
        }
        double gravel = Math.Floor(by * 60.0 / 256.0);
        broken[LongAges.Gravel][c] += (int)gravel;
        broken[LongAges.Mud][c] += (int)(by - gravel);
    }

    void ToTheSea()
    {
        for (int k = 0; k < LongAges.Sizes; k++)
        {
            var goes = brought[k];
            for (int c = 0; c < goes.Length; c++)
            {
                goes[c] = broken[k][c] - (double)lying[k][c];
                cut[k] += broken[k][c];
                onLand[k] += lying[k][c];
            }
            ages.Down(goes);
            double owed = 0.0, has = 0.0;
            int most = 0;
            for (int c = 0; c < goes.Length; c++)
            {
                if (goes[c] < 0.0)
                {
                    owed -= goes[c];
                    goes[c] = 0.0;
                }
                has += goes[c];
                if (goes[c] > goes[most]) most = c;
            }
            if (owed <= 0.0) continue;
            double left = has - owed, sum = 0.0;
            for (int c = 0; c < goes.Length; c++) sum += goes[c] = Math.Floor(goes[c] * Math.Floor(left * 1048576.0 / Math.Max(1.0, has)) / 1048576.0);
            goes[most] += left - sum;
        }
    }

    void Filled(bool[] keptDeep)
    {
        var fits = new double[Dirts];
        for (int pass = 0; pass < 2; pass++)
        {
            var sums = new double[Dirts];
            for (int c = 0; c < ground.Length; c++)
            {
                if (ages.start[c] > 0 || ground[c] > 0 || keptDeep != null && keptDeep[c]) continue;
                double a = sea.At(sea.laid[0], c), b = sea.At(sea.laid[1], c), m = sea.At(sea.laid[2], c), w = sea.At(sea.laid[Sand], c), all = a + b + m + w;
                if (all <= 0.0) continue;
                double fit = Math.Min(all, Math.Max(0.0, sea.At(sea.top, c) - ground[c]));
                if (fit <= 0.0) continue;
                Lay(c, 0, Math.Floor(a * fit / all), pass, fits, sums);
                Lay(c, 1, Math.Floor(b * fit / all), pass, fits, sums);
                Lay(c, 2, Math.Floor(m * fit / all), pass, fits, sums);
                Lay(c, Sand, Math.Floor(w * fit / all), pass, fits, sums);
            }
            for (int k = 0; k < Dirts; k++)
            {
                double came = cut[k] - onLand[k];
                if (pass == 0) fits[k] = sums[k] <= came ? 65536.0 : Math.Floor(came * 65536.0 / sums[k]);
                else (inSea[k], deep[k]) = (sums[k], came - sums[k]);
            }
        }
    }

    void Lay(int c, int size, double by, int pass, double[] fits, double[] sums)
    {
        if (pass == 1)
        {
            by = Math.Floor(by * fits[size] / 65536.0);
            lying[size][c] += (int)by;
            ground[c] += (int)by;
        }
        sums[size] += by;
    }

    public DirtAt At(double east, double north)
    {
        double most = ages.wide - 1.0, u = Math.Max(0.0, Math.Min(most, east / ages.cell)), v = Math.Max(0.0, Math.Min(most, north / ages.cell));
        int x = Math.Min(ages.wide - 2, (int)u), y = Math.Min(ages.wide - 2, (int)v), c = y * ages.wide + x;
        u -= x;
        v -= y;
        double Of(int k) => ((lying[k][c] * (1.0 - u) + lying[k][c + 1] * u) * (1.0 - v) + (lying[k][c + ages.wide] * (1.0 - u) + lying[k][c + ages.wide + 1] * u) * v) / WaterCuts.One;
        return new DirtAt((float)Of(0), (float)Of(1), (float)Of(2), (float)Of(Sand));
    }
}

public readonly struct DirtAt
{
    public readonly float boulders, gravel, mud, sand;

    public DirtAt(float boulders, float gravel, float mud, float sand = 0f) => (this.boulders, this.gravel, this.mud, this.sand) = (boulders, gravel, mud, sand);

    public const float LiesFrom = 0.05f, LiesWhole = 0.45f;

    public float Deep => boulders + gravel + mud + sand;

    float Dirt => boulders + gravel + mud;

    float Clear => sand <= 0f ? 1f : System.Math.Clamp((Dirt / Deep - 0.3f) * 2.5f, 0f, 1f);

    public float Lies => System.Math.Clamp((Dirt - LiesFrom) / (LiesWhole - LiesFrom), 0f, 1f) * Clear;

    public float Stony => Dirt <= 0f ? 0f : Lies * System.Math.Clamp((boulders + gravel) / Dirt * 1.6f - 0.3f, 0f, 1f);

    public float Muddy => Lies - Stony;
}

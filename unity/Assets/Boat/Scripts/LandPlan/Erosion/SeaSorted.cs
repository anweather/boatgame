using System;

// What the waves do with what the streams brought to a worn island's shore (#1819, -dirt-stays), the other half of SeaFilled: gravel keeps to a stream's mouth and a short way down the shore from it (Stones), mud to water that land shuts in on nearly every side (Stills), and sand lies over all the rest of the shallows, thin, so today's clear water stays clear.
public sealed partial class SeaFilled
{
    const int StillWays = 16, StillSees = 26, StillFrom = 11, StillWhole = 13, Quiet = 100;
    const double StonesTo = 130.0, StonesFade = 70.0, SandDeep = 7.0 * Metre, SandThick = 0.42 * Metre, SandTo = 150.0, OutOfSight = -9.0 * Metre;

    void Stills()
    {
        for (int c = 0; c < many; c++)
        {
            if (!Wet(c) || toShore[c] > Quiet) continue;
            int shut = 0;
            for (int w = 0; w < StillWays; w++) if (Shut(c, w)) shut++;
            still[c] = Math.Max(0, Math.Min(256, (shut - StillFrom) * 256 / (StillWhole - StillFrom)));
        }
    }

    static readonly int[] WayX = { 256, 237, 181, 98, 0, -98, -181, -237, -256, -237, -181, -98, 0, 98, 181, 237 };

    bool Shut(int c, int way)
    {
        int x = c % wide * 256 + 128, y = c / wide * 256 + 128;
        for (int k = 1; k <= StillSees; k++)
        {
            int i = (x + WayX[way] * k) >> 8, j = (y + WayX[(way + 12) % StillWays] * k) >> 8;
            if (i < 0 || j < 0 || i >= wide || j >= wide) return false;
            if (bed[j * wide + i] > 0.0) return true;
        }
        return false;
    }

    void Stones()
    {
        double e = -ages.asked.fromEast, n = -ages.asked.fromNorth, big = Math.Max(1.0, WaterCuts.Root(e * e + n * n));
        int backX = (int)Math.Floor(e * 6.0 / big + 0.5), backY = (int)Math.Floor(n * 6.0 / big + 0.5);
        for (int c = 0; c < many; c++)
        {
            int x = c % wide, y = c / wide, i = Math.Max(0, Math.Min(wide - 1, x - backX)), j = Math.Max(0, Math.Min(wide - 1, y - backY));
            double off = Math.Min(toMouth[c], toMouth[j * wide + i] + 45.0) * 0.8 + Rough(x, y, 5, 79) * 0.12;
            stones[c] = (int)Math.Max(0.0, Math.Min(256.0, Math.Floor((StonesTo - off) * 256.0 / StonesFade)));
        }
    }

    public double StonesAt(int fine)
    {
        int x = fine % ages.wide, y = fine / ages.wide, a = y / 2 * wide + x / 2, right = (x & 1) == 1 ? 1 : 0, down = (y & 1) == 1 ? wide : 0;
        return (stones[a] + stones[a + right] + stones[a + down] + stones[a + right + down]) / 4;
    }

    public double OffShore(double x, double y)
    {
        int side = ages.cell * 2, i = Math.Max(0, Math.Min(wide - 1, (int)Math.Floor(x / side))), j = Math.Max(0, Math.Min(wide - 1, (int)Math.Floor(y / side)));
        return toShore[j * wide + i];
    }

    void Sanded()
    {
        for (int c = 0; c < many; c++)
        {
            if (!Wet(c) || OnAReef(c) || top[c] <= Never || was[c] < -SandDeep) continue;
            double off = toShore[c] * 0.8, shelves = Math.Min(256.0, Math.Floor((SandDeep + was[c]) * 256.0 / (3.0 * Metre))), near = Math.Max(0.0, Math.Min(256.0, Math.Floor((SandTo - off) * 256.0 / 90.0)));
            double thick = Math.Floor(SandThick * shelves * near / 65536.0), under = Math.Min(256.0, Math.Floor(All(c) * 256.0 / (0.3 * Metre)));
            thick = Math.Min(Math.Floor(thick * (256.0 - under) / 256.0), Math.Max(0.0, -bed[c] - 0.12 * Metre));
            if (thick <= 0.0) continue;
            laid[3][c] += thick;
            bed[c] += thick;
            top[c] = Math.Max(top[c], bed[c]);
        }
    }

    void Sorted(int c)
    {
        double muds = still[c] * (256.0 - stones[c]) / 256.0 + Math.Floor(stones[c] * (double)still[c] / 512.0), gravel = stones[c];
        cap[LongAges.Mud][c] = was[c] + Math.Floor((Math.Max(was[c], Math.Min(Math.Floor(Metre * 0.12), -Math.Floor(toShore[c] * 2.4 * Metre / 256.0))) - was[c]) * muds / 256.0);
        cap[LongAges.Gravel][c] = was[c] + Math.Floor((cap[LongAges.Gravel][c] - was[c]) * gravel / 256.0);
        cap[LongAges.Boulders][c] = cap[LongAges.Gravel][c];
    }
}

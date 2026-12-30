using System;
using System.Collections.Generic;

// A great island's hills before the water (#1770), told in plain sums on the wearing's own grid: many hills of a hill's own size, spread as its valleys' maker spreads them (IslandValleys), lower behind each deep bay, so that its valleys come out there and its spurs at the points. The ages wear them, and the worn ground is the island's own: it is not laid over what IslandValleys made, which an old great island never asks.
public sealed class GreatHills
{
    const double Look = 50.0, BayTakes = 0.62, BayReach = 950.0, Least = 170.0, SharesFrom = 0.35, SharesTo = 0.9;
    public const double Stands = 1.12;

    struct Hill
    {
        public double x, y, alongX, alongY, tall, wide, stretch;
    }

    readonly List<Hill> hills = new();
    readonly PlainHills plain;
    readonly IslandRecipe r;
    readonly double reach;
    readonly double[] shore;
    readonly int n;

    public GreatHills(IslandRecipe recipe, PlainHills plain)
    {
        (r, this.plain) = (recipe, plain);
        reach = Math.Ceiling(recipe.OwnLandReach / Look) * Look;
        n = (int)(2.0 * reach / Look) + 1;
        shore = new double[n * n];
        double land = 0.0;
        for (int c = 0; c < shore.Length; c++)
        {
            shore[c] = plain.Inland(-reach + c % n * Look, -reach + c / n * Look, out _);
            if (shore[c] > 0.0) land += Look * Look;
        }
        Raise(land);
    }

    double P(int k) => Seeded.Plan(r.seed, 2000 + k);

    void Raise(double land)
    {
        double peak = Math.Max(r.peak, 1.0);
        int want = (int)Math.Max(IslandValleys.FewestHills, Math.Min(IslandValleys.MostHills, Math.Floor(land / IslandValleys.HillEvery + 0.5)));
        for (int k = 0; k < want; k++)
        {
            double share = k == 0 ? 1.0 : SharesFrom + (SharesTo - SharesFrom) * P(k * 40 + 30), tall = peak * share, wide = Math.Max(Least * (0.85 + 0.45 * P(k * 40 + 31)), tall * IslandValleys.HillWidePerMetre), turn = P(k * 40 + 32) * PlainSums.Half;
            double most = 0.0, bestX = 0.0, bestY = 0.0;
            for (int t = 0; t < IslandValleys.Lookings; t++)
            {
                int i = Math.Min(n - 1, (int)Math.Floor(P(k * 40 + t * 2) * n)), j = Math.Min(n - 1, (int)Math.Floor(P(k * 40 + t * 2 + 1) * n));
                if (shore[j * n + i] - wide * 0.55 < IslandValleys.HillFromShore) continue;
                double x = -reach + i * Look, y = -reach + j * Look, from = 600.0;
                foreach (var h in hills) from = Math.Min(from, Math.Sqrt((h.x - x) * (h.x - x) + (h.y - y) * (h.y - y)) - 0.6 * (h.wide + wide));
                if (from <= most) continue;
                (most, bestX, bestY) = (from, x, y);
            }
            if (most > 0.0) hills.Add(new Hill { x = bestX, y = bestY, alongX = PlainSums.Cos(turn), alongY = PlainSums.Sin(turn), tall = tall, wide = wide, stretch = 1.0 + 0.9 * P(k * 40 + 33) });
        }
    }

    static void Heap(Hill h, double[] sum, double west, double south, double cell, int wide)
    {
        double far = 3.0 * h.wide * h.stretch;
        int i0 = Math.Max(0, (int)Math.Ceiling((h.x - far - west) / cell)), i1 = Math.Min(wide - 1, (int)Math.Floor((h.x + far - west) / cell)), j0 = Math.Max(0, (int)Math.Ceiling((h.y - far - south) / cell)), j1 = Math.Min(wide - 1, (int)Math.Floor((h.y + far - south) / cell));
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                double x = west + i * cell - h.x, y = south + j * cell - h.y, a = (x * h.alongX + y * h.alongY) / h.stretch, b = x * h.alongY - y * h.alongX, e = (a * a + b * b) / (h.wide * h.wide);
                if (e > 9.0) continue;
                double t = h.tall * PlainSums.Exp(-e);
                sum[j * wide + i] += t * t * t;
            }
    }

    public double[] On(double west, double south, double cell, int wide, double[] inland)
    {
        var sum = new double[wide * wide];
        foreach (var h in hills) Heap(h, sum, west, south, cell, wide);
        double top = 1.0;
        for (int c = 0; c < sum.Length; c++)
        {
            if (inland[c] <= 0.0) continue;
            double x = west + c % wide * cell, y = south + c / wide * cell, spur = 1.0 - Math.Abs(2.0 * PlainSums.Patch(r.seed + 17, x / IslandValleys.SpurAcross, y / IslandValleys.SpurAcross) - 1.0), bay = plain.InABay(x, y) * (1.0 - PlainSums.Edge(BayReach * 0.3, BayReach, inland[c]));
            sum[c] = (sum[c] > 1e-6 ? PlainSums.Pow(sum[c], 1.0 / 3.0) : 0.0) * (0.72 + 0.36 * spur) * PlainSums.Edge(-20.0, 90.0, inland[c]) * (1.0 - BayTakes * bay) + IslandValleys.LowFrom + IslandValleys.LowRise * inland[c] * (1.0 - 0.5 * bay);
            top = Math.Max(top, sum[c]);
        }
        double to = Math.Max(r.peak, 21.0) * Stands;
        for (int c = 0; c < sum.Length; c++)
            if (inland[c] <= 0.0) sum[c] = -1.0;
            else if (sum[c] > 20.0) sum[c] = 20.0 + (sum[c] - 20.0) * (to - 20.0) / Math.Max(top - 20.0, 1.0);
        return sum;
    }
}

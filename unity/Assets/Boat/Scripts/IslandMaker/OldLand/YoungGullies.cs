using System;

// What the rain has done to a hill too young for valleys (#1770): two or three deep gullies down its wet side, from under the top to the shore, each wandering a little and widening as it goes; its dry side is whole. The wet side is the one the ages' rain falls on (OldLand). Metres in double, only + - x / and roots.
public sealed class YoungGullies
{
    public const double Spread = 0.62, From = 0.07, Whole = 0.3, DeepOfPeak = 0.17, Deepest = 34.0, Wide = 9.0, Widens = 0.085, Wanders = 13.0, DryFrom = -0.05, WetFrom = 0.35;
    readonly double wetX, wetY, radius, deep;
    readonly double[] wayX, wayY, share;
    readonly int seed;

    public YoungGullies(IslandRecipe r)
    {
        double from = Seeded.Plan(r.seed, 1773) * PlainSums.Turn;
        (wetX, wetY, radius, seed) = (PlainSums.Cos(from), PlainSums.Sin(from), r.radius, r.seed);
        deep = Math.Min(Deepest, r.peak * DeepOfPeak);
        int many = Seeded.Plan(r.seed, 1790) < 0.5f ? 2 : 3;
        (wayX, wayY, share) = (new double[many], new double[many], new double[many]);
        for (int k = 0; k < many; k++)
        {
            double turn = from + (k - (many - 1) * 0.5) * Spread * (many == 2 ? 1.3 : 1.0) + (Seeded.Plan(r.seed, 1791 + k) - 0.5) * 0.3;
            (wayX[k], wayY[k], share[k]) = (PlainSums.Cos(turn), PlainSums.Sin(turn), 0.65 + 0.35 * Seeded.Plan(r.seed, 1795 + k));
        }
    }

    public double Wet(double x, double y)
    {
        double off = Math.Sqrt(x * x + y * y);
        return off < 1.0 ? 0.0 : PlainSums.Edge(DryFrom, WetFrom, (x * wetX + y * wetY) / off);
    }

    public double Cut(double x, double y)
    {
        double most = 0.0;
        for (int k = 0; k < wayX.Length; k++)
        {
            double down = x * wayX[k] + y * wayY[k];
            if (down < radius * From) continue;
            double aside = y * wayX[k] - x * wayY[k] + (PlainSums.Patch(seed + 81 + k, down / 85.0, 0.5) - 0.5) * 2.0 * Wanders * PlainSums.Edge(0.0, radius * 0.4, down), wide = Wide + Widens * down, far = Math.Abs(aside) / wide;
            if (far < 1.0) most = Math.Max(most, share[k] * deep * PlainSums.Edge(radius * From, radius * Whole, down) * (1.0 - far) * (1.0 + 0.35 * far));
        }
        return most;
    }
}

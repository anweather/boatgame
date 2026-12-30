using System;

// A low green island's worn hills brought down to what turf holds (#1770): on such land a dark oval of rock high in the grass has no reason for being there, so its brows are taken down till no slope inland is steeper than Steepest and the grass runs over all of it. Only ever lower, and never lower than the ground beside allows, so it makes no new hollow; the shore and a gorge's sides, which the water never wore, stay as they are.
public static class TurfHolds
{
    public const double Steepest = 0.8, LowPeak = 40.0, OverAGreatShore = 24.0, Corner = 1.4142135623730951;
    public const int Sweeps = 3;

    public static bool On(IslandRecipe recipe)
    {
        var kind = OldLandKind.Of(recipe.biome);
        return kind.turfed || kind.green && recipe.peak < LowPeak;
    }

    public static void Lay(double[] h, int[] holds, int wide, double cell, double from)
    {
        double side = Steepest * cell, corner = side * Corner;
        for (int sweep = 0; sweep < Sweeps; sweep++)
        {
            for (int c = wide + 1; c < h.Length - wide - 1; c++) Ease(c, -1);
            for (int c = h.Length - wide - 2; c > wide; c--) Ease(c, 1);
        }

        void Ease(int c, int way)
        {
            int i = c % wide;
            if (holds[c] == 0 || h[c] < from || i == 0 || i == wide - 1) return;
            double most = Math.Min(Math.Min(h[c + way], h[c + way * wide]) + side, Math.Min(h[c + way * (wide + 1)], h[c + way * (wide - 1)]) + corner);
            if (h[c] > most) h[c] += (most - h[c]) * holds[c] / 256.0;
        }
    }
}

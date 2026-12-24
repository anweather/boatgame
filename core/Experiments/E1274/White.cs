// The white islands against the pale noon horizon (#1672): one of each pale kind from 10 km to 2.5 km, as they are and with their dark foot, and how far their colour stands from the haze behind them.
using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static class White
{
    static readonly string[] Kinds = { "salt", "dryreef", "whalefall", "birdmount", "ice" };
    static readonly float[] From = { 10000f, 7000f, 5000f, 3500f, 2500f };

    static float Apart(Picture p, int horizon)
    {
        double most = 0;
        for (int x = 0; x < p.width; x++)
            for (int y = 2; y < horizon; y++)
            {
                double d = 0;
                for (int c = 0; c < 3; c++) d = Math.Max(d, Math.Abs(p.rgb[(y * p.width + x) * 3 + c] - p.rgb[(y * p.width) * 3 + c]));
                most = Math.Max(most, d);
            }
        return (float)most;
    }

    public static void Sheet(string folder, int seed)
    {
        const int W = 420, H = 70;
        var w = World1.Of(seed);
        var noon = Lit.Noon();
        var sheet = new Picture((W + 6) * Kinds.Length, (H + 4) * From.Length);
        for (int k = 0; k < Kinds.Length; k++)
        {
            var placed = w.placed.Where(p => p.recipe.biome.id == Kinds[k] && p.recipe.radius > 140f && !w.sites.cityKeys.Contains(p.key)).OrderBy(p => Seeded.Unit(seed, p.key, 7)).First();
            var isle = w.Isle(placed);
            isle.Make();
            for (int r = 0; r < From.Length; r++)
            {
                var pic = Look.Draw(isle.At(From[r]), From[r], 180f, noon, W, H, 2, 0.75f);
                Look.Paste(sheet, pic, k * (W + 6), r * (H + 4));
                if (r > 0) Console.WriteLine($"{isle.Line()} from {From[r] / 1000f:0.0} km: {Apart(pic, (int)(H * 0.75f) - 2):0} of 255 from the sky");
            }
        }
        sheet.Save(Path.Combine(folder, "white.png"));
    }
}

// Islands sailed toward from 30 km to 5 km (#1672), every 500 m: how far the outline moves between one look and the next but by growing (the shape drawn before, set at the new distance, against the shape drawn now), and what shows; and the approach drawn, the stand-in's way beside the own shape's.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class Approach
{
    public const float From = 30000f, To = 5000f, Every = 500f;
    static readonly float[] Drawn = { 20000f, 16000f, 14000f, 12500f, 11500f, 8000f, 5000f };

    static FarSkyline Line(ForestFar.Shape s, Isle i, float away, Vector2 toEye) => FarSkyline.Of(s, i.coarse.half, away, toEye, WorldShapes.Now, Outline.Eye, Outline.Pixel);

    static ForestFar.Shape At(Isle i, float away, bool standIns) => away - i.placed.recipe.Reach < MadeIslands.MakeWithin ? i.coarseShape : standIns ? i.standInShape : i.ownShape;

    static float Worst(Isle i, bool standIns)
    {
        float worst = 0f;
        for (int k = 0; k < OwnShape.Sides; k++)
        {
            var toEye = IslandShape.Compass(k * 360f / OwnShape.Sides);
            for (float away = From - Every; away >= To; away -= Every)
            {
                ForestFar.Shape before = At(i, away + Every, standIns), now = At(i, away, standIns);
                if (before == now) continue;
                worst = Mathf.Max(worst, FarSkyline.Moved(Line(before, i, away, toEye), Line(now, i, away, toEye)));
            }
        }
        return worst;
    }

    public static string Say(string folder, int seed, int count)
    {
        var w = World1.Of(seed);
        var isles = w.placed.Where(p => p.recipe.peak >= 40f && !w.sites.cityKeys.Contains(p.key)).OrderBy(p => Seeded.Unit(seed, p.key, 1672)).Take(count).Select(w.Isle).ToList();
        Work.Each(isles, i => i.Make());
        var said = new StringBuilder("| island | the outline moves at most, but by growing: with the stand-in | with its own shape | tops over the horizon at |\n|---|---|---|---|\n");
        var noon = Lit.Noon();
        const int W = 420, H = 90;
        var lines = new string[isles.Count];
        System.Threading.Tasks.Parallel.For(0, isles.Count, k =>
        {
            var i = isles[k];
            float seen = From;
            while (seen > To && Line(i.ownShape, i, seen, Vector2.up).highest < 1f) seen -= Every;
            lines[k] = $"| {k + 1}: {i.Line()} | {Worst(i, true):0.00} | {Worst(i, false):0.00} | {seen / 1000f:0.0} km |";
            var sheet = new Picture(W * 2 + 6, (H + 4) * Drawn.Length);
            for (int r = 0; r < Drawn.Length; r++)
                for (int c = 0; c < 2; c++)
                {
                    bool near = Drawn[r] - i.placed.recipe.Reach < MadeIslands.MakeWithin;
                    Look.Paste(sheet, Look.Draw(near ? i.coarse : c == 0 ? i.standIn : i.own, Drawn[r], 180f, noon, W, H, 3, 0.8f), c * (W + 6), r * (H + 4));
                }
            sheet.Save(Path.Combine(folder, $"approach-{k + 1}.png"));
        });
        foreach (var line in lines) said.AppendLine(line);
        return said.ToString();
    }
}

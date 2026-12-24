// The smoke over a smoking cone and a village and the birds over a bird mountain (#1672), drawn from 20 km to 3 km at noon, against a low sun and by night, by the far view's own rules (FarSights).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Sights
{
    static readonly float[] From = { 25000f, 20000f, 15000f, 10000f, 6000f, 3500f };
    static readonly Vector2 Wind = new(7f, 2f);

    static FarSmoke Handed(IslandSmoke s) => new() { at = s.at, foot = s.foot, top = s.top, wide = s.wide, stormHides = s.stormHides, burns = s.burns };

    public static void Sheet(string folder, int seed)
    {
        const int W = 640, H = 130;
        var w = World1.Of(seed);
        foreach (string id in new[] { "cone", "birdmount", "downs" })
        {
            var some = w.placed.Where(p => p.recipe.biome.id == id && !w.sites.cityKeys.Contains(p.key)).OrderByDescending(p => p.recipe.peak).ToList();
            foreach (var (name, placed) in new[] { ("great", some[0]), ("middling", some[some.Count / 2]) })
            {
                var isle = w.Isle(placed);
                isle.Make();
                bool village = id == "downs";
                if (village) isle.coarseShape.smoke = FarSights.Smoke(Handed(MadeIslands.SmokeOf(placed, LandPeople.Village)), isle.coarseShape, isle.coarse.half, placed.recipe.seed);
                var s = id == "birdmount" ? isle.coarseShape.birds : isle.coarseShape.smoke;
                var specks = new List<FarSpeck>();
                var lits = new[] { (Lit.Noon(), 1f), (Lit.Low(), 1f), (Lit.Night(), 0f) };
                var sheet = new Picture((W + 6) * lits.Length, (H + 4) * From.Length);
                for (int c = 0; c < lits.Length; c++)
                {
                    FarSights.At(s, 1000.0, Wind, lits[c].Item2, specks);
                    for (int r = 0; r < From.Length; r++) Look.Paste(sheet, Look.Draw(isle.At(From[r]), From[r], 180f, lits[c].Item1, W, H, 2, 0.85f, true, specks), c * (W + 6), r * (H + 4));
                }
                sheet.Save(Path.Combine(folder, $"sights-{id}-{name}.png"));
                Console.WriteLine($"{isle.Line()}: {s.kind} from {s.at.y:0} m, {s.high:0} m high, {s.wide:0} m wide; its top over the horizon from {Reach.OverHorizon(WorldShapes.Now, Outline.Eye, FarSights.Top(s)) / 1000f:0.0} km, the island's from {Reach.OverHorizon(WorldShapes.Now, Outline.Eye, isle.coarse.highest) / 1000f:0.0} km");
            }
        }
    }
}

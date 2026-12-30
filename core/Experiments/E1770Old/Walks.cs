// The walk from an island's landing up to its view (#1770), said as the ashore bench takes its eyes: one every hundred metres of the footpath at a walker's height, looking along it, and at the view one eye over the valleys and one back at the top: `walk <world> <key> <on|off> [most eyes]`.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class Walks
{
    const float Every = 100f, Ahead = 26f, Eye = 1.7f;

    static string N(Vector3 v) => string.Join(":", new[] { v.x, v.y, v.z }.Select(x => x.ToString("0.0", CultureInfo.InvariantCulture)));

    public static void Said(int seed, int key, bool on, int most)
    {
        IslandWorld.Current.OldLand = on;
        IslandPlantsSwitch.On = HomesLand.On = TrailsToViews.On = true;
        IslandsKept.Folder = null;
        var source = MadeIslands.Use();
        IslandHomes.Islands = s => source.PlacedIn(s);
        var p = source.PlacedIn(seed).Find(x => x.key == key);
        var into = new List<IslandPlan>();
        source.In(seed, p.i, p.j, into);
        var plan = into.Find(i => (i.centre - p.centre).sqrMagnitude < 1f);
        var ground = HomesLand.Under(plan.made);
        var shape = ground.shape;
        var trail = IslandGrowth.For(shape, source.SitesOf(seed, key), seed, GroundLayers.WeatherFrom(seed), ground).trail;
        var line = IslandPlantsHanded.Rounded(IslandPlantsHanded.Walked(trail.points, unchecked(shape.recipe.seed * 31 + seed * 7919)));
        if (on) line = TrailKeptGentle.Kept(line, trail.points, q => shape.Height(q));
        Vector2 On(float d)
        {
            for (int k = 1; k < line.Count; k++)
            {
                float l = (line[k] - line[k - 1]).magnitude;
                if (d <= l) return Vector2.Lerp(line[k - 1], line[k], d / Mathf.Max(l, 1e-4f));
                d -= l;
            }
            return line[line.Count - 1];
        }
        float whole = 0f;
        for (int k = 1; k < line.Count; k++) whole += (line[k] - line[k - 1]).magnitude;
        Vector3 Stood(Vector2 at) => new(at.x, shape.Height(at) + Eye, at.y);
        var eyes = new List<string>();
        for (float d = 2f; d < whole - 25f && eyes.Count < most; d += Every)
        {
            Vector3 a = Stood(On(d)), b = Stood(On(Mathf.Min(whole, d + Ahead)));
            b.y = a.y + Mathf.Clamp(b.y - a.y, -4f, 9f);
            eyes.Add($"at{N(a)}>{N(b)}");
        }
        var view = Stood(trail.view);
        float best = -1f, toward = 0f;
        for (int k = 0; k < 24; k++)
        {
            float worth = 0f;
            for (int q = -2; q <= 2; q++)
            {
                var way = IslandShape.Compass(k * 15f + q * 12f);
                float steepest = float.MinValue;
                for (float d = 6f; d < 420f; d += 6f)
                {
                    float h = shape.Height(trail.view + way * d), up = (h - view.y) / d;
                    if (up <= steepest) continue;
                    steepest = up;
                    if (h > 1.5f && h < view.y - 6f) worth += 1f;
                    if (up > 0f) worth -= 0.6f;
                }
            }
            if (worth > best) (best, toward) = (worth, k * 15f);
        }
        var over = trail.over != Vector2.zero ? trail.over : IslandShape.Compass(toward);
        eyes.Add($"at{N(view)}>{N(view + new Vector3(over.x * 30f, -6f, over.y * 30f))}");
        var back = On(whole - 16f);
        var to = view - Stood(back);
        eyes.Add($"at{N(Stood(back))}>{N(Stood(back) + to.normalized * 30f)}");
        Console.Error.WriteLine($"{seed}:{key} {(on ? "new" : "today")}: {whole:0} m to the view at {view.y - Eye:0} m, {shape.recipe.Line()}; lakes {shape.Water?.lakes.Count}, tors {shape.Old?.Tors().Count() ?? 0}");
        Console.WriteLine(string.Join(",", eyes));
    }
}

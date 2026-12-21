// Experiment #1301 (T162): would a made island's ground read as real if its age and its weather side shaped it? dotnet run --project core/Experiments/E1301 -c Release -- <folder> [<real heights folder>]
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    static readonly string[] HighBiomes = { "cone", "jungle", "palms", "pines" };
    static readonly float[] Ages = { 0.1f, 0.5f, 0.9f };

    static (float weather, float lee) Dissection(Relief r, Vector2 middle, Vector2 weather, float radius, float blurMetres)
    {
        var smooth = r.Blurred(blurMetres);
        double[] sum = new double[2];
        int[] n = new int[2];
        float peak = 0f;
        for (int y = 0; y < r.height; y++)
            for (int x = 0; x < r.width; x++)
                if ((r.At(x, y) - middle).magnitude < radius) peak = Mathf.Max(peak, r[x, y]);
        for (int y = 2; y < r.height - 2; y++)
            for (int x = 2; x < r.width - 2; x++)
            {
                var d = r.At(x, y) - middle;
                if (d.magnitude > radius || r[x, y] < 0.1f * peak) continue;
                int side = Vector2.Dot(d, weather) > 0f ? 0 : 1;
                sum[side] += Mathf.Abs(r[x, y] - smooth[x, y]);
                n[side]++;
            }
        return ((float)(sum[0] / Math.Max(n[0], 1) / peak), (float)(sum[1] / Math.Max(n[1], 1) / peak));
    }

    static (float weather, float lee) Channels(Func<Vector2, float> height, float reach, Vector2 weather, float least)
    {
        int n = Mathf.Clamp(Mathf.CeilToInt(2f * reach / 4f), 32, 400);
        float step = 2f * reach / (n - 1);
        var h = new float[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) h[j * n + i] = height(new Vector2(-reach + i * step, -reach + j * step));
        var f = new Flood(h, n, n, step);
        float a = 0f, b = 0f;
        for (int c = 0; c < n * n; c++)
        {
            if (h[c] < 2f || f.area[c] < least) continue;
            var p = f.At(c, new Vector2(-reach, -reach));
            if (Vector2.Dot(p, weather) > 0f) a += step;
            else b += step;
        }
        return (a, b);
    }

    static Picture Painted(Func<Vector2, float> height, Worn worn, float reach, int size)
    {
        var r = Relief.Of(height, reach, 2f);
        r.paint = new Color[r.h.Length];
        for (int y = 1; y < r.height - 1; y++)
            for (int x = 1; x < r.width - 1; x++)
            {
                var c = worn.Paint(r.At(x, y), r[x, y], r.Gradient(x, y).magnitude, worn.shape.recipe.peak);
                r.paint[y * r.width + x] = c;
            }
        var pic = r.Hillshade(size, 1.3f);
        var w = worn.weather;
        Land2.Line(pic, size * 0.5f + w.x * size * 0.36f, size * 0.5f - w.y * size * 0.36f, size * 0.5f + w.x * size * 0.47f, size * 0.5f - w.y * size * 0.47f, new Color(0.9f, 0.1f, 0.1f), 3);
        return pic;
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1301";
        string real = args.Length > 1 ? args[1] : null;
        Directory.CreateDirectory(folder);
        var weather = GroundLayers.WeatherFrom(1);
        Console.WriteLine($"the weather comes from bearing {IslandShape.Bearing(weather):0} (world seed 1)");
        var shapes = Land2.High(r => HighBiomes.Contains(r.biome.id) && r.peak >= 60f && r.form != Landform.Twins, 8, 300);
        Console.WriteLine("| island | its own age | age | dissection, weather / lee | channel length m (catchment over 3,000 m2), weather / lee | landings |");
        Console.WriteLine("|---|---|---|---|---|---|");
        var rows = new List<Picture>();
        foreach (var shape in shapes)
        {
            var rec = shape.recipe;
            float reach = rec.OwnLandReach + 20f;
            var row = new List<Picture>();
            foreach (float age in Ages.Append(Worn.AgeOf(rec)))
            {
                var worn = new Worn(shape, weather, age);
                var trial = new RaisedTrial(shape, false) { lift = worn.Lift };
                var relief = Relief.Of(trial.Natural, reach, 2f);
                var dis = Dissection(relief, Vector2.zero, weather, reach, 0.08f * rec.radius);
                var ch = Channels(trial.Natural, reach, weather, 3000f);
                var ground = Land2.Grounds(shape, trial.Natural, shape.BeachAt);
                int landings = IslandCheck.Landings(trial.Natural, ground, rec.Reach).Count;
                Console.WriteLine($"| {rec.biome.id} {rec.form} r {rec.radius:0} m peak {rec.peak:0} m (seed {rec.seed}) | {Worn.AgeOf(rec):0.00} | {age:0.00} | {dis.weather:0.000} / {dis.lee:0.000} | {ch.weather:0} / {ch.lee:0} | {landings} |");
                row.Add(Painted(trial.Natural, worn, reach, 240));
            }
            rows.Add(Relief.Row(row.Take(3).ToList(), 4));
        }
        Relief.Column(rows.Take(4).ToList()).Save(Path.Combine(folder, "ages-1.png"));
        Relief.Column(rows.Skip(4).ToList()).Save(Path.Combine(folder, "ages-2.png"));

        var old = shapes.First(s => s.recipe.radius > 150f);
        var oldWorn = new Worn(old, weather, 0.9f);
        var oldTrial = new RaisedTrial(old, false) { lift = oldWorn.Lift };
        var young = new RaisedTrial(old, false);
        float peakOld = old.recipe.peak;
        var views = new List<Picture>();
        foreach (var (h, name) in new[] { ((Func<Vector2, float>)young.Natural, "young"), (oldTrial.Natural, "old") })
            views.Add(Relief.Row(new[] { Land2.View(h, weather * 1000f, 2f, -weather, -1f, 420, 200, 0.9f, 2500f, peakOld), Land2.View(h, -weather * 1000f, 2f, weather, -1f, 420, 200, 0.9f, 2500f, peakOld) }));
        Relief.Column(views).Save(Path.Combine(folder, "from-the-sea.png"));

        if (real == null) return;
        var trades = IslandShape.Compass(60f);
        var places = new (string name, float s, float n, float w, float e, float lat, float lon, float radius)[]
        {
            ("kohala", 19.93f, 20.27f, -155.93f, -155.58f, 20.086f, -155.717f, 14000f),
            ("oahu", 21.25f, 21.73f, -158.29f, -157.64f, 21.45f, -157.86f, 14000f),
            ("kauai", 21.86f, 22.24f, -159.80f, -159.28f, 22.07f, -159.50f, 20000f),
            ("maunaloa", 19.15f, 19.55f, -155.95f, -155.45f, 19.475f, -155.608f, 30000f),
        };
        var pics = new List<Picture>();
        foreach (var pl in places)
        {
            var r = Relief.Real(real, pl.name);
            var c = Land2.LatLon(r, pl.s, pl.n, pl.w, pl.e, pl.lat, pl.lon);
            var dis = Dissection(r, c, trades, pl.radius, 0.08f * pl.radius);
            Console.WriteLine($"{pl.name}: dissection within {pl.radius / 1000:0} km of {pl.lat:0.00}, {pl.lon:0.00}, the trade wind's side (from 60 degrees) / the lee: {dis.weather:0.000} / {dis.lee:0.000}");
            if (pl.name != "oahu") pics.Add(r.Hillshade(360));
        }
        Relief.Row(pics).Save(Path.Combine(folder, "real.png"));
    }
}

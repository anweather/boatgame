// The rain's numbers tried one set against another (#1543): each set's three islands from above and from the sea in one sheet, with their readings.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Tune
{
    static RainTrial.Pass[] Set(double[] v)
    {
        var p = RainTrial.Passes();
        p[0].drops = v[0]; p[1].drops = v[1]; p[2].drops = v[2];
        p[0].erode = v[3]; p[1].erode = v[4]; p[2].erode = v[5];
        p[0].capacity = v[6]; p[1].capacity = v[6]; p[2].capacity = v[6] * 0.75;
        p[0].stretch = v[7];
        p[0].most = v[8]; p[1].most = v[9]; p[2].most = v[10];
        p[0].brush = (int)v[11];
        return p;
    }

    public static void Run(string folder, List<(string name, IslandShape shape)> islands, Vector2 weather, string[] sets)
    {
        Directory.CreateDirectory(folder);
        var rows = new Picture[sets.Length * islands.Count, 2];
        var said = new string[sets.Length * islands.Count];
        Parallel.For(0, said.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, q =>
        {
            var (name, shape) = islands[q % islands.Count];
            var ground = new RainTrial(shape, shape.Natural, Set(sets[q / islands.Count].Split(',').Select(x => double.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray()));
            float reach = shape.recipe.OwnLandReach + 20f;
            var fine = Relief.Of(ground.Natural, reach, 4f);
            said[q] = Reading.Of(fine).Row($"{sets[q / islands.Count]} {name} peak {fine.peak:0}");
            rows[q, 0] = fine.Crop((int)(fine.width * 0.12f), (int)(fine.height * 0.12f), (int)(fine.width * 0.76f), (int)(fine.height * 0.76f)).Hillshade(330);
            rows[q, 1] = Program.FromTheSea(ground.Natural, shape, weather, 500, 170);
        });
        foreach (var s in said) Console.WriteLine(s);
        for (int s = 0; s < sets.Length; s++)
        {
            var row = Enumerable.Range(0, islands.Count).Select(i => Relief.Column(new[] { rows[s * islands.Count + i, 0] })).ToList();
            var sea = Enumerable.Range(0, islands.Count).Select(i => rows[s * islands.Count + i, 1]).ToList();
            Relief.Column(new[] { Relief.Row(row), Relief.Row(sea) }).Save(Path.Combine(folder, $"tune-{s}.png"));
        }
    }
}

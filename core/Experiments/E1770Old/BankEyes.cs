// Where to stand by the water of a worn island (#1770, #1756), said as the ashore bench takes its eyes: `bank <world> <key>`, one from the air, one on a river's bank, one by its longest brook, one where water comes into a lake.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class BankEyes
{
    static string N(params float[] v) => string.Join(":", Array.ConvertAll(v, a => a.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)));

    public static void Said(int world, int key)
    {
        IslandPlantsSwitch.On = HomesLand.On = TrailsToViews.On = true;
        GorgesAnswered.Fill();
        GorgeSwitch.On = true;
        IslandWorld.Current.OldLand = IslandWorld.Current.RiversToFollow = true;
        var source = MadeIslands.Use();
        (source.rivered, source.brooked, source.Only) = (true, true, key);
        var p = source.PlacedIn(world).First(q => q.key == key);
        var into = new List<IslandPlan>();
        source.In(world, p.i, p.j, into);
        var made = into[0].made;
        float H(Vector2 q) => made.Shape(q, out _, out _, out _);
        var shape = HomesLand.Under(made).shape;
        var water = Watered.Water(made, out var rivers, out var brooks).OrderByDescending(w => w.Count).ToList();
        string By(Vector2 at, Vector2 to, float up, float down) => $"at{N(at.x, H(at) + up, at.y)}>{N(to.x, H(to) + down, to.y)}";
        string Bank(List<Vector2> line, int k, int ahead, float aside)
        {
            Vector2 at = line[k], way = (line[Mathf.Min(k + 8, line.Count - 1)] - line[Mathf.Max(k - 8, 0)]).normalized;
            return By(at + new Vector2(-way.y, way.x) * aside, line[Mathf.Clamp(k + ahead, 0, line.Count - 1)], 1.7f, 0.5f);
        }
        float reach = p.recipe.OwnLandReach;
        var eyes = new List<string> { $"at{N(reach * 0.35f, shape.recipe.peak + reach * 0.35f, -reach * 0.5f)}>{N(0f, 10f, 0f)}" };
        if (rivers != null)
        {
            var line = rivers.courses[0].steps.Select(q => q.at).ToList();
            float every = RiverCourse.Every;
            eyes.Add(Bank(line, line.Count * 62 / 100, (int)(-16f / every), 6f));
        }
        if (brooks != null && brooks.brooks.Count > 0)
        {
            var line = brooks.brooks.OrderByDescending(b => b.Length).First().steps.Select(q => q.at).ToList();
            eyes.Add(Bank(line, line.Count / 2, -44, 3.5f));
        }
        foreach (var lake in shape.Water?.lakes ?? new List<HillLake>())
        {
            var comes = water.Find(w => lake.Within(w[^1], 14f));
            if (comes == null) continue;
            Vector2 at = comes[Mathf.Max(0, comes.Count - 60)], ends = comes[^1];
            eyes.Add(By(at + (at - ends).normalized * 4f + Vector2.Perpendicular((at - ends).normalized) * 3f, ends + (ends - at).normalized * 20f, 2.6f, 0f));
            break;
        }
        Console.WriteLine(string.Join(",", eyes));
        Console.Error.WriteLine($"{key} {p.recipe.biome.id}: {rivers?.courses.Count ?? 0} rivers, {brooks?.brooks.Count ?? 0} brooks, {shape.Water?.lakes.Count ?? 0} lakes");
    }
}

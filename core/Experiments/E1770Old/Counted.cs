// What stands on the islands near home (#1770), a line an island: `count <from world> <to world> <islands a world> <on|off>`: landings, sites, homes, ways and how steep, the way to the view, finds, flat ground, lakes and streams. Run twice and set side by side by counted.py.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Counted
{
    public static void Run(int from, int to, int each, bool on, bool great = false)
    {
        IslandWorld.Current.OldLand = IslandWorld.Current.RiversToFollow = on;
        IslandPlantsSwitch.On = HomesLand.On = TrailsToViews.On = true;
        IslandsKept.Folder = null;
        var source = MadeIslands.Use();
        IslandHomes.Islands = seed => source.PlacedIn(seed);
        Console.WriteLine("world\tkey\tbiome\tform\tradius\tpeak\ttop\tlandings\tarc\tsites\tplaces\thomes\tways\twaykm\twaysteep\ttrail\ttrailsteep\tview\tsights\tfinds\tflat\tlakes\trivers\tgorges\tstays");
        for (int world = from; world <= to; world++)
        {
            int seed = world;
            var near = source.PlacedIn(seed).Where(p => source.GrantOf(seed, p) is not (SiteGrant.City or SiteGrant.Wild) && OldLandKind.YearsOf(p.recipe) > 0 && p.recipe.form == Landform.Valleys == great).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).Take(each).ToList();
            var lines = new string[near.Count];
            Parallel.For(0, near.Count, new ParallelOptions { MaxDegreeOfParallelism = 2 }, k => lines[k] = Line(source, seed, near[k]));
            foreach (var l in lines) Console.WriteLine(l);
        }
    }

    static string Line(MadeIslands source, int seed, PlacedIsland p)
    {
        var into = new List<IslandPlan>();
        source.In(seed, p.i, p.j, into);
        var plan = into.Find(i => (i.centre - p.centre).sqrMagnitude < 1f);
        var sites = source.SitesOf(seed, p.key);
        var ground = HomesLand.Under(plan.made);
        var shape = ground.shape;
        var homes = plan.made as HomesLand;
        float km = 0f, steep = 0f, top = 0f, flat = 0f;
        foreach (var w in shape.ways)
        {
            if (w.kind == WayKind.Bridge) continue;
            for (int i = 1; i < w.points.Count; i++)
            {
                Vector2 a = new(w.points[i - 1].x, w.points[i - 1].z), b = new(w.points[i].x, w.points[i].z);
                km += (b - a).magnitude * 0.001f;
            }
            steep = Mathf.Max(steep, Steepest(w.points.Select(q => new Vector2(q.x, q.z)).ToList(), shape.Height));
        }
        float reach = shape.recipe.OwnLandReach;
        for (float y = -reach; y <= reach; y += 6f)
            for (float x = -reach; x <= reach; x += 6f)
            {
                var at = new Vector2(x, y);
                float h = shape.Height(at);
                top = Mathf.Max(top, h);
                if (h < 1.5f) continue;
                float dx = shape.Height(at + new Vector2(3f, 0f)) - shape.Height(at - new Vector2(3f, 0f)), dy = shape.Height(at + new Vector2(0f, 3f)) - shape.Height(at - new Vector2(0f, 3f));
                if (dx * dx + dy * dy < 36f * 0.04f) flat += 0.0036f;
            }
        var growth = IslandGrowth.For(shape, sites, seed, GroundLayers.WeatherFrom(seed), ground);
        int finds = (TrailFinds.On(plan) != null ? 1 : 0) + (ViewTrails.On(plan) != null ? 1 : 0);
        var r = shape.recipe;
        return string.Join("\t", seed, p.key, r.biome.id, r.form, r.radius.ToString("0"), r.peak.ToString("0"), top.ToString("0.0"), IslandCheck.Landings(shape).Count, IslandCheck.Landings(shape).Sum(l => l.arc).ToString("0"), sites.sites.Count, homes?.places.Count ?? 0, homes?.places.Sum(h => h.Homes.Count()) ?? 0, shape.ways.Count, km.ToString("0.00"), steep.ToString("0.00"), growth.trail.length.ToString("0"), growth.trail.steepest.ToString("0.00"), growth.trail.points.Count > 0 ? shape.Height(growth.trail.view).ToString("0.0") : "0", sites.views?.Trailed ?? 0, finds, flat.ToString("0.0"), shape.Water?.lakes.Count ?? 0, shape.rivers.Count, shape.gorge != null ? 1 : 0, shape.Old?.gorge != null ? 1 : 0);
    }

    static float Steepest(List<Vector2> line, Func<Vector2, float> height)
    {
        float most = 0f;
        for (int i = 1; i < line.Count; i++)
        {
            float l = (line[i] - line[i - 1]).magnitude;
            for (float d = 0f; d + 3f <= l; d += 3f) most = Mathf.Max(most, Mathf.Abs(height(Vector2.Lerp(line[i - 1], line[i], (d + 3f) / l)) - height(Vector2.Lerp(line[i - 1], line[i], d / l))) / 3f);
        }
        return most;
    }
}

public static class HomesAsked
{
    public static void Said(int seed, int key)
    {
        foreach (bool on in new[] { false, true })
        {
            IslandWorld.Current.OldLand = IslandWorld.Current.RiversToFollow = on;
            IslandPlantsSwitch.On = HomesLand.On = true;
            var source = MadeIslands.Use();
            IslandHomes.Islands = s => source.PlacedIn(s);
            var p = source.PlacedIn(seed).Find(x => x.key == key);
            var into = new List<IslandPlan>();
            source.In(seed, p.i, p.j, into);
            var plan = into.Find(i => (i.centre - p.centre).sqrMagnitude < 1f);
            var homes = plan.made as HomesLand;
            foreach (var s in source.SitesOf(seed, key).sites) Console.WriteLine($"{on} {s.type.id} at {s.at} height {s.height:0.0}");
            Console.WriteLine($"{on}: laid {homes?.places.Count ?? 0}, homes {string.Join(",", homes?.places.Select(h => h.Homes.Count()) ?? new int[0])}, left out {string.Join("; ", homes?.leftOut ?? new List<string>())}");
        }
    }
}

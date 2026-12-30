// The same places to look from on an island today and worn (#1770), said as the ashore bench takes them: a raft 600 m off the landing's shore, the beach looking up, and each land's own highest view.
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public static class EyesTold
{
    public static (IslandShape was, IslandShape now, PlacedIsland placed) Both(int seed, int key)
    {
        IslandShape Made(bool on, out PlacedIsland p)
        {
            IslandWorld.Current.OldLand = on;
            var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
            var w = WorldSites.Make(seed, placed);
            p = placed.Find(x => x.key == key);
            return IslandMaker.Fitted(p.recipe, out _);
        }
        var was = Made(false, out _);
        return (was, Made(true, out var at), at);
    }

    static string N(params float[] v) => string.Join(":", Array.ConvertAll(v, x => x.ToString("0.0", CultureInfo.InvariantCulture)));

    public static Vector3 Top(IslandShape s)
    {
        var best = Vector3.zero;
        float reach = s.recipe.OwnLandReach;
        for (float z = -reach; z <= reach; z += 8f)
            for (float x = -reach; x <= reach; x += 8f)
                if (s.Height(new Vector2(x, z)) is var h && h > best.y) best = new Vector3(x, h, z);
        return best;
    }

    public static void Said(int seed, int key)
    {
        var (was, now, _) = Both(seed, key);
        Vector3 topWas = Top(was), topNow = Top(now);
        var shore = IslandCheck.Landings(was)[0].shore;
        var outward = (shore - new Vector2(topNow.x, topNow.z)).normalized;
        var raft = shore + outward * 600f;
        var beach = shore - outward * 2f;
        float up = Mathf.Max(8f, topNow.y * 0.4f);
        string sea = $"at{N(raft.x, 2.2f, raft.y)}>{N(topNow.x, up, topNow.z)}", sand = $"at{N(beach.x, Mathf.Max(was.Height(beach), 0.2f) + 1.7f, beach.y)}>{N(topNow.x, Mathf.Max(12f, topNow.y * 0.75f), topNow.z)}";
        string High(Vector3 top) => $"at{N(top.x + outward.x * 3f, top.y + 7f, top.z + outward.y * 3f)}>{N(shore.x, 0f, shore.y)}";
        Console.WriteLine($"{sea} {sand} {High(topWas)} {High(topNow)}");
    }
}

public static class ShoresHeld
{
    public static void Said(int from, int to, int each)
    {
        int looked = 0, lost = 0;
        for (int seed = from; seed <= to; seed++)
        {
            IslandWorld.Current.OldLand = true;
            var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
            var w = WorldSites.Make(seed, placed);
            placed.RemoveAll(p => p.recipe.Years == 0);
            placed.Sort((a, b) => World.Distance(a.centre, World.HomeCentre).CompareTo(World.Distance(b.centre, World.HomeCentre)));
            for (int k = 0; k < each; k++)
            {
                var p = placed[k];
                IslandShape Settled(IslandRecipe r)
                {
                    var shape = IslandMaker.Fitted(r, out _);
                    IslandMaker.Settle(shape, w.GrantOf(p));
                    return shape;
                }
                IslandShape was = Settled(p.recipe.Young()), now = Settled(p.recipe);
                foreach (var l in IslandCheck.Landings(was))
                {
                    looked++;
                    int half = Mathf.RoundToInt(l.arc / IslandCheck.BearingStep) / 2;
                    bool kept = false;
                    for (int b = -half; b <= half && !kept; b++) kept = IslandCheck.Landable(q => now.Height(q), q => now.GroundAt(q), IslandShape.Compass(l.bearing + b * IslandCheck.BearingStep), now.recipe.Reach, out _);
                    if (kept) continue;
                    lost++;
                    Console.WriteLine($"{seed} {p.key} {p.recipe.biome.id} {p.recipe.radius:0}: the landing at {l.bearing}, {l.arc} wide, is gone");
                }
            }
        }
        Console.WriteLine($"{looked} landings of today looked for, {lost} gone");
    }
}

public static class HomeTried
{
    public static void Sheet(string folder)
    {
        var home = IslandPlan.Home(1);
        var g = home.Grown;
        const int Cell = 1024;
        int wide = Mathf.CeilToInt(g.half * 2f / 4f / 8f) * 8 + 1;
        var a = new AgesAsked { seed = 1770, wide = wide, cell = Cell, years = 26000, soft = 60000, soil = 150000, creep = 3000, softStands = 260, hardStands = 480, widens = 7000, ground = new int[wide * wide], holds = new int[wide * wide] };
        Vector2 At(int c) => g.centre + new Vector2((c % wide - wide / 2) * 4f, (c / wide - wide / 2) * 4f);
        for (int c = 0; c < a.ground.Length; c++)
        {
            var p = At(c);
            float h = g.Shape(p, out _, out _, out float ashore);
            a.ground[c] = Mathf.RoundToInt(h * 100f) * 655;
            float held = Mathf.Min(IslandShape.Edge(20f, 70f, ashore), IslandShape.Edge(10f, 80f, g.KeptOutside(p)), IslandShape.Edge(10f, 70f, g.StreamDistance(p)));
            a.holds[c] = Mathf.RoundToInt(held * 256f);
        }
        a.RainFrom(Mathf.RoundToInt(g.weatherFrom.x * 100f), Mathf.RoundToInt(g.weatherFrom.y * 100f));
        var worn = new LongAges(a);
        Relief Drawn(int[] from)
        {
            var r = new Relief(wide, wide, 4f);
            for (int c = 0; c < from.Length; c++) r.h[c] = from[c] / 65536f;
            r.Peaked();
            return r;
        }
        Relief was = Drawn(a.ground), now = Drawn(worn.ground);
        Console.WriteLine(Reading.Head);
        Console.WriteLine(Reading.Of(was).Row("home today"));
        Console.WriteLine(Reading.Of(now).Row("home worn, a trial"));
        Relief.Row(new List<Picture> { was.Hillshade(900), now.Hillshade(900) }).Save(System.IO.Path.Combine(folder, "home-trial.png"));
    }
}

public static class LandingAsked
{
    public static void Said(int seed, int key, float bearing)
    {
        foreach (bool on in new[] { false, true })
        {
            IslandWorld.Current.OldLand = on;
            var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
            var w = WorldSites.Make(seed, placed);
            var p = placed.Find(x => x.key == key);
            var shape = IslandMaker.Fitted(p.recipe, out _);
            IslandMaker.Settle(shape, w.GrantOf(p));
            for (float b = bearing - 3f; b <= bearing + 3f; b += 3f)
            {
                bool good = IslandCheck.Landable(q => shape.Height(q), q => shape.GroundAt(q), IslandShape.Compass(b), shape.recipe.Reach, out var shore);
                var way = IslandShape.Compass(b);
                Console.WriteLine($"{on} {b}: {good} shore {shore.magnitude:0.0} inland {shape.Height(way * (shore.magnitude - IslandCheck.InlandLook)):0.00} ground {shape.GroundAt(way * (shore.magnitude - 2f))} height {shape.Height(way * (shore.magnitude - 2f)):0.00} slope {(shape.Height(way * (shore.magnitude - 4f)) - shape.Height(way * shore.magnitude)) / 4f:0.00}");
            }
        }
    }
}

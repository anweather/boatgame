// The islands near home that can wear and the eyes on them for the game itself (#1770): `near <world>` lists them, `try <world> <key ...>` writes the file a scripted player follows (-home-try <file>.isle.txt): from the raft, the beach, each land's own highest view, above and the houses, `come <world> <key ...>` the raft coming nearer from 2.6 km, and `walk <world> <on|off> <key ...>` the way from the landing to the view.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class Tried
{
    static MadeIslands Source(bool on)
    {
        IslandWorld.Current.OldLand = on;
        IslandPlantsSwitch.On = HomesLand.On = TrailsToViews.On = true;
        IslandsKept.Folder = null;
        var source = MadeIslands.Use();
        IslandHomes.Islands = seed => source.PlacedIn(seed);
        return source;
    }

    static IEnumerable<PlacedIsland> Wearing(MadeIslands source, int seed) => source.PlacedIn(seed).Where(p => source.GrantOf(seed, p) is not (SiteGrant.City or SiteGrant.Wild) && OldLandKind.YearsOf(p.recipe) > 0).OrderBy(p => World.Distance(p.centre, World.HomeCentre));

    public static void Near(int seed)
    {
        foreach (var p in Wearing(Source(true), seed).Take(400)) Console.WriteLine($"{p.key}\t{p.recipe.biome.id}\t{p.recipe.form}\tradius {p.recipe.radius:0}\tpeak {p.recipe.peak:0}\t{World.Distance(p.centre, World.HomeCentre):0} m from home at {p.centre.x:0} {p.centre.y:0}");
    }

    static (IslandShape shape, IslandGrowth growth, HomesLand homes, PlacedIsland p) Made(int seed, int key, bool on)
    {
        var source = Source(on);
        var p = source.PlacedIn(seed).Find(x => x.key == key);
        var into = new List<IslandPlan>();
        source.In(seed, p.i, p.j, into);
        var plan = into.Find(i => (i.centre - p.centre).sqrMagnitude < 1f);
        var ground = HomesLand.Under(plan.made);
        return (ground.shape, IslandGrowth.For(ground.shape, source.SitesOf(seed, key), seed, GroundLayers.WeatherFrom(seed), ground), plan.made as HomesLand, p);
    }

    public static (IslandShape was, IslandShape now, PlacedIsland p) Pair(int seed, int key)
    {
        var was = Made(seed, key, false);
        var now = Made(seed, key, true);
        return (was.shape, now.shape, now.p);
    }

    static string N(params float[] v) => string.Join(" ", Array.ConvertAll(v, x => x.ToString("0.0", CultureInfo.InvariantCulture)));

    static string N(Vector3 v) => N(v.x, v.y, v.z);

    public static void Eyes(int seed, int[] keys)
    {
        Console.WriteLine("fair");
        foreach (int key in keys)
        {
            var was = Made(seed, key, false);
            var now = Made(seed, key, true);
            string id = now.p.recipe.biome.id;
            Vector3 topWas = EyesTold.Top(was.shape), topNow = EyesTold.Top(now.shape);
            var shore = IslandCheck.Landings(was.shape)[0].shore;
            var outward = (shore - new Vector2(topNow.x, topNow.z)).normalized;
            Vector2 raft = shore + outward * 600f, beach = shore - outward * 2f, above = shore + outward * 60f;
            float reach = now.shape.recipe.OwnLandReach;
            Console.WriteLine($"# {id} {key}: top today {topWas.y:0} m, worn {topNow.y:0} m; rivers {was.shape.rivers.Count} and {now.shape.rivers.Count}, lakes {was.shape.Water?.lakes.Count ?? 0} and {now.shape.Water?.lakes.Count ?? 0}, houses {was.homes?.places.Sum(h => h.Homes.Count()) ?? 0} and {now.homes?.places.Sum(h => h.Homes.Count()) ?? 0}, worn {now.shape.Old != null}");
            Console.WriteLine($"isle {id} {N(now.p.centre.x, now.p.centre.y)} {N(raft.x, 2.2f, raft.y)}");
            void See(string name, Vector3 eye, Vector3 to, float wide = 60f) => Console.WriteLine($"see {id}-{name} {N(eye)} {N(to)} {N(wide)} 12");
            See("1-raft", new Vector3(raft.x, 2.2f, raft.y), new Vector3(topNow.x, Mathf.Max(8f, topNow.y * 0.4f), topNow.z), 45f);
            See("2-beach", new Vector3(beach.x, Mathf.Max(was.shape.Height(beach), now.shape.Height(beach), 0.2f) + 1.7f, beach.y), new Vector3(topNow.x, Mathf.Max(12f, topNow.y * 0.75f), topNow.z));
            Vector3 High(Vector3 top) => new(top.x + outward.x * 3f, Mathf.Max(was.shape.Height(new Vector2(top.x, top.z)), now.shape.Height(new Vector2(top.x, top.z))) + 7f, top.z + outward.y * 3f);
            See("3-view", High(topNow), new Vector3(shore.x, 0f, shore.y), 65f);
            See("3b-todays-view", High(topWas), new Vector3(shore.x, 0f, shore.y), 65f);
            See("4-above", new Vector3(above.x, 150f + Mathf.Max(0f, topNow.y - 60f), above.y), new Vector3(topNow.x * 0.5f, topNow.y * 0.3f, topNow.z * 0.5f), 65f);
            See("5-down", new Vector3(shore.x * 0.3f, reach * 1.5f, shore.y * 0.3f - 1f), Vector3.zero, 65f);
            int k = 0;
            foreach (var river in now.shape.rivers.Take(2))
            {
                var line = river.plan.river;
                var low = line[line.Count * 3 / 4];
                var up = line[line.Count / 3];
                var along = (low.at - up.at).normalized;
                var eye = low.at + along * 20f;
                See($"6-stream{++k}", new Vector3(eye.x, Mathf.Max(now.shape.Height(eye), was.shape.Height(eye), low.ground) + 5f, eye.y), new Vector3(up.at.x, up.ground, up.at.y), 65f);
            }
            k = 0;
            foreach (var place in (now.homes?.places ?? new List<HomesLaid>()).Take(2))
            {
                var at = place.middle + now.homes.corner;
                var eye = at + (shore - at).normalized * 32f;
                See($"7-houses{++k}", new Vector3(eye.x, Mathf.Max(now.shape.Height(eye), was.shape.Height(eye), now.shape.Height(at)) + 5f, eye.y), new Vector3(at.x, now.shape.Height(at) + 1f, at.y), 65f);
            }
        }
    }

    public static void Coming(int seed, int[] keys)
    {
        Console.WriteLine("fair");
        foreach (int key in keys)
        {
            var (was, now, p) = Pair(seed, key);
            var top = EyesTold.Top(now);
            var shore = IslandCheck.Landings(was)[0].shore;
            var outward = (shore - new Vector2(top.x, top.z)).normalized;
            for (float off = 2600f; off > 150f; off *= 0.7f)
            {
                var eye = shore + outward * off;
                if (off == 2600f) Console.WriteLine($"isle {p.recipe.biome.id} {N(p.centre.x, p.centre.y)} {N(eye.x, 2.2f, eye.y)}");
                Console.WriteLine($"see {p.recipe.biome.id}-come-{off:0000} {N(eye.x, 6f, eye.y)} {N(top.x, top.y * 0.4f, top.z)} {N(Mathf.Clamp(45f * 600f / off, 12f, 60f))} 12");
            }
        }
    }

    public static void Walk(int seed, bool on, int[] keys)
    {
        Console.WriteLine("fair");
        foreach (int key in keys)
        {
            var (shape, growth, _, p) = Made(seed, key, on);
            var points = growth.trail.points;
            var first = points[0];
            Console.WriteLine($"isle {p.recipe.biome.id} {N(p.centre.x, p.centre.y)} {N(first.x, 40f, first.z)}");
            Console.WriteLine($"say the trail is {growth.trail.length:0} m, its steepest {growth.trail.steepest:0.00}, to {growth.trail.points[^1].y:0.0} m up");
            Console.WriteLine("foot");
            Console.WriteLine($"at {N(first.x, shape.Height(new Vector2(first.x, first.z)) + 0.3f, first.z)}");
            Console.WriteLine("wait 2");
            float gone = 0f, next = 0f;
            var last = first;
            int shot = 0;
            foreach (var q in points)
            {
                gone += new Vector2(q.x - last.x, q.z - last.z).magnitude;
                last = q;
                if (gone < 2f && q != points[^1]) continue;
                gone = 0f;
                next += 2f;
                Console.WriteLine($"go {N(q.x, q.z)}");
                if (next < growth.trail.length / 6f && q != points[^1]) continue;
                next = 0f;
                Console.WriteLine($"shot {p.recipe.biome.id}-walk{++shot}");
            }
            Console.WriteLine("wait 1");
        }
    }
}

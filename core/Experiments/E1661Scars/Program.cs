// Old scars and fresh ones on an island's broken cliffs (#1661): `e1661scars land <walls> <seed:key> <folder> <name:ex,ey,ez,ax,ay,az/...>` lays the island for the sea bench once for each eye; `e1661scars eyes <walls> <seed:key>` says where its fresh scars are and where to stand to see each; `e1661scars census <walls> <seed> <from> <to>` counts them on the world's islands, the nearest to home first.
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class E1661ScarsProgram
{
    static BrokenCliffs Broken(string walls, BrokenCliffsIsle isle) => new(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(walls, isle.Rock), isle.kept, isle.shape == null ? default : WorldSites.WeatherFrom(isle.seed));

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
#if !BEFORE
        if (args[0] == "census") return Census(args[1], int.Parse(args[2]), int.Parse(args[3]), int.Parse(args[4]));
#endif
        var isle = new BrokenCliffsIsle(args[2]);
        var broken = Broken(args[1], isle);
        if (args[0] == "land")
        {
            var bench = new IsleBench(isle, broken);
            foreach (string one in args[4].Split('/'))
            {
                var part = one.Split(':');
                var v = part[1].Split(',').Select(s => float.Parse(s)).ToArray();
                Vector3 eye = new(v[0], v[1], v[2]), at = new(v[3], v[4], v[5]);
                bench.Lay(eye);
                if (v.Length > 6) bench.Person(new Vector3(v[6], Mathf.Max(0f, broken.TopAt(v[6], v[7])), v[7]));
                bench.Write(Path.Combine(args[3], part[0]), eye, at);
                Console.WriteLine($"{part[0]}: {bench.rockFaces} faces of rock");
            }
            return 0;
        }
        return Eyes(isle, broken);
    }

#if !BEFORE
    static int Census(string walls, int seed, int from, int to)
    {
        var home = IslandPlan.MakeGrownHome(seed);
        var world = new IslandWorld();
        MadeIslands.Use(world);
        var all = IslandLayout.All(seed, world.HandMade(seed)).OrderBy(p => (p.centre - home.centre).magnitude).ToList();
        for (int k = from; k < Mathf.Min(to, all.Count); k++)
        {
            try
            {
                var isle = new BrokenCliffsIsle($"{seed}:{all[k].key}");
                var of = Broken(walls, isle);
                float nearest = of.scars.all.Count == 0 ? -1f : of.scars.all.Min(s => (isle.plan.centre + new Vector2(s.foot.x, s.foot.z) - home.centre).magnitude);
                Console.WriteLine($"{k} of {all.Count} {isle.name}, {(all[k].centre - home.centre).magnitude / 1000f:0.0} km from home: {of.scars.stretches} stretches, {of.scars.all.Count} fresh, the nearest {nearest / 1000f:0.0} km");
            }
            catch (Exception e)
            {
                Console.WriteLine($"{k} of {all.Count} {all[k].key}: no plain island ({e.GetType().Name})");
            }
        }
        return 0;
    }
#endif

    static int Eyes(BrokenCliffsIsle isle, BrokenCliffs of)
    {
#if BEFORE
        return 0;
#else
        Console.WriteLine($"{isle.name} {isle.Rock}, its middle at {isle.plan.centre}: {of.scars.stretches} stretches of cliff, {of.scars.all.Count} fresh");
        var grown = LedgePlants.On(of);
        Console.WriteLine($"  {grown.Count} plants on the old steps, {grown.Count(p => p.kind == InlandPlants.Kind.Fern)} of them ferns, {grown.Count(p => (new Vector2(p.at.x, p.at.z) - new Vector2(-340f, -541f)).magnitude < 80f)} by home's third scar");
        string V(Vector3 p) => $"{p.x:0.0},{p.y:0.0},{p.z:0.0}";
        foreach (var s in of.scars.all)
        {
            var side = new Vector3(-s.outward.z, 0f, s.outward.x);
            var seen = new BrokenCliffs.Seen();
            string row = "";
            for (int u = 2; u >= -2; u--, row += "  ")
                for (int a = -3; a <= 3; a++)
                {
                    var p = s.middle + side * (a * s.wide / 7f) + Vector3.up * (u * s.tall / 5f);
                    float into = -6f, front = 99f;
                    int bite = s.Bite(Mathf.FloorToInt(p.x * 256f), Mathf.FloorToInt(p.y * 256f), Mathf.FloorToInt(p.z * 256f), out _);
                    for (; into < 12f && front > 90f; into += 0.25f)
                        if (of.At(p - s.outward * into, seen, out _) != RockSide.Air) front = into;
                    var side0 = of.At(p - s.outward * (front - 0.3f), seen, out var air);
                    of.At(p - s.outward * front, seen, out var rock);
                    row += $"{bite / 256f:0.0}/{air.bite / 256f:0.0}/{front:0.0}/{rock.side.ToString()[0]}{(air.piece == null ? '-' : '+')} ";
                }
            Console.WriteLine("  bite and depth: " + row);
            Vector3 On(Vector3 p, float up) => new(p.x, Mathf.Max(0f, of.TopAt(p.x, p.z)) + up, p.z);
            var body = On(s.foot + s.outward * 16f + side * 5f, 0f);
            Console.WriteLine($"  {s.wide:0.0} by {s.tall:0.0} m, {s.deep:0.0} deep, at {s.middle}, foot {s.foot}, outward {s.outward}");
            Console.WriteLine($"  far:{V(On(s.foot + s.outward * 600f + side * 60f, 4f))},{V(s.middle)}/anchor:{V(On(s.foot + s.outward * 110f + side * 25f, 4f))},{V(s.middle)}/foot:{V(On(s.foot + s.outward * 34f + side * 16f, 1.65f))},{V(s.foot + Vector3.up * (0.75f * s.middle.y))},{body.x:0.0},{body.z:0.0}");
        }
        return 0;
#endif
    }
}

// `dotnet run --project core/Islands -c Release -- walked <settlement key> [folder for the pictures] [pictures at the most, 24, or the numbers of some: 3,7,12]`: a person sent over a whole settlement (TownWalked): how many homes, stairs, ladders, bridges, ways, doors and windows were tried and how many are wrong, each fault in a line, and a small picture of each from where a person would see it. `walked <key> see <eye x,y,z> <at x,y,z> <file.png> [and again]` draws views, each from its eye; `walked <key> map <lo x,z> <hi x,z> <from> <to>` prints the ground between two heights: o come to, + could be stood on, . not, a blank nothing there; a column 8 cm.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class TownWalkTool
{
    public const int Wide = 480, High = 320;
    public const float Eye = 1.55f, Fov = 62f, Sees = 14f;

    public static int Run(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine($"walked <settlement key> [folder] [pictures at the most]; the keys: {string.Join(", ", TestGroundVillages.Keys)}");
            return 1;
        }
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var town = new TownWalked(args[1]);
        Console.WriteLine($"{args[1]}: {town.sources.Count} things, {town.sources.Sum(s => s.triangles.Count / 3)} triangles, {town.walk.Tiles} tiles, {town.walk.Spans} heights; {town.walk.Area:0} m2 walked from {town.start.x:0.0}, {town.start.z:0.0}; {clock.Elapsed.TotalSeconds:0} s");
        if (args.Length > 4 && args[2] == "along")
        {
            float[] v = args[3].Split(',').Concat(args[4].Split(',')).Select(q => float.Parse(q, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            for (float t = 0f; t <= 1f; t += TownWalk.Cell / Mathf.Max(0.1f, new Vector2(v[2] - v[0], v[3] - v[1]).magnitude))
            {
                var p = new Vector2(Mathf.Lerp(v[0], v[2], t), Mathf.Lerp(v[1], v[3], t));
                Console.WriteLine($"{p.x:0.00}, {p.y:0.00}: {string.Join("; ", town.walk.Spots(p, p, v.Length > 4 ? v[4] : -5f, v.Length > 5 ? v[5] : 60f).Select(q => $"{q.at.y:0.00} {(q.source < 0 ? "ground" : town.sources[q.source].name)}{(q.reached ? " reached" : q.stands ? " stands" : $" {town.walk.Stopped(q.at)}")}"))}");
            }
            return 0;
        }
        if (args.Length > 6 && args[2] == "map")
        {
            for (int i = 3; i + 3 < args.Length; i += 4) Console.WriteLine(Map(town, Point(args[i] + ",0"), Point(args[i + 1] + ",0"), float.Parse(args[i + 2], System.Globalization.CultureInfo.InvariantCulture), float.Parse(args[i + 3], System.Globalization.CultureInfo.InvariantCulture)) + "\n");
            return 0;
        }
        if (args.Length > 5 && args[2] == "see")
        {
            for (int i = 3; i + 2 < args.Length; i += 3) Seen(town, Point(args[i]), Point(args[i + 1])).Save(args[i + 2]);
            return 0;
        }
        Console.WriteLine(Table(town));
        var some = args.Length > 3 ? args[3].Split(',').Select(int.Parse).ToArray() : new[] { 24 };
        var shown = (some.Length > 1 ? some.Where(k => k > 0 && k <= town.faults.Count) : Enumerable.Range(1, Mathf.Min(some[0], town.faults.Count))).ToList();
        for (int i = 0; i < town.faults.Count; i++) Console.WriteLine($"{i + 1:00} {town.faults[i]}");
        if (args.Length < 3) return 0;
        Directory.CreateDirectory(args[2]);
        Parallel.For(0, shown.Count, new ParallelOptions { MaxDegreeOfParallelism = 3 }, i =>
        {
            var f = town.faults[shown[i] - 1];
            Seen(town, f).Save(Path.Combine(args[2], $"{shown[i]:00}-{KindPicture.Safe(f.kind + " " + f.who)}.png"));
        });
        Console.WriteLine($"{shown.Count} pictures in {args[2]}; {clock.Elapsed.TotalSeconds:0} s");
        return 0;
    }

    public static string Table(TownWalked town) => string.Join("\n", town.counted.Select(c => $"| {c.Key} | {c.Value.walked} | {c.Value.wrong} |").Prepend("|---|---|---|").Prepend("| What | Walked | Wrong |"));

    public static Vector3 From(TownWalked town, Vector3 at)
    {
        var best = at + new Vector3(2f, 1f, 2f);
        float least = float.MaxValue;
        var rays = new TownWalked.Rays(town, at - Vector3.one * 5f, at + Vector3.one * 5f);
        foreach (var q in town.walk.Near(at, 4.5f, 3.2f, 1.2f).Where((q, i) => q.reached && i % 7 == 0))
        {
            var eye = q.at + Vector3.up * Eye;
            var to = at - eye;
            float far = to.magnitude;
            if (far < 0.8f) continue;
            float worth = Mathf.Abs(far - 2.6f);
            if (worth >= least) continue;
            if (rays.Hits(eye, eye + to * (1f - 0.25f / far)).Any()) worth += 4f;
            if (worth >= least) continue;
            least = worth;
            best = eye;
        }
        return best;
    }

    static string Map(TownWalked town, Vector3 lo, Vector3 hi, float from, float to)
    {
        var spots = town.walk.Spots(new Vector2(lo.x, lo.y), new Vector2(hi.x, hi.y), from, to).ToLookup(q => (Mathf.RoundToInt(q.at.x / TownWalk.Cell - 0.5f), Mathf.RoundToInt(q.at.z / TownWalk.Cell - 0.5f)));
        int Column(float v) => Mathf.FloorToInt(v / TownWalk.Cell);
        char Said(IEnumerable<TownWalk.Spot> here) => !here.Any() ? ' ' : here.Any(q => q.reached) ? 'o' : here.Any(q => q.stands) ? '+' : '.';
        return string.Join("\n", Enumerable.Range(Column(lo.y), Column(hi.y) - Column(lo.y) + 1).Reverse().Select(z => $"{(z + 0.5f) * TownWalk.Cell:0.00} {string.Concat(Enumerable.Range(Column(lo.x), Column(hi.x) - Column(lo.x) + 1).Select(x => Said(spots[(x, z)])))}"));
    }

    static Vector3 Point(string said)
    {
        var v = said.Split(',').Select(q => float.Parse(q, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        return new Vector3(v[0], v[1], v[2]);
    }

    public static Picture Seen(TownWalked town, WalkFault f) => Seen(town, From(town, f.at), f.at);

    public static Picture Seen(TownWalked town, Vector3 eye, Vector3 at)
    {
        var near = new KitMesh();
        foreach (var s in town.sources)
        {
            if (s.lo.x > eye.x + Sees || s.hi.x < eye.x - Sees || s.lo.z > eye.z + Sees || s.hi.z < eye.z - Sees) continue;
            for (int t = 0; t < s.triangles.Count; t += 3)
            {
                Vector3 a = s.triangles[t], b = s.triangles[t + 1], c = s.triangles[t + 2];
                if (Mathf.Min(a.x, Mathf.Min(b.x, c.x)) > eye.x + Sees || Mathf.Max(a.x, Mathf.Max(b.x, c.x)) < eye.x - Sees || Mathf.Min(a.z, Mathf.Min(b.z, c.z)) > eye.z + Sees || Mathf.Max(a.z, Mathf.Max(b.z, c.z)) < eye.z - Sees) continue;
                Put(near.Of(KitMesh.Outdoors(s.Look(t / 3))), a, b, c, eye);
            }
        }
        var earth = near.Of(CityLooks.EarthFloor);
        const float step = 0.5f;
        for (float x = -Sees; x < Sees; x += step)
            for (float z = -Sees; z < Sees; z += step)
            {
                Vector3 P(float u, float v) => new(eye.x + u, Mathf.Max(town.ground.Water, town.ground.Height(eye.x + u, eye.z + v)), eye.z + v);
                Put(earth, P(x, z), P(x, z + step), P(x + step, z), eye);
                Put(earth, P(x + step, z), P(x, z + step), P(x + step, z + step), eye);
            }
        var raster = new KitRaster(Wide, High, 2);
        raster.Look(eye, at, Fov);
        raster.Draw(near, KitMesh.ColourOf);
        return raster.Picture();
    }

    static void Put(KitMesh.Skin k, Vector3 a, Vector3 b, Vector3 c, Vector3 eye)
    {
        var n = Vector3.Cross(b - a, c - a).normalized;
        if (Vector3.Dot(n, eye - a) < 0f) n = -n;
        int first = k.vertices.Count;
        k.vertices.Add(a);
        k.vertices.Add(b);
        k.vertices.Add(c);
        for (int i = 0; i < 3; i++)
        {
            k.normals.Add(n);
            k.triangles.Add(first + i);
        }
    }
}

// The island tool's `big-islands list [seed]`, a world's islands over 600 m by where they lie, and `big-islands cost <key|class> [seed] [held]`: one island planned and made as the game does, everything new on, a line a step: seconds, megabytes held after it and the most seen while it ran, then what is held once Unity has taken its share (as the raising steps let it go; the meshes are not counted) and with the eye at its landing, its plants and their triangles near by, and (with `held`) what the memory that stays is held by. It asks nothing .NET 8 alone can answer, so the same file runs under Mono, which is what counts. One island a run, nothing beside it.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine;

[PlaceTool("big-islands")]
public static class BigIslandsTool
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    const int GorgeOfWorldOne = 537460770;

    static string Walls()
    {
        for (var d = new DirectoryInfo(Environment.GetEnvironmentVariable("BOAT_ROOT") ?? AppContext.BaseDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", WallSets.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(WallSets.FolderName);
    }

    static void EverythingNew()
    {
        IslandWorld.Use(new IslandWorld(new IslandOptions(homePlanted: true)));
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        IslandPlantsSwitch.On = true;
        HomesLand.On = true;
        TroddenLook.Shown = true;
        DinosaurSwitch.On = true;
        WildWoods.Settles = DinosaurIsle.Settle;
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Walls();
        BrokenCliffsStep.On = true;
    }

    public static int Run(string[] args)
    {
        EverythingNew();
        int seed = 1;
        foreach (var a in args.Skip(3)) if (int.TryParse(a, out int s)) seed = s;
        if (args[1] == "list") return List(args.Length > 2 ? int.Parse(args[2]) : 1);
        return Cost(args[2], seed, args.Contains("held"));
    }

    static float FromWay(Vector2 a, Vector2 b, Vector2 at)
    {
        var way = World.Offset(a, b);
        var to = World.Offset(a, at);
        float t = Mathf.Clamp01(Vector2.Dot(to, way) / Mathf.Max(way.sqrMagnitude, 1f));
        return (way * t - to).magnitude;
    }

    static int List(int seed)
    {
        var all = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        var sites = WorldSites.Make(seed, all);
        var home = IslandWorld.Current.Home(seed).centre;
        foreach (var g in all.GroupBy(p => p.recipe.scale).OrderBy(g => g.Key))
            Console.WriteLine(string.Format(Inv, "{0}: {1}, radius {2:0} to {3:0}, middle {4:0}", g.Key, g.Count(), g.Min(p => p.recipe.radius), g.Max(p => p.recipe.radius), g.OrderBy(p => p.recipe.radius).ElementAt(g.Count() / 2).recipe.radius));
        var places = new List<(string name, Vector2 at)> { ("home", home), ("near isle", IslandPlan.NearIsleCentre), ("door", EveningDoorPlace.Centre) };
        foreach (var p in all.Where(p => seed == 1 && p.key == GorgeOfWorldOne)) places.Add(("gorge", p.centre));
        foreach (var p in all.Where(p => sites.cityKeys.Contains(p.key))) places.Add(("city " + sites.ThemeOf(p.key).id, p.centre));
        foreach (var p in all.Where(p => p.key == sites.dinosaurKey)) places.Add(("dinosaurs", p.centre));
        foreach (var (name, at) in places) Console.WriteLine(string.Format(Inv, "{0} at {1:0} {2:0}, {3:0.0} km from home", name, at.x, at.y, World.Distance(at, home) / 1000f));
        foreach (var p in all.Where(p => p.recipe.radius >= 600f).OrderBy(p => World.Distance(p.centre, home)))
        {
            var near = places.Where(q => World.Distance(q.at, p.centre) > 1f).OrderBy(q => World.Distance(q.at, p.centre)).First();
            var way = places.Skip(1).OrderBy(q => FromWay(home, q.at, p.centre)).First();
            Console.WriteLine(string.Format(Inv, "{0} {1} {2} r {3:0} reach {4:0}{5}: {6:0.0} km from home ({7:0} {8:0}); {9:0.0} km from {10}; {11:0.0} km off the way to {12}", p.key, p.recipe.scale, p.recipe.biome.id, p.recipe.radius, p.recipe.Reach, sites.cityKeys.Contains(p.key) ? " CITY" : "", World.Distance(p.centre, home) / 1000f, p.centre.x, p.centre.y, World.Distance(near.at, p.centre) / 1000f, near.name, FromWay(home, way.at, p.centre) / 1000f, way.name));
        }
        return 0;
    }

    static PlacedIsland Placed(string what, int seed)
    {
        var all = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        if (int.TryParse(what, out int key)) return all.First(p => p.key == key);
        var cities = new HashSet<int>(WorldSites.Make(seed, all).cityKeys);
        var plain = all.Where(p => !cities.Contains(p.key) && IslandPlantsSwitch.On && PlantRules.Of(p.recipe.biome.id) != null).OrderBy(p => p.recipe.radius).ToList();
        if (what == "vastest") return plain[plain.Count - 1];
        var of = plain.Where(p => p.recipe.scale.ToString().Equals(what, StringComparison.OrdinalIgnoreCase)).ToList();
        return of[of.Count / 2];
    }

    static long most;

    static void Watch(CancellationToken over)
    {
        while (!over.IsCancellationRequested)
        {
            long now = GC.GetTotalMemory(false);
            if (now > Interlocked.Read(ref most)) Interlocked.Exchange(ref most, now);
            Thread.Sleep(5);
        }
    }

    static int Cost(string what, int seed, bool held)
    {
        var p = Placed(what, seed);
        long before = GC.GetTotalMemory(true);
        using var over = new CancellationTokenSource();
        new Thread(() => Watch(over.Token)) { IsBackground = true, Priority = ThreadPriority.AboveNormal }.Start();
        double whole = 0;
        void Said(string step, Stopwatch clock)
        {
            double took = clock.Elapsed.TotalSeconds;
            whole += took;
            long peak = Interlocked.Read(ref most), kept = GC.GetTotalMemory(true);
            Interlocked.Exchange(ref most, kept);
            if (took >= 0.02 || peak - kept > 4000000 || step.Contains(' ')) Console.WriteLine(string.Format(Inv, "  {0,-22} {1,7:0.00} s  held {2,6:0} MB  most {3,6:0} MB", step, took, (kept - before) / 1e6, (peak - before) / 1e6));
        }
        Console.WriteLine(string.Format(Inv, "{0} {1} {2}, radius {3:0}, reach {4:0}, {5}", p.key, p.recipe.scale, p.recipe.biome.id, p.recipe.radius, p.recipe.Reach, Type.GetType("Mono.Runtime") != null ? "Mono" : ".NET"));
        var source = MadeIslands.Use(IslandWorld.Current);
        source.Only = p.key;
        var clock = Stopwatch.StartNew();
        var found = new List<IslandPlan>();
        source.In(seed, p.i, p.j, found);
        var plan = found[0];
        Said("the plan", clock);
        var island = new RaisedIsland(plan, seed);
        LowWork.Run(() =>
        {
            foreach (var s in RaisingStep.ByMake)
            {
                clock.Restart();
                s.Make(island);
                Said(s.GetType().Name, clock);
            }
        }).Wait();
        var pieces = island.Of<IslandPlantsStep.Made>().planting?.pieces ?? new List<PlantedPiece>();
        long near = 0, far = 0;
        foreach (var g in pieces.GroupBy(x => IslandPlantStand.Slot(x.kind, x.shape)))
        {
            var shapes = IslandPlantStand.ShapesOf(g.Key);
            near += (long)g.Count() * shapes[0].tris.Count / 3;
            far += (long)g.Count() * shapes[shapes.Length - 1].tris.Count / 3;
        }
        Console.WriteLine(string.Format(Inv, "  in all {0:0.0} s; grid {1} x {1} at {2:0.00} m; {3} plants, {4} with a stem, {5:0.0} M triangles whole and {6:0.0} M far", whole, island.n, island.step, pieces.Count, pieces.Count(x => x.stem > 0f), near / 1e6, far / 1e6));
        Console.WriteLine("  print " + PrintOf(pieces));
        if (island.Of<IslandPlantsStep.Made>().planting?.squares is { } squares) Low(squares, plan);
        foreach (var g in pieces.GroupBy(x => x.kind).OrderByDescending(g => g.Count()).Take(held ? 12 : 0)) Console.WriteLine("    " + g.Key + " " + g.Count());
        Interlocked.Exchange(ref most, GC.GetTotalMemory(true));
        clock.Restart();
        Raised(island);
        pieces = null;
        Said("once it is raised", clock);
        var landing = plan.planted?.landing ?? (plan.planted?.rounds.Count > 0 ? plan.planted.rounds[0].at : Vector2.zero);
        clock.Restart();
        island.Of<IslandPlantsStep.Made>().lowNear?.Look(landing, true);
        island.Of<PathStonesStep.Made>().near?.Look(landing, true);
        while (island.Of<PathStonesStep.Made>().near is { } stones && stones.Arrived(out _, out var piece)) piece?.levels.Clear();
        Said("standing at its landing", clock);
        over.Cancel();
        if (held) Held(island, plan, source);
        GC.KeepAlive(island);
        return 0;
    }

    static void Raised(RaisedIsland island)
    {
        island.layers = null;
        island.verts = island.normals = null;
        island.colors = null;
        island.looks = island.overs = null;
        var ground = island.Of<GroundStep.Made>();
        (ground.points, ground.squares, ground.tiles, ground.tris) = (null, null, null, null);
        (ground.farVerts, ground.farNormals, ground.farColors, ground.farLooks, ground.farOvers, ground.farTris) = (null, null, null, null, null, null);
        var rocks = island.Of<RocksStep.Made>();
        rocks.cut = null;
        var of = rocks.rocks;
        (of.verts, of.normals, of.farVerts, of.farNormals, of.colors, of.farColors, of.looks, of.farLooks, of.lichens, of.farLichens, of.tris, of.farTris) = (null, null, null, null, null, null, null, null, null, null, null, null);
        island.Of<GroundLookStep.Made>().pathNear = null;
        island.Of<GroundLookStep.Made>().villageMap = null;
        island.Of<PathStonesStep.Made>().pieces = null;
        island.Of<IslandPlantsStep.Made>().planting = null;
        island.Of<IslandPlantsStep.Made>().low?.Raised(island.standing);
        island.standing.Clear();
        island.standing.TrimExcess();
    }

    static void Low(PlantSquares squares, IslandPlan plan)
    {
        var clock = Stopwatch.StartNew();
        var by = new Dictionary<IslandPlant, int>();
        int across = squares.Across, all = 0, asked = 0, dearest = 0;
        double worst = 0, sum = 0;
        for (int k = 0; k < across * across; k += 7)
        {
            clock.Restart();
            var low = squares.Low(k % across - across / 2, k / across - across / 2);
            double took = clock.Elapsed.TotalSeconds;
            if (low.Count == 0) continue;
            asked++;
            all += low.Count;
            sum += took;
            worst = Math.Max(worst, took);
            dearest = Math.Max(dearest, low.Count);
            foreach (var p in low) by[p.kind] = (by.TryGetValue(p.kind, out int n) ? n : 0) + 1;
        }
        Console.WriteLine(string.Format(Inv, "  the low plants, every seventh square: {0} squares, {1} plants (the most in one {2}), {3:0.000} s each on one core, {4:0.000} the dearest", asked, all, dearest, sum / Math.Max(1, asked), worst));
        Console.WriteLine("    " + string.Join(", ", by.OrderByDescending(b => b.Value).Take(8).Select(b => b.Key + " " + b.Value)));
    }

    static string PrintOf(List<PlantedPiece> pieces)
    {
        ulong sum = 14695981039346656037UL;
        void Of(float f) => sum = unchecked((sum ^ (uint)BitConverter.ToInt32(BitConverter.GetBytes(f), 0)) * 1099511628211UL);
        foreach (var p in pieces)
            foreach (float f in new[] { (int)p.kind, p.shape, p.at.x, p.at.y, p.at.z, p.size, p.high, p.turn, p.stem, p.up.x, p.up.y, p.up.z }) Of(f);
        return sum.ToString("x16");
    }

    sealed class SameThing : IEqualityComparer<object>
    {
        bool IEqualityComparer<object>.Equals(object a, object b) => ReferenceEquals(a, b);
        int IEqualityComparer<object>.GetHashCode(object o) => RuntimeHelpers.GetHashCode(o);
    }

    static readonly Dictionary<Type, FieldInfo[]> fields = new Dictionary<Type, FieldInfo[]>();
    static readonly Dictionary<Type, int> sizes = new Dictionary<Type, int>();

    static FieldInfo[] FieldsOf(Type t)
    {
        if (fields.TryGetValue(t, out var known)) return known;
        var all = new List<FieldInfo>();
        for (var u = t; u != null && u != typeof(object); u = u.BaseType) all.AddRange(u.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly));
        return fields[t] = all.ToArray();
    }

    static int SizeOf(Type t)
    {
        if (!t.IsValueType) return 8;
        if (sizes.TryGetValue(t, out int known)) return known;
        int size = t.IsEnum ? Marshal.SizeOf(Enum.GetUnderlyingType(t)) : t == typeof(bool) ? 1 : t == typeof(char) ? 2 : t.IsPrimitive ? Marshal.SizeOf(t) : 0;
        if (size == 0) foreach (var f in FieldsOf(t)) size += SizeOf(f.FieldType);
        return sizes[t] = Math.Max(size, 1);
    }

    static bool Holds(Type t) => !t.IsPrimitive && !t.IsEnum && (!t.IsValueType || FieldsOf(t).Any(f => Holds(f.FieldType)));

    static void Held(params object[] roots)
    {
        var seen = new HashSet<object>(new SameThing());
        var by = new Dictionary<string, long>();
        var next = new Queue<(object o, string path, int depth)>();
        foreach (var r in roots) next.Enqueue((r, r.GetType().Name, 0));
        while (next.Count > 0)
        {
            var (o, path, depth) = next.Dequeue();
            if (o == null || o is Type || o is Delegate || o is Assembly || o is MemberInfo || o is System.Threading.Tasks.Task) continue;
            var t = o.GetType();
            if (!t.IsValueType && !seen.Add(o)) continue;
            long size;
            if (o is Array a)
            {
                var e = t.GetElementType();
                size = 32 + a.LongLength * SizeOf(e);
                if (Holds(e)) foreach (var x in a) next.Enqueue((x, path, depth));
            }
            else
            {
                size = t.IsValueType ? 0 : 16 + (o is string s ? 2 * s.Length : 0);
                if (t.IsPrimitive || o is string) continue;
                foreach (var f in FieldsOf(t))
                {
                    if (!t.IsValueType) size += SizeOf(f.FieldType);
                    if (!Holds(f.FieldType)) continue;
                    bool own = !(t.Namespace ?? "").StartsWith("System", StringComparison.Ordinal);
                    next.Enqueue((f.GetValue(o), depth < 4 && own ? path + "." + f.Name : own || depth >= 4 ? path : path, own ? depth + 1 : depth));
                }
            }
            by.TryGetValue(path, out long sum);
            by[path] = sum + size;
        }
        foreach (var b in by.OrderByDescending(b => b.Value).TakeWhile(b => b.Value > 1500000)) Console.WriteLine(string.Format(Inv, "    {0,7:0.0} MB  {1}", b.Value / 1e6, b.Key));
    }
}

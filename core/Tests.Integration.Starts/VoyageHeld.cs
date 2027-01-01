// A voyage in fast time by what the game holds in plain memory (brief 649): from home's shore past so many islands and back to the same shore, the eye moved some hundred metres at a time; the islands' source asked, each island within reach made, stood, its second look at the rock taken and let go again by the game's own rules and distances, the birds, the fish, the weather and the chart asked on the way. Standing (Stood) lets go of what the raising steps let go once Unity has it. What Unity itself holds is not here.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using UnityEngine;

public sealed class VoyageHeld
{
    public const float Stride = 400f, OffTheShore = 250f, BirdsWithin = 1500f;

    readonly IslandWorld world;
    readonly MadeIslands source;
    readonly int seed;
    readonly Dictionary<int, RaisedIsland> raised = new();
    readonly List<IslandPlan> near = new(), islands = new();
    readonly List<IslandSeen> seen = new(), wanted = new();
    readonly HashSet<object> drawnFar = new();
    readonly List<Colony> birds = new();
    readonly List<Shoal> shoals = new();
    readonly WeatherCells.Systems systems = new();
    readonly Chart chart;
    readonly PaceSettings pace = Pace.Settings;

    public int Made { get; private set; }
    public int Standing => raised.Count;
    public IReadOnlyCollection<RaisedIsland> Raised => raised.Values;
    public string Source => source.Holding();

    public VoyageHeld(IslandWorld world, int seed)
    {
        (this.world, this.seed) = (world, seed);
        source = MadeIslands.Use(world, true);
        world.FocusSeed = seed;
        world.FocusHeight = 3f;
        chart = new Chart(seed);
    }

    public static Vector2 HomeShore(IslandWorld world, int seed) => world.Home(seed).centre + new Vector2(0f, -(world.Home(seed).half + OffTheShore));

    public List<Vector2> Way(int past)
    {
        var from = HomeShore(world, seed);
        var way = new List<Vector2> { from };
        var left = source.PlacedIn(seed).OrderBy(p => World.Distance(p.centre, from)).Take(past * 2).ToList();
        while (way.Count <= past && left.Count > 0)
        {
            var at = way[^1];
            var next = left.OrderBy(p => World.Distance(p.centre, at) - p.recipe.Reach).First();
            left.Remove(next);
            var centre = World.Near(next.centre, at);
            way.Add(centre + (at - centre).normalized * (next.recipe.Reach + OffTheShore));
        }
        way.Add(from);
        return way;
    }

    public static float Long(List<Vector2> way) => way.Zip(way.Skip(1), (a, b) => (b - a).magnitude).Sum();

    public void Sail(List<Vector2> way, double hours, double from, Action<double> at)
    {
        float along = 0f, whole = Long(way);
        for (int leg = 1; leg < way.Count; leg++)
        {
            var span = way[leg] - way[leg - 1];
            int strides = Mathf.Max(1, Mathf.CeilToInt(span.magnitude / Stride));
            for (int k = 0; k < strides; k++)
            {
                double hour = hours * (along + span.magnitude * k / strides) / whole;
                Here(way[leg - 1] + span * ((float)k / strides), from + hour * 3600.0);
                at(hour);
            }
            along += span.magnitude;
        }
        Here(way[^1], from + hours * 3600.0);
        at(hours);
    }

    public void Here(Vector2 eye, double clock)
    {
        world.Focus = World.Of(eye);
        IslandPlan.Near(seed, eye, 40000f, near);
        while (source.Failed == null && source.Busy(world.Focus) > 0) Thread.Sleep(5);
        if (source.Failed != null) throw source.Failed;
        IslandPlan.Near(seed, eye, Reach.BuildWithin, near);
        foreach (var plan in near)
        {
            if (plan.outline || plan.coarse || (plan.centre - eye).magnitude - plan.half > Reach.BuildWithin || raised.ContainsKey(plan.seed)) continue;
            raised[plan.seed] = Stood(plan, seed);
            Made++;
        }
        foreach (int key in raised.Keys.Where(k => (World.Near(raised[k].plan.centre, eye) - eye).magnitude - raised[k].plan.half > Reach.DropBeyond).ToList())
        {
            RaisingStep.TakeAllBack(raised[key]);
            raised[key].plan.Break(null);
            raised.Remove(key);
        }
        Colony.Near(seed, eye, BirdsWithin, birds, islands);
        Shoal.Near(seed, eye, 200f, shoals, islands);
        FishGathering.At(seed, eye);
        WeatherAhead.At(seed, eye, clock, pace, 0f, Sky.DefaultLatitude, systems);
        chart.Look(eye, 3f, 12000f);
        chart.Sailed(eye);
        Reach.Wanted(seed, eye, 3f, seen, wanted);
        foreach (var far in wanted)
            if (drawnFar.Add((far.Original, far.WoodsKnown))) IslandFar.For(far, seed).Packed();
        drawnFar.RemoveWhere(f => !wanted.Any(w => Equals((w.Original, w.WoodsKnown), f)));
    }

    public static RaisedIsland Stood(IslandPlan plan, int seed)
    {
        var island = new RaisedIsland(plan, seed);
        IslandPlan.MakingBegins();
        try { RaisingStep.MakeAll(island, () => 0.0); }
        finally { IslandPlan.MakingEnds(); }
        HandedOver(island);
        return island;
    }

    public static void HandedOver(RaisedIsland island)
    {
        var ground = island.Of<GroundStep.Made>();
        ground.SkinHandedOver();
        (ground.tris, ground.farTris, ground.packed, ground.packedLooks, ground.farVerts, ground.farNormals, ground.farColors, ground.farLooks, ground.farOvers, ground.tiles, ground.points, ground.cells) = (null, null, null, null, null, null, null, null, null, null, null, null);
        if (ground.squares != null)
            foreach (var square in ground.squares) square.levels.Clear();
        (island.verts, island.normals, island.colors, island.looks, island.overs, island.layers) = (null, null, null, null, null, null);
        var rocks = island.Of<RocksStep.Made>();
        rocks.cut = null;
        if (rocks.rocks is { } r) (r.verts, r.normals, r.farVerts, r.farNormals, r.colors, r.farColors, r.looks, r.farLooks, r.lichens, r.farLichens, r.tris, r.farTris) = (null, null, null, null, null, null, null, null, null, null, null, null);
        var stones = island.Of<PathStonesStep.Made>();
        stones.pieces = null;
        var cliffs = island.Of<BrokenCliffsStep.Made>();
        (cliffs.kept, cliffs.cores, cliffs.feet) = (null, null, null);
        cliffs.later?.Begin().Wait();
        while (cliffs.later != null && cliffs.later.Take(out _)) { }
        cliffs.later = null;
        island.Of<TroddenBitsStep.Made>().tiles = null;
        island.Of<UnderfootStep.Made>().gravel = null;
        island.Of<WaterfallStep.Made>().home?.LetGo();
        var plants = island.Of<PlantsStep.Made>();
        (plants.beach, plants.inland, plants.fallen, plants.flora) = (null, null, null, null);
        if (island.Of<IslandPlantsStep.Made>().planting != null) IslandPlantsStep.LetGo(island);
    }

    public static float KeptMB()
    {
        for (int k = 0; k < 3; k++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        return GC.GetTotalMemory(true) / 1e6f;
    }

    public List<(string who, double mb)> WhoHolds(int most)
    {
        const BindingFlags any = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        var walk = new HeapStepped();
        walk.KeepsOutOf(this);
        var all = raised.Values.Select(i => ($"{i.plan.planted?.biome ?? i.plan.kind.ToString()} {i.plan.seed} standing", walk.From(i).bytes / 1e6)).ToList();
        all.Add(("the islands' world", walk.From(world).bytes / 1e6));
        all.Add(("the chart", walk.From(chart).bytes / 1e6));
        foreach (var f in AppDomain.CurrentDomain.GetAssemblies().Where(a => a.GetName().Name is "World" || a.GetName().Name.StartsWith("Boat")).SelectMany(a => a.GetTypes()).Where(t => !t.ContainsGenericParameters).SelectMany(t => t.GetFields(any)))
        {
            if (f.IsLiteral || f.FieldType.IsPrimitive || f.IsDefined(typeof(ThreadStaticAttribute), false) || f.GetValue(null) is not { } held) continue;
            all.Add((f.DeclaringType.FullName + "." + f.Name, walk.From(held).bytes / 1e6));
        }
        return all.OrderByDescending(p => p.Item2).Take(most).ToList();
    }
}

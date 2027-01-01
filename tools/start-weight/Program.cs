// What a start of the game makes and keeps in plain memory, with no Unity: the home island, the one a player wakes on, the village, and every island the eye at home asks for, made as the game makes them. `startweight <seed> [switches]` says after each step what is kept, what was allotted on the way, and who holds it; tools/start-weight/README.md.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using UnityEngine;

public static partial class Program
{
    const double MB = 1048576.0;
    static readonly Stopwatch clock = Stopwatch.StartNew();
    static double lastAllotted, lastKept;

    static double Kept()
    {
        for (int k = 0; k < 2; k++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        return GC.GetTotalMemory(true) / MB;
    }

#if MONO
    static double Allotted() => 0.0;
#else
    static double Allotted() => GC.GetTotalAllocatedBytes(true) / MB;
#endif

    static void Said(string what)
    {
        double allotted = Allotted(), before = GC.GetTotalMemory(false) / MB, kept = Kept();
        Console.WriteLine($"{what,-46} kept {kept,6:0} MB ({kept - lastKept,+6:0}), allotted on the way {allotted - lastAllotted,7:0} MB, {clock.Elapsed.TotalSeconds,5:0.0} s, working set {Process.GetCurrentProcess().WorkingSet64 / MB:0} MB");
        (lastAllotted, lastKept) = (Allotted(), kept);
    }

    static string Root()
    {
        var d = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets"))) d = d.Parent;
        return d.FullName;
    }

    public static int Main(string[] args)
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        int seed = int.Parse(args[0]);
#if MONO
        typeof(CommandLine).Assembly.GetType("UnityEngine.RuntimeInitializeInTheCore").GetMethod("RunEach", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, null);
#endif
        bool walked = args.Contains("walk") || args.Contains("deep");
        if (args.Contains("deep")) deep = 4;
        stands = args.Contains("stands");
        var switches = args.Skip(1).Where((a, k) => a != "walk" && a != "deep" && a != "castle" && a != "voyage" && a != "near" && a != "city" && a != "ship" && a != "storm" && a != "stands" && a != "valley" && a != "island" && args[k] != "island" && args[k] != "city").ToArray();
        typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, AllNew.Started(new[] { "Boat", AllNew.Flag }.Concat(switches).ToArray()));
        PlanFacesFilled.Fill();
        BrokenCliffsStep.Folder = Path.Combine(Root(), "unity/Assets/StreamingAssets", WallSets.FolderName);
        if (DinosaurSwitch.On) WildWoods.Settles = DinosaurIsle.Settle;
        HomeVillageLaid.Fill();
        var world = IslandWorld.Current;
        world.MakeTheCay(CaySwitch.On(CommandLine.Given));
        world.PlantHome(HomePlantedSwitch.On);
        NearIsleHanded.HandInLaid(world);
        MadeIslands.Clock = () => clock.Elapsed.TotalSeconds;
        Said("the game's own words read");

        var stood = new List<(string name, RaisedIsland island)>();
        void Stand(string name, IslandPlan plan)
        {
            var island = new RaisedIsland(plan, seed);
            foreach (var step in RaisingStep.ByMake) step.Make(island);
            stood.Add((name, island));
            Said(name + $" made, {island.n} across");
            if (!stands) return;
            VoyageHeld.HandedOver(island);
            Said(name + " once it stands");
        }
        if (args.Contains("voyage"))
        {
            Voyage(world, seed);
            return 0;
        }
        if (args.Contains("valley"))
        {
            ValleyIsleDress.HandIn(world, Path.Combine(Root(), "unity/Assets/StreamingAssets/ValleyIsle"), RiverSwitch.OnIn(CommandLine.Given), true);
            Stand("the valley isle", world.Valley(seed));
            if (walked) Walked(stood, null);
            return 0;
        }
        int only = Array.IndexOf(args, "island");
        if (only >= 0)
        {
            var alone = MadeIslands.Use();
            foreach (string key in args[only + 1].Split(','))
            {
                alone.Only = key == "fall" ? GreatFallSite.KeyOf(alone, seed) : int.Parse(key);
                var placed = alone.PlacedIn(seed).First(p => p.key == alone.Only);
                Said("the seas laid out");
                var into = new List<IslandPlan>();
                alone.In(seed, placed.i, placed.j, into);
                Said($"{key} {placed.recipe.biome.id} planned, at {placed.centre.x:0} {placed.centre.y:0}");
                Stand(key, into[0]);
            }
            if (walked) Walked(stood, null);
            return 0;
        }
        if (args.Contains("city"))
        {
            City(world, seed, args.SkipWhile(a => a != "city").Skip(1).FirstOrDefault(a => a[0] != '-'), walked);
            return 0;
        }
        if (args.Contains("ship"))
        {
            Ship(walked);
            return 0;
        }
        if (args.Contains("storm"))
        {
            Storm(world, seed, walked);
            return 0;
        }
        if (args.Contains("near"))
        {
            var isle = world.NearIsle(seed);
            Said($"the near village's island planned, at {isle.centre.x:0} {isle.centre.y:0}");
            Stand("the near village's island", isle);
            var laid = NearIsleHanded.HandInLaid(world);
            var made = new NearIsleMade(laid);
            Said("the near village laid, as its island's scene asks for it");
            if (walked) Walked(stood, new Dictionary<string, object> { ["the near village as laid"] = laid, ["the near village as made"] = made });
            return 0;
        }
        if (args.Contains("castle"))
        {
            var town = new CastleHanded(world, () => new CastlePlan(CastleRecipe.Kept("castle")));
            town.HandIn();
            var isle = town.Of(seed);
            var into = new List<IslandPlan>();
            MadeIslands.Use(true);
            (world.FocusSeed, world.Focus) = (seed, isle.centre);
            do
            {
                Thread.Sleep(50);
                into.Clear();
                IslandPlan.Near(seed, isle.centre, 1500f, into);
            } while (!into.Any(p => isle.Grounded(p.made) && !p.outline && !p.coarse));
            Said("the castle town's island planned");
            Stand("the castle town's island", into.First(p => isle.Grounded(p.made)));
            var paved = isle.Paved;
            var far = isle.Far;
            Said("its paving and how it looks from far off");
            var held = TownHeld(isle);
            if (walked) Walked(stood, held);
            if (walked) Walked(stood, new Dictionary<string, object> { ["the town's plan"] = isle.Plan, ["from far off"] = far, ["the paving"] = paved, ["the isle"] = isle });
            return 0;
        }
        Stand("the island one wakes on", world.Wreck(seed));
        Stand("home", world.Home(seed));
        HomeVillageLaid.PlanOf(world.Home(seed));
        Said("the home village planned");
        var village = HomeVillageShapes.Ahead(seed, true, true).Result;
        Said("the home village's shapes made");
        var storm = StormOverHome.Of(seed, Pace.Settings);
        Said("the great storm over home worked out");

        var source = MadeIslands.Use(true);
        world.FocusSeed = seed;
        world.Focus = World.HomeCentre;
        world.FocusHeight = 3f;
        var near = new List<IslandPlan>();
        IslandPlan.Near(seed, World.HomeCentre, 40000f, near);
        Said("the seas laid out");
        do
        {
            Thread.Sleep(50);
            IslandPlan.Near(seed, World.HomeCentre, 40000f, near);
        } while (source.Failed == null && source.Busy(World.HomeCentre) > 0);
        if (source.Failed != null) Console.WriteLine(source.Failed);
        Said("every island seen from home, as far off");
        Console.WriteLine("  " + source.Holding());
        double cards = 0.0;
        var dearest = new List<(string who, double mb)>();
        var wanted = new List<IslandSeen>();
        Reach.Wanted(seed, World.HomeCentre, 3f, new List<IslandSeen>(), wanted);
        foreach (var seen in wanted)
        {
            var far = IslandFar.For(seen, seed).Packed();
            double mb = (far.verts.Length * 48.0 + far.tris.Length * 4.0) / MB;
            cards += mb;
            dearest.Add(($"{((IslandPlan)seen.plan).kind} {far.verts.Length} corners", mb));
        }
        Said($"{wanted.Count} far shapes made and let go");
        Console.WriteLine($"  their meshes {cards:0} MB on the card and as much again while readable; the dearest {string.Join(", ", dearest.OrderByDescending(d => d.mb).Take(5).Select(d => $"{d.who} {d.mb:0.0} MB"))}");
        foreach (var p in near.Where(p => (p.centre - World.HomeCentre).magnitude - p.half < Reach.BuildWithin && !p.outline && !p.coarse && stood.All(s => s.island.plan != p)).ToList()) Stand($"{p.kind} {(p.centre - World.HomeCentre).magnitude / 1000f:0.0} km off", p);
        if (!walked) return 0;

        Walked(stood, new Dictionary<string, object> { ["the village's shapes"] = village, ["the storm"] = storm });
        return 0;
    }

    static void Voyage(IslandWorld world, int seed)
    {
        const double Hours = 3.0, Each = 0.5;
        const float OutOfReach = 9000f;
        var voyage = new VoyageHeld(world, seed);
        var way = voyage.Way(12);
        Console.WriteLine($"{way.Count - 2} islands, {VoyageHeld.Long(way) / 1000f:0} km there and back in {Hours} hours");
        void Weighed(string when)
        {
            Console.WriteLine($"{when}: kept {VoyageHeld.KeptMB():0} MB, {voyage.Standing} islands standing of {voyage.Made} raised so far, {clock.Elapsed.TotalSeconds:0} s; {voyage.Source}");
            Console.WriteLine("  " + string.Join(", ", voyage.WhoHolds(12).Select(w => $"{w.who} {w.mb:0.0}")));
        }
        double next = 0.0;
        voyage.Sail(way, Hours, 9.0 * 3600.0, hour =>
        {
            if (hour < next - 1e-6) return;
            next += Each;
            Weighed($"hour {hour:0.0}");
        });
        var andBack = new List<Vector2> { way[0], way[0] + new Vector2(0f, -OutOfReach), way[0] };
        voyage.Sail(andBack, 0.3, (9.0 + Hours) * 3600.0, _ => { });
        Weighed("home's shore again, with all that stood beyond it let go");
    }

    static int deep = 1;
    static bool stands;

    static void Meshes(string name, RaisedIsland island)
    {
        MadeWhole.Fill(island);
        var g = island.Of<GroundStep.Made>();
        int corner = island.looks != null ? 72 : 40;
        var rows = new List<(string what, double drawn, double solid)>();
        double ground = 0.0, tiles = 0.0, stones = 0.0;
        foreach (var piece in (g.squares ?? new List<LandLevels>()).SelectMany(q => q.levels)) ground += piece.corners.Length * (double)corner + piece.tris.Length * 4.0;
        foreach (var tile in g.tiles ?? Array.Empty<GroundTiles.Tile>()) tiles += tile.verts.Length * 12.0 + tile.tris.Length * 4.0;
        rows.Add(("ground", ground, tiles));
        var r = island.Of<RocksStep.Made>();
        double rock = r.rocks?.looks != null ? 36.0 : 28.0;
        if (r.cut != null) rows.Add(("rocks", r.cut.SelectMany(c => c.levels).Sum(l => l.verts.Length * rock + l.tris.Length * 4.0) + r.rocks.farVerts.Length * rock + r.rocks.farTris.Length * 4.0, r.rocks.verts.Length * 12.0 + r.rocks.tris.Length * 4.0));
        foreach (var piece in (island.Of<PathStonesStep.Made>().pieces ?? new List<PathStonesStep.Piece>()).SelectMany(p => p.levels)) stones += piece.verts.Length * 40.0 + piece.tris.Length * 4.0;
        rows.Add(("the paths' stones", stones, 0.0));
        foreach (var (what, drawn, solid) in rows) Console.WriteLine($"  {name}, its {what}'s meshes: {drawn / MB:0.0} MB drawn on the card, as much again in memory while readable; {solid / MB:0.0} MB for what feet touch");
    }

    static void Walked(List<(string name, RaisedIsland island)> stood, Dictionary<string, object> others)
    {
        var walk = new HeapStepped();
        void Weighed(string who, object root)
        {
            var (bytes, parts) = walk.Paths(root, deep);
            if (bytes > 2 * MB) Console.WriteLine($"  {bytes / MB,7:0.0} MB  {who}: {string.Join(", ", parts.Where(p => p.bytes > 0.1 * MB).Take(12).Select(p => $"{p.part} {p.bytes / MB:0.0}"))}");
        }
        static Dictionary<Type, object> States(RaisedIsland of) => (Dictionary<Type, object>)typeof(RaisedIsland).GetField("state", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(of);
        foreach (var (_, island) in stood)
        {
            walk.KeepsOutOf(island);
            walk.KeepsOutOf(island.plan);
            foreach (object own in States(island).Values) walk.KeepsOutOf(own);
        }
        foreach (var (name, island) in stood)
        {
            Console.WriteLine(name);
            foreach (var f in typeof(RaisedIsland).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Where(f => f.Name != "state" && f.Name != "plan")) Weighed(f.Name, f.GetValue(island));
            foreach (var pair in States(island))
                foreach (var f in pair.Key.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)) Weighed($"{pair.Key.FullName}.{f.Name}", f.GetValue(pair.Value));
            foreach (var f in typeof(IslandPlan).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)) Weighed("its plan." + f.Name, f.GetValue(island.plan));
        }
        Console.WriteLine("everything else");
        foreach (var pair in others ?? new Dictionary<string, object>()) Weighed(pair.Key, pair.Value);
        foreach (var a in AppDomain.CurrentDomain.GetAssemblies().Where(a => a.GetName().Name.StartsWith("Boat")))
            foreach (var t in a.GetTypes().Where(t => !t.ContainsGenericParameters))
                foreach (var f in t.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly).Where(f => !f.IsLiteral && !f.FieldType.IsPrimitive && !f.IsDefined(typeof(ThreadStaticAttribute), false)))
                    Weighed(t.FullName + "." + f.Name, f.GetValue(null));
        if (stands) return;
        foreach (var (name, island) in stood) Meshes(name, island);
    }
}

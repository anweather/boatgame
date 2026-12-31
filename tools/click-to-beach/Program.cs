// What a start of the game does between the click and the beach, and after it, with no Unity: every long sum the game begins by itself, one after another in the game's own code, with what each takes. `clicktobeach <folder> [world] [only <words of one row|of another>]` is a first start with an empty folder and a second one with the folder the first has filled; docs/research/speed/from-click-to-beach/README.md.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

public static class Program
{
    static readonly CultureInfo Plain = CultureInfo.InvariantCulture;
    static string only;

    static string Root()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets"))) d = d.Parent;
        return d.FullName;
    }

    static double Core => Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;

    static double Compiling => System.Runtime.JitInfo.GetCompilationTime().TotalSeconds;

    static T Took<T>(string what, Func<T> work)
    {
        if (only != null && !only.Split('|').Any(o => what.Contains(o, StringComparison.Ordinal))) return default;
        double core = Core, compiled = Compiling, asked = GC.GetTotalAllocatedBytes(true) / 1e6;
        var clock = Stopwatch.StartNew();
        T made = default;
        string wrong = "";
        try { made = work(); }
        catch (Exception e) { wrong = "  NOT DONE: " + (e.InnerException ?? e).Message; }
        double took = clock.Elapsed.TotalSeconds;
        Console.WriteLine(string.Format(Plain, "{0,-58} {1,7:0} ms {2,7:0} ms of one core, {5,5:0} ms of it the program's own compiling, {3,6:0} MB asked for{4}", what, took * 1000.0, (Core - core) * 1000.0, GC.GetTotalAllocatedBytes(true) / 1e6 - asked, wrong, (Compiling - compiled) * 1000.0));
        return made;
    }

    static void Took(string what, Action work) => Took(what, () => { work(); return true; });

    static (string, byte[])[] Files(string folder) => Directory.GetFiles(folder, "*.bytes").OrderBy(f => f, StringComparer.Ordinal).Select(f => (Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f))).ToArray();

    static List<ShadeCells.Skin> Skins(HomeVillageShapes shapes)
    {
        var all = new List<ShadeCells.Skin>();
        foreach (var mesh in new[] { shapes.homes, shapes.between, shapes.stops, shapes.waits, shapes.waitsAndStops }.Concat(shapes.apart.Select(a => a.mesh)))
            foreach (var k in mesh.skins) all.Add(new ShadeCells.Skin(k.vertices.ToArray(), k.triangles.ToArray(), k.look.EndsWith(KitMesh.Indoors)));
        return all;
    }

    public static int Main(string[] args)
    {
        CultureInfo.CurrentCulture = Plain;
        string folder = Path.GetFullPath(args[0]), root = Root();
        int seed = args.Skip(1).Select(a => int.TryParse(a, out int s) ? s : 0).FirstOrDefault(s => s > 0);
        if (seed == 0) seed = 1;
        only = args.SkipWhile(a => a != "only").Skip(1).FirstOrDefault();
        var whole = Stopwatch.StartNew();
        double core = Core;
        typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, AllNew.Started(new[] { "Boat", AllNew.Flag }));
        PlanFacesFilled.Fill();
        BrokenCliffsStep.Folder = Path.Combine(root, "unity/Assets/StreamingAssets", WallSets.FolderName);
        if (DinosaurSwitch.On) WildWoods.Settles = DinosaurIsle.Settle;
        HomeVillageLaid.Fill();
        var world = IslandWorld.Current;
        world.MakeTheCay(CaySwitch.On(CommandLine.Given));
        world.PlantHome(HomePlantedSwitch.On);
        NearIsleHanded.HandInLaid(world);
        MadeIslands.Clock = () => whole.Elapsed.TotalSeconds;
        Directory.CreateDirectory(folder);
        IslandsKept.Folder = folder;
        RockKept.Folder = Path.Combine(folder, "rock");
        WorkKept.CodeFrom(() => WorkKept.CodeOf(CommandLine.Given, WallSets.PrintOf(BrokenCliffsStep.Folder), typeof(RaisingStep).Assembly));
        Took("whose files these are (the build's print)", () => WorkKept.Code);

        Took("the cay planned and made (one waits for it)", () => Cay(world, seed));
        if (only == "the cay")
        {
            WorkKept.Written();
            return 0;
        }
        var plan = Took("home planned", () => world.Home(seed)) ?? world.Home(seed);
        var stood = Took("home made", () => Made(plan, seed));
        Took("home's rock as seen from near", () => stood?.Of<BrokenCliffsStep.Made>().later?.Begin().Wait());
        Took("home written to the disk", WorkKept.Written);
        stood = null;
        if (only == "home") return 0;
        Took("home from afar", () => IslandFar.For(IslandsSeen.Home(seed), seed).Packed());
        var laid = HomeVillageLaid.PlanOf(plan);
        var shapes = Took("the village's shapes", () => HomeVillageShapes.Ahead(seed, true, true, folder).Result);
        Took("how low home's eaves hang", () => System.Threading.SpinWait.SpinUntil(() => shapes.room.Made));
        Took("the light in home's rooms", () => Lights(laid));
        var ship = ShipStory.Asked(CommandLine.Given).Dress();
        Took("the raft's shapes", () => { var dressed = RaftDressed.After(0); var skins = RaftMade.Logs(dressed); skins.Take(RaftMade.Over(dressed)); return skins; });
        Took("the ship's shapes", () => ShipLaid.Of(ship));
        Took("the ship's painted sails", () => Array.ConvertAll(ShipPlan.Masts, m => ShipSailPaint.Picture(ship, m)));

        var cells = Took("the village's shade in squares", () => new ShadeCells(Skins(shapes)).cells);
        Took("what the village's fire meets first", () => FireMeets.First(ShadeCells.Whole(cells), new Vector3(laid.site.middle.x, laid.Ground(laid.site.middle) + 1f, laid.site.middle.y), 30f));
        Took("what the sun meets first, its whole path", () => Sunned(cells));
        var drawn = shapes == null ? null : Drawn(shapes);
        Took("the village's squares in the picture", () => new SquaresBoxed(drawn, Vector3.zero));
        Took("the village's solid faces, joined", () => new SolidSquares(drawn.Select(d => ((IReadOnlyList<Vector3>)d.at, (IReadOnlyList<int>)d.tris))));

        Took("the air's two tables", () => Atmosphere.Transmittance(6361f, 0.5f));
        Took("the sand one lands on", LandingSandPacked.Levels);
        Took("the forest's leaves painted", () => MadeKept.Leaves(LeafSheet.Forest, typeof(IslandSprayPaint).Module, BlockPacked.Bytes(IslandSprayPaint.Wide, IslandSprayPaint.High, IslandSprayPaint.Mips), () => Painted(LeafSheet.Forest)));
        Took("the cut leaves of home painted (its file missing)", () => BlockPacked.Packed(SprayPaint.Sheet(0), SprayPaint.Wide, SprayPaint.High));
        Took("a kit's painting (its file missing)", () => PaintingPacked.Of(KitPaintings.All.First()));

        string people = Path.Combine(root, "unity/Assets/Boat/People");
        var read = Took("the people's files read", () => new PeopleRead(File.ReadAllText(Path.Combine(people, "people.txt")), File.ReadAllText(Path.Combine(people, "parts.txt")), Files(Path.Combine(people, "Moves")), Files(Path.Combine(people, "Crowd")), Files(Path.Combine(people, "Whole"))));
        var frames = PersonFrame.Read(File.ReadAllText(Path.Combine(people, "bodies.txt")));
        var alive = Took("the village's people and their day", () => HomeVillageAlive.Of(plan, read.rows, frames, 0, DaySky.Fair()));
        Took("their moves baked for the crowd", () => Baked(alive, read));
        Took("their bodies packed", () => CrowdPacked.All(read.far, read.rows, alive.life.people.ConvertAll(p => p.row), true, read.lighter));
        Took("the people gone through once", () => PeopleReady.GoneThrough(alive, new PersonActing(read.moves), seed));
        Took("the village's animals", () => new VillageBeasts(alive, true));

        Took("the loops of sound made from numbers", () => LowWork.For(0, Loops.Length, k => HeldSamples.Of(Truly.Evened(Loops[k].name, Loops[k].Looped()))));
        Took("the longest of the loops, a mountain of birds, kept", () => LoopKept.Of(HereRecipes.Rookery));
        Took("a meteor's rules read and played once", () => MeteorRules.Warmed(MeteorRules.Read(Path.Combine(root, "unity/Assets/StreamingAssets/Chemistry"))));
        Took("home's lane to its city", () => HomeLane.Of(seed));
        MadeIslands.Use(true);
        var pace = Pace.Settings;
        Took("the ask board's places", () => AskPlaces.Of(seed, p => Flax.Stands(p).Count > 0));
        Took("the same again, for the crew's book", () => AskPlaces.Of(seed, p => Flax.Stands(p).Count > 0));
        Took("the sea the board sends crews over", () => new SentSea(seed, p => Flax.Stands(p).Count > 0, null));
        Took("the shores somebody knows", () => new KnownIsles(seed, pace));
        Took("the crew's wall", () => ShelfVisits.PlaceOf(laid));
        Took("the places to rest", () => RestingPlaces.Of(seed));
        Took("the storms' swell", () => StormSwell.GatherAhead(seed, 0.0, pace, World.HomeCentre));
        Took("the great storm over home (only if it comes)", () => StormOverHome.Of(seed, pace));
        if (only == null) Took("the near village from afar", () => { if (NearIsleFar.Kept() == null) { var m = new NearIsleMade((NearIsleLaid)world.NearIsle(seed).made); m.Solids(); m.far.Keep(); } });
        Took("written to the disk", WorkKept.Written);
        Console.WriteLine(string.Format(Plain, "all, one after another: {0:0.0} s, {1:0.0} s of one core; {2:0.0} MB on the disk, {3} not taken ({4})", whole.Elapsed.TotalSeconds, Core - core, Weighs(folder) / 1048576.0, RockKept.Refused, RockKept.LastRefusal));
        return 0;
    }

    static readonly SoundRecipe[] Loops = { SeaRecipes.Motor, SeaRecipes.Whirlpool, SeaRecipes.HullPlayed, SeaRecipes.CreakPlayed, DeedRecipes.Under, DeedRecipes.Line, DeedRecipes.StoneDrags, HereRecipes.Rookery, WoodRecipes.Needles };

    static long Weighs(string folder) => new DirectoryInfo(folder).GetFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);

    static RaisedIsland Cay(IslandWorld world, int seed)
    {
        LowWork.First(PlantStand.Prepare);
        LowWork.First(FloraStand.Prepare);
        return LowWork.First(() => Made(world.Wreck(seed), seed)).Result;
    }

    static RaisedIsland Made(IslandPlan plan, int seed)
    {
        var island = new RaisedIsland(plan, seed);
        var clock = Stopwatch.StartNew();
        LowWork.Run(() => RaisingStep.MakeAll(island, () => clock.Elapsed.TotalSeconds)).Wait();
        Console.WriteLine("    " + string.Join(", ", island.madeSteps.Where(s => s.Item2 >= 0.05).Select(s => string.Format(Plain, "{0} {1:0}", s.Item1, s.Item2 * 1000.0))));
        return island;
    }

    static List<(Vector3[] at, int[] tris)> Drawn(HomeVillageShapes shapes)
    {
        var all = new List<(Vector3[], int[])>();
        foreach (var mesh in new[] { shapes.homes, shapes.between, shapes.waits })
            foreach (var k in mesh.skins) all.Add((k.vertices.ToArray(), k.triangles.ToArray()));
        return all;
    }

    static int Sunned(IReadOnlyList<ShadeCells.Cell> cells)
    {
        float latitude = Warmth.Latitude(World.Of(World.HomeCentre).y);
        var stretches = new SunStretches(cells, hour => Sky.SunDirection(hour, latitude));
        string file = SunStretchesKept.Print(stretches);
        if (SunStretchesKept.Read(stretches, file)) return 0;
        int made = 0;
        for (int next = stretches.Next(Sky.SunDirection(12f, latitude)); next >= 0; next = stretches.Next(Sky.SunDirection(12f, latitude)), made++) stretches.Make(next);
        stretches.Made();
        SunStretchesKept.Keep(stretches, file);
        return made;
    }

    static byte[] Painted(LeafSheet sheet) => BlockPacked.Packed(IslandSprayPaint.Sheet(sheet), IslandSprayPaint.Wide, IslandSprayPaint.High);

    static CrowdBake[] Baked(HomeVillageAlive alive, PeopleRead read)
    {
        return CrowdBakesKept.Of(alive.life.people.GroupBy(p => p.row.model).Select(g => g.First().frame).ToArray(), read.moves, null);
    }

    static int Lights(HomeVillagePlan plan)
    {
        var (at, size, door, fire) = (new Vector4[16], new Vector4[16], new Vector4[16], new Vector4[16]);
        int n = VillageLights.Rooms(HomeVillageRooms.Huts(plan), HomeVillageRooms.Rooms(plan), at, size, door, fire);
        LowWork.For(0, n, i => LightKept.Of(VillageLights.Dark(at[i], size[i], door[i])));
        return n;
    }
}

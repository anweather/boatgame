// The inputs of the ashore bench: a made island raised by the game's own raising steps (their made halves, in the core), and what is before each eye on it: the ground's and the rocks' corners as the game's meshes hold them, the maps its shaders read, the grass's patch round the eye, and where every plant in view stands, each at the level its distance shows. Usage: ashorelaid find <seeds> | lay <folder> <seed> <key | home> <eyes> [options] | film <folder> <seed> <key> <shot> --from <s> --frames <n> --rate <a second> | legends <seeds> | home <seed> [--plants] | home-map <seed> <file.ppm> | counts <seed>:<key> ... (today and planted: things standing, then the dearest triangles near, middle, far and all of five eyes); tools/ashore-bench/README.md.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

public static class Program
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = Inv;
        Scene.Shown = args.Contains("--shown");
        Scene.Whole = args.Contains("--whole");
        TreeLevels.Off = args.Contains("--was");
        if (args.Contains(LandFirst.Flag)) LandFirst.By = CitiesFirst();
        if (args.Length > 2 && args[0] == "brooks-wait") return BrooksSeen.Wait(int.Parse(args[1]), args.Skip(2).Where(a => a[0] != '-').ToArray());
        if (args.Length > 2 && args[0] == "brooks") return BrooksSeen.Say(int.Parse(args[1]), args.Skip(2).Where(a => a[0] != '-').ToArray());
        if (args[0] == "ledges") return PathStepsLaid.LedgesSaid(args.Skip(1).Where(a => a[0] != '-').Select(int.Parse));
        PathStepsLaid.Ledges();
        if (args[0] == "path-steps") return PathStepsLaid.Said(int.Parse(args[1]), args.Skip(2).Where(a => a[0] != '-').ToArray());
        if (args[0] == "landing-sand") return LandingSandLaid.Write(args[1], args.Length > 2);
        if (args[0] == "stand-list") return StandWait.List(int.Parse(args[1]));
        if (args[0] == "stand-print") return StandWait.Print(int.Parse(args[1]), args[2].Split(','), args.Contains("--played"), args.Contains("--kept"));
        if (args[0] == "stand-held") return StandWait.Left(int.Parse(args[1]), args[2].Split(','), args.Contains("--wait"), args.Contains("--kept"));
        if (args[0] == "stand-again") return StandWait.Again(int.Parse(args[1]), args[2].Split(','), args.Contains("--steps"), args.Contains("--rounds") ? int.Parse(args[Array.IndexOf(args, "--rounds") + 1]) : 3);
        if (args[0] == "stand-raise") return StandWait.Raised(int.Parse(args[1]), args[2].Split(','), args.Contains("--pieces"), args.Contains("--was"));
        if (args[0] == "stand-disk") return StandWait.Weighed(int.Parse(args[1]), int.Parse(args[2]), args.Contains("--every") ? int.Parse(args[Array.IndexOf(args, "--every") + 1]) : 1);
        if (args[0] == "stand-kept") return StandWait.Kept(int.Parse(args[1]), args[2].Split(','));
        if (args[0] == "stand-play") return StandWait.Play(int.Parse(args[1]), int.Parse(args[2]), args[3] == "flown");
        if (args[0] == "flown-eyes") return FlownEyes.Said(int.Parse(args[1]), args[2], int.Parse(args[3]));
        if (args[0] == "flies-past") return StandWait.FliesPast(int.Parse(args[1]), int.Parse(args[2]), args.Length > 3 && args[3][0] != '-' ? float.Parse(args[3], Inv) : 360f, args.Length > 4 && args[4][0] != '-' ? float.Parse(args[4], Inv) : 15f);
        if (args[0] == "stand-steps") return StandWait.Steps(int.Parse(args[1]), args[2].Split(','));
        if (args[0] == "streams") return StreamsSeen.Find(int.Parse(args[1]), int.Parse(args[2]));
        if (args[0] == "leaves-lit")
        {
            string Four(Vector4 v) => string.Format(CultureInfo.InvariantCulture, "[{0:R},{1:R},{2:R},{3:R}]", v.x, v.y, v.z, v.w);
            float up = float.Parse(args[1], CultureInfo.InvariantCulture);
            string Lit(bool woods) => $"{{\"_LeafLight\":{Four(LeafLight.Shown(1f, up, woods))},\"_LeafDusk\":{Four(LeafLight.Dusked(1f, up, woods))}}}";
            Console.WriteLine($"{{\"today\":{Lit(false)},\"new\":{Lit(true)}}}");
            return 0;
        }
        if (args[0] == "dam-again") return DamScene.Again(args[1], args[2].Split(','), float.Parse(args[3], Inv), float.Parse(args[4], Inv), args[5].Split(',').Select(x => float.Parse(x, Inv)).ToArray());
        if (args[0] == "find") return Find(args.Skip(1).Select(int.Parse));
        if (args[0] == "home")
        {
            Costs.HomeSaid(int.Parse(args[1]), args.Contains("--plants"));
            return 0;
        }
        if (args[0] == "forest-trees")
        {
            BrokenCliffsStep.Folder = Path.Combine("unity/Assets/StreamingAssets", WallSets.FolderName);
            return ForestCounted.Said(args);
        }
        if (args[0] == "isle-where") return Where.Isle(int.Parse(args[1]), int.Parse(args[2]), args[3].Split(','));
        if (args[0] == "cay-where")
        {
            Where.Cay(int.Parse(args[1]));
            return 0;
        }
        if (args[0] == "palm-shade") return PalmShade.Said(1, float.Parse(args[1], Inv));
        if (args[0] == "castle-around") return CastleAround.Said(args[1]);
        if (args[0] == "eight") return Where.Eight(args);
        if (args[0] == "town-draws") return Where.TownDraws(args);
        if (args[0] == "town-same") return Where.TownIsSame(args[1]);
        if (args[0] == "city-draws") return Where.CityDraws(args);
        if (args[0] == "castle-held") return CastleHeld.Said();
        if (args[0] == "castle-counted") return CastleCounted.Said(args.Length > 1 ? args[1] : "market,hall,bay");
        if (args[0] == "where-beach")
        {
            foreach (string key in args[2].Split(',')) Where.Beach(int.Parse(args[1]), int.Parse(key));
            return 0;
        }
        if (args[0] == "where")
        {
            Where.Said(int.Parse(args[1]), args);
            return 0;
        }
        if (args[0] == "home-map")
        {
            HomeMap.Said(int.Parse(args[1]), args[2]);
            return 0;
        }
        if (args[0] == "levels")
        {
            Levels.Said(args);
            return 0;
        }
        if (args[0] == "sheet")
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var made = IslandSprayPaint.Sheet(Enum.Parse<LeafSheet>(args[1]));
            Console.WriteLine($"{args[1]}: painted in {clock.Elapsed.TotalSeconds:0.00} s");
            SheetTo(args[2], made);
            return 0;
        }
        if (args[0] == "life")
        {
            foreach (string one in args.Skip(1)) AnimalsCounted.Said(int.Parse(one.Split(':')[0]), int.Parse(one.Split(':')[1]));
            return 0;
        }
        if (args[0] == "counts")
        {
            foreach (string one in args.Skip(1).Where(a => a != "--cut-leaves"))
                foreach (bool cut in args.Contains("--cut-leaves") ? new[] { false, true } : new[] { false }) Costs.IslandSaid(int.Parse(one.Split(':')[0]), int.Parse(one.Split(':')[1]), true, cut);
            if (args.Contains("--cut-leaves")) return 0;
            foreach (string one in args.Skip(1)) Costs.IslandSaid(int.Parse(one.Split(':')[0]), int.Parse(one.Split(':')[1]), false);
            return 0;
        }
        if (args[0] == "flora")
        {
            FloraFound(int.Parse(args[1]), int.Parse(args[2]));
            return 0;
        }
        if (args[0] == "far-heaps")
        {
            FarHeapsFound.Write(args[1]);
            return 0;
        }
        if (args[0] == "far-heaps-forest")
        {
            FarHeapsFound.WriteForest(args[1]);
            return 0;
        }
        if (args[0] == "city")
        {
            CityAsked.Said(int.Parse(args[1]), int.Parse(args[2]), args.Skip(3).Where(a => a.Contains('>')));
            return 0;
        }
        if (args[0] == "fresh-page")
        {
            FreshPage.Write(int.Parse(args[1]), args[2]);
            return 0;
        }
        if (args[0] == "fresh-line")
        {
            var v = args[2].Split(':').Select(w => float.Parse(w, Inv)).ToArray();
            FreshMeasured.Line(int.Parse(args[1]), v[0], v[1], v[2], v[3]);
            return 0;
        }
        if (args[0] == "fresh-print")
        {
            CityPrint.Said(args.Skip(1).Select(int.Parse));
            return 0;
        }
        if (args[0] == "kinds-weighed") return KindsWeighed.Said(args[1], args.Length > 2 && !args[2].StartsWith("-") ? args[2] : null);
        if (args[0] == "hulks-made") return HulkMade.Said(args[1], args[2], (int)Number(args, "seed", 0f), (int)Number(args, "seeds", 1f));
        if (args[0] == "city-new") return CityStarted.Said(args[1], args[2], args[3], args[4]);
        if (args[0] == "city-stone") return CityStone.Said(args[1], (int)Number(args, "seed", 1f), (int)Number(args, "seeds", 10f));
        if (args[0] == "city-made")
        {
            return CityMade.Said(args[1], args[2], (int)Number(args, "seed", 0f), (int)Number(args, "seeds", 1f), Word(args, "town"));
        }
        if (args[0] == "fresh-measure")
        {
            FreshMeasured.Said(int.Parse(args[1]), args[2]);
            return 0;
        }
        if (args[0] == "river-streams")
        {
            RiverWorlds.Streams(args.Skip(1).Select(int.Parse));
            return 0;
        }
        if (args[0] == "great-page")
        {
            RiverPage.Great = true;
            RiverPage.Write(args[1], new[] { args[2], args[3], "0", "0" });
            File.WriteAllBytes(Path.Combine(args[1], "torn.rgba"), TornPicture.Made());
            return 0;
        }
        if (args[0] == "great-said")
        {
            GreatFallSeen.Said(args.Skip(1).Select(int.Parse));
            return 0;
        }
        if (args[0] == "great-near")
        {
            GreatFallSeen.Near(int.Parse(args[1]), args[2], float.Parse(args[3], Inv));
            return 0;
        }
        if (args[0] == "great-map")
        {
            GreatFallSeen.Map(int.Parse(args[1]), int.Parse(args[2]), args[3], new Vector2(float.Parse(args[4], Inv), float.Parse(args[5], Inv)), float.Parse(args[6], Inv));
            return 0;
        }
        if (args[0] == "great-where")
        {
            GreatFallSeen.Where(args.Skip(1).Select(int.Parse));
            return 0;
        }
        if (args[0] == "river-across")
        {
            RiverWorlds.Mouth(int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3]), float.Parse(args[4], Inv));
            return 0;
        }
        if (args[0] == "sheet-edges") return SheetEdgesSaid.Say(args.Skip(1).Where(a => a[0] != '-').ToArray(), args.Contains("--where"));
        if (args[0] == "mouth-sea") return MouthSea.Write(args[1], args.Skip(2).ToArray());
        if (args[0] == "sheet-map") return SheetEdgesSaid.Map(args[1], float.Parse(args[2], Inv), float.Parse(args[3], Inv), float.Parse(args[4], Inv));
        if (args[0] == "river-worlds")
        {
            RiverWorlds.Rules(args[1], args.Skip(2).Select(int.Parse));
            return 0;
        }
        if (args[0] == "river-sounds")
        {
            RiverPage.WriteSounds(args[1]);
            return 0;
        }
        if (args[0] == "river-page")
        {
            RiverPage.Write(args[1], args.Skip(2).ToArray());
            return 0;
        }
        if (args[0] == "falls-again")
        {
            PlaceScene.River = true;
            PlaceScene.Worn = args.Contains("--worn");
            IslandWorld.Current.TornFalls = args.Contains(TornFallsSwitch.Asked);
            RiverLaid.FallsAgain(args[1]);
            return 0;
        }
        if (args[0] == "river-held")
        {
            RiverWait.Held(int.Parse(args[1]), args.Skip(2).Select(int.Parse));
            return 0;
        }
        if (args[0] == "river-wait")
        {
            if (args.Length > 2) RiverWait.Ordinary(int.Parse(args[1]), args.Skip(2).Select(int.Parse));
            else RiverWait.Say();
            return 0;
        }
        if (args[0] == "dirt-wait") return DirtWait.Said(args[1], CitiesFirst);
        if (args[0] == "life-wait") return LifeWait.Said(args[1], () => CitiesFirst());
        if (args[0] == "land-first")
        {
            LandFirstMeasured.Said(int.Parse(args[1]), args[2]);
            return 0;
        }
        if (args[0] == "square-pieces")
        {
            SquaresAsked.Pieces(args[1]);
            return 0;
        }
        if (args[0] == "valley-map")
        {
            ValleyMap.Run(args);
            return 0;
        }
        if (args[0] == "feet-wait")
        {
            FeetWait.Say();
            return 0;
        }
        if (args[0] == "worn-wait")
        {
            WornWait.Say(ValleyRockSwitch.In(args));
            return 0;
        }
        if (args[0] == "squares")
        {
            SquaresAsked.Said(int.Parse(args[1]), int.Parse(args[2]), args[3]);
            return 0;
        }
        if (args[0] == "cities")
        {
            FarScene.Cities(int.Parse(args[1]));
            return 0;
        }
        if (args[0] == "legends")
        {
            Film.Found(args.Skip(1).Select(int.Parse));
            return 0;
        }
        if (args[0] == "grounded")
        {
            CliffsAnswered.Fill();
            BrokenCliffsStep.On = true;
            BrokenCliffsStep.Folder = Path.Combine("unity/Assets/StreamingAssets", WallSets.FolderName);
            int from = int.Parse(args[1]), to = int.Parse(args[2]);
            Grounded.Said(Enumerable.Range(from, to - from + 1), (int)Number(args, "made", 2f));
            return 0;
        }
        GorgeSwitch.On = args.Contains("--gorge");
        PlaceScene.River = args.Contains("--river");
        PlaceScene.Worn = args.Contains("--worn");
        GorgeLaid.Dark = args.Contains("--dark");
        GorgeLaid.Again = args.Contains("--again");
        GorgesAnswered.Fill();
        CliffsAnswered.Fill();
        MadeIslands.TownStands = CityStands.Of;
        CliffsHanded.SeenBy(BrokenCliffsStep.FromAfar);
        BrokenCliffsStep.On = args.Contains("--cliffs");
        IslandWorld.Current.PlankWalks = args.Contains("--planks");
        CliffLayersSwitch.On = args.Contains("--layers");
        PlaceScene.Rock = ValleyRockSwitch.In(args);
        IslandWorld.Current.CliffFeet = args.Contains(CliffFeetSwitch.Asked);
        IslandWorld.Current.TornFalls = args.Contains(TornFallsSwitch.Asked);
        IslandWorld.Current.GreatFalls = args.Contains(GreatFallSwitch.Asked);
        BrokenCliffsStep.Folder = Path.Combine("unity/Assets/StreamingAssets", WallSets.FolderName);
        var folder = args[1];
        Directory.CreateDirectory(folder);
        int seed = int.Parse(args[2]);
        var asked = args[4].Split(',');
        var view = new View { seed = seed, key = int.TryParse(args[3], out int numbered) ? numbered : 0, fov = Number(args, "fov", 60f), aspect = Number(args, "aspect", 16f / 9f), wind = Number(args, "wind", 5f), clock = Number(args, "clock", 30f), hour = Number(args, "hour", 10f), day = (long)Number(args, "day", 4f), rate = Number(args, "rate", 10f), film = (int)Number(args, "film", 1f), animals = Word(args, "animals"), beasts = Word(args, "beasts"), look = Word(args, "look"), paving = Word(args, "paving"), dials = Word(args, "dials"), city = Word(args, "city"), recipe = Word(args, "recipe"), crew = Word(args, "crew"), leaf = Number(args, "leaf", 0f), sunUp = Number(args, "sun-up", 1f), sunWay = new Vector3(Number(args, "sun-x", -1f), Number(args, "sun-up", 1f), Number(args, "sun-z", 0f)) };
        if (args[0] == "far-woods")
        {
            FarWoodsSaid.Said(int.Parse(args[2]), args[3].Split(',').Select(int.Parse), args.Contains("--where"));
            return 0;
        }
        if (args[0] == "far-rocks")
        {
            if (args[3] == "list") FarRocksSaid.List(seed);
            else FarRocksSaid.Said(folder, seed, args[3].Split(',').Select(int.Parse), args.Contains("--each"));
            return 0;
        }
        if (args[0] == "far")
        {
            FarScene.Again(folder, seed, args[3], args.Contains("--plants"));
            return 0;
        }
        if (args[0] == "film")
        {
            var film = new Film { shot = args[4], from = Number(args, "from", 0f), rate = Number(args, "rate", 8f), frames = (int)Number(args, "frames", 1f), which = (int)Number(args, "passing", 0f) };
            Scene.Write(folder, seed, IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == int.Parse(args[3])), film.Asked, view, true, film);
            return 0;
        }
        Scene.Rained = Number(args, "rained", 0f);
        Scene.RainedSide = Number(args, "rained-side", -1f);
        HomeFall.On = args.Contains("--home-fall");
        CutLeaves.On = args.Contains("--cut-leaves");
        TroddenLook.Shown = args.Contains("--trodden");
        IslandWorld.Current.PathSteps = args.Contains("--path-steps");
        UnderfootLook.On = args.Contains("--underfoot");
        if (CutLeaves.On)
        {
            var own = args[3] == "valley" && PlaceScene.River ? IslandLeaves.Of("downs") : args[3] == "dam" ? IslandLeaves.Of(DamSpared.GrowsAs) : args[3] is "cay" or "near" or "valley" or "home" ? null : args[3] == "forest" ? LeafSheet.Forest : args[3].StartsWith("hulks") ? IslandLeaves.Of(HulkScene.RecipeOf(Word(args, "recipe")).land.biome) : DirtScene.Is(args[3]) ? IslandLeaves.Of(DirtScene.Biome(args[3])) : FreshScene.Is(args[3]) ? IslandLeaves.Of(FreshScene.RecipeOf(Word(args, "recipe")).land.biome, LifeFirst.On) : IslandLeaves.Of(IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == int.Parse(args[3])).recipe.biome.id);
            Stands.Sheet = own;
            if (PlaceScene.River) SheetTo(Path.Combine(folder, $"sprays{Stand.OwnSheet + 1}.f32"), IslandSprayPaint.Sheet(IslandLeaves.Of(args[3] == "valley" ? "pines" : "downs").Value));
            if (own is { } sheet) SheetTo(Path.Combine(folder, $"sprays{Stand.OwnSheet}.f32"), IslandSprayPaint.Sheet(sheet));
            for (int k = 0; k < CutLeaves.Sheets; k++) SheetTo(Path.Combine(folder, $"sprays{k}.f32"), SprayPaint.Sheet(k));
        }
        if (args[3] == "hulks") HulkScene.Write(folder, seed, asked, view, args.Contains("--plants"));
        else if (DirtScene.Is(args[3])) DirtScene.Write(folder, seed, args[3], asked, view, args.Contains("--plants"));
        else if (FreshScene.Is(args[3])) FreshScene.Write(folder, seed, args[3], asked, view, args.Contains("--plants"));
        else if (args[3] is "cay" or "near" or "valley") PlaceScene.Write(folder, seed, args[3], asked, view, args.Contains("--plants"));
        else if (args[3] == "dam")
        {
            var lies = (Word(args, "dam") ?? "30.25,0,0").Split(',').Select(x => float.Parse(x, Inv)).ToArray();
            DamScene.Write(folder, seed, asked, view, args.Contains("--plants"), lies[0], lies[1], lies[2]);
        }
        else if (args[3] is "home" or "forest") HomeScene.Write(folder, seed, args[3], asked, view, args.Contains("--plants"));
        else Scene.Write(folder, seed, IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == int.Parse(args[3])), asked, view, args.Contains("--plants"));
        return 0;
    }

    static HulkCitiesFirst CitiesFirst(bool dirtStays = false)
    {
        string folder = Path.Combine("unity/Assets/Resources", CityRecipes.Folder), chosen = Path.Combine(folder, LandFirstCities.Chosen + ".txt");
        IEnumerable<(string file, string text)> Of(string kept) => Directory.GetFiles(kept, "*.json").OrderBy(f => f, StringComparer.Ordinal).Select(f => (Path.GetFileName(f), File.ReadAllText(f))).ToList();
        return new HulkCitiesFirst(new LandFirstCities(Of(folder), File.ReadAllText(chosen), CityRecipes.TownsKept(), dirtStays), Of(Path.Combine("unity/Assets/Resources", HulkRecipe.Folder)));
    }

    static void SheetTo(string file, Color[][] mips)
    {
        using var into = File.Create(file);
        foreach (var mip in mips) into.Write(MemoryMarshal.AsBytes<Color>(mip));
    }

    static string Word(string[] args, string name)
    {
        int i = Array.IndexOf(args, "--" + name);
        return i < 0 || args[i + 1] == "none" ? null : args[i + 1];
    }

    static float Number(string[] args, string name, float given)
    {
        int i = Array.IndexOf(args, "--" + name);
        return i < 0 ? given : float.Parse(args[i + 1], Inv);
    }

    static void FloraFound(int seed, int most)
    {
        IslandPlantsSwitch.On = true;
        var source = MadeIslands.Use();
        int with = 0, trees = 0, looked = 0;
        foreach (var p in IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).OrderBy(p => (p.centre - World.HomeCentre).magnitude).Take(most))
        {
            source.Only = p.key;
            var into = new List<IslandPlan>();
            source.In(seed, p.i, p.j, into);
            if (into.Count == 0) continue;
            var island = new RaisedIsland(into[0], seed);
            foreach (var step in RaisingStep.ByMake.Where(s => s.MakeOrder <= new PlantsStep().MakeOrder)) step.Make(island);
            var flora = island.Of<PlantsStep.Made>().flora;
            looked++;
            int all = flora?.Count ?? 0, heliotropes = flora?.Count(f => f.kind == FloraKind.TreeHeliotrope) ?? 0;
            if (all > 0) with++;
            if (heliotropes > 0) trees++;
            Console.WriteLine($"{p.key}\t{p.recipe.biome.id}\t{all} pieces of the flora, {heliotropes} tree heliotropes, {island.Of<RocksStep.Made>().rocks.rocks.Count} stones");
        }
        Console.WriteLine($"seed {seed}, the {looked} nearest: {with} with the flora, {trees} with a tree heliotrope");
    }

    static int Find(IEnumerable<int> seeds)
    {
        foreach (int seed in seeds)
        {
            var home = World.HomeCentre;
            foreach (var p in IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).OrderBy(p => (p.centre - home).magnitude).Take(400))
                Console.WriteLine($"{seed}\t{p.key}\t{p.recipe.biome.id}\t{p.recipe.form}\t{p.recipe.radius:0}\t{p.recipe.peak:0}\t{(p.centre - home).magnitude / 1000f:0.0}\t{p.recipe.seed}");
        }
        return 0;
    }
}

public sealed class View
{
    public float fov, aspect, wind, clock, hour, leaf, sunUp;
    public int film = 1;
    public long day = 4;
    public float rate = 10f;
    public string animals, beasts, look, crew, paving, dials, city, recipe;
    public int seed, key;
    public Vector3 sunWay;
}

public static class Bytes
{
    public static void Write<T>(string file, IList<T> values) where T : struct
    {
        var array = values as T[] ?? values.ToArray();
        string apart = $"{file}.{Environment.ProcessId}";
        using (var f = File.Create(apart)) f.Write(MemoryMarshal.AsBytes(array.AsSpan()));
        File.Move(apart, file, true);
    }
}

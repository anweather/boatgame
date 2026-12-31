// How long a great city of the world takes to stand, with no Unity: its island, its sums and every piece that is laid of it, in the game's own code. `citystands <folder> [world] [only <theme,theme>]`; docs/research/speed/city-stands-sooner/README.md.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    static readonly CultureInfo Plain = CultureInfo.InvariantCulture;

    static string Root()
    {
        var d = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets"))) d = d.Parent;
        return d.FullName;
    }

    public static int Main(string[] args)
    {
        CultureInfo.CurrentCulture = Plain;
        string folder = Path.GetFullPath(args[0]), root = Root();
        int seed = args.Skip(1).Select(a => int.TryParse(a, out int s) ? s : 0).FirstOrDefault(s => s > 0);
        if (seed == 0) seed = 1;
        var only = args.SkipWhile(a => a != "only").Skip(1).FirstOrDefault()?.Split(',');
        pictures = args.SkipWhile(a => a != "pictures").Skip(1).FirstOrDefault();
        if (pictures != null) Directory.CreateDirectory(pictures);
        typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, AllNew.Started(new[] { "Boat", AllNew.Flag }.Concat(args.Where(a => a.StartsWith("-"))).ToArray()));
        PlanFacesFilled.Fill();
        BrokenCliffsStep.Folder = Path.Combine(root, "unity/Assets/StreamingAssets", WallSets.FolderName);
        HomeVillageLaid.Fill();
        var clock = Stopwatch.StartNew();
        MadeIslands.Clock = () => clock.Elapsed.TotalSeconds;
        Directory.CreateDirectory(folder);
        IslandsKept.Folder = folder;
        RockKept.Folder = Path.Combine(folder, "rock");
        WorkKept.CodeFrom(() => WorkKept.CodeOf(CommandLine.Given, WallSets.PrintOf(BrokenCliffsStep.Folder), typeof(RaisingStep).Assembly));
        if (CommandLine.Has(LandFirst.Flag)) LandFirst.By = FromRecipes(Path.Combine(root, "unity/Assets/Resources"));
        MadeIslands.Use(false);
        var made = (MadeIslands)IslandPlan.Source;
        var themes = CityThemes.All.Select(t => t.id).Where(t => made.CityOf(seed, t) != null && (only == null || only.Contains(t))).ToArray();
        if (themes.Length == 0) Console.WriteLine($"{made.PlacedIn(seed).Count} islands; cities {string.Join(" ", made.PlacedIn(seed).Select(p => (p.key, made.CityAt(seed, p.centre, out string at), at)).Where(p => p.at != null).Select(p => p.at))}");
        Console.WriteLine($"world {seed}: {string.Join(" ", themes)}; set up in {clock.Elapsed.TotalSeconds:0.0} s");
        if (args.Contains("list")) return 0;
        foreach (string theme in themes) One(made, seed, theme, folder, clock);
        WorkKept.Written();
        return 0;
    }

    static HulkCitiesFirst FromRecipes(string resources)
    {
        List<(string, string)> Kept(string of) => Directory.GetFiles(Path.Combine(resources, of), "*.json").OrderBy(f => f, StringComparer.Ordinal).Select(f => (Path.GetFileName(f), File.ReadAllText(f))).ToList();
        return new HulkCitiesFirst(new LandFirstCities(Kept(CityRecipes.Folder), File.ReadAllText(Path.Combine(resources, CityRecipes.Folder, LandFirstCities.Chosen + ".txt")), Kept(CityRecipes.TownFolder), CommandLine.Has(DirtStays.Flag)), Kept(HulkRecipe.Folder));
    }

    static void One(MadeIslands made, int seed, string theme, string folder, Stopwatch clock)
    {
        var placed = made.CityOf(seed, theme);
        double from = clock.Elapsed.TotalSeconds;
        var near = new List<IslandPlan>();
        IslandPlan.Near(seed, placed.centre, 1f, near);
        var plan = near.Find(p => (p.centre - placed.centre).sqrMagnitude < 1f);
        double settled = clock.Elapsed.TotalSeconds;
        var island = new RaisedIsland(plan, seed);
        LowWork.Run(() => RaisingStep.MakeAll(island, () => clock.Elapsed.TotalSeconds)).Wait();
        double raised = clock.Elapsed.TotalSeconds;
        var city = made.SitesOf(seed, placed.key).city;
        var shape = (plan.made as MadeGround)?.shape;
        float Ground(Vector2 local)
        {
            float h = plan.Height(local + placed.centre);
            return shape != null ? Mathf.Max(h, shape.banks.Masonry(local)) : h;
        }
        float line = (city.reach > float.NegativeInfinity ? city.reach : 0f) + CityShore.Margin - 0.3f;
        var sums = new CitySums(city, Ground, line, 0f, new HashSet<CityPaving.Surface>()) { shape = shape, afarFolder = Path.Combine(folder, "cities"), clock = () => clock.Elapsed.TotalSeconds };
        CitySums Again() => new(city, Ground, line, 0f, new HashSet<CityPaving.Surface>()) { shape = shape, afarFolder = Path.Combine(folder, "cities"), clock = () => clock.Elapsed.TotalSeconds };
        Again().Sum();
        double began = clock.Elapsed.TotalSeconds;
        sums.Sum();
        double summed = clock.Elapsed.TotalSeconds;
        LowWork.For(0, sums.houses.tiles.Count, i =>
        {
            sums.houses.tiles[i].makeSeen();
            sums.houses.tiles[i].makeNear();
        });
        double shaped = clock.Elapsed.TotalSeconds;
        bool later = sums.houses.shapedLater != null;
        if (later) LowWork.Run(sums.houses.shapedLater).Wait();
        Console.WriteLine($"\n{theme}: {city.name}, {city.plots.Count} plots; its island settled {settled - from:0.0} s, its ground and plants {raised - settled:0.0} s; its sums {summed - began:0.0} s and every tile's shapes {shaped - summed:0.0} s{(later ? $", the shapes from afar come {clock.Elapsed.TotalSeconds - shaped:0.0} s later" : "")}");
        Console.WriteLine("  sums: " + string.Join(", ", sums.took.Where(t => t.ms >= 20).Select(t => $"{t.part} {t.ms:0}")));
        double old = 0.0;
        int jobs = 0;
        Console.WriteLine($"  {"kind, as laid before",-28}{"jobs",7}{"things",8}{"corners",10}{"MB",7}{"ms",7}");
        foreach (var (kind, all) in Pieces(sums))
        {
            double ms = all.Sum(p => Modelled.Before(p.things, p.corners));
            old += ms;
            jobs += all.Count;
            Console.WriteLine($"  {kind,-28}{all.Count,7}{all.Sum(p => p.things),8}{all.Sum(p => p.corners),10}{all.Sum(p => p.corners) * 38 / 1e6,7:0.0}{ms,7:0}");
        }
        double frames = Math.Max(old / (LayingPace.SparedMs + 0.3), jobs / 400.0);
        Console.WriteLine($"  before: {jobs} jobs, about {old:0} ms of the drawing thread; {shaped - began:0.0} s of sums, then {frames / 60:0} s of laying at 60 frames a second, {frames / 30:0} at 30; nothing of it seen before");
        var (qf, qt) = CityPaving.QuayLine(city);
        var sea = city.seaward.normalized;
        var eyes = new (string, Vector3, Vector3)[]
        {
            ("from the ship, 2.5 km off", new Vector3(qt.x + sea.x * 2500f, 6f, qt.y + sea.y * 2500f), new Vector3(-sea.x, 0f, -sea.y)),
            ("from 300 m off the quay", new Vector3(qt.x + sea.x * 300f, 6f, qt.y + sea.y * 300f), new Vector3(-sea.x, 0f, -sea.y)),
            ("in the market", new Vector3(city.market.x, Ground(city.market) + 1.7f, city.market.y), new Vector3(sea.x, 0f, sea.y)),
        };
        if (pictures != null)
        {
            foreach (var (name, off, among) in new[] { ("ship", 420f, false), ("market", 0f, true) })
            {
                if (among && sums.pieces.ships.Count > 0) continue;
                var eye = among ? eyes[2].Item2 : new Vector3(qt.x + sea.x * off, 5f, qt.y + sea.y * off);
                var again = Again();
                Laid(again, name, eye, among ? eyes[2].Item3 : new Vector3(-sea.x, 0.02f, -sea.y).normalized, clock, () => new Pictures(again, city, Ground, eye, among ? eyes[2].Item3 : new Vector3(-sea.x, 0.02f, -sea.y).normalized, among ? 50f : 16f), Path.Combine(pictures, theme + "-" + name + ".png"), shaped - began + frames / 30, among);
            }
            return;
        }
        foreach (var (where, eye, forward) in eyes) Laid(Again(), where, eye, forward, clock);
    }

    const double Frame = 1.0 / 60.0;

    static string pictures;

    static void Laid(CitySums sums, string where, Vector3 eye, Vector3 forward, Stopwatch clock, Func<Pictures> seenBy = null, string file = null, double before = 0.0, bool among = false)
    {
        double from = clock.Elapsed.TotalSeconds;
        double Now() => clock.Elapsed.TotalSeconds - from;
        var summing = LowWork.Run(sums.Sum);
        summing.Wait();
        double summed = Now();
        var round = new LayingRound(() => clock.Elapsed.TotalSeconds, w => LowWork.Run(w));
        int corners = 0, meshes = 0;
        double seen = -1.0, hand = -1.0, worst = 0.0;
        string longest = "";
        var laidAt = new Dictionary<LayingPiece, double>();
        double keeping = 0.0;
        var kept = seenBy?.Invoke();
        from = clock.Elapsed.TotalSeconds - summed;
        foreach (var p in sums.pieces.all)
        {
            var piece = p;
            bool begun = false;
            piece.lay = () =>
            {
                if (kept != null && !begun)
                {
                    double was = clock.Elapsed.TotalSeconds;
                    kept.Keep(piece);
                    keeping += clock.Elapsed.TotalSeconds - was;
                    begun = true;
                }
                double ms = Modelled.Now(sums.pieces, piece, out bool last, out int c, out int m);
                if (ms > worst) (worst, longest) = (ms, piece.what);
                corners += c;
                meshes += m;
                double until = clock.Elapsed.TotalSeconds + ms / 1000.0;
                while (clock.Elapsed.TotalSeconds < until) { }
                if (last) laidAt[piece] = Now() - keeping;
                return last;
            };
            round.Add(piece);
        }
        int frames = 0;
        double spent = 0.0;
        while (round.Left)
        {
            double began = Now();
            round.Step(eye, forward, LayingPace.SparedMs / 1000.0);
            double took = Now() - began;
            spent += took;
            frames++;
            if (seen < 0.0 && round.SeenWhole) seen = Now() - keeping;
            if (hand < 0.0 && !sums.pieces.all.Exists(p => !p.laid && LayingOrder.Away(p, eye) <= LayingOrder.AtHand)) hand = Now();
            double rest = Frame - took;
            if (rest > 0.0) System.Threading.Thread.Sleep((int)(rest * 1000.0));
        }
        if (round.LongestWas?.failed != null) Console.WriteLine("  FAILED " + round.LongestWas.failed);
        kept?.Strip(file, laidAt, seen, summed, before, among);
        Console.WriteLine($"  now, {where,-27} sums {summed,4:0.0} s, within 60 m {hand,4:0.0}, seen whole {seen,4:0.0}, all of it {Now(),4:0.0} s; {round.Count} pieces, {meshes} meshes, {corners} corners, {spent * 1000:0} ms of the drawing thread in {frames} frames, the longest piece {worst:0.0} ms ({longest}), {round.MostHeld >> 20} MB ready at most");
    }

    static IEnumerable<(string, List<(int things, int corners)>)> Pieces(CitySums s)
    {
        static int Corners(IEnumerable<KitMesh.Skin> skins) => skins.Sum(k => k.vertices.Count);
        static (int, int) Of(KitMesh m) => (m.skins.Count(k => k.vertices.Count > 0) > 0 ? 1 : 0, Corners(m.skins));
        if (s.paved != null) yield return ("paving", s.paved.cuts.Select(c => (1, c.corners.Count)).ToList());
        yield return ("ground", s.cuts.Select(c => (1, c.vertices.Count)).ToList());
        if (s.ships != null)
        {
            yield return ("ships plain", s.ships.bodies.Select(b => Of(b.plain)).ToList());
            yield return ("ships whole", s.ships.bodies.Select(b => (KitTogether.Shared(b.whole.skins).Count + KitTogether.Shared(b.rooms.skins).Count, Corners(b.whole.skins) + Corners(b.rooms.skins))).ToList());
        }
        yield return ("tiles, block", s.houses.tiles.Select(t => Of(t.block)).ToList());
        yield return ("tiles, plain", s.houses.tiles.Select(t => Of(t.plain)).ToList());
        yield return ("tiles, whole, a job a skin", s.houses.tiles.SelectMany(t => KitTogether.Shared(t.whole.skins)).Select(g => (1, Corners(g))).ToList());
        yield return ("walked into", s.houses.tiles.Where(t => t.walkedInto.Triangles > 0).Select(t => (KitTogether.Shared(t.walkedInto.skins).Count, Corners(t.walkedInto.skins))).ToList());
        yield return ("shells' boxes", s.blocks.held.Select(h => (h.Value.Count, 0)).ToList());
        yield return ("street ramps by 16", Enumerable.Range(0, (s.steps.ramps.Count + 15) / 16).Select(i => (Math.Min(16, s.steps.ramps.Count - i * 16), 0)).ToList());
        yield return ("blocks' boxes by 16", Enumerable.Range(0, (s.blocks.blocks.Count + 15) / 16).Select(i => (Math.Min(16, s.blocks.blocks.Count - i * 16), 0)).ToList());
        yield return ("signs", s.signs.Select(g => (g.boards.Count * 4, 0)).ToList());
        yield return ("furniture", s.furniture.tiles.Values.Select(m => (KitTogether.Of(m.skins, RainyTowns.On).Count, Corners(m.skins))).ToList());
        if (s.squares != null)
        {
            yield return ("squares", s.squares.squares.Select(q => (5, Corners(q.houses.skins) + Corners(q.things.skins) + Corners(q.housesPlain.skins) + Corners(q.thingsPlain.skins))).ToList());
            yield return ("squares' boxes by 16", Enumerable.Range(0, (s.squares.solid.Count + 15) / 16).Select(i => (16, 0)).ToList());
        }
    }
}

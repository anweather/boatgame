// The island tool's `island-sums <home|valley|castle|dam|key,...> [rounds] [switches]`: what each step of making an island asks of the processor, all cores together, beside the plain sum StartsQuicklyTests counts in (#1827): the middle of so many rounds, step by step, in plain sums and in seconds of one core. With -all-new and the play build's switches behind it, the islands as a player has them; with none, as the test has them. The castle's island is made whole, not by steps, and is one number. `island-sums later <home|valley|key,...>` says what rock seen from near waits for once its island stands (CliffsLater), by the clock: the second look for hollows, then the 2 m rock, and for eyes along the island's cliffs when the last piece within reach of each is made, in the order listed and nearest first; and how many pieces of work the game's own thread does before the rock within 34 m is at its finest, when all the 2 m rock must be in first and when the nearest comes first beside the finer (#1827). `island-sums first <home|world:key,...> [switches]` holds the rock one ends with against itself: made with what is solid asked for before the fallen-stone pass (CliffsLater.TakeFirst) and without, block by block to the bit, and how long and how large the first is.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

[PlaceTool("island-sums")]
public static class IslandSumsTool
{
    static string Walls()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", WallSets.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(WallSets.FolderName);
    }

    static double Worked() => Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;

    static double Seconds(Action work)
    {
        double from = Worked();
        work();
        return Worked() - from;
    }

    static void PlainSum()
    {
        var sums = new float[600];
        LowWork.For(0, sums.Length, k =>
        {
            float sum = 0f;
            for (int i = 0; i < 30000; i++) sum += BrokenCliffs.Noise(i * 0.37f, k * 0.61f, 3);
            sums[k] = sum;
        });
    }

    static IslandPlan Plan(string what)
    {
        if (what == "home") return IslandPlan.Home(1);
        if (what == "valley") return IslandWorld.Current.Valley(1);
        if (what.StartsWith("plank"))
        {
            var place = PlankPlaces.All.First(p => p.world == 1 && (p.centre - new Vector2(6237f, 24808f)).magnitude < 200f);
            what = FormattableString.Invariant($"1:{place.key}");
            Console.WriteLine($"plank {place.key} high {place.high} length {place.length}");
        }
        if (what.StartsWith("plank"))
        {
            var place = PlankPlaces.All.First(p => p.world == 1 && (p.centre - new Vector2(6237f, 24808f)).magnitude < 200f);
            what = FormattableString.Invariant($"1:{place.key}");
        }
        if (what == "dam")
        {
            new DamIslesHanded(IslandWorld.Current).HandIn();
            return IslandWorld.Current.Spires(1).Single(p => DamIslesHanded.Current.Under(p.made) != null);
        }
        var at = what.Split(':');
        int key = int.Parse(at[^1], CultureInfo.InvariantCulture), world = at.Length > 1 ? int.Parse(at[0], CultureInfo.InvariantCulture) : 1;
        var source = MadeIslands.Use(IslandWorld.Current);
        source.Only = key;
        var placed = source.PlacedIn(world).First(q => q.key == key);
        var found = new List<IslandPlan>();
        source.In(world, placed.i, placed.j, found);
        return found[0];
    }

    static double Middle(IEnumerable<double> of)
    {
        var all = of.OrderBy(x => x).ToArray();
        return all[all.Length / 2];
    }

    static void Castle(int rounds)
    {
        new CastleIsle();
        PlainSum();
        List<double> plain = new(), whole = new();
        for (int k = 0; k < rounds; k++)
        {
            plain.Add(Seconds(PlainSum));
            whole.Add(Seconds(() => new CastleIsle()));
        }
        Console.WriteLine(FormattableString.Invariant($"castle: {Middle(whole) / Middle(plain):0.0} plain sums, {Middle(whole):0.00} s of one core (a plain sum {Middle(plain):0.000} s)"));
    }

    static int WorkTillFine(IBrokenRock rock, Vector3 eye, bool waitsForAll)
    {
        var s = new CliffStream(rock.Chunks);
        foreach (var key in s.Coarsest) s.Standing(key);
        var coming = new Queue<CliffKey>(waitsForAll ? s.Feet : s.Feet.OrderBy(k => s.chunks.Away(k, eye)));
        var wanted = s.chunks.At(CliffKey.Finest).Where(k => s.chunks.Away(k, eye) < s.chunks.Within(k)).ToList();
        List<CliffKey> on = new(), off = new();
        int did = 0;
        for (; did < 100000 && !wanted.All(s.Shown); did++)
        {
            var job = default(CliffJob);
            if (!waitsForAll || coming.Count == 0)
            {
                s.Look(eye);
                while (s.Asks(out var key)) s.Made(key, false);
                job = s.Next();
            }
            if (job.work != CliffWork.Nothing) s.Did(job, on, off);
            else if (coming.Count > 0) s.Standing(coming.Dequeue());
            if (job.work == CliffWork.Lay) s.Baked(job.key);
        }
        return did;
    }

    static void Later(string what, IslandPlan plan)
    {
        const int Eyes = 12;
        var island = new RaisedIsland(plan, 1);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        if (island.Of<BrokenCliffsStep.Made>().rock is not { } rock) return;
        var keys = rock.Chunks.At(CliffKey.Feet);
        var clock = Stopwatch.StartNew();
        (rock as ILooksAgain)?.LookAgain();
        double looked = clock.Elapsed.TotalSeconds;
        var took = new double[keys.Count];
        LowWork.For(0, keys.Count, k =>
        {
            double from = clock.Elapsed.TotalSeconds;
            BrokenCliffsStep.Work(plan, rock, keys[k]);
            took[k] = clock.Elapsed.TotalSeconds - from;
        });
        double made = clock.Elapsed.TotalSeconds - looked, all = took.Sum();
        List<double> listed = new(), nearest = new(), waited = new(), beside = new();
        for (int e = 0; e < Eyes; e++)
        {
            var at = keys[e * keys.Count / Eyes];
            float size = BrokenSkin.Size(CliffKey.CellOf(CliffKey.Feet));
            var eye = new Vector3((at.x + 0.5f) * size, (at.y + 0.5f) * size, (at.z + 0.5f) * size);
            double Till(IEnumerable<int> order)
            {
                double sum = 0, last = 0;
                foreach (int k in order)
                {
                    sum += took[k];
                    if (rock.Chunks.Away(keys[k], eye) < CliffStream.SolidTill) last = sum;
                }
                return last / all * made;
            }
            waited.Add(WorkTillFine(rock, eye, true));
            beside.Add(WorkTillFine(rock, eye, false));
            listed.Add(Till(Enumerable.Range(0, keys.Count)));
            nearest.Add(Till(Enumerable.Range(0, keys.Count).OrderBy(k => rock.Chunks.Away(keys[k], eye))));
        }
        Console.WriteLine(FormattableString.Invariant($"{what}: the second look {looked:0.00} s, then {keys.Count} pieces of 2 m rock in {made:0.00} s; what lies within {CliffStream.SolidTill:0} m of an eye after {Middle(listed):0.00} s of that (at worst {listed.Max():0.00}) as listed, {Middle(nearest):0.00} s (at worst {nearest.Max():0.00}) nearest first; {Middle(waited)} pieces of work (at worst {waited.Max()}) till it is fine within 34 m when all must be in, {Middle(beside)} (at worst {beside.Max()}) beside"));
    }

    static ulong Print(BrokenCliffsStep.Handed of)
    {
        ulong print = 14695981039346656037UL;
        void All(ReadOnlySpan<byte> bytes)
        {
            foreach (byte b in bytes) print = (print ^ b) * 1099511628211UL;
        }
        All(MemoryMarshal.AsBytes<Vector3>(of.solid.at));
        All(MemoryMarshal.AsBytes<int>(of.solid.tris));
        foreach (var stone in of.solid.stones) All(MemoryMarshal.AsBytes<float>(new[] { stone.at.x, stone.at.y, stone.at.z, stone.size, stone.shape }));
        if (of.rock.Empty) return print;
        All(MemoryMarshal.AsBytes<CliffPiece.Corner>(of.rock.corners));
        All(MemoryMarshal.AsBytes<ushort>(of.rock.tris));
        return print;
    }

    static (Dictionary<CliffKey, ulong> prints, double seconds, double megabytes) Ends(IslandPlan plan, bool first)
    {
        var island = new RaisedIsland(plan, 1);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        var clock = Stopwatch.StartNew();
        long bytes = 0;
        if (first)
        {
            var keys = rock.Chunks.At(CliffKey.Feet);
            var after = ((ILooksAgain)rock).Aside();
            LowWork.For(0, keys.Count, k =>
            {
                rock.Piece(keys[k], out var solid);
                if (solid is { Empty: false }) System.Threading.Interlocked.Add(ref bytes, solid.at.Length * 12L + solid.tris.Length * 4L);
            });
            after();
        }
        double took = clock.Elapsed.TotalSeconds;
        ((ILooksAgain)rock).LookAgain();
        var all = rock.Chunks.At(CliffKey.Feet);
        var prints = new ulong[all.Count];
        LowWork.For(0, all.Count, k => prints[k] = Print(BrokenCliffsStep.Work(plan, rock, all[k])));
        return (all.Zip(prints).ToDictionary(p => p.First, p => p.Second), took, bytes / 1e6);
    }

    static bool TheSame(string what, IslandPlan plan)
    {
        var (plain, _, _) = Ends(plan, false);
        GC.Collect();
        var (asked, seconds, megabytes) = Ends(plan, true);
        int other = plain.Keys.Union(asked.Keys).Count(k => !plain.TryGetValue(k, out ulong a) || !asked.TryGetValue(k, out ulong b) || a != b);
        Console.WriteLine(FormattableString.Invariant($"{what}: {plain.Count} blocks, {other} end otherwise; the first solids in {seconds:0.00} s, {megabytes:0.0} MB"));
        return other == 0;
    }

    static void Swaps(string what, IslandPlan plan, string places)
    {
        var island = new RaisedIsland(plan, 1);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        List<CliffSolid> Solids(int level, Vector3 feet)
        {
            var found = new List<CliffSolid>();
            foreach (var key in rock.Chunks.At(CliffKey.Feet).Where(k => k.Away(feet) <= CliffFeet.FreedWithin))
                foreach (var one in level == CliffKey.Feet ? new[] { key } : rock.Chunks.Under(key))
                {
                    if (one.Away(feet) > CliffFeet.FreedWithin) continue;
                    rock.Piece(one, out var solid);
                    if (solid is { Empty: false }) found.Add(solid);
                }
            return found;
        }
        var stood = places.Split(';').Select(place => place.Split(',').Select(v => float.Parse(v, CultureInfo.InvariantCulture)).ToArray()).Select(at => new Vector3(at[0], at[1], at[2])).ToArray();
        var after = ((ILooksAgain)rock).Aside();
        var early = stood.Select(feet => Solids(CliffKey.Feet, feet)).ToArray();
        after();
        ((ILooksAgain)rock).LookAgain();
        for (int k = 0; k < stood.Length; k++)
        {
            List<CliffSolid> own = Solids(CliffKey.Feet, stood[k]), fine = Solids(CliffKey.Near, stood[k]);
            Console.WriteLine(FormattableString.Invariant($"{what} at {stood[k].x} {stood[k].y} {stood[k].z}: {CliffFeet.Moves(early[k], own, stood[k]):0.00} m when the block's own piece comes, {CliffFeet.Moves(own, fine, stood[k]):0.00} m when the finest does"));
        }
    }

    public static int Run(string[] args)
    {
        var inv = CultureInfo.InvariantCulture;
        int rounds = args.Length > 2 && int.TryParse(args[2], out int asked) ? asked : 7;
        IslandWorld.Use(new IslandWorld { Assets = Path.Combine(Walls(), "..") });
        if (!CommandLine.Given.Contains(AllNew.Flag)) IslandPlantsSwitch.On = true;
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Walls();
        BrokenCliffsStep.On = true;
        bool later = args[1] == "later", first = args[1] == "first", same = true;
        string asks = later || first || args[1] == "swaps" ? args[2] : args[1];
        if (asks.Contains("valley")) ValleyIsleDress.HandIn(IslandWorld.Current, Path.Combine(Walls(), "..", "ValleyIsle"), CommandLine.Given.Contains("-river-to-follow") || CommandLine.Given.Contains(AllNew.Flag));
        foreach (string what in asks.Split(','))
        {
            if (what == "castle")
            {
                Castle(rounds);
                continue;
            }
            var plan = Plan(what);
            if (args[1] == "swaps")
            {
                Swaps(what, plan, args[3]);
                continue;
            }
            if (args[1] == "swaps")
            {
                Swaps(what, plan, args[3]);
                continue;
            }
            if (later)
            {
                Later(what, plan);
                continue;
            }
            if (first)
            {
                same &= TheSame(what, plan);
                continue;
            }
            RaisedIsland Raised(Dictionary<string, List<double>> into)
            {
                var island = new RaisedIsland(plan, 1);
                foreach (var step in RaisingStep.ByMake)
                {
                    double took = Seconds(() => step.Make(island));
                    string name = step.GetType().Name;
                    if (!into.ContainsKey(name)) into[name] = new List<double>();
                    into[name].Add(took);
                }
                island.Kept.LetGo();
                return island;
            }
            for (int k = 0; k < 3; k++) Raised(new Dictionary<string, List<double>>());
            PlainSum();
            var steps = new Dictionary<string, List<double>>();
            var plain = new List<double>();
            var whole = new List<double>();
            for (int k = 0; k < rounds; k++)
            {
                plain.Add(Seconds(PlainSum));
                whole.Add(Seconds(() => Raised(steps)));
            }
            double sum = Middle(plain);
            Console.WriteLine(string.Format(inv, "{0}: {1:0.0} plain sums, {2:0.00} s of one core (a plain sum {3:0.000} s)", what, Middle(whole) / sum, Middle(whole), sum));
            foreach (var step in steps.OrderByDescending(s => Middle(s.Value)).Where(s => Middle(s.Value) >= 0.02)) Console.WriteLine(string.Format(inv, "  {0,-22} {1,6:0.00} sums {2,6:0.00} s", step.Key, Middle(step.Value) / sum, Middle(step.Value)));
        }
        return same ? 0 : 1;
    }
}

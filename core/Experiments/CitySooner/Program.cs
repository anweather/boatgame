// What a great city's island and the city on it cost to make, step by step, in the play build's own switches and with no Unity (brief 722): `citysooner steps <world>/<kind> [rounds]` says for each step the clock, the work of all cores and the memory asked for, from nothing, no file read or written; `citysooner print <world>/<kind>` says a sum over all that is made, to the last bit, so that a step made faster can be held to what it gave before; `citysooner city <world>/<kind> [rounds]` the city's own sums alone; `citysooner look <world>/<kind>` the second look alone, with a sum over what it leaves; `citysooner memory <world>/<kind>` the most memory held meanwhile, asked every two seconds; `citysooner keep <world>/<kind> <file>` keeps the corners of its rock by 2 m and `citysooner apart <file> <file>` says how far two such lie apart; `citysooner beside <world>/<kind> [asked]` lays the city while the second look goes on, as in play, its work first or (asked) in the order asked, as it was. docs/work/reviews/cliff-city-sooner/README.md.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using UnityEngine;

public static class Program
{
    static readonly Stopwatch clock = Stopwatch.StartNew();

    static double Now => clock.Elapsed.TotalSeconds;

    static double Worked => Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;

    sealed class Table
    {
        readonly List<string> order = new();
        readonly Dictionary<string, List<(double clock, double work, double mb)>> rows = new();

        public T Of<T>(string name, Func<T> work)
        {
            long bytes = GC.GetTotalAllocatedBytes(true);
            double worked = Worked, from = Now;
            var made = work();
            double took = Now - from;
            Add(name, took, Worked - worked, (GC.GetTotalAllocatedBytes(true) - bytes) / 1048576.0);
            return made;
        }

        public void Of(string name, Action work) => Of(name, () =>
        {
            work();
            return 0;
        });

        public void Add(string name, double took, double work, double mb)
        {
            if (!rows.TryGetValue(name, out var of))
            {
                rows[name] = of = new();
                order.Add(name);
            }
            of.Add((took, work, mb));
        }

        static double Middle(IEnumerable<double> of)
        {
            var all = of.OrderBy(v => v).ToArray();
            return all[all.Length / 2];
        }

        public void Said()
        {
            Console.WriteLine($"{"",-44}{"clock s",9}{"work s",9}{"MB",9}   each round's clock");
            foreach (string name in order)
            {
                var of = rows[name];
                if (of.Max(r => r.clock) < 0.03) continue;
                string Number(double v, string form) => double.IsNaN(v) ? "" : v.ToString(form);
                Console.WriteLine($"{name,-44}{Middle(of.Select(r => r.clock)),9:0.00}{Number(Middle(of.Select(r => r.work)), "0.0"),9}{Number(Middle(of.Select(r => r.mb)), "0"),9}   {string.Join(" ", of.Select(r => r.clock.ToString("0.00")))}");
            }
        }
    }

    static (IslandPlan plan, MadeIslands source, PlacedIsland placed, int world) Whole(string place, Table table)
    {
        var w = place.Split('/');
        int world = int.Parse(w[0]);
        IslandWorld.Use(PlayedStart.Tell(new IslandWorld()));
        MadeIslands.Clock = () => Now;
        var source = MadeIslands.Use(IslandWorld.Current);
        var placed = source.PlacedIn(world).First(p => source.CityAt(world, p.centre, out string theme) != null && theme == w[1]);
        source.Only = placed.key;
        var into = new List<IslandPlan>();
        table.Of("the plan of island and city", () => source.In(world, placed.i, placed.j, into));
        foreach (var (stage, seconds) in source.StagesOf(world, placed.key)) table.Add("  " + stage, seconds, double.NaN, double.NaN);
        return (into[0], source, placed, world);
    }

    static CitySums Sums(IslandPlan plan, MadeIslands source, PlacedIsland placed, int world)
    {
        var city = source.SitesOf(world, placed.key).city;
        var shape = ((MadeGround)plan.made).shape;
        float line = (city.reach > float.NegativeInfinity ? city.reach : 0f) + CityShore.Margin - 0.3f;
        return new CitySums(city, p => Mathf.Max(plan.Height(p + plan.centre), shape.banks.Masonry(p)), line, 0f, new HashSet<CityPaving.Surface>()) { shape = shape, clock = () => Now };
    }

    static void Shapes(CitySums sums)
    {
        LowWork.For(0, sums.houses.tiles.Count, i =>
        {
            sums.houses.tiles[i].makeSeen();
            sums.houses.tiles[i].makeNear();
        });
        sums.houses.shapedLater?.Invoke();
    }

    static void City(IslandPlan plan, MadeIslands source, PlacedIsland placed, int world, Table table)
    {
        var sums = Sums(plan, source, placed, world);
        table.Of("the city's sums", sums.Sum);
        foreach (var (part, ms) in sums.took) table.Add("  " + part, ms / 1000.0, double.NaN, double.NaN);
        table.Of("the city's houses shaped", () => Shapes(sums));
    }

    static void Steps(string place, int rounds)
    {
        var table = new Table();
        for (int k = 0; k < rounds; k++)
        {
            GC.Collect();
            var (plan, source, placed, world) = Whole(place, table);
            var island = new RaisedIsland(plan, world);
            double from = Now, worked = Worked;
            long bytes = GC.GetTotalAllocatedBytes(true);
            foreach (var step in RaisingStep.ByMake) table.Of("  " + step.GetType().Name, () => step.Make(island));
            table.Add("all steps of raising", Now - from, Worked - worked, (GC.GetTotalAllocatedBytes(true) - bytes) / 1048576.0);
            City(plan, source, placed, world, table);
            var rock = island.Of<BrokenCliffsStep.Made>().rock;
            if (rock == null) continue;
            table.Of("after it stands: the second look", () => (rock as ILooksAgain)?.LookAgain());
            var keys = rock.Chunks.At(CliffKey.Feet);
            table.Of("after it stands: the rock by 2 m", () => LowWork.For(0, keys.Count, i => BrokenCliffsStep.Work(plan, rock, keys[i])));
        }
        table.Said();
    }

    static void Beside(string place, bool first)
    {
        const double Frame = 1.0 / 60.0;
        var (plan, source, placed, world) = Whole(place, new Table());
        var island = new RaisedIsland(plan, world);
        RaisingStep.MakeAll(island, () => 0.0);
        var later = island.Of<BrokenCliffsStep.Made>().later;
        Func<Action, System.Threading.Tasks.Task> lane = first ? LowWork.First : LowWork.Run;
        double from = Now;
        double rock = double.NaN;
        later?.Begin().ContinueWith(_ => rock = Now - from);
        var sums = Sums(plan, source, placed, world);
        lane(sums.Sum).Wait();
        double summed = Now - from, seen = double.NaN;
        var (qf, qt) = CityPaving.QuayLine(sums.plan);
        var sea = sums.plan.seaward.normalized;
        Vector3 eye = new(qt.x + sea.x * 300f, 6f, qt.y + sea.y * 300f), forward = new(-sea.x, 0f, -sea.y);
        var round = new LayingRound(() => Now, w => lane(w));
        foreach (var p in sums.pieces.all)
        {
            p.lay = () => true;
            round.Add(p);
        }
        while (round.Left)
        {
            double began = Now;
            round.Step(eye, forward, LayingPace.SparedMs / 1000.0);
            if (double.IsNaN(seen) && round.SeenWhole) seen = Now - from;
            System.Threading.Thread.Sleep((int)(1000.0 * Math.Max(0.0, Frame - (Now - began))));
        }
        double laid = Now - from;
        later?.Begin().Wait();
        Console.WriteLine($"{place}, the city's work {(first ? "first" : "in the order asked")}, from the moment its island stands: its sums done after {summed:0.0} s, seen whole {seen:0.0} s, all laid {laid:0.0} s; the second look and the rock by 2 m done {rock:0.0} s");
    }

    static double Held(Action work)
    {
        const int Every = 2000;
        double most = 0.0;
        var doing = System.Threading.Tasks.Task.Run(work);
        do most = Math.Max(most, GC.GetTotalMemory(true) / 1048576.0);
        while (!doing.Wait(Every));
        return most;
    }

    static void Memory(string place)
    {
        var (plan, _, _, world) = Whole(place, new Table());
        var island = new RaisedIsland(plan, world);
        double before = GC.GetTotalMemory(true) / 1048576.0, making = Held(() => RaisingStep.MakeAll(island, () => 0.0)), made = GC.GetTotalMemory(true) / 1048576.0;
        double looking = Held(() => (island.Of<BrokenCliffsStep.Made>().rock as ILooksAgain)?.LookAgain()), looked = GC.GetTotalMemory(true) / 1048576.0;
        Console.WriteLine($"{place}, MB held: {before:0} with its plan, at most {making:0} while it is made, {made:0} made, at most {looking:0} while the second look goes on, {looked:0} after it");
    }

    static void Look(string place)
    {
        var table = new Table();
        var (plan, _, _, world) = Whole(place, new Table());
        var island = new RaisedIsland(plan, world);
        table.Of("all steps of raising, side by side", () => RaisingStep.MakeAll(island, () => 0.0));
        var rock = (IslandCliffs)island.Of<BrokenCliffsStep.Made>().rock;
        table.Of("the second look", rock.LookAgain);
        table.Said();
        Console.WriteLine($"{place}\tthe worn rock after the second look\t{SumOf(rock.cliffs.Worked())}\t{rock.cliffs.SkinsMade} near skins made of {rock.cliffs.SkinsAsked} asked");
    }

    static void Keep(string place, string file)
    {
        var (plan, _, _, world) = Whole(place, new Table());
        var island = new RaisedIsland(plan, world);
        RaisingStep.MakeAll(island, () => 0.0);
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        (rock as ILooksAgain)?.LookAgain();
        var keys = rock.Chunks.At(CliffKey.Feet);
        var made = new CliffPiece[keys.Count];
        LowWork.For(0, keys.Count, i => made[i] = rock.Piece(keys[i], out _));
        using var w = new System.IO.BinaryWriter(System.IO.File.Create(file));
        for (int k = 0; k < made.Length; k++)
            foreach (var part in new[] { made[k].rock, made[k].ground })
            {
                foreach (int v in new[] { keys[k].x, keys[k].y, keys[k].z, part.corners.Length }) w.Write(v);
                foreach (var c in part.corners) foreach (float v in new[] { c.at.x, c.at.y, c.at.z }) w.Write(v);
            }
    }

    static List<(Vector3 key, Vector3[] at)> Kept(string file)
    {
        var all = new List<(Vector3, Vector3[])>();
        using var r = new System.IO.BinaryReader(System.IO.File.OpenRead(file));
        while (r.BaseStream.Position < r.BaseStream.Length)
        {
            var key = new Vector3(r.ReadInt32(), r.ReadInt32(), r.ReadInt32());
            var at = new Vector3[r.ReadInt32()];
            for (int k = 0; k < at.Length; k++) at[k] = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            all.Add((key, at));
        }
        return all;
    }

    static void Apart(string before, string now)
    {
        List<(Vector3 key, Vector3[] at)> a = Kept(before), b = Kept(now);
        Console.WriteLine($"{a.Count} and {b.Count} parts");
        static (float far, Vector3 at) Farthest(Vector3[] from, Vector3[] to) => from.Select(p => (to.Length == 0 ? 99f : Mathf.Sqrt(to.Min(q => (q - p).sqrMagnitude)), p)).OrderByDescending(f => f.Item1).FirstOrDefault();
        for (int k = 0; k < Math.Min(a.Count, b.Count); k++)
        {
            if (a[k].at.SequenceEqual(b[k].at)) continue;
            Console.WriteLine($"block {a[k].key}, part {k % 2}: {a[k].at.Length} and {b[k].at.Length} corners; a corner of before lies at most {Farthest(a[k].at, b[k].at)} from one of now, a corner of now {Farthest(b[k].at, a[k].at)} from one of before");
        }
    }

    static void CityAlone(string place, int rounds)
    {
        var table = new Table();
        var (plan, source, placed, world) = Whole(place, new Table());
        RaisingStep.MakeAll(new RaisedIsland(plan, world), () => 0.0);
        for (int k = 0; k < rounds; k++) City(plan, source, placed, world, table);
        table.Said();
    }

    static string SumOf(object of)
    {
        var one = new PrintSum();
        one.Part("one", of);
        return one.Said;
    }

    static string Pieces(IEnumerable<BrokenCliffsStep.Handed> of) => SumOf(string.Concat(of.SelectMany(k => new object[] { k.key, k.rock.corners, k.rock.tris, k.core.corners, k.core.tris, k.turf, k.madeTurf, k.turfTris, k.lo, k.hi, k.solid?.at, k.solid?.tris }).Select(SumOf)));

    static void Print(string place)
    {
        var (plan, source, placed, world) = Whole(place, new Table());
        var island = new RaisedIsland(plan, world);
        void Say(string name, object of) => Console.WriteLine($"{place}\t{name}\t{(of as string ?? SumOf(of))}");
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        var rock = island.Of<BrokenCliffsStep.Made>();
        Say("heights", island.heights);
        Say("the fine ground", new object[] { island.fine?.verts, island.fine?.Drawn, island.fine?.tris, island.fine?.normals });
        Say("the worn rock", (rock.rock as IslandCliffs)?.cliffs.Worked());
        Say("the rock by 4 m", Pieces(rock.kept ?? Array.Empty<BrokenCliffsStep.Handed>()));
        var sums = Sums(plan, source, placed, world);
        sums.Sum();
        Shapes(sums);
        foreach (var f in typeof(CitySums).GetFields(BindingFlags.Public | BindingFlags.Instance))
            if (f.Name is not ("clock" or "took" or "cobblesAlongside" or "shape" or "pieces" or "plan")) Say("the city: " + f.Name, f.GetValue(sums));
        if (rock.rock != null)
        {
            (rock.rock as ILooksAgain)?.LookAgain();
            Say("the worn rock after the second look", (rock.rock as IslandCliffs)?.cliffs.Worked());
            var keys = rock.rock.Chunks.At(CliffKey.Feet);
            var made = new BrokenCliffsStep.Handed[keys.Count];
            LowWork.For(0, keys.Count, i => made[i] = BrokenCliffsStep.Work(plan, rock.rock, keys[i]));
            Say("the rock by 2 m", Pieces(made));
            var near = rock.rock.Chunks.At(CliffKey.Near).Where((_, i) => i % 9 == 0).ToArray();
            var fine = new BrokenCliffsStep.Handed[near.Length];
            LowWork.For(0, near.Length, i => fine[i] = BrokenCliffsStep.Work(plan, rock.rock, near[i]));
            Say("the rock by 1 m, a ninth of it", Pieces(fine));
        }
        MadeWhole.Fill(island);
        rock.read = false;
        (rock.kept, rock.cores, rock.later) = (null, null, null);
        Say("plan", plan);
        var state = (IDictionary)typeof(RaisedIsland).GetField("state", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(island);
        foreach (Type type in state.Keys.Cast<Type>().OrderBy(t => t.FullName, StringComparer.Ordinal)) Say(type.FullName, state[type]);
    }

    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        int rounds = args.Length > 2 && int.TryParse(args[2], out int asked) ? asked : 3;
        if (args[0] == "steps") Steps(args[1], rounds);
        if (args[0] == "city") CityAlone(args[1], rounds);
        if (args[0] == "beside") Beside(args[1], args.Length < 3 || args[2] != "asked");
        if (args[0] == "look") Look(args[1]);
        if (args[0] == "memory") Memory(args[1]);
        if (args[0] == "keep") Keep(args[1], args[2]);
        if (args[0] == "apart") Apart(args[1], args[2]);
        if (args[0] == "print") Print(args[1]);
        Console.Error.WriteLine($"{Now:0} s, at most {Process.GetCurrentProcess().PeakWorkingSet64 / 1048576} MB");
    }
}

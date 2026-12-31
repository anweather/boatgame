// What the fine pieces of the islands' rock cost to make (636): today's rock and the same without columns, in turn, the chunks round each island's greatest wall, as one that comes to it asks for them, at 1 m and at half a metre on one thread, the least of two; beside each the triangles and a print of every corner, so a change that should only be quicker can be held to the bit. dotnet run --project core/Experiments/RockCosts -c Release -- <world:key> ...
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

public static class Program
{
    static readonly string[] Kinds = { "1:537460720", "5:535756800", "1:537460768", "1:538378352", "4:534577232" };
    static readonly int Times = int.TryParse(Environment.GetEnvironmentVariable("ROCK_TURNS"), out int turns) ? turns : 2;
    static readonly int[] Some = { 0, 0, 8, 10 };

    sealed class Rock
    {
        public string name;
        public BrokenCliffs of;
        public CliffOpen open;
        public List<CliffKey>[] keys = new List<CliffKey>[CliffKey.Levels];
        public double[] least = { 1e9, 1e9, 1e9, 1e9 };
        public ulong[] print = new ulong[CliffKey.Levels];
        public int[] triangles = new int[CliffKey.Levels];
    }

    public static void Main(string[] args)
    {
        string root = Environment.CurrentDirectory, walls = Path.Combine(root, "unity/Assets/StreamingAssets/Cliffs");
        var which = args.Length > 0 ? args : Kinds;
        double began = Spent();
        var isles = which.AsParallel().AsOrdered().Select(w => new BrokenCliffsIsle(w)).ToArray();
        Console.WriteLine($"islands laid, {Spent() - began:0.0} s");
        var rocks = isles.Select(i => new[] { i.Page, i.Page.WithoutColumns }.Select(page => Made(i, walls, page)).ToArray()).ToArray();
        Console.WriteLine($"rock planned, {Spent() - began:0.0} s");
        for (int turn = 0; turn < Times; turn++)
            foreach (var pair in rocks)
                foreach (var rock in turn % 2 == 0 ? pair : pair.Reverse())
                    foreach (int level in new[] { CliffKey.Near, CliffKey.Finest })
                        if (rock == pair[0]) TimeWas(rock, level);
                        else TimeNow(rock, level);
        foreach (var (was, now) in rocks.Select(p => (p[0], p[1])))
        {
            Console.WriteLine(now.name);
            foreach (int level in new[] { CliffKey.Near, CliffKey.Finest })
                Console.WriteLine($"  {CliffKey.CellOf(level)} m: {was.least[level]:0} to {now.least[level]:0} ms, {100 * (now.least[level] / was.least[level] - 1):+0;-0}%; triangles {was.triangles[level]} to {now.triangles[level]}; prints {was.print[level]:x16} {now.print[level]:x16}");
        }
        Console.WriteLine($"{Spent() - began:0.0} s of work in all");
    }

    static double Spent() => System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;

    static Rock Made(BrokenCliffsIsle isle, string walls, LayerPage page)
    {
        var rock = new Rock { name = $"{isle.name} {isle.Page.name} / {page.name}" };
        rock.of = new BrokenCliffs(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(walls, isle.Rock), isle.kept, WorldSites.WeatherFrom(isle.seed), page, isle.biome.wetness > CliffsKept.WetFrom);
        rock.open = new CliffOpen(rock.of);
        foreach (int level in new[] { CliffKey.Near, CliffKey.Finest })
        {
            var all = BrokenSkin.Chunks(rock.of, CliffKey.CellOf(level));
            var middle = Wall(rock.of) * (1f / BrokenSkin.Size(CliffKey.CellOf(level)));
            rock.keys[level] = all.OrderBy(c => (c.x - middle.x) * (c.x - middle.x) + (c.y - middle.y) * (c.y - middle.y) + (c.z - middle.z) * (c.z - middle.z)).Take(Some[level]).Select(c => new CliffKey(level, c.x, c.y, c.z)).ToList();
        }
        return rock;
    }

    static UnityEngine.Vector3 Wall(BrokenCliffs of)
    {
        float most = 0f;
        var at = UnityEngine.Vector3.zero;
        const int round = 5;
        for (int j = round; j < of.n - round; j++)
            for (int i = round; i < of.n - round; i++)
            {
                float rise = Math.Abs(of.heights[j * of.n + i + round] - of.heights[j * of.n + i - round]) + Math.Abs(of.heights[(j + round) * of.n + i] - of.heights[(j - round) * of.n + i]);
                if (rise <= most) continue;
                (most, at) = (rise, new UnityEngine.Vector3(i * of.step - of.half, of.heights[j * of.n + i], j * of.step - of.half));
            }
        return at;
    }

    static readonly MethodInfo forgets = typeof(BrokenCliffs).GetMethod("LetNearGo", BindingFlags.NonPublic | BindingFlags.Instance);

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void TimeWas(Rock rock, int level) => Time(rock, level);

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void TimeNow(Rock rock, int level) => Time(rock, level);

    static void Time(Rock rock, int level)
    {
        forgets.Invoke(rock.of, null);
        ulong print = 14695981039346656037;
        int triangles = 0;
        double began = Spent();
        foreach (var key in rock.keys[level])
        {
            var (at, tris, faces) = CliffPiece.Skin(rock.of, key, out int raw);
            CliffPiece.Made(rock.of, rock.open, key, (at, tris, faces), raw);
            triangles += tris.Length / 3;
            foreach (var p in at)
                foreach (float v in new[] { p.x, p.y, p.z }) print = (print ^ (uint)BitConverter.SingleToInt32Bits(v)) * 1099511628211;
        }
        (rock.least[level], rock.print[level], rock.triangles[level]) = (Math.Min(rock.least[level], 1000.0 * (Spent() - began)), print, triangles);
    }

}

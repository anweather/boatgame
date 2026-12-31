// The heaps under the broken cliffs looked at without drawing them (692): `e692 <world>/<place> <what> + <what> ...`: `map <x> <z> <half> <file.ppm>` paints what each square of ground is from above (green the ground, brown the heap, grey the rock, white a great block, yellow a middling one, red what a way keeps clear), `count <x> <z> <half>` says triangles by fineness and how long they take, before and with -real-heaps, `at <x>:<z> ...` what stands at a place, `feet <how many> <metres>` the bench's eyes so far before the widest heaps.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

public static class Program
{
    static FieldInfo Given => typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static);

    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var w = args[0].Split('/');
        int world = int.Parse(w[0]);
        foreach (string asked in string.Join(" ", args.Skip(1)).Split('+'))
        {
            var a = asked.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            float N(int k) => float.Parse(a[k]);
            if (a[0] == "map") Map(Rock(world, w[1], true), N(1), N(2), N(3), a[4]);
            if (a[0] == "feet") Feet(Rock(world, w[1], true), int.Parse(a[1]), N(2));
            if (a[0] == "at") foreach (string one in a.Skip(1)) At(Rock(world, w[1], true), one);
            if (a[0] == "count")
                foreach (bool heaps in new[] { false, true }) Count(Rock(world, w[1], heaps), heaps, N(1), N(2), N(3));
        }
    }

    static void Feet(BrokenCliffs of, int many, float back)
    {
        var found = new List<(float score, Vector2 at, Vector2 eye, float up)>();
        for (float z = -of.half + 20f; z < of.half - 20f; z += 6f)
            for (float x = -of.half + 20f; x < of.half - 20f; x += 6f)
            {
                if (!of.InHole(x, z) || of.Heap(x, z) < 0.5f || !HeapBlocks.Lies(of, x, z, out float y, out bool fan) || !fan) continue;
                var down = Vector2.zero;
                float tall = 0f;
                for (int k = 0; k < 16; k++)
                {
                    var way = new Vector2(Mathf.Cos(k * Mathf.PI / 8f), Mathf.Sin(k * Mathf.PI / 8f));
                    float rises = of.Drawn(x + 14f * way.x, z + 14f * way.y) - y;
                    down -= way * rises;
                    tall = Mathf.Max(tall, rises);
                }
                if (down.magnitude < 1e-3f) continue;
                var eye = new Vector2(x, z) + down.normalized * back;
                float low = of.TopAt(eye.x, eye.y), score = 0f;
                if (low < 0.5f || low > y + 2f) continue;
                for (int k = 0; k < 49; k++) score += of.InHole(x + 2f * (k % 7 - 3), z + 2f * (k / 7 - 3)) && HeapBlocks.Lies(of, x + 2f * (k % 7 - 3), z + 2f * (k / 7 - 3), out _, out bool f) && f ? 1f : 0f;
                found.Add((score + Mathf.Min(tall, 25f), new Vector2(x, z), eye, y));
            }
        var kept = new List<Vector2>();
        foreach (var f in found.OrderByDescending(f => f.score))
        {
            if (kept.Any(k => (k - f.at).magnitude < 30f)) continue;
            kept.Add(f.at);
            Console.WriteLine($"{f.eye.x:0.0}:{f.eye.y:0.0}:1.65>{f.at.x:0.0}:{f.at.y:0.0}:2.5  score {f.score:0}, {f.up:0.0} m up");
            if (kept.Count == many) break;
        }
    }

    static readonly Dictionary<bool, BrokenCliffs> made = new();

    static BrokenCliffs Rock(int world, string place, bool heaps)
    {
        if (made.TryGetValue(heaps, out var known)) return known;
        var given = (string[])Given.GetValue(null) ?? Array.Empty<string>();
        Given.SetValue(null, given.Where(a => a != HeapsSwitch.Asked).Concat(heaps ? new[] { HeapsSwitch.Asked } : Array.Empty<string>()).ToArray());
        double from = GameClock.WorkerSeconds;
        var rock = HeldIsland.Raised(HeldAsked.Plan(world, place), world).Of<BrokenCliffsStep.Made>().rock;
        if (rock is JoinedRock joined) rock = joined.cliffs;
        Console.WriteLine($"{place}{(heaps ? " with real heaps" : "")}: made in {GameClock.WorkerSeconds - from:0.0} s");
        return made[heaps] = ((IslandCliffs)rock).cliffs;
    }

    static void At(BrokenCliffs of, string where)
    {
        var v = where.Split(':').Select(float.Parse).ToArray();
        float x = v[0], z = v[1], top = of.TopAt(x, z);
        var side = of.At(new Vector3(x, top - 0.1f, z), new BrokenCliffs.Seen(), out _);
        Console.WriteLine($"{where}: drawn {of.Drawn(x, z):0.0}, heap {of.Heap(x, z):0.0}, top {top:0.0} {side}, hole {of.InHole(x, z)}, wall {of.Wall(x, z)}, kept {of.Spare(x, z).Holds(top):0.00}");
    }

    static void Map(BrokenCliffs of, float cx, float cz, float half, string file)
    {
        const int Size = 640;
        var dots = new byte[Size * Size * 3];
        var great = CliffStones.Near(of, cx - half, cz - half, cx + half, cz + half);
        var some = HeapBlocks.Near(of, cx - half, cz - half, cx + half, cz + half, great);
        System.Threading.Tasks.Parallel.For(0, Size, j =>
        {
            var seen = new BrokenCliffs.Seen();
            for (int i = 0; i < Size; i++)
            {
                float x = cx + (2f * i / Size - 1f) * half, z = cz - (2f * j / Size - 1f) * half, top = of.Top(x, z, seen), east = of.Top(x + 0.5f, z, seen);
                var side = of.At(new Vector3(x, top - 0.1f, z), seen, out _);
                var c = side == RockSide.Heap ? new Vector3(170f, 110f, 50f) : side == RockSide.Wall ? new Vector3(130f, 130f, 140f) : new Vector3(70f, 130f, 60f);
                if (!of.InHole(x, z)) c = new Vector3(40f, 80f, 40f);
                c *= Mathf.Clamp(1f - 0.25f * (east - top), 0.35f, 1.4f);
                if (of.Spare(x, z).Holds(top) > 0f) c = Vector3.Lerp(c, new Vector3(220f, 40f, 40f), 0.4f);
                foreach (var s in some) if ((s.at.x - x) * (s.at.x - x) + (s.at.z - z) * (s.at.z - z) < 0.5f * s.size * s.size) c = new Vector3(240f, 220f, 60f);
                foreach (var s in great) if ((s.at.x - x) * (s.at.x - x) + (s.at.z - z) * (s.at.z - z) < 0.5f * s.size * s.size) c = new Vector3(255f, 255f, 255f);
                for (int k = 0; k < 3; k++) dots[3 * (j * Size + i) + k] = (byte)Mathf.Clamp(k == 0 ? c.x : k == 1 ? c.y : c.z, 0f, 255f);
            }
        });
        using var w = File.Create(file);
        w.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {Size} {Size} 255\n"));
        w.Write(dots);
        Console.WriteLine($"{great.Count} great blocks, {some.Count} middling");
    }

    static void Count(BrokenCliffs of, bool heaps, float cx, float cz, float half)
    {
        var open = new CliffOpen(of);
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            float size = BrokenSkin.Size(CliffKey.CellOf(level));
            var some = BrokenSkin.Chunks(of, CliffKey.CellOf(level)).Where(c => Mathf.Abs((c.x + 0.5f) * size - cx) < half + 0.5f * size && Mathf.Abs((c.z + 0.5f) * size - cz) < half + 0.5f * size).ToList();
            double from = GameClock.WorkerSeconds;
            long all = 0, stones = 0, blocks = 0;
            foreach (var (x, y, z) in some)
            {
                var key = new CliffKey(level, x, y, z);
                var skin = CliffPiece.Skin(of, key, out int raw);
                var laid = CliffPiece.StonesDrawn(of, key, skin.at, skin.tris);
                all += CliffPiece.Made(of, open, key, skin, raw).Triangles;
                stones += laid.Sum(s => CliffSolid.Shape(s.shape).tris.Length / 3);
                blocks += laid.Count;
            }
            Console.WriteLine($"{(heaps ? "now   " : "before")} {CliffKey.CellOf(level):0.0} m: {some.Count} pieces, {all} triangles, {stones} of them in {blocks} stones, {GameClock.WorkerSeconds - from:0.0} s");
        }
    }
}

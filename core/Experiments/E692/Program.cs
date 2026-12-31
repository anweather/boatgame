// The heaps under the broken cliffs looked at without drawing them (692): `e692 <world>/<place> <what> + <what> ...`: `map <x> <z> <half> <file.ppm>` paints what each square of ground is from above (green the ground, brown the heap, grey the rock, white a great block, yellow a middling one, red what a way keeps clear), `count <x> <z> <half>` says triangles by fineness, before and with -real-heaps, `at <x>:<z> ...` what stands at a place, `ray <eye> <looks at> <field of view> <across>:<down> ...` which triangle a dot of the bench's picture is, `feet <how many> <metres>` the bench's eyes so far before the widest heaps, `opened` how many squares of ground the rock takes that it did not before, `sea <how many> <metres>` the same off the shore.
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
            if (a[0] == "opened") Opened(Rock(world, w[1], false), Rock(world, w[1], true));
            if (a[0] == "feet") Feet(Rock(world, w[1], true), int.Parse(a[1]), N(2));
            if (a[0] == "sea") Sea(Rock(world, w[1], true), int.Parse(a[1]), N(2));
            if (a[0] == "at") foreach (string one in a.Skip(1)) foreach (bool heaps in new[] { false, true }) At(Rock(world, w[1], heaps), one);
            if (a[0] == "ray") foreach (string dot in a.Skip(4)) Ray(Rock(world, w[1], true), a[1], a[2], N(3), dot);
            if (a[0] == "count")
                foreach (bool heaps in new[] { false, true }) Count(Rock(world, w[1], heaps), heaps, N(1), N(2), N(3));
        }
    }

    static void Sea(BrokenCliffs of, int many, float back)
    {
        var found = new List<(float score, Vector2 at, Vector2 eye)>();
        for (float z = -of.half + 40f; z < of.half - 40f; z += 6f)
            for (float x = -of.half + 40f; x < of.half - 40f; x += 6f)
            {
                if (!of.InHole(x, z) || HeapBlocks.Floor(of, x, z) is < -0.5f or > 1.8f || !HeapBlocks.Lies(of, x, z, out _, out _)) continue;
                for (int k = 0; k < 16; k++)
                {
                    var way = new Vector2(Mathf.Cos(k * Mathf.PI / 8f), Mathf.Sin(k * Mathf.PI / 8f));
                    var eye = new Vector2(x, z) + way * back;
                    if (of.TopAt(eye.x, eye.y) > -0.4f || of.TopAt(x + 0.5f * back * way.x, z + 0.5f * back * way.y) > 1f) continue;
                    float score = CliffStones.Near(of, x - 9f, z - 9f, x + 9f, z + 9f).Count(s => s.at.y > -1f) * 3f + Mathf.Clamp(of.Drawn(x - 16f * way.x, z - 16f * way.y), 0f, 30f);
                    found.Add((score, new Vector2(x, z), eye));
                }
            }
        var kept = new List<Vector2>();
        foreach (var f in found.OrderByDescending(f => f.score))
        {
            if (kept.Any(k => (k - f.at).magnitude < 60f)) continue;
            kept.Add(f.at);
            Console.WriteLine($"@{f.eye.x:0.0}:2.2:{f.eye.y:0.0}>{f.at.x:0.0}:2:{f.at.y:0.0}  score {f.score:0}");
            if (kept.Count == many) break;
        }
    }

    static Vector3 Three(string said) => said.Split(':').Select(float.Parse).ToArray() is var v ? new Vector3(v[0], v[1], v[2]) : default;

    static void Ray(BrokenCliffs of, string from, string to, float fov, string dot)
    {
        Vector3 eye = Three(from), ahead = (Three(to) - eye).normalized, right = Vector3.Cross(Vector3.up, ahead).normalized, up = Vector3.Cross(ahead, right);
        var d = dot.Split(':').Select(float.Parse).ToArray();
        float tall = Mathf.Tan(0.5f * fov * Mathf.PI / 180f);
        var way = (ahead + right * ((2f * d[0] - 1f) * tall * 16f / 9f) + up * ((1f - 2f * d[1]) * tall)).normalized;
        var open = new CliffOpen(of);
        foreach (int level in new[] { CliffKey.Near, CliffKey.Finest })
        {
            float size = BrokenSkin.Size(CliffKey.CellOf(level)), best = 60f;
            string said = "nothing";
            foreach (var (x, y, z) in BrokenSkin.Chunks(of, CliffKey.CellOf(level)))
            {
                var key = new CliffKey(level, x, y, z);
                var off = key.Middle - eye;
                float along = Vector3.Dot(off, way);
                if (along < -size || along > 60f || (off - way * along).magnitude > size) continue;
                var part = CliffPiece.Made(of, open, key).rock;
                for (int t = 0; t < part.tris.Length; t += 3)
                {
                    Vector3 a = part.corners[part.tris[t]].at, b = part.corners[part.tris[t + 1]].at, c = part.corners[part.tris[t + 2]].at, n = Vector3.Cross(b - a, c - a);
                    float facing = Vector3.Dot(n, way);
                    if (Mathf.Abs(facing) < 1e-9f) continue;
                    float far = Vector3.Dot(n, a - eye) / facing;
                    var p = eye + way * far;
                    if (far < 0.2f || far >= best || Vector3.Dot(Vector3.Cross(b - a, p - a), n) < 0f || Vector3.Dot(Vector3.Cross(c - b, p - b), n) < 0f || Vector3.Dot(Vector3.Cross(a - c, p - c), n) < 0f) continue;
                    best = far;
                    said = $"{of.At(p - n.normalized * (facing < 0f ? 0.15f : -0.15f), new BrokenCliffs.Seen(), out _)} (drawn {of.Drawn(p.x, p.z):0.0}, heap {of.Heap(p.x, p.z):0.0}, kept {of.Spare(p.x, p.z).Holds(p.y):0.00}, wall {of.Wall(p.x, p.z)}), {far:0.0} m off at {p.x:0.0}:{p.y:0.0}:{p.z:0.0}, {(t >= part.curtain ? "hung at an open edge" : "the skin")}, {(facing < 0f ? "front" : "back")}, looks {n.normalized.x:0.0}:{n.normalized.y:0.0}:{n.normalized.z:0.0}, {n.magnitude * 0.5f:0.00} m2, chunk {key}, {Mathf.Min(Mathf.Min((p - key.Lo).x, (p - key.Lo).z), Mathf.Min(size - (p - key.Lo).x, size - (p - key.Lo).z)):0.00} m from its side: {a} {b} {c}, lit as {part.Way(part.tris[t])} {part.Way(part.tris[t + 1])} {part.Way(part.tris[t + 2])}, open {part.corners[part.tris[t]].look.a} {part.corners[part.tris[t + 1]].look.a} {part.corners[part.tris[t + 2]].look.a}";
                }
            }
            Console.WriteLine($"{dot} at {CliffKey.CellOf(level)} m: {said}");
        }
    }

    static void Opened(BrokenCliffs was, BrokenCliffs now)
    {
        int q = now.n - 1, more = 0, fewer = 0, gentle = 0;
        for (int k = 0; k < now.hole.Length; k++)
        {
            if (now.hole[k] == was.hole[k]) continue;
            if (!now.hole[k]) fewer++;
            else more++;
            float x = (k % q + 0.5f) * now.step - now.half, z = (k / q + 0.5f) * now.step - now.half;
            if (now.hole[k] && !now.Wall(x, z)) gentle++;
        }
        Console.WriteLine($"{now.hole.Count(h => h)} squares of rock, {was.hole.Count(h => h)} before: {more} more, {gentle} of them gentle ground, {fewer} fewer");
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
        var rock = HeldIsland.Raised(HeldAsked.Plan(world, place), world).Of<BrokenCliffsStep.Made>().rock;
        if (rock is JoinedRock joined) rock = joined.cliffs;
        Console.WriteLine($"{place}{(heaps ? " with real heaps" : "")}");
        return made[heaps] = ((IslandCliffs)rock).cliffs;
    }

    static void At(BrokenCliffs of, string where)
    {
        var v = where.Split(':').Select(float.Parse).ToArray();
        float x = v[0], z = v[1], top = of.TopAt(x, z);
        var side = of.At(new Vector3(x, top - 0.1f, z), new BrokenCliffs.Seen(), out _);
        Console.WriteLine($"{where}: drawn {of.Drawn(x, z):0.0}, heap {of.Heap(x, z):0.0}, top {top:0.0} {side}, hole {of.InHole(x, z)}, wall {of.Wall(x, z)}, kept {of.Spare(x, z).Holds(top):0.00}");
        var great = CliffStones.Near(of, x - 5f, z - 5f, x + 5f, z + 5f);
        foreach (var s in great.Concat(HeapBlocks.Near(of, x - 3f, z - 3f, x + 3f, z + 3f, great))) Console.WriteLine($"  a block of {s.size:0.00} at {s.at.x:0.0}:{s.at.y:0.0}:{s.at.z:0.0}, shape {s.shape}, {new Vector2(s.at.x - x, s.at.z - z).magnitude:0.0} m off");
        for (int j = -4; j <= 4; j++) Console.WriteLine("  " + string.Join(" ", Enumerable.Range(-4, 9).Select(i => $"{of.TopAt(x + 0.5f * i, z - 0.5f * j),6:0.0}")));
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
            long shards = some.Take(80).Sum(c => CliffPiece.Skin(of, new CliffKey(level, c.x, c.y, c.z), out _) is var s ? (long)SkinShards.Count(s.at, s.tris, 1.4f * CliffKey.CellOf(level)) : 0L);
            Console.WriteLine($"{(heaps ? "now   " : "before")} {CliffKey.CellOf(level):0.0} m: {some.Count} pieces, {all} triangles, {stones} of them in {blocks} stones, {shards} shards in the first 80");
        }
    }
}

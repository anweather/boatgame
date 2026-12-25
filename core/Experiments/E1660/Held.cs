// What broken cliffs must not change, measured (#1660): the ground under each kept thing, the island's outline from far off, rock that hangs on nothing, and places by the foot a body could get into and not out of.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Held
{
    public static int Run(string walls, string which)
    {
        foreach (string one in which.Split(',')) Of(walls, one);
        return 0;
    }

    public static int Whose(string which, string from)
    {
        var isle = new BrokenCliffsIsle(which);
        foreach (var g in isle.kept.GroupBy(k => (k.whole, k.fades)).OrderByDescending(g => g.Count())) Console.WriteLine($"{g.Count()} rounds of {g.Key.whole:0.0}+{g.Key.fades:0.0}, from {g.Min(k => k.y):0} to {g.Max(k => k.y):0} m up");
        if (from != null)
        {
            var of = new BrokenCliffs(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(from, isle.Rock), isle.kept);
            var foot = CliffFaces.Tallest(isle, of).foot;
            foreach (var g in isle.kept.Where(k => Mathf.Abs(k.x - foot.x) < 30f && Mathf.Abs(k.z - foot.z) < 30f).GroupBy(k => (k.whole, k.fades))) Console.WriteLine($"by the foot: {g.Count()} rounds of {g.Key}, {g.Min(k => k.y):0.0} to {g.Max(k => k.y):0.0} m up");
            for (float z = -28f; z <= 28f; z += 4f) Console.WriteLine(string.Join(" ", Enumerable.Range(-7, 15).Select(i => $"{of.Drawn(foot.x + i * 4f, foot.z + z),6:0.0}/{of.Heap(foot.x + i * 4f, foot.z + z),-6:0.0}")));
        }
        if (isle.shape == null) return 0;
        foreach (var w in isle.shape.ways) Console.WriteLine($"way {w.kind} {w.Length:0} m, half {w.halfWidth}");
        foreach (var w in isle.sites.sites) Console.WriteLine($"site {w.type.name} round {w.type.radius} at {w.at} {w.height:0} mouths {w.mouths.Count}");
        return 0;
    }

    static void Of(string walls, string which)
    {
        var isle = new BrokenCliffsIsle(which);
        var of = new BrokenCliffs(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(walls, isle.Rock), isle.kept);
        var seen = new BrokenCliffs.Seen();
        int inHole = 0, off = 0;
        float worst = 0f;
        foreach (var k in isle.kept)
        {
            if (!of.InHole(k.x, k.z) || (k.fades < 1f && of.Fell(k.x, k.z))) continue;
            inHole++;
            float d = Mathf.Abs(of.Top(k.x, k.z, seen) - of.Drawn(k.x, k.z));
            worst = Mathf.Max(worst, d);
            if (d > 0.3f && off++ < 2)
            {
                var s = of.Spare(k.x, k.z);
                Console.WriteLine($"  moved: at {k.x:0.0} {k.y:0.0} {k.z:0.0} round {k.whole}+{k.fades}, drawn {of.Drawn(k.x, k.z):0.0}, heap {of.Heap(k.x, k.z):0.0}, top {of.Top(k.x, k.z, seen):0.0}, held {s.Holds(k.y)}");
            }
        }
        int n = isle.n;
        var tops = new float[n * n];
        Parallel.For(0, n, () => new BrokenCliffs.Seen(), (j, state, mine) =>
        {
            for (int i = 0; i < n; i++) tops[j * n + i] = of.Top(i * isle.step - isle.half, j * isle.step - isle.half, mine);
            return mine;
        }, _ => { });
        var drops = new List<float>();
        for (int b = 0; b < 12; b++)
        {
            float c = Mathf.Cos(b * Mathf.PI / 12f), s = Mathf.Sin(b * Mathf.PI / 12f);
            var was = new Dictionary<int, float>();
            var now = new Dictionary<int, float>();
            for (int k = 0; k < n * n; k++)
            {
                if (isle.heights[k] < 2f) continue;
                int bin = Mathf.FloorToInt(((k % n) * isle.step * c + (k / n) * isle.step * s) / (1.5f * isle.step));
                was[bin] = Mathf.Max(was.GetValueOrDefault(bin), isle.heights[k]);
                now[bin] = Mathf.Max(now.GetValueOrDefault(bin), tops[k]);
            }
            foreach (var p in was)
            {
                float least = float.MaxValue;
                for (int s1 = -12; s1 <= 12; s1++)
                {
                    float aside = Mathf.Abs(s1) * 1.5f * isle.step, down = Mathf.Max(0f, p.Value - now.GetValueOrDefault(p.Key + s1, -99f));
                    least = Mathf.Min(least, Mathf.Sqrt(aside * aside + down * down));
                }
                drops.Add(least);
            }
        }
        drops.Sort();
        Console.WriteLine($"{isle.name}: {inHole} kept places on broken ground, {off} moved over 0.3 m, the worst {worst:0.00} m; {of.TreesFell} trees of {isle.trees.Count + isle.palms.Count} went down with the rim; outline moved {drops.Average():0.00} m on average, {drops[drops.Count * 95 / 100]:0.0} m at 95%, {drops[^1]:0.0} m at most");
        var face = CliffFaces.Tallest(isle, of);
        Hanging(of, face.foot);
        Caught(of, face.foot);
    }

    static void Hanging(BrokenCliffs of, Vector3 middle)
    {
        const int Wide = 160, Tall = 110;
        var solid = new bool[Wide * Wide * Tall];
        Parallel.For(0, Wide, () => new BrokenCliffs.Seen(), (z, state, seen) =>
        {
            for (int x = 0; x < Wide; x++)
            {
                float px = middle.x + x - Wide / 2, pz = middle.z + z - Wide / 2, ground = of.Ground(px, pz), heap = of.Heap(px, pz);
                var spare = of.Spare(px, pz);
                for (int y = 0; y < Tall; y++) solid[(z * Wide + x) * Tall + y] = of.At(new Vector3(px, y - 6f, pz), ground, heap, spare, seen, out _) != RockSide.Air;
            }
            return seen;
        }, _ => { });
        var reached = new bool[solid.Length];
        var line = new Queue<int>();
        for (int k = 0; k < solid.Length; k++)
        {
            int c = k / Tall, x = c % Wide, z = c / Wide;
            if (solid[k] && (k % Tall == 0 || k % Tall == Tall - 1 || x == 0 || z == 0 || x == Wide - 1 || z == Wide - 1))
            {
                reached[k] = true;
                line.Enqueue(k);
            }
        }
        while (line.TryDequeue(out int k))
        {
            int c = k / Tall, x = c % Wide, z = c / Wide, y = k % Tall;
            void To(int a, int b, int h)
            {
                if (a < 0 || b < 0 || h < 0 || a >= Wide || b >= Wide || h >= Tall) return;
                int o = (b * Wide + a) * Tall + h;
                if (!solid[o] || reached[o]) return;
                reached[o] = true;
                line.Enqueue(o);
            }
            To(x + 1, z, y);
            To(x - 1, z, y);
            To(x, z + 1, y);
            To(x, z - 1, y);
            To(x, z, y + 1);
            To(x, z, y - 1);
        }
        int loose = 0, all = 0;
        for (int k = 0; k < solid.Length; k++)
        {
            if (solid[k]) all++;
            if (solid[k] && !reached[k]) loose++;
        }
        Console.WriteLine($"  hanging on nothing round the face: {loose} m3 of {all}");
    }

    static void Caught(BrokenCliffs of, Vector3 middle)
    {
        const float Cell = 0.25f, Step = 1f, Body = 0.3f;
        const int Wide = 400;
        float x0 = middle.x - Wide * Cell * 0.5f, z0 = middle.z - Wide * Cell * 0.5f;
        var up = new float[Wide * Wide];
        Parallel.For(0, Wide, () => new BrokenCliffs.Seen(), (j, state, seen) =>
        {
            for (int i = 0; i < Wide; i++) up[j * Wide + i] = Mathf.Max(0f, of.Top(x0 + i * Cell, z0 + j * Cell, seen));
            return seen;
        }, _ => { });
        int stones = 0;
        foreach (var s in CliffStones.Near(of, x0, z0, x0 + Wide * Cell, z0 + Wide * Cell))
        {
            stones++;
            var cuts = CliffStones.Cut[s.shape].cuts;
            int reach = Mathf.CeilToInt(s.size * 1.5f / Cell), ci = Mathf.RoundToInt((s.at.x - x0) / Cell), cj = Mathf.RoundToInt((s.at.z - z0) / Cell);
            for (int j = Mathf.Max(0, cj - reach); j <= Mathf.Min(Wide - 1, cj + reach); j++)
                for (int i = Mathf.Max(0, ci - reach); i <= Mathf.Min(Wide - 1, ci + reach); i++)
                {
                    float lo = -99f, hi = 99f;
                    var d = new Vector3(x0 + i * Cell - s.at.x, 0f, z0 + j * Cell - s.at.z);
                    foreach (var c in cuts)
                    {
                        var n = s.right * c.n.x + s.up * c.n.y + s.ahead * c.n.z;
                        float left = c.d * s.size - n.x * d.x - n.z * d.z;
                        if (Mathf.Abs(n.y) < 1e-4f)
                        {
                            if (left < 0f) hi = -100f;
                        }
                        else if (n.y > 0f) hi = Mathf.Min(hi, left / n.y);
                        else lo = Mathf.Max(lo, left / n.y);
                    }
                    if (hi > lo) up[j * Wide + i] = Mathf.Max(up[j * Wide + i], s.at.y + hi);
                }
        }
        int round = Mathf.CeilToInt(Body / Cell);
        var stand = new float[Wide * Wide];
        for (int j = 0; j < Wide; j++)
            for (int i = 0; i < Wide; i++)
            {
                float h = -99f;
                for (int b = -round; b <= round; b++)
                    for (int a = -round; a <= round; a++)
                        if ((a * a + b * b) * Cell * Cell <= Body * Body && i + a >= 0 && j + b >= 0 && i + a < Wide && j + b < Wide) h = Mathf.Max(h, up[(j + b) * Wide + i + a]);
                stand[j * Wide + i] = h;
            }
        var free = new bool[Wide * Wide];
        var line = new Queue<int>();
        for (int k = 0; k < free.Length; k++)
            if (stand[k] <= 0.3f && (k % Wide == 0 || k % Wide == Wide - 1 || k / Wide == 0 || k / Wide == Wide - 1))
            {
                free[k] = true;
                line.Enqueue(k);
            }
        while (line.TryDequeue(out int k))
            foreach (int d in new[] { 1, -1, Wide, -Wide })
            {
                int o = k + d;
                if (o < 0 || o >= free.Length || (Mathf.Abs(d) == 1 && o / Wide != k / Wide) || free[o] || stand[k] - stand[o] > Step) continue;
                free[o] = true;
                line.Enqueue(o);
            }
        int caught = 0, all = 0;
        for (int k = 0; k < free.Length; k++)
        {
            int i = k % Wide, j = k / Wide;
            if (stand[k] > middle.y + 9f || i < 8 || j < 8 || i > Wide - 9 || j > Wide - 9) continue;
            all++;
            if (!free[k]) caught++;
        }
        var said = new bool[free.Length];
        for (int from = 0; from < free.Length; from++)
        {
            int fi = from % Wide, fj = from / Wide;
            if (free[from] || said[from] || stand[from] > middle.y + 9f || fi < 8 || fj < 8 || fi > Wide - 9 || fj > Wide - 9) continue;
            var pit = new List<int> { from };
            said[from] = true;
            float rim = float.MaxValue, low = float.MaxValue, was = 0f;
            bool side = false;
            for (int at = 0; at < pit.Count; at++)
            {
                int k = pit[at];
                low = Mathf.Min(low, stand[k]);
                was += of.Drawn(x0 + k % Wide * Cell, z0 + k / Wide * Cell);
                foreach (int d in new[] { 1, -1, Wide, -Wide })
                {
                    int o = k + d;
                    if (o < 0 || o >= free.Length)
                    {
                        side = true;
                        continue;
                    }
                    if (free[o]) rim = Mathf.Min(rim, stand[o]);
                    else if (!said[o])
                    {
                        said[o] = true;
                        pit.Add(o);
                    }
                }
            }
            if (pit.Count > 8) Console.WriteLine($"    a pit of {pit.Count * Cell * Cell:0.0} m2 at {x0 + fi * Cell:0.0} {z0 + fj * Cell:0.0}, floor {low:0.0}, lowest way out {rim:0.0}, the ground today {was / pit.Count:0.0}{(side ? ", open at the box's side" : "")}");
        }
        Console.WriteLine($"  by the foot, {stones} big stones: {caught * Cell * Cell:0.0} m2 of {all * Cell * Cell:0} that a body can get into and not out of with a 1 m jump");
    }
}

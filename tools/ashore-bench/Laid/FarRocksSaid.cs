// The lone rocks an island wears from afar against those it ends with (657), as numbers: `ashorelaid.dll far-rocks <folder> <seed> <key>,<key> - --cliffs --layers -old-land` finds every tower, needle and stack of an island's broken rock that stands clear of the land round it, looks at each from eight sides, itself and its far shape, and says how far their outlines part in dots of the game's picture at 2.2 km, and how wide each is three quarters up. The island itself is what is drawn of it from there, its rock in cells of 4 m, and is kept in the folder, so that only the far shape is worked out again. With `list` for the keys, says which islands the world has.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class FarRocksSaid
{
    const float Every = 1f, Dot = 2200f * 8.02e-4f, Alone = 6f, Tallest = 9f, Beside = 5f;
    const int Round = 15, Sides = 8;
    static readonly int Rounds = System.Environment.GetEnvironmentVariable("ROUNDS") is { } v ? int.Parse(v) : 5;

    sealed class Land
    {
        public int m;
        public float half;
        public float[] tops;
        public byte[] rock;
    }

    sealed class Lone
    {
        public Vector2 at;
        public float round, high;
    }

    public static void List(int seed)
    {
        foreach (var p in MadeIslands.Use().PlacedIn(seed)) Console.WriteLine($"{p.key}\t{p.recipe.biome.id}\t{p.recipe.form}\tr{p.recipe.radius:0}\tpeak {p.recipe.peak:0}\tyears {p.recipe.Years:0}");
    }

    public static void Said(string folder, int seed, IEnumerable<int> keys, bool each)
    {
        IslandPlantsSwitch.On = CutLeaves.On = true;
        IslandFar.Own = HomeFar.OrTheDoors;
        var source = MadeIslands.Use();
        var all = MadeIslands.Use().PlacedIn(seed);
        foreach (int key in keys)
        {
            var placed = all.First(p => p.key == key);
            source.Only = key;
            var land = Kept(Path.Combine(folder, $"rocks-{seed}-{key}.bin"), () => Itself(source, placed, seed));
            var rocks = Rocks(land);
            var first = FarWoodsSaid.FirstSeen(source, placed, seed);
            var whole = source.WholeOf(seed, placed);
            whole.rockAfar = first.rockAfar;
            foreach (var (when, plan) in new[] { ("first", first), ("handed over", whole) })
            {
                var clock = Stopwatch.StartNew();
                var shape = IslandFar.For(new IslandSeen(plan), seed);
                double took = clock.Elapsed.TotalMilliseconds;
                var far = Laid(shape, land);
                var said = rocks.ConvertAll(r => Apart(land.tops, far, land, r));
                if (each)
                    for (int k = 0; k < rocks.Count; k++) Console.WriteLine($"  {rocks[k].at.x:0},{rocks[k].at.y:0} {rocks[k].high:0} m high: outline {said[k].off:0.00} dots, {said[k].worst:0.0} at 95 in a hundred; three quarters up {said[k].wide:0.0} m wide, from afar {said[k].farWide:0.0}; top {said[k].higher:0.0} m higher");
                float Mean(Func<(float off, float worst, float wide, float farWide, float higher), float> of) => said.Count == 0 ? 0f : said.Average(of);
                Console.WriteLine($"{placed.recipe.biome.id} {placed.recipe.form} {key} r{placed.recipe.radius:0}\t{when}\trocks {rocks.Count}\toutline {Mean(s => s.off):0.00}\tat 95 {Mean(s => s.worst):0.0}\twide {Mean(s => s.wide):0.0}\tfrom afar {Mean(s => s.farWide):0.0}\thigher {Mean(s => s.higher):0.0}\tshape {took:0} ms\tground triangles {(shape.tris.Length - (shape.things?.Length ?? 0)) / 3}\tall {shape.tris.Length / 3}");
            }
            double Least(Func<RockAsked, IslandPlan> of) => Enumerable.Range(0, Rounds).Min(_ =>
            {
                var plan = of(new RockAsked());
                var clock = Stopwatch.StartNew();
                CliffsHanded.LookedAtFromAfar(plan, seed);
                return clock.Elapsed.TotalMilliseconds;
            });
            double looked = Least(asked =>
            {
                var early = MadeIslands.CoarseOf(placed, source.SettledOf(seed, placed).shape);
                early.rockAfar = asked;
                return early;
            }), told = Least(asked =>
            {
                whole.rockAfar = asked;
                return whole;
            });
            Console.WriteLine($"{placed.recipe.biome.id} {key}\tits rock looked at {looked:0} ms, and told what is spared {told - looked:0} ms more");
        }
    }

    public static (int rocks, float outline, float wide, float farWide) Told(RaisedIsland island, IslandPlan plan, int seed)
    {
        var land = Itself(island);
        var far = Laid(IslandFar.For(new IslandSeen(plan), seed), land);
        var said = Rocks(land).ConvertAll(r => Apart(land.tops, far, land, r));
        return (said.Count, said.Average(s => s.off), said.Average(s => s.wide), said.Average(s => s.farWide));
    }

    static Land Itself(MadeIslands source, PlacedIsland placed, int seed)
    {
        var island = new RaisedIsland(source.WholeOf(seed, placed), seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        return Itself(island);
    }

    static Land Itself(RaisedIsland island)
    {
        var rock = island.Of<BrokenCliffsStep.Made>()?.rock as IslandCliffs;
        float half = island.plan.half;
        var land = new Land { half = half, m = Mathf.CeilToInt(half * 2f / Every) + 1 };
        (land.tops, land.rock) = (new float[land.m * land.m], new byte[land.m * land.m]);
        Parallel.For(0, land.m, j =>
        {
            for (int i = 0; i < land.m; i++)
            {
                float x = i * Every - half, z = j * Every - half;
                int k = j * land.m + i;
                bool broken = rock != null && Mathf.Abs(x) < half && Mathf.Abs(z) < half && rock.InHole(x, z);
                land.rock[k] = (byte)(broken ? 1 : 0);
                land.tops[k] = Mathf.Max(0f, broken ? 0f : island.plan.Shape(island.plan.centre + new Vector2(x, z), out _, out _, out _));
            }
        });
        if (rock == null) return land;
        foreach (var key in rock.Chunks.At(CliffKey.Coarsest))
        {
            var piece = rock.Piece(key, out _);
            foreach (var part in new[] { piece.rock, piece.ground })
                for (int t = 0; t < part.tris.Length; t += 3) Over(land.tops, land, part.corners[part.tris[t]].at, part.corners[part.tris[t + 1]].at, part.corners[part.tris[t + 2]].at);
        }
        return land;
    }

    static Land Kept(string file, Func<Land> made)
    {
        if (File.Exists(file))
        {
            using var r = new BinaryReader(File.OpenRead(file));
            var land = new Land { half = r.ReadSingle(), m = r.ReadInt32() };
            land.tops = new float[land.m * land.m];
            Buffer.BlockCopy(r.ReadBytes(land.tops.Length * 4), 0, land.tops, 0, land.tops.Length * 4);
            land.rock = r.ReadBytes(land.m * land.m);
            return land;
        }
        var fresh = made();
        using var w = new BinaryWriter(File.Create(file));
        w.Write(fresh.half);
        w.Write(fresh.m);
        var bytes = new byte[fresh.tops.Length * 4];
        Buffer.BlockCopy(fresh.tops, 0, bytes, 0, bytes.Length);
        w.Write(bytes);
        w.Write(fresh.rock);
        return fresh;
    }

    static float[] Laid(ForestFar.Shape shape, Land on)
    {
        var tops = new float[on.m * on.m];
        int ground = shape.tris.Length - (shape.things?.Length ?? 0);
        for (int t = 0; t < ground; t += 3)
        {
            Over(tops, on, shape.verts[shape.tris[t]], shape.verts[shape.tris[t + 1]], shape.verts[shape.tris[t + 2]]);
        }
        return tops;
    }

    static void Over(float[] tops, Land on, Vector3 a, Vector3 b, Vector3 c)
    {
        float d = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z);
        if (Mathf.Abs(d) < 1e-4f) return;
        int i0 = At(Mathf.Min(a.x, Mathf.Min(b.x, c.x))), i1 = At(Mathf.Max(a.x, Mathf.Max(b.x, c.x))) + 1, j0 = At(Mathf.Min(a.z, Mathf.Min(b.z, c.z))), j1 = At(Mathf.Max(a.z, Mathf.Max(b.z, c.z))) + 1;
        for (int j = Mathf.Max(0, j0); j <= Mathf.Min(on.m - 1, j1); j++)
            for (int i = Mathf.Max(0, i0); i <= Mathf.Min(on.m - 1, i1); i++)
            {
                float x = i * Every - on.half, z = j * Every - on.half;
                float u = ((b.z - c.z) * (x - c.x) + (c.x - b.x) * (z - c.z)) / d, v = ((c.z - a.z) * (x - c.x) + (a.x - c.x) * (z - c.z)) / d;
                if (u < -1e-3f || v < -1e-3f || u + v > 1.001f) continue;
                tops[j * on.m + i] = Mathf.Max(tops[j * on.m + i], u * a.y + v * b.y + (1f - u - v) * c.y);
            }

        int At(float v) => Mathf.FloorToInt((v + on.half) / Every);
    }

    static float[] Edge(float[] of, int m, int round, bool most)
    {
        var aside = new float[of.Length];
        var both = new float[of.Length];
        float Far(float a, float b) => most ? Mathf.Max(a, b) : Mathf.Min(a, b);
        Parallel.For(0, m, j =>
        {
            for (int i = 0; i < m; i++)
            {
                float v = of[j * m + i];
                for (int k = Mathf.Max(0, i - round); k <= Mathf.Min(m - 1, i + round); k++) v = Far(v, of[j * m + k]);
                aside[j * m + i] = v;
            }
        });
        Parallel.For(0, m, j =>
        {
            for (int i = 0; i < m; i++)
            {
                float v = aside[j * m + i];
                for (int k = Mathf.Max(0, j - round); k <= Mathf.Min(m - 1, j + round); k++) v = Far(v, aside[k * m + i]);
                both[j * m + i] = v;
            }
        });
        return both;
    }

    static List<Lone> Rocks(Land land)
    {
        int m = land.m;
        var under = Edge(Edge(land.tops, m, Round, false), m, Round, true);
        var seen = new bool[m * m];
        var rocks = new List<Lone>();
        bool Stands(int k) => land.rock[k] == 1 && land.tops[k] - under[k] > Alone;
        for (int k = 0; k < seen.Length; k++)
        {
            if (seen[k] || !Stands(k)) continue;
            var open = new Stack<int>(new[] { k });
            var mine = new List<int>();
            seen[k] = true;
            while (open.Count > 0)
            {
                int at = open.Pop();
                mine.Add(at);
                foreach (int on in new[] { at - 1, at + 1, at - m, at + m })
                    if (on >= 0 && on < seen.Length && !seen[on] && Stands(on))
                    {
                        seen[on] = true;
                        open.Push(on);
                    }
            }
            float high = mine.Max(at => land.tops[at] - under[at]);
            if (high < Tallest || mine.Count < 12) continue;
            var middle = new Vector2((float)mine.Average(at => at % m), (float)mine.Average(at => at / m));
            rocks.Add(new Lone { at = middle * Every - Vector2.one * land.half, high = high, round = mine.Max(at => (new Vector2(at % m, at / m) - middle).magnitude) * Every + Beside });
        }
        return rocks;
    }

    static (float off, float worst, float wide, float farWide, float higher) Apart(float[] near, float[] far, Land land, Lone rock)
    {
        int many = Mathf.CeilToInt(rock.round * 2f / Every) + 1;
        var off = new List<float>();
        float wide = 0f, farWide = 0f, higher = 0f;
        for (int side = 0; side < Sides; side++)
        {
            float a = Mathf.PI * side / Sides, foot = float.MaxValue;
            float[] Outline(float[] of)
            {
                var line = new float[many];
                for (int c = 0; c < many; c++)
                    for (int d = 0; d < many; d++)
                    {
                        var p = new Vector2(c, d) * Every - Vector2.one * rock.round;
                        if (p.magnitude > rock.round) continue;
                        var at = rock.at + new Vector2(p.x * Mathf.Cos(a) - p.y * Mathf.Sin(a), p.x * Mathf.Sin(a) + p.y * Mathf.Cos(a));
                        int i = Mathf.RoundToInt((at.x + land.half) / Every), j = Mathf.RoundToInt((at.y + land.half) / Every);
                        if (i >= 0 && j >= 0 && i < land.m && j < land.m) line[c] = Mathf.Max(line[c], of[j * land.m + i]);
                    }
                return line;
            }
            float[] itself = Outline(near), fromAfar = Outline(far);
            for (int c = 2; c < many - 2; c++)
            {
                off.Add(Mathf.Abs(itself[c] - fromAfar[c]) / Dot);
                foot = Mathf.Min(foot, itself[c]);
            }
            float up = Mathf.Lerp(foot, itself.Max(), 0.75f);
            wide += itself.Count(h => h > up) * Every / Sides;
            farWide += fromAfar.Count(h => h > up) * Every / Sides;
            higher += (fromAfar.Max() - itself.Max()) / Sides;
        }
        off.Sort();
        return (off.Average(), off[(int)(0.95f * (off.Count - 1))], wide, farWide, higher);
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// An island of pools (IslandMaker/Pools, brief 419) told for the walk page: made from its seed alone as the game makes it (PoolIslesHanded), its stone a chunk at a time by PoolCliffs, coarse everywhere and fine by the way up (PoolIsle.climb, from the beach to the cleft), its water and the sheets that run over its rims as one piece, and how high the water stands, a number a metre. Written as a worn gorge is (GorgeTold), so that page/gorge.js takes it.
public static class PoolTold
{
    const float NearWay = 4.5f, Middle = 20f, Plain = 110f;

    static float R(float v) => Mathf.Round(v * 1000f) / 1000f;

    static float[] P(Vector3 v) => new[] { R(v.x), R(v.y), R(v.z) };

    static float[] P(Vector4 v) => new[] { v.x, v.y, v.z };

    public static int Isle(string folder, int seed, string[] args, Func<string, IslandPlan, int, int, string[], bool, int> told)
    {
        var isle = new PoolIslesHanded.Isle(new PoolPlace(seed, Vector2.zero));
        RockHanded.Pooled(ground => ReferenceEquals(ground, isle.Ground) ? isle.Rock : null);
        return told(folder, IslandPlan.MakeSpireIsle(isle.Stood(1), 1), 1, seed, args, true);
    }

    public static List<Vector3> Way(PoolCliffs rock)
    {
        return rock.isle.climb.ConvertAll(p => new Vector3(p.x, rock.TopAt(p.x, p.y), p.y));
    }

    public static void Write(string folder, RaisedIsland island, PoolCliffs rock, Vector3 shift)
    {
        var way = Way(rock);
        float Off(CliffKey key) => way.Min(p => key.Away(p + Vector3.up));
        var packs = Enumerable.Range(0, 4).Select(_ => new RockPacked()).ToArray();
        for (int level = 0; level < 4; level++)
        {

            var keys = rock.Chunks.At(level).Where(k => level == 0 || Taken(k.Coarser, Off)).ToArray();
            var done = new (List<RockCorner> corners, List<int> tris)[keys.Length];
            LowWork.For(0, keys.Length, i => done[i] = Of(rock, keys[i]));
            for (int i = 0; i < keys.Length; i++) packs[level].Add(keys[i].Lo, keys[i].Cell, level, new[] { keys[i].x, keys[i].y, keys[i].z }, done[i].corners, done[i].tris, shift);
            File.WriteAllBytes(Path.Combine(folder, $"gorge-rock-{level}.bin"), packs[level].Joined());
            Console.WriteLine($"pools: level {level}: {packs[level].chunks.Count} of {rock.Chunks.At(level).Count} chunks, {packs[level].corners} corners, {packs[level].faces} faces");
        }
        var water = Water(rock, way);
        GorgeTold.Piece(folder, "stream", water, shift);
        var steam = rock.Steam();
        GorgeTold.Piece(folder, "mist", steam, shift);
        foreach (string none in new[] { "sheet", "things" }) File.WriteAllBytes(Path.Combine(folder, $"gorge-{none}.bin"), Array.Empty<byte>());
        int n = island.n - 1;
        File.WriteAllBytes(Path.Combine(folder, "gorge-hole.bin"), new byte[n * n]);
        var isle = rock.isle;
        int half = Mathf.CeilToInt(isle.reach) + 2, wide = 2 * half + 1;
        var levels = new byte[wide * wide * 2];
        LowWork.For(0, wide, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                int v = isle.Water(new Vector2(i - half, j - half), out float level) ? Mathf.RoundToInt(level * 200f) + 1 : 0;
                levels[(j * wide + i) * 2] = (byte)v;
                levels[(j * wide + i) * 2 + 1] = (byte)(v >> 8);
            }
        });
        File.WriteAllBytes(Path.Combine(folder, "gorge-level.bin"), levels);
        var look = PoolIslesHanded.Look;
        File.WriteAllText(Path.Combine(folder, "gorge.json"), JsonSerializer.Serialize(new
        {
            pools = true, trip = Trip(isle, way, shift), packs = packs.Select(p => new { p.chunks, p.corners, p.faces }).ToArray(), pieces = new { stream = new { corners = water.at.Count, tris = water.tris.Count / 3 }, mist = new { corners = steam.at.Count, tris = steam.tris.Count / 3 } },
            hole = new { wide = n, island.step, x = R(shift.x - island.plan.half), z = R(shift.z - island.plan.half) }, level = new { wide, deep = wide, x = R(shift.x - half), z = R(shift.z - half) },
            stone = new { old = P(look.old), dark = P(look.dark), pale = P(look.fresh), rust = P(look.soft), turf = P(look.turf) },
        }));
        var last = isle.last.at + isle.way * 1f;
        File.WriteAllText(Path.Combine(folder, "pools-way.json"), JsonSerializer.Serialize(new { landing = P(way[0] + shift), top = P(new Vector3(last.x, isle.head, last.y) + shift), facing = isle.facing, beach = isle.basins.Where(b => b.salt is >= 11 and <= 14).Select(b => P(new Vector3(b.at.x, b.level, b.at.y) + shift)).ToArray(), row = P(new Vector3(isle.drip.at.x, isle.drip.ground, isle.drip.at.y) + shift), rowFaces = P(new Vector3(isle.drip.faces.x, 0f, isle.drip.faces.y)), roars = rock.Roars().Select(p => P(p + shift)).ToArray(), source = P(new Vector3(isle.source.x, isle.head, isle.source.y) + shift), way = way.Select(p => P(p + shift)).ToArray() }));
        Console.WriteLine($"pools: the way up {way.Count} m; {water.at.Count} corners of water, {water.tris.Count / 3} faces");
    }

    static object Trip(PoolIsle isle, List<Vector3> way, Vector3 shift)
    {
        Vector3 Flat(Vector2 p, float up) => new Vector3(p.x, up, p.y) + shift;
        var (sea, row, faces) = (isle.landing.normalized, isle.drip.at, isle.drip.faces);
        return new { landing = P(way[0] + shift), sea = new[] { sea.x, sea.y }, top = P(Flat(isle.last.at + isle.way, isle.head)), row = P(Flat(row, isle.drip.ground + 1f)), rowEye = P(Flat(row + faces * 1.9f, isle.Top(row + faces * 1.9f))), source = P(Flat(isle.source, isle.head)), rim = P(Flat(isle.last.at + isle.last.Way(0.1f) * (isle.last.Edge(0.1f) - 0.2f), isle.last.Rim)) };
    }

    static bool Taken(CliffKey over, Func<CliffKey, float> off) => off(over) < (over.level == 0 ? Plain : over.level == 1 ? Middle : NearWay) && (over.level == 0 || Taken(over.Coarser, off));

    static FallsShape.Piece Water(PoolCliffs rock, List<Vector3> way)
    {
        var piece = new FallsShape.Piece();
        foreach (var b in rock.isle.basins)
        {
            float off = way.Min(p => (new Vector2(p.x, p.z) - b.at).magnitude);
            var stone = new PoolStone();
            if (off < Plain * 0.6f) stone.Water(rock.isle, b, off < Middle ? CliffKey.Feet : CliffKey.Coarsest);
            else Flat(stone, b);
            if (off < Plain * 0.4f) stone.Veils(rock.isle, b);
            int first = piece.at.Count;
            foreach (var c in stone.corners)
            {
                piece.at.Add(c.at);
                piece.uv.Add(new Vector2(c.across, c.fallen));
                piece.more.Add(new Vector4(c.wet, c.old, 0f, 0f));
                piece.tint.Add(Color.white);
            }
            foreach (int t in stone.tris) piece.tris.Add(first + t);
        }
        return piece;
    }

    static void Flat(PoolStone stone, PoolBasin b)
    {
        if (!b.Wet) return;
        const int Parts = 11;
        void Put(Vector2 p, float deep) => stone.corners.Add(new PoolCorner { at = new Vector3(p.x, b.level, p.y), way = Vector3.up, wet = deep, old = b.old, open = 1f, fallen = -1f });
        Put(b.at, b.deep);
        for (int k = 0; k < Parts; k++)
        {
            float turned = 2f * Mathf.PI * k / Parts - Mathf.PI;
            Put(b.at + b.Way(turned) * (b.Edge(turned) - 0.12f), 0.05f);
            stone.tris.AddRange(new[] { 0, 1 + k, 1 + (k + 1) % Parts });
        }
    }

    static (List<RockCorner>, List<int>) Of(PoolCliffs rock, CliffKey key)
    {
        var piece = rock.Piece(key, out _);
        var corners = piece.rock.corners.Select(c => new RockCorner { at = c.at, way = new Vector3(c.way.r - 127.5f, c.way.g - 127.5f, c.way.b - 127.5f).normalized, r = c.look.r, g = c.look.g, b = c.look.b, a = c.look.a, kind = 0 }).ToList();
        return (corners, piece.rock.tris.ToList());
    }
}

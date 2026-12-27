using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// The worn gorge of an island (LandPlan/Gorge) told for the walk page (page/gorge.js): its rock and the island's broken cliffs a chunk at a time at the finenesses a walker meets, the turf on its rims, its water, falls and spray, what people made there, how high its water stands and where the ground leaves off. Every place in the told island's metres. A chunk's corners go as steps from its own corner, each number as how far it lies from the one before, the halves apart, so that gzip finds what repeats.
public static class GorgeTold
{
    const float NearWay = 11f, NearPool = 12f, Plain = 120f, Steps = 64f;

    sealed class Packed
    {
        public readonly List<object> chunks = new();
        public readonly MemoryStream heads = new();
        public readonly MemoryStream[] at = Six(), way = Three(), look = Four();
        public int corners, faces;

        static MemoryStream[] Many(int n) => Enumerable.Range(0, n).Select(_ => new MemoryStream()).ToArray();
        static MemoryStream[] Six() => Many(6);
        static MemoryStream[] Three() => Many(3);
        static MemoryStream[] Four() => Many(5);

        public byte[] Joined() => at.Concat(way).Concat(look).Append(heads).SelectMany(m => m.ToArray()).ToArray();
    }

    struct Corner
    {
        public Vector3 at;
        public Vector3 way;
        public byte r, g, b, a, kind;
    }

    public static float Turfed(GorgeRock rock, Vector2 p)
    {
        if (!rock.InHole(p.x, p.y)) return -1f;
        float top = rock.TopAt(p.x, p.y);
        for (int k = 0; k < 4; k++) if (Mathf.Abs(rock.TopAt(p.x + (k == 0 ? 0.7f : k == 1 ? -0.7f : 0f), p.y + (k == 2 ? 0.7f : k == 3 ? -0.7f : 0f)) - top) > 0.55f) return 0f;
        if (!rock.solid.Where(p.x, p.y, out float s, out float across) || top < rock.line.Water(Mathf.Max(0f, s)) + 0.45f && Mathf.Abs(across) < 16f) return 0f;
        var at = new Vector3(p.x, top, p.y);
        if (rock.solid.Trodden(at, s, across)) return 0f;
        var look = rock.solid.Look(at, rock.solid.Out(at, 0.3f), s, across);
        return look.b == GorgeRock.Soil ? Mathf.Clamp01((look.g / 255f - 0.55f) * 3f) : 0f;
    }

    static byte B(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);

    static float R(float v) => Mathf.Round(v * 1000f) / 1000f;

    static float[] P(Vector3 v) => new[] { R(v.x), R(v.y), R(v.z) };

    static float[] P(Vector4 v) => new[] { v.x, v.y, v.z };

    static float[] All(Vector4 v) => new[] { v.x, v.y, v.z, v.w };

    static void Add(Packed into, CliffKey key, List<Corner> corners, List<int> tris, Vector3 shift)
    {
        float unit = key.Cell / Steps;
        var from = key.Lo - Vector3.one * (key.Cell * 40f);
        var place = Enumerable.Repeat(-1, corners.Count).ToArray();
        int told = 0;
        var was = new int[3];
        var last = new int[8];
        Vector3 lo = Vector3.one * 1e9f, hi = Vector3.one * -1e9f;
        void Signed(Stream low, Stream high, int d)
        {
            uint z = (uint)((d << 1) ^ (d >> 31));
            low.WriteByte((byte)z);
            high?.WriteByte((byte)(z >> 8));
        }
        foreach (int t in tris)
        {
            int back = place[t] < 0 ? 0 : told - place[t];
            for (uint v = (uint)back; ; v >>= 7)
            {
                into.heads.WriteByte((byte)(v & 127 | (v > 127 ? 128u : 0u)));
                if (v <= 127) break;
            }
            if (back > 0) continue;
            place[t] = told++;
            var c = corners[t];
            lo = Vector3.Min(lo, c.at);
            hi = Vector3.Max(hi, c.at);
            for (int k = 0; k < 3; k++)
            {
                int v = Mathf.Clamp(Mathf.RoundToInt((c.at[k] - from[k]) / unit), 0, 65535);
                Signed(into.at[k], into.at[k + 3], v - was[k]);
                was[k] = v;
            }
            var own = new[] { Mathf.RoundToInt(c.way.x * 63f), Mathf.RoundToInt(c.way.y * 63f), Mathf.RoundToInt(c.way.z * 63f), c.r >> 2, c.g >> 2, c.b >> 2, c.a >> 2, c.kind };
            for (int k = 0; k < 8; k++)
            {
                Signed(k < 3 ? into.way[k] : into.look[k - 3], null, own[k] - last[k]);
                last[k] = own[k];
            }
        }
        if (told == 0) return;
        into.chunks.Add(new { key.level, at = new[] { key.x, key.y, key.z }, from = P(from + shift), unit, corners = told, tris = tris.Count / 3, lo = P(lo + shift), hi = P(hi + shift) });
        into.corners += told;
        into.faces += tris.Count / 3;
    }

    public static void Write(string folder, RaisedIsland island, Vector3 shift, float size, Func<Vector2, (Color colour, float grass)> ground)
    {
        var made = island.Of<BrokenCliffsStep.Made>();
        var whole = made.rock;
        var rock = JoinedRock.GorgeIn(whole);
        var line = rock.line;
        var water = new GorgeWater(rock);
        var things = new GorgeThings(rock);
        var bridge = things.bridge;
        var walked = new List<Vector3>();
        for (float s = 0f; s < line.Length - 1f; s += 2f)
        {
            var step = line.steps[(int)s];
            var p = line.Place(s, step.channel + step.half + 1.3f, 0f);
            walked.Add(new Vector3(p.x, step.water + 1f, p.z));
        }
        for (int turn = 0; turn < 2; turn++)
            for (float s = GorgeLine.TurnAt - 3f; s < line.topAt + 3f; s += 2f)
                if (line.WayHigh(s, turn, out float high)) walked.Add(line.Place(s, rock.solid.Kerb(s, turn) + 0.95f, high + 1f));
        for (float u = 0f; u <= 1f; u += 1f) walked.Add(bridge.Place(bridge.length * u, 0f, 0f));
        var pool = new Vector3(water.foot.x, water.foot.y, water.foot.z);
        float Off(CliffKey key)
        {
            float best = key.Away(pool) - NearPool + NearWay;
            foreach (var p in walked) best = Mathf.Min(best, key.Away(p));
            return best;
        }
        var packs = Enumerable.Range(0, 4).Select(_ => new Packed()).ToArray();
        for (int level = 0; level < 4; level++)
        {
            var keys = whole.Chunks.At(level).Where(k => level == 0 || level == 1 && Off(k.Coarser) < 330f || level > 1 && ( (level == 2 ? Off(k.Coarser) < Plain && rock.ByHole(k.Coarser.Lo, k.Coarser.Lo + Vector3.one * k.Coarser.Size) : Off(k.Coarser) < NearWay))).ToArray();
            var done = new (List<Corner> corners, List<int> tris)[keys.Length];
            LowWork.For(0, keys.Length, i => done[i] = Of(island, whole, keys[i], ground));
            for (int i = 0; i < keys.Length; i++) Add(packs[level], keys[i], done[i].corners, done[i].tris, shift);
            File.WriteAllBytes(Path.Combine(folder, $"gorge-rock-{level}.bin"), packs[level].Joined());
            Console.WriteLine($"gorge: level {level}: {packs[level].chunks.Count} of {whole.Chunks.At(level).Count} chunks, {packs[level].corners} corners, {packs[level].faces} faces");
        }
        Piece(folder, "stream", water.stream, shift);
        Piece(folder, "sheet", water.sheet, shift);
        Piece(folder, "mist", water.mist, shift);
        Piece(folder, "things", things.shape, shift);
        int n = island.n - 1;
        var hole = new byte[n * n];
        for (int k = 0; k < hole.Length; k++) hole[k] = (byte)(whole.Hole(k % n, k / n) ? 1 : 0);
        File.WriteAllBytes(Path.Combine(folder, "gorge-hole.bin"), hole);
        Vector2 lo = rock.solid.Lo, hi = rock.solid.Hi;
        int wide = Mathf.FloorToInt(hi.x - lo.x) + 1, deep = Mathf.FloorToInt(hi.y - lo.y) + 1;
        var level_ = new byte[wide * deep * 2];
        LowWork.For(0, deep, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                float x = lo.x + i, z = lo.y + j;
                bool on = rock.InHole(x, z) && rock.solid.Where(x, z, out float s, out float across) && s > -GorgeLine.CaveDeep - 3f && s < line.Length - 2f && Mathf.Abs(across) < 16f;
                rock.solid.Where(x, z, out float along, out _);
                int v = on ? Mathf.RoundToInt(line.Water(Mathf.Max(0f, along)) * 200f) + 1 : 0;
                level_[(j * wide + i) * 2] = (byte)v;
                level_[(j * wide + i) * 2 + 1] = (byte)(v >> 8);
            }
        });
        File.WriteAllBytes(Path.Combine(folder, "gorge-level.bin"), level_);
        CliffLook look = made.look, worn = made.gorgeLook;
        var layers = JoinedRock.LayersIn(whole);
        var given = line.given;
        object Along(float s, float n_, float up) => P(new Vector3(line.Place(s, n_, 0f).x, line.Water(s) + up, line.Place(s, n_, 0f).z) + shift);
        File.WriteAllText(Path.Combine(folder, "gorge.json"), JsonSerializer.Serialize(new
        {
            packs = packs.Select(p => new { p.chunks, p.corners, p.faces }).ToArray(),
            pieces = new { stream = Said(water.stream), sheet = Said(water.sheet), mist = Said(water.mist), things = Said(things.shape) },
            hole = new { wide = n, island.step, x = R(shift.x - island.plan.half), z = R(shift.z - island.plan.half) },
            level = new { wide, deep, x = R(lo.x + shift.x), z = R(lo.y + shift.z) },
            stone = new { old = P(look.old), dark = P(look.dark), pale = P(look.fresh), rust = P(look.soft), turf = P(look.turf), gorgeOld = P(worn.old), gorgeDark = P(worn.dark) },
            layers = layers == null ? null : new { laid = All(layers.Laid), bedded = All(layers.Bedded), parted = All(layers.Parted), lined = All(layers.Lined), watered = All(layers.Watered) },
            bridge = new { a = P(bridge.a + shift), b = P(bridge.b + shift), given.seed, bridge.gone, bridge.planks },
            foot = P(water.foot + shift), white = FallsShape.WhiteWater, lip = P(water.lip + shift), slab = P(things.slab + shift), caveDeep = GorgeLine.CaveDeep - 2f,
            line = line.steps.Where((_, k) => k % 4 == 0).Select((s, k) => new[] { R(s.at.x + shift.x), R(s.water), R(s.at.y + shift.z), R(s.channel + s.half), R(s.wideA), R(s.wideB), R(line.Across(k * 4).x), R(line.Across(k * 4).y) }).ToArray(),
            way = Enumerable.Range(0, 2).Select(turn => Enumerable.Range(0, line.Length).Where(s => s % 3 == 0 && line.WayHigh(s, turn, out _)).Select(s =>
            {
                line.WayHigh(s, turn, out float high);
                var p = line.Place(s, rock.solid.Kerb(s, turn) + 0.95f, 0f);
                return P(new Vector3(p.x, rock.TopAt(p.x, p.z, high + 1.6f), p.z) + shift);
            }).ToArray()).ToArray(),
            cairns = rock.boulders.all.Where(b => b.cairn).Select(b => P(b.at + shift)).ToArray(), length = line.Length,
        }));
        Console.WriteLine($"gorge: {line.Length} m from lip to sea, bridge {bridge.length:0.0} m, {things.shape.tris.Count / 3} faces of things, {water.stream.tris.Count / 3} of stream, {water.mist.tris.Count / 6} puffs");
    }

    static (List<Corner>, List<int>) Of(RaisedIsland island, IBrokenRock whole, CliffKey key, Func<Vector2, (Color colour, float grass)> ground)
    {
        BrokenCliffsStep.Work(island.plan, whole, key, out var piece);
        var corners = new List<Corner>();
        foreach (var c in piece.rock.corners)
        {
            var way = new Vector3(c.way.r - 127.5f, c.way.g - 127.5f, c.way.b - 127.5f).normalized;
            corners.Add(new Corner { at = c.at, way = way, r = c.look.r, g = c.look.g, b = c.look.b, a = c.look.a, kind = (byte)(c.way.a < 128 ? 1 : 0) });
        }
        var tris = new List<int>(piece.rock.tris);
        int first = corners.Count;
        foreach (var c in piece.ground.corners)
        {
            var way = new Vector3(c.way.r - 127.5f, c.way.g - 127.5f, c.way.b - 127.5f).normalized;
            var own = ground(new Vector2(c.at.x, c.at.z)).colour;
            corners.Add(new Corner { at = c.at, way = way, r = B(own.r), g = B(own.g), b = B(own.b), a = c.look.a, kind = 2 });
        }
        tris.AddRange(piece.ground.tris.Select(t => first + t));
        return (corners, tris);
    }

    static object Said(FallsShape.Piece p) => new { corners = p.at.Count, tris = p.tris.Count / 3 };

    static void Piece(string folder, string name, FallsShape.Piece p, Vector3 shift)
    {
        using var w = new BinaryWriter(File.Create(Path.Combine(folder, $"gorge-{name}.bin")));
        var columns = new List<Func<int, float>> { k => p.at[k].x + shift.x, k => p.at[k].y, k => p.at[k].z + shift.z, k => p.uv[k].x, k => p.uv[k].y, k => p.more[k].x, k => p.more[k].y, k => p.more[k].z, k => p.more[k].w, k => p.tint[k].r, k => p.tint[k].g, k => p.tint[k].b, k => p.tint[k].a };
        foreach (var c in columns)
        {
            var bytes = Enumerable.Range(0, p.at.Count).Select(k => BitConverter.GetBytes(c(k))).ToArray();
            for (int half = 0; half < 4; half++) foreach (var b in bytes) w.Write(b[half]);
        }
        int was = 0;
        foreach (int t in p.tris)
        {
            w.Write((short)(t - was));
            was = t;
        }
    }
}

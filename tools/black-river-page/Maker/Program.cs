// Lays the black river out for its page: the rock's skin in chunks, with how open, white, high over the water, lit by day and quickly washed each corner is; the river's water as a net of places with its flow, foam and depth; what was left there and what can be held. Usage: rivermade <folder>.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class RiverMade
{
    const float Cell = 0.2f, Size = Cell * GorgeSkin.Cells, Grain = Size / 1920f, Net_ = 0.5f, Fathoms = 3f;
    static readonly PassageRock rock = new(BlackRiver.Make());
    static readonly RiverRun run = new(rock, BlackRiver.Rivers);
    static readonly Vector3 sun = new Vector3(-0.62f, 0.62f, -0.48f).normalized;
    static readonly string[] OnFoot = { BlackRiver.OnFoot, "the way up under the arch", "the wide way", "the low arch", "the chimney", "the upper chimney", "the breathing crack", "the glow" };
    static readonly string[] Halls = { "the dry hall", "the still pool", "the fork", "the perch", "over the chimney" };
    static PassageNet Net => rock.net;

    sealed record Chunk(Vector3 Lo, byte[] Corners, byte[] Ends, int Count, int Tris, float Day, float Glow, int Coarse);

    static string N(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    static string V(Vector3 v) => $"[{N(v.x)},{N(v.y)},{N(v.z)}]";

    public static int Main(string[] args)
    {
        Directory.CreateDirectory(args[0]);
        var keys = new HashSet<(int, int, int)>();
        foreach (var p in Net.passages.Where(p => BlackRiver.Rivers.Contains(p.name) || OnFoot.Contains(p.name)))
            foreach (var q in p.points)
            {
                if (p.name == BlackRiver.Main && q.at.x < -72f || q.at.x > 331f) continue;
                float w = q.wide * 0.9f + 1.2f;
                Take(keys, q.at - new Vector3(w, 1f, w), q.at + new Vector3(w, p.kind == PassageKind.Shaft ? 1.5f : q.high + 1f, w));
            }
        foreach (var h in Net.halls.Where(h => Halls.Contains(h.name) || h.name.Contains("river") || h.name is "the black glass" or "the bay of the wreck" or "the hall of the fall" or "the hall of rain")) Take(keys, h.at - new Vector3(h.acrossX + 2f, 3.5f, h.acrossZ + 2f), h.at + new Vector3(h.acrossX + 2f, h.high + 3f, h.acrossZ + 2f));
        Take(keys, new Vector3(-126f, 0f, -146f), new Vector3(-48f, 34f, -44f));
        keys.RemoveWhere(k => k.Item1 * Size > 306f && k.Item2 * Size > 34f || k.Item1 * Size > 313f && k.Item2 * Size > 12f || k.Item1 * Size > 331f);
        var made = new ConcurrentBag<Chunk>();
        var coarse = keys.Select(k => (Mathf.FloorToInt(k.Item1 / 2f), Mathf.FloorToInt(k.Item2 / 2f), Mathf.FloorToInt(k.Item3 / 2f))).Distinct().Where(k => Far(new Vector3(k.Item1, k.Item2, k.Item3) * Size * 2f)).ToHashSet();
        var parts = keys.Where(k => !coarse.Contains((Mathf.FloorToInt(k.Item1 / 2f), Mathf.FloorToInt(k.Item2 / 2f), Mathf.FloorToInt(k.Item3 / 2f)))).Select(k => (new Vector3(k.Item1, k.Item2, k.Item3) * Size, 1)).Concat(coarse.Select(k => (new Vector3(k.Item1, k.Item2, k.Item3) * Size * 2f, 2)));
        Parallel.ForEach(parts, part =>
        {
            var c = Make(part.Item1, part.Item2);
            if (c != null) made.Add(c);
        });
        var all = made.OrderBy(c => c.Lo.x).ThenBy(c => c.Lo.z).ThenBy(c => c.Lo.y).ToList();
        using (var skin = File.Create(Path.Combine(args[0], "skin.bin")))
            foreach (var c in all)
            {
                foreach (int at in new[] { 0, 2, 4 }) Told(skin, c.Corners, at, 16, true);
                foreach (int at in new[] { 8, 9, 10, 11, 12, 13, 14, 15 }) Told(skin, c.Corners, at, 16, false);
                Told(skin, c.Ends, 0, 2, true);
            }
        string water = Water(args[0]);
        var said = new StringBuilder($"{{\"size\":{N(Size)},\"grain\":{Grain.ToString("R", CultureInfo.InvariantCulture)},\"sun\":{V(sun)},\"chunks\":[");
        said.AppendJoin(",", all.Select(c => $"[{N(c.Lo.x)},{N(c.Lo.y)},{N(c.Lo.z)},{c.Count},{c.Tris},{N(c.Day)},{N(c.Glow)},{c.Coarse}]"));
        said.Append("],\"soot\":[").AppendJoin(",", Soot().Select(V));
        said.Append("],\"cords\":[").AppendJoin(",", Cords().Select(c => $"[{string.Join(",", c.Select(V))}]"));
        said.Append("],\"rungs\":[").AppendJoin(",", Rungs());
        said.Append("],\"marks\":[").AppendJoin(",", Net.marks.Where(m => m.at.x > 150f && (m.at.x > 214f || m.at.y < -3f)).Select(m => $"{{\"mark\":\"{m.mark}\",\"at\":{V(Stand(m.at))}}}"));
        said.Append("],\"holds\":[").AppendJoin(",", Net.holds.Where(h => h.from.x > 200f).Select(h => $"{{\"name\":\"{h.name}\",\"from\":{V(h.from)},\"to\":{V(h.to)},\"outward\":{V(h.outward)},\"rope\":{(h.rope ? 1 : 0)}}}"));
        said.Append("],\"straws\":[").AppendJoin(",", Straws());
        said.Append($"],\"landings\":[").AppendJoin(",", BlackRiver.Landings.Select(l => $"{{\"at\":{V(Stand(l.at))},\"horn\":{V(l.horn)}}}"));
        said.Append($"],\"line\":[{V(BlackRiver.LineFrom)},{V(BlackRiver.LineTo)}],\"river\":{water},\"water\":[").AppendJoin(",", Waters());
        said.Append("]}");
        File.WriteAllText(Path.Combine(args[0], "told.json"), said.ToString());
        Console.WriteLine($"{all.Count} chunks, {all.Sum(c => c.Count)} corners, {all.Sum(c => c.Tris)} triangles");
        return 0;
    }

    static void Told(Stream to, byte[] from, int at, int every, bool two)
    {
        int n = from.Length / every, was = 0;
        var lows = new byte[n];
        var highs = new byte[n];
        for (int i = 0; i < n; i++)
        {
            int v = two ? BitConverter.ToUInt16(from, at + i * every) : from[at + i * every], off = two ? (short)(v - was) : (sbyte)(v - was);
            int folded = off >= 0 ? off * 2 : -off * 2 - 1;
            lows[i] = (byte)folded;
            highs[i] = (byte)(folded >> 8);
            was = v;
        }
        to.Write(lows);
        if (two) to.Write(highs);
    }

    static byte Eighth(float v) => (byte)Mathf.Min(255, Mathf.RoundToInt(Mathf.Clamp01(v) * 32f) * 8);

    static void Take(HashSet<(int, int, int)> keys, Vector3 lo, Vector3 hi)
    {
        for (int i = Mathf.FloorToInt(lo.x / Size); i <= Mathf.FloorToInt(hi.x / Size); i++)
            for (int j = Mathf.FloorToInt(lo.y / Size); j <= Mathf.FloorToInt(hi.y / Size); j++)
                for (int k = Mathf.FloorToInt(lo.z / Size); k <= Mathf.FloorToInt(hi.z / Size); k++) keys.Add((i, j, k));
    }

    static bool Far(Vector3 lo) => lo.x < -78f || lo.x < -63f && lo.y > 6f || lo.x > 200f && lo.x < 280f && lo.z < -50f && lo.y > 6f || lo.x > 145f && lo.x < 178f && lo.z > -62f && lo.z < -18f && lo.y > 6f || lo.x > -20f && lo.x < 60f && lo.y > 12f;

    static Chunk Make(Vector3 lo, int coarse)
    {
        float size = Size * coarse, grain = Grain * coarse;
        var skin = coarse == 1 ? GorgeSkin.Made(p => -rock.Air(p.x, p.y, p.z), lo, Cell, 1.4f) : GorgeSkin.Made(p => -rock.Air(p.x, p.y, p.z), lo - Vector3.one * 0.45f, Cell * 2f * (GorgeSkin.Cells * Cell * 2f + 0.9f) / (GorgeSkin.Cells * Cell * 2f), 1.4f);
        if (skin.tris.Count == 0) return null;
        var tris = new List<int>();
        for (int t = 0; t < skin.tris.Count; t += 3)
        {
            var mid = (skin.at[skin.tris[t]] + skin.at[skin.tris[t + 1]] + skin.at[skin.tris[t + 2]]) / 3f;
            if (Drowned(mid) || mid.x > 330f && mid.z < 0f || mid.x < -40f && mid.y > 13f && (mid.x > -57.8f || Mathf.Abs(mid.z + 95f) > 46.8f || mid.x < -124.5f)) continue;
            for (int c = 0; c < 3; c++) tris.Add(skin.tris[t + c]);
        }
        if (tris.Count == 0) return null;
        var used = tris.Distinct().OrderBy(i => i).ToList();
        var now = new Dictionary<int, int>();
        foreach (int i in used) now[i] = now.Count;
        var corners = new MemoryStream();
        var writes = new BinaryWriter(corners);
        float mostDay = 0f, mostGlow = 0f;
        foreach (int i in used)
        {
            var p = skin.at[i];
            var way = rock.Out(p.x, p.y, p.z, 0.09f);
            for (int c = 0; c < 3; c++) writes.Write((ushort)Mathf.Clamp(Mathf.RoundToInt((p[c] - lo[c] + size * 0.05f) / grain), 0, 4095));
            writes.Write((ushort)0);
            for (int c = 0; c < 3; c++) writes.Write((sbyte)(Mathf.RoundToInt(way[c] * 31f) * 4));
            writes.Write(Eighth(Open(p, way)));
            float day = Day(p, way), glow = Glow(p, way), quick = 0f, over = Fathoms;
            float level = run.Level(p.x, p.y, p.z);
            if (level > PassageRock.Dry && run.At(p.x, p.y, p.z, out var here) && Mathf.Abs(here.off) < here.half + 24f)
            {
                over = p.y - level;
                quick = Mathf.Clamp01(here.speed / 2.6f) * Mathf.Clamp01(2.4f - Mathf.Abs(here.off) / here.half);
            }
            mostDay = Mathf.Max(mostDay, day);
            mostGlow = Mathf.Max(mostGlow, glow);
            writes.Write(Eighth(White(p, way)));
            writes.Write((byte)Mathf.RoundToInt(255f * Mathf.Clamp01((over + 1f) / (Fathoms + 1f))));
            writes.Write((byte)Mathf.RoundToInt(255f * Mathf.Sqrt(Mathf.Clamp01(p.x > 280f && p.y > 20f ? glow : day))));
            writes.Write(Eighth(quick));
        }
        var ends = new byte[tris.Count * 2];
        for (int t = 0; t < tris.Count; t++) BitConverter.TryWriteBytes(ends.AsSpan(t * 2), (ushort)now[tris[t]]);
        return new Chunk(lo, corners.ToArray(), ends, used.Count, tris.Count / 3, mostDay, mostGlow, coarse);
    }

    static bool Drowned(Vector3 p)
    {
        float level = rock.WaterAt(p.x, p.y, p.z);
        return level > PassageRock.Dry && p.y < level - (p.x < -60f ? 2.6f : 1.9f) && p.x < 230f - 1000f * (level < -4f ? 1f : 0f);
    }

    static float Open(Vector3 p, Vector3 way)
    {
        float sum = 0f, whole = 0f;
        foreach (float far in new[] { 0.12f, 0.3f, 0.7f, 1.5f })
        {
            var q = p + way * far;
            float share = 1f / (1f + far);
            sum += share * Mathf.Clamp01(rock.Air(q.x, q.y, q.z) / far);
            whole += share;
        }
        return Mathf.Clamp01(sum / whole);
    }

    static bool Sees(Vector3 from, Vector3 way, float most)
    {
        float on = 0.25f;
        while (on < most)
        {
            var q = from + way * on;
            float air = rock.Air(q.x, q.y, q.z);
            if (q.x < -116f || q.y > 44f) return true;
            if (air < 0.01f) return false;
            on += Mathf.Max(air * 0.8f, 0.12f);
        }
        return true;
    }

    static readonly Vector3[] Skies = Enumerable.Range(0, 26).Select(i =>
    {
        float y = 0.06f + 0.92f * (i + 0.5f) / 26f, a = i * 2.399963f, r = Mathf.Sqrt(1f - y * y);
        return new Vector3(r * Mathf.Cos(a), y, r * Mathf.Sin(a));
    }).ToArray();

    static float Day(Vector3 p, Vector3 way)
    {
        if (p.x > 2f) return 0f;
        float sum = 0f, drowned = p.y < BlackRiver.Sea ? Mathf.Exp((p.y - BlackRiver.Sea) * 0.5f) : 1f;
        var from = p + way * 0.15f;
        if (p.x < -54f)
        {
            foreach (var sky in Skies) if (Vector3.Dot(sky, way) is var f && f > 0f && Sees(from, sky, 70f)) sum += f * 0.62f / Skies.Length;
            float faces = Vector3.Dot(sun, way);
            if (faces > 0f && Sees(from, sun, 70f)) sum += faces * 0.55f;
            if (p.x < -62f) sum += 0.05f;
        }
        float deep = Mathf.Max(0f, p.x + 62f);
        if (p.x >= -62f)
            for (int k = 0; k < 6; k++)
            {
                var to = new Vector3(-66f, 4.6f + 0.55f * (k % 3), -97.4f + 2.4f * (k / 3) * 2f) - p;
                float far2 = to.sqrMagnitude, far = Mathf.Sqrt(far2), f = Vector3.Dot(to, way) / far;
                if (f > 0.02f && Sees(from, to / far, far - 1f)) sum += 1.7f * f / (far2 + 5f);
            }
        return (sum + 0.035f * Mathf.Exp(-deep / 9f)) * drowned;
    }

    static float Glow(Vector3 p, Vector3 way) => p.x > 296f && p.y < 14f ? 0.018f * Mathf.Exp(-Mathf.Max(0f, 326f - p.x) / 5f) * (0.4f + 0.6f * Mathf.Clamp01(way.x * 0.8f + 0.5f)) : p.x < 284f || p.y < 14f ? 0f : 0.14f * Mathf.Exp(-Mathf.Max(0f, 306f - p.x) / 7.5f) * (0.55f + 0.45f * Mathf.Clamp01(way.x + 0.5f));

    static float White(Vector3 p, Vector3 way)
    {
        float most = 0f;
        foreach (var s in Net.stones)
        {
            if (s.kind == CaveStoneKind.Block) continue;
            float flat = new Vector2(p.x - s.at.x, p.z - s.at.z).magnitude, lo = s.kind == CaveStoneKind.Hanging ? s.at.y - s.half.y : s.at.y, hi = s.kind == CaveStoneKind.Hanging ? s.at.y : s.at.y + s.half.y;
            if (flat > s.half.x * 2f + 0.6f || p.y < lo - 0.6f || p.y > hi + 0.6f) continue;
            most = Mathf.Max(most, Mathf.Clamp01(1.25f - (flat - s.half.x) / (0.22f + s.half.x)));
        }
        if (p.x < -20f) return most;
        float runs = Mathf.Clamp01(GorgeNoise.At(p.x / 3.2f, p.y / 14f, p.z / 3.2f, 71) * 2.6f - 1.1f) * Mathf.Clamp01(1.2f - Mathf.Abs(way.y) * 1.4f);
        string place = rock.PlaceAt(p.x, p.y, p.z);
        if (place is "the still pool" or "the black glass") most = Mathf.Max(most, 0.35f + runs);
        if (place is "the race" or "the last water" or "the low roof" or BlackRiver.Loud) runs = 0f;
        return Mathf.Clamp01(Mathf.Max(most, runs * 0.85f));
    }

    static bool Wall(Vector3 from, Vector3 way, float most, out Vector3 at)
    {
        at = from;
        for (float on = 0f; on < most;)
        {
            float air = rock.Air(at.x, at.y, at.z);
            if (air < 0.012f) return true;
            on += Mathf.Max(air * 0.6f, 0.01f);
            at = from + way * on;
        }
        return false;
    }

    static Vector3 Stand(Vector3 p) => Wall(p + Vector3.up * 0.9f, Vector3.down, 3f, out var at) ? at : p;

    static IEnumerable<string> Straws()
    {
        for (int i = 0; i < 900; i++)
        {
            float x = -10f + 285f * GorgeNoise.Hash(i, 1, 0, 91), side = GorgeNoise.Hash(i, 2, 0, 91) * 2f - 1f;
            foreach (string name in BlackRiver.RightWay.Append(BlackRiver.Loud))
            {
                if (name is "the race" or "the lake's water") continue;
                var points = Net.Named(name).points;
                int k = Array.FindIndex(points, q => Mathf.Abs(q.at.x - x) < 0.6f);
                if (k < 0) continue;
                var from = points[k].at + new Vector3(0f, points[k].deep + 0.3f, side * points[k].wide * 0.55f);
                if (rock.Air(from.x, from.y, from.z) < 0.1f || !Wall(from, Vector3.up, 24f, out var top)) continue;
                float room = top.y - from.y, low = name == "the low roof" ? 0.03f : Mathf.Min(0.1f + 0.75f * GorgeNoise.Hash(i, 3, 0, 91) * GorgeNoise.Hash(i, 4, 0, 91) * 2f, room - 1.5f);
                if (low < 0.02f || GorgeNoise.At(top.x / 5f, 1f, top.z / 5f, 92) < -0.05f) continue;
                yield return $"[{N(top.x)},{N(top.y + 0.03f)},{N(top.z)},{N(low)}]";
            }
        }
    }

    static IEnumerable<Vector3> Soot()
    {
        foreach (string name in new[] { "the low arch", "the breathing crack", BlackRiver.OnFoot, "the way up under the arch" })
        {
            var points = Net.Named(name).points;
            float next = 2.5f, on = 0f;
            int turn = 0;
            for (int i = 1; i < points.Length; i++)
            {
                var way = points[i].at - points[i - 1].at;
                on += way.magnitude;
                if (on < next) continue;
                next = on + 5.5f;
                var side = new Vector3(way.z, 0f, -way.x).normalized * (turn++ % 2 == 0 ? 1f : -1f);
                if (Wall(points[i].at + Vector3.up * Mathf.Min(1.45f, points[i].high * 0.6f), side, 4f, out var at)) yield return at;
            }
        }
    }

    static IEnumerable<List<Vector3>> Cords()
    {
        foreach (var (name, from, to) in new[] { ("the low arch", 0.12f, 1f), ("the breathing crack", 0f, 1f) })
        {
            var points = Net.Named(name).points;
            var cord = new List<Vector3>();
            for (int i = Mathf.Max(1, (int)(points.Length * from)); i < points.Length * to; i++)
            {
                var way = (points[i].at - points[i - 1].at).normalized;
                for (int k = 0; k < 4; k++)
                {
                    var high = Vector3.Lerp(points[i - 1].at, points[i].at, k / 4f) + Vector3.up * Mathf.Min(0.85f + 0.12f * GorgeNoise.Along((i + k / 4f) * 0.7f, 81), points[i].high * 0.55f);
                    if (Wall(high, new Vector3(way.z, 0f, -way.x), 4f, out var at)) cord.Add(at - new Vector3(way.z, 0f, -way.x) * 0.05f);
                }
            }
            yield return cord;
        }
    }

    static IEnumerable<string> Rungs()
    {
        foreach (var h in Net.holds.Where(h => h.from.x > 200f && !h.rope))
        {
            int n = Mathf.RoundToInt(h.Length / 0.36f);
            var side = Vector3.Cross(Vector3.up, h.outward).normalized;
            for (int i = 0; i <= n; i++)
            {
                var on = Vector3.Lerp(h.from, h.to, i / (float)n) + side * (i % 2 == 0 ? 0.17f : -0.17f) + h.outward * 0.3f;
                if (Wall(on, -h.outward, 1.2f, out var at)) yield return $"[{V(at)},{V(h.outward)},{N(0.1f + 0.06f * GorgeNoise.Hash(i, 3, 1, 83))}]";
            }
        }
    }

    static string Water(string folder)
    {
        const float tile = 16f;
        const int cells = (int)(tile / Net_);
        var tiles = new ConcurrentBag<(float x, float z, float level, byte[] corners, byte[] ends)>();
        var asked = new HashSet<(int, int, int)>();
        foreach (string name in BlackRiver.Rivers)
            foreach (var p in Net.Named(name).points)
                for (int i = -2; i <= 2; i++)
                    for (int k = -2; k <= 2; k++) if (p.at.x < 334f) asked.Add((Mathf.FloorToInt(p.at.x / tile) + i, Mathf.FloorToInt(p.at.z / tile) + k, name == BlackRiver.FallPool ? 1 : 0));
        float[] starts = new float[BlackRiver.Rivers.Length];
        float sum = 0f;
        foreach (string name in BlackRiver.RightWay)
        {
            starts[run.ArmNamed(name)] = sum;
            if (name == "the bay") starts[run.ArmNamed(BlackRiver.Loud)] = 1000f + sum + run.LongOf(run.ArmNamed(name));
            sum += run.LongOf(run.ArmNamed(name));
        }
        Parallel.ForEach(asked, key =>
        {
            float x0 = key.Item1 * tile, z0 = key.Item2 * tile, about = key.Item3 == 1 ? BlackRiver.Pool : 0f;
            var place = new Dictionary<(int, int, int), int>();
            var corners = new MemoryStream();
            var writes = new BinaryWriter(corners);
            var ends = new List<ushort>();
            float mean = 0f;
            bool At(float x, float z, out RiverPlace here, out float level)
            {
                here = default;
                level = 0f;
                for (float y = key.Item3 == 1 ? BlackRiver.Pool : 4f; y >= (key.Item3 == 1 ? BlackRiver.Pool : 0f); y -= 1f)
                {
                    if (!run.At(x, y, z, out here)) continue;
                    level = run.Level(x, y, z);
                    return true;
                }
                return false;
            }
            int Corner(int i, int k, int arm)
            {
                if (place.TryGetValue((i, k, arm), out int n)) return n;
                float x = x0 + i * Net_, z = z0 + k * Net_;
                At(x, z, out var near, out float level);
                run.On(arm, x, z, out var here);
                var flow = run.Current(x, level, z);
                float over = Mathf.Abs(near.off) / near.half, white = run.White(x, level, z);
                foreach (var s in Net.stones)
                {
                    if (s.kind != CaveStoneKind.Block || Mathf.Abs(s.at.y - level) > s.half.y + 0.6f) continue;
                    float dx = x - s.at.x, dz = z - s.at.z, m = Mathf.Max(flow.magnitude, 0.01f), along = (dx * flow.x + dz * flow.y) / m, aside = Mathf.Abs(dx * flow.y - dz * flow.x) / m;
                    float wake = along > 0f ? along / (s.half.x * 5f) : -along / (s.half.x * 1.8f);
                    white = Mathf.Max(white, Mathf.Clamp01(m - 0.5f) * Mathf.Clamp01(1.25f - Mathf.Sqrt(wake * wake + aside * aside / (s.half.x * s.half.x * 2.2f))));
                }
                float bed = 0f;
                while (bed < 4f && rock.Air(x, level - bed, z) > 0.02f) bed += 0.2f;
                float wall = Mathf.Min(rock.Air(x, level, z), 2f);
                writes.Write(x);
                writes.Write(level);
                writes.Write(z);
                writes.Write(Mathf.Clamp(here.off, -60f, 60f));
                writes.Write(starts[arm] + here.along);
                writes.Write(flow.x);
                writes.Write(flow.y);
                writes.Write((byte)Mathf.RoundToInt(255f * white));
                writes.Write((byte)Mathf.RoundToInt(255f * Mathf.Clamp01(bed / 4f)));
                writes.Write((byte)Mathf.RoundToInt(255f * Mathf.Sqrt(Mathf.Clamp01(x > 0f ? 0f : Day(new Vector3(x, level + 0.1f, z), Vector3.up)))));
                writes.Write((byte)Mathf.RoundToInt(255f * Mathf.Clamp01(wall * 0.5f)));
                return place[(i, k, arm)] = place.Count;
            }
            for (int k = 0; k < cells; k++)
                for (int i = 0; i < cells; i++)
                {
                    float x = x0 + (i + 0.5f) * Net_, z = z0 + (k + 0.5f) * Net_;
                    if (!At(x, z, out var here, out float level)) continue;
                    if (x > 329f || here.passage == run.ArmNamed(BlackRiver.Loud) && here.along > run.LongOf(here.passage) - 0.7f || Mathf.Abs(here.off) > 60f || rock.Air(x, level, z) < -0.45f && rock.Air(x + 0.4f, level, z) < 0f && rock.Air(x - 0.4f, level, z) < 0f && rock.Air(x, level, z + 0.4f) < 0f && rock.Air(x, level, z - 0.4f) < 0f) continue;
                    if (level < -4f != (key.Item3 == 1)) continue;
                    mean = level;
                    int a = Corner(i, k, here.passage), b = Corner(i + 1, k, here.passage), c = Corner(i, k + 1, here.passage), d = Corner(i + 1, k + 1, here.passage);
                    foreach (int e in new[] { a, c, b, b, c, d }) ends.Add((ushort)e);
                }
            if (ends.Count > 0) tiles.Add((x0, z0, mean, corners.ToArray(), ends.SelectMany(BitConverter.GetBytes).ToArray()));
        });
        var list = new StringBuilder("[");
        using var to = File.Create(Path.Combine(folder, "river.bin"));
        foreach (var t in tiles.OrderBy(t => t.x).ThenBy(t => t.z))
        {
            list.Append(list.Length > 1 ? "," : "").Append($"[{N(t.x)},{N(t.level)},{N(t.z)},{t.corners.Length / 32},{t.ends.Length / 2}]");
            to.Write(t.corners);
            to.Write(t.ends);
        }
        Console.WriteLine($"river: {tiles.Count} squares, {tiles.Sum(t => t.corners.Length) / 32} corners");
        return $"{{\"tile\":{N(tile)},\"squares\":{list}]}}";
    }

    static IEnumerable<string> Waters()
    {
        foreach (var pool in Net.pools.Where(p => p.name == "still"))
        {
            var rows = new List<string>();
            for (float z = pool.south; z < pool.north; z += 0.5f)
            {
                float open = float.NaN;
                for (float x = pool.west; x <= pool.east + 0.5f; x += 0.5f)
                {
                    bool here = x < pool.east && (rock.Air(x, pool.level, z) > -0.5f || rock.Air(x + 0.5f, pool.level, z + 0.5f) > -0.5f);
                    if (here && float.IsNaN(open)) open = x;
                    if (here || float.IsNaN(open)) continue;
                    rows.Add($"[{N(open)},{N(z)},{N(x)},{N(z + 0.5f)}]");
                    open = float.NaN;
                }
            }
            yield return $"{{\"name\":\"{pool.name}\",\"level\":{N(pool.level)},\"rows\":[{string.Join(",", rows)}]}}";
        }
        foreach (var p in Net.passages.Where(p => p.rill > 0f && OnFoot.Contains(p.name)))
        {
            var ribs = new List<string>();
            for (int i = 0; i < p.points.Length; i++)
            {
                var a = p.points[Mathf.Max(0, i - 1)].at;
                var b = p.points[Mathf.Min(p.points.Length - 1, i + 1)].at;
                var side = new Vector3(b.z - a.z, 0f, a.x - b.x).normalized * p.points[i].wide * 0.62f;
                var on = p.points[i].at + Vector3.up * p.rill;
                ribs.Add($"[{V(on - side)},{V(on + side)}]");
            }
            yield return $"{{\"name\":\"{p.name}\",\"ribs\":[{string.Join(",", ribs)}]}}";
        }
    }
}

// Lays the way in to the city in the cave out for its page: the rock's skin in chunks with how open, white, wet and lit by day or by the city's lamps each corner is, the water's levels, the marks on the walls, the cord, and what can be held. Usage: hollowmade <folder>.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class HollowMade
{
    const float Finest = Size / 84f, Fine = Size / 48f, Coarse = 0.2f;
    const float Size = 6.4f;
    const int Stride = 21;
    static readonly PassageRock rock = new(HollowWayIn.Make());
    static PassageNet Net => rock.net;

    sealed record Chunk(Vector3 Lo, byte[] Corners, int Count, int Quads, int Cells, float Day, float Glow);

    static string N(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    static string V(Vector3 v) => $"[{N(v.x)},{N(v.y)},{N(v.z)}]";

    public static int Main(string[] args)
    {
        Directory.CreateDirectory(args[0]);
        var keys = new HashSet<(int, int, int)>();
        foreach (var p in Net.passages)
            foreach (var q in p.points)
            {
                float w = q.wide * 0.9f + 1.2f;
                Take(keys, q.at - new Vector3(w, 1.5f, w), q.at + new Vector3(w, p.kind == PassageKind.Shaft ? 1.5f : q.high + 1f, w));
            }
        var fine = new HashSet<(int, int, int)>();
        foreach (var p in Net.passages)
            if (p.name != "sea cave" && p.name != "the mouth" && p.name != "the slit")
                foreach (var q in p.points) if (q.at.x < 311f) Take(fine, q.at - new Vector3(q.wide * 0.5f + 0.3f, 0.3f, q.wide * 0.5f + 0.3f), q.at + new Vector3(q.wide * 0.5f + 0.3f, p.kind == PassageKind.Shaft ? 0.3f : q.high, q.wide * 0.5f + 0.3f));
        var climbs = new HashSet<(int, int, int)>();
        foreach (var h in Net.holds) if (!h.rope) Take(climbs, Vector3.Min(h.from, h.to) - new Vector3(0.7f, 0.4f, 0.7f), Vector3.Max(h.from, h.to) + new Vector3(0.7f, 0f, 0.7f));
        foreach (var h in Net.halls) if (h.acrossX < 8f) Take(fine, h.at - new Vector3(h.acrossX, 0.5f, h.acrossZ), h.at + new Vector3(h.acrossX, h.high, h.acrossZ));
        foreach (var h in Net.halls) Take(keys, h.at - new Vector3(h.acrossX + 2f, 2.5f, h.acrossZ + 2f), h.at + new Vector3(h.acrossX + 2f, h.high + 3f, h.acrossZ + 2f));
        var made = new ConcurrentBag<Chunk>();
        keys.RemoveWhere(k => k.Item1 * Size < -14f || k.Item1 * Size > 318f || k.Item1 * Size > 306f && k.Item2 * Size > 34f || k.Item1 * Size > 313f && k.Item2 * Size > 30f);
        keys.RemoveWhere(k => k.Item2 * Size > 13f && k.Item1 * Size > 142f && k.Item1 * Size < 214f && k.Item3 * Size < 100f);
        Parallel.ForEach(keys, k => { if (Make(new Vector3(k.Item1, k.Item2, k.Item3) * Size, climbs.Contains(k) ? Finest : fine.Contains(k) ? Fine : Coarse) is { } c) made.Add(c); });
        var all = made.OrderBy(c => c.Lo.x).ThenBy(c => c.Lo.z).ThenBy(c => c.Lo.y).ToList();
        using (var skin = File.Create(Path.Combine(args[0], "skin.bin")))
            foreach (var c in all)
            {
                for (int at = 0; at < 7; at++) skin.Write(Enumerable.Range(0, c.Count).Select(i => c.Corners[i * Stride + at]).ToArray());
                for (int at = 7; at < Stride; at++) Told(skin, c.Corners, at, Stride);
            }
        var said = new StringBuilder($"{{\"size\":{N(Size)},\"chunks\":[");
        said.AppendJoin(",", all.Select(c => $"[{N(c.Lo.x)},{N(c.Lo.y)},{N(c.Lo.z)},{c.Count},{c.Quads},{c.Cells},{N(c.Day)},{N(c.Glow)}]"));
        said.Append($"],\"beds\":{{\"lowest\":{N(CaveBeds.Lowest)},\"all\":[").AppendJoin(",", Beds()).Append("]}");
        said.Append(",\"straws\":[").AppendJoin(",", Straws().Select(s => $"[{V(s.at)},{N(s.tall)}]"));
        said.Append("],\"soot\":[").AppendJoin(",", Soot().Select(s => $"[{N(s.at.x)},{N(s.at.y)},{N(s.at.z)},{N(Mathf.Atan2(s.onward.x, s.onward.z))}]"));
        said.Append("],\"cords\":[").AppendJoin(",", Cords().Select(c => $"[{string.Join(",", c.Select(V))}]"));
        said.Append("],\"line\":[").AppendJoin(",", DiveRope().Select(V));
        said.Append("],\"rungs\":[").AppendJoin(",", Rungs());
        said.Append("],\"marks\":[").AppendJoin(",", Net.marks.Select(m => $"{{\"mark\":\"{m.mark}\",\"at\":{V(Stand(m.at))}}}"));
        said.Append("],\"holds\":[").AppendJoin(",", Net.holds.Select(h => $"{{\"name\":\"{h.name}\",\"from\":{V(h.from)},\"to\":{V(h.to)},\"outward\":{V(h.outward)},\"rope\":{(h.rope ? 1 : 0)}}}"));
        said.Append("],\"water\":[").AppendJoin(",", Waters());
        said.Append("]}");
        File.WriteAllText(Path.Combine(args[0], "told.json"), said.ToString());
        Console.WriteLine($"{all.Count} chunks, {all.Sum(c => c.Count)} corners, {all.Sum(c => c.Quads) * 2} triangles");
        return 0;
    }

    static void Told(Stream to, byte[] from, int at, int every)
    {
        int n = from.Length / every, was = 0;
        var lows = new byte[n];
        for (int i = 0; i < n; i++)
        {
            int v = from[at + i * every], off = (sbyte)(v - was);
            int folded = off >= 0 ? off * 2 : -off * 2 - 1;
            lows[i] = (byte)folded;
            was = v;
        }
        to.Write(lows);
    }

    static byte Eighth(float v) => (byte)Mathf.Min(255, Mathf.RoundToInt(Mathf.Clamp01(v) * 32f) * 8);

    static void Take(HashSet<(int, int, int)> keys, Vector3 lo, Vector3 hi)
    {
        for (int i = Mathf.FloorToInt(lo.x / Size); i <= Mathf.FloorToInt(hi.x / Size); i++)
            for (int j = Mathf.FloorToInt(lo.y / Size); j <= Mathf.FloorToInt(hi.y / Size); j++)
                for (int k = Mathf.FloorToInt(lo.z / Size); k <= Mathf.FloorToInt(hi.z / Size); k++) keys.Add((i, j, k));
    }

    static Chunk Make(Vector3 lo, float cell)
    {
        var skin = CaveSkinned.Made(rock, lo, cell, Mathf.RoundToInt(Size / cell));
        if (skin.quads == 0) return null;
        var used = skin.used.OrderBy(i => i).ToList();
        int was = 0, m = Mathf.RoundToInt(Size / cell) + 4;
        var corners = new MemoryStream();
        var writes = new BinaryWriter(corners);
        float mostDay = 0f, mostGlow = 0f;
        foreach (int i in used)
        {
            var p = skin.at[i];
            var way = rock.Out(p.x, p.y, p.z, 0.09f);
            int gone = skin.cell[i] - was;
            was = skin.cell[i];
            writes.Write((byte)gone);
            writes.Write((byte)(gone >> 8));
            writes.Write((byte)(gone >> 16));
            var corner = new Vector3(was % m, was / m % m, was / m / m);
            for (int c = 0; c < 3; c++) writes.Write((byte)Mathf.RoundToInt(Mathf.Clamp01((p[c] - lo[c]) / cell + 1f - corner[c]) * 127f));
            writes.Write(skin.crossed[i]);
            var look = CaveLooks.At(rock, p, way);
            for (int c = 0; c < 3; c += 2) writes.Write((sbyte)(Mathf.RoundToInt(look.Flow[c] * 7f) * 18));
            for (int c = 0; c < 3; c++) writes.Write((sbyte)(Mathf.RoundToInt(way[c] * 31f) * 4));
            writes.Write(Eighth(Open(p, way)));
            float day = Day(p, way), glow = Glow(p, way);
            mostDay = Mathf.Max(mostDay, day);
            mostGlow = Mathf.Max(mostGlow, glow);
            writes.Write(Eighth(White(p, way)));
            writes.Write(Eighth(Wet(p)));
            writes.Write((byte)Mathf.RoundToInt(255f * Mathf.Sqrt(Mathf.Clamp01(day))));
            writes.Write((byte)Mathf.RoundToInt(255f * Mathf.Sqrt(Mathf.Clamp01(glow))));
            writes.Write(Eighth(look.Small));
            writes.Write(Eighth(look.Large));
            writes.Write(Eighth(look.Mud));
            writes.Write(Eighth(look.Worn));
        }
        if (used.Count > 60000) throw new Exception($"too many corners in the square at {lo}");
        return new Chunk(lo, corners.ToArray(), used.Count, skin.quads, m - 4, mostDay, mostGlow);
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

    static bool Sees(Vector3 from, Vector3 to)
    {
        var way = to - from;
        float far = way.magnitude, on = 0.25f;
        way /= far;
        while (on < far)
        {
            var q = from + way * on;
            float air = rock.Air(q.x, q.y, q.z);
            if (q.x < -8f || q.x > 316f) return true;
            if (air < 0.01f) return false;
            on += Mathf.Max(air * 0.8f, 0.12f);
        }
        return true;
    }

    static float From(Vector3 p, Vector3 way, Vector3 light, float strong)
    {
        var to = light - p;
        float far2 = to.sqrMagnitude, faces = Vector3.Dot(to, way) / Mathf.Sqrt(far2);
        return faces <= 0.02f || !Sees(p + way * 0.15f, light) ? 0f : strong * faces / (far2 + 4f);
    }

    static float Day(Vector3 p, Vector3 way)
    {
        if (p.x > 72f) return 0f;
        float sum = 0f, drowned = p.y < 0f ? Mathf.Exp(p.y * 0.16f) : 1f;
        if (p.x < 30f)
        {
            for (int j = 0; j < 3; j++)
                for (int k = 0; k < 3; k++) sum += From(p, way, new Vector3(-14f, 1.2f + 3f * j, -8f + 5f * k), 22f);
            sum += 0.05f * Mathf.Clamp01(1.1f - p.x / 26f) + 0.02f * Mathf.Exp(-Mathf.Max(0f, p.x - 22f) / 2.4f);
        }
        if (p.x > 34f)
        {
            foreach (var at in new[] { new Vector3(51f, 9.6f, 4f), new Vector3(50.4f, 12.5f, 4.8f) }) sum += From(p, way, at, 3.2f);
            float off = Vector3.Distance(p, new Vector3(52f, 5f, 3f));
            sum += 0.012f * Mathf.Exp(-Mathf.Max(0f, off - 8f) / 3.4f);
        }
        return sum * drowned;
    }

    static float Glow(Vector3 p, Vector3 way)
    {
        float sum = 0f;
        if (p.x > 20f && p.x < 46f && p.y < 0.6f)
        {
            foreach (var (at, strong) in new[] { (new Vector3(28.6f, -3.2f, 1.3f), 1.1f), (new Vector3(31.8f, -2.4f, 2.1f), 1.8f), (new Vector3(36f, -3.4f, 1.6f), 1.1f), (new Vector3(41.8f, -2.2f, 0.6f), 2.2f) }) sum += From(p, way, at, strong);
            return Mathf.Min(sum, 0.3f);
        }
        if (p.x < 268f) return 0f;
        if (p.x > 284f)
            for (int k = 0; k < 5; k++) sum += From(p, way, new Vector3(322f, 24f + 3f * (k % 3), 34f + 8f * k), 9f);
        return Mathf.Min(sum, 0.16f) + 0.14f * Mathf.Exp(-Mathf.Max(0f, 306f - p.x) / 7.5f) * (0.55f + 0.45f * Mathf.Clamp01(way.x + 0.5f));
    }

    static float White(Vector3 p, Vector3 way)
    {
        float most = 0f;
        foreach (var s in Net.stones)
        {
            if (s.kind == CaveStoneKind.Block) continue;
            float flat = new Vector2(p.x - s.at.x, p.z - s.at.z).magnitude, lo = s.kind == CaveStoneKind.Hanging ? s.at.y - s.half.y : s.at.y, hi = s.kind == CaveStoneKind.Hanging ? s.at.y : s.at.y + s.half.y;
            if (p.y < lo - 0.6f || p.y > hi + 0.6f) continue;
            most = Mathf.Max(most, Mathf.Clamp01(1.25f - (flat - s.half.x) / (0.22f + s.half.x)));
        }
        float runs = Mathf.Clamp01(GorgeNoise.At(p.x / 3.2f, p.y / 14f, p.z / 3.2f, 71) * 2.4f - 1f) * Mathf.Clamp01(1.2f - Mathf.Abs(way.y) * 1.4f);
        string place = rock.PlaceAt(p.x, p.y, p.z);
        if (place == "the still pool") most = Mathf.Max(most, 0.75f);
        if (place is "sea cave" or "the dive") runs = 0f;
        return Mathf.Clamp01(Mathf.Max(most, runs * 0.8f));
    }

    static float Wet(Vector3 p)
    {
        float wet = 0.35f + 0.65f * Mathf.Clamp01(GorgeNoise.At(p.x / 2.6f, p.y / 7f, p.z / 2.6f, 72) * 1.6f);
        if (p.y > 1f && p.y < 15f && Vector2.Distance(new Vector2(p.x, p.z), new Vector2(252.7f, 55.2f)) < 0.75f || p.y > 8f && p.y < 16f && Vector2.Distance(new Vector2(p.x, p.z), new Vector2(254.4f, 57.4f)) < 0.7f) wet = 1f;
        float water = rock.WaterAt(p.x, p.y + 0.1f, p.z);
        if (water > PassageRock.Dry) wet = Mathf.Max(wet, Mathf.Clamp01(1.3f - (p.y - water) / 0.5f));
        return wet;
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

    static IEnumerable<string> Beds()
    {
        for (int bed = CaveBeds.At(CaveBeds.Lowest, Net.seed); CaveBeds.Under(bed, Net.seed) < CaveBeds.Highest; bed++)
            yield return $"[{N(CaveBeds.Under(bed, Net.seed))},{N(CaveBeds.Tone(bed, Net.seed))},{(CaveBeds.Parts(bed, Net.seed) ? 1 : 0)},{N(CaveBeds.Own(bed, Net.seed))}]";
    }

    static IEnumerable<(Vector3 at, float tall)> Straws()
    {
        foreach (var (x, z, y, round, many) in Drips)
            for (int i = 0; i < many; i++)
            {
                float a = GorgeNoise.Hash(i, 1, (int)x, 90) * 2f - 1f, b = GorgeNoise.Hash(i, 2, (int)x, 90) * 2f - 1f, c = GorgeNoise.Hash(i, 3, (int)x, 90);
                if (a * a + b * b < 1f && Wall(new Vector3(x + a * round, y, z + b * round), Vector3.up, 12f, out var at) && rock.Out(at.x, at.y, at.z, 0.06f).y < -0.55f) yield return (at, 0.05f + 0.42f * c * c);
            }
    }

    static readonly (float x, float z, float y, float round, int many)[] Drips =
    {
        (52.5f, 1f, 4f, 2.2f, 60), (98f, 51.4f, 10.4f, 1.4f, 26), (112f, 59.6f, 10.2f, 1.1f, 22), (135.2f, 58.4f, 10.4f, 1.5f, 30), (147f, 63f, 2.8f, 1f, 18), (212f, 84f, 2.6f, 3.2f, 70), (236f, 77f, 2.1f, 0.6f, 10),
        (229f, 104f, 3.4f, 1.1f, 24), (262f, 117f, 4.8f, 1f, 26), (273f, 117f, 6.4f, 1f, 22), (246f, 152f, 2f, 8f, 260), (181f, 159f, 12f, 4f, 40), (255.7f, 56.2f, 16f, 1.3f, 24), (299f, 44.5f, 30.8f, 1f, 12),
    };

    static IEnumerable<(Vector3 at, Vector3 onward)> Soot()
    {
        foreach (string name in new[] { "the canyon", "the squeeze", "under the pit", "the low arch", "the breathing crack" })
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
                if (Wall(points[i].at + Vector3.up * Mathf.Min(1.45f, points[i].high * 0.6f), side, 4f, out var at)) yield return (at, way);
            }
        }
        foreach (var from in new[] { new Vector3(214.5f, 2f, 81.4f) }) if (Wall(from, new Vector3(0.75f, 0f, -0.66f), 5f, out var at)) yield return (at, new Vector3(0.66f, 0f, -0.75f));
    }

    static IEnumerable<List<Vector3>> Cords()
    {
        foreach (var (name, from, to) in new[] { ("the canyon", 0.55f, 1f), ("the squeeze", 0f, 1f), ("under the pit", 0f, 1f), ("the low arch", 0f, 1f), ("the breathing crack", 0f, 1f) })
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
        var black = new List<Vector3>();
        var rill = Net.Named("the rill").points;
        for (int i = 0; i < 15; i++) black.Add(Stand(rill[i].at + new Vector3(0.2f, 0.4f, 1.6f + 0.3f * GorgeNoise.Along(i * 0.6f, 82))) + Vector3.up * 0.03f);
        yield return black;
        yield return new[] { (208.6f, 81.9f), (209.6f, 81.3f), (210.8f, 81.6f), (212f, 81.2f), (213.2f, 81.5f), (214.4f, 81f), (215.6f, 81.3f), (216.6f, 80.9f) }.Select(p => Stand(new Vector3(p.Item1, 1f, p.Item2)) + Vector3.up * 0.03f).ToList();
    }

    static IEnumerable<Vector3> DiveRope()
    {
        yield return new Vector3(16.6f, 1.9f, -2.7f);
        yield return new Vector3(17.6f, 1.05f, -2f);
        var bottom = new List<Vector3> { new(19.4f, 0.4f, -1f), new(21f, -1f, -0.7f), new(23f, -2f, -0.5f) };
        foreach (var p in Net.Named("the dive").points) bottom.Add(p.at + new Vector3(0f, 0.6f, -0.35f));
        bottom.Add(new Vector3(43.6f, -1.6f, 0.4f));
        bottom.Add(new Vector3(46f, 0.2f, 0.3f));
        bottom.Add(new Vector3(48.4f, 1.2f, 0.2f));
        foreach (var p in bottom) yield return Stand(p - Vector3.up * 0.9f) is var on && Vector3.Distance(on, p) < 3.5f ? on + Vector3.up * 0.05f : p;
    }

    static IEnumerable<string> Rungs()
    {
        foreach (var h in Net.holds)
        {
            if (h.rope) continue;
            int n = Mathf.RoundToInt(h.Length / 0.36f);
            var side = Vector3.Cross(Vector3.up, h.outward).normalized;
            for (int i = 0; i <= n; i++)
            {
                var on = Vector3.Lerp(h.from, h.to, i / (float)n) + side * (i % 2 == 0 ? 0.17f : -0.17f) + h.outward * 0.3f;
                yield return $"[{V(Wall(on, -h.outward, 1.2f, out var at) ? at : on - h.outward * 0.3f)},{V(h.outward)},{N(0.1f + 0.06f * GorgeNoise.Hash(i, 3, 1, 83))}]";
            }
        }
    }

    static IEnumerable<string> Waters()
    {
        foreach (var pool in Net.pools)
        {
            const float step = 0.5f;
            var rows = new List<string>();
            for (float z = pool.south; z < pool.north; z += step)
            {
                float open = float.NaN;
                for (float x = Mathf.Max(pool.west, -14f); x <= pool.east + step; x += step)
                {
                    bool here = x < pool.east && (rock.Air(x, pool.level, z) > -0.5f || rock.Air(x + step, pool.level, z + step) > -0.5f);
                    if (here && float.IsNaN(open)) open = x;
                    if (here || float.IsNaN(open)) continue;
                    rows.Add($"[{N(open)},{N(z)},{N(x)},{N(z + step)}]");
                    open = float.NaN;
                }
            }
            yield return $"{{\"name\":\"{pool.name}\",\"level\":{N(pool.level)},\"rows\":[{string.Join(",", rows)}]}}";
        }
        foreach (var p in Net.passages.Where(p => p.rill > 0f))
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

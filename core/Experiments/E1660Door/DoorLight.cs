// The whole ring's skin made light and kept (#1660): each square's skin closed up in its flat faces with its edges held, the squares joined, then closed up again to one error after another, each fineness shared out among cubes 48 m wide, every new face given the look most of the old faces under it had; and all of it written as DoorRock reads it.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class DoorLight
{
    const int FarFaces = 19500, CoarseFaces = 31500, MostFaces = 4100;
    const float FeetError = 0.2f, ColumnsError = 0.23f, CoastError = 0.15f, CoastNear = 6.4f, CoastFar = 1.9f, TangleEased = 3f, MostError = 0.6f, UnderFoot = 18f, UnderFootEased = 0.35f, StubsUnder = 14f;

    readonly (Vector3[] at, int[] tris) feet;
    readonly byte[] feetLook;
    public readonly List<(Vector3[] at, int[] tris, byte[] look)> levels = new();
    readonly Dictionary<(int, int, int), List<int>> near = new();
    readonly List<Vector3> middles = new();
    readonly List<Vector3> ways = new();
    readonly List<byte> looks = new();
    readonly List<byte[]> opens = new();

    public DoorLight(IReadOnlyList<DoorPiece> pieces, IReadOnlyList<DoorPiece> plain, IReadOnlyList<DoorPiece> broad, Action<string> say, Func<Vector3, bool> grounded = null)
    {
        this.grounded = grounded;
        foreach (var p in pieces)
            for (int t = 0; t < p.look.Length; t++)
            {
                Vector3 a = p.at[p.tris[3 * t]], b = p.at[p.tris[3 * t + 1]], c = p.at[p.tris[3 * t + 2]], m = (a + b + c) / 3f;
                var cell = Cell(m);
                if (!near.TryGetValue(cell, out var list)) near[cell] = list = new List<int>();
                list.Add(middles.Count);
                middles.Add(m);
                ways.Add(Vector3.Cross(b - a, c - a).normalized);
                looks.Add(p.look[t]);
            }
        var skin = Joined(pieces, CoastNear, say);
        skin.Crumbs(0.8f);
        skin.Down(DoorRock.Errors[0]);
        Taken(Fit(skin, say), 0, say);
        skin.Down(FeetError);
        feet = skin.Now();
        feetLook = Looked(feet.at, feet.tris, 1);
        skin = Joined(plain, CoastFar, say);
        Taken(skin, 1, say);
        skin = Joined(broad, CoastFar, say);
        for (int k = 2; k < DoorRock.Errors.Length; k++) Taken(skin, k, say);
    }

    void Taken(LightSkin skin, int k, Action<string> say)
    {
        if (k == DoorRock.Levels) skin = new LightSkin(skin.Now().at, skin.Now().tris);
        skin.Crumbs(k == 0 ? 0.8f : DoorRock.Errors[k] * 3f);
        skin.Down(DoorRock.Errors[k], k == DoorRock.Levels ? FarFaces : 0);
        if (k == DoorRock.Levels) skin.Down(3f * DoorRock.Errors[k], FarFaces);
        if (k == DoorRock.Levels - 1) skin.Down(1.8f * DoorRock.Errors[k], CoarseFaces);
        var (some, own) = Rounded(skin.Now());
        if (k < 2) lit = new Rays(some.ToList(), own.ToList(), new List<int>(new int[own.Length / 3]));
        levels.Add((some, own, Looked(some, own, k)));
        opens.Add(Open(some, own, DoorRock.Errors[k]));
        say($"to {DoorRock.Errors[k]} m: {own.Length / 3} faces");
    }

    static LightSkin Fit(LightSkin skin, Action<string> say)
    {
        for (float error = 0.24f; ; error *= 1.2f)
        {
            var (at, tris) = skin.Now();
            var faces = new Dictionary<(int, int, int), int>();
            for (int t = 0; t < tris.Length; t += 3)
            {
                var cube = CubeOf((at[tris[t]] + at[tris[t + 1]] + at[tris[t + 2]]) / 3f);
                faces[cube] = faces.GetValueOrDefault(cube) + 1;
            }
            int heavy = faces.Values.Count(n => n > MostFaces);
            if (heavy == 0 || error > MostError) return skin;
            say($"{heavy} cubes of more than {MostFaces} faces made lighter, to {error:0.00} m");
            skin = new LightSkin(at, tris, null, DoorRock.Cube, DoorRock.Under, p => faces.GetValueOrDefault(CubeOf(p)) > MostFaces ? 1f : 1e-6f);
            skin.Down(error);
        }
    }

    static (int, int, int) CubeOf(Vector3 p) => (Mathf.FloorToInt(p.x / DoorRock.Cube), Mathf.FloorToInt((p.y + DoorRock.Under) / DoorRock.Cube), Mathf.FloorToInt(p.z / DoorRock.Cube));

    static float Eased(Vector3 p) => p.y < UnderFoot ? UnderFootEased : RockColumns.FrameAt(p).set == ColumnSet.Tangle ? TangleEased : 1f;

    static HashSet<(int a, int b)> Open(IReadOnlyList<int> tris)
    {
        var once = new HashSet<(int a, int b)>();
        for (int c = 0; c < tris.Count; c++)
        {
            int a = tris[c], b = tris[c - c % 3 + (c + 1) % 3];
            if (!once.Remove((b, a))) once.Add((a, b));
        }
        return once;
    }

    static bool[] Border(int points, IReadOnlyList<int> tris)
    {
        var border = new bool[points];
        foreach (var (a, b) in Open(tris)) border[a] = border[b] = true;
        return border;
    }

    const float Meets = 1f / 32f;

    static int Met(Dictionary<(int, int, int), List<int>> borders, List<Vector3> points, Vector3 p)
    {
        (int x, int y, int z) CellAt(float by) => (Mathf.FloorToInt(p.x / (2f * Meets) + by), Mathf.FloorToInt(p.y / (2f * Meets) + by), Mathf.FloorToInt(p.z / (2f * Meets) + by));
        var from = CellAt(-0.5f);
        int nearest = -1;
        float least = Meets * Meets;
        for (int k = 0; k < 8; k++)
            if (borders.TryGetValue((from.x + (k & 1), from.y + (k >> 1 & 1), from.z + (k >> 2)), out var near))
                foreach (int v in near)
                    if ((points[v] - p).sqrMagnitude is var off && off < least) (nearest, least) = (v, off);
        if (nearest >= 0) return nearest;
        var cell = CellAt(0f);
        if (!borders.TryGetValue(cell, out var mine)) borders[cell] = mine = new List<int>(1);
        mine.Add(points.Count);
        return points.Count;
    }

    LightSkin Joined(IReadOnlyList<DoorPiece> pieces, float coast, Action<string> say)
    {
        var first = new (Vector3[] at, int[] tris)[pieces.Count];
        Parallel.For(0, pieces.Count, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
        {
            var p = pieces[k];
            var edge = Border(p.at.Length, p.tris);
            var light = new LightSkin(p.at, p.tris, v => edge[v], eased: p.fine ? Eased : null);
            light.Down(p.fine ? ColumnsError : CoastError);
            first[k] = light.Now();
        });
        var points = new List<Vector3>();
        var faces = new List<int>();
        var borders = new Dictionary<(int, int, int), List<int>>();
        foreach (var (some, own) in first)
        {
            var to = new int[some.Length];
            var border = Border(some.Length, own);
            for (int v = 0; v < some.Length; v++)
            {
                to[v] = border[v] ? Met(borders, points, some[v]) : points.Count;
                if (to[v] == points.Count) points.Add(some[v]);
            }
            for (int t = 0; t < own.Length; t += 3)
            {
                int a = to[own[t]], b = to[own[t + 1]], c = to[own[t + 2]];
                if (a == b || b == c || c == a) continue;
                faces.Add(a);
                faces.Add(b);
                faces.Add(c);
            }
        }
        say($"{Open(faces).Count(e => points[e.a].y > 0f && points[e.b].y > 0f)} edges open over the sea where the squares meet");
        var held = Footed(points, faces, out int hanging, out int shut, grounded);
        say($"{hanging} bodies that hung in the air and {shut} hollows shut in the stone taken out, {(faces.Count - held.Length) / 3} faces");
        var (at, tris) = LightSkin.Split(points.ToArray(), held, DoorRock.Cube, DoorRock.Under);
        say($"squares closed up and joined: {pieces.Sum(p => (long)p.look.Length)} faces to {tris.Length / 3}");
        return new LightSkin(at, tris, null, DoorRock.Cube, DoorRock.Under, p => DoorBody.Touches(p.x, p.z, p.x, p.z) ? 1f : coast);
    }

    (Vector3[] at, int[] tris) Rounded((Vector3[] at, int[] tris) s)
    {
        var index = new Dictionary<(int, int, int), int>();
        var some = new List<Vector3>();
        var to = Array.ConvertAll(s.at, p =>
        {
            var key = (Mathf.RoundToInt(p.x / DoorRock.Unit), Mathf.RoundToInt(p.y / DoorRock.Unit), Mathf.RoundToInt(p.z / DoorRock.Unit));
            if (!index.TryGetValue(key, out int k))
            {
                index[key] = k = some.Count;
                some.Add(new Vector3(key.Item1, key.Item2, key.Item3) * DoorRock.Unit);
            }
            return k;
        });
        var own = new List<int>();
        for (int t = 0; t < s.tris.Length; t += 3)
        {
            int a = to[s.tris[t]], b = to[s.tris[t + 1]], c = to[s.tris[t + 2]];
            if (a != b && b != c && c != a) own.AddRange(new[] { a, b, c });
        }
        return (some.ToArray(), Footed(some, own, out _, out _, grounded));
    }

    public static int[] Footed(IReadOnlyList<Vector3> at, IReadOnlyList<int> tris, out int hanging, out int shut, Func<Vector3, bool> grounded = null)
    {
        var up = Enumerable.Range(0, at.Count).ToArray();
        int Top(int k)
        {
            while (up[k] != k) k = up[k] = up[up[k]];
            return k;
        }
        var once = new HashSet<(int, int)>();
        for (int c = 0; c < tris.Count; c++)
        {
            int a = tris[c], b = tris[c - c % 3 + (c + 1) % 3];
            if (!once.Remove((b, a))) once.Add((a, b));
            up[Top(a)] = Top(b);
        }
        var stands = new HashSet<int>();
        foreach (var (a, _) in once)
            if (grounded == null || grounded(at[a])) stands.Add(Top(a));
        for (int k = 0; k < at.Count; k++)
            if (at[k].y < 2f) stands.Add(Top(k));
        var bodies = new Dictionary<int, double>();
        var kept = new List<int>(tris.Count);
        for (int t = 0; t < tris.Count; t += 3)
        {
            int body = Top(tris[t]);
            if (stands.Contains(body))
            {
                for (int k = 0; k < 3; k++) kept.Add(tris[t + k]);
                continue;
            }
            var from = at[body];
            bodies.TryGetValue(body, out double volume);
            bodies[body] = volume + Vector3.Dot(at[tris[t]] - from, Vector3.Cross(at[tris[t + 1]] - from, at[tris[t + 2]] - from));
        }
        hanging = bodies.Values.Count(v => v > 0);
        shut = bodies.Count - hanging;
        return kept.ToArray();
    }

    Rays lit;
    readonly Func<Vector3, bool> grounded;

    byte[] Open(Vector3[] some, int[] own, float error)
    {
        var n = new Vector3[some.Length];
        for (int t = 0; t < own.Length; t += 3)
        {
            var way = Vector3.Cross(some[own[t + 1]] - some[own[t]], some[own[t + 2]] - some[own[t]]);
            for (int k = 0; k < 3; k++) n[own[t + k]] += way;
        }
        var open = new byte[some.Length];
        Parallel.For(0, some.Length, v =>
        {
            const int Ways = 28;
            const float Reach = 15f;
            var up = n[v].sqrMagnitude > 0f ? n[v].normalized : Vector3.up;
            var from = some[v] + up * (0.06f + 0.7f * error);
            float sum = 0f, all = 0f;
            for (int k = 0; k < Ways; k++)
            {
                float y = 1f - 2f * (k + 0.5f) / Ways, a = k * 2.39996f + v * 0.7f, r = Mathf.Sqrt(1f - y * y);
                var way = new Vector3(r * Mathf.Cos(a), y, r * Mathf.Sin(a));
                float facing = Vector3.Dot(way, up);
                if (facing < 0.05f) continue;
                float weight = facing * (0.65f + 0.35f * y), far = Reach;
                all += weight;
                sum += lit.Hit(from, way, ref far) < 0 ? weight : weight * 0.75f * far / Reach;
            }
            float lies = all > 0f ? sum / all : 1f;
            open[v] = (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(Mathf.Lerp(lies, 0.8f, 0.55f * Mathf.Clamp01((error - 0.2f) / 1.2f))));
        });
        return open;
    }

    static (int, int, int) Cell(Vector3 p) => (Mathf.FloorToInt(p.x / 2f), Mathf.FloorToInt(p.y / 2f), Mathf.FloorToInt(p.z / 2f));

    byte[] Looked(Vector3[] some, int[] own, int level)
    {
        var seen = new byte[own.Length / 3];
        Parallel.For(0, seen.Length, t =>
        {
            Vector3 a = some[own[3 * t]], b = some[own[3 * t + 1]], c = some[own[3 * t + 2]], n = Vector3.Cross(b - a, c - a).normalized;
            Span<int> votes = stackalloc int[256];
            votes.Clear();
            for (int s = 0; s < 4; s++)
            {
                var p = s == 0 ? (a + b + c) / 3f : s == 1 ? a * 0.6f + (b + c) * 0.2f : s == 2 ? b * 0.6f + (a + c) * 0.2f : c * 0.6f + (a + b) * 0.2f;
                float least = float.MaxValue;
                int best = -1;
                for (int reach = 1; reach < 4 && best < 0; reach++)
                {
                    var (i, j, k) = Cell(p);
                    for (int x = i - reach; x <= i + reach; x++)
                        for (int y = j - reach; y <= j + reach; y++)
                            for (int z = k - reach; z <= k + reach; z++)
                                if (near.TryGetValue((x, y, z), out var list))
                                    foreach (int o in list)
                                    {
                                        float d = (middles[o] - p).sqrMagnitude + 3f * (1f - Vector3.Dot(ways[o], n));
                                        if (d >= least) continue;
                                        least = d;
                                        best = o;
                                    }
                }
                if (best >= 0) votes[looks[best]] += s == 0 ? 3 : 2;
            }
            int most = 0;
            for (int k = 1; k < 256; k++)
                if (votes[k] > votes[most]) most = k;
            seen[t] = (byte)(level < 2 ? most : most & ~28 | ((most >> 2 & 7) + 7) / 4 << 2);
        });
        return seen;
    }

    public static Quaternion Kept(Quaternion q)
    {
        float x = Mathf.RoundToInt(q.x * 127f), y = Mathf.RoundToInt(q.y * 127f), z = Mathf.RoundToInt(q.z * 127f), w = Mathf.RoundToInt(q.w * 127f), l = Mathf.Sqrt(x * x + y * y + z * z + w * w);
        return new Quaternion(x / l, y / l, z / l, w / l);
    }

    static void Whole(BinaryWriter w, uint v)
    {
        while (v > 127)
        {
            w.Write((byte)(v & 127 | 128));
            v >>= 7;
        }
        w.Write((byte)v);
    }

    public static void Skin(BinaryWriter w, Vector3[] at, byte[] open, List<int> corners, List<byte> look)
    {
        var index = new Dictionary<(int, int, int), int>();
        var some = new List<(int x, int y, int z)>();
        var opens = new List<byte>();
        var backs = new List<uint>();
        var looks = new List<byte>();
        Span<(int, int, int)> p = stackalloc (int, int, int)[3];
        for (int t = 0; t < look.Count; t++)
        {
            for (int k = 0; k < 3; k++)
            {
                var v = at[corners[3 * t + k]] / DoorRock.Unit;
                p[k] = (Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y), Mathf.RoundToInt(v.z));
            }
            if (p[0] == p[1] || p[1] == p[2] || p[2] == p[0]) continue;
            for (int k = 0; k < 3; k++)
            {
                if (!index.TryGetValue(p[k], out int i))
                {
                    backs.Add(0);
                    index[p[k]] = some.Count;
                    some.Add(p[k]);
                    opens.Add((byte)(open[corners[3 * t + k]] & 0xf0 | open[corners[3 * t + k]] >> 4));
                }
                else backs.Add((uint)(some.Count - i));
            }
            looks.Add(look[t]);
        }
        Whole(w, (uint)some.Count);
        Whole(w, (uint)looks.Count);
        for (int a = 0; a < 3; a++)
        {
            int was = 0;
            foreach (var (x, y, z) in some)
            {
                int v = a == 0 ? x : a == 1 ? y : z, d = v - was;
                Whole(w, (uint)(d << 1 ^ d >> 31));
                was = v;
            }
        }
        foreach (uint b in backs) Whole(w, b);
        w.Write(looks.ToArray());
        w.Write(opens.ToArray());
    }

    void Standing(BinaryWriter w, (List<int> corners, List<byte> look) walked, (List<int> corners, List<byte> look) stubs)
    {
        var at = new List<Vector3>();
        var corners = new List<int>();
        var look = new List<byte>();
        foreach (var (some, from) in new[] { (walked, levels[1].at), (stubs, feet.at) })
        {
            if (some.look == null) continue;
            foreach (int c in some.corners)
            {
                corners.Add(at.Count);
                at.Add(from[c]);
            }
            look.AddRange(some.look);
        }
        Skin(w, at.ToArray(), new byte[at.Count], corners, look);
    }

    static Dictionary<(int, int, int), (List<int> corners, List<byte> look)> Shared((Vector3[] at, int[] tris, byte[] look) s, Func<Vector3, bool> kept = null)
    {
        var cubes = new Dictionary<(int, int, int), (List<int>, List<byte>)>();
        for (int t = 0; t < s.look.Length; t++)
        {
            var m = (s.at[s.tris[3 * t]] + s.at[s.tris[3 * t + 1]] + s.at[s.tris[3 * t + 2]]) / 3f;
            if (kept != null && !kept(m)) continue;
            var key = CubeOf(m);
            if (!cubes.TryGetValue(key, out var c)) cubes[key] = c = (new List<int>(), new List<byte>());
            for (int k = 0; k < 3; k++) c.Item1.Add(s.tris[3 * t + k]);
            c.Item2.Add(s.look[t]);
        }
        return cubes;
    }

    public static void Scars(BinaryWriter w, IReadOnlyList<FreshScar> scars)
    {
        w.Write((byte)scars.Count);
        foreach (var f in scars)
        {
            w.Write(f.key);
            foreach (var v in new[] { f.middle, f.foot, f.outward })
            {
                w.Write(v.x);
                w.Write(v.y);
                w.Write(v.z);
            }
            w.Write(f.wide);
            w.Write(f.tall);
            w.Write(f.deep);
        }
    }

    public byte[] Packed(DoorBig big, IEnumerable<RockPiece> stones, IReadOnlyList<FreshScar> scars)
    {
        using var all = new MemoryStream();
        using (var w = new BinaryWriter(all, System.Text.Encoding.UTF8, true))
        {
            w.Write(DoorRock.Magic);
            var shared = levels.Take(DoorRock.Levels).Select(l => Shared(l)).ToArray();
            bool Stubs(Vector3 p) => p.y < StubsUnder && DoorBody.Touches(p.x, p.z, p.x, p.z);
            var walked = Shared(levels[1], p => !Stubs(p) && (p.y < 34f || big.Kept(p.x, p.z) < 26f));
            var stubs = Shared((feet.at, feet.tris, feetLook), Stubs);
            var keys = shared.Append(walked).Append(stubs).SelectMany(s => s.Keys).Distinct().OrderBy(k => k).ToList();
            w.Write(keys.Count);
            foreach (var key in keys)
            {
                for (int k = 0; k < DoorRock.Levels; k++) Put(shared[k], k);
                Standing(w, walked.GetValueOrDefault(key), stubs.GetValueOrDefault(key));
                void Put(Dictionary<(int, int, int), (List<int> corners, List<byte> look)> from, int level)
                {
                    if (from.TryGetValue(key, out var c)) Skin(w, levels[level].at, opens[level], c.corners, c.look);
                    else Skin(w, levels[level].at, opens[level], new List<int>(), new List<byte>());
                }
            }
            Skin(w, levels[^1].at, opens[^1], levels[^1].tris.ToList(), levels[^1].look.ToList());
            w.Write(DoorStones.Count);
            for (int s = 0; s < DoorStones.Count; s++)
            {
                var p = RockPiece.Of(DoorStones.All[s], s, 0);
                w.Write(p.corners.Length);
                foreach (var c in p.corners)
                {
                    w.Write(c.x);
                    w.Write(c.y);
                    w.Write(c.z);
                }
                var faces = new List<byte>();
                for (int f = 0; f < p.rings.Length; f++)
                    for (int i = 1; i + 1 < p.rings[f].Length; i++)
                    {
                        int a = p.rings[f][0], b = p.rings[f][i], c = p.rings[f][i + 1];
                        if (a == b || b == c || c == a) continue;
                        if (Vector3.Dot(Vector3.Cross(p.corners[b] - p.corners[a], p.corners[c] - p.corners[a]), p.normals[f]) < 0f) (b, c) = (c, b);
                        faces.Add((byte)a);
                        faces.Add((byte)b);
                        faces.Add((byte)c);
                    }
                w.Write(faces.Count);
                w.Write(faces.ToArray());
            }
            var lying = stones.ToList();
            w.Write(lying.Count);
            foreach (var p in lying) Stone(w, p);
            for (int k = 0; k < big.now.Length; k++)
            {
                bool rocky = big.rocky[k] > 2f;
                w.Write(rocky || !DoorBig.ByAStack(DoorBig.At(k % DoorBig.Side, k / DoorBig.Side)) && Mathf.Abs(big.now[k] - big.was[k]) > 0.05f ? (ushort)(Mathf.Clamp(Mathf.RoundToInt((DoorFallCarved.Tucked(big, k) + 60f) * 64f), 1, 32767) << 1 | (rocky ? 1 : 0)) : (ushort)0);
            }
            Scars(w, scars);
        }
        return Small(all.ToArray());
    }

    static byte[] Small(byte[] all)
    {
        using var small = new MemoryStream();
        using (var z = new DeflateStream(small, CompressionLevel.SmallestSize, true)) z.Write(all, 0, all.Length);
        return small.ToArray();
    }

    const int StoneBytes = 13, ScarBytes = 52;

    public static byte[] WithStones(byte[] packed, DoorRock was, List<RockPiece> fresh)
    {
        using var open = new DeflateStream(new MemoryStream(packed), CompressionMode.Decompress);
        using var all = new MemoryStream();
        open.CopyTo(all);
        var whole = all.ToArray();
        int after = whole.Length - (2 * was.ground.Length + 1 + ScarBytes * was.scars.Count), from = after - StoneBytes * was.stones.Length;
        if (BitConverter.ToInt32(whole, from - 4) != was.stones.Length) throw new FormatException("the stones are not where they are looked for");
        using var to = new MemoryStream();
        using (var w = new BinaryWriter(to))
        {
            w.Write(whole, 0, from - 4);
            w.Write(was.stones.Length + fresh.Count);
            w.Write(whole, from, after - from);
            foreach (var p in fresh) Stone(w, p);
            w.Write(whole, after, whole.Length - after);
        }
        return Small(to.ToArray());
    }

    static void Stone(BinaryWriter w, RockPiece p)
    {
        w.Write((short)Mathf.RoundToInt(p.at.x * 32f));
        w.Write((short)Mathf.RoundToInt(p.at.y * 32f));
        w.Write((short)Mathf.RoundToInt(p.at.z * 32f));
        w.Write((sbyte)Mathf.RoundToInt(p.turn.x * 127f));
        w.Write((sbyte)Mathf.RoundToInt(p.turn.y * 127f));
        w.Write((sbyte)Mathf.RoundToInt(p.turn.z * 127f));
        w.Write((sbyte)Mathf.RoundToInt(p.turn.w * 127f));
        w.Write((byte)(p.leaf | (p.winter > 36 ? 128 : 0)));
        float own = 0f;
        foreach (var c in DoorStones.All[p.leaf].Corners()) own = Mathf.Max(own, (c - DoorStones.Middle(p.leaf)).magnitude);
        w.Write((ushort)Mathf.RoundToInt(p.round / own * 1024f));
    }
}

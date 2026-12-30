using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEngine;

// Shapes written small and read again the same, for a town kept in a file (TownKept): a corner's place on a lattice a millimetre apart said by how far it lies from the one before, or for the last corner of a flat face of four from where the other three put it, so a thing laid twice reads the same twice; its normal in eight bits by what differs from its own face's or from the one before; a triangle by which corners it uses for the first time; each kind of number in a row of its own and the whole deflated. Looks are said by number.
public sealed class TownPacked
{
    public const float Fine = 0.001f, Coarse = 0.002f;
    const int Rows = 15, Places = 0, Turns = 6, Corners = 9, Paints = 10, Said = 14;
    const int Before = 0, OfFace = 1, OfFaceTurned = 2, None = 3, OfRound = 4, OfRoundTurned = 5;

    readonly MemoryStream[] rows = Enumerable.Range(0, Rows).Select(_ => new MemoryStream()).ToArray();

    static uint Zig(int v) => (uint)((v << 1) ^ (v >> 31));

    static int Zag(uint v) => (int)(v >> 1) ^ -(int)(v & 1);

    static void Number(Stream to, uint v)
    {
        while (v > 127)
        {
            to.WriteByte((byte)(v | 128));
            v >>= 7;
        }
        to.WriteByte((byte)v);
    }

    void Parted(int row, uint v)
    {
        rows[row].WriteByte((byte)v);
        Number(rows[row + 1], v >> 8);
    }

    public void Say(int v) => Number(rows[Said], Zig(v));

    public void Say(float v)
    {
        foreach (byte b in BitConverter.GetBytes(v)) rows[Said].WriteByte(b);
    }

    public static float ApartOf(IReadOnlyList<Vector3> corners)
    {
        if (corners.Count == 0) return Fine;
        Vector3 lo = corners[0], hi = lo;
        foreach (var p in corners) (lo, hi) = (Vector3.Min(lo, p), Vector3.Max(hi, p));
        var span = hi - lo;
        return Mathf.Max(span.x, Mathf.Max(span.y, span.z)) < Fine * 65000f ? Fine : Coarse;
    }

    public static int Lattice(float v, float apart) => (int)Math.Round(v / (double)apart);

    static int Eighth(float v) => (int)Math.Round(Math.Clamp(v, -1f, 1f) * 127.0);

    public void Shape(IReadOnlyList<Vector3> corners, IReadOnlyList<Vector3> normals, IReadOnlyList<Vector2> uvs, IReadOnlyList<int> triangles)
    {
        var order = new int[corners.Count];
        var from = new List<int>(corners.Count);
        float apart = ApartOf(corners);
        int n = triangles.Count;
        Say(n);
        var used = new int[n];
        for (int t = 0; t < n; t++)
        {
            int v = triangles[t];
            if (order[v] == 0)
            {
                from.Add(v);
                order[v] = from.Count;
                rows[Corners].WriteByte(0);
            }
            else Number(rows[Corners], (uint)(from.Count - order[v] + 1));
            used[t] = order[v] - 1;
        }
        Say(from.Count);
        Say(apart == Fine ? 0 : 1);
        var at = new int[from.Count * 3];
        var fourth = Fourths(used, from.Count);
        for (int i = 0; i < from.Count; i++)
        {
            var p = corners[from[i]];
            (at[i * 3], at[i * 3 + 1], at[i * 3 + 2]) = (Lattice(p.x, apart), Lattice(p.y, apart), Lattice(p.z, apart));
            for (int k = 0; k < 3; k++)
            {
                uint z = Zig(at[i * 3 + k] - Fourth(at, fourth, i, 3, k));
                if (z >= 1 << 24) throw new InvalidDataException("a corner too far from the one before");
                Parted(Places + k * 2, z);
            }
        }
        if (normals != null) Normals(from.Select(v => normals[v]).ToArray(), at, used);
        else Say(None);
        Say(uvs != null && uvs.Count > 0 ? 1 : 0);
        if (uvs == null || uvs.Count == 0) return;
        var painted = new int[from.Count * 2];
        for (int i = 0; i < from.Count; i++)
        {
            var uv = from[i] < uvs.Count ? uvs[from[i]] : Vector2.zero;
            (painted[i * 2], painted[i * 2 + 1]) = ((int)Math.Round(uv.x * 4096.0), (int)Math.Round(uv.y * 4096.0));
            for (int k = 0; k < 2; k++) Parted(Paints + k * 2, Zig(painted[i * 2 + k] - Fourth(painted, fourth, i, 2, k)));
        }
    }

    static int[] Fourths(int[] triangles, int corners)
    {
        var fourth = new int[corners * 3];
        var lastIn = new int[corners];
        int seen = 0;
        for (int t = 0; t + 2 < triangles.Length; t += 3)
        {
            int a = triangles[t], b = triangles[t + 1], c = triangles[t + 2], last = Math.Max(a, Math.Max(b, c));
            if (last == seen && t >= 3)
            {
                var (one, other) = a == last ? (b, c) : b == last ? (a, c) : (a, b);
                int across = one == other || one == last || other == last ? -1 : Across(triangles, lastIn[one] - 1, one, other);
                if (across < 0 && one != other && other != last) across = Across(triangles, lastIn[other] - 1, one, other);
                if (across >= 0) (fourth[last * 3], fourth[last * 3 + 1], fourth[last * 3 + 2]) = (one + 1, other + 1, across + 1);
            }
            seen = Math.Max(seen, last + 1);
            lastIn[a] = lastIn[b] = lastIn[c] = t + 1;
        }
        return fourth;
    }

    static int Across(int[] triangles, int t, int one, int other)
    {
        int across = -1, held = 0;
        for (int k = t; k < t + 3; k++)
        {
            int v = triangles[k];
            if (v == one || v == other) held++;
            else across = v;
        }
        return held == 2 ? across : -1;
    }

    static int Fourth(int[] said, int[] fourth, int i, int wide, int k)
    {
        int one = fourth[i * 3];
        if (one == 0) return i == 0 ? 0 : said[(i - 1) * wide + k];
        return said[(one - 1) * wide + k] + said[(fourth[i * 3 + 1] - 1) * wide + k] - said[(fourth[i * 3 + 2] - 1) * wide + k];
    }

    void Normals(Vector3[] normals, int[] at, int[] triangles)
    {
        var turned = new int[normals.Length * 3];
        for (int i = 0; i < normals.Length; i++) (turned[i * 3], turned[i * 3 + 1], turned[i * 3 + 2]) = (Eighth(normals[i].x), Eighth(normals[i].y), Eighth(normals[i].z));
        sbyte[] flat = Faces(at, triangles, normals.Length), round = Rounds(at, triangles, normals.Length);
        long best = long.MaxValue;
        int way = Before;
        foreach (int w in new[] { OfFace, OfFaceTurned, Before, OfRound, OfRoundTurned })
        {
            var faces = w is OfRound or OfRoundTurned ? round : flat;
            long far = 0;
            for (int i = 0; i < turned.Length; i++) far += Math.Min(24, Math.Abs(turned[i] - Guessed(w, faces, turned, i)));
            if (far < best) (best, way) = (far, w);
        }
        Say(way);
        var of = way is OfRound or OfRoundTurned ? round : flat;
        for (int i = 0; i < turned.Length; i++) rows[Turns + i % 3].WriteByte((byte)Zig((sbyte)(turned[i] - Guessed(way, of, turned, i))));
    }

    static int Guessed(int way, sbyte[] faces, int[] turned, int i) => way switch
    {
        OfFace or OfRound => faces[i],
        OfFaceTurned or OfRoundTurned => -faces[i],
        _ => i < 3 ? 0 : turned[i - 3],
    };

    static sbyte[] Rounds(int[] at, int[] triangles, int corners)
    {
        var sum = new long[corners * 3];
        for (int t = 0; t + 2 < triangles.Length; t += 3)
        {
            int a = triangles[t] * 3, b = triangles[t + 1] * 3, c = triangles[t + 2] * 3;
            long ux = at[b] - at[a], uy = at[b + 1] - at[a + 1], uz = at[b + 2] - at[a + 2], vx = at[c] - at[a], vy = at[c + 1] - at[a + 1], vz = at[c + 2] - at[a + 2];
            long x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx;
            sum[a] += x; sum[a + 1] += y; sum[a + 2] += z;
            sum[b] += x; sum[b + 1] += y; sum[b + 2] += z;
            sum[c] += x; sum[c + 1] += y; sum[c + 2] += z;
        }
        var rounds = new sbyte[corners * 3];
        for (int i = 0; i < rounds.Length; i += 3)
        {
            double x = sum[i], y = sum[i + 1], z = sum[i + 2], long_ = Math.Sqrt(x * x + y * y + z * z);
            if (long_ < 1e-9) long_ = 1.0;
            (rounds[i], rounds[i + 1], rounds[i + 2]) = ((sbyte)Math.Round(x / long_ * 127.0), (sbyte)Math.Round(y / long_ * 127.0), (sbyte)Math.Round(z / long_ * 127.0));
        }
        return rounds;
    }

    static sbyte[] Faces(int[] at, int[] triangles, int corners)
    {
        var faces = new sbyte[corners * 3];
        int seen = 0;
        for (int t = 0; t + 2 < triangles.Length; t += 3)
        {
            int a = triangles[t], b = triangles[t + 1], c = triangles[t + 2], last = Math.Max(a, Math.Max(b, c));
            if (last < seen) continue;
            a *= 3;
            b *= 3;
            c *= 3;
            double ux = at[b] - at[a], uy = at[b + 1] - at[a + 1], uz = at[b + 2] - at[a + 2], vx = at[c] - at[a], vy = at[c + 1] - at[a + 1], vz = at[c + 2] - at[a + 2];
            double x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx, long_ = Math.Sqrt(x * x + y * y + z * z);
            if (long_ < 1e-9) long_ = 1.0;
            sbyte nx = (sbyte)Math.Round(x / long_ * 127.0), ny = (sbyte)Math.Round(y / long_ * 127.0), nz = (sbyte)Math.Round(z / long_ * 127.0);
            for (; seen <= last; seen++) (faces[seen * 3], faces[seen * 3 + 1], faces[seen * 3 + 2]) = (nx, ny, nz);
        }
        return faces;
    }

    public void Grid(int[] v, int across)
    {
        for (int i = 0; i < v.Length; i++) Number(rows[Said], Zig(v[i] - Neighbours(v, i, across)));
    }

    static int Neighbours(int[] v, int i, int across)
    {
        if (i < across) return i == 0 ? 0 : v[i - 1];
        return i % across == 0 ? v[i - across] : v[i - 1] + v[i - across] - v[i - across - 1];
    }

    public byte[] Packed()
    {
        var to = new MemoryStream();
        using (var w = new BinaryWriter(to))
        {
            var small = rows.Select(Small).ToArray();
            foreach (var r in rows) w.Write((int)r.Length);
            foreach (var r in small) w.Write(r.Length);
            foreach (var r in small) w.Write(r);
        }
        return to.ToArray();
    }

    static byte[] Small(MemoryStream row)
    {
        using var small = new MemoryStream();
        using (var d = new DeflateStream(small, System.IO.Compression.CompressionLevel.Optimal, true)) row.WriteTo(d);
        return small.ToArray();
    }

    public sealed class Read
    {
        readonly byte[] all;
        readonly int[] at = new int[Rows];

        public Read(byte[] file, int from)
        {
            int total = 0;
            for (int i = 0; i < Rows; i++)
            {
                at[i] = total;
                total += BitConverter.ToInt32(file, from + i * 4);
            }
            all = new byte[total];
            for (int i = 0, small = from + Rows * 8; i < Rows; i++)
            {
                int its = BitConverter.ToInt32(file, from + (Rows + i) * 4), end = i + 1 < Rows ? at[i + 1] : total;
                using var d = new DeflateStream(new MemoryStream(file, small, its, false), CompressionMode.Decompress);
                for (int read = at[i]; read < end;)
                {
                    int n = d.Read(all, read, end - read);
                    if (n <= 0) throw new EndOfStreamException();
                    read += n;
                }
                small += its;
            }
        }

        uint Number(int row)
        {
            int p = at[row], by = 0;
            uint v = 0;
            while (true)
            {
                byte b = all[p++];
                v |= (uint)(b & 127) << by;
                if (b < 128) break;
                by += 7;
            }
            at[row] = p;
            return v;
        }

        public int Int() => Zag(Number(Said));

        public float Float()
        {
            float v = BitConverter.ToSingle(all, at[Said]);
            at[Said] += 4;
            return v;
        }

        public Vector3 V() => new(Float(), Float(), Float());

        public int[] Grid(int across, int along)
        {
            var v = new int[across * along];
            for (int i = 0; i < v.Length; i++) v[i] = Zag(Number(Said)) + Neighbours(v, i, across);
            return v;
        }

        public void Shape(out Vector3[] corners, out Vector3[] normals, out Vector2[] uvs, out int[] triangles)
        {
            triangles = new int[Int()];
            int count = Int(), seen = 0;
            for (int t = 0; t < triangles.Length; t++)
            {
                uint back = Number(Corners);
                triangles[t] = back == 0 ? seen++ : seen - (int)back;
            }
            float apart = Int() == 0 ? Fine : Coarse;
            var placed = new int[count * 3];
            corners = new Vector3[count];
            var fourth = Fourths(triangles, count);
            for (int k = 0; k < 3; k++)
            {
                int p = at[Places + k * 2];
                for (int i = 0; i < count; i++) placed[i * 3 + k] = Fourth(placed, fourth, i, 3, k) + Zag(all[p++] | Number(Places + k * 2 + 1) << 8);
                at[Places + k * 2] = p;
            }
            for (int i = 0, k = 0; i < count; i++, k += 3) corners[i] = new Vector3(placed[k] * apart, placed[k + 1] * apart, placed[k + 2] * apart);
            int way = Int();
            normals = way == None ? null : new Vector3[count];
            if (way != None) Normals(way, way == Before ? null : way is OfRound or OfRoundTurned ? Rounds(placed, triangles, count) : Faces(placed, triangles, count), normals);
            uvs = Int() == 0 ? null : new Vector2[count];
            if (uvs == null) return;
            var painted = new int[count * 2];
            for (int k = 0; k < 2; k++)
                for (int i = 0; i < count; i++) painted[i * 2 + k] = Fourth(painted, fourth, i, 2, k) + Zag(all[at[Paints + k * 2]++] | Number(Paints + k * 2 + 1) << 8);
            for (int i = 0; i < count; i++) uvs[i] = new Vector2(painted[i * 2] / 4096f, painted[i * 2 + 1] / 4096f);
        }

        void Normals(int way, sbyte[] faces, Vector3[] normals)
        {
            int x = 0, y = 0, z = 0, px = at[Turns], py = at[Turns + 1], pz = at[Turns + 2];
            for (int i = 0, k = 0; i < normals.Length; i++, k += 3)
            {
                if (way is OfFace or OfRound) (x, y, z) = (faces[k], faces[k + 1], faces[k + 2]);
                else if (way is OfFaceTurned or OfRoundTurned) (x, y, z) = (-faces[k], -faces[k + 1], -faces[k + 2]);
                x = (sbyte)(x + Zag(all[px++]));
                y = (sbyte)(y + Zag(all[py++]));
                z = (sbyte)(z + Zag(all[pz++]));
                float over = 1f / Mathf.Sqrt(Mathf.Max(1f, x * x + y * y + z * z));
                normals[i] = new Vector3(x * over, y * over, z * over);
            }
            (at[Turns], at[Turns + 1], at[Turns + 2]) = (px, py, pz);
        }
    }
}

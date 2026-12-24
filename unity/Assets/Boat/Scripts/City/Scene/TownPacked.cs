using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEngine;

// Shapes written small and read again the same, for a town kept in a file (TownKept): a corner's place on a lattice a millimetre apart said by how far it lies from the one before, so a thing laid twice reads the same twice; its normal in eight bits by what differs from its own face's or from the one before; a triangle by which corners it uses for the first time; each kind of number in a row of its own and the whole deflated. Looks are said by number.
public sealed class TownPacked
{
    public const float Fine = 0.001f, Coarse = 0.002f;
    const int Rows = 12, Places = 0, Turns = 6, Corners = 9, Paints = 10, Said = 11;
    const int Before = 0, OfFace = 1, OfFaceTurned = 2, None = 3;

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
        for (int i = 0; i < from.Count; i++)
        {
            var p = corners[from[i]];
            (at[i * 3], at[i * 3 + 1], at[i * 3 + 2]) = (Lattice(p.x, apart), Lattice(p.y, apart), Lattice(p.z, apart));
            for (int k = 0; k < 3; k++)
            {
                uint z = Zig(at[i * 3 + k] - (i == 0 ? 0 : at[i * 3 - 3 + k]));
                if (z >= 1 << 24) throw new InvalidDataException("a corner too far from the one before");
                rows[Places + k * 2].WriteByte((byte)z);
                Number(rows[Places + k * 2 + 1], z >> 8);
            }
        }
        if (normals != null) Normals(from.Select(v => normals[v]).ToArray(), at, used);
        else Say(None);
        Say(uvs != null && uvs.Count > 0 ? 1 : 0);
        if (uvs == null || uvs.Count == 0) return;
        int u0 = 0, v0 = 0;
        foreach (int i in from)
        {
            var uv = i < uvs.Count ? uvs[i] : Vector2.zero;
            int u = (int)Math.Round(uv.x * 4096.0), v = (int)Math.Round(uv.y * 4096.0);
            Number(rows[Paints], Zig(u - u0));
            Number(rows[Paints], Zig(v - v0));
            (u0, v0) = (u, v);
        }
    }

    void Normals(Vector3[] normals, int[] at, int[] triangles)
    {
        var turned = new int[normals.Length * 3];
        for (int i = 0; i < normals.Length; i++) (turned[i * 3], turned[i * 3 + 1], turned[i * 3 + 2]) = (Eighth(normals[i].x), Eighth(normals[i].y), Eighth(normals[i].z));
        var faces = Faces(at, triangles, normals.Length);
        long best = long.MaxValue;
        int way = Before;
        foreach (int w in new[] { OfFace, OfFaceTurned, Before })
        {
            long far = 0;
            for (int i = 0; i < turned.Length; i++) far += Math.Min(24, Math.Abs(turned[i] - Guessed(w, faces, turned, i)));
            if (far < best) (best, way) = (far, w);
        }
        Say(way);
        for (int i = 0; i < turned.Length; i++) rows[Turns + i % 3].WriteByte((byte)Zig((sbyte)(turned[i] - Guessed(way, faces, turned, i))));
    }

    static int Guessed(int way, sbyte[] faces, int[] turned, int i) => way switch
    {
        OfFace => faces[i],
        OfFaceTurned => -faces[i],
        _ => i < 3 ? 0 : turned[i - 3],
    };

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
            foreach (var r in rows) w.Write((int)r.Length);
            using var small = new MemoryStream();
            using (var d = new DeflateStream(small, System.IO.Compression.CompressionLevel.Optimal, true))
                foreach (var r in rows) r.WriteTo(d);
            w.Write(small.ToArray());
        }
        return to.ToArray();
    }

    public sealed class Read
    {
        readonly byte[] all;
        readonly int[] at = new int[Rows];

        public Read(byte[] file, int from, int long_)
        {
            int total = 0;
            for (int i = 0; i < Rows; i++)
            {
                at[i] = total;
                total += BitConverter.ToInt32(file, from + i * 4);
            }
            all = new byte[total];
            using var d = new DeflateStream(new MemoryStream(file, from + Rows * 4, long_ - Rows * 4, false), CompressionMode.Decompress);
            for (int read = 0; read < total;)
            {
                int n = d.Read(all, read, total - read);
                if (n <= 0) throw new EndOfStreamException();
                read += n;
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
            for (int k = 0; k < 3; k++)
            {
                int p = at[Places + k * 2], was = 0;
                for (int i = k; i < placed.Length; i += 3) placed[i] = was += Zag(all[p++] | Number(Places + k * 2 + 1) << 8);
                at[Places + k * 2] = p;
            }
            for (int i = 0, k = 0; i < count; i++, k += 3) corners[i] = new Vector3(placed[k] * apart, placed[k + 1] * apart, placed[k + 2] * apart);
            int way = Int();
            normals = way == None ? null : new Vector3[count];
            if (way != None) Normals(way, way == Before ? null : Faces(placed, triangles, count), normals);
            uvs = Int() == 0 ? null : new Vector2[count];
            if (uvs == null) return;
            int u = 0, v = 0;
            for (int i = 0; i < count; i++)
            {
                u += Zag(Number(Paints));
                v += Zag(Number(Paints));
                uvs[i] = new Vector2(u / 4096f, v / 4096f);
            }
        }

        void Normals(int way, sbyte[] faces, Vector3[] normals)
        {
            int x = 0, y = 0, z = 0, px = at[Turns], py = at[Turns + 1], pz = at[Turns + 2];
            for (int i = 0, k = 0; i < normals.Length; i++, k += 3)
            {
                if (way == OfFace) (x, y, z) = (faces[k], faces[k + 1], faces[k + 2]);
                else if (way == OfFaceTurned) (x, y, z) = (-faces[k], -faces[k + 1], -faces[k + 2]);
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

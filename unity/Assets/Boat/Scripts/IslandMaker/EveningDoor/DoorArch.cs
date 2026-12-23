using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

// The Evening Door's arch (#1625, D64): the stone over the way in, which a ground of one height a place cannot hold, as plain data beside the island file (arch.json, arch.bin; written by core/Experiments/E1625's `isle`). It is two sheets of places over the same plan, the underside and the top, round the arch from its north foot to its south and through it from the sea to the bay, so every place has the stone's thickness. Shell gives it closed, facing outward, at any fineness: Drawn near, Solid for the collider, Far from the hand-over out. StoneAt and Room say what stands over a place and how high a thing may be there. Metres in the island's frame, x east and z (a Vector2's y) north, up from the sea; plain sums, any thread.
public sealed class DoorShell
{
    public Vector3[] vertices, normals;
    public float[] thick;
    public int[] triangles;
}

public sealed class DoorArch
{
    public const string HeaderName = "arch.json", RowsName = "arch.bin";
    public const float Fine = 1f;
    public static readonly (int round, int through) Drawn = (149, 109), Solid = (149, 72), Far = (74, 27);

    public readonly int round, through;
    public readonly Vector3[,] under, over;
    public readonly Vector2 min, max;
    readonly int wide, deep;
    readonly float[] low, high;

    DoorArch(Vector3[,] under, Vector3[,] over)
    {
        this.under = under;
        this.over = over;
        round = under.GetLength(0);
        through = under.GetLength(1);
        min = new Vector2(float.MaxValue, float.MaxValue);
        max = -min;
        foreach (var p in under)
        {
            min = Vector2.Min(min, new Vector2(p.x, p.z));
            max = Vector2.Max(max, new Vector2(p.x, p.z));
        }
        min = new Vector2(Mathf.Floor(min.x), Mathf.Floor(min.y));
        wide = Mathf.CeilToInt((max.x - min.x) / Fine) + 1;
        deep = Mathf.CeilToInt((max.y - min.y) / Fine) + 1;
        low = new float[wide * deep];
        high = new float[wide * deep];
        for (int k = 0; k < low.Length; k++) low[k] = high[k] = float.NaN;
        for (int k = 0; k < round - 1; k++)
            for (int i = 0; i < through - 1; i++)
            {
                Laid(k, i, k + 1, i, k, i + 1);
                Laid(k, i + 1, k + 1, i, k + 1, i + 1);
            }
    }

    public static DoorArch Read(string folder) => Of(File.ReadAllText(Path.Combine(folder, HeaderName)), File.ReadAllBytes(Path.Combine(folder, RowsName)));

    public static DoorArch Of(string header, byte[] rows)
    {
        int m = (int)Number(header, "round"), n = (int)Number(header, "through"), at = 0;
        float unit = Number(header, "unit");
        if (rows.Length != 2 * m * n * 6) throw new FormatException($"the arch's rows are {rows.Length} bytes, {m} x {n} places need {2 * m * n * 6}");
        float Next()
        {
            short s = (short)(rows[at] | (rows[at + 1] << 8));
            at += 2;
            return s * unit;
        }
        Vector3[,] Sheet()
        {
            var sheet = new Vector3[m, n];
            for (int k = 0; k < m; k++)
                for (int i = 0; i < n; i++) sheet[k, i] = new Vector3(Next(), Next(), Next());
            return sheet;
        }
        return new DoorArch(Sheet(), Sheet());
    }

    static float Number(string header, string name)
    {
        var m = Regex.Match(header, "\"" + name + "\"\\s*:\\s*(-?[0-9.]+)");
        if (!m.Success) throw new FormatException($"the arch's header names no {name}");
        return float.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    void Laid(int k0, int i0, int k1, int i1, int k2, int i2)
    {
        Vector2 a = Flat(under[k0, i0]), b = Flat(under[k1, i1]), c = Flat(under[k2, i2]);
        float whole = (b.x - a.x) * (c.y - a.y) - (c.x - a.x) * (b.y - a.y);
        if (Mathf.Abs(whole) < 1e-6f) return;
        int x0 = Mathf.CeilToInt((Mathf.Min(a.x, Mathf.Min(b.x, c.x)) - min.x) / Fine), x1 = Mathf.FloorToInt((Mathf.Max(a.x, Mathf.Max(b.x, c.x)) - min.x) / Fine);
        int y0 = Mathf.CeilToInt((Mathf.Min(a.y, Mathf.Min(b.y, c.y)) - min.y) / Fine), y1 = Mathf.FloorToInt((Mathf.Max(a.y, Mathf.Max(b.y, c.y)) - min.y) / Fine);
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                var p = min + new Vector2(x, y) * Fine;
                float u = ((p.x - a.x) * (c.y - a.y) - (c.x - a.x) * (p.y - a.y)) / whole, v = ((b.x - a.x) * (p.y - a.y) - (p.x - a.x) * (b.y - a.y)) / whole;
                if (u < -1e-4f || v < -1e-4f || u + v > 1.0001f) continue;
                float Mix(Vector3[,] s) => s[k0, i0].y * (1f - u - v) + s[k1, i1].y * u + s[k2, i2].y * v;
                low[y * wide + x] = Mix(under);
                high[y * wide + x] = Mix(over);
            }
    }

    public bool StoneAt(Vector2 p, out float bottom, out float top)
    {
        bottom = top = 0f;
        int x = Mathf.RoundToInt((p.x - min.x) / Fine), y = Mathf.RoundToInt((p.y - min.y) / Fine);
        if (x < 0 || y < 0 || x >= wide || y >= deep || float.IsNaN(low[y * wide + x])) return false;
        bottom = low[y * wide + x];
        top = high[y * wide + x];
        return top > bottom;
    }

    public float Room(Vector2 p) => StoneAt(p, out float bottom, out _) ? bottom : float.PositiveInfinity;

    public Vector3 On(Vector3[,] sheet, float roundShare, float throughShare)
    {
        float fk = Mathf.Clamp01(roundShare) * (round - 1), fi = Mathf.Clamp01(throughShare) * (through - 1);
        int k = Mathf.Min((int)fk, round - 2), i = Mathf.Min((int)fi, through - 2);
        return Vector3.Lerp(Vector3.Lerp(sheet[k, i], sheet[k + 1, i], fk - k), Vector3.Lerp(sheet[k, i + 1], sheet[k + 1, i + 1], fk - k), fi - i);
    }

    public DoorShell Shell((int round, int through) fine)
    {
        int m = fine.round + 1, n = fine.through + 1, half = m * n;
        var shell = new DoorShell { vertices = new Vector3[2 * half], normals = new Vector3[2 * half], thick = new float[2 * half] };
        for (int k = 0; k < m; k++)
            for (int i = 0; i < n; i++)
            {
                int at = k * n + i;
                float u = k / (float)(m - 1), v = i / (float)(n - 1);
                shell.vertices[at] = On(under, u, v);
                shell.vertices[half + at] = On(over, u, v);
                shell.thick[at] = shell.thick[half + at] = shell.vertices[half + at].y - shell.vertices[at].y;
            }
        var faces = new List<int>();
        void Quad(int a, int b, int c, int d)
        {
            faces.Add(a);
            faces.Add(b);
            faces.Add(c);
            faces.Add(c);
            faces.Add(b);
            faces.Add(d);
        }
        for (int k = 0; k < m - 1; k++)
            for (int i = 0; i < n - 1; i++)
            {
                int a = k * n + i, b = a + n;
                Quad(a, a + 1, b, b + 1);
                Quad(half + a, half + b, half + a + 1, half + b + 1);
            }
        for (int k = 0; k < m - 1; k++)
        {
            int a = k * n, z = a + n - 1;
            Quad(a, a + n, half + a, half + a + n);
            Quad(z, half + z, z + n, half + z + n);
        }
        for (int i = 0; i < n - 1; i++)
        {
            int z = (m - 1) * n + i;
            Quad(i, half + i, i + 1, half + i + 1);
            Quad(z, z + 1, half + z, half + z + 1);
        }
        shell.triangles = faces.ToArray();
        if (Volume(shell) < 0f)
            for (int t = 0; t < shell.triangles.Length; t += 3) (shell.triangles[t], shell.triangles[t + 1]) = (shell.triangles[t + 1], shell.triangles[t]);
        for (int t = 0; t < shell.triangles.Length; t += 3)
        {
            int a = shell.triangles[t], b = shell.triangles[t + 1], c = shell.triangles[t + 2];
            var face = Vector3.Cross(shell.vertices[b] - shell.vertices[a], shell.vertices[c] - shell.vertices[a]);
            shell.normals[a] += face;
            shell.normals[b] += face;
            shell.normals[c] += face;
        }
        for (int k = 0; k < shell.normals.Length; k++) shell.normals[k] = shell.normals[k].normalized;
        return shell;
    }

    public static float Volume(DoorShell shell)
    {
        var middle = shell.vertices[0];
        double sum = 0;
        for (int t = 0; t < shell.triangles.Length; t += 3)
        {
            Vector3 a = shell.vertices[shell.triangles[t]] - middle, b = shell.vertices[shell.triangles[t + 1]] - middle, c = shell.vertices[shell.triangles[t + 2]] - middle;
            sum += Vector3.Dot(a, Vector3.Cross(b, c));
        }
        return (float)(sum / 6.0);
    }
}

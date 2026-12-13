using System.Collections.Generic;
using UnityEngine;

// A boat's small fittings as shapes of their own (C180, the boat workbench's bare shapes: no plain cube, cylinder or sphere left on a boat), each made once at unit size in the frame Unity's primitives had, so a part scaled as before keeps its place and size: a pole (an eight-sided spar, a little tapered and worked, for masts, yards, posts, oar shafts and the rudder's stock), a block with its edges taken off (planks and boards), a coil of rope laid in turns, a rounded stone, a bucket of staves bound with two hoops, a belaying peg, a horn, a cleat with its two horns, a pennant's cloth with its swallow tail, and a hank of line.
public static class BoatFittings
{
    public enum Kind { Pole, Block, Coil, Stone, Pail, Peg, Horn, Cleat, Pennant, Hank }

    public const int PoleSides = 8, CoilTurns = 3, CoilSides = 14, StoneRings = 7, StoneSides = 10, PailStaves = 12;
    public const float PoleTaper = 0.88f, Bevel = 0.12f, StoneLumps = 0.14f, CleatSeated = 0.15f, HankFanned = 0.15f;

    public sealed class Shape
    {
        public readonly List<Vector3> verts = new(), normals = new();
        public readonly List<Vector2> uvs = new();
        public readonly List<int> tris = new();
    }

    public static string NameOf(Kind k) => k switch
    {
        Kind.Pole => "Worked pole",
        Kind.Block => "Eased block",
        Kind.Coil => "Rope coil",
        Kind.Stone => "Rounded stone",
        Kind.Pail => "Stave pail",
        Kind.Peg => "Turned peg",
        Kind.Horn => "Horn",
        Kind.Cleat => "Horn cleat",
        Kind.Pennant => "Pennant cloth",
        _ => "Hank of line",
    };

    public static Shape Make(Kind k)
    {
        var s = new Shape();
        switch (k)
        {
            case Kind.Pole: Lathe(s, new[] { (0f, -1f), (0.5f, -1f), (0.5f, -0.6f), (0.5f * Mathf.Lerp(1f, PoleTaper, 0.5f), 0.2f), (0.5f * PoleTaper, 0.97f), (0.44f * PoleTaper, 1f), (0f, 1f) }, PoleSides, true); break;
            case Kind.Block: Block(s, Vector3.zero, Vector3.one, Bevel); break;
            case Kind.Coil: Coil(s); break;
            case Kind.Stone: Stone(s); break;
            case Kind.Pail: Pail(s); break;
            case Kind.Peg: Lathe(s, new[] { (0f, -1f), (0.32f, -1f), (0.42f, -0.4f), (0.5f, 0.1f), (0.5f, 0.35f), (0.62f, 0.45f), (0.62f, 0.6f), (0.48f, 0.68f), (0.55f, 0.85f), (0.4f, 1f), (0f, 1f) }, 10, false); break;
            case Kind.Horn: Lathe(s, new[] { (0f, -1f), (0.5f, -1f), (0.47f, -0.9f), (0.36f, -0.6f), (0.26f, -0.1f), (0.18f, 0.4f), (0.12f, 0.85f), (0f, 1f) }, 12, false); Bend(s, 0.18f); break;
            case Kind.Cleat: Cleat(s); break;
            case Kind.Pennant: Pennant(s); break;
            default: Hank(s); break;
        }
        Outward(s);
        return s;
    }

    static void Outward(Shape s)
    {
        for (int t = 0; t + 2 < s.tris.Count; t += 3)
        {
            var a = s.verts[s.tris[t]];
            var n = Vector3.Cross(s.verts[s.tris[t + 1]] - a, s.verts[s.tris[t + 2]] - a);
            var want = s.normals[s.tris[t]] + s.normals[s.tris[t + 1]] + s.normals[s.tris[t + 2]];
            if (Vector3.Dot(n, want) < 0f) (s.tris[t + 1], s.tris[t + 2]) = (s.tris[t + 2], s.tris[t + 1]);
        }
    }

    static void Lathe(Shape s, (float r, float y)[] outline, int sides, bool worked)
    {
        int start = s.verts.Count;
        for (int p = 0; p < outline.Length; p++)
        {
            for (int k = 0; k <= sides; k++)
            {
                float a = k / (float)sides * Mathf.PI * 2f;
                float r = outline[p].r * (worked ? 1f + 0.03f * Mathf.Sin(a * 3f + p * 1.7f) : 1f);
                var n = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                s.verts.Add(new Vector3(n.x * r, outline[p].y, n.z * r));
                float dy = p + 1 < outline.Length ? outline[p + 1].y - outline[p].y : outline[p].y - outline[p - 1].y;
                float dr = p + 1 < outline.Length ? outline[p + 1].r - outline[p].r : outline[p].r - outline[p - 1].r;
                var normal = (n * Mathf.Abs(dy) + Vector3.up * -dr * Mathf.Sign(dy)).normalized;
                s.normals.Add(outline[p].r <= 0f ? Vector3.up * Mathf.Sign(outline[p].y) : normal);
                s.uvs.Add(new Vector2(k / (float)sides, (outline[p].y + 1f) * 0.5f));
            }
        }
        for (int p = 0; p + 1 < outline.Length; p++)
            for (int k = 0; k < sides; k++)
            {
                int a0 = start + p * (sides + 1) + k, a1 = a0 + 1, b0 = a0 + sides + 1, b1 = b0 + 1;
                Quad(s, a0, b0, b1, a1);
            }
    }

    static void Quad(Shape s, int a, int b, int c, int d)
    {
        s.tris.Add(a); s.tris.Add(b); s.tris.Add(c);
        s.tris.Add(a); s.tris.Add(c); s.tris.Add(d);
    }

    static void Face(Shape s, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 size)
    {
        var n = Vector3.Cross(b - a, d - a).normalized;
        int i = s.verts.Count;
        s.verts.Add(a); s.verts.Add(b); s.verts.Add(c); s.verts.Add(d);
        for (int k = 0; k < 4; k++) s.normals.Add(n);
        s.uvs.Add(Vector2.zero); s.uvs.Add(new Vector2(size.x, 0f)); s.uvs.Add(size); s.uvs.Add(new Vector2(0f, size.y));
        Quad(s, i, i + 1, i + 2, i + 3);
    }

    public static void Block(Shape s, Vector3 middle, Vector3 size, float bevel)
    {
        int vertFrom = s.verts.Count, triFrom = s.tris.Count;
        var h = size * 0.5f;
        float bx = h.x * bevel, by = h.y * bevel, bz = h.z * bevel;
        Vector3 P(float x, float y, float z) => middle + new Vector3(x, y, z);
        Face(s, P(-h.x + bx, h.y, -h.z + bz), P(-h.x + bx, h.y, h.z - bz), P(h.x - bx, h.y, h.z - bz), P(h.x - bx, h.y, -h.z + bz), new Vector2(size.x, size.z));
        Face(s, P(-h.x + bx, -h.y, h.z - bz), P(-h.x + bx, -h.y, -h.z + bz), P(h.x - bx, -h.y, -h.z + bz), P(h.x - bx, -h.y, h.z - bz), new Vector2(size.x, size.z));
        Face(s, P(h.x, -h.y + by, -h.z + bz), P(h.x, h.y - by, -h.z + bz), P(h.x, h.y - by, h.z - bz), P(h.x, -h.y + by, h.z - bz), new Vector2(size.z, size.y));
        Face(s, P(-h.x, -h.y + by, h.z - bz), P(-h.x, h.y - by, h.z - bz), P(-h.x, h.y - by, -h.z + bz), P(-h.x, -h.y + by, -h.z + bz), new Vector2(size.z, size.y));
        Face(s, P(-h.x + bx, -h.y + by, h.z), P(h.x - bx, -h.y + by, h.z), P(h.x - bx, h.y - by, h.z), P(-h.x + bx, h.y - by, h.z), new Vector2(size.x, size.y));
        Face(s, P(h.x - bx, -h.y + by, -h.z), P(-h.x + bx, -h.y + by, -h.z), P(-h.x + bx, h.y - by, -h.z), P(h.x - bx, h.y - by, -h.z), new Vector2(size.x, size.y));
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Face(s, P(sx * (h.x - bx), h.y, -h.z + bz), P(sx * h.x, h.y - by, -h.z + bz), P(sx * h.x, h.y - by, h.z - bz), P(sx * (h.x - bx), h.y, h.z - bz), Vector2.one * 0.1f);
            Face(s, P(sx * h.x, -h.y + by, -h.z + bz), P(sx * (h.x - bx), -h.y, -h.z + bz), P(sx * (h.x - bx), -h.y, h.z - bz), P(sx * h.x, -h.y + by, h.z - bz), Vector2.one * 0.1f);
            Face(s, P(sx * (h.x - bx), -h.y + by, h.z), P(sx * h.x, -h.y + by, h.z - bz), P(sx * h.x, h.y - by, h.z - bz), P(sx * (h.x - bx), h.y - by, h.z), Vector2.one * 0.1f);
            Face(s, P(sx * h.x, -h.y + by, -h.z + bz), P(sx * (h.x - bx), -h.y + by, -h.z), P(sx * (h.x - bx), h.y - by, -h.z), P(sx * h.x, h.y - by, -h.z + bz), Vector2.one * 0.1f);
        }
        for (int sz = -1; sz <= 1; sz += 2)
        {
            Face(s, P(-h.x + bx, h.y, sz * (h.z - bz)), P(-h.x + bx, h.y - by, sz * h.z), P(h.x - bx, h.y - by, sz * h.z), P(h.x - bx, h.y, sz * (h.z - bz)), Vector2.one * 0.1f);
            Face(s, P(-h.x + bx, -h.y + by, sz * h.z), P(-h.x + bx, -h.y, sz * (h.z - bz)), P(h.x - bx, -h.y, sz * (h.z - bz)), P(h.x - bx, -h.y + by, sz * h.z), Vector2.one * 0.1f);
        }
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sy = -1; sy <= 1; sy += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    Corner(s, P(sx * (h.x - bx), sy * h.y, sz * (h.z - bz)), P(sx * h.x, sy * (h.y - by), sz * (h.z - bz)), P(sx * (h.x - bx), sy * (h.y - by), sz * h.z), new Vector3(sx, sy, sz).normalized);
        FixWinding(s, middle, vertFrom, triFrom);
    }

    static void Corner(Shape s, Vector3 a, Vector3 b, Vector3 c, Vector3 n)
    {
        int i = s.verts.Count;
        s.verts.Add(a); s.verts.Add(b); s.verts.Add(c);
        for (int k = 0; k < 3; k++) { s.normals.Add(n); s.uvs.Add(Vector2.one * 0.05f * k); }
        s.tris.Add(i); s.tris.Add(i + 1); s.tris.Add(i + 2);
    }

    static void FixWinding(Shape s, Vector3 middle, int vertFrom, int triFrom)
    {
        for (int t = triFrom; t + 2 < s.tris.Count; t += 3)
        {
            var a = s.verts[s.tris[t]];
            var n = Vector3.Cross(s.verts[s.tris[t + 1]] - a, s.verts[s.tris[t + 2]] - a);
            var centre = (a + s.verts[s.tris[t + 1]] + s.verts[s.tris[t + 2]]) / 3f;
            if (Vector3.Dot(n, centre - middle) < 0f) (s.tris[t + 1], s.tris[t + 2]) = (s.tris[t + 2], s.tris[t + 1]);
        }
        for (int i = vertFrom; i < s.verts.Count; i++)
            if (Vector3.Dot(s.normals[i], s.verts[i] - middle) < 0f) s.normals[i] = -s.normals[i];
    }

    static void Torus(Shape s, Vector3 middle, float round, float rope, int sides, int around)
    {
        int start = s.verts.Count;
        for (int i = 0; i <= around; i++)
        {
            float a = i / (float)around * Mathf.PI * 2f;
            var out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            for (int k = 0; k <= sides; k++)
            {
                float b = k / (float)sides * Mathf.PI * 2f;
                var n = out_ * Mathf.Cos(b) + Vector3.up * Mathf.Sin(b);
                s.verts.Add(middle + out_ * round + n * rope);
                s.normals.Add(n);
                s.uvs.Add(new Vector2(i / (float)around * 4f, k / (float)sides * 0.25f));
            }
        }
        for (int i = 0; i < around; i++)
            for (int k = 0; k < sides; k++)
            {
                int a0 = start + i * (sides + 1) + k, a1 = a0 + 1, b0 = a0 + sides + 1, b1 = b0 + 1;
                Quad(s, a0, a1, b1, b0);
            }
    }

    static void Coil(Shape s)
    {
        float up = 1f / CoilTurns, across = 0.085f;
        for (int t = 0; t < CoilTurns; t++)
        {
            int start = s.verts.Count;
            float round = 0.5f - across - t * 0.02f;
            for (int i = 0; i <= CoilSides; i++)
            {
                float a = i / (float)CoilSides * Mathf.PI * 2f;
                var out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                var middle = out_ * round + new Vector3(0.015f * t, -1f + up + t * 2f * up, 0f);
                for (int k = 0; k <= 6; k++)
                {
                    float b = k / 6f * Mathf.PI * 2f;
                    s.verts.Add(middle + out_ * (Mathf.Cos(b) * across) + Vector3.up * (Mathf.Sin(b) * up));
                    s.normals.Add((out_ * Mathf.Cos(b) / across + Vector3.up * Mathf.Sin(b) / up).normalized);
                    s.uvs.Add(new Vector2(i / (float)CoilSides * 4f, k / 6f * 0.25f));
                }
            }
            for (int i = 0; i < CoilSides; i++)
                for (int k = 0; k < 6; k++)
                {
                    int a0 = start + i * 7 + k, a1 = a0 + 1, b0 = a0 + 7, b1 = b0 + 1;
                    Quad(s, a0, a1, b1, b0);
                }
        }
    }

    static void Stone(Shape s)
    {
        int start = s.verts.Count;
        for (int r = 0; r <= StoneRings; r++)
        {
            float lat = Mathf.PI * (r / (float)StoneRings - 0.5f);
            for (int k = 0; k <= StoneSides; k++)
            {
                float lon = r == 0 || r == StoneRings ? 0f : k / (float)StoneSides * Mathf.PI * 2f;
                var n = new Vector3(Mathf.Cos(lat) * Mathf.Cos(lon), Mathf.Sin(lat), Mathf.Cos(lat) * Mathf.Sin(lon));
                float lump = 1f + StoneLumps * (Mathf.Sin(lon * 3f + 1.3f) * 0.5f + Mathf.Sin(lat * 4f + lon * 2f) * 0.35f + Mathf.Cos(lon * 5f - lat * 3f) * 0.2f);
                float flat = n.y < -0.55f ? 0.85f : 1f;
                s.verts.Add(new Vector3(n.x, n.y * flat, n.z) * 0.5f * lump);
                s.normals.Add(n);
                s.uvs.Add(new Vector2(k / (float)StoneSides, r / (float)StoneRings));
            }
        }
        for (int r = 0; r < StoneRings; r++)
            for (int k = 0; k < StoneSides; k++)
            {
                int a0 = start + r * (StoneSides + 1) + k, a1 = a0 + 1, b0 = a0 + StoneSides + 1, b1 = b0 + 1;
                Quad(s, a0, b0, b1, a1);
            }
    }

    static void Pail(Shape s)
    {
        for (int k = 0; k < PailStaves; k++)
        {
            float a0 = k / (float)PailStaves * Mathf.PI * 2f, a1 = (k + 0.92f) / PailStaves * Mathf.PI * 2f;
            float rTop = 0.5f, rFoot = 0.42f, t = 0.05f;
            Vector3 O(float a, float r, float y) => new(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
            Face(s, O(a0, rFoot, -1f), O(a1, rFoot, -1f), O(a1, rTop, 1f), O(a0, rTop, 1f), new Vector2(0.25f, 1f));
            Face(s, O(a1, rFoot - t, -1f), O(a0, rFoot - t, -1f), O(a0, rTop - t, 1f), O(a1, rTop - t, 1f), new Vector2(0.25f, 1f));
            Face(s, O(a0, rTop - t, 1f), O(a1, rTop - t, 1f), O(a1, rTop, 1f), O(a0, rTop, 1f), new Vector2(0.25f, 0.05f));
            float whole = (k + 1f) / PailStaves * Mathf.PI * 2f;
            Face(s, O(a0, rFoot - t, -0.8f), O(whole, rFoot - t, -0.8f), O(whole, 0f, -0.8f), O(a0, 0f, -0.8f), new Vector2(0.25f, 0.4f));
        }
        for (int t = 0; t < s.tris.Count; t += 3)
        {
            var a = s.verts[s.tris[t]];
            var n = Vector3.Cross(s.verts[s.tris[t + 1]] - a, s.verts[s.tris[t + 2]] - a);
            if (Vector3.Dot(n, s.normals[s.tris[t]]) < 0f) (s.tris[t + 1], s.tris[t + 2]) = (s.tris[t + 2], s.tris[t + 1]);
        }
        Torus(s, new Vector3(0f, 0.55f, 0f), 0.485f, 0.04f, 4, 20);
        Torus(s, new Vector3(0f, -0.6f, 0f), 0.45f, 0.04f, 4, 20);
    }

    static void Cleat(Shape s)
    {
        Block(s, new Vector3(0f, -0.25f, 0f), new Vector3(0.55f, 0.5f, 0.7f), 0.25f);
        var horn = new Shape();
        Lathe(horn, new[] { (0.5f, -1f), (0.42f, 0f), (0.3f, 0.8f), (0f, 1f) }, 8, false);
        for (int side = -1; side <= 1; side += 2)
        {
            int start = s.verts.Count;
            var turn = Quaternion.Euler(0f, 0f, side * 90f);
            for (int i = 0; i < horn.verts.Count; i++)
            {
                var v = horn.verts[i];
                s.verts.Add(turn * new Vector3(v.x * 0.55f, v.y * 0.25f + 0.25f, v.z * 0.55f) + new Vector3(0f, 0.25f, 0f));
                s.normals.Add(turn * horn.normals[i]);
                s.uvs.Add(horn.uvs[i]);
            }
            foreach (int t in horn.tris) s.tris.Add(start + t);
        }
        Block(s, new Vector3(0f, 0.25f - CleatSeated, 0f), new Vector3(0.35f, 0.5f, 0.45f), 0.2f);
    }

    static void Pennant(Shape s)
    {
        const int along = 8;
        int start = s.verts.Count;
        for (int i = 0; i <= along; i++)
        {
            float z = -0.5f + i / (float)along;
            float f = i / (float)along;
            float half = Mathf.Lerp(0.5f, 0.32f, f);
            float notch = f > 0.75f ? (f - 0.75f) / 0.25f * half * 0.8f : 0f;
            float wave = 0.25f * Mathf.Sin(f * Mathf.PI * 1.5f) * f;
            for (int face = 0; face < 2; face++)
            {
                float x = wave + (face == 0 ? 0.02f : -0.02f);
                var n = face == 0 ? Vector3.right : Vector3.left;
                s.verts.Add(new Vector3(x, half, z)); s.normals.Add(n); s.uvs.Add(new Vector2(f, 1f));
                s.verts.Add(new Vector3(x, notch, z)); s.normals.Add(n); s.uvs.Add(new Vector2(f, 0.5f + notch));
                s.verts.Add(new Vector3(x, -notch, z)); s.normals.Add(n); s.uvs.Add(new Vector2(f, 0.5f - notch));
                s.verts.Add(new Vector3(x, -half, z)); s.normals.Add(n); s.uvs.Add(new Vector2(f, 0f));
            }
        }
        for (int i = 0; i < along; i++)
            for (int face = 0; face < 2; face++)
            {
                int a = start + i * 8 + face * 4, b = a + 8;
                if (face == 0) { Quad(s, a, b, b + 1, a + 1); Quad(s, a + 2, b + 2, b + 3, a + 3); }
                else { Quad(s, a, a + 1, b + 1, b); Quad(s, a + 2, a + 3, b + 3, b + 2); }
            }
    }

    static void Hank(Shape s)
    {
        for (int t = 0; t < 4; t++)
        {
            float tilt = (t - 1.5f) * 0.06f;
            int start = s.verts.Count;
            Torus(s, Vector3.zero, 0.5f, 0.12f, 5, 12);
            for (int i = start; i < s.verts.Count; i++)
            {
                var v = s.verts[i];
                var turned = Quaternion.Euler(90f, 0f, tilt * 57f) * new Vector3(v.x * 0.9f, v.y, v.z * 1.9f);
                s.verts[i] = turned * 0.5f + new Vector3(0.04f * (t - 1.5f), 0f, HankFanned * (t - 1.5f));
                s.normals[i] = Quaternion.Euler(90f, 0f, tilt * 57f) * s.normals[i];
            }
        }
    }

    static void Bend(Shape s, float by)
    {
        for (int i = 0; i < s.verts.Count; i++)
        {
            var v = s.verts[i];
            float t = (v.y + 1f) * 0.5f;
            s.verts[i] = v + new Vector3(0f, 0f, by * t * t);
        }
    }

    public static (Vector3 low, Vector3 high) Bounds(Shape s)
    {
        Vector3 low = Vector3.one * float.MaxValue, high = Vector3.one * float.MinValue;
        foreach (var v in s.verts) { low = Vector3.Min(low, v); high = Vector3.Max(high, v); }
        return (low, high);
    }
}

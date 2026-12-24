// The plain shapes the hollow's town is built of, each cut small enough to take the lamps' light at its corners: boxes, beams, poles, turned things, hung and laid cloth, broken stones; laid in a frame (a house's own) into one mesh.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class HollowMesh
{
    public readonly List<Vector3> at = new(), way = new(), along = new();
    public readonly List<byte> look = new(), tint = new();
    public readonly List<int> tris = new();
    public readonly HashSet<int> fine = new();
    public bool small;

    public int Corner(Vector3 p, Vector3 n, Vector3 grain, byte of, byte shade)
    {
        at.Add(p);
        way.Add(n);
        along.Add(grain);
        look.Add(of);
        tint.Add(shade);
        return at.Count - 1;
    }

    public void Tri(int a, int b, int c)
    {
        if (small) fine.Add(tris.Count);
        tris.Add(a);
        tris.Add(b);
        tris.Add(c);
    }
}

public readonly struct HollowFrame
{
    public readonly Vector3 at, x, y, z;

    public HollowFrame(Vector3 at, Vector3 x, Vector3 y, Vector3 z)
    {
        this.at = at;
        this.x = x;
        this.y = y;
        this.z = z;
    }

    public static readonly HollowFrame World = new(Vector3.zero, Vector3.right, Vector3.up, Vector3.forward);

    public static HollowFrame Turned(Vector3 at, float degrees)
    {
        float a = degrees * Mathf.Deg2Rad, s = Mathf.Sin(a), c = Mathf.Cos(a);
        return new HollowFrame(at, new Vector3(c, 0f, -s), Vector3.up, new Vector3(s, 0f, c));
    }

    public Vector3 P(Vector3 p) => at + x * p.x + y * p.y + z * p.z;

    public Vector3 P(float a, float b, float c) => at + x * a + y * b + z * c;

    public Vector3 D(Vector3 d) => x * d.x + y * d.y + z * d.z;

    public HollowFrame In(float a, float b, float c, float degrees = 0f)
    {
        var t = Turned(Vector3.zero, degrees);
        return new HollowFrame(P(a, b, c), D(t.x), y, D(t.z));
    }
}

public sealed class HollowLamp
{
    public Vector3 at;
    public float r = 1f, g = 0.6f, b = 0.3f, strength = 1f, size = 0.12f;
    public bool inside, talks, always;
}

public sealed class HollowShapes
{
    public readonly HollowMesh to = new();
    public readonly List<HollowLamp> lamps = new();
    public readonly List<(string what, Vector3 at, float faces, float high)> stands = new();
    public readonly List<(Vector3 foot, Vector3 head, Vector3 stand, Vector3 top)> ladders = new();
    public readonly List<Vector3> guards = new();
    public HollowFrame f = HollowFrame.World;
    public float fine = 0.78f;
    public int salt = 1;
    public bool far, underfoot;
    int drawn;

    public float Any(float lo = 0f, float hi = 1f) => lo + (hi - lo) * GorgeNoise.Hash(salt, ++drawn, 7, 5);

    public bool Chance(float share) => Any() < share;

    public T Pick<T>(params T[] of) => of[Mathf.Min(of.Length - 1, (int)(Any() * of.Length))];

    byte Shade(float much = 0.5f) => (byte)Mathf.Clamp(Mathf.RoundToInt(128f + (Any() - 0.5f) * 255f * much), 0, 255);

    public void In(HollowFrame to, Action draw)
    {
        var was = f;
        f = to;
        draw();
        f = was;
    }

    void Face(Vector3 o, Vector3 u, Vector3 v, Vector3 n, Vector3 grain, byte look, byte shade, float cut)
    {
        int a = Mathf.Clamp(Mathf.CeilToInt(u.magnitude / cut), 1, 40), b = Mathf.Clamp(Mathf.CeilToInt(v.magnitude / cut), 1, 40), first = to.at.Count;
        for (int j = 0; j <= b; j++)
            for (int i = 0; i <= a; i++) to.Corner(o + u * ((float)i / a) + v * ((float)j / b), n, grain, look, shade);
        bool turned = Vector3.Dot(Vector3.Cross(u, v), n) < 0f;
        for (int j = 0; j < b; j++)
            for (int i = 0; i < a; i++)
            {
                int k = first + j * (a + 1) + i, l = k + 1, m = k + a + 1, o2 = m + 1;
                if (turned)
                {
                    to.Tri(k, m, l);
                    to.Tri(l, m, o2);
                }
                else
                {
                    to.Tri(k, l, m);
                    to.Tri(l, o2, m);
                }
            }
    }

    public void Block(string look, Vector3 middle, Vector3 x, Vector3 y, Vector3 z, Vector3 grain, float cut = 0f, float shades = 0.5f)
    {
        byte l = HollowLook.Of(look), s = Shade(shades);
        if (cut <= 0f) cut = fine;
        float p = x.magnitude, q = y.magnitude, r = z.magnitude;
        if (far && (p * q + q * r + r * p < 0.3f || Mathf.Max(p, Mathf.Max(q, r)) < 0.4f)) return;
        if (far) cut = 3.4f;
        to.small = !underfoot && p * q + q * r + r * p < 0.075f;
        Vector3 nx = x.normalized, ny = y.normalized, nz = z.normalized;
        Face(middle - x - y + z, x * 2f, y * 2f, nz, grain, l, s, cut);
        Face(middle - x - y - z, x * 2f, y * 2f, -nz, grain, l, s, cut);
        Face(middle + x - y - z, z * 2f, y * 2f, nx, grain, l, s, cut);
        Face(middle - x - y - z, z * 2f, y * 2f, -nx, grain, l, s, cut);
        Face(middle - x + y - z, x * 2f, z * 2f, ny, grain, l, s, cut);
        Face(middle - x - y - z, x * 2f, z * 2f, -ny, grain, l, s, cut);
        to.small = false;
    }

    public void Box(string look, float x0, float y0, float z0, float x1, float y1, float z1, float cut = 0f, float shades = 0.5f)
    {
        var half = new Vector3(x1 - x0, y1 - y0, z1 - z0) * 0.5f;
        var grain = half.x >= half.y && half.x >= half.z ? f.x : half.y >= half.z ? f.y : f.z;
        Block(look, f.P((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, (z0 + z1) * 0.5f), f.x * half.x, f.y * half.y, f.z * half.z, grain, cut, shades);
    }

    public void Beam(string look, Vector3 a, Vector3 b, float wide, float high, float roll = 0f)
    {
        a = f.P(a);
        b = f.P(b);
        var d = b - a;
        if (d.sqrMagnitude < 1e-8f) return;
        var z = d.normalized;
        var x = Vector3.Cross(Mathf.Abs(z.y) > 0.95f ? f.x : Vector3.up, z).normalized;
        var y = Vector3.Cross(z, x);
        float c = Mathf.Cos(roll), s = Mathf.Sin(roll);
        Block(look, (a + b) * 0.5f, (x * c + y * s) * (wide * 0.5f), (y * c - x * s) * (high * 0.5f), d * 0.5f, z, 1.1f);
    }

    public void Pole(string look, Vector3 a, Vector3 b, float r0, float r1 = -1f, int sides = 7)
    {
        a = f.P(a);
        b = f.P(b);
        if (r1 < 0f) r1 = r0;
        var d = b - a;
        to.small = r0 < 0.03f || r0 * d.magnitude < 0.05f;
        var z = d.normalized;
        var x = Vector3.Cross(Mathf.Abs(z.y) > 0.95f ? Vector3.right : Vector3.up, z).normalized;
        var y = Vector3.Cross(z, x);
        byte l = HollowLook.Of(look), s = Shade();
        to.small = r0 < 0.03f || r0 * d.magnitude < 0.05f;
        if (far && r0 * d.magnitude < 0.3f)
        {
            to.small = false;
            return;
        }
        if (far) sides = 4;
        int rings = Mathf.Clamp(Mathf.CeilToInt(d.magnitude / (far ? 6f : 1.2f)), 1, 24), first = to.at.Count;
        for (int j = 0; j <= rings; j++)
            for (int i = 0; i <= sides; i++)
            {
                float t = (float)j / rings, w = i * Mathf.PI * 2f / sides;
                var n = x * Mathf.Cos(w) + y * Mathf.Sin(w);
                to.Corner(a + d * t + n * Mathf.Lerp(r0, r1, t), n, z, l, s);
            }
        Quilt(first, sides, rings);
        foreach (var (o, n, r, back) in new[] { (a, -z, r0, true), (b, z, r1, false) })
        {
            if (r < 0.025f) continue;
            int m = to.Corner(o, n, z, l, s);
            for (int i = 0; i <= sides; i++)
            {
                float w = i * Mathf.PI * 2f / sides;
                to.Corner(o + (x * Mathf.Cos(w) + y * Mathf.Sin(w)) * r, n, z, l, s);
            }
            for (int i = 0; i < sides; i++)
                if (back) to.Tri(m, m + 2 + i, m + 1 + i);
                else to.Tri(m, m + 1 + i, m + 2 + i);
        }
        to.small = false;
    }

    void Quilt(int first, int wide, int high)
    {
        for (int j = 0; j < high; j++)
            for (int i = 0; i < wide; i++)
            {
                int k = first + j * (wide + 1) + i, l = k + 1, m = k + wide + 1, o = m + 1;
                to.Tri(k, l, m);
                to.Tri(l, o, m);
            }
    }

    public void Turned(string look, Vector3 foot, int sides, params (float r, float y)[] form)
    {
        byte l = HollowLook.Of(look), s = Shade();
        int first = to.at.Count, n = form.Length;
        float widest = 0f;
        foreach (var (r, _) in form) widest = Mathf.Max(widest, r);
        if (far && widest < 0.5f) return;
        to.small = widest < 0.27f;
        if (widest < 0.17f && form.Length > 6)
        {
            var fewer = new List<(float r, float y)>();
            for (int i = 0; i < form.Length; i++)
                if (i % 2 == 0 || i == form.Length - 1) fewer.Add(form[i]);
            form = fewer.ToArray();
            n = form.Length;
        }
        sides = Mathf.Min(sides, widest < 0.06f ? 4 : widest < 0.13f ? 6 : widest < 0.3f ? 9 : 24);
        for (int j = 0; j < n; j++)
        {
            var (r, y) = form[j];
            var (ra, ya) = form[Mathf.Max(0, j - 1)];
            var (rb, yb) = form[Mathf.Min(n - 1, j + 1)];
            float dr = rb - ra, dy = yb - ya, m = Mathf.Max(1e-5f, Mathf.Sqrt(dr * dr + dy * dy));
            for (int i = 0; i <= sides; i++)
            {
                float w = i * Mathf.PI * 2f / sides, c = Mathf.Cos(w), q = Mathf.Sin(w);
                to.Corner(f.P(foot.x + c * r, foot.y + y, foot.z + q * r), f.D(new Vector3(c * dy / m, -dr / m, q * dy / m)).normalized, f.y, l, s);
            }
        }
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < sides; i++)
            {
                int k = first + j * (sides + 1) + i, a = k + 1, b = k + sides + 1, c = b + 1;
                to.Tri(k, b, a);
                to.Tri(a, b, c);
            }
        to.small = false;
    }

    public void Sheet(string look, int wide, int high, Func<float, float, Vector3> at)
    {
        byte l = HollowLook.Of(look), s = Shade(0.3f);
        if (far)
        {
            wide = Mathf.Max(2, Mathf.Min(6, wide / 4));
            high = Mathf.Max(1, Mathf.Min(3, high / 3));
        }
        int first = to.at.Count;
        const float e = 0.01f;
        for (int j = 0; j <= high; j++)
            for (int i = 0; i <= wide; i++)
            {
                float u = (float)i / wide, v = (float)j / high;
                Vector3 p = at(u, v), du = at(u + e, v) - at(u - e, v), dv = at(u, v + e) - at(u, v - e);
                to.Corner(f.P(p), f.D(Vector3.Cross(du, dv).normalized), f.D(dv.normalized), l, s);
            }
        Quilt(first, wide, high);
    }

    public void Hung(string look, Vector3 a, Vector3 b, float drop, float folds = 0.05f, float sag = 0.06f)
    {
        var d = b - a;
        float long_ = new Vector2(d.x, d.z).magnitude, phase = Any(0f, 6f), waves = Mathf.Max(1f, Mathf.Round(long_ / Any(0.22f, 0.36f)));
        var side = new Vector3(-d.z, 0f, d.x) / Mathf.Max(long_, 1e-4f);
        Sheet(look, Mathf.Clamp((int)(waves * 4f), 4, 40), Mathf.Clamp(Mathf.CeilToInt(drop / 0.45f), 2, 8), (u, v) =>
            a + d * u + Vector3.down * (drop * v + sag * 4f * u * (1f - u)) + side * (folds * (0.45f + 0.55f * v) * (Mathf.Sin(u * waves * 6.283f + phase) + 0.35f * Mathf.Sin(u * waves * 2.7f + phase * 2f + v))));
    }

    public void Lid(string look, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float sag)
    {
        float phase = Any(0f, 6f);
        Sheet(look, 9, 9, (u, v) =>
        {
            var p = Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(d, c, u), v);
            return p + Vector3.down * (sag * (1f - (2f * u - 1f) * (2f * u - 1f)) * (1f - (2f * v - 1f) * (2f * v - 1f)) + 0.03f * Mathf.Sin(u * 9f + phase) * Mathf.Sin(v * 7f));
        });
    }

    public void Stone(string look, Vector3 middle, Vector3 half, float turn, float lean, float rough = 0.22f, int cuts = 5)
    {
        byte l = HollowLook.Of(look), s = Shade(0.35f);
        int seed = Mathf.FloorToInt(Any() * 9000f);
        if (far && Mathf.Max(half.x, half.z) < 0.5f) return;
        if (far) cuts = Mathf.Max(2, cuts / 3);
        var q = Quaternion.Euler(lean, turn, lean * 0.6f);
        int first = to.at.Count;
        var made = new Dictionary<(int, int, int), int>();
        int Point(int i, int j, int k)
        {
            if (made.TryGetValue((i, j, k), out int have)) return have;
            var p = new Vector3(2f * i / cuts - 1f, 2f * j / cuts - 1f, 2f * k / cuts - 1f);
            float big = Mathf.Max(Mathf.Abs(p.x), Mathf.Max(Mathf.Abs(p.y), Mathf.Abs(p.z)));
            var round = p.normalized * big;
            p = Vector3.Lerp(p, round * 1.12f, 0.33f);
            p += new Vector3(GorgeNoise.At(p.x * 1.7f, p.y * 1.7f, p.z * 1.7f, seed), GorgeNoise.At(p.x * 1.7f, p.y * 1.7f, p.z * 1.7f, seed + 1), GorgeNoise.At(p.x * 1.7f, p.y * 1.7f, p.z * 1.7f, seed + 2)) * rough;
            var at = f.P(middle + q * new Vector3(p.x * half.x, p.y * half.y, p.z * half.z));
            return made[(i, j, k)] = to.Corner(at, Vector3.zero, Vector3.up, l, s);
        }
        for (int face = 0; face < 6; face++)
            for (int a = 0; a < cuts; a++)
                for (int b = 0; b < cuts; b++)
                {
                    int At(int u, int v) => face switch
                    {
                        0 => Point(cuts, u, v),
                        1 => Point(0, v, u),
                        2 => Point(v, cuts, u),
                        3 => Point(u, 0, v),
                        4 => Point(u, v, cuts),
                        _ => Point(v, u, 0),
                    };
                    int p = At(a, b), r = At(a + 1, b), t = At(a + 1, b + 1), o = At(a, b + 1);
                    to.Tri(p, r, t);
                    to.Tri(p, t, o);
                }
        Smoothed(first);
    }

    void Smoothed(int first)
    {
        var middle = Vector3.zero;
        for (int i = first; i < to.at.Count; i++) middle += to.at[i];
        middle /= to.at.Count - first;
        for (int t = to.tris.Count - 3; t >= 0; t -= 3)
        {
            int a = to.tris[t], b = to.tris[t + 1], c = to.tris[t + 2];
            if (a < first || b < first || c < first) break;
            var n = Vector3.Cross(to.at[b] - to.at[a], to.at[c] - to.at[a]);
            to.way[a] += n;
            to.way[b] += n;
            to.way[c] += n;
        }
        for (int i = first; i < to.way.Count; i++) to.way[i] = to.way[i].normalized * (Vector3.Dot(to.way[i], to.at[i] - middle) < 0f ? -1f : 1f);
    }

    public void Drip(string look, Vector3 at, float r, float long_, bool down, int sides = 9)
    {
        byte l = HollowLook.Of(look), s = Shade(0.35f);
        int rings = Mathf.Clamp((int)(long_ / 1.1f) + 3, 4, 14), first = to.at.Count, seed = Mathf.FloorToInt(Any() * 9000f);
        if (far && long_ < 2.6f) return;
        if (far)
        {
            sides = 5;
            rings = Mathf.Max(3, rings / 2);
        }
        float way = down ? -1f : 1f;
        for (int j = 0; j <= rings; j++)
            for (int i = 0; i <= sides; i++)
            {
                float t = (float)j / rings, w = (i % sides) * Mathf.PI * 2f / sides;
                float c = Mathf.Cos(w), q = Mathf.Sin(w), wide = r * (down ? 0.13f * (1f - t) + 0.87f * Mathf.Pow(1f - t, 1.6f) : 0.35f * (1f - t) + 0.65f * Mathf.Pow(1f - t * t * t, 0.7f) * (1f - 0.45f * t)) * (1f + 0.25f * GorgeNoise.At(c * 1.8f, t * 5f, q * 1.8f, seed)) * (1f + 0.1f * Mathf.Sin(t * rings * 2.1f)) + (t < 1f ? 0.02f : 0f);
                var lean = new Vector3(GorgeNoise.At(t * 2f, 1f, 1f, seed), 0f, GorgeNoise.At(t * 2f, 5f, 1f, seed)) * (r * 0.25f * t);
                to.Corner(f.P(at + new Vector3(c * wide, way * long_ * t, q * wide) + lean), Vector3.zero, Vector3.up, l, s);
            }
        for (int j = 0; j < rings; j++)
            for (int i = 0; i < sides; i++)
            {
                int k = first + j * (sides + 1) + i, a = k + 1, b = k + sides + 1, d = b + 1;
                if (down)
                {
                    to.Tri(k, a, b);
                    to.Tri(a, d, b);
                }
                else
                {
                    to.Tri(k, b, a);
                    to.Tri(a, b, d);
                }
            }
        for (int t = to.tris.Count - 3; t >= 0; t -= 3)
        {
            int a = to.tris[t], b = to.tris[t + 1], c = to.tris[t + 2];
            if (a < first) break;
            var n = Vector3.Cross(to.at[b] - to.at[a], to.at[c] - to.at[a]);
            to.way[a] += n;
            to.way[b] += n;
            to.way[c] += n;
        }
        for (int j = 0; j <= rings; j++)
        {
            int a = first + j * (sides + 1), b = a + sides;
            var n = to.way[a] + to.way[b];
            to.way[a] = to.way[b] = n;
        }
        for (int i = first; i < to.way.Count; i++) 
        {
            int ring = (i - first) / (sides + 1);
            var axis = Vector3.zero;
            for (int q = 0; q < sides; q++) axis += to.at[first + ring * (sides + 1) + q];
            axis /= sides;
            var n = to.way[i].sqrMagnitude > 1e-12f ? to.way[i].normalized : Vector3.up * way;
            to.way[i] = Vector3.Dot(n, to.at[i] - axis) < -1e-5f ? -n : n;
        }
    }

    public void Guard(Vector3 a, Vector3 b, float high = 1f)
    {
        if (far) return;
        Vector3 p = f.P(a), q = f.P(b), up = Vector3.up * high;
        guards.AddRange(new[] { p, q, q + up, p, q + up, p + up, p, q + up, q, p, p + up, q + up });
    }

    public HollowLamp Light(float x, float y, float z, float strength, float size = 0.12f, bool inside = false)
    {
        var l = new HollowLamp { at = f.P(x, y, z), strength = strength, size = size, inside = inside };
        lamps.Add(l);
        return l;
    }

    public void Stand(string what, float x, float y, float z, float faces, float high = 0.42f)
    {
        var d = f.D(new Vector3(Mathf.Sin(faces * Mathf.Deg2Rad), 0f, Mathf.Cos(faces * Mathf.Deg2Rad)));
        stands.Add((what, f.P(x, y, z), Mathf.Atan2(d.x, d.z), high));
    }
}

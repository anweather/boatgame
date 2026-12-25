// A software picture of the game's fish for the sea-life experiments (E1156, E1321, E1322): FishShape's faces copied as plain lists, Fish.shader's bend and beat done on the CPU, and a small z-buffered canvas seen from a 60 degree eye, so a pose can be pictured and its pixels counted without Unity.
using System;
using System.Collections.Generic;
using UnityEngine;

public struct FishPose
{
    public float beat, strength, bend, finsDown, hunch, headSwing;
}

public sealed class FishSolid
{
    public readonly List<Vector3> at = new();
    public readonly List<bool> pectoral = new();
    public readonly Color back, belly;

    public FishSolid(FishKind kind, bool pectorals)
    {
        back = kind.back.linear;
        belly = kind.belly.linear;
        bool shark = kind == FishKind.Shark, reef = kind == FishKind.Reef;
        float deep = reef ? 0.2f : shark ? 0.09f : 0.11f, wide = shark ? 0.08f : 0.045f;
        var nose = new Vector3(0f, 0f, 0.5f);
        var root = new Vector3(0f, 0f, -0.3f);
        Vector3[] Ring(float z, float scale) => new[]
        {
            new Vector3(wide * scale, 0f, z), new Vector3(0f, deep * scale, z), new Vector3(-wide * scale, 0f, z), new Vector3(0f, -deep * scale * 0.9f, z),
        };
        var fore = Ring(0.22f, 1f);
        var aft = Ring(-0.08f, 0.8f);
        for (int i = 0; i < 4; i++)
        {
            int j = (i + 1) % 4;
            Tri(nose, fore[j], fore[i]);
            Tri(fore[i], fore[j], aft[j]);
            Tri(fore[i], aft[j], aft[i]);
            Tri(root, aft[i], aft[j]);
        }
        float fin = shark ? 0.2f : 0.16f;
        Tri(root, new Vector3(0f, fin, -0.5f), new Vector3(0f, 0f, -0.4f));
        Tri(root, new Vector3(0f, 0f, -0.4f), new Vector3(0f, -fin * (shark ? 0.6f : 1f), -0.5f));
        float top = shark ? 0.2f : 0.07f;
        Tri(new Vector3(0f, deep * 0.95f, 0.16f), new Vector3(0f, deep + top, -0.02f), new Vector3(0f, deep * 0.8f, -0.1f));
        if (!pectorals) return;
        for (int side = -1; side <= 1; side += 2)
        {
            Tri(new Vector3(side * wide * 0.8f, -deep * 0.3f, 0.2f), new Vector3(side * 0.28f, -deep * 0.3f, 0.02f), new Vector3(side * wide * 0.8f, -deep * 0.3f, 0.07f));
            for (int k = 1; k <= 3; k++) pectoral[^k] = true;
        }
    }

    void Tri(Vector3 a, Vector3 b, Vector3 c)
    {
        at.Add(a); at.Add(b); at.Add(c);
        for (int i = 0; i < 3; i++) pectoral.Add(false);
    }

    public Vector3 Posed(int i, in FishPose pose)
    {
        var p = at[i];
        float along = Mathf.InverseLerp(0.5f, -0.5f, p.z);
        if (pectoral[i] && pose.finsDown > 0f)
        {
            float side = Mathf.Sign(p.x), hinge = 0.064f, reach = Mathf.Abs(p.x) - hinge;
            p.x = side * (hinge + reach * Mathf.Cos(pose.finsDown));
            p.y -= reach * Mathf.Sin(pose.finsDown);
        }
        p.x += Mathf.Sin(pose.beat - along * 4.5f) * pose.strength * (0.02f + 0.16f * along * along);
        float bendAt = along - 0.3f;
        p.x += pose.bend * bendAt * bendAt;
        float ahead = Mathf.Max(0f, 0.4f - along);
        p.y -= pose.hunch * (along - 0.4f) * (along - 0.4f);
        p.x += pose.headSwing * ahead * ahead;
        return p;
    }

    public void Draw(FishCanvas on, Vector3 where, Vector3 going, float size, in FishPose pose, Func<Vector3, Color, Color> lit)
    {
        var facing = going.sqrMagnitude > 1e-6f ? Quaternion.LookRotation(going.normalized, Vector3.up) : Quaternion.identity;
        for (int i = 0; i < at.Count; i += 3)
        {
            Vector3 a = Posed(i, pose), b = Posed(i + 1, pose), c = Posed(i + 2, pose);
            float high = (at[i].y + at[i + 1].y + at[i + 2].y) / 3f;
            var normal = facing * Vector3.Cross(b - a, c - a).normalized;
            var paint = Color.Lerp(belly, back, Mathf.SmoothStep(0f, 1f, (high + 0.02f) / 0.07f));
            Vector3 wa = where + facing * (a * size), wb = where + facing * (b * size), wc = where + facing * (c * size);
            float light = 0.55f + 0.45f * Mathf.Abs(Vector3.Dot(normal, new Vector3(0.3f, 0.87f, 0.4f)));
            on.Face(wa, wb, wc, lit((wa + wb + wc) / 3f, new Color(paint.r * light, paint.g * light, paint.b * light)));
        }
    }
}

public sealed class FishCanvas
{
    public readonly int width, height;
    const int Fine = 3;
    readonly int w, h;
    readonly float[] near;
    readonly Color[] paint;
    public readonly bool[] marked;
    public bool marking;
    readonly Vector3 eye;
    readonly Vector3 right, up, ahead;
    readonly float scale;

    public FishCanvas(int width, int height, Vector3 eye, Vector3 toward, float linesOfScreen, Func<Vector3, Color> behind)
    {
        this.width = width;
        this.height = height;
        this.eye = eye;
        w = width * Fine;
        h = height * Fine;
        near = new float[w * h];
        paint = new Color[w * h];
        marked = new bool[w * h];
        ahead = (toward - eye).normalized;
        right = Vector3.Cross(Vector3.up, ahead).normalized;
        up = Vector3.Cross(ahead, right);
        scale = linesOfScreen * Fine / (2f * Mathf.Tan(30f * Mathf.Deg2Rad));
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                near[y * w + x] = float.MaxValue;
                paint[y * w + x] = behind((ahead * scale + right * (x + 0.5f - w * 0.5f) + up * (h * 0.5f - y - 0.5f)).normalized);
            }
    }

    bool Seen(Vector3 p, out Vector3 at)
    {
        var d = p - eye;
        float z = Vector3.Dot(d, ahead);
        at = new Vector3(w * 0.5f + Vector3.Dot(d, right) / Mathf.Max(z, 1e-3f) * scale, h * 0.5f - Vector3.Dot(d, up) / Mathf.Max(z, 1e-3f) * scale, z);
        return z > 0.1f;
    }

    public void Face(Vector3 a, Vector3 b, Vector3 c, Color flat) => Face(a, b, c, flat, flat, flat);

    public void Face(Vector3 a, Vector3 b, Vector3 c, Color ca, Color cb, Color cc)
    {
        if (!Seen(a, out var p) || !Seen(b, out var q) || !Seen(c, out var r)) return;
        float area = (q.x - p.x) * (r.y - p.y) - (q.y - p.y) * (r.x - p.x);
        if (Mathf.Abs(area) < 1e-6f) return;
        int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(p.x, Mathf.Min(q.x, r.x)))), x1 = Mathf.Min(w - 1, Mathf.CeilToInt(Mathf.Max(p.x, Mathf.Max(q.x, r.x))));
        int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(p.y, Mathf.Min(q.y, r.y)))), y1 = Mathf.Min(h - 1, Mathf.CeilToInt(Mathf.Max(p.y, Mathf.Max(q.y, r.y))));
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float px = x + 0.5f, py = y + 0.5f;
                float u = ((q.x - px) * (r.y - py) - (q.y - py) * (r.x - px)) / area, v = ((r.x - px) * (p.y - py) - (r.y - py) * (p.x - px)) / area, t = 1f - u - v;
                if (u < 0f || v < 0f || t < 0f) continue;
                float z = 1f / (u / p.z + v / q.z + t / r.z);
                int k = y * w + x;
                if (z >= near[k]) continue;
                near[k] = z;
                paint[k] = new Color(ca.r * u + cb.r * v + cc.r * t, ca.g * u + cb.g * v + cc.g * t, ca.b * u + cb.b * v + cc.b * t);
                marked[k] = marking;
            }
    }

    public float Marked()
    {
        int n = 0;
        foreach (bool m in marked) if (m) n++;
        return n / (float)(Fine * Fine);
    }

    public (float wide, float high) MarkedBox()
    {
        int x0 = w, x1 = -1, y0 = h, y1 = -1;
        for (int k = 0; k < marked.Length; k++)
            if (marked[k])
            {
                x0 = Mathf.Min(x0, k % w); x1 = Mathf.Max(x1, k % w);
                y0 = Mathf.Min(y0, k / w); y1 = Mathf.Max(y1, k / w);
            }
        return x1 < 0 ? (0f, 0f) : ((x1 - x0 + 1) / (float)Fine, (y1 - y0 + 1) / (float)Fine);
    }

    public FishPng Picture()
    {
        var png = new FishPng(width, height);
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                float r = 0f, g = 0f, b = 0f;
                for (int j = 0; j < Fine; j++)
                    for (int i = 0; i < Fine; i++)
                    {
                        var c = paint[(y * Fine + j) * w + x * Fine + i];
                        r += c.r; g += c.g; b += c.b;
                    }
                float n = Fine * Fine;
                png.Set(x, y, Mathf.Pow(Mathf.Max(r / n, 0f), 0.4545f), Mathf.Pow(Mathf.Max(g / n, 0f), 0.4545f), Mathf.Pow(Mathf.Max(b / n, 0f), 0.4545f));
            }
        return png;
    }
}

public static class SeenUnderWater
{
    public const float SeeFor = 22f;
    static readonly Color Water = new(0.012f, 0.13f, 0.32f);

    public static float Seen(float metres)
    {
        float thick = 1.2f / SeeFor * metres;
        return Mathf.Exp(-thick * thick);
    }

    public static Color Behind(Vector3 way) => Times(Water, way.y > 0f ? Mathf.Lerp(1f, 2.4f, Mathf.SmoothStep(0f, 1f, way.y / 0.9f)) : Mathf.Lerp(1f, 0.06f, Mathf.SmoothStep(0f, 1f, -way.y / 0.85f)));

    static Color Times(Color c, float k) => new(c.r * k, c.g * k, c.b * k);

    public static Func<Vector3, Color, Color> From(Vector3 eye) => (at, c) => Color.Lerp(Behind((at - eye).normalized), Times(c, 0.8f), Seen((at - eye).magnitude));
}

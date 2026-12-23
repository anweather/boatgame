// A small software rasteriser for kit meshes (T112): a KitMesh's skins drawn depth-buffered and flat-shaded under a noon sun and sky light, each look in its own colour, with outlines where the depth or the face turns, into a Picture.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class KitRaster
{
    public static readonly Vector3 ToSun = new Vector3(-0.32f, 0.86f, -0.4f).normalized;
    public const float SunShare = 0.68f, SkyShare = 0.3f, GroundBounce = 0.06f;
    public static readonly Color SkyTop = new Color(0.52f, 0.68f, 0.86f), SkyLow = new Color(0.82f, 0.87f, 0.9f), FarGround = new Color(0.56f, 0.6f, 0.55f);

    public readonly int width, height, fine;
    readonly int w, h;
    readonly float[] depth;
    readonly Color[] colour;
    readonly Vector3[] facing;
    readonly int[] owner;
    Vector3 eye, right, up, forward;
    float focal;

    public KitRaster(int width, int height, int fine = 2)
    {
        this.width = width;
        this.height = height;
        this.fine = fine;
        w = width * fine;
        h = height * fine;
        depth = new float[w * h];
        colour = new Color[w * h];
        facing = new Vector3[w * h];
        owner = new int[w * h];
        Clear();
    }

    public void Clear()
    {
        for (int y = 0; y < h; y++)
        {
            float t = (float)y / Mathf.Max(1, h - 1);
            var c = Linear(Color.Lerp(SkyTop, SkyLow, t));
            for (int x = 0; x < w; x++)
            {
                int k = y * w + x;
                depth[k] = float.PositiveInfinity;
                colour[k] = c;
                facing[k] = Vector3.zero;
                owner[k] = 0;
            }
        }
    }

    public void Look(Vector3 from, Vector3 at, float verticalFov)
    {
        eye = from;
        forward = (at - from).normalized;
        right = Vector3.Cross(Vector3.up, forward).normalized;
        if (right.sqrMagnitude < 1e-6f) right = Vector3.right;
        up = Vector3.Cross(forward, right);
        focal = h * 0.5f / Mathf.Tan(verticalFov * 0.5f * Mathf.Deg2Rad);
        Backdrop();
    }

    void Backdrop()
    {
        var sky = Linear(SkyTop);
        var low = Linear(SkyLow);
        var ground = Linear(FarGround);
        for (int y = 0; y < h; y++)
        {
            float rise = (forward + up * ((h * 0.5f - y - 0.5f) / focal)).normalized.y;
            var c = rise < 0f ? Color.Lerp(ground, low, Mathf.Clamp01(1f + rise * 12f) * 0.6f) : Color.Lerp(low, sky, Mathf.Clamp01(rise * 2.5f));
            for (int x = 0; x < w; x++)
                if (owner[y * w + x] == 0) colour[y * w + x] = c;
        }
    }

    public void LookWithFocal(Vector3 from, Vector3 at, float pixelsPerRadian)
    {
        Look(from, at, 60f);
        focal = pixelsPerRadian * fine;
        Backdrop();
    }

    public int Covered(int id)
    {
        int n = 0;
        for (int k = 0; k < owner.Length; k++)
            if (owner[k] == id) n++;
        return n / (fine * fine);
    }

    public void Draw(KitMesh mesh, Func<string, Color> colourOf, int id = 1)
    {
        foreach (var skin in mesh.skins)
        {
            var c = Linear(colourOf(skin.look));
            for (int t = 0; t + 2 < skin.triangles.Count; t += 3)
            {
                int a = skin.triangles[t], b = skin.triangles[t + 1], d = skin.triangles[t + 2];
                Triangle(skin.vertices[a], skin.vertices[b], skin.vertices[d], skin.normals[a], c, id);
            }
        }
    }

    public void Draw(BuiltParts.Part part, Color srgb, int id)
    {
        var c = Linear(srgb);
        foreach (var piece in PartsMesh.Build(new[] { part }).Values)
            for (int t = 0; t + 2 < piece.triangles.Count; t += 3)
            {
                int a = piece.triangles[t], b = piece.triangles[t + 1], d = piece.triangles[t + 2];
                Triangle(piece.vertices[a], piece.vertices[b], piece.vertices[d], piece.normals[a], c, id);
            }
    }

    public void Draw(ForestShapes.Shape shape, Vector3 at, Quaternion turn, Vector3 size, int id)
    {
        Vector3 P(int i) => at + turn * Vector3.Scale(shape.verts[i], size);
        for (int t = 0; t + 2 < shape.tris.Count; t += 3)
        {
            int a = shape.tris[t], b = shape.tris[t + 1], c = shape.tris[t + 2];
            Vector3 pa = P(a), pb = P(b), pc = P(c);
            var colour = Color.Lerp(Color.Lerp(shape.colors[a], shape.colors[b], 0.5f), shape.colors[c], 1f / 3f);
            Triangle(pa, pb, pc, Vector3.Cross(pb - pa, pc - pa), colour, id);
        }
    }

    public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color srgb, int id)
    {
        var n = Vector3.Cross(b - a, c - a).normalized;
        var lin = Linear(srgb);
        Triangle(a, b, c, n, lin, id);
        Triangle(a, c, d, n, lin, id);
    }

    public void Box(Vector3 lo, Vector3 hi, Color srgb, int id)
    {
        Vector3 P(int i) => new Vector3((i & 1) == 0 ? lo.x : hi.x, (i & 2) == 0 ? lo.y : hi.y, (i & 4) == 0 ? lo.z : hi.z);
        Quad(P(2), P(6), P(7), P(3), srgb, id);
        Quad(P(0), P(1), P(5), P(4), srgb, id);
        Quad(P(0), P(2), P(3), P(1), srgb, id);
        Quad(P(4), P(5), P(7), P(6), srgb, id);
        Quad(P(0), P(4), P(6), P(2), srgb, id);
        Quad(P(1), P(3), P(7), P(5), srgb, id);
    }

    const float Near = 0.05f;

    void Triangle(Vector3 a, Vector3 b, Vector3 c, Vector3 normal, Color linear, int id, bool clipped = false)
    {
        var va = View(a);
        var vb = View(b);
        var vc = View(c);
        if (!clipped && va.z < Near && vb.z < Near && vc.z < Near) return;
        if (clipped)
        {
            va.z = Mathf.Max(va.z, Near);
            vb.z = Mathf.Max(vb.z, Near);
            vc.z = Mathf.Max(vc.z, Near);
        }
        else if (va.z < Near || vb.z < Near || vc.z < Near)
        {
            var kept = Clipped(new[] { a, b, c }, new[] { va.z, vb.z, vc.z });
            for (int i = 1; i + 1 < kept.Count; i++) Triangle(kept[0], kept[i], kept[i + 1], normal, linear, id, true);
            return;
        }
        var n = normal.sqrMagnitude > 1e-8f ? normal.normalized : Vector3.Cross(b - a, c - a).normalized;
        if (Vector3.Dot(n, eye - (a + b + c) / 3f) < 0f) n = -n;
        var lit = Shade(linear, n);
        Vector2 pa = Screen(va), pb = Screen(vb), pc = Screen(vc);
        float area = Edge(pa, pb, pc);
        if (Mathf.Abs(area) < 1e-9f) return;
        int x0 = Mathf.Max(0, (int)Mathf.Floor(Mathf.Min(pa.x, Mathf.Min(pb.x, pc.x))));
        int x1 = Mathf.Min(w - 1, (int)Mathf.Ceil(Mathf.Max(pa.x, Mathf.Max(pb.x, pc.x))));
        int y0 = Mathf.Max(0, (int)Mathf.Floor(Mathf.Min(pa.y, Mathf.Min(pb.y, pc.y))));
        int y1 = Mathf.Min(h - 1, (int)Mathf.Ceil(Mathf.Max(pa.y, Mathf.Max(pb.y, pc.y))));
        float ia = 1f / va.z, ib = 1f / vb.z, ic = 1f / vc.z;
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                var p = new Vector2(x + 0.5f, y + 0.5f);
                float wa = Edge(pb, pc, p) / area, wb = Edge(pc, pa, p) / area, wc = Edge(pa, pb, p) / area;
                if (wa < 0f || wb < 0f || wc < 0f) continue;
                float z = 1f / (wa * ia + wb * ib + wc * ic);
                int k = y * w + x;
                if (z >= depth[k]) continue;
                depth[k] = z;
                colour[k] = lit;
                facing[k] = n;
                owner[k] = id;
            }
    }

    static List<Vector3> Clipped(Vector3[] p, float[] z)
    {
        var kept = new List<Vector3>();
        float at = Near * 1.001f;
        for (int i = 0; i < p.Length; i++)
        {
            int j = (i + 1) % p.Length;
            bool inI = z[i] >= Near, inJ = z[j] >= Near;
            if (inI) kept.Add(p[i]);
            if (inI != inJ) kept.Add(Vector3.Lerp(p[i], p[j], (at - z[i]) / (z[j] - z[i])));
        }
        return kept;
    }

    static float Edge(Vector2 a, Vector2 b, Vector2 p) => (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);

    Vector3 View(Vector3 p)
    {
        var d = p - eye;
        return new Vector3(Vector3.Dot(d, right), Vector3.Dot(d, up), Vector3.Dot(d, forward));
    }

    Vector2 Screen(Vector3 v) => new Vector2(w * 0.5f + v.x / v.z * focal, h * 0.5f - v.y / v.z * focal);

    public bool On(Vector3 p, out int x, out int y)
    {
        var v = View(p);
        var s = Screen(v);
        x = (int)(s.x / fine);
        y = (int)(s.y / fine);
        return v.z > Near && x >= 0 && y >= 0 && x < width && y < height;
    }

    public static Color Shade(Color linear, Vector3 n)
    {
        float sun = Mathf.Max(0f, Vector3.Dot(n, ToSun));
        float sky = 0.5f + 0.5f * n.y;
        float light = SunShare * sun + SkyShare * (0.55f + 0.45f * sky) + GroundBounce * (1f - sky);
        return new Color(linear.r * light, linear.g * light, linear.b * light);
    }

    public static Color Linear(Color s) => new Color(ToLinear(s.r), ToLinear(s.g), ToLinear(s.b));

    static float ToLinear(float v) => v <= 0.04045f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);

    static float ToSrgb(float v)
    {
        v = Mathf.Clamp01(v);
        return v <= 0.0031308f ? v * 12.92f : 1.055f * Mathf.Pow(v, 1f / 2.4f) - 0.055f;
    }

    bool Outline(int x, int y)
    {
        int k = y * w + x;
        if (owner[k] == 0) return false;
        float z = depth[k];
        foreach (var (dx, dy) in new[] { (1, 0), (0, 1), (-1, 0), (0, -1) })
        {
            int nx = x + dx, ny = y + dy;
            if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
            int m = ny * w + nx;
            if (owner[m] == 0) return true;
            if (depth[m] - z > 0.04f * z + 0.05f) return true;
            if (Vector3.Dot(facing[m], facing[k]) < 0.8f && depth[m] > z) return true;
        }
        return false;
    }

    public Picture Picture(bool inked = true)
    {
        var pic = new Picture(width, height);
        Into(pic, 0, 0, 1, inked);
        return pic;
    }

    public void Into(Picture pic, int ox, int oy, int magnify, bool inked = true)
    {
        var lines = new bool[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++) lines[y * w + x] = inked && Outline(x, y);
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                float r = 0f, g = 0f, b = 0f;
                for (int sy = 0; sy < fine; sy++)
                    for (int sx = 0; sx < fine; sx++)
                    {
                        int k = (y * fine + sy) * w + x * fine + sx;
                        var c = colour[k];
                        if (lines[k]) c = new Color(c.r * 0.35f, c.g * 0.35f, c.b * 0.35f);
                        r += c.r;
                        g += c.g;
                        b += c.b;
                    }
                float s = 1f / (fine * fine);
                float cr = ToSrgb(r * s), cg = ToSrgb(g * s), cb = ToSrgb(b * s);
                for (int my = 0; my < magnify; my++)
                    for (int mx = 0; mx < magnify; mx++) pic.Set(ox + x * magnify + mx, oy + y * magnify + my, cr, cg, cb);
            }
    }
}

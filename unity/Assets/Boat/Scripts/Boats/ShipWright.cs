using System;
using System.Collections.Generic;
using UnityEngine;

// The tools the ship made as a home (ShipMade) is built with: planks and timbers that carry the look's own painted grain along them (one strip of the painted planks a plank, Tarred, WornPlank and FreshPlank; the plain grain on a pole), bent timbers, turned spars, plates cut to an outline and strips laid over a curved sail or a hull. All of it goes into one building kit recipe as grown skins (Grown), outside her or within her rooms.
public sealed class ShipWright
{
    public readonly KitRecipe r;
    public readonly Grown g;
    public int number = 1;

    public ShipWright(string type)
    {
        r = KitRecipe.Made("ship", type, ShipPlan.Breadth, ShipPlan.Length);
        g = new Grown(r);
    }

    public bool Within { get => g.within; set => g.within = value; }

    public int Next() => number++;

    public static float U(int number, int k) => Seeded.Unit(1655, number, k);

    public static int StripsOf(string look) => CityLooks.IsShared(look) ? KitPalette.Strips(CityLooks.SharedPaint(look)) : 0;

    static float LengthOf(string look) => CityLooks.IsShared(look) ? Mathf.Max(0.5f, KitPalette.PlankLength(CityLooks.SharedPaint(look))) : 2f;

    static bool Grained(string look) => CityLooks.IsShared(look) && CityLooks.SharedPaint(look) is KitLook.Pole or KitLook.Sealed or KitLook.Adzed;

    public static Vector2 Uv(string look, int key, float along, float across)
    {
        if (look is CityLooks.DeckWood or CityLooks.DeckWoodTrod) return AboardPaint.OnWood(0f, 0f, along - 5f * Mathf.Floor(along / 5f), 5f, 0) + new Vector2(U(key, 71) + 0.19f * across, 0f);
        int strips = StripsOf(look);
        if (strips > 0) return new Vector2(along / LengthOf(look) + U(key, 71), (PartsMesh.StripOf(key, strips) + 0.5f + (across - 0.5f) * KitPalette.StripFill) / strips);
        return Grained(look) ? new Vector2(along * 0.7f + U(key, 71), across * 0.35f + U(key, 72)) : Vector2.one * 0.5f;
    }

    public void Quad(string look, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud, Vector3 toward, Vector3? na = null, Vector3? nb = null, Vector3? nc = null, Vector3? nd = null)
    {
        var n = Vector3.Cross(b - a, c - a);
        if (n.sqrMagnitude < 1e-10f) n = Vector3.Cross(c - a, d - a);
        if (n.sqrMagnitude < 1e-12f) return;
        n = n.normalized;
        if (Vector3.Dot(n, toward) < 0f) n = -n;
        var s = g.Of(look);
        int at = s.vertices.Count;
        void V(Vector3 p, Vector2 uv, Vector3 normal)
        {
            GrownSkin.Lay(s.uvs, s.vertices.Count, uv);
            s.vertices.Add(p);
            s.normals.Add(normal);
        }
        V(a, ua, na ?? n);
        V(b, ub, nb ?? n);
        V(c, uc, nc ?? n);
        V(d, ud, nd ?? n);
        void Tri(int i, int j, int k)
        {
            var cross = Vector3.Cross(s.vertices[at + j] - s.vertices[at + i], s.vertices[at + k] - s.vertices[at + i]);
            if (cross.sqrMagnitude < 1e-12f) return;
            if (Vector3.Dot(cross, n) < 0f) (j, k) = (k, j);
            s.triangles.Add(at + i);
            s.triangles.Add(at + j);
            s.triangles.Add(at + k);
        }
        Tri(0, 1, 2);
        Tri(0, 2, 3);
    }

    public void Flat(string look, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 toward, int key = 0)
    {
        float along = (b - a).magnitude;
        Quad(look, a, b, c, d, Uv(look, key, 0f, 0f), Uv(look, key, along, 0f), Uv(look, key, along, 1f), Uv(look, key, 0f, 1f), toward);
    }

    public void Timber(string look, Vector3 a, Vector3 b, float wide, float high, Vector3 up, bool ends = true, bool under = true)
    {
        var way = (b - a).normalized;
        if (Mathf.Abs(Vector3.Dot(way, up.normalized)) > 0.99f) up = Mathf.Abs(way.z) < 0.9f ? Vector3.forward : Vector3.right;
        var side = Vector3.Cross(up, way).normalized;
        up = Vector3.Cross(way, side).normalized;
        int key = Next();
        float along = (b - a).magnitude;
        Vector3 P(float t, float x, float y) => (t < 0.5f ? a : b) + side * (x * wide * 0.5f) + up * (y * high * 0.5f);
        void Side(float x0, float y0, float x1, float y1, Vector3 toward) => Quad(look, P(0, x0, y0), P(1, x0, y0), P(1, x1, y1), P(0, x1, y1), Uv(look, key, 0f, 0f), Uv(look, key, along, 0f), Uv(look, key, along, 1f), Uv(look, key, 0f, 1f), toward);
        Side(-1, 1, 1, 1, up);
        if (under) Side(-1, -1, 1, -1, -up);
        Side(1, -1, 1, 1, side);
        Side(-1, -1, -1, 1, -side);
        if (!ends) return;
        foreach (float t in new[] { 0f, 1f }) Quad(look, P(t, -1, -1), P(t, 1, -1), P(t, 1, 1), P(t, -1, 1), Uv(look, key, 0f, 0.2f), Uv(look, key, 0f, 0.8f), Uv(look, key, 0.1f, 0.8f), Uv(look, key, 0.1f, 0.2f), t < 0.5f ? -way : way);
    }

    public void Box(string look, Vector3 centre, Vector3 size, Quaternion? turned = null)
    {
        var turn = turned ?? Quaternion.identity;
        if (size.z >= size.x && size.z >= size.y) Timber(look, centre - turn * Vector3.forward * size.z * 0.5f, centre + turn * Vector3.forward * size.z * 0.5f, size.x, size.y, turn * Vector3.up);
        else if (size.x >= size.y) Timber(look, centre - turn * Vector3.right * size.x * 0.5f, centre + turn * Vector3.right * size.x * 0.5f, size.z, size.y, turn * Vector3.up);
        else Timber(look, centre - turn * Vector3.up * size.y * 0.5f, centre + turn * Vector3.up * size.y * 0.5f, size.z, size.x, turn * Vector3.right);
    }

    public void Bent(string look, IReadOnlyList<Vector3> path, Func<float, float> wide, Func<float, float> high, Vector3 up, bool ends = true)
    {
        int n = path.Count, key = Next();
        float run = 0f;
        var rows = new Vector3[n][];
        var at = new float[n];
        for (int i = 0; i < n; i++)
        {
            var way = (path[Mathf.Min(n - 1, i + 1)] - path[Mathf.Max(0, i - 1)]).normalized;
            var side = Vector3.Cross(up, way).normalized;
            var top = Vector3.Cross(way, side).normalized;
            float t = i / (float)(n - 1), w = wide(t) * 0.5f, h = high(t) * 0.5f;
            if (i > 0) run += (path[i] - path[i - 1]).magnitude;
            at[i] = run;
            rows[i] = new[] { path[i] - side * w - top * h, path[i] + side * w - top * h, path[i] + side * w + top * h, path[i] - side * w + top * h };
        }
        for (int i = 1; i < n; i++)
            for (int k = 0; k < 4; k++)
            {
                int e = (k + 1) % 4;
                var mid = (path[i] + path[i - 1]) * 0.5f;
                Quad(look, rows[i - 1][k], rows[i][k], rows[i][e], rows[i - 1][e], Uv(look, key, at[i - 1], 0f), Uv(look, key, at[i], 0f), Uv(look, key, at[i], 1f), Uv(look, key, at[i - 1], 1f), (rows[i][k] + rows[i][e] + rows[i - 1][k] + rows[i - 1][e]) * 0.25f - mid);
            }
        if (!ends) return;
        Quad(look, rows[0][0], rows[0][1], rows[0][2], rows[0][3], Uv(look, key, 0f, 0f), Uv(look, key, 0f, 1f), Uv(look, key, 0.1f, 1f), Uv(look, key, 0.1f, 0f), path[0] - path[1]);
        Quad(look, rows[n - 1][0], rows[n - 1][1], rows[n - 1][2], rows[n - 1][3], Uv(look, key, 0f, 0f), Uv(look, key, 0f, 1f), Uv(look, key, 0.1f, 1f), Uv(look, key, 0.1f, 0f), path[n - 1] - path[n - 2]);
    }

    public void Spar(string look, IReadOnlyList<Vector3> path, Func<float, float> round, int sides = 8, bool capped = true, Func<int, int, string> looks = null)
    {
        int key = Next();
        float step = 0f;
        for (int i = 1; i < path.Count; i++) step += (path[i] - path[i - 1]).magnitude;
        step /= Mathf.Max(1, path.Count - 1);
        bool peeled = look == CityLooks.Pole && looks == null;
        float length = step * (path.Count - 1), middle = round(0.5f);
        g.painted = (i, j) => peeled ? AboardPaint.OnWood(2f * Mathf.PI * i / sides, middle, j * step, length, key) : Uv(look, key, j * step, Mathf.Abs(2f * i / sides - 1f));
        g.Tube(path, round, sides, looks ?? ((_, _) => peeled ? CityLooks.RaftPole : look), null, capped);
        g.painted = null;
    }

    public void Spar(string look, Vector3 a, Vector3 b, float thickA, float thickB, int sides = 8, bool capped = true) => Spar(look, new[] { a, b }, t => 0.5f * Mathf.Lerp(thickA, thickB, t), sides, capped);

    public void Turned(string look, Vector3 foot, float high, float thick, int sides = 4) => Spar(look, new[] { foot, foot + Vector3.up * high * 0.36f, foot + Vector3.up * high }, t => thick * 0.5f * (t is > 0.2f and < 0.8f ? 1.45f : 0.85f), sides, false);

    public void Rope(Vector3 a, Vector3 b, float sag, float thick, int parts = 1, string look = null, int sides = 4)
    {
        float along = (b - a).magnitude / parts;
        g.painted = (i, j) => AboardPaint.OnLine(2f * Mathf.PI * i / sides, along * j, thick);
        RigShapes.Line(g, a, b, sag, thick, parts, Twisted(look), sides);
        g.painted = null;
    }

    static string Twisted(string look) => look is null or CityLooks.Rope or CityLooks.OldRope ? CityLooks.LaidLine : look;

    public void Hawser(IReadOnlyList<Vector3> path, float round, int sides, bool capped)
    {
        var gone = new float[path.Count];
        for (int i = 1; i < path.Count; i++) gone[i] = gone[i - 1] + (path[i] - path[i - 1]).magnitude;
        g.painted = (i, j) => round > 0.05f ? AboardPaint.OnLine(10f * Mathf.PI * i / sides, gone[Mathf.Min(j, gone.Length - 1)], round * 0.4f) : AboardPaint.OnLine(2f * Mathf.PI * i / sides, gone[Mathf.Min(j, gone.Length - 1)], round * 2f);
        g.Tube(path, _ => round, sides, (_, _) => CityLooks.LaidLine, null, capped);
        g.painted = null;
    }

    public void Band(Vector3 at, Vector3 axis, float round, float thick, int number, string look = null)
    {
        var u = Vector3.Cross(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        var v = Vector3.Cross(axis, u).normalized;
        const int parts = 8;
        g.painted = (i, j) => AboardPaint.OnLine(Mathf.PI * j, round * 2f * Mathf.PI * i / parts, thick * 2f);
        g.Sheet(parts, 2, (i, j) =>
        {
            float a = 2f * Mathf.PI * (i + 0.5f * (number % 2)) / parts, out_ = round + (j == 1 ? thick * 1.2f : 0f);
            return at + (u * Mathf.Cos(a) + v * Mathf.Sin(a)) * out_ + axis * (thick * (j - 1f));
        }, (_, _) => Twisted(look), true, true);
        g.painted = null;
    }

    public void Lantern(Vector3 hook, float drop, float size, string frame = null)
    {
        frame ??= CityLooks.Soot;
        var at = hook - Vector3.up * (drop + size);
        if (drop > 0.02f) Rope(hook, at + Vector3.up * size * 1.4f, 0f, 0.018f, 1, null, 3);
        g.Tube(new[] { at - Vector3.up * size, at, at + Vector3.up * size }, t => size * (t > 0.2f && t < 0.8f ? 0.8f : 0.62f), 8, (_, _) => CityLooks.OiledLamp, null, false);
        g.Tube(new[] { at + Vector3.up * size * 0.98f, at + Vector3.up * size * 1.1f, at + Vector3.up * size * 1.55f }, t => size * (t < 0.6f ? 0.88f : 0.12f), 8, (_, _) => frame);
        g.Tube(new[] { at - Vector3.up * size * 1.14f, at - Vector3.up * size * 0.98f }, _ => size * 0.76f, 8, (_, _) => frame);
        for (int k = 0; k < 4; k++)
        {
            float a = 2f * Mathf.PI * (k + 0.5f) / 4f;
            var out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * size;
            Rope(at + out_ * 0.68f - Vector3.up * size, at + out_ * 0.85f, 0f, size * 0.12f, 1, frame, 3);
            Rope(at + out_ * 0.85f, at + out_ * 0.68f + Vector3.up * size, 0f, size * 0.12f, 1, frame, 3);
        }
        r.Glow(SolidShape.Dome, CityLooks.OiledLamp, at, Vector3.one * size * 2.4f, Quaternion.identity);
    }

    public void Net(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float sag, float mesh, string look = null)
    {
        Vector3 At(float u, float v) => Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(d, c, u), v) - Vector3.up * (4f * sag * u * (1f - u) * (0.35f + 0.65f * v));
        int across = Mathf.Clamp(Mathf.RoundToInt(Vector3.Distance(a, b) / mesh), 3, 20), down = Mathf.Clamp(Mathf.RoundToInt(Vector3.Distance(a, d) / mesh), 2, 14);
        for (int k = 1; k < across + down; k++)
            for (int way = 0; way < 2; way++)
            {
                int j0 = Mathf.Max(0, k - across), j1 = Mathf.Min(down, k);
                Vector3 P(float j) => At((way == 0 ? k - j : across - k + j) / across, j / down);
                var mid = P((j0 + j1) * 0.5f);
                Rope(P(j0), mid, 0f, 0.016f, 1, look ?? CityLooks.OldRope, 3);
                Rope(mid, P(j1), 0f, 0.016f, 1, look ?? CityLooks.OldRope, 3);
            }
        Rope(a, b, sag * 0.35f, 0.034f, 4, look);
    }

    public void NetHeap(Vector3 at, float wide, float deep, float high, string look)
    {
        Vector3 P(float a, float t)
        {
            float lump = 1f + 0.09f * Mathf.Sin(3f * a) + 0.05f * Mathf.Sin(5f * a + 4f * t);
            return at + new Vector3(Mathf.Cos(a) * wide * t * lump, high * (1f - t * t) * (0.8f + 0.25f * Mathf.Sin(2f * a + 5f * t)), Mathf.Sin(a) * deep * t * lump);
        }
        g.Sheet(13, 4, (i, j) => P(2f * Mathf.PI * i / 13f, 1f - j / 4f), (i, j) => (i + j) % 4 == 0 ? CityLooks.OldRope : look, true);
        for (int k = 0; k < 9; k++)
        {
            float a0 = 6.28f * U(k, 55), turn = 1.2f + 1.4f * U(k, 56);
            for (int i = 0; i < 4; i++) Rope(P(a0 + turn * i / 4f, 0.35f + 0.13f * i) + Vector3.up * 0.015f, P(a0 + turn * (i + 1) / 4f, 0.35f + 0.13f * (i + 1)) + Vector3.up * 0.015f, 0f, 0.022f, 1, k % 3 == 0 ? CityLooks.Rope : CityLooks.OldRope, 3);
        }
        for (int k = 0; k < 6; k++) ShipMadeThings.Lump(this, P(6.28f * U(k, 57), 0.45f + 0.5f * U(k, 58)) + Vector3.up * 0.04f, 0.055f, k % 2 == 0 ? CityLooks.BillOrange : CityLooks.Mat, 6);
    }

    public void Paper(Vector3 hook, float drop, float size)
    {
        var at = hook - Vector3.up * (drop + size);
        Rope(hook, at + Vector3.up * size, 0f, 0.012f, 1, null, 3);
        g.Tube(new[] { at - Vector3.up * size * 0.9f, at + Vector3.up * size * 0.9f }, _ => size * 0.72f, 7, (_, _) => CityLooks.OiledLamp, null, false);
        g.Tube(new[] { at + Vector3.up * size * 0.86f, at + Vector3.up * size * 1.15f }, t => size * (0.8f - 0.62f * t), 7, (_, _) => CityLooks.Soot, null, false);
        r.Glow(SolidShape.Dome, CityLooks.OiledLamp, at, Vector3.one * size * 2.4f, Quaternion.identity);
    }

    public void Coil(Vector3 at, float round, int turns, float thick = 0.07f)
    {
        float high = thick * (0.8f * turns + 0.2f), inner = round - thick * 1.1f;
        const int parts = 10;
        g.painted = (i, j) => AboardPaint.OnLine(Mathf.PI * (j <= turns * 2 ? j : 2 * j), round * 2f * Mathf.PI * i / parts, thick);
        g.Sheet(parts, turns * 2 + 2, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / parts;
            var (q, y) = j <= turns * 2 ? (round + (j % 2 == 0 ? 0f : thick * 0.5f), high * j / (turns * 2)) : (inner, j == turns * 2 + 1 ? high : 0f);
            return at + new Vector3(Mathf.Cos(a) * q, y, Mathf.Sin(a) * q);
        }, (_, _) => CityLooks.LaidLine, true);
        g.painted = null;
        float loose = 6.28f * U(Mathf.RoundToInt(at.z * 31f), 59);
        Vector3 Out(float a, float q, float y) => at + new Vector3(Mathf.Cos(a) * q, y, Mathf.Sin(a) * q);
        Hawser(new[] { Out(loose, round, high), Out(loose + 0.5f, round + thick * 1.2f, thick * 0.5f), Out(loose + 0.75f, round * 1.75f, thick * 0.5f) }, thick * 0.5f, 4, false);
    }

    public void Cask(Vector3 foot, float high, float round, bool lying, float turn, string look, string filled = null)
    {
        var up = lying ? Quaternion.Euler(0f, turn, 0f) * Vector3.right : Vector3.up;
        var from = lying ? foot + Vector3.up * round - up * high * 0.5f : foot;
        Spar(look, new[] { from, from + up * high * 0.3f, from + up * high * 0.7f, from + up * high }, t => round * (t is > 0.1f and < 0.9f ? 1f : 0.84f), 11);
        foreach (float t in new[] { 0.14f, 0.5f, 0.86f }) g.Tube(new[] { from + up * high * (t - 0.022f), from + up * high * (t + 0.022f) }, _ => round * (t is > 0.3f and < 0.7f ? 1.02f : 0.95f), 11, (_, _) => CityLooks.Soot, null, false);
        if (filled != null) g.Tube(new[] { from + up * high, from + up * (high + 0.02f) }, _ => round * 0.72f, 10, (_, _) => filled);
    }

    public void Plate(string look, Func<float, float, Vector3> on, IReadOnlyList<Vector2> spine, Func<float, float> half, float proud, int across = 2, bool both = false, Func<int, int, string> looks = null)
    {
        int n = spine.Count - 1;
        Vector3 At(int i, int j, float lift)
        {
            var p = spine[j];
            var way = (spine[Mathf.Min(n, j + 1)] - spine[Mathf.Max(0, j - 1)]).normalized;
            var q = p + new Vector2(way.y, -way.x) * (half(j / (float)n) * (2f * i / across - 1f));
            const float d = 0.05f;
            var at = on(q.x, q.y);
            var out_ = Vector3.Cross(on(q.x + d, q.y) - at, on(q.x, q.y + d) - at).normalized;
            return at + out_ * lift;
        }
        int key = Next();
        g.painted = (i, j) => Uv(look, key, j * 0.2f, i / (float)across);
        foreach (float lift in both ? new[] { proud, -proud } : new[] { proud })
        {
            var outward = At(0, 0, lift + 0.1f) - At(0, 0, lift);
            Vector3 a = At(0, n / 2, lift), b = At(across, n / 2, lift), c = At(0, Mathf.Min(n, n / 2 + 1), lift);
            bool turned = Vector3.Dot(Vector3.Cross(c - a, b - a), outward * Mathf.Sign(lift)) < 0f;
            g.Sheet(across, n, (i, j) => At(i, j, lift), looks ?? ((_, _) => look), false, turned);
        }
        g.painted = null;
    }

    public void Disc(string look, Func<float, float, Vector3> on, Vector2 middle, float round, float proud, int sides = 28, int rings = 4, bool both = true)
    {
        foreach (float lift in both ? new[] { proud, -proud } : new[] { proud })
        {
            Vector3 At(int i, int j)
            {
                float a = 2f * Mathf.PI * i / sides, q = round * j / rings;
                float x = middle.x + Mathf.Cos(a) * q, y = middle.y + Mathf.Sin(a) * q;
                const float d = 0.05f;
                var p = on(x, y);
                return p + Vector3.Cross(on(x + d, y) - p, on(x, y + d) - p).normalized * lift;
            }
            var out_ = At(0, 0) - on(middle.x, middle.y);
            var cross = Vector3.Cross(At(0, 1) - At(0, 0), At(sides / 4, 1) - At(0, 0));
            g.Sheet(sides, rings, At, (_, _) => look, true, Vector3.Dot(cross, out_) < 0f);
        }
    }
}

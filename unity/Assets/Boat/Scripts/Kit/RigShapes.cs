using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What a ship's gear is shaped of, as grown skins (Grown): planks and beams as slabs, spars, ropes that hang, shrouds with their ratlines, furled sails on their yards, sails spread as awnings, lanterns of oiled sailcloth with their light, fenders, nets, coils, casks, bunting and hung cloth. The hulk quarter's ships (HulkShapes) and the crew's own ship (ShipMade) are rigged with it; it knows no hull.
public static class RigShapes
{
    public const string Tar = CityLooks.HullTar, OldTar = CityLooks.HullOldTar, Bleached = CityLooks.HullBleached, Brown = CityLooks.HullBrown, Weed = CityLooks.HullWeed, Red = CityLooks.OldRed, Lamp = CityLooks.OiledLamp;
    public const string Sail = CityLooks.SailLook, OldSail = CityLooks.OldSail, TanSail = CityLooks.TanSail, Fresh = CityLooks.FreshPlank, Plank = CityLooks.WornPlank, OldPlank = CityLooks.OldPlank, Rope = CityLooks.Rope, Iron = CityLooks.Soot, Gilt = CityLooks.Gilding;
    public const float Round = 2f * Mathf.PI;

    public static float U(int number, int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(number, k, salt);

    public static void Face(GrownSkin g, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 na, Vector3 nb, Vector3 nc, Vector3 nd)
    {
        int at = g.vertices.Count;
        g.vertices.Add(a);
        g.vertices.Add(b);
        g.vertices.Add(c);
        g.vertices.Add(d);
        g.normals.Add(na);
        g.normals.Add(nb);
        g.normals.Add(nc);
        g.normals.Add(nd);
        void Tri(int i, int j, int k)
        {
            var cross = Vector3.Cross(g.vertices[at + j] - g.vertices[at + i], g.vertices[at + k] - g.vertices[at + i]);
            if (cross.sqrMagnitude < 1e-9f) return;
            if (Vector3.Dot(cross, g.normals[at + i] + g.normals[at + j] + g.normals[at + k]) < 0f) (j, k) = (k, j);
            g.triangles.Add(at + i);
            g.triangles.Add(at + j);
            g.triangles.Add(at + k);
        }
        Tri(0, 1, 2);
        Tri(0, 2, 3);
    }

    public static void Flat(GrownSkin g, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 toward)
    {
        var n = Vector3.Cross(b - a, c - a);
        if (n.sqrMagnitude < 1e-10f) n = Vector3.Cross(c - a, d - a);
        n = n.normalized;
        if (Vector3.Dot(n, toward) < 0f) n = -n;
        Face(g, a, b, c, d, n, n, n, n);
    }

    public static void Line(Grown g, Vector3 a, Vector3 b, float sag, float thick, int parts = 6, string look = null, int sides = 4)
    {
        var path = new Vector3[parts + 1];
        for (int i = 0; i <= parts; i++)
        {
            float t = i / (float)parts;
            path[i] = Vector3.Lerp(a, b, t) - Vector3.up * (4f * sag * t * (1f - t));
        }
        g.Tube(path, _ => thick * 0.5f, sides, (_, _) => look ?? Rope, null, false);
    }

    public static void Spar(Grown g, Vector3 a, Vector3 b, float thickA, float thickB, string look, int sides = 8, int parts = 1)
    {
        var path = new Vector3[parts + 1];
        for (int i = 0; i <= parts; i++) path[i] = Vector3.Lerp(a, b, i / (float)parts);
        g.Tube(path, t => 0.5f * Mathf.Lerp(thickA, thickB, t), sides, (_, _) => look);
    }

    public static void Fender(Grown g, Vector3 at, Vector3 axis, float round, float thick, int number, Vector3? hung = null)
    {
        var u = Vector3.Cross(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        var v = Vector3.Cross(axis, u).normalized;
        const int parts = 14;
        g.Sheet(parts, 7, (i, j) =>
        {
            float a = Round * i / parts, b = Round * j / 7f, fat = thick * (1f + 0.14f * Mathf.Cos(a * 7f + number));
            var out_ = u * Mathf.Cos(a) + v * Mathf.Sin(a);
            return at + out_ * (round + fat * Mathf.Cos(b)) + axis * (fat * Mathf.Sin(b));
        }, (i, _) => i % 2 == 0 ? Rope : CityLooks.OldRope, true, true);
        if (hung is { } from) Line(g, from, at + Vector3.up * round, 0f, 0.05f, 1);
    }

    public static void Lantern(KitRecipe r, Grown g, Vector3 hook, float drop, float size = 0.17f, string frame = null)
    {
        frame ??= Iron;
        var was = g.shown;
        var at = hook - Vector3.up * (drop + size);
        if (was == GrownShown.Always) g.shown = GrownShown.Whole;
        if (drop > 0.02f) Line(g, hook, at + Vector3.up * size * 1.5f, 0f, 0.025f, 1);
        g.Tube(new[] { at - Vector3.up * size, at - Vector3.up * size * 0.3f, at + Vector3.up * size * 0.5f, at + Vector3.up * size }, t => size * (0.62f + 0.2f * Mathf.Sin(Mathf.PI * t)), 8, (_, _) => Lamp);
        g.Tube(new[] { at + Vector3.up * size * 0.98f, at + Vector3.up * size * 1.12f, at + Vector3.up * size * 1.6f }, t => size * (t < 0.4f ? 0.92f : 0.9f - 0.8f * t), 8, (_, _) => frame);
        g.Tube(new[] { at - Vector3.up * size * 1.12f, at - Vector3.up * size * 0.98f }, _ => size * 0.8f, 8, (_, _) => frame);
        for (int k = 0; k < 4; k++)
        {
            float a = Round * (k + 0.5f) / 4f;
            var out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * size * 0.86f;
            g.Tube(new[] { at + out_ - Vector3.up * size, at + out_ + Vector3.up * size }, _ => size * 0.07f, 4, (_, _) => frame, null, false);
        }
        if (was == GrownShown.Always)
        {
            g.shown = GrownShown.Plain;
            var s = g.Of(Lamp);
            foreach (var way in new[] { Vector3.right, Vector3.forward })
                foreach (float side in new[] { -1f, 1f })
                {
                    var across = Vector3.Cross(Vector3.up, way);
                    Plug(s, at + way * side * size * 0.6f - Vector3.up * size, across, Vector3.up, way * side, size * 1.3f, size * 2f);
                }
        }
        g.shown = was;
        r.Glow(SolidShape.Dome, Lamp, at, Vector3.one * size * 2.4f, Quaternion.identity);
    }

    public static void Spread(Grown g, int across, int along, Func<int, int, Vector3> at, string look, Vector3 toward) => Spread(g, across, along, at, (_, _) => look, toward);

    public static void Spread(Grown g, int across, int along, Func<int, int, Vector3> at, Func<int, int, string> look, Vector3 toward)
    {
        var way = Vector3.Cross(at(0, along) - at(across, 0), at(across, along) - at(0, 0));
        g.Sheet(across, along, at, look, false, Vector3.Dot(way, toward) < 0f);
    }

    public static void Awning(Grown g, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float sag, int number, string look, int patches = 4, float hem = 0.12f)
    {
        const int across = 14, along = 12;
        Vector3 At(float u, float v)
        {
            float edge = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v)), scallop = hem * Mathf.Abs(Mathf.Sin(Mathf.PI * 3f * (u + v))) * Mathf.Clamp01(1f - edge * 9f);
            return Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(d, c, u), v) - Vector3.up * (sag * (0.45f * 4f * u * (1f - u) + 0.45f * 4f * v * (1f - v) + 0.1f * Mathf.Sin(9f * u + number) * Mathf.Sin(7f * v)) + scallop);
        }
        var was = g.shown;
        g.shown = was == GrownShown.Always ? GrownShown.Whole : was;
        string[] others = { TanSail, OldSail, Sail, CityLooks.Linen };
        string Pieced(int i, int j)
        {
            string laid = look;
            for (int k = 0; k < patches; k++)
            {
                int u = (int)((across - 2) * U(number, k, 9521)), v = (int)((along - 2) * U(number, k, 9522)), w = 2 + (int)(2.9f * U(number, k, 9523)), q = 2 + (int)(1.9f * U(number, k, 9524));
                if (i < u || i >= u + w || j < v || j >= v + q) continue;
                string other = others[(int)(3.99f * U(number, k, 9526))];
                laid = other == look ? look == OldSail ? Sail : OldSail : other;
            }
            return laid;
        }
        Spread(g, across, along, (i, j) => At(i / (float)across, j / (float)along), Pieced, Vector3.up);
        if (was == GrownShown.Always)
        {
            g.shown = GrownShown.Plain;
            Spread(g, 3, 3, (i, j) => At(i / 3f, j / 3f), look, Vector3.up);
        }
        g.shown = was;
    }

    public static void Furled(Grown g, Vector3 a, Vector3 b, float fat, int number, string look)
    {
        const int parts = 14;
        var path = new Vector3[parts + 1];
        for (int i = 0; i <= parts; i++) path[i] = Vector3.Lerp(a, b, i / (float)parts) - Vector3.up * (0.12f * Mathf.Abs(Mathf.Sin(Mathf.PI * 4f * i / parts)));
        g.Tube(path, t => fat * (0.55f + 0.45f * Mathf.Sin(Mathf.PI * t)) * (0.85f + 0.3f * Mathf.Abs(Mathf.Sin(Mathf.PI * 4f * t))) * (0.9f + 0.2f * U(number, (int)(t * 40f), 9531)), 7, (_, _) => look);
        g.shown = GrownShown.Whole;
        for (int k = 1; k < 8; k++) Fender(g, Vector3.Lerp(a, b, k / 8f), (b - a).normalized, fat * 0.8f, 0.03f, k);
        g.shown = GrownShown.Always;
    }

    public static void Yard(KitRecipe r, Grown g, Vector3 mast, Vector3 along, float half, float thick, float cock, bool sail, int lamps, int number)
    {
        var way = Quaternion.AngleAxis(cock, Vector3.Cross(along, Vector3.up)) * along;
        Vector3 a = mast - way * half, b = mast + way * half;
        g.Tube(new[] { a, mast, b }, t => thick * (0.5f - 0.27f * Mathf.Abs(2f * t - 1f)), 7, (_, _) => OldTar);
        if (sail) Furled(g, Vector3.Lerp(a, b, 0.08f) + Vector3.up * thick * 0.5f, Vector3.Lerp(a, b, 0.92f) + Vector3.up * thick * 0.5f, thick * 0.95f, number, U(number, 1, 9532) < 0.5f ? Sail : OldSail);
        for (int k = 0; k < lamps; k++)
        {
            float t = (k + 0.5f) / lamps;
            if (Mathf.Abs(t - 0.5f) * 2f * half < 0.5f) continue;
            Lantern(r, g, Vector3.Lerp(a, b, t) - Vector3.up * thick * 0.4f, 0.3f + 0.25f * U(number, k, 9533), 0.21f);
        }
    }

    public static void Shrouds(Grown g, Vector3 head, IReadOnlyList<Vector3> feet, float step = 0.42f)
    {
        foreach (var f in feet) Line(g, f, head, 0f, 0.055f, 1);
        g.shown = GrownShown.Whole;
        float tall = head.y - feet[0].y;
        for (float up = 0.5f; up < tall * 0.86f; up += step)
        {
            float t = up / tall;
            for (int i = 1; i < feet.Count; i++) Line(g, Vector3.Lerp(feet[i - 1], head, t), Vector3.Lerp(feet[i], head, t), 0.02f, 0.026f, 1);
        }
        g.shown = GrownShown.Always;
    }

    public static void Top(Grown g, Vector3 at, float reach, float mast)
    {
        g.Tube(new[] { at - Vector3.up * 0.75f, at - Vector3.up * 0.12f, at - Vector3.up * 0.1f, at }, t => t < 0.3f ? mast * 0.6f : reach, 14, (_, j) => j < 2 ? OldTar : Plank);
    }

    public static void Plug(GrownSkin s, Vector3 at, Vector3 right, Vector3 up, Vector3 facing, float wide, float high)
    {
        Flat(s, at - right * wide * 0.5f, at + right * wide * 0.5f, at + right * wide * 0.5f + up * high, at - right * wide * 0.5f + up * high, facing);
    }

    public static void Slab(Grown g, string look, Vector3 centre, Vector3 size, Quaternion turn)
    {
        var s = g.Of(look);
        centre = g.at + g.turn * centre;
        turn = g.turn * turn;
        Vector3 P(float x, float y, float z) => centre + turn * new Vector3(x * size.x, y * size.y, z * size.z);
        foreach (float d in new[] { -0.5f, 0.5f })
        {
            Flat(s, P(d, -0.5f, -0.5f), P(d, 0.5f, -0.5f), P(d, 0.5f, 0.5f), P(d, -0.5f, 0.5f), turn * new Vector3(d, 0f, 0f));
            Flat(s, P(-0.5f, d, -0.5f), P(0.5f, d, -0.5f), P(0.5f, d, 0.5f), P(-0.5f, d, 0.5f), turn * new Vector3(0f, d, 0f));
            Flat(s, P(-0.5f, -0.5f, d), P(0.5f, -0.5f, d), P(0.5f, 0.5f, d), P(-0.5f, 0.5f, d), turn * new Vector3(0f, 0f, d));
        }
    }

    public static void Beam(Grown g, string look, Vector3 a, Vector3 b, float wide, float high)
    {
        var way = (b - a).normalized;
        Slab(g, look, (a + b) * 0.5f, new Vector3(wide, high, Vector3.Distance(a, b)), Quaternion.LookRotation(way, Mathf.Abs(way.y) > 0.98f ? Vector3.right : Vector3.up));
    }

    public static void Net(Grown g, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float sag, float mesh, string look = null)
    {
        Vector3 At(float u, float v) => Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(d, c, u), v) - Vector3.up * (4f * sag * u * (1f - u) * v);
        int across = Mathf.Clamp(Mathf.RoundToInt(Vector3.Distance(a, b) / mesh), 3, 22), down = Mathf.Clamp(Mathf.RoundToInt(Vector3.Distance(a, d) / mesh), 3, 16);
        for (int k = 0; k <= across + down; k++)
        {
            for (int way = 0; way < 2; way++)
            {
                var path = new List<Vector3>();
                for (int j = 0; j <= down; j += Mathf.Max(1, down / 5))
                {
                    int i = way == 0 ? k - j : k - down + j;
                    if (i < 0 || i > across) continue;
                    path.Add(At(i / (float)across, j / (float)down));
                }
                if (path.Count > 1) g.Tube(path, _ => 0.009f, 3, (_, _) => look ?? CityLooks.OldRope, null, false);
            }
        }
        Line(g, a, b, 0f, 0.035f, 1);
    }

    public static void NetHeap(Grown g, Vector3 at, float wide, float deep, float high, int number, string dark)
    {
        Vector3 P(float a, float t)
        {
            float lump = 1f + 0.09f * Mathf.Sin(3f * a + number) + 0.05f * Mathf.Sin(5f * a + 2f * number + 4f * t);
            return at + new Vector3(Mathf.Cos(a) * wide * t * lump, high * (1f - t * t) * (0.8f + 0.25f * Mathf.Sin(2f * a + number + 5f * t)), Mathf.Sin(a) * deep * t * lump);
        }
        g.Sheet(16, 5, (i, j) => P(Round * i / 16f, 1f - j / 5f), (_, _) => dark, true);
        for (int k = 0; k < 12; k++)
        {
            float a0 = Round * U(number, k, 9551), turn = 1.2f + 1.6f * U(number, k, 9552);
            g.Tube(Enumerable.Range(0, 9).Select(i => P(a0 + turn * i / 8f, 0.25f + 0.7f * Mathf.Abs(Mathf.Sin(Mathf.PI * i / 8f + k))) + Vector3.up * 0.015f).ToArray(), _ => 0.013f, 3, (_, _) => k % 3 == 0 ? Rope : CityLooks.OldRope, null, false);
        }
        for (int k = 0; k < 6; k++) Fender(g, P(Round * U(number, k, 9553), 0.45f + 0.5f * U(number, k, 9554)) + Vector3.up * 0.04f, Vector3.right, 0.035f, 0.032f, k);
    }

    public static void Bunting(Grown g, Vector3 a, Vector3 b, float sag, int number)
    {
        Line(g, a, b, sag, 0.022f, 10);
        g.shown = GrownShown.Whole;
        int n = Mathf.RoundToInt(Vector3.Distance(a, b) / 0.5f);
        string[] looks = { CityLooks.Linen, TanSail, CityLooks.Woad, OldSail, CityLooks.Linen, Sail };
        for (int k = 1; k < n; k++)
        {
            Vector3 On(float t) => Vector3.Lerp(a, b, t) - Vector3.up * (4f * sag * t * (1f - t));
            Vector3 p = On((k - 0.3f) / n), q = On((k + 0.3f) / n), low = (p + q) * 0.5f - Vector3.up * (0.34f + 0.12f * U(number, k, 9555)) + new Vector3(0.05f, 0f, 0.05f) * (k % 2 * 2 - 1);
            Flat(g.Of(looks[(int)(5.99f * U(number, k, 9556))]), p, q, low, p, Vector3.back + Vector3.left * 0.4f);
        }
        g.shown = GrownShown.Always;
    }

    public static void Cask(Grown g, Vector3 foot, float high, float round, bool lying, float turn, string look, string filled = null)
    {
        var up = lying ? Quaternion.Euler(0f, turn, 0f) * Vector3.right : Vector3.up;
        var from = lying ? foot + Vector3.up * round - up * high * 0.5f : foot;
        g.Tube(new[] { from, from + up * high * 0.25f, from + up * high * 0.5f, from + up * high * 0.75f, from + up * high }, t => round * (0.82f + 0.18f * Mathf.Sin(Mathf.PI * t)), 11, (i, _) => i % 3 == 0 ? OldPlank : look);
        foreach (float t in new[] { 0.12f, 0.36f, 0.64f, 0.88f }) g.Tube(new[] { from + up * high * (t - 0.022f), from + up * high * (t + 0.022f) }, _ => round * (0.84f + 0.18f * Mathf.Sin(Mathf.PI * t)), 11, (_, _) => Iron, null, false);
        if (filled != null) g.Tube(new[] { from + up * high, from + up * (high + 0.02f) }, _ => round * 0.72f, 10, (_, _) => filled);
    }

    public static void Coil(Grown g, Vector3 at, float round, int turns, float thick = 0.07f)
    {
        var path = new List<Vector3>();
        int n = turns * 12;
        for (int i = 0; i <= n; i++)
        {
            float a = Round * i / 12f, r = round * (0.92f + 0.08f * Mathf.Sin(a * 0.37f)) - 0.04f * (i / 12 % 2);
            path.Add(at + new Vector3(Mathf.Cos(a) * r, thick * 0.5f + thick * 0.78f * i / 12f, Mathf.Sin(a) * r));
        }
        g.Tube(path, _ => thick * 0.55f, 5, (_, j) => j % 5 == 0 ? CityLooks.OldRope : Rope);
    }

    public static void Cloth(Grown g, Vector3 a, Vector3 b, float drop, int number, string look)
    {
        var out_ = Vector3.Cross(b - a, Vector3.up).normalized;
        Spread(g, 7, 4, (i, j) => Vector3.Lerp(a, b, i / 7f) - Vector3.up * (drop * j / 4f * (1f - 0.08f * U(number, i, 9541))) + out_ * (0.05f * j / 4f * Mathf.Sin(2.1f * i + number)), look, Vector3.back + Vector3.left * 0.3f);
    }
}

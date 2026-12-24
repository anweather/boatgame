using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands where the crown's rock ends, a part of PeakWorks: walls and stones at the edge, gardens in stones, wind pines, and washing on its poles.
public static partial class PeakWorks
{
    static float OffWays(CrownPlan p, Vector2 at)
    {
        float best = float.MaxValue;
        foreach (var s in p.stairs)
            for (int k = 0; k <= 80; k++) best = Mathf.Min(best, Vector2.Distance(at, new Vector2(s.At(k / 80f).x, s.At(k / 80f).z)) - s.wide * 0.5f - 0.5f);
        foreach (var w in p.ways)
            for (int i = 1; i < w.line.Length; i++)
            {
                Vector2 a = new(w.line[i - 1].x, w.line[i - 1].z), ab = new Vector2(w.line[i].x, w.line[i].z) - a;
                best = Mathf.Min(best, Vector2.Distance(at, a + ab * Mathf.Clamp01(Vector2.Dot(at - a, ab) / Mathf.Max(1e-4f, ab.sqrMagnitude))) - w.half);
            }
        return best;
    }

    static float OffHouses(CrownPlan p, Vector2 at) => p.houses.Min(h => Vector2.Distance(h.at, at) - Mathf.Max(h.wide, h.deep) * 0.5f);

    static bool Steep(CrownPlan p, CrownStack s, Vector2 at) => Mathf.Abs(PeakCrown.TopOf(p, s, at + new Vector2(0.3f, 0f)) - PeakCrown.TopOf(p, s, at - new Vector2(0.3f, 0f))) + Mathf.Abs(PeakCrown.TopOf(p, s, at + new Vector2(0f, 0.3f)) - PeakCrown.TopOf(p, s, at - new Vector2(0f, 0.3f))) > 0.36f;

    static bool Laid(KitRecipe r, Grown g, CrownStack s, Vector3 foot, float wall, float a, int k)
    {
        if (wall > 0.08f)
        {
            int rows = wall > 0.35f ? 4 : 2;
            for (int row = 0; row < rows; row++)
            {
                float t = U(1500 + row, k, 9802);
                r.Add(SolidShape.Box, t < 0.2f ? CrownParts.Deep : t < 0.65f ? CrownParts.Stone : CrownParts.Pale, foot + Vector3.up * (0.08f + 0.19f * row), new Vector3(0.78f + 0.16f * t, 0.2f, 0.48f - 0.05f * row), Quaternion.Euler(4f * (t - 0.5f), a + 9f * (t - 0.5f) + (row % 2) * 1.5f, 0f));
            }
            return true;
        }
        if (U(s.seed, k, 9803) < 0.3f)
        {
            CrownParts.Boulder(g, foot + Vector3.up * 0.04f, 0.18f + 0.34f * U(s.seed, k, 9804), k);
            return true;
        }
        return false;
    }

    static void EdgeWalls(List<(KitRecipe, Vector3)> all, CrownPlan p, CrownStack s)
    {
        const float each = 7.2f;
        for (float from = 0f; from < 360f; from += each * 4f)
        {
            var (r, g) = New("a wall at the edge", 1500 + (int)from);
            var first = s.On(from, -0.95f);
            var o = new Vector3(first.x, PeakCrown.TopAt(p, first), first.y);
            bool any = false;
            for (float a = from; a < from + each * 4f - 0.01f; a += 46f / s.round)
            {
                int k = Mathf.RoundToInt(a * 7f);
                var at = s.On(a, -0.95f);
                var along = new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), -Mathf.Sin(a * Mathf.Deg2Rad)) * 0.42f;
                var out_ = s.Way(a) * 0.25f;
                float one = PeakCrown.TopAt(p, at + along + out_), two = PeakCrown.TopAt(p, at - along + out_), high = Mathf.Max(PeakCrown.TopAt(p, at - along - out_), PeakCrown.TopAt(p, at + along - out_)), top = Mathf.Min(PeakCrown.TopAt(p, at), Mathf.Min(one, two));
                if (high - top > 0.55f) continue;
                float wall = TestGround.Noise(a / 34f, s.seed, 9801);
                if (top < -50f || OffWays(p, at) < 0.75f || OffHouses(p, at) < 0.7f || p.nets.Any(n => Vector2.Distance(at, new Vector2(n.from.x, n.from.z)) < 3.4f)) continue;
                if (Vector2.Distance(at, new Vector2(p.basin.x, p.basin.z)) < p.basinRound + 1.4f || Vector2.Distance(at, p.deckAt) < 7f || s.name == PeakCrown.Saddle) continue;
                var foot = new Vector3(at.x, top, at.y) - o;
                any |= Laid(r, g, s, foot, wall, a, k);
            }
            if (any) all.Add((r, o));
        }
    }

    static void Strewn(List<(KitRecipe, Vector3)> all, CrownPlan p, CrownStack s)
    {
        int seed = s.seed * 3;
        for (int k = 0; k < s.round * s.round / 7f; k++)
        {
            float a = 360f * U(seed, k, 9811), d = Mathf.Sqrt(U(seed, k, 9812));
            var at = s.at + s.Way(a) * (s.Rim(s.Way(a)) * d * 0.95f);
            if (OffWays(p, at) < 0.35f || OffHouses(p, at) < 0.4f) continue;
            if (s.name == PeakCrown.Crown && Vector2.Distance(at, new Vector2(p.basin.x, p.basin.z)) < p.basinRound + 1.2f) continue;
            float y = PeakCrown.TopOf(p, s, at);
            if (PeakCrown.TopAt(p, at) > y + 0.01f || Steep(p, s, at)) continue;
            var (r, g) = New("a scatter of stones", seed + k);
            for (int c = 0; c < 4; c++)
            {
                Vector2 off = new(1.3f * (U(k, c, 9813) - 0.5f), 1.3f * (U(k, c, 9814) - 0.5f));
                if (Steep(p, s, at + off)) continue;
                CrownParts.Boulder(g, new Vector3(off.x, PeakCrown.TopOf(p, s, at + off) - y + 0.02f, off.y), c == 0 ? 0.1f + 0.24f * U(k, c, 9815) : 0.05f + 0.09f * U(k, c, 9816), k + c);
            }
            r.soft = true;
            all.Add((r, new Vector3(at.x, y, at.y)));
        }
    }

    static void Edges(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        foreach (var s in p.stacks)
        {
            EdgeWalls(all, p, s);
            Strewn(all, p, s);
        }
    }

    static void Plots(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        int n = 0;
        foreach (var (stack, dx, dz, wide, deep, yaw) in new[] { (PeakCrown.Sill, 6.5f, -8f, 4.5f, 3f, 30f), (PeakCrown.Weavers, -10.4f, 3.4f, 3f, 3f, 10f), (PeakCrown.Weavers, 2f, 13.4f, 3.4f, 2.6f, 0f), (PeakCrown.Goats, 1f, 12.6f, 4f, 3f, 20f), (PeakCrown.Goats, -10.6f, 3.4f, 3f, 3f, 0f), (PeakCrown.Nets, -6.6f, 10.4f, 3.6f, 2.6f, 25f), (PeakCrown.Crown, 21f, -5f, 5f, 3.4f, 80f), (PeakCrown.Crown, 9f, 24f, 4.4f, 3f, 20f), (PeakCrown.Kites, -9.6f, 8f, 3.4f, 2.8f, 60f), (PeakCrown.Tooth, -2.4f, 5.6f, 2.6f, 2.2f, 10f), (PeakCrown.Shoulder, 3.6f, 5f, 3f, 2.4f, 40f) })
        {
            n++;
            var at = p.Of(stack).at + new Vector2(dx, dz);
            if (OffWays(p, at) < 1.5f || OffHouses(p, at) < 1.3f) continue;
            float y = PeakCrown.TopAt(p, at);
            if (y < -50f) continue;
            var (r, g) = New("a garden in stones", 1600 + n);
            var o = new Vector3(at.x, y, at.y);
            var q = Quaternion.Euler(0f, yaw, 0f);
            float High(Vector3 v) => Mathf.Clamp(PeakCrown.TopAt(p, new Vector2(o.x + v.x, o.z + v.z)) - y, -0.5f, 0.5f);
            foreach (float s in new[] { -1f, 1f })
            {
                for (float x = -wide * 0.5f; x < wide * 0.5f; x += 0.5f)
                {
                    var v = q * new Vector3(x + 0.25f, 0f, s * deep * 0.5f);
                    CrownParts.Boulder(g, v + Vector3.up * (High(v) + 0.12f), 0.27f, (int)(x * 9f) + 40 + n);
                }
                for (float z = -deep * 0.5f; z < deep * 0.5f; z += 0.5f)
                {
                    var v = q * new Vector3(s * wide * 0.5f, 0f, z + 0.25f);
                    CrownParts.Boulder(g, v + Vector3.up * (High(v) + 0.12f), 0.27f, (int)(z * 9f) + 80 + n);
                }
            }
            g.Sheet(6, 5, (i, j) =>
            {
                var v = q * new Vector3((i / 6f - 0.5f) * wide, 0f, (j / 5f - 0.5f) * deep);
                return v + Vector3.up * (0.2f + 0.05f * Mathf.Sin(j * 3.1f));
            }, (_, _) => CityLooks.EarthFloor, false, false);
            g.Sheet(6, 5, (i, j) => q * new Vector3((i / 6f - 0.5f) * wide, 0f, (j / 5f - 0.5f) * deep) + Vector3.up * (0.2f + 0.05f * Mathf.Sin(j * 3.1f)), (_, _) => CityLooks.EarthFloor, false, true);
            int rows = Mathf.RoundToInt(deep / 0.5f), along = Mathf.RoundToInt(wide / 0.34f);
            for (int j = 0; j < rows; j++)
                for (int i = 0; i < along; i++)
                {
                    if (U(n * 40 + j, i, 9821) < 0.14f) continue;
                    var root = q * new Vector3((-0.5f + (i + 0.5f) / along) * (wide - 0.5f), 0f, (-0.5f + (j + 0.5f) / rows) * (deep - 0.5f)) + Vector3.up * 0.2f;
                    float tall = (n + j) % 3 == 0 ? 0.62f : 0.26f;
                    string look = (n + j) % 3 == 0 ? CityLooks.HomeStraw : (n + j) % 3 == 1 ? CityLooks.Herb : CityLooks.LeafLight;
                    for (int k = 0; k < 6; k++)
                    {
                        float a = 1.05f * k + i;
                        Vector3 out_ = new(Mathf.Cos(a), 0f, Mathf.Sin(a)), side = new Vector3(-out_.z, 0f, out_.x) * (tall > 0.5f ? 0.02f : 0.04f), tip = root + out_ * (tall > 0.5f ? 0.08f : 0.17f) + Vector3.up * tall;
                        g.Facet(root - side, tip, root + side, look);
                        g.Facet(root - side, root + side, tip, look);
                    }
                }
            all.Add((r, o));
        }
    }

    static void Pines(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        var forms = Enumerable.Range(0, 4).Select(Pine).ToArray();
        void One(Vector2 at, int salt)
        {
            if (Close(p, at) || p.houses.Any(h => Vector2.Distance(h.at, at) < Mathf.Max(h.wide, h.deep) * 0.5f + 1.5f)) return;
            foreach (var w in p.ways)
                for (int i = 1; i < w.line.Length; i++)
                {
                    Vector2 a = new(w.line[i - 1].x, w.line[i - 1].z), ab = new Vector2(w.line[i].x, w.line[i].z) - a;
                    if (Vector2.Distance(at, a + ab * Mathf.Clamp01(Vector2.Dot(at - a, ab) / Mathf.Max(1e-4f, ab.sqrMagnitude))) < w.half + 0.9f) return;
                }
            float y = PeakCrown.TopAt(p, at);
            if (y < -50f) return;
            all.Add((forms[salt % forms.Length], new Vector3(at.x, y - 0.12f, at.y)));
        }
        int n = 0;
        foreach (var s in p.stacks)
        {
            foreach (var (at, round, _) in s.crags)
                for (int k = 0; k < 2; k++)
                {
                    n++;
                    float a = 6.283f * U(n, 1, 9721);
                    One(at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (round * (0.15f + 0.55f * U(n, 2, 9722))), n);
                }
            for (int k = 0; k < 3; k++)
            {
                n++;
                if (U(n, 3, 9723) < 0.4f) continue;
                One(s.On(360f * U(n, 4, 9724), -1.3f), n);
            }
        }
    }

    static KitRecipe Pine(int form)
    {
        var (r, g) = New("a wind pine", 1400 + form);
        float high = 2.6f + 0.75f * form, lean = 0.9f + 0.35f * U(form, 1, 9731);
        var wind = new Vector3(0.93f, 0f, -0.36f);
        Vector3 Trunk(float t) => Vector3.up * (high * (t - 0.12f * t * t)) + wind * (lean * high * 0.32f * t * t) + new Vector3(-0.36f, 0f, -0.93f) * (0.22f * Mathf.Sin(t * 6f + form));
        g.Tube(Enumerable.Range(0, 9).Select(k => Trunk(k / 8f)).ToArray(), t => 0.17f * (1.15f - 0.95f * t), 7, (_, _) => CityLooks.TreeBark, (a, t) => 1f + 0.16f * Mathf.Sin(3f * a + 9f * t));
        void Tuft(Vector3 at, float round, int salt)
        {
            const int sides = 6;
            Vector3 P(int i, int j)
            {
                float a = 2f * Mathf.PI * (i % sides + 0.4f * U(salt, 1, 9732)) / sides, u = j / 3f, R = round * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.05f + 0.9f * u)) * (0.7f + 0.6f * U(salt, i % sides + 7 * j, 9732));
                return at + new Vector3(Mathf.Cos(a) * R, round * 0.42f * Mathf.Cos(Mathf.PI * u), Mathf.Sin(a) * R);
            }
            g.Sheet(sides, 3, P, (i, j) => j > 1 || U(salt + j, i, 9733) < 0.35f ? CityLooks.LeafDeep : CityLooks.Leaf, true, true);
            for (int k = 0; k < 13; k++)
            {
                float a = 6.283f * U(salt, k, 9734), rises = -0.25f + 1.2f * U(salt, k, 9735);
                Vector3 way = new Vector3(Mathf.Cos(a), rises, Mathf.Sin(a)).normalized, root = at + Vector3.Scale(way, new Vector3(round * 0.72f, round * 0.34f, round * 0.72f)), tip = root + way * (0.17f + 0.16f * U(salt, k, 9736)), side = Vector3.Cross(way, new Vector3(-way.z, 0.6f, way.x)).normalized * 0.045f;
                string look = k % 4 == 0 ? CityLooks.LeafLight : k % 3 == 0 ? CityLooks.LeafDeep : CityLooks.Leaf;
                g.Facet(root - side, tip, root + side, look);
                g.Facet(root - side, root + side, tip, look);
            }
        }
        void Pad(Vector3 at, float wide, int salt)
        {
            for (int k = 0; k < 6; k++)
            {
                float a = 6.283f * (k + 0.55f * U(salt, k, 9737)) / 5f, d = k == 5 ? 0f : wide * (0.52f + 0.26f * U(salt, k, 9738));
                Tuft(at + new Vector3(Mathf.Cos(a) * d, wide * (k == 5 ? 0.12f : 0.14f * (U(salt, k, 9739) - 0.5f)), Mathf.Sin(a) * d * 0.86f), wide * (0.27f + 0.12f * U(salt, k, 9740)), salt * 7 + k);
            }
        }
        for (int k = 0; k < 5 + form; k++)
        {
            float t = 0.42f + 0.58f * k / (4f + form), out_ = (1f - 0.55f * t) * high * 0.34f;
            Vector3 from = Trunk(t), way = (wind * 0.75f + new Vector3(Mathf.Cos(2.4f * k + form), 0.16f, Mathf.Sin(2.4f * k + form))).normalized, to = from + way * out_ + Vector3.up * 0.06f;
            if (k == 4 + form) to = from;
            else g.Tube(new[] { from, Vector3.Lerp(from, to, 0.5f) - Vector3.up * 0.05f, to }, u => 0.055f * (1.2f - 0.8f * u), 5, (_, _) => CityLooks.TreeBark);
            Pad(to, high * (0.27f - 0.09f * t) + 0.12f, form * 40 + k);
        }
        r.soft = true;
        return r;
    }

    static void Pennon(List<(KitRecipe, Vector3)> all, string name, Vector3 a, Vector3 b, int seed)
    {
        var (r, g) = New("a washing pole", seed);
        CrownParts.Pole(g, Vector3.zero, b - a, 0.03f, CrownParts.Cane, 5);
        CrownParts.Line(g, (b - a) * 0.96f, Vector3.up * 0.8f, 0f, 0.012f, 1);
        all.Add((r, a));
        var (c, h) = New(name, seed);
        for (int k = 0; k < 3; k++) CrownParts.Hung(h, (b - a) * (0.3f + 0.23f * k), (b - a) * (0.48f + 0.23f * k), 0.7f + 0.35f * U(seed, k, 9691), k == seed % 3 ? CrownParts.Brown : k == 1 ? CrownParts.Cloth : CrownParts.Wool, seed + k);
        c.soft = true;
        all.Add((c, a));
        Moves(name, "cloth", a, b, 0.3f, 1f);
    }
}

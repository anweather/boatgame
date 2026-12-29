using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The mushroom wood's living forms as grown skins of a building kit recipe (the cap quarter, docs/design/studies/city-from-ground/quarters/cap/): a cap (its domed skin deep at the crown and pale at the rim, its hem drooping and waved, its rolled lip, its gills), a stem that leans, swells at the foot and spreads in toes, its skirt, its moss, the shelf fungus that grows out of it, the small caps that crowd at its foot, a root, a rope, and the carved round wall with real openings a house is made of. Every wave is a fixed hash of a number, never a seed of the world's.
public struct CapForm
{
    public Vector3 at;
    public float reach, high, droop, inner, bare;
    public Vector2 tilt;
    public int number, sides, rings, gills;
    public string skin, crown, rim;
    public Func<Vector3, bool> cut;
}

public struct StemForm
{
    public Vector3 foot, top;
    public float round, waist, spread, toes;
    public int number, sides, rings;
    public string look, footLook;
}

public struct WallHole
{
    public float angle, half, low, high;
    public bool round;
    public string frame, pane;
}

public struct WallForm
{
    public Vector3 at;
    public float across, deep, square, low, high, thick, belly, flare, bend;
    public Vector2 lean;
    public int number, sides, rows;
    public string look, footLook, inside, insideFoot;
}

public static class CapGrowth
{
    public const string Flesh = "cap.capflesh", Shelf = "cap.shelf", Puff = "cap.puffball", Moss = "cap.glowmoss", Tuff = "cap.tuff", Lilac = "cap.lilac", Dye = "cap.dye", Lantern = "cap.lantern";
    public const string WornTuff = Tuff + KitMesh.Worn, WornShelf = Shelf + KitMesh.Worn, WornFlesh = Flesh + KitMesh.Worn, WornMoss = Moss + KitMesh.Worn;
    const float Round = 2f * Mathf.PI;

    public static float U(int number, int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(number, k, salt);

    public static float Wave(float angle, int number, int low, int high)
    {
        float sum = 0f;
        for (int k = low; k <= high; k++) sum += Mathf.Sin(k * angle + Round * U(number, k, 7001)) * (0.6f + 0.8f * U(number, k, 7003));
        return sum / Mathf.Sqrt(high - low + 1f);
    }

    static Vector3 Way(float angle) => new(Mathf.Cos(angle), 0f, Mathf.Sin(angle));

    static Quaternion Tilted(Vector2 tilt) => Quaternion.FromToRotation(Vector3.up, new Vector3(tilt.x, 1f, tilt.y));

    public static float UnderAt(CapForm c, float share) => 0.3f * c.high * (1f - share * share);

    static Vector3 CapPoint(CapForm c, float a, float share, float up, float hem)
    {
        float reach = c.reach * (1f + 0.045f * Wave(a, c.number, 2, 4) + 0.012f * Wave(a, c.number + 1, 7, 12));
        float droop = -c.droop * share * share * (0.55f + 0.45f * Wave(a, c.number + 2, 1, 3)) + 0.022f * c.reach * hem * Wave(a, c.number + 3, 5, 11);
        float bump = 0.012f * c.reach * Wave(a + 3f * share, c.number + 4, 2, 6) * share * (1f - hem);
        return Way(a) * (reach * share) + Vector3.up * (up + droop + bump);
    }

    public static void Cap(Grown g, CapForm c)
    {
        string skin = c.skin ?? CityLooks.CapSkin, crown = c.crown ?? CityLooks.CapCrown, rim = c.rim ?? CityLooks.CapRim;
        int sides = c.sides, top = c.rings, under = Mathf.Max(2, c.rings / 3);
        var was = (g.at, g.turn);
        g.at = was.at + was.turn * c.at;
        g.turn = was.turn * Tilted(c.tilt);
        float lip = 0.045f * c.reach + 0.02f, from = c.inner / c.reach;
        Vector3 P(int i, int j)
        {
            float a = Round * i / sides;
            if (j <= under)
            {
                float share = Mathf.Lerp(from, 0.95f, j / (float)under);
                return CapPoint(c, a, share, UnderAt(c, share) - 0.6f * lip * share, share * share * share);
            }
            if (j == under + 1) return CapPoint(c, a, 0.985f, -lip, 1f);
            float s = 1f - (j - under - 2) / (float)top;
            if (s > 0f && s < 1f) s = Mathf.Clamp(s + 0.05f * Mathf.Sin(Mathf.PI * s) * Wave(a, c.number + 5, 3, 9), 0.01f, 0.995f);
            float phi = s * Mathf.PI * 0.5f, across = Mathf.Sin(phi), up = c.high * Mathf.Pow(Mathf.Max(0f, Mathf.Cos(phi)), 0.86f);
            return CapPoint(c, a, across, up, Mathf.Pow(across, 8f) * (s > 0.8f ? 1f : 0f));
        }
        string Look(int i, int j)
        {
            if (j < under) return CityLooks.GillSkin;
            float s = 1f - (j - under - 1.5f) / top;
            return s < 0.4f ? crown : s > 0.955f ? rim : skin;
        }
        g.painted = (i, j) => GrownPaint.UnderCap(Round * i / sides, Mathf.Lerp(from / 0.95f, 1f, j / (float)under));
        g.Sheet(sides, under + 2 + top, P, Look, true, false, c.cut == null ? null : (i, j) => c.cut(g.at + g.turn * ((P(i, j) + P(i + 1, j + 1)) * 0.5f)));
        g.painted = null;
        if (c.gills > 0) Gills(g, c, from);
        (g.at, g.turn) = was;
    }

    static void Gills(Grown g, CapForm c, float from)
    {
        const int along = 7;
        float hang = Mathf.Min(0.95f, 0.085f * c.reach + 0.03f), lip = 0.045f * c.reach + 0.02f;
        int blades = Mathf.CeilToInt(c.gills / 2f);
        for (int k = 0; k < blades; k++)
        {
            float a = Round * (k + 0.5f * (U(c.number, k, 7011) - 0.5f)) / blades, start = k % 2 == 0 ? from : Mathf.Lerp(from, 1f, 0.32f + 0.14f * U(c.number, k, 7012));
            if (c.bare > 0.9f) break;
            start = Mathf.Max(start, c.bare);
            float swing = 0.03f * (U(c.number, k, 7013) - 0.5f);
            Vector3 P(int i, int j)
            {
                float t = i / (float)along, share = Mathf.Lerp(start, 0.965f, t), deep = hang * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.06f + 0.94f * t))), 0.75f);
                float up = UnderAt(c, share) - 0.6f * lip * share + 0.02f - (j == 0 ? 0f : deep);
                return CapPoint(c, a + swing * Mathf.Sin(5f * t), share, up, share * share * share);
            }
            if (c.cut != null && Enumerable.Range(0, 4).Any(i => c.cut(g.at + g.turn * P(2 * i, 0)))) continue;
            g.Leaf(along, 1, P, k % 3 == 0 ? CityLooks.CapFoot : CityLooks.CapGill);
        }
    }

    public static void Ceiling(Grown g, CapForm c, Func<float, float> edge, float under, int blades, float hang, string look, string blade)
    {
        const int sides = 48, rings = 7;
        var was = (g.at, g.turn, g.within);
        g.at = was.at + was.turn * c.at;
        g.turn = was.turn * Tilted(c.tilt);
        g.within = true;
        float lip = 0.045f * c.reach + 0.02f;
        Vector3 P(float a, float v, float down)
        {
            float share = v * edge(a) / c.reach;
            return CapPoint(c, a, share, UnderAt(c, share) - 0.6f * lip * share - down, share * share * share);
        }
        bool Cut(float a, float v) => c.cut != null && c.cut(g.at + g.turn * P(a, v, under));
        g.Sheet(sides, rings, (i, j) => P(Round * i / sides, j / (float)rings, under), (_, _) => look, true, false, (i, j) => Cut(Round * (i + 0.5f) / sides, (j + 0.5f) / rings));
        foreach (bool turned in new[] { false, true }) g.Sheet(sides, 1, (i, j) => P(Round * i / sides, j == 0 ? 1f : 0.985f, under + (j == 0 ? -0.05f : 0.3f)), (_, _) => Flesh, true, turned, (i, _) => Cut(Round * (i + 0.5f) / sides, 0.99f));
        for (int k = 0; k < blades; k++)
        {
            float a = Round * (k + 0.4f * (U(c.number, k, 7015) - 0.5f)) / blades, start = k % 2 == 0 ? 0.1f : k % 4 == 1 ? 0.55f : 0.32f;
            if (Cut(a, 0.6f) || Cut(a, 1f)) continue;
            g.Leaf(6, 1, (i, j) =>
            {
                float v = Mathf.Lerp(start, 1f, i / 6f);
                return P(a, v, under - 0.01f + (j == 0 ? 0f : hang * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.08f + 0.8f * i / 6f))));
            }, blade);
        }
        (g.at, g.turn, g.within) = was;
    }

    public static void Flakes(Grown g, CapForm c, int count, string look, float size)
    {
        var was = (g.at, g.turn);
        g.at = was.at + was.turn * c.at;
        g.turn = was.turn * Tilted(c.tilt);
        for (int k = 0; k < count; k++)
        {
            float a = Round * U(c.number, k, 7021), s = Mathf.Lerp(0.08f, 0.8f, Mathf.Sqrt(U(c.number, k, 7022))), wide = size * (0.4f + 1.1f * U(c.number, k, 7023));
            Vector3 On(float da, float ds)
            {
                float phi = Mathf.Clamp(s + ds, 0.01f, 0.93f) * Mathf.PI * 0.5f, across = Mathf.Sin(phi);
                return CapPoint(c, a + da, across, c.high * Mathf.Pow(Mathf.Max(0f, Mathf.Cos(phi)), 0.86f), 0f);
            }
            var middle = On(0f, 0f);
            if (c.cut != null && c.cut(g.at + g.turn * middle)) continue;
            var up = Vector3.Cross(On(0f, 0.03f) - middle, On(0.03f / Mathf.Max(0.1f, s), 0f) - middle).normalized;
            if (up.y < 0f) up = -up;
            Vector3 P(int i, int j)
            {
                float b = Round * i / 7f, reach = wide * (0.75f + 0.35f * U(c.number, k * 9 + i % 7, 7024)) / c.reach;
                var p = On(Mathf.Sin(b) * reach / Mathf.Max(0.15f, Mathf.Sin(s * 1.57f)), Mathf.Cos(b) * reach * 0.64f);
                return j == 0 ? p - up * 0.03f : middle + (p - middle) * (j == 1 ? 0.8f : 0f) + up * (0.05f + 0.1f * wide * (j - 1));
            }
            g.Sheet(7, 2, P, (_, _) => look, true, true);
        }
        (g.at, g.turn) = was;
    }

    public static Vector3 Along(StemForm s, float t)
    {
        float bend = t * t * (3f - 2f * t);
        return new Vector3(Mathf.Lerp(s.foot.x, s.top.x, 0.45f * t + 0.55f * bend), Mathf.LerpUnclamped(s.foot.y, s.top.y, t), Mathf.Lerp(s.foot.z, s.top.z, 0.45f * t + 0.55f * bend));
    }

    public static float RoundAt(StemForm s, float t, float a)
    {
        float high = Mathf.Max(0.01f, s.top.y - s.foot.y), foot = Mathf.Pow(Mathf.Clamp01(1f - t * high / (2.6f * s.round + 0.01f)), 2f);
        float round = Mathf.Lerp(s.waist, s.round, Mathf.Pow(Mathf.Abs(2f * t - 1f), 1.6f));
        float toe = s.toes > 0f ? Mathf.Pow(Mathf.Max(0f, 0.5f + 0.5f * Wave(a, s.number, 3, 5)), 2f) * s.toes * foot * foot : 0f;
        return round * (1f + s.spread * foot + 0.028f * Wave(a + 0.4f * t, s.number + 1, 8, 15) + 0.03f * Wave(a, s.number + 2, 2, 4)) + toe;
    }

    public static Vector3 OnStem(StemForm s, float t, float a, float proud = 0f) => Along(s, t) + Way(a) * (RoundAt(s, t, a) + proud);

    public static void Stem(Grown g, StemForm s, Func<int, int, bool> open = null)
    {
        float Tall(int i, int j)
        {
            float v = j / (float)s.rings;
            return Mathf.Clamp01(Mathf.Pow(v, 1.35f) * (1f + 0.2f * (1f - v) * (1f - v) * Wave(Round * i / s.sides, s.number + 3, 2, 7)));
        }
        int foot = Mathf.Max(1, Mathf.RoundToInt(s.rings * 0.2f));
        g.Sheet(s.sides, s.rings, (i, j) => OnStem(s, Tall(i, j), Round * i / s.sides), (_, j) => j < foot ? s.footLook ?? CityLooks.CapFoot : s.look ?? Flesh, true, false, open);
    }

    public static void Cushion(Grown g, Func<float, float, float, Vector3> on, float wide, float tall, float puff, int number)
    {
        g.Sheet(10, 3, (i, j) =>
        {
            float a = Round * i / 10f, v = 1f - j / 3f, reach = v * (0.88f + 0.11f * Wave(a, number, 2, 4));
            return on(Mathf.Cos(a) * reach * wide, Mathf.Sin(a) * reach * tall, j == 0 ? -0.03f : puff * Mathf.Sqrt(1f - v * v));
        }, (_, _) => Moss, true, true);
    }

    public static void MossTuft(Grown g, Vector3 at, float reach)
    {
        for (int k = 0; k < 6; k++) Boulder(g, at + Way(2.4f * k) * (reach * 0.8f * Mathf.Sqrt(k / 6f)), new Vector3(0.45f * reach, 0.2f * reach, 0.4f * reach), 50f * k, k, Moss);
    }

    public static void MossOn(Grown g, StemForm s, float reach, int runs, float least = 0f, bool broad = false, Func<Vector3, bool> bare = null)
    {
        float high = s.top.y - s.foot.y;
        for (int k = 0; k < runs; k++)
        {
            float a = Round * (k + 0.7f * U(s.number, k, 7031)) / runs, tall = reach * (0.3f + 0.7f * U(s.number, k, 7033));
            int beads = broad ? 3 : 6 + (int)(tall / 0.2f);
            for (int b = 0; b < beads; b++)
            {
                float v = b / (float)beads, size = (broad ? 2.6f : 1f) * Mathf.Lerp(0.29f, 0.1f, v) * (0.55f + 0.9f * U(s.number, k * 50 + b, 7034)), up = least * high + 0.12f + tall * v;
                float at = a + (0.62f * (1f - v) + 0.14f) * (U(s.number, k * 50 + b, 7035) - 0.5f);
                if (bare != null && bare(OnStem(s, Mathf.Clamp01(up / high), at))) continue;
                Cushion(g, (x, y, proud) => OnStem(s, Mathf.Clamp01((up + y) / high), at - x / RoundAt(s, up / high, at), proud), size, size * 1.35f, 0.05f + 0.16f * size, s.number + k * 50 + b);
            }
        }
    }

    public static void Skirt(Grown g, StemForm s, float t, float wide, float hang, int sides)
    {
        Vector3 P(int i, int j)
        {
            float a = Round * i / sides, v = j / 4f, ragged = 0.75f + 0.25f * Wave(a, s.number + 8, 4, 9), ruffle = 0.13f * wide * v * Wave(a, s.number + 9, 7, 13);
            float reach = RoundAt(s, t, a) + wide * Mathf.Sin(v * 1.35f) * (0.9f + 0.2f * ragged) + ruffle;
            return Along(s, t) + Way(a) * reach + Vector3.up * (0.12f * wide * Mathf.Sin(v * 3f) - hang * v * v * ragged);
        }
        string Look(int i, int j) => j == 3 ? CityLooks.CapRim : Flesh;
        g.Sheet(sides, 4, P, Look, true, true);
        g.Sheet(sides, 4, P, (_, _) => CityLooks.CapGill, true);
    }

    public static void Bracket(Grown g, Vector3 at, float outward, float wide, float deep, float thick, int number, float tip = 0f, bool rings = true, string look = null, int across = 10, int along = 4)
    {
        var was = (g.at, g.turn);
        g.at = was.at + was.turn * at;
        g.turn = was.turn * Quaternion.Euler(0f, outward, 0f) * Quaternion.Euler(tip, 0f, 0f);
        Vector3 Flat(int i, float v)
        {
            float a = Mathf.PI * i / across, edge = 1f + 0.05f * Wave(a, number, 3, 7);
            return new Vector3(Mathf.Cos(a) * wide * 0.5f * edge * v, 0f, Mathf.Sin(a) * deep * edge * v);
        }
        g.Sheet(across, along, (i, j) => Flat(i, 1f - j / (float)along) + Vector3.up * (-0.18f * thick * (1f - j / (float)along)),
            (_, j) => look ?? (!rings ? Shelf : j == 0 ? Puff : j % 2 == 1 ? Shelf : WornShelf));
        g.Sheet(across, 3, (i, j) => Flat(i, j / 3f) + Vector3.up * (-thick * (1f - 0.82f * Mathf.Pow(j / 3f, 1.5f))), (_, _) => CityLooks.CapGill);
        g.Sheet(across, 1, (i, j) => Flat(i, 1f) + Vector3.up * (j == 0 ? -0.18f * thick : -0.18f * thick), (_, _) => Puff);
        (g.at, g.turn) = was;
    }

    public static void Plate(Grown g, Vector3 at, float across, float deep, float thick, float square, Quaternion tip, int number)
    {
        const int sides = 30, along = 9;
        var was = (g.at, g.turn);
        g.at = was.at + was.turn * at;
        g.turn = was.turn * tip;
        Vector3 Flat(int i, float v)
        {
            float a = Round * i / sides, c = Mathf.Abs(Mathf.Cos(a)), s = Mathf.Abs(Mathf.Sin(a));
            float reach = Mathf.Pow(Mathf.Pow(c / across, square) + Mathf.Pow(s / deep, square), -1f / square) * (1f + 0.035f * Wave(a, number, 4, 9));
            return Way(a) * (reach * v) + Vector3.up * (-0.05f * reach * v * v * v + 0.02f * Wave(a + 4f * v, number + 1, 2, 5) * v);
        }
        string Ringed(int i, int j)
        {
            float v = 1f - (j + 0.5f) / along;
            if (j == 0) return Puff;
            float from = Vector3.Distance(Flat(i, v), new Vector3(0f, 0f, deep * 1.05f));
            return Mathf.FloorToInt((from + 0.1f * Wave(Round * i / sides, number + 2, 2, 6)) / 0.62f) % 2 == 0 ? Shelf : WornShelf;
        }
        g.Sheet(sides, along, (i, j) => Flat(i, 1f - j / (float)along) - Vector3.up * (j == 0 ? 0.35f * thick : 0f), Ringed, true);
        g.Sheet(sides, 3, (i, j) => Flat(i, j / 3f) - Vector3.up * (thick * (1f - 0.65f * Mathf.Pow(j / 3f, 2f))), (_, _) => CityLooks.CapGill, true);
        (g.at, g.turn) = was;
    }

    public const float LittlePlain = 1.3f;

    public static void Little(Grown g, Vector3 at, float high, float reach, int number, string skin = null, bool fine = true)
    {
        if (g.shown != GrownShown.Always)
        {
            Laid(g, at, high, reach, number, skin, g.shown == GrownShown.Plain ? 0 : fine ? 2 : 1);
            return;
        }
        g.shown = GrownShown.Whole;
        Laid(g, at, high, reach, number, skin, fine ? 2 : 1);
        g.shown = GrownShown.Plain;
        if (high >= LittlePlain) Laid(g, at, high, reach, number, skin, 0);
        g.shown = GrownShown.Always;
    }

    static void Laid(Grown g, Vector3 at, float high, float reach, int number, string skin, int detail)
    {
        var lean = new Vector2(0.35f * (U(number, 1, 7041) - 0.5f), 0.35f * (U(number, 2, 7041) - 0.5f));
        float dome = reach * (0.5f + 0.5f * U(number, 3, 7041)), stem = high - dome * 0.8f, round = Mathf.Max(0.012f, reach * (0.16f + 0.1f * U(number, 4, 7041)));
        var top = at + new Vector3(lean.x * stem, stem, lean.y * stem);
        g.Tube(new[] { at - Vector3.up * 0.08f, at + new Vector3(lean.x * stem * 0.3f, stem * 0.45f, lean.y * stem * 0.3f), top + Vector3.up * dome * 0.3f }, t => round * (1.45f - 0.6f * t), detail == 2 ? 7 : 4 + detail, (_, _) => skin == Lantern ? CityLooks.CapFoot : Flesh, null, false);
        bool glows = skin == Lantern;
        Cap(g, new CapForm { at = top, reach = reach, high = dome, droop = 0.1f * reach, inner = round * 0.7f, tilt = lean, number = number, sides = detail == 2 ? 14 : 8, rings = detail == 2 ? 6 : 2 + detail, skin = skin, crown = glows ? Lantern : null, rim = glows ? Puff : null });
    }

    public static void Crowd(Grown g, Vector3 at, float spread, float tallest, int count, int number, Func<float, float, float> ground, float lit = 0f, Func<Vector3, bool> clear = null)
    {
        for (int k = 0; k < count; k++)
        {
            float a = Round * U(number, k, 7051), d = spread * Mathf.Sqrt(U(number, k, 7052)), high = tallest * Mathf.Lerp(1f, 0.16f, Mathf.Sqrt(k / (float)count)) * (0.8f + 0.4f * U(number, k, 7053));
            var p = at + Way(a) * d;
            p.y = ground(p.x, p.z);
            if (clear != null && !clear(p)) continue;
            Little(g, p, high, high * (0.3f + 0.22f * U(number, k, 7054)), number * 31 + k, U(number, k, 7055) < lit ? Lantern : null, high > 0.35f);
        }
    }

    public static void Puffball(Grown g, Vector3 at, float reach, int number, string look = Puff)
    {
        g.Sheet(12, 6, (i, j) =>
        {
            float a = Round * i / 12f, up = Mathf.Lerp(-0.45f, 1.5708f, j / 6f), s = reach * (1f + 0.05f * Wave(a, number, 2, 5));
            return at + Way(a) * (Mathf.Cos(up) * s) + Vector3.up * (Mathf.Sin(up) * reach * 0.86f);
        }, (_, _) => look, true);
    }

    public static void Boulder(Grown g, Vector3 at, Vector3 size, float turn, int number, string look, int sides = 11, int rows = 7)
    {
        g.Sheet(sides, rows, (i, j) =>
        {
            float a = Round * i / sides, up = Mathf.Lerp(-0.7f, 1.5708f, j / (float)rows), s = 1f + 0.09f * Wave(a, number, 2, 5) * Mathf.Cos(up) + 0.06f * Wave(a + 2f * up, number + 1, 3, 6) * Mathf.Cos(up);
            float flat = Mathf.Pow(Mathf.Max(0f, Mathf.Cos(up)), 0.6f);
            return at + Quaternion.Euler(0f, turn, 0f) * new Vector3(Mathf.Cos(a) * flat * s * size.x, Mathf.Sin(up) * size.y, Mathf.Sin(a) * flat * s * size.z);
        }, (_, _) => look, true);
    }

    public static void Rope(Grown g, Vector3 a, Vector3 b, float sag, float thick, int parts = 8, string look = null)
    {
        var path = new Vector3[parts + 1];
        for (int i = 0; i <= parts; i++)
        {
            float t = i / (float)parts;
            path[i] = Vector3.Lerp(a, b, t) - Vector3.up * (4f * sag * t * (1f - t));
        }
        g.Tube(path, _ => thick * 0.5f, 5, (_, _) => look ?? CityLooks.Rope, null, false);
    }

    static float Edge(WallForm w, float a, float y)
    {
        float c = Mathf.Abs(Mathf.Cos(a)), s = Mathf.Abs(Mathf.Sin(a)), t = Mathf.Clamp01((y - w.low) / (w.high - w.low));
        float reach = Mathf.Pow(Mathf.Pow(c / w.across, w.square) + Mathf.Pow(s / w.deep, w.square), -1f / w.square);
        float foot = Mathf.Pow(1f - t, w.bend > 0f ? w.bend : 3f);
        return reach * (1f + w.belly * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 0.9f + 0.1f)) + w.flare * foot + 0.012f * Wave(a + 0.3f * t, w.number, 5, 11) + 0.012f * Wave(a, w.number + 1, 2, 4));
    }

    public static Vector3 OnWall(WallForm w, float a, float y, float proud = 0f)
    {
        float t = Mathf.Clamp01((y - w.low) / (w.high - w.low));
        return w.at + new Vector3(w.lean.x * t * t, y, w.lean.y * t * t) + Way(a) * (Edge(w, a, y) + proud);
    }

    static float Low(WallHole h, float u) => h.round ? Mathf.Lerp(h.low, h.high, 0.5f - 0.5f * Mathf.Sqrt(Mathf.Max(0f, 1f - u * u))) : h.low;

    static float High(WallHole h, float u) => h.round ? Mathf.Lerp(h.low, h.high, 0.5f + 0.5f * Mathf.Sqrt(Mathf.Max(0f, 1f - u * u))) : h.high - 0.42f * h.half * (1f - Mathf.Sqrt(Mathf.Max(0f, 1f - 0.96f * u * u)));

    public static void Wall(Grown g, WallForm w, IReadOnlyList<WallHole> holes, Func<float, bool> cut = null)
    {
        const int through = 8;
        float Wide(WallHole h) => h.half / Edge(w, h.angle, (h.low + h.high) * 0.5f);
        var angles = new List<float>();
        for (int i = 0; i < w.sides; i++)
        {
            float a = Round * i / w.sides;
            bool inHole = false;
            foreach (var h in holes) inHole |= Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, h.angle * Mathf.Rad2Deg)) * Mathf.Deg2Rad < Wide(h) + 0.035f;
            if (!inHole) angles.Add(a);
        }
        foreach (var h in holes)
            for (int k = 0; k <= through; k++) angles.Add(Mathf.Repeat(h.angle + Wide(h) * (2f * k / through - 1f), Round));
        angles.Sort();
        for (int k = angles.Count - 1; k > 0; k--)
            if (angles[k] - angles[k - 1] < 0.004f) angles.RemoveAt(k);
        var edges = holes.SelectMany(h => new[] { h.low, h.high }).Where(y => y > w.low && y < w.high).Distinct().ToList();
        var heights = Enumerable.Range(0, w.rows + 1).Select(j => Mathf.Lerp(w.low, w.high, j / (float)w.rows)).Where(o => o <= w.low || o >= w.high || edges.All(y => Mathf.Abs(o - y) >= 0.09f)).Concat(edges).ToList();
        heights.Sort();
        int n = angles.Count;
        bool Open(int i, int j)
        {
            float a0 = angles[i], a1 = i + 1 < n ? angles[i + 1] : angles[0] + Round, a = (a0 + a1) * 0.5f, y = (heights[j] + heights[j + 1]) * 0.5f;
            if (cut != null && cut(a)) return true;
            foreach (var h in holes)
                if (Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, h.angle * Mathf.Rad2Deg)) * Mathf.Deg2Rad < Wide(h) && y > h.low && y < h.high) return true;
            return false;
        }
        string foot = w.footLook ?? CityLooks.CapFoot;
        g.Sheet(n, heights.Count - 1, (i, j) => OnWall(w, angles[i], heights[j]), (_, j) => heights[j] < w.low + 0.3f ? foot : w.look, true, false, Open);
        bool wasWithin = g.within;
        if (w.thick > 0f)
        {
            g.within = true;
            g.Sheet(n, heights.Count - 1, (i, j) => OnWall(w, angles[i], heights[j], -w.thick), (_, j) => w.insideFoot != null && heights[j] < w.low + 0.22f ? w.insideFoot : w.inside ?? w.look, true, true, Open);
            g.Sheet(n, 1, (i, j) => OnWall(w, angles[i], w.high, j == 0 ? 0f : -w.thick), (_, _) => w.inside ?? w.look, true, false, (i, _) => cut != null && cut(angles[i]));
            g.within = wasWithin;
        }
        foreach (var h in holes)
        {
            float wide = Wide(h);
            float A(int i) => h.angle + wide * (2f * i / through - 1f);
            float Part(int i) => 2f * i / through - 1f;
            foreach (bool inner in new[] { false, true })
            {
                if (inner && w.thick <= 0f) continue;
                g.within = inner || wasWithin;
                float proud = inner ? -w.thick : 0f;
                string look = inner ? w.inside ?? w.look : w.look;
                g.Sheet(through, 1, (i, j) => OnWall(w, A(i), j == 0 ? High(h, Part(i)) : h.high, proud), (_, _) => look, false, inner);
                if (h.round) g.Sheet(through, 1, (i, j) => OnWall(w, A(i), j == 0 ? h.low : Low(h, Part(i)), proud), (_, _) => look, false, inner);
            }
            g.within = wasWithin;
            if (w.thick > 0f)
            {
                g.Sheet(through, 1, (i, j) => OnWall(w, A(i), High(h, Part(i)), j == 0 ? 0f : -w.thick), (_, _) => w.look, false, true);
                g.Sheet(through, 1, (i, j) => OnWall(w, A(i), Low(h, Part(i)), j == 0 ? 0f : -w.thick), (_, _) => h.round ? w.look : Tuff);
                if (!h.round)
                    foreach (int side in new[] { 0, through })
                        g.Sheet(1, 1, (i, j) => OnWall(w, A(side), i == 0 ? h.low : High(h, Part(side)), j == 0 ? 0f : -w.thick), (_, _) => w.look, false, side == 0);
            }
            if (h.pane != null)
            {
                g.Leaf(through, 1, (i, j) => OnWall(w, A(i), j == 0 ? Low(h, Part(i)) : High(h, Part(i)), -0.45f * w.thick), h.pane);
                float mid = (h.low + h.high) * 0.5f;
                g.Tube(new[] { OnWall(w, h.angle, h.low, -0.4f * w.thick), OnWall(w, h.angle, mid, -0.36f * w.thick), OnWall(w, h.angle, h.high, -0.4f * w.thick) }, _ => 0.02f, 5, (_, _) => Shelf);
                g.Tube(new[] { OnWall(w, h.angle - wide, mid, -0.4f * w.thick), OnWall(w, h.angle, mid + 0.04f, -0.36f * w.thick), OnWall(w, h.angle + wide, mid, -0.4f * w.thick) }, _ => 0.02f, 5, (_, _) => Shelf);
            }
            if (h.frame != null && h.round && w.thick > 0f)
            {
                g.within = true;
                g.Tube(Enumerable.Range(0, 17).Select(k => OnWall(w, h.angle + wide * 1.04f * Mathf.Sin(Round * k / 16f), (h.low + h.high) * 0.5f - (h.high - h.low) * 0.52f * Mathf.Cos(Round * k / 16f), -w.thick - 0.015f)).ToList(), _ => 0.045f, 6, (_, _) => h.frame);
                g.within = wasWithin;
            }
            if (h.frame != null)
            {
                var path = new List<Vector3>();
                if (h.round)
                    for (int k = 0; k <= 16; k++)
                    {
                        float b = Round * k / 16f;
                        path.Add(OnWall(w, h.angle + wide * 1.04f * Mathf.Sin(b), (h.low + h.high) * 0.5f - (h.high - h.low) * 0.52f * Mathf.Cos(b), 0.02f));
                    }
                else
                {
                    path.Add(OnWall(w, h.angle - wide * 1.05f, h.low - 0.04f, 0.02f));
                    path.Add(OnWall(w, h.angle - wide * 1.05f, Mathf.Lerp(h.low, h.high, 0.5f), 0.02f));
                    for (int k = 0; k <= through; k++) path.Add(OnWall(w, h.angle + wide * 1.05f * Part(k), High(h, Part(k)) + 0.03f, 0.02f));
                    path.Add(OnWall(w, h.angle + wide * 1.05f, Mathf.Lerp(h.low, h.high, 0.5f), 0.02f));
                    path.Add(OnWall(w, h.angle + wide * 1.05f, h.low - 0.04f, 0.02f));
                }
                float round = h.round ? 0.055f : 0.085f;
                g.Tube(path, _ => round, 7, (_, _) => h.frame);
            }
        }
    }

    public static void MossUp(Grown g, WallForm w, float angle, float half, float low, float high, int number)
    {
        float round = Edge(w, angle, low), size = half * round * 1.35f;
        int beads = Mathf.Max(3, Mathf.CeilToInt((high - low) / (size * 1.05f)));
        for (int b = 0; b < beads; b++)
        {
            float v = (b + 0.5f) / beads, up = Mathf.Lerp(low, high, v), at = angle + half * 0.9f * (U(number, b, 7061) - 0.5f), wide = size * (0.6f + 0.55f * U(number, b, 7062)) * (1f - 0.35f * v);
            Cushion(g, (x, y, proud) => OnWall(w, at - x / Edge(w, at, up), up + y, proud), wide, wide * 1.3f, 0.04f + 0.18f * wide, number * 7 + b);
        }
    }

    const float SeamOpen = 0.0006f;

    public static void Stones(KitRecipe r, WallForm w, float low, float high, float proud, int number, Func<float, bool> open = null, float deep = 0.34f)
    {
        var g = new Grown(r);
        int parts = Mathf.Max(12, Mathf.RoundToInt(Round * Edge(w, 0f, w.low) / 0.22f));
        float seamAt = Round * Mathf.RoundToInt(parts * 0.75f) / parts;
        Vector3 On(int i, float up, float by)
        {
            var p = OnWall(w, seamAt + Round * i / parts + (i == parts ? SeamOpen : 0f), w.low, by);
            p.y = w.at.y + up;
            return p;
        }
        bool Out(int i) => open != null && (open(seamAt + Round * Mathf.Repeat(i, parts) / parts) || open(seamAt + Round * (Mathf.Repeat(i, parts) + 1f) / parts));
        var walked = new float[parts + 1];
        for (int i = 1; i <= parts; i++) walked[i] = walked[i - 1] + Vector3.Distance(On(i - 1, 0f, proud), On(i, 0f, proud));
        float own = Mathf.Floor(24f * U(w.number, 0, 7071)) / 24f;
        g.painted = (i, j) => new Vector2(own + walked[i] / GrownPaint.TuffAcross, (w.at.y + (j == 0 ? low : high) + (j == 2 ? deep : 0f)) / GrownPaint.TuffHigh);
        g.Sheet(parts, 1, (i, j) => On(i, j == 0 ? low : high, proud), (_, _) => CityLooks.TuffCourses, false, false, (i, _) => Out(i));
        g.painted = (i, j) => new Vector2(own + walked[i] / GrownPaint.TuffAcross, (w.at.y + high + 0.1f + 0.2f * j) / GrownPaint.TuffHigh);
        g.Sheet(parts, 1, (i, j) => On(i, high, j == 0 ? proud : proud - deep), (_, _) => CityLooks.TuffCourses, false, false, (i, _) => Out(i));
        g.painted = null;
        for (int i = 0; i < parts; i++)
            foreach (int e in new[] { 0, 1 })
                if (!Out(i) && Out(i + 2 * e - 1))
                {
                    Vector3 a = On(i + e, low, proud), b = On(i + e, high, proud), c = On(i + e, high, proud - deep), d = On(i + e, low, proud - deep);
                    RigShapes.Flat(g.Of(Tuff), a, b, c, d, On(i + e, 0f, 0f) - On(i + 1 - e, 0f, 0f));
                }
    }
}

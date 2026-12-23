using System;
using System.Collections.Generic;
using UnityEngine;

// The sleeping giant's own stuff as grown skins of a building kit recipe (the giant landing, docs/design/studies/city-from-ground/quarters/giant/): a great rope laid of three twisted strands, a lashing's turns, the fist knot a rope ends in, a thicket pole, a barnacle and the padded crust a post stands on, a panel of woven weed, a shed scale lying on whatever it covers, and the shell roof the riders' houses wear (ShellForm: a hood high at the front and drawn in at the back, laid with scales in rows), with a pearl lamp and a knotted cord. Every wave is a fixed hash of a number, never a seed of the world's.
public struct ShellForm
{
    public Vector3 at;
    public float half, eaves, rise, front, back, lip, droop, close, wall, ends;
    public int number, bands, rows, across;
    public bool crest, patched, under;

    public float Length => back - front;

    public bool Indoors(float z) => z > wall && (ends <= 0f || z < ends);
}

public static class GiantGrowth
{
    public const string Weed = "giant.weed", Scale = "giant.scale", Thicket = "giant.thicket", Barnacle = "giant.barnacle", Pearl = "giant.pearl";
    public const string WornWeed = Weed + KitMesh.Worn, WornThicket = Thicket + KitMesh.Worn, WornScale = Scale + KitMesh.Worn;
    const float Round = 2f * Mathf.PI;

    static float U(int number, int k, int salt) => CapGrowth.U(number, k, salt);

    public static void Pole(Grown g, Vector3 a, Vector3 b, float round, int number = 1, string look = null)
    {
        var way = b - a;
        var side = Vector3.Cross(way, Mathf.Abs(way.normalized.y) > 0.8f ? Vector3.right : Vector3.up).normalized;
        float bend = 0.02f * way.magnitude;
        g.Tube(new[] { a, Vector3.Lerp(a, b, 0.36f) + side * (bend * (U(number, 1, 8701) - 0.5f)), Vector3.Lerp(a, b, 0.7f) + side * (bend * (U(number, 2, 8701) - 0.5f)), b }, t => round * (1.1f - 0.25f * t), 6, (_, _) => look ?? (number % 3 == 0 ? WornThicket : Thicket));
    }

    public static void Laid(Grown g, IReadOnlyList<Vector3> path, float round, int number, bool fine, float from = 0f)
    {
        int sides = fine ? 9 : 6;
        var line = new List<Vector3>();
        float step = fine ? 1.6f : 3f;
        for (int k = 1; k < path.Count; k++)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(Vector3.Distance(path[k - 1], path[k]) / step));
            for (int i = 0; i < n; i++) line.Add(Vector3.Lerp(path[k - 1], path[k], i / (float)n));
        }
        line.Add(path[^1]);
        Roped(g, line, round, sides, from, number);
    }

    static void Roped(Grown g, IReadOnlyList<Vector3> line, float round, int sides, float from, int number)
    {
        int rings = line.Count;
        var walked = new float[rings];
        walked[0] = from;
        for (int k = 1; k < rings; k++) walked[k] = walked[k - 1] + Vector3.Distance(line[k - 1], line[k]);
        float turns = Mathf.Max(1f, 0.55f / round);
        g.painted = (i, j) => new Vector2(turns * walked[j] / GrownPaint.RopeLong, i / (float)sides);
        g.Sheet(sides, rings - 1, (i, j) =>
        {
            var way = (line[Mathf.Min(rings - 1, j + 1)] - line[Mathf.Max(0, j - 1)]).normalized;
            var side = Vector3.Cross(way, Mathf.Abs(way.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            float a = Round * i / sides;
            return line[j] + (side * Mathf.Cos(a) + Vector3.Cross(side, way) * Mathf.Sin(a)) * (round * (1f + 0.05f * CapGrowth.Wave(a + 2f * walked[j], number, 2, 4)));
        }, (_, _) => CityLooks.LaidRope, true);
        g.painted = null;
    }

    public static void Turns(Grown g, Vector3 at, Vector3 axis, float round, int count, float thick, string look = null)
    {
        if (look is null or CityLooks.Rope)
        {
            RigShapes.Wrap(g, at, axis, round, thick, count, round > 0.2f ? 11 : 7);
            return;
        }
        axis = axis.normalized;
        var side = Vector3.Cross(axis, Mathf.Abs(axis.y) > 0.8f ? Vector3.right : Vector3.up).normalized;
        var other = Vector3.Cross(axis, side);
        int each = round > 0.2f ? 11 : 7;
        var path = new Vector3[count * each + 1];
        for (int k = 0; k < path.Length; k++)
        {
            float a = Round * k / each;
            path[k] = at + axis * (thick * 1.9f * (k / (float)each - count * 0.5f)) + (side * Mathf.Cos(a) + other * Mathf.Sin(a)) * (round + thick * 0.6f);
        }
        g.Tube(path, _ => thick, 4, (_, _) => look ?? CityLooks.Rope);
    }

    public static void Knot(Grown g, Vector3 at, float reach, int number)
    {
        var was = g.shown;
        g.shown = GrownShown.Whole;
        Fist(g, at, reach, number);
        g.shown = GrownShown.Plain;
        g.Sheet(6, 4, (i, j) =>
        {
            float a = Round * i / 6f, up = Mathf.PI * (j / 4f - 0.5f);
            return at + new Vector3(Mathf.Cos(a) * Mathf.Cos(up), Mathf.Sin(up), Mathf.Sin(a) * Mathf.Cos(up)) * reach;
        }, (i, j) => (i + j) % 2 == 0 ? CityLooks.GreatRope : CityLooks.RopeLay, true);
        g.shown = was;
    }

    public static void Fist(Grown g, Vector3 at, float reach, int number, bool fine = true)
    {
        var turn = Quaternion.Euler(20f * U(number, 1, 8711), 360f * U(number, 2, 8711), 14f * U(number, 3, 8711));
        const int loops = 4;
        float thick = reach * 0.2f;
        CapGrowth.Puffball(g, at - Vector3.up * reach * 0.1f, reach * 0.74f, number, CityLooks.RopeLay);
        foreach (var facing in new[] { Quaternion.identity, Quaternion.Euler(90f, 0f, 0f), Quaternion.Euler(0f, 0f, 90f) })
            for (int k = 0; k < loops; k++)
            {
                float off = (k - (loops - 1) * 0.5f) * thick * 1.85f, wide = Mathf.Sqrt(Mathf.Max(0.05f, reach * reach - off * off)) - thick * 0.35f;
                var path = new Vector3[fine ? 15 : 9];
                for (int i = 0; i < path.Length; i++)
                {
                    float a = Round * i / (path.Length - 1), w = wide * (1f + 0.05f * Mathf.Cos(4f * a + (k % 2 == 0 ? 0f : Mathf.PI)));
                    path[i] = at + turn * (facing * new Vector3(Mathf.Cos(a) * w, off, Mathf.Sin(a) * w));
                }
                Roped(g, path, thick, fine ? 7 : 5, k * 0.7f, number + k);
            }
    }

    public static void BarnacleOn(Grown g, Vector3 at, Vector3 up, float size, int number)
    {
        var turn = Quaternion.FromToRotation(Vector3.up, up.normalized) * Quaternion.Euler(14f * (U(number, 1, 8721) - 0.5f), 360f * U(number, 2, 8721), 14f * (U(number, 3, 8721) - 0.5f));
        g.Sheet(8, 4, (i, j) =>
        {
            float a = Round * i / 8f, rib = i % 2 == 0 ? 1.08f : 0.9f;
            var (reach, high) = j switch { 0 => (1f, -0.12f), 1 => (0.72f, 0.55f), 2 => (0.46f, 1f), 3 => (0.32f, 0.96f), _ => (0.12f, 0.55f) };
            return at + turn * new Vector3(Mathf.Cos(a) * reach * rib * size, high * size, Mathf.Sin(a) * reach * rib * size);
        }, (_, j) => j == 3 ? Barnacle + KitMesh.Worn : Barnacle, true);
    }

    public static void Pad(Grown g, Vector3 at, float reach, int number)
    {
        CapGrowth.Boulder(g, at - Vector3.up * 0.03f, new Vector3(reach, reach * 0.42f, reach * 0.92f), 360f * U(number, 1, 8731), number, number % 2 == 0 ? Barnacle : Barnacle + KitMesh.Worn);
        for (int k = 0; k < 5; k++)
        {
            float a = Round * (k + U(number, k, 8732)) / 5f, off = 0.55f + 0.35f * U(number, k, 8733);
            BarnacleOn(g, at + new Vector3(Mathf.Cos(a) * reach * off, reach * 0.4f * (1.05f - off), Mathf.Sin(a) * reach * off), new Vector3(Mathf.Cos(a), 1.2f, Mathf.Sin(a)), reach * (0.12f + 0.2f * U(number, k, 8734)), number * 5 + k);
        }
    }

    const float Turned = 0.8f;

    public static void Woven(Grown g, Func<float, float, Vector3> on, int across, int up, float bulge = 0.022f, string look = null, string other = null, bool both = true, Vector3? within = null, Func<Vector3, bool> indoors = null)
    {
        string a = look ?? CityLooks.DriedWeed, b = other ?? CityLooks.OldWeed;
        Vector3 P(int i, int j, float side)
        {
            float u = i / (float)across, v = j / (float)up;
            var p = on(u, v);
            if (i == 0 || j == 0 || i == across || j == up) return p;
            var n = Vector3.Cross(on(Mathf.Min(1f, u + 0.02f), v) - p, on(u, Mathf.Min(1f, v + 0.02f)) - p).normalized;
            return p + n * (bulge * ((i / 2 + j) % 2 == 0 ? 1f : -1f) + side * 0.012f);
        }
        string Look(int i, int j) => (i / 2 + j) % 2 == 0 ? a : b;
        string laid = (a, b) switch { (CityLooks.DriedWeed, CityLooks.OldWeed) or (CityLooks.OldWeed, CityLooks.DriedWeed) => CityLooks.WovenWeed, (WornWeed, CityLooks.OldWeed) => CityLooks.WovenGreen, _ => null };
        void Cloth(bool turned)
        {
            if (laid == null)
            {
                g.Sheet(across, up, (i, j) => P(i, j, 0f), Look, false, turned);
                return;
            }
            int wide = Mathf.Max(1, Mathf.CeilToInt(across / 2f)), high = Mathf.Max(1, Mathf.CeilToInt(up / 2f));
            Vector3 Facing(float u, float v) => Vector3.Cross(on(u + 0.03f, v) - on(u - 0.03f, v), on(u, v + 0.03f) - on(u, v - 0.03f)).normalized;
            var facing = Facing(0.5f, 0.5f);
            Vector3 rise = Mathf.Abs(facing.y) > 0.8f ? Vector3.forward : (Vector3.up - facing * facing.y).normalized, flat = Vector3.Cross(rise, facing);
            if (flat.x + flat.z < 0f) flat = -flat;
            bool round = Vector3.Dot(Facing(0.04f, 0.5f), facing) < Turned || Vector3.Dot(Facing(0.96f, 0.5f), facing) < Turned || Vector3.Dot(Facing(0.5f, 0.04f), facing) < Turned || Vector3.Dot(Facing(0.5f, 0.96f), facing) < Turned;
            float[] along = new float[wide + 1], over = new float[high + 1];
            for (int i = 1; i <= wide; i++) along[i] = along[i - 1] + Vector3.Distance(on((i - 1f) / wide, 0.5f), on(i / (float)wide, 0.5f));
            for (int j = 1; j <= high; j++) over[j] = over[j - 1] + Vector3.Distance(on(0.5f, (j - 1f) / high), on(0.5f, j / (float)high));
            g.painted = (i, j) => on(i / (float)wide, j / (float)high) is var p ? new Vector2((round ? along[i] : Vector3.Dot(p, flat)) / GrownPaint.WeaveAcross, (round ? over[j] : Vector3.Dot(p, rise)) / GrownPaint.WeaveUp) / GrownPaint.Strand : default;
            g.Sheet(wide, high, (i, j) => on(i / (float)wide, j / (float)high), (_, _) => laid, false, turned);
            g.painted = null;
        }
        if (within is { } room)
        {
            Vector3 mid = on(0.5f, 0.5f), n = Vector3.Cross(on(0.52f, 0.5f) - mid, on(0.5f, 0.52f) - mid);
            bool front = Vector3.Dot(n, room - mid) < 0f;
            string Lined(int i, int j) => j % 5 == 2 ? CityLooks.DriedWeed : CityLooks.Bleached;
            var was = g.within;
            Cloth(front);
            float deep = (front ? -1f : 1f) * Mathf.Max(0.05f, 1.7f * bulge);
            float shy = Mathf.Min(0.1f, Mathf.Abs(deep) / Mathf.Max(0.1f, Vector3.Distance(on(0f, 0.5f), on(1f, 0.5f))));
            foreach (bool inside in indoors == null ? new[] { true } : new[] { false, true })
            {
                g.within = inside;
                g.Sheet(across, up, Lining, Lined, false, !front, indoors == null ? null : (i, j) => indoors(on((i + 0.5f) / across, (j + 0.5f) / up)) != inside);
            }
            Vector3 Lining(int i, int j)
            {
                float u = Mathf.Min(0.98f, i / (float)across), v = Mathf.Min(0.98f, j / (float)up);
                var at = on(u, v);
                var p = i == 0 || i == across ? on(i == 0 ? shy : 1f - shy, j / (float)up) : P(i, j, 0f);
                return p + Vector3.Cross(on(u + 0.02f, v) - at, on(u, v + 0.02f) - at).normalized * deep;
            }
            g.within = was;
            return;
        }
        Cloth(false);
        if (both) Cloth(true);
    }

    public static void ScaleOn(Grown g, Func<float, float, Vector3> on, float u, float v, float wide, float tall, float lift, string look, string edge, bool fine = true, bool rim = true)
    {
        int across = fine ? 6 : 2, along = fine ? 4 : 2;
        Vector3 P(int i, int j)
        {
            float a = 2f * i / across - 1f, b = j / (float)along, narrow = b < 0.45f ? 0.86f + 0.3f * b : Mathf.Sqrt(Mathf.Max(0.02f, 1f - Mathf.Pow((b - 0.45f) / 0.58f, 2.4f)));
            float x = u + a * wide * 0.5f * narrow, y = v + b * tall;
            var p = on(x, y);
            var n = Vector3.Cross(on(x, y + 0.01f) - p, on(x + 0.01f, y) - p).normalized;
            return p + n * (0.02f + lift * (0.25f + 0.75f * b) + 0.35f * lift * (1f - a * a) + (Mathf.Abs(a) < 0.1f ? 0.2f * lift : 0f));
        }
        string Look(int i, int j) => j == along - 1 ? edge : look;
        g.Sheet(across, along, P, Look);
        if (!fine || !rim) return;
        g.Sheet(across, 1, (i, j) => P(i, along) - (P(i, along) - P(i, along - 1)).normalized * (j == 0 ? 0f : 0.03f) - Vector3.up * (j == 0 ? 0f : 0.035f), (_, _) => CityLooks.ScaleInner);
    }

    public static float Narrowed(ShellForm f, float v) => f.half * Mathf.Sqrt(Mathf.Max(0f, 1f - f.close * Mathf.Pow(Mathf.Clamp01(v), 4.2f))) * Band(f, v, 0.07f);

    static float Band(ShellForm f, float v, float step)
    {
        if (f.under) return 1f - 0.62f * step - 0.03f + (f.bands > 3 ? 0.1f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(v)) : 0f);
        if (f.bands <= 1) return 1f;
        float in_ = Mathf.Repeat(Mathf.Clamp(v, 0f, 0.999f) * f.bands, 1f);
        return 1f + step * (0.5f - in_) + (f.bands > 3 ? 0.1f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(v)) : 0f);
    }

    static float Risen(ShellForm f, float v) => f.rise * (1f - f.droop * Mathf.Pow(Mathf.Clamp01(v), 2f) + (f.bands > 3 ? 0.16f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(v)) : 0.04f * Mathf.Sin(Mathf.PI * v))) * Band(f, v, 0.1f);

    static float Eaved(ShellForm f, float v) => f.eaves * (1f - 0.62f * (f.close > 0.5f ? Mathf.Pow(Mathf.Clamp01(v), 2.4f) : 0f));

    public static Vector3 OnShell(ShellForm f, float u, float v)
    {
        float a = Mathf.Clamp(u, -1.12f, 1.12f) * Mathf.PI * 0.5f, s = Mathf.Sin(a), c = Mathf.Cos(a);
        float x = Narrowed(f, v) * Mathf.Sign(s) * Mathf.Pow(Mathf.Abs(s), 0.86f), y = Eaved(f, v) + Risen(f, v) * (c >= 0f ? Mathf.Pow(c, 0.82f) : c * 0.5f);
        float peak = f.lip * Mathf.Max(0f, c) * Mathf.Pow(1f - Mathf.Clamp01(v), 2f);
        float z = Mathf.LerpUnclamped(f.front, f.back, v) - peak - 0.12f * peak * CapGrowth.Wave(3f * u, f.number, 1, 3);
        return f.at + new Vector3(x, y + 0.28f * peak, z);
    }

    public static float RoofAt(ShellForm f, float x, float z)
    {
        float v = (z - f.front) / f.Length, share = Mathf.Clamp01(Mathf.Abs(x) / Mathf.Max(0.05f, Narrowed(f, v)));
        float s = Mathf.Pow(share, 1f / 0.86f);
        return Eaved(f, v) + Risen(f, v) * Mathf.Pow(Mathf.Sqrt(Mathf.Max(0f, 1f - s * s)), 0.82f);
    }

    public static void Shell(Grown g, ShellForm f)
    {
        Vector3 On(float u, float v) => OnShell(f, u, v);
        var inner = f;
        inner.under = true;
        g.shown = GrownShown.Whole;
        g.Sheet(18, 14, (i, j) => OnShell(inner, -1f + i / 9f, j / 14f), (i, j) => (i + j) % 2 == 0 ? WornWeed : CityLooks.HideDark);
        foreach (bool indoors in new[] { false, true })
        {
            g.within = indoors;
            g.Sheet(18, 14, (i, j) => OnShell(inner, -1f + i / 9f, j / 14f) - Vector3.up * 0.05f, (_, j) => j % 4 == 1 ? CityLooks.DriedWeed : CityLooks.Bleached, false, true, (i, j) => OnShell(inner, -1f + (i + 0.5f) / 9f, (j + 1.05f) / 14f) is var q && f.Indoors(q.z - f.at.z) != indoors);
        }
        g.within = false;
        Vector3 Proud(float u, float v, float by)
        {
            var p = On(u, v);
            var n = Vector3.Cross(On(u, v + 0.01f) - p, On(u + 0.01f, v) - p).normalized;
            return p + n * by;
        }
        foreach (bool whole in new[] { true, false })
        {
            g.shown = whole ? GrownShown.Whole : GrownShown.Plain;
            int wide = whole ? 16 : 8, deep = whole ? 12 : 6;
            g.painted = (i, j) => new Vector2(f.across * i / (float)wide / GrownPaint.ScalesAcross, (0.25f + j / (float)deep * f.rows) / GrownPaint.ScaleRows);
            g.Sheet(wide, deep, (i, j) => Proud(-1.02f + 2.04f * i / wide, j / (float)deep, 0.05f), (_, _) => CityLooks.ScaleSkin);
            g.painted = null;
        }
        g.shown = GrownShown.Whole;
        for (int j = 0; j < f.rows; j++)
        {
            float v = (j - 0.25f) / f.rows, tall = 1.55f / f.rows;
            int n = Mathf.Max(3, Mathf.RoundToInt(f.across * Mathf.Lerp(0.55f, 1f, Narrowed(f, v) / f.half)));
            for (int k = 0; k < n; k++)
            {
                int id = f.number + j * 40 + k;
                float u = -1.02f + 2.04f * (k + (j % 2 == 0 ? 0.5f : 0.08f + 0.9f * k / n)) / n, side = 2.45f / n * (0.93f + 0.16f * U(id, 1, 8741)), roll = U(id, 2, 8741);
                bool rim = j == 0 || k == 0 || k == n - 1;
                if (!rim && U(id, 6, 8741) > 0.1f) continue;
                string look = roll < 0.07f ? CityLooks.OldScale : roll < 0.24f ? WornScale : Scale;
                ScaleOn(g, On, u, Mathf.Max(-0.02f, v) + 0.012f * U(id, 3, 8741), side, tall * (0.94f + 0.12f * U(id, 4, 8741)), 0.085f + 0.03f * U(id, 5, 8741), look, roll < 0.07f ? CityLooks.HideDark : CityLooks.ScaleEdge, j == 0, j == 0);
            }
        }
        g.shown = GrownShown.Always;
        if (!f.crest) return;
        int spikes = Mathf.Max(5, Mathf.RoundToInt(f.Length / 0.85f));
        for (int k = 0; k < spikes; k++)
        {
            float v = 0.02f + 0.9f * k / spikes, tall = (0.55f + 0.3f * Mathf.Sin(Mathf.PI * (0.2f + 0.7f * v))) * Mathf.Min(1.5f, f.rise / 2.2f), long_ = 0.62f * tall + 0.25f;
            var foot = On(0f, v) - f.at;
            foreach (bool turned in new[] { false, true })
                g.Sheet(5, 3, (i, j) =>
                {
                    float a = i / 5f, b = j / 3f, lean = 0.5f * b * b;
                    return f.at + foot + new Vector3(0.045f * (turned ? -1f : 1f) * (1f - b) * Mathf.Sin(Mathf.PI * a), -0.06f + tall * b * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * (0.06f + 0.88f * a))), 0.5f), long_ * (a - 0.5f) * (1f - 0.35f * b) + lean * tall);
                }, (_, j) => j == 2 ? CityLooks.ScaleEdge : k % 3 == 0 ? CityLooks.OldScale : Scale, false, turned);
        }
    }

    public static void Lamp(KitRecipe r, Grown g, Vector3 hook, float drop, float size = 0.17f)
    {
        var at = hook - Vector3.up * drop;
        CapGrowth.Rope(g, hook, at + Vector3.up * size, 0f, 0.018f, 1);
        foreach (int half in new[] { 0, 1 })
            g.Sheet(9, 4, (i, j) =>
            {
                float a = Mathf.PI * i / 9f, b = j / 4f, reach = size * Mathf.Sin(Mathf.PI * (0.08f + 0.84f * b));
                float side = half == 0 ? 1f : -1f;
                return at + new Vector3(Mathf.Cos(a) * reach, size * (1f - 2f * b) * 0.95f, side * (Mathf.Sin(a) * reach * 0.62f + 0.03f * size));
            }, (i, j) => j == 0 || i % 4 == 3 ? Pearl : CityLooks.PearlLit, false, half == 0);
        Turns(g, at + Vector3.up * size * 0.98f, Vector3.up, size * 0.2f, 2, 0.012f);
        r.Glow(SolidShape.Dome, CityLooks.PearlLit, at - Vector3.up * size * 0.3f, Vector3.one * size * 2.6f, Quaternion.identity);
    }

    public static void Pane(Grown g, Vector3 at, float reach, string look)
    {
        g.Sheet(14, 3, (i, j) => at + new Vector3(Mathf.Cos(Round * i / 14f), Mathf.Sin(Round * i / 14f), 0f) * (reach * (1f - j / 3f)) - Vector3.forward * (0.3f * reach * Mathf.Sin(j / 3f * 1.57f)), (_, j) => j == 0 ? Pearl : look, true);
    }

    public static void KnottedCord(Grown g, Vector3 at, float drop, int knots, int number, string look = null)
    {
        CapGrowth.Rope(g, at, at - Vector3.up * drop, 0f, 0.022f, 1, look ?? CityLooks.Dulse);
        for (int k = 0; k < knots; k++)
            KnotAt(g, at - Vector3.up * (drop * (k + 0.6f + 0.4f * U(number, k, 8751)) / knots), 0.036f + 0.02f * U(number, k, 8752), look ?? CityLooks.Dulse);
        g.Tube(new[] { at - Vector3.up * drop, at - Vector3.up * (drop + 0.12f) }, t => 0.012f + 0.03f * t, 5, (_, _) => look ?? CityLooks.Dulse);
    }

    static void KnotAt(Grown g, Vector3 at, float reach, string look) => g.Sheet(6, 3, (i, j) =>
    {
        float a = Round * i / 6f, up = Mathf.PI * (j / 3f - 0.5f);
        return at + new Vector3(Mathf.Cos(a) * Mathf.Cos(up), 0.9f * Mathf.Sin(up) + 0.2f, Mathf.Sin(a) * Mathf.Cos(up)) * reach;
    }, (_, _) => look, true);

    public static void Net(Grown g, Func<float, float, Vector3> on, int across, int up, float thick = 0.014f, string look = null) => SmallThings.Net(g, on, across, up, thick, look ?? CityLooks.Rope);
}

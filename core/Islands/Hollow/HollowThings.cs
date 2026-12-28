// What the people of the hollow have in their rooms, streets and boats: seats, tables, beds, jars, lamps with lids, racks of fish, looms, sledges, slates that catch a drip, ladders and steps; each drawn where the frame stands, and each lamp told to the light.
using System;
using UnityEngine;

public static class HollowThings
{
    public static readonly string[] Dyes = { "linen", "undyed", "rust", "saffron", "ink", "plum", "undyed", "rust" };

    public static string Dye(HollowShapes s) => s.Pick(Dyes);

    public static void Jar(HollowShapes s, float x, float y, float z, float high, string look = null)
    {
        look ??= s.Pick("clay", "clay", "pale clay", "glaze");
        float h = high, w = high * s.Any(0.3f, 0.42f);
        s.Turned(look, new Vector3(x, y, z), 11, (w * 0.55f, 0f), (w * 0.85f, h * 0.15f), (w, h * 0.45f), (w * 0.86f, h * 0.7f), (w * 0.5f, h * 0.87f), (w * 0.46f, h * 0.94f), (w * 0.6f, h), (w * 0.48f, h * 0.99f), (w * 0.4f, h * 0.85f), (0.001f, h * 0.8f));
    }

    public static void Bowl(HollowShapes s, float x, float y, float z, float r, string look = null, string holds = null)
    {
        s.Turned(look ?? s.Pick("clay", "pale clay", "glaze"), new Vector3(x, y, z), 10, (r * 0.45f, 0f), (r * 0.8f, r * 0.25f), (r, r * 0.62f), (r * 0.93f, r * 0.62f), (r * 0.7f, r * 0.3f), (0.001f, r * 0.16f));
        if (holds != null) s.Turned(holds, new Vector3(x, y, z), 9, (r * 0.86f, r * 0.42f), (r * 0.6f, r * 0.66f), (r * 0.25f, r * 0.8f), (0.001f, r * 0.82f));
    }

    public static void Basket(HollowShapes s, float x, float y, float z, float r, string holds = null)
    {
        s.Turned("straw", new Vector3(x, y, z), 11, (r * 0.75f, 0f), (r * 0.92f, r * 0.5f), (r, r * 1.05f), (r * 1.06f, r * 1.1f), (r * 0.93f, r * 1.1f), (r * 0.86f, r * 0.5f), (0.001f, r * 0.4f));
        if (holds == null) return;
        for (int i = 0; i < 9; i++)
        {
            float a = i * 2.4f, d = r * 0.62f * Mathf.Sqrt(i / 9f), b = r * s.Any(0.24f, 0.34f);
            s.Turned(holds, new Vector3(x + Mathf.Cos(a) * d, y + r * 0.8f, z + Mathf.Sin(a) * d), 6, (b * 0.4f, 0f), (b, b * 0.7f), (b * 0.7f, b * 1.4f), (0.001f, b * 1.6f));
        }
    }

    public static void Lamp(HollowShapes s, float x, float y, float z, float strength, float size = 0.11f, bool inside = false, bool lid = true)
    {
        s.Turned("brass", new Vector3(x, y - size * 1.25f, z), 9, (size * 0.35f, 0f), (size * 0.95f, size * 0.22f), (size * 0.98f, size * 0.4f), (0.001f, size * 0.36f));
        s.Turned("shade", new Vector3(x, y, z), 10, (size * 0.82f, -size * 0.9f), (size * 1.02f, -size * 0.2f), (size * 0.9f, size * 0.6f), (size * 0.62f, size * 0.95f));
        if (lid) s.Turned("brass", new Vector3(x, y + size * 1.15f, z), 9, (size * 1.05f, 0f), (size * 0.72f, size * 0.42f), (size * 0.18f, size * 0.62f), (size * 0.14f, size * 0.8f), (0.001f, size * 0.95f));
        s.Light(x, y, z, strength, size, inside);
    }

    public static void Hanging(HollowShapes s, float x, float y, float z, float from, float strength, float size = 0.13f, bool inside = false)
    {
        s.Pole("rope", new Vector3(x, y + size * 2f, z), new Vector3(x, from, z), 0.009f, 0.009f, 4);
        Lamp(s, x, y, z, strength, size, inside);
    }

    public static void Post(HollowShapes s, float x, float y, float z, float strength = 2.6f, float high = 2.5f)
    {
        s.Pole("pole", new Vector3(x, y - 0.5f, z), new Vector3(x, y + high, z), 0.065f, 0.05f, 6);
        s.Beam("pole", new Vector3(x - 0.08f, y + high - 0.1f, z), new Vector3(x + 0.52f, y + high + 0.02f, z), 0.06f, 0.07f);
        s.Beam("pole", new Vector3(x, y + high - 0.5f, z), new Vector3(x + 0.32f, y + high - 0.06f, z), 0.04f, 0.05f);
        Hanging(s, x + 0.45f, y + high - 0.36f, z, y + high, strength, 0.15f);
        for (int i = 0; i < 3; i++) s.Stone("block", new Vector3(x + s.Any(-0.17f, 0.17f), y + 0.03f, z + s.Any(-0.17f, 0.17f)), new Vector3(0.14f, 0.1f, 0.13f), s.Any(0f, 90f), 6f, 0.2f, 2);
    }

    public static void Floor(HollowShapes s, float x, float y, float z, float strength = 1f) => Lamp(s, x, y + 0.2f, z, strength, 0.13f);

    public static void Stool(HollowShapes s, float x, float y, float z, float high = 0.42f)
    {
        s.Turned("plank", new Vector3(x, y, z), 9, (0.001f, high - 0.05f), (0.17f, high - 0.05f), (0.18f, high - 0.01f), (0.165f, high), (0.001f, high));
        for (int i = 0; i < 3; i++)
        {
            float a = i * 2.094f + 0.4f;
            s.Pole("pole", new Vector3(x + Mathf.Cos(a) * 0.18f, y, z + Mathf.Sin(a) * 0.18f), new Vector3(x + Mathf.Cos(a) * 0.1f, y + high - 0.04f, z + Mathf.Sin(a) * 0.1f), 0.022f, 0.026f, 5);
        }
    }

    public static void Table(HollowShapes s, float x, float y, float z, float wide, float deep, float high = 0.72f, string look = "plank")
    {
        int boards = Mathf.Max(2, Mathf.RoundToInt(deep / 0.24f));
        for (int i = 0; i < boards; i++)
        {
            float a = z - deep * 0.5f + deep * i / boards;
            s.Box(look, x - wide * 0.5f - s.Any(0f, 0.03f), y + high - 0.045f, a + 0.004f, x + wide * 0.5f + s.Any(0f, 0.03f), y + high, a + deep / boards - 0.004f);
        }
        foreach (float a in new[] { -1f, 1f })
            foreach (float b in new[] { -1f, 1f })
                s.Beam("pole", new Vector3(x + a * (wide * 0.5f - 0.09f), y, z + b * (deep * 0.5f - 0.08f)), new Vector3(x + a * (wide * 0.5f - 0.12f), y + high - 0.04f, z + b * (deep * 0.5f - 0.1f)), 0.06f, 0.06f);
    }

    public static void Bench(HollowShapes s, float x, float y, float z, float long_, float turn = 0f, string look = "plank", bool stone = false)
    {
        s.In(s.f.In(x, y, z, turn), () =>
        {
            s.Box(stone ? "slate" : look, -long_ * 0.5f, 0.38f, -0.17f, long_ * 0.5f, 0.44f, 0.17f);
            foreach (float a in new[] { -0.5f, 0.5f })
                if (stone) s.Stone("block", new Vector3(a * (long_ - 0.5f), 0.17f, 0f), new Vector3(0.17f, 0.22f, 0.16f), 5f, 0f, 0.12f, 3);
                else s.Box(look, a * (long_ - 0.36f) - 0.035f, 0f, -0.14f, a * (long_ - 0.36f) + 0.035f, 0.38f, 0.14f);
        });
    }

    public static void Bed(HollowShapes s, float x, float y, float z, float turn, bool wide = false)
    {
        s.In(s.f.In(x, y, z, turn), () =>
        {
            float w = wide ? 0.72f : 0.48f;
            s.Box("dark plank", -w, 0.1f, -1f, w, 0.32f, 1f);
            foreach (float a in new[] { -w, w - 0.07f })
                foreach (float b in new[] { -1f, 0.93f }) s.Box("pole", a, 0f, b, a + 0.07f, b > 0f ? 0.8f : 0.55f, b + 0.07f);
            s.Box("dark plank", -w, 0.45f, 0.95f, w, 0.72f, 0.99f);
            s.Lid("linen", new Vector3(-w + 0.02f, 0.44f, -0.96f), new Vector3(w - 0.02f, 0.44f, -0.96f), new Vector3(w - 0.02f, 0.46f, 0.93f), new Vector3(-w + 0.02f, 0.46f, 0.93f), -0.035f);
            string dye = Dye(s);
            float down = s.Any(0.35f, 0.75f);
            s.Sheet(dye, 12, 8, (u, v) =>
            {
                float a = (u - 0.5f) * 2f, over = Mathf.Max(0f, Mathf.Abs(a) - 0.82f) * 1.6f;
                return new Vector3(a * (w + 0.03f) - Mathf.Sign(a) * over * 0.1f, 0.485f - over * 0.85f + 0.018f * Mathf.Sin(u * 14f + v * 5f) + 0.03f * Mathf.Sin(v * 6f), -1.02f + v * (down + 1.02f));
            });
            for (int k = 0; k < (wide ? 2 : 1); k++)
            {
                float px = wide ? (k - 0.5f) * 0.66f : 0f;
                s.Stone("undyed", new Vector3(px, 0.53f, 0.7f), new Vector3(0.27f, 0.075f, 0.17f), s.Any(-9f, 9f), 0f, 0.1f, 4);
            }
        });
    }

    public static void Rug(HollowShapes s, float x, float y, float z, float wide, float deep, float turn = 0f)
    {
        s.In(s.f.In(x, y + 0.012f, z, turn), () =>
        {
            string a = Dye(s), b = Dye(s);
            int bands = 7;
            for (int i = 0; i < bands; i++)
            {
                float p = -deep * 0.5f + deep * i / bands;
                s.Box(i % 3 == 1 ? b : i % 3 == 2 ? "linen" : a, -wide * 0.5f, 0f, p, wide * 0.5f, 0.012f, p + deep / bands, 0f, 0.15f);
            }
        });
    }

    public static void Shelf(HollowShapes s, float x, float y, float z, float wide, float turn, int rows = 2, string holds = null)
    {
        s.In(s.f.In(x, y, z, turn), () =>
        {
            for (int r = 0; r < rows; r++)
            {
                float up = 0.42f * r;
                s.Box("plank", -wide * 0.5f, up, 0f, wide * 0.5f, up + 0.035f, 0.24f);
                foreach (float a in new[] { -wide * 0.42f, wide * 0.42f }) s.Beam("pole", new Vector3(a, up - 0.17f, 0.02f), new Vector3(a, up, 0.2f), 0.03f, 0.03f);
                for (float p = -wide * 0.5f + 0.1f; p < wide * 0.5f - 0.08f; p += s.Any(0.15f, 0.27f))
                {
                    float kind = s.Any();
                    if (holds == "bread") s.Turned("bread", new Vector3(p, up + 0.035f, 0.12f), 8, (0.07f, 0f), (0.11f, 0.05f), (0.07f, 0.11f), (0.001f, 0.12f));
                    else if (holds == "lamps") Unlit(s, p, up + 0.035f, 0.12f);
                    else if (kind < 0.55f) Jar(s, p, up + 0.035f, 0.12f, s.Any(0.12f, 0.27f));
                    else if (kind < 0.8f) Bowl(s, p, up + 0.035f, 0.12f, s.Any(0.06f, 0.1f));
                    else if (kind < 0.92f) Folded(s, p, up + 0.035f, 0.12f, 0.16f, 0.18f, 3);
                }
            }
        });
    }

    public static void Unlit(HollowShapes s, float x, float y, float z)
    {
        float a = 0.08f;
        s.Turned("brass", new Vector3(x, y, z), 8, (a * 0.4f, 0f), (a, a * 0.3f), (a * 0.9f, a * 0.5f));
        s.Turned("linen", new Vector3(x, y, z), 8, (a * 0.85f, a * 0.5f), (a, a * 1.2f), (a * 0.7f, a * 2.2f), (0.001f, a * 2.3f));
    }

    public static void Folded(HollowShapes s, float x, float y, float z, float wide, float deep, int many)
    {
        for (int i = 0; i < many; i++)
        {
            float a = s.Any(-0.012f, 0.012f);
            s.Box(Dye(s), x - wide * 0.5f + a, y + i * 0.05f, z - deep * 0.5f, x + wide * 0.5f + a, y + i * 0.05f + 0.046f, z + deep * 0.5f, 0f, 0.3f);
        }
    }

    public static void Chest(HollowShapes s, float x, float y, float z, float turn, float wide = 0.9f)
    {
        s.In(s.f.In(x, y, z, turn), () =>
        {
            string look = s.Pick("dark plank", "blue plank", "red plank");
            s.Box(look, -wide * 0.5f, 0.04f, -0.24f, wide * 0.5f, 0.4f, 0.24f);
            s.Box(look, -wide * 0.52f, 0.41f, -0.26f, wide * 0.52f, 0.48f, 0.26f);
            foreach (float a in new[] { -0.33f, 0.33f }) s.Box("iron", a * wide - 0.02f, 0.03f, -0.268f, a * wide + 0.02f, 0.49f, -0.25f);
        });
    }

    public static void Barrel(HollowShapes s, float x, float y, float z, float r = 0.29f, float high = 0.8f, string holds = null)
    {
        s.Turned("plank", new Vector3(x, y, z), 12, (r * 0.82f, 0f), (r * 0.97f, high * 0.28f), (r, high * 0.5f), (r * 0.96f, high * 0.74f), (r * 0.84f, high), (r * 0.76f, high), (r * 0.76f, high * 0.93f), (0.001f, high * 0.93f));
        foreach (float a in new[] { 0.14f, 0.36f, 0.66f, 0.88f }) s.Turned("iron", new Vector3(x, y, z), 12, (r * (0.89f + 0.1f * Mathf.Sin(a * 3.14f)), high * a), (r * (0.92f + 0.1f * Mathf.Sin(a * 3.14f)), high * a + 0.005f), (r * (0.92f + 0.1f * Mathf.Sin(a * 3.14f)), high * a + 0.045f), (r * (0.89f + 0.1f * Mathf.Sin(a * 3.14f)), high * a + 0.05f));
        if (holds != null)
            for (int i = 0; i < 8; i++)
            {
                float a = i * 2.4f, d = r * 0.6f * Mathf.Sqrt(i / 8f), b = r * 0.3f;
                s.Turned(holds, new Vector3(x + Mathf.Cos(a) * d, y + high * 0.9f, z + Mathf.Sin(a) * d), 6, (b * 0.5f, 0f), (b, b * 0.6f), (b * 0.6f, b * 1.3f), (0.001f, b * 1.5f));
            }
    }

    public static void Crate(HollowShapes s, float x, float y, float z, float turn, float size = 0.55f, string holds = null)
    {
        s.In(s.f.In(x, y, z, turn), () =>
        {
            float h = size * 0.5f;
            for (int r = 0; r < 3; r++)
            {
                float a = r * size * 0.24f + 0.02f, b = a + size * 0.2f;
                s.Box("grey plank", -h, a, -h * 0.8f, h, b, -h * 0.8f + 0.02f);
                s.Box("grey plank", -h, a, h * 0.8f - 0.02f, h, b, h * 0.8f);
                s.Box("grey plank", -h, a, -h * 0.8f, -h + 0.02f, b, h * 0.8f);
                s.Box("grey plank", h - 0.02f, a, -h * 0.8f, h, b, h * 0.8f);
            }
            s.Box("dark plank", -h, 0.01f, -h * 0.8f, h, 0.04f, h * 0.8f);
            if (holds == null) return;
            for (int i = 0; i < 12; i++) s.Turned(holds, new Vector3(s.Any(-h, h) * 0.8f, size * s.Any(0.4f, 0.58f), s.Any(-h, h) * 0.62f), 6, (0.03f, 0f), (0.08f, 0.04f), (0.06f, 0.1f), (0.001f, 0.12f));
        });
    }

    public static void Sack(HollowShapes s, float x, float y, float z, float high = 0.6f) => s.Stone(s.Pick("undyed", "linen"), new Vector3(x, y + high * 0.46f, z), new Vector3(high * 0.36f, high * 0.5f, high * 0.32f), s.Any(0f, 180f), s.Any(-8f, 8f), 0.14f, 4);

    public static void Line(HollowShapes s, Vector3 a, Vector3 b, float sag, Action<Vector3, float> hang = null, int many = 0, string look = "rope", float r = 0.011f)
    {
        Vector3 At(float t) => Vector3.Lerp(a, b, t) + Vector3.down * (sag * 4f * t * (1f - t));
        int n = Mathf.Clamp((int)((b - a).magnitude / 0.8f), 4, 26);
        for (int i = 0; i < n; i++) s.Pole(look, At((float)i / n), At((i + 1f) / n), r, r, 4);
        for (int i = 0; i < many; i++)
        {
            float t = (i + 0.5f) / many;
            hang?.Invoke(At(t), t);
        }
    }

    public static void Washing(HollowShapes s, Vector3 a, Vector3 b, float sag = 0.15f, float share = 0.9f)
    {
        Line(s, a, b, sag);
        var d = b - a;
        float whole = d.magnitude;
        for (float at = 0.25f; at < whole - 0.5f;)
        {
            float w = s.Any(0.45f, 1.5f);
            if (at + w > whole - 0.15f) break;
            float t = at / whole, u = (at + w) / whole;
            if (s.Chance(share))
            {
                Vector3 p = Vector3.Lerp(a, b, t) + Vector3.down * (sag * 4f * t * (1f - t)), q = Vector3.Lerp(a, b, u) + Vector3.down * (sag * 4f * u * (1f - u));
                s.Hung(s.Pick("linen", "linen", "undyed", "rust", "saffron", "ink"), p, q, s.Any(0.55f, 1.35f), 0.022f, 0.015f);
            }
            at += w + s.Any(0.06f, 0.3f);
        }
    }

    public static void Drip(HollowShapes s, float x, float y, float z, float turn, float high = 2.2f)
    {
        s.In(s.f.In(x, y, z, turn), () =>
        {
            s.Pole("pole", new Vector3(-0.45f, 0f, 0f), new Vector3(-0.45f, high + 0.18f, 0f), 0.035f, 0.03f, 5);
            s.Pole("pole", new Vector3(0.45f, 0f, 0f), new Vector3(0.45f, high - 0.12f, 0f), 0.035f, 0.03f, 5);
            s.Block("slate", s.f.P(0f, high + 0.06f, 0f), (s.f.x - s.f.y * 0.32f) * 0.62f, (s.f.y + s.f.x * 0.32f) * 0.018f, s.f.z * 0.36f, s.f.x);
            Jar(s, 0.72f, 0f, 0f, 0.62f, "pale clay");
        });
    }

    public static void Rail(HollowShapes s, Vector3 a, Vector3 b, float high = 0.9f, bool rope = true, float every = 1.7f)
    {
        int n = Mathf.Max(1, Mathf.RoundToInt((b - a).magnitude / every));
        for (int i = 0; i <= n; i++)
        {
            var p = Vector3.Lerp(a, b, (float)i / n);
            s.Pole("pole", p + Vector3.down * 0.1f, p + Vector3.up * high, 0.04f, 0.035f, 5);
            if (i == n) break;
            var q = Vector3.Lerp(a, b, (i + 1f) / n);
            if (rope) s.Guard(p, q, high);
            foreach (float h in new[] { 0.95f, 0.5f })
                if (rope) Line(s, p + Vector3.up * high * h, q + Vector3.up * high * h, 0.06f, null, 0, "rope", 0.014f);
                else s.Beam("pole", p + Vector3.up * high * h, q + Vector3.up * high * h, 0.05f, 0.05f);
        }
    }

    public static void Ladder(HollowShapes s, Vector3 foot, Vector3 head, float wide = 0.5f, Vector3 stand = default, Vector3 top = default)
    {
        var d = head - foot;
        var side = new Vector3(-d.z, 0f, d.x);
        side = side.sqrMagnitude < 1e-4f ? Vector3.right : side.normalized;
        side *= wide * 0.5f;
        s.Pole("pole", foot + side, head + side + d.normalized * 0.75f, 0.034f, 0.03f, 6);
        s.Pole("pole", foot - side, head - side + d.normalized * 0.75f, 0.034f, 0.03f, 6);
        int n = Mathf.Max(2, Mathf.RoundToInt(d.magnitude / 0.3f));
        for (int i = 1; i <= n; i++) s.Pole("pole", foot + d * ((i - 0.4f) / n) + side * 1.1f, foot + d * ((i - 0.4f) / n) - side * 1.1f, 0.02f, 0.02f, 5);
        s.ladders.Add((s.f.P(foot), s.f.P(head), s.f.P(stand == default ? foot : stand), s.f.P(top == default ? head : top)));
    }

    public static void Steps(HollowShapes s, Vector3 from, Vector3 to, float wide, string look = "paving", float rise = 0.19f, bool solid = true, float edge = 0f)
    {
        var d = to - from;
        float flat = new Vector2(d.x, d.z).magnitude;
        int n = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(d.y) / rise));
        float turn = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, each = d.y / n, tread = flat / n;
        s.underfoot = true;
        s.In(s.f.In(from.x, from.y, from.z, turn), () =>
        {
            for (int i = 0; i < n; i++)
            {
                float up = each * (i + 1), a = i * tread;
                float w = wide * 0.5f + (edge > 0f ? s.Any(-edge, edge) : 0f);
                if (solid) s.Box(look, -w, up - Mathf.Max(Mathf.Abs(each) + 0.5f, 0.3f), a - 0.015f, w, up, a + tread + 0.3f, 0.75f, 0.35f);
                else s.Box(look, -w, up - 0.045f, a - 0.02f, w, up, a + tread + 0.015f, 0.75f, 0.35f);
            }
            if (solid) return;
            foreach (float x in new[] { -wide * 0.5f + 0.03f, wide * 0.5f - 0.03f }) s.Beam("plank", new Vector3(x, -0.05f, -0.05f), new Vector3(x, d.y - 0.1f, flat), 0.05f, 0.2f);
        });
        s.underfoot = false;
    }

    public static void Rack(HollowShapes s, float x, float y, float z, float turn, float long_, string hangs)
    {
        s.In(s.f.In(x, y, z, turn), () =>
        {
            foreach (float a in new[] { -long_ * 0.5f, long_ * 0.5f })
            {
                s.Pole("pole", new Vector3(a, -0.1f, -0.42f), new Vector3(a, 1.95f, 0.05f), 0.035f, 0.03f, 5);
                s.Pole("pole", new Vector3(a, -0.1f, 0.42f), new Vector3(a, 1.95f, -0.05f), 0.035f, 0.03f, 5);
            }
            foreach (float up in new[] { 1.85f, 1.25f })
            {
                float w = up > 1.5f ? 0f : 0.16f;
                foreach (float b in w > 0f ? new[] { -w, w } : new[] { 0f })
                {
                    s.Pole("pole", new Vector3(-long_ * 0.55f, up, b), new Vector3(long_ * 0.55f, up, b), 0.022f, 0.022f, 5);
                    for (float p = -long_ * 0.5f + 0.12f; p < long_ * 0.5f - 0.05f; p += s.Any(0.1f, 0.19f))
                        if (hangs == "fish") Fish(s, p, up - 0.03f, b);
                        else if (hangs == "mushroom")
                            for (int k = 0; k < 4; k++) s.Turned(s.Pick("mushroom", "brown cap"), new Vector3(p, up - 0.12f - k * 0.09f, b), 6, (0.045f, 0f), (0.035f, 0.03f), (0.001f, 0.04f));
                }
            }
        });
    }

    public static void Fish(HollowShapes s, float x, float y, float z)
    {
        float l = s.Any(0.24f, 0.4f), w = l * 0.13f;
        s.Turned("fish", new Vector3(x, y - l, z), 6, (0.001f, 0f), (w * 0.7f, l * 0.15f), (w, l * 0.45f), (w * 0.5f, l * 0.8f), (w * 0.18f, l * 0.9f), (w * 0.9f, l), (0.001f, l * 0.97f));
    }

    public static void Net(HollowShapes s, Vector3 a, Vector3 b, float drop)
    {
        for (int i = 0; i <= 9; i++)
        {
            var p = Vector3.Lerp(a, b, i / 9f);
            s.Pole("rope", p + Vector3.down * (0.25f * 4f * (i / 9f) * (1f - i / 9f) * 0.4f), p + Vector3.down * drop * (0.86f + 0.14f * Mathf.Sin(i * 2f)), 0.007f, 0.007f, 3);
        }
        for (int j = 0; j <= 7; j++) Line(s, a + Vector3.down * drop * j / 7f, b + Vector3.down * drop * j / 7f, 0.1f, null, 0, "rope", 0.006f);
    }

    public static void Loom(HollowShapes s, float x, float y, float z, float turn, string dye)
    {
        s.In(s.f.In(x, y, z, turn), () =>
        {
            foreach (float a in new[] { -0.75f, 0.75f })
            {
                s.Box("plank", a - 0.05f, 0f, -0.55f, a + 0.05f, 1.75f, -0.45f);
                s.Box("plank", a - 0.05f, 0f, 0.55f, a + 0.05f, 1.2f, 0.65f);
                s.Box("plank", a - 0.04f, 0.6f, -0.5f, a + 0.04f, 0.7f, 0.6f);
            }
            s.Pole("pole", new Vector3(-0.8f, 0.85f, 0.6f), new Vector3(0.8f, 0.85f, 0.6f), 0.06f, 0.06f, 8);
            s.Pole("pole", new Vector3(-0.8f, 0.8f, -0.5f), new Vector3(0.8f, 0.8f, -0.5f), 0.08f, 0.08f, 8);
            s.Box("plank", -0.8f, 1.6f, -0.55f, 0.8f, 1.7f, -0.47f);
            s.Sheet(dye, 4, 6, (u, v) => new Vector3((u - 0.5f) * 1.3f, 0.92f, 0.6f - v * 0.6f));
            s.Sheet("linen", 4, 4, (u, v) => new Vector3((u - 0.5f) * 1.3f, 0.92f - v * 0.05f, 0f - v * 0.5f));
            s.Hung(dye, new Vector3(-0.65f, 0.86f, 0.67f), new Vector3(0.65f, 0.86f, 0.67f), 0.62f, 0.004f, 0f);
            foreach (float a in new[] { 0.05f, -0.1f }) s.Box("pole", -0.7f, 0.75f, a, 0.7f, 1.1f, a + 0.02f);
            Stool(s, 0f, 0f, 1.05f);
        });
    }

    public static void Boat(HollowShapes s, float x, float y, float z, float turn, float long_ = 4.6f, string dye = null, bool lamp = false, bool keel = true)
    {
        s.In(s.f.In(x, y, z, turn), () =>
        {
            float half = long_ * 0.5f, beam = long_ * 0.15f;
            Vector3 At(float u, float v)
            {
                float a = 2f * u - 1f, w = Mathf.Pow(Mathf.Max(0f, 1f - a * a), 0.62f) * beam, rise = 0.17f * a * a * a * a + 0.07f * a * a;
                float q = 2f * v - 1f, up = Mathf.Pow(Mathf.Abs(q), 2.3f);
                return new Vector3(Mathf.Sign(q) * w * Mathf.Pow(Mathf.Abs(q), 0.7f), -0.16f + up * 0.5f + rise * (0.35f + 0.65f * up), a * (half + 0.12f * up));
            }
            s.Sheet("dark plank", 22, 10, At);
            s.Sheet("grey plank", 22, 10, (u, v) => At(u, 0.04f + v * 0.92f) * 0.985f + new Vector3(0f, 0.035f, 0f));
            foreach (float side in new[] { 0f, 1f })
                for (int i = 0; i < 14; i++) s.Beam("plank", At(i / 14f, side) + Vector3.up * 0.01f, At((i + 1) / 14f, side) + Vector3.up * 0.01f, 0.05f, 0.05f);
            foreach (float a in new[] { -0.24f, 0.06f, 0.33f })
            {
                float w = Mathf.Pow(1f - 4f * a * a, 0.62f) * beam * 0.93f;
                s.Box("plank", -w, 0.16f, a * long_ - 0.11f, w, 0.2f, a * long_ + 0.11f);
            }
            s.Pole("pole", new Vector3(-0.35f, 0.24f, -half * 0.55f), new Vector3(-0.22f, 0.27f, half * 0.7f), 0.024f, 0.024f, 5);
            s.Box("plank", -0.3f, 0.22f, half * 0.62f, -0.15f, 0.25f, half * 0.95f);
            if (dye != null) s.Stone(dye, new Vector3(0.1f, 0.08f, -half * 0.5f), new Vector3(0.24f, 0.13f, 0.32f), 20f, 0f, 0.3f, 4);
            if (!lamp) return;
            s.Pole("pole", new Vector3(0f, 0.1f, half * 0.9f), new Vector3(0f, 1.25f, half * 1.02f), 0.025f, 0.02f, 5);
            Hanging(s, 0f, 0.98f, half * 1.13f, 1.25f, 1.6f, 0.13f);
        });
    }

    public static void Moored(HollowShapes s, Vector3 post, Vector3 boat, float y)
    {
        s.Pole("pole", new Vector3(post.x, y - 1.2f, post.z), new Vector3(post.x, y + 0.6f, post.z), 0.09f, 0.08f, 7);
        Line(s, new Vector3(post.x, y + 0.45f, post.z), boat, 0.3f);
    }

    public static void Oven(HollowShapes s, float x, float y, float z, float turn, float size = 1f, bool big = false)
    {
        s.In(s.f.In(x, y, z, turn), () =>
        {
            s.Box("rubble", -0.75f * size, 0f, -0.55f * size, 0.75f * size, 0.72f * size, 0.6f * size);
            s.Turned("sooted", new Vector3(0f, 0.72f * size, 0f), 14, (0.72f * size, 0f), (0.7f * size, 0.3f * size), (0.5f * size, 0.62f * size), (0.2f * size, 0.78f * size), (0.17f * size, 1.5f * size), (0.12f * size, 1.5f * size));
            s.Box("char", -0.24f * size, 0.76f * size, -0.74f * size, 0.24f * size, 1.1f * size, -0.5f * size);
            s.Box("ember", -0.19f * size, 0.78f * size, -0.765f * size, 0.19f * size, 0.95f * size, -0.735f * size);
            var l = s.Light(0f, 0.92f * size, -0.95f * size, big ? 3.4f : 1.5f, 0.05f, true);
            (l.r, l.g, l.b) = (1f, 0.38f, 0.1f);
        });
    }

    public static void Hearth(HollowShapes s, float x, float y, float z, float strength = 1.3f, bool pot = true)
    {
        for (int i = 0; i < 8; i++)
        {
            float a = i * 0.785f;
            s.Stone("block", new Vector3(x + Mathf.Cos(a) * 0.38f, y + 0.07f, z + Mathf.Sin(a) * 0.38f), new Vector3(0.12f, 0.1f, 0.14f), a * 57f, 0f, 0.2f, 3);
        }
        for (int i = 0; i < 5; i++) s.Stone("ember", new Vector3(x + s.Any(-0.17f, 0.17f), y + 0.06f, z + s.Any(-0.17f, 0.17f)), new Vector3(0.09f, 0.05f, 0.08f), i * 40f, 0f, 0.3f, 2);
        var l = s.Light(x, y + 0.36f, z, strength, 0.05f, true);
        (l.r, l.g, l.b) = (1f, 0.4f, 0.12f);
        if (!pot) return;
        for (int i = 0; i < 3; i++)
        {
            float a = i * 2.094f + 0.5f;
            s.Pole("iron", new Vector3(x + Mathf.Cos(a) * 0.5f, y, z + Mathf.Sin(a) * 0.5f), new Vector3(x, y + 1.25f, z), 0.014f, 0.014f, 4);
        }
        s.Turned("iron", new Vector3(x, y + 0.45f, z), 11, (0.06f, 0f), (0.19f, 0.09f), (0.22f, 0.22f), (0.18f, 0.32f), (0.15f, 0.32f), (0.001f, 0.26f));
        s.Pole("iron", new Vector3(x, y + 0.75f, z), new Vector3(x, y + 1.25f, z), 0.008f, 0.008f, 4);
    }

    public static void Beds(HollowShapes s, float x, float y, float z, float turn, float long_)
    {
        s.In(s.f.In(x, y, z, turn), () =>
        {
            for (int r = 0; r < 3; r++)
            {
                float up = 0.15f + r * 0.62f, in_ = r * 0.12f;
                s.Box("grey plank", -long_ * 0.5f, up, -0.5f + in_, long_ * 0.5f, up + 0.16f, 0.5f - in_);
                s.Box("char", -long_ * 0.5f + 0.04f, up + 0.14f, -0.46f + in_, long_ * 0.5f - 0.04f, up + 0.175f, 0.46f - in_);
                for (int k = 0; k < (int)(long_ * 9f); k++)
                {
                    float w = s.Any(0.03f, 0.085f), h = s.Any(0.06f, 0.16f), px = s.Any(-0.48f, 0.48f) * long_, pz = s.Any(-0.42f, 0.42f) * (1f - r * 0.2f);
                    s.Turned(s.Chance(0.6f) ? "mushroom" : "brown cap", new Vector3(px, up + 0.17f, pz), 6, (w * 0.3f, 0f), (w * 0.26f, h * 0.7f), (w, h * 0.72f), (w * 0.72f, h), (0.001f, h * 1.12f));
                }
            }
            foreach (float a in new[] { -long_ * 0.48f, 0f, long_ * 0.48f }) s.Box("pole", a - 0.04f, 0f, -0.05f, a + 0.04f, 1.7f, 0.05f);
        });
    }

    public static void Cress(HollowShapes s, float x, float y, float z, float wide, float deep)
    {
        s.Box("slate", x - wide * 0.5f, y, z - deep * 0.5f, x + wide * 0.5f, y + 0.09f, z + deep * 0.5f);
        int n = Mathf.Min(260, (int)(wide * deep * 150f));
        byte l = HollowLook.Of("cress");
        for (int i = 0; i < n; i++)
        {
            var p = s.f.P(x + s.Any(-0.47f, 0.47f) * wide, y + 0.09f, z + s.Any(-0.45f, 0.45f) * deep);
            float a = s.Any(0f, 6.28f), w = s.Any(0.025f, 0.05f), h = s.Any(0.05f, 0.13f);
            var side = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * w;
            var up = new Vector3(side.z * 0.5f, h, -side.x * 0.5f);
            byte t = (byte)s.Any(70f, 200f);
            int k = s.to.Corner(p - side * 0.4f, Vector3.up, Vector3.up, l, t);
            s.to.Corner(p + up - side, Vector3.up, Vector3.up, l, t);
            s.to.Corner(p + up + side, Vector3.up, Vector3.up, l, t);
            s.to.Corner(p + up * 1.1f + new Vector3(side.z, 0f, -side.x), Vector3.up, Vector3.up, l, t);
            s.to.Tri(k, k + 1, k + 2);
            s.to.Tri(k + 1, k + 3, k + 2);
        }
    }

    public static void Sledge(HollowShapes s, string sells)
    {
        foreach (float a in new[] { -0.45f, 0.45f })
        {
            s.Beam("dark plank", new Vector3(-0.95f, 0.05f, a), new Vector3(0.95f, 0.05f, a), 0.07f, 0.1f);
            s.Beam("dark plank", new Vector3(0.95f, 0.05f, a), new Vector3(1.2f, 0.22f, a), 0.07f, 0.09f);
        }
        for (int i = 0; i < 5; i++) s.Box("plank", -0.9f, 0.62f, -0.5f + i * 0.2f, 0.9f, 0.66f, -0.31f + i * 0.2f);
        foreach (float a in new[] { -0.82f, 0.82f })
            foreach (float b in new[] { -0.44f, 0.44f }) s.Pole("pole", new Vector3(a, 0.08f, b), new Vector3(a, b > 0f ? 2.15f : 1.95f, b), 0.034f, 0.03f, 5);
        s.Lid(sells == "cloth" ? "saffron" : sells == "fish" ? "ink" : sells == "mushroom" ? "rust" : "undyed", new Vector3(-1f, 1.96f, -0.62f), new Vector3(1f, 1.96f, -0.62f), new Vector3(1f, 2.16f, 0.6f), new Vector3(-1f, 2.16f, 0.6f), 0.1f);
        s.Box("plank", -0.88f, 0.28f, -0.44f, 0.88f, 0.31f, 0.44f);
        for (int i = 0; i < 4; i++)
        {
            float x = -0.68f + i * 0.45f;
            switch (sells)
            {
                case "cloth":
                    Folded(s, x, 0.66f, 0.08f, 0.36f, 0.5f, 3 + i % 3);
                    break;
                case "fish":
                    for (int k = 0; k < 4; k++) s.Stone("fish", new Vector3(x, 0.69f, -0.3f + k * 0.18f), new Vector3(0.17f, 0.025f, 0.05f), 8f * k, 0f, 0.1f, 3);
                    break;
                case "mushroom":
                    Basket(s, x, 0.66f, 0.05f, 0.18f, i % 2 == 0 ? "mushroom" : "brown cap");
                    break;
                case "bread":
                    for (int k = 0; k < 5; k++) s.Turned("bread", new Vector3(x + s.Any(-0.1f, 0.1f), 0.66f + (k > 2 ? 0.08f : 0f), -0.25f + (k % 3) * 0.24f), 8, (0.08f, 0f), (0.12f, 0.04f), (0.08f, 0.1f), (0.001f, 0.12f));
                    break;
                case "cress":
                    Cress(s, x, 0.66f, 0f, 0.38f, 0.7f);
                    break;
                case "crystal":
                    for (int k = 0; k < 4; k++) s.Drip("crystal", new Vector3(x + s.Any(-0.12f, 0.12f), 0.64f, s.Any(-0.3f, 0.3f)), 0.05f, s.Any(0.12f, 0.3f), false, 5);
                    break;
                default:
                    Jar(s, x, 0.66f, 0.1f, s.Any(0.25f, 0.4f));
                    Bowl(s, x + 0.1f, 0.66f, -0.28f, 0.1f);
                    break;
            }
        }
        for (int i = 0; i < 3; i++) Basket(s, -0.6f + i * 0.6f, 0.31f, 0f, 0.17f, i == 1 ? "mushroom" : null);
    }
}

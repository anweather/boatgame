using System;
using UnityEngine;

// What lies on the tables and hangs on the walls of the castle town's rooms (#1824): dishes, loaves, jugs and pots, hams and herbs, tools, arms, a globe, dogs by a fire. Small things bar nobody.
public sealed partial class CastleFit
{
    static Vector2 R(float r) => new(r, r);

    public void Turned(float x, float y, float z, CastleStuff stuff, Color32 tint, int sides, params (float r, float h)[] line) => Soft(() =>
    {
        Use(stuff, tint);
        for (int k = 0; k + 1 < line.Length; k++) m.Drum(x, z, Mathf.Max(0.001f, line[k].r), Mathf.Max(0.001f, line[k + 1].r), y + line[k].h, y + line[k + 1].h, sides, 0f, k + 2 == line.Length && line[k + 1].r > 0.005f);
    });

    public void Plate(float x, float y, float z, Color32? tint = null, float r = 0.12f) => Turned(x, y, z, CastleStuff.Hide, tint ?? Pewter, 10, (r * 0.55f, 0f), (r, 0.018f), (r * 0.8f, 0.012f));

    public void Cup(float x, float y, float z, Color32? tint = null) => Turned(x, y, z, CastleStuff.Hide, tint ?? Pewter, 7, (0.035f, 0f), (0.02f, 0.02f), (0.022f, 0.05f), (0.042f, 0.09f), (0.044f, 0.13f));

    public void Jug(float x, float y, float z, Color32 tint, float size = 1f) => Turned(x, y, z, CastleStuff.Hide, tint, 9, (0.06f * size, 0f), (0.1f * size, 0.09f * size), (0.085f * size, 0.17f * size), (0.045f * size, 0.23f * size), (0.055f * size, 0.28f * size));

    public void Bowl(float x, float y, float z, Color32 tint, float r = 0.14f) => Turned(x, y, z, CastleStuff.Hide, tint, 10, (r * 0.45f, 0f), (r * 0.85f, r * 0.35f), (r, r * 0.7f), (r * 0.86f, r * 0.62f));

    public void Loaf(float x, float y, float z, float r = 0.12f) => Turned(x, y, z, CastleStuff.Straw, new Color32(186, 126, 66, 255), 9, (r * 0.9f, 0f), (r, r * 0.35f), (r * 0.7f, r * 0.75f), (r * 0.25f, r * 0.92f));

    public void Apples(float x, float y, float z, Color32 tint, float r = 0.13f)
    {
        Bowl(x, y, z, Clay, r * 1.15f);
        Soft(() =>
        {
            Use(CastleStuff.Leaf, tint);
            for (int k = 0; k < 7; k++)
            {
                Vector2 a = CastleMason.Round(k == 6 ? 0f : r * 0.6f, k * 60f);
                Vector3 at = P(x + a.x, y + r * (k == 6 ? 1.15f : 0.8f), z + a.y);
                m.Loft(new[] { at - Up * 0.04f, at, at + Up * 0.035f }, new[] { R(0.02f), R(0.042f), R(0.015f) }, 6, false);
            }
        });
    }

    public void Roast(float x, float y, float z, float turn = 0f) => In(x, y, z, turn, () => Soft(() =>
    {
        Use(CastleStuff.Hide, Pewter);
        m.Box(-0.3f, 0.3f, 0f, 0.025f, -0.17f, 0.17f, Footed);
        Use(CastleStuff.Hide, new Color32(150, 82, 40, 255));
        m.Loft(new[] { P(-0.2f, 0.1f, 0f), P(-0.08f, 0.13f, 0f), P(0.1f, 0.12f, 0f), P(0.22f, 0.09f, 0f) }, new[] { R(0.05f), R(0.11f), R(0.09f), R(0.03f) }, 9);
        foreach (float s in new[] { -1f, 1f }) m.Loft(new[] { P(0.05f, 0.1f, s * 0.09f), P(0.2f, 0.16f, s * 0.07f) }, new[] { R(0.045f), R(0.016f) }, 6);
    }));

    public void Laid(float x, float y, float z, float wide, int seed)
    {
        int many = Mathf.RoundToInt(wide / 0.62f);
        for (int k = 0; k < many; k++)
        {
            float u = x - wide * 0.5f + (k + 0.5f) * wide / many;
            foreach (float s in new[] { -1f, 1f })
            {
                Plate(u, y, z + s * 0.27f, Dice(k, seed) < 0.6f ? Pewter : new Color32(168, 130, 84, 255));
                Cup(u + 0.17f, y, z + s * 0.22f);
            }
            int what = (int)(Dice(k, seed + 3) * 6f);
            if (what == 0) Loaf(u, y, z);
            else if (what == 1) Jug(u, y, z, Clay);
            else if (what == 2) Apples(u, y, z, new Color32(168, 52, 40, 255));
            else if (what == 3) Roast(u, y, z);
            else if (what == 4) Bowl(u, y, z, new Color32(128, 92, 56, 255));
            else Candle(u, y, z, 0.24f);
        }
    }

    public void HungFrom(float x, float top, float z, int what, float size = 1f) => Soft(() =>
    {
        Use(CastleStuff.Straw, new Color32(150, 128, 92, 255));
        m.Beam(P(x, top, z), P(x, top - 0.25f * size, z), 0.012f, 0.012f, CastleMason.Side.Ends);
        Vector3 at = P(x, top - 0.25f * size, z);
        if (what % 5 == 0)
        {
            Use(CastleStuff.Hide, new Color32(116, 70, 54, 255));
            m.Loft(new[] { at, at - Up * 0.08f * size, at - Up * 0.2f * size, at - Up * 0.33f * size, at - Up * 0.43f * size, at - Up * 0.48f * size }, new[] { R(0.022f * size), R(0.035f * size), R(0.08f * size), R(0.115f * size), R(0.095f * size), R(0.04f * size) }, 9);
        }
        else if (what % 5 == 1)
        {
            for (int k = 0; k < 16; k++)
            {
                Use(CastleStuff.Leaf, Shade(new Color32(112, 116, 80, 255), 0.6f + 0.6f * Dice(k, what)));
                float r = 0.13f * size * (0.3f + 0.7f * Dice(k, 5)), low = (0.3f + 0.2f * Dice(k, 6)) * size;
                Vector2 a = CastleMason.Round(r, k * 67f), side = CastleMason.Round(0.03f, k * 67f + 90f);
                Vector3 tip = at + P(a.x, -low, a.y);
                m.Beam(at, tip, 0.01f, 0.01f, CastleMason.Side.Ends);
                m.Beam(Vector3.Lerp(at, tip, 0.55f), Vector3.Lerp(at, tip, 0.75f) + P(side.x, 0f, side.y), 0.045f, 0.012f);
                m.Beam(Vector3.Lerp(at, tip, 0.75f), tip - P(side.x, 0.02f, side.y), 0.05f, 0.012f);
            }
        }
        else if (what % 5 == 2)
        {
            Use(CastleStuff.Leaf, new Color32(206, 168, 104, 255));
            for (int k = 0; k < 7; k++) m.Loft(new[] { at - Up * (0.06f * k) + P(0.035f * (k % 2 * 2 - 1), 0f, 0f), at - Up * (0.06f * k + 0.075f) + P(0.035f * (k % 2 * 2 - 1), 0f, 0f) }, new[] { R(0.042f), R(0.018f) }, 6);
        }
        else if (what % 5 == 3)
        {
            Use(CastleStuff.Hide, new Color32(166, 92, 62, 255));
            for (int k = 0; k < 5; k++) m.Loft(new[] { at - Up * (0.1f * k), at - Up * (0.1f * k + 0.045f), at - Up * (0.1f * k + 0.095f) }, new[] { R(0.014f), R(0.034f), R(0.014f) }, 6, false);
        }
        else
        {
            Use(CastleStuff.Gilt, Copper);
            m.Drum(x, z, 0.1f * size, 0.17f * size, at.y - 0.2f * size, at.y, 10, 0f, false, true);
        }
    });

    void Disc(float u, float y, float r, CastleStuff stuff, Color32 tint, Action more) => Soft(() => In(u, y, 0.05f, 0f, () =>
    {
        Use(stuff, tint);
        for (int k = 0; k < 12; k++)
        {
            Vector2 a = CastleMason.Round(r, k * 30f), b = CastleMason.Round(r, k * 30f + 30f);
            Toward(Inward, P(0f, 0f, 0.02f), P(a.x, a.y, 0.045f), P(b.x, b.y, 0.045f));
            m.Quad(P(a.x, a.y, 0.045f), P(a.x, a.y, 0f), P(b.x, b.y, 0f), P(b.x, b.y, 0.045f));
        }
        more?.Invoke();
    }));

    public void Pan(float u, float y, float r) => Disc(u, y, r, CastleStuff.Gilt, Copper, () =>
    {
        Use(CastleStuff.Iron, Black);
        m.Box(-0.018f, 0.018f, r, r + 0.34f, 0f, 0.02f);
    });

    public void Dish(float u, float y, float r, Color32 tint) => Disc(u, y, r, CastleStuff.Gilt, tint, null);

    public void Tool(float u, float y, int what) => Soft(() =>
    {
        const float z = 0.05f;
        Use(CastleStuff.Timber, PaleOak);
        if (what % 5 == 0)
        {
            m.Beam(P(u, y - 0.4f, z), P(u, y, z), 0.032f, 0.032f);
            Use(CastleStuff.Iron, Steel);
            m.Box(u - 0.1f, u + 0.1f, y - 0.05f, y + 0.04f, z - 0.035f, z + 0.035f);
        }
        else if (what % 5 == 1)
        {
            Use(CastleStuff.Iron, new Color32(92, 88, 86, 255));
            foreach (float s in new[] { -1f, 1f })
            {
                m.Beam(P(u + s * 0.05f, y - 0.55f, z), P(u - s * 0.02f, y - 0.12f, z), 0.018f, 0.018f);
                m.Beam(P(u - s * 0.02f, y - 0.12f, z), P(u + s * 0.05f, y + 0.02f, z), 0.024f, 0.024f);
            }
        }
        else if (what % 5 == 2)
        {
            Use(CastleStuff.Iron, new Color32(120, 116, 112, 255));
            for (int k = 0; k < 8; k++)
            {
                Vector2 a = CastleMason.Round(0.085f, -230f + k * 36f), b = CastleMason.Round(0.085f, -194f + k * 36f);
                m.Beam(P(u + a.x, y - 0.1f + a.y * 1.2f, z), P(u + b.x, y - 0.1f + b.y * 1.2f, z), 0.022f, 0.03f);
            }
        }
        else if (what % 5 == 3)
        {
            m.Beam(P(u, y - 0.7f, z), P(u, y - 0.25f, z), 0.03f, 0.03f);
            Use(CastleStuff.Iron, new Color32(110, 106, 104, 255));
            m.Loft(new[] { P(u, y - 0.27f, z), P(u, y - 0.1f, z), P(u, y + 0.05f, z) }, new[] { new Vector2(0.014f, 0.02f), new Vector2(0.012f, 0.06f), new Vector2(0.003f, 0.01f) }, 6);
        }
        else
        {
            Use(CastleStuff.Iron, new Color32(96, 92, 90, 255));
            m.Beam(P(u, y - 0.8f, z), P(u, y, z), 0.022f, 0.022f);
            m.Beam(P(u, y - 0.8f, z), P(u + 0.09f, y - 0.86f, z), 0.022f, 0.022f);
        }
    });

    public void Sword(Vector3 hilt, Vector3 point) => Soft(() =>
    {
        Vector3 way = (point - hilt).normalized, side = Vector3.Cross(way, Inward).normalized;
        Use(CastleStuff.Iron, Steel);
        m.Beam(hilt + way * 0.16f, point, 0.045f, 0.012f);
        Use(CastleStuff.Gilt, Gold);
        m.Beam(hilt + way * 0.15f - side * 0.1f, hilt + way * 0.15f + side * 0.1f, 0.03f, 0.03f);
        Use(CastleStuff.Hide, new Color32(74, 44, 32, 255));
        m.Beam(hilt, hilt + way * 0.15f, 0.03f, 0.03f);
    });

    public void Shield(float u, float y, float size, Color32 field, Color32 charge, int sign) => Soft(() =>
    {
        var edge = new[] { P(0f, -0.62f, 0f), P(0.28f, -0.3f, 0f), P(0.38f, 0.05f, 0f), P(0.38f, 0.45f, 0f), P(0f, 0.45f, 0f), P(-0.38f, 0.45f, 0f), P(-0.38f, 0.05f, 0f), P(-0.28f, -0.3f, 0f) };
        In(u, y, 0.05f, 0f, () =>
        {
            for (int k = 0; k < edge.Length; k++)
            {
                Vector3 a = edge[k] * size, b = edge[(k + 1) % edge.Length] * size;
                Use(CastleStuff.Hide, sign % 3 == 1 && k is 2 or 3 or 4 ? charge : field);
                Toward(Inward, a + P(0f, 0f, 0.02f), b + P(0f, 0f, 0.02f), P(0f, 0f, 0.09f));
                Use(CastleStuff.Iron, Steel);
                m.Beam(a + P(0f, 0f, 0.02f), b + P(0f, 0f, 0.02f), 0.025f, 0.04f, CastleMason.Side.Ends);
            }
            Use(CastleStuff.Gilt, charge);
            if (sign % 3 == 0) Toward(Inward, P(0f, -0.3f, 0.1f) * size, P(0.2f, 0.02f, 0.1f) * size, P(0f, 0.34f, 0.1f) * size, P(-0.2f, 0.02f, 0.1f) * size);
            else if (sign % 3 == 2) m.Beam(P(-0.3f, 0.3f, 0.075f) * size, P(0.22f, -0.26f, 0.075f) * size, 0.12f * size, 0.02f);
        });
    });

    public void Antlers(float u, float y) => Soft(() =>
    {
        Wood(Walnut);
        m.Box(u - 0.11f, u + 0.11f, y - 0.2f, y + 0.12f, 0.01f, 0.05f, Hung);
        Use(CastleStuff.Hide, new Color32(214, 198, 166, 255));
        m.Loft(new[] { P(u, y - 0.12f, 0.12f), P(u, y + 0.05f, 0.08f) }, new[] { R(0.04f), R(0.07f) }, 7);
        Use(CastleStuff.Timber, new Color32(168, 142, 104, 255));
        foreach (float s in new[] { -1f, 1f })
        {
            Vector3 a = P(u + s * 0.05f, y + 0.08f, 0.1f), b = P(u + s * 0.27f, y + 0.24f, 0.22f), c = P(u + s * 0.36f, y + 0.58f, 0.2f);
            m.Beam(a, b, 0.035f, 0.035f);
            m.Beam(b, c, 0.03f, 0.03f);
            m.Beam(b, P(u + s * 0.2f, y + 0.46f, 0.32f), 0.022f, 0.022f);
            m.Beam(Vector3.Lerp(b, c, 0.5f), P(u + s * 0.48f, y + 0.5f, 0.32f), 0.022f, 0.022f);
        }
    });

    public void Hound(float x, float z, float turn, Color32 coat, bool sits = false) => In(x, 0f, z, turn, () => Soft(() =>
    {
        coat = Shade(coat, 0.86f);
        Use(CastleStuff.Hide, coat);
        if (sits)
        {
            m.Loft(new[] { P(0f, 0.12f, -0.24f), P(0f, 0.24f, -0.12f), P(0f, 0.46f, 0.08f), P(0f, 0.62f, 0.13f) }, new[] { R(0.1f), R(0.15f), R(0.12f), R(0.07f) }, 9);
            foreach (float s in new[] { -0.07f, 0.07f }) m.Beam(P(s, 0f, 0.17f), P(s, 0.42f, 0.12f), 0.05f, 0.05f);
            foreach (float s in new[] { -0.13f, 0.13f }) m.Loft(new[] { P(s, 0.05f, 0.04f), P(s, 0.13f, -0.14f) }, new[] { R(0.04f), R(0.09f) }, 7);
            Head(P(0f, 0.7f, 0.18f), P(0f, 0.66f, 0.38f));
            return;
        }
        m.Loft(new[] { P(0.02f, 0.1f, -0.46f), P(0.03f, 0.13f, -0.34f), P(0f, 0.12f, -0.12f), P(-0.01f, 0.14f, 0.12f), P(0f, 0.17f, 0.27f), P(0.01f, 0.2f, 0.4f) }, new[] { new Vector2(0.06f, 0.07f), new Vector2(0.13f, 0.11f), new Vector2(0.1f, 0.095f), new Vector2(0.12f, 0.12f), new Vector2(0.085f, 0.09f), new Vector2(0.06f, 0.065f) }, 12);
        m.Loft(new[] { P(0.13f, 0.09f, -0.4f), P(0.17f, 0.1f, -0.28f), P(0.15f, 0.07f, -0.14f) }, new[] { R(0.05f), R(0.09f), R(0.04f) }, 9);
        foreach (float s in new[] { -0.1f, 0.12f }) m.Loft(new[] { P(s, 0.07f, 0.16f), P(s, 0.035f, 0.34f), P(s, 0.03f, 0.56f) }, new[] { R(0.045f), R(0.028f), R(0.03f) }, 7);
        m.Loft(new[] { P(0.17f, 0.05f, -0.2f), P(0.24f, 0.03f, -0.08f), P(0.25f, 0.03f, 0.08f) }, new[] { R(0.035f), R(0.025f), R(0.028f) }, 7);
        m.Loft(new[] { P(0f, 0.1f, -0.42f), P(-0.2f, 0.04f, -0.6f), P(-0.36f, 0.03f, -0.5f) }, new[] { R(0.03f), R(0.022f), R(0.008f) }, 5);
        Head(P(0.02f, 0.2f, 0.45f), P(0.05f, 0.09f, 0.64f));
    }));

    void Head(Vector3 at, Vector3 nose)
    {
        m.Loft(new[] { at - (nose - at) * 0.35f, at, Vector3.Lerp(at, nose, 0.55f), nose }, new[] { R(0.05f), R(0.07f), R(0.042f), R(0.028f) }, 10);
        Use(CastleStuff.Hide, new Color32(34, 28, 26, 255));
        m.Cube(nose.x, nose.y - 0.005f, nose.z, 0.03f, 0.028f, 0.03f);
        foreach (float s in new[] { -1f, 1f }) m.Loft(new[] { at + P(s * 0.06f, 0.05f, -0.01f), at + P(s * 0.1f, -0.03f, 0f), at + P(s * 0.1f, -0.1f, 0.02f) }, new[] { R(0.015f), R(0.03f), R(0.012f) }, 5);
    }

    public void Globe(float x, float z, float r = 0.36f)
    {
        Wood(Walnut);
        for (int k = 0; k < 3; k++)
        {
            Vector2 a = CastleMason.Round(0.34f, k * 120f);
            m.Beam(P(x + a.x, 0f, z + a.y), P(x + a.x * 0.9f, 0.72f, z + a.y * 0.9f), 0.05f, 0.05f);
            m.Beam(P(x + a.x * 0.9f, 0.18f, z + a.y * 0.9f), P(x, 0.22f, z), 0.04f, 0.04f);
        }
        m.Ring(x, z, r + 0.02f, r + 0.13f, 0.74f, 0.79f, 16);
        Soft(() =>
        {
            const int up = 12, round = 22;
            Vector3 On(int i, int j) => P(x, 0.78f, z) + Quaternion.Euler(22f, 0f, 0f) * (P(Mathf.Cos(i * 2f * Mathf.PI / round) * Mathf.Sin(j * Mathf.PI / up), Mathf.Cos(j * Mathf.PI / up), Mathf.Sin(i * 2f * Mathf.PI / round) * Mathf.Sin(j * Mathf.PI / up)) * r);
            for (int i = 0; i < round; i++)
                for (int j = 0; j < up; j++)
                {
                    bool land = CastleNoise.Rolling(new Vector2(i % round, j * 1.5f), 3.4f, 311) > 0.54f || j is 0 or 11;
                    Use(CastleStuff.Hide, land ? new Color32(196, 164, 104, 255) : new Color32(74, 112, 122, 255));
                    Vector3 mid = P(x, 0.78f, z), a = On(i, j), b = On(i + 1, j), c = On(i + 1, j + 1), d = On(i, j + 1);
                    m.Soft(a, b, c, d, (a - mid).normalized, (b - mid).normalized, (c - mid).normalized, (d - mid).normalized);
                }
            Use(CastleStuff.Gilt, Gold);
            for (int k = 0; k < 18; k++)
            {
                Vector2 a = CastleMason.Round(r + 0.035f, k * 20f), b = CastleMason.Round(r + 0.035f, k * 20f + 20f);
                m.Beam(P(x + a.x, 0.78f + a.y, z), P(x + b.x, 0.78f + b.y, z), 0.03f, 0.012f, CastleMason.Side.Ends);
            }
        });
    }
}

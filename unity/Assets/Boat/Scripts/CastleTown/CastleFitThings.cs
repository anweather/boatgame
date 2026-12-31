using System;
using UnityEngine;

// The furniture of the castle town's rooms (#1824): tables on trestles, benches, chairs, chests, barrels and sacks, carpets, beds one can shut like a small house (the king's at Chambord), shelves with books or stock, hearths with a hood. A turn is the way a thing faces, as a person's is.
public sealed partial class CastleFit
{
    static readonly (float u, float v)[] Four = { (-1f, -1f), (1f, -1f), (-1f, 1f), (1f, 1f) };
    const CastleMason.Side Leg = CastleMason.Side.Under | CastleMason.Side.Top;

    public void Table(float x, float z, float wide, float deep, float high = 0.76f, Color32? tint = null, bool trestle = false)
    {
        var wood = tint ?? Oak;
        Wood(wood);
        m.Cube(x, high - 0.07f, z, wide, 0.07f, deep);
        Wood(Shade(wood, 0.8f));
        bool along = wide >= deep;
        if (trestle)
        {
            float half = (along ? wide : deep) * 0.5f - 0.35f;
            foreach (float s in new[] { -half, half })
            {
                float px = along ? x + s : x, pz = along ? z : z + s, w = along ? 0.1f : deep * 0f + 0.7f * wide, d = along ? 0.7f * deep : 0.1f;
                m.Cube(px, 0.08f, pz, along ? 0.09f : w * 0.35f, high - 0.15f, along ? d * 0.35f : 0.09f, Leg);
                m.Cube(px, 0f, pz, along ? 0.12f : w, 0.1f, along ? d : 0.12f, Footed);
                m.Cube(px, high - 0.17f, pz, along ? 0.12f : w, 0.1f, along ? d : 0.12f, CastleMason.Side.Top);
            }
            if (along) m.Cube(x, 0.28f, z, half * 2f, 0.12f, 0.05f, CastleMason.Side.Ends);
            else m.Cube(x, 0.28f, z, 0.05f, 0.12f, half * 2f, CastleMason.Side.Back | CastleMason.Side.Front);
            return;
        }
        foreach (var (u, v) in Four) m.Cube(x + u * (wide * 0.5f - 0.08f), 0f, z + v * (deep * 0.5f - 0.08f), 0.09f, high - 0.07f, 0.09f, Leg);
        for (int s = -1; s <= 1; s += 2)
        {
            m.Cube(x, high - 0.19f, z + s * (deep * 0.5f - 0.08f), wide - 0.24f, 0.12f, 0.035f, CastleMason.Side.Top | CastleMason.Side.Ends);
            m.Cube(x + s * (wide * 0.5f - 0.08f), high - 0.19f, z, 0.035f, 0.12f, deep - 0.24f, CastleMason.Side.Top | CastleMason.Side.Back | CastleMason.Side.Front);
        }
    }

    public void Bench(float x, float z, float wide, float turn = 0f, Color32? tint = null) => In(x, 0f, z, turn, () =>
    {
        var wood = tint ?? Oak;
        Wood(wood);
        m.Cube(0f, 0.41f, 0f, wide, 0.055f, 0.3f);
        Wood(Shade(wood, 0.78f));
        foreach (float s in new[] { -1f, 1f }) m.Cube(s * (wide * 0.5f - 0.25f), 0f, 0f, 0.06f, 0.41f, 0.24f, Leg);
        m.Cube(0f, 0.3f, 0f, wide - 0.5f, 0.09f, 0.035f, CastleMason.Side.Ends);
    });

    public void Stool(float x, float z, float high = 0.44f, Color32? tint = null)
    {
        Wood(tint ?? Oak);
        m.Drum(x, z, 0.16f, 0.17f, high - 0.05f, high, 9, 0f, true, true);
        for (int k = 0; k < 3; k++)
        {
            Vector2 a = CastleMason.Round(0.11f, k * 120f + 20f);
            m.Beam(P(x + a.x * 1.4f, 0f, z + a.y * 1.4f), P(x + a.x, high - 0.05f, z + a.y), 0.04f, 0.04f, CastleMason.Side.Ends);
        }
    }

    public void Chair(float x, float z, float turn, float back = 1.15f, Color32? cloth = null, float up = 0f) => In(x, up, z, turn, () =>
    {
        Wood(Walnut);
        m.Cube(0f, 0.38f, 0f, 0.58f, 0.06f, 0.52f);
        foreach (var (u, v) in Four) m.Cube(u * 0.26f, 0f, v * 0.23f, 0.055f, v < 0f ? back : 0.68f, 0.055f, Footed);
        m.Cube(0f, 0.08f, 0.23f, 0.5f, 0.05f, 0.035f);
        m.Cube(0f, back * 0.6f, -0.235f, 0.48f, back * 0.36f, 0.035f);
        Use(CastleStuff.Gilt, Gold);
        foreach (float s in new[] { -1f, 1f }) m.Drum(s * 0.26f, -0.23f, 0.035f, 0.02f, back, back + 0.09f, 6);
        Wood(Walnut);
        foreach (float s in new[] { -1f, 1f }) m.Box(s * 0.26f - 0.035f, s * 0.26f + 0.035f, 0.66f, 0.7f, -0.23f, 0.29f);
        if (cloth is not { } dye) return;
        Soft(() =>
        {
            Use(CastleStuff.Cloth, dye);
            m.Cube(0f, 0.44f, 0.01f, 0.48f, 0.06f, 0.44f, Footed);
            m.Cube(0f, back * 0.63f, -0.21f, 0.4f, back * 0.3f, 0.02f, Hung);
        });
    });

    public void Chest(float x, float z, float turn, float wide = 1.2f, Color32? tint = null, float high = 0.52f, bool open = false) => In(x, 0f, z, turn, () =>
    {
        var wood = tint ?? Oak;
        Wood(wood);
        m.Box(-wide * 0.5f, wide * 0.5f, 0.06f, high, -0.28f, 0.28f, Footed);
        if (open) m.Beam(P(0f, high, -0.28f), P(0f, high + 0.5f, -0.42f), wide, 0.05f);
        else m.Box(-wide * 0.5f - 0.02f, wide * 0.5f + 0.02f, high, high + 0.07f, -0.3f, 0.3f);
        Wood(Shade(wood, 0.72f));
        foreach (float s in new[] { -1f, 0f, 1f }) m.Box(s * (wide * 0.5f - 0.05f) - 0.05f, s * (wide * 0.5f - 0.05f) + 0.05f, 0f, high - 0.02f, 0.28f, 0.3f, Footed | Hung);
        Use(CastleStuff.Iron, Black);
        foreach (float s in new[] { -0.3f, 0.3f }) m.Box(s * wide - 0.03f, s * wide + 0.03f, 0.1f, high + 0.076f, -0.29f, 0.31f, Footed);
        m.Box(-0.06f, 0.06f, high - 0.16f, high - 0.02f, 0.28f, 0.315f, Hung);
    });

    public void Cupboard(float x, float z, float turn, float wide, float high, Color32? tint = null) => In(x, 0f, z, turn, () =>
    {
        var wood = tint ?? Walnut;
        Wood(wood);
        m.Box(-wide * 0.5f, wide * 0.5f, 0f, high, 0f, 0.5f, Footed | Hung);
        Wood(Shade(wood, 1.2f));
        for (int i = 0; i < 2; i++)
            for (int j = 0; j < 2; j++)
            {
                float a = (i - 1) * wide * 0.5f + 0.09f, c = 0.14f + j * (high - 0.3f) * 0.5f;
                m.Box(a, a + wide * 0.5f - 0.18f, c, c + (high - 0.3f) * 0.5f - 0.1f, 0.5f, 0.525f, Hung);
                m.Box(a + 0.1f, a + wide * 0.5f - 0.28f, c + 0.1f, c + (high - 0.3f) * 0.5f - 0.2f, 0.525f, 0.54f, Hung);
            }
        Wood(wood);
        m.Box(-wide * 0.5f - 0.07f, wide * 0.5f + 0.07f, high - 0.04f, high + 0.08f, 0f, 0.58f, Hung);
        Use(CastleStuff.Gilt, Gold);
        foreach (float s in new[] { -0.05f, 0.05f }) m.Drum(s, 0.545f, 0.02f, 0.02f, high * 0.5f, high * 0.5f + 0.04f, 6);
    });

    public void Carpet(float x, float z, float wide, float deep, Color32 field, Color32 border, float turn = 0f) => In(x, 0f, z, turn, () => Soft(() =>
    {
        void Lay(float w, float d, float y, Color32 tint)
        {
            Use(CastleStuff.Cloth, tint);
            Toward(Up, P(-w, y, -d), P(w, y, -d), P(w, y, d), P(-w, y, d));
        }
        float w = wide * 0.5f, d = deep * 0.5f;
        Lay(w, d, 0.015f, border);
        Lay(w - 0.1f, d - 0.1f, 0.02f, Linen);
        Lay(w - 0.15f, d - 0.15f, 0.025f, border);
        Lay(w - 0.42f, d - 0.42f, 0.03f, field);
        var figure = new Color32(192, 160, 108, 255);
        int many = Mathf.RoundToInt((wide - 0.3f) / 0.42f), deepMany = Mathf.RoundToInt((deep - 0.3f) / 0.42f);
        void Knot(float px, float pz, float r, Color32 tint, float y)
        {
            Use(CastleStuff.Cloth, tint);
            Toward(Up, P(px - r, y, pz), P(px, y, pz - r), P(px + r, y, pz), P(px, y, pz + r));
        }
        for (int k = 0; k < many; k++)
            foreach (float s in new[] { -1f, 1f }) Knot(-w + 0.15f + (k + 0.5f) * (wide - 0.3f) / many, s * (d - 0.285f), 0.1f, figure, 0.035f);
        for (int k = 1; k < deepMany - 1; k++)
            foreach (float s in new[] { -1f, 1f }) Knot(s * (w - 0.285f), -d + 0.15f + (k + 0.5f) * (deep - 0.3f) / deepMany, 0.1f, figure, 0.035f);
        for (float px = -w + 0.9f; px < w - 0.6f; px += 0.5f)
            for (float pz = -d + 0.9f; pz < d - 0.6f; pz += 0.5f)
            {
                Knot(px, pz, 0.21f, border, 0.035f);
                Knot(px, pz, 0.12f, figure, 0.04f);
                Knot(px, pz, 0.055f, border, 0.045f);
            }
        Use(CastleStuff.Cloth, Linen);
        for (float t = -d + 0.03f; t < d; t += 0.09f)
            foreach (float s in new[] { -1f, 1f }) m.Box(s * w - 0.04f, s * w + 0.04f, 0f, 0.012f, t, t + 0.025f, Footed);
    }));

    public void Barrel(float x, float z, float r = 0.33f, float high = 0.88f, float y = 0f, Color32? tint = null)
    {
        Wood(tint ?? PaleOak);
        m.Drum(x, z, r * 0.82f, r, y, y + high * 0.5f, 10, 0f, false);
        m.Drum(x, z, r, r * 0.82f, y + high * 0.5f, y + high, 10);
        Soft(() =>
        {
            Use(CastleStuff.Iron, new Color32(62, 56, 50, 255));
            foreach (float t in new[] { 0.12f, 0.36f, 0.64f, 0.88f })
            {
                float at = r * (1.012f - 0.18f * Mathf.Abs(t - 0.5f) * 2f);
                m.Drum(x, z, at, at, y + high * t - 0.02f, y + high * t + 0.02f, 10, 0f, false);
            }
        });
    }

    public void Lying(float x, float y, float z, float r, float longs, float turn, bool tap = false) => In(x, y, z, turn, () =>
    {
        Wood(PaleOak);
        m.Loft(new[] { P(0f, r, -longs * 0.5f), P(0f, r, 0f), P(0f, r, longs * 0.5f) }, new[] { new Vector2(r * 0.8f, r * 0.8f), new Vector2(r, r), new Vector2(r * 0.8f, r * 0.8f) }, 12);
        Soft(() =>
        {
            Use(CastleStuff.Iron, new Color32(62, 56, 50, 255));
            foreach (float t in new[] { -0.42f, -0.16f, 0.16f, 0.42f }) m.Loft(new[] { P(0f, r, t * longs - 0.025f), P(0f, r, t * longs + 0.025f) }, new[] { Vector2.one * (r * (1.01f - 0.38f * Mathf.Abs(t))), Vector2.one * (r * (1.01f - 0.38f * Mathf.Abs(t))) }, 12, false);
            if (!tap) return;
            Wood(Walnut);
            m.Beam(P(0f, r * 0.45f, longs * 0.5f), P(0f, r * 0.42f, longs * 0.5f + 0.16f), 0.04f, 0.04f);
            m.Beam(P(0f, r * 0.45f, longs * 0.5f + 0.1f), P(0f, r * 0.45f + 0.09f, longs * 0.5f + 0.1f), 0.025f, 0.025f);
        });
    });

    public void Sack(float x, float z, float size = 1f, float y = 0f, bool full = true)
    {
        Use(CastleStuff.Cloth, Shade(new Color32(196, 176, 138, 255), 0.88f + 0.2f * Dice((int)(x * 37f), (int)(z * 41f))));
        float r = 0.27f * size, h = 0.72f * size;
        m.Loft(new[] { P(x, y + 0.02f, z), P(x, y + h * 0.18f, z), P(x + 0.02f, y + h * 0.55f, z), P(x + 0.03f, y + h * 0.82f, z), P(x + 0.03f, y + h * (full ? 0.9f : 0.84f), z), P(x + 0.04f, y + h, z) }, new[] { new Vector2(r * 0.8f, r * 0.75f), new Vector2(r, r * 0.92f), new Vector2(r * 0.95f, r * 0.85f), new Vector2(r * 0.55f, r * 0.5f), new Vector2(r * 0.2f, r * 0.2f), new Vector2(r * 0.38f, r * 0.34f) }, 9);
    }

    public void Shelves(float wide, float low, float high, float deep, int rows, Action<float, float, int> stock, Color32? tint = null, float z = 0f)
    {
        var wood = tint ?? Walnut;
        Wood(Shade(wood, 0.6f));
        m.Quad(P(-wide * 0.5f, low, z + 0.02f), P(wide * 0.5f, low, z + 0.02f), P(wide * 0.5f, high, z + 0.02f), P(-wide * 0.5f, high, z + 0.02f));
        Wood(wood);
        foreach (float s in new[] { -1f, 1f }) m.Box(s * (wide * 0.5f - 0.025f) - 0.03f, s * (wide * 0.5f - 0.025f) + 0.03f, low, high, z, z + deep + 0.02f, Leg | Hung);
        m.Box(-wide * 0.5f, wide * 0.5f, high - 0.02f, high + 0.05f, z, z + deep + 0.04f, Hung);
        for (int r = 0; r < rows; r++)
        {
            float y = Mathf.Lerp(low + 0.05f, high, r / (float)rows);
            Wood(wood);
            m.Box(-wide * 0.5f + 0.03f, wide * 0.5f - 0.03f, y - 0.035f, y, z, z + deep, Hung | CastleMason.Side.Ends);
            int row = r;
            Soft(() => stock(y, (high - low) / rows, row));
        }
    }

    static readonly Color32[] Bound = { new(116, 56, 42, 255), new(92, 74, 56, 255), new(140, 106, 66, 255), new(66, 76, 62, 255), new(62, 62, 86, 255), new(168, 144, 104, 255), new(84, 38, 40, 255) };

    public void Books(float wide, float deep, float y, float room_, int seed, float thick = 0.06f, bool tops = true)
    {
        for (float u = -wide * 0.5f + 0.07f; u < wide * 0.5f - 0.12f;)
        {
            int k = (int)(u * 50f) + 200;
            float t = thick * (0.7f + 0.9f * Seeded.Unit(seed, k, 1)), tall = Mathf.Min(room_ - 0.09f, 0.22f + 0.13f * Seeded.Unit(seed, k, 2)), back = deep - 0.05f - 0.05f * Seeded.Unit(seed, k, 3);
            float dice = Seeded.Unit(seed, k, 4);
            var tint = Shade(Bound[(int)(Seeded.Unit(seed, k, 5) * 7f) % 7], 0.8f + 0.4f * Seeded.Unit(seed, k, 6));
            if (dice < 0.9f)
            {
                Use(CastleStuff.Hide, tint);
                m.Quad(P(u, y, back), P(u + t - 0.006f, y, back), P(u + t - 0.006f, y + tall, back), P(u, y + tall, back));
                if (tops) Toward(Up, P(u, y + tall, 0.03f), P(u + t - 0.006f, y + tall, 0.03f), P(u + t - 0.006f, y + tall, back), P(u, y + tall, back));
            }
            u += dice > 0.97f ? 0.16f : t;
        }
    }

    public void Hood(float wide, float deep, float mantel, float to, Color32 stone, Action arms = null, float back = 0f)
    {
        float w = wide * 0.5f;
        Use(CastleStuff.Ashlar, stone);
        for (int s = -1; s <= 1; s += 2)
        {
            m.Box(s < 0 ? -w : w - 0.34f, s < 0 ? -w + 0.34f : w, 0f, mantel, back, back + deep, Footed | Hung | CastleMason.Side.Top);
            m.Box(s < 0 ? -w - 0.08f : w - 0.42f, s < 0 ? -w + 0.42f : w + 0.08f, 0f, 0.22f, back, back + deep + 0.08f, Footed | Hung);
            m.Box(s < 0 ? -w - 0.06f : w - 0.4f, s < 0 ? -w + 0.4f : w + 0.06f, mantel - 0.26f, mantel, back, back + deep + 0.1f, Hung);
        }
        m.Box(-w - 0.14f, w + 0.14f, mantel, mantel + 0.3f, back, back + deep + 0.18f, Hung);
        m.Box(-w - 0.22f, w + 0.22f, mantel + 0.3f, mantel + 0.4f, back, back + deep + 0.28f, Hung);
        m.Eight(k => P(((k & 1) == 0 ? -1f : 1f) * ((k & 2) == 0 ? w : w * 0.72f), (k & 2) == 0 ? mantel + 0.4f : to, (k & 4) == 0 ? back : back + ((k & 2) == 0 ? deep + 0.06f : deep * 0.55f)), Footed | Hung | CastleMason.Side.Top);
        Use(CastleStuff.Rubble, new Color32(40, 32, 28, 255));
        Sheet(-w + 0.3f, w - 0.3f, 0f, mantel, back + 0.03f);
        Use(CastleStuff.Setts, new Color32(120, 74, 58, 255));
        m.Box(-w + 0.34f, w - 0.34f, 0f, 0.07f, back, back + deep + 0.25f, Footed | Hung);
        Soft(() =>
        {
            Use(CastleStuff.Iron, Black);
            foreach (float s in new[] { -1f, 1f })
            {
                m.Box(s * (w - 0.72f) - 0.025f, s * (w - 0.72f) + 0.025f, 0.07f, 0.62f, back + deep * 0.8f, back + deep * 0.8f + 0.05f);
                m.Drum(s * (w - 0.72f), back + deep * 0.8f + 0.025f, 0.05f, 0.05f, 0.62f, 0.72f, 7);
                m.Box(s * (w - 0.72f) - 0.02f, s * (w - 0.72f) + 0.02f, 0.2f, 0.24f, back + 0.1f, back + deep * 0.8f);
            }
            arms?.Invoke();
        });
    }

    public void Housed(float x, float z, float turn, float wide, float longs, float high, Color32 cloth, Color32 lining) => In(x, 0f, z, turn, () =>
    {
        float w = wide * 0.5f, l = longs;
        Wood(Shade(Walnut, 0.75f));
        m.Box(-w - 0.45f, w + 0.45f, 0f, 0.18f, 0f, l + 0.45f, Footed);
        Wood(Shade(Walnut, 0.62f));
        m.Box(-w, w, 0.18f, 0.62f, 0.05f, l, Footed);
        m.Box(-w, w, 0.62f, high - 0.3f, 0.02f, 0.1f, Footed | Hung);
        for (int k = 0; k < 4; k++) m.Box(-w + 0.1f + k * (wide - 0.2f) / 4f, -w + 0.02f + (k + 1) * (wide - 0.2f) / 4f, 1.15f, high - 0.7f, 0.1f, 0.13f, Hung);
        foreach (var (u, v) in Four)
        {
            float px = u * (w - 0.07f), pz = v < 0f ? 0.1f : l - 0.07f;
            m.Cube(px, 0.18f, pz, 0.2f, 0.75f, 0.2f, Footed);
            m.Drum(px, pz, 0.05f, 0.1f, 0.93f, 1.15f, 8, 0f, false);
            m.Drum(px, pz, 0.1f, 0.055f, 1.15f, 1.5f, 8, 0f, false);
            m.Drum(px, pz, 0.055f, 0.075f, 1.5f, high - 0.3f, 8, 0f, false);
        }
        m.Box(-w - 0.08f, w + 0.08f, high - 0.3f, high - 0.12f, 0f, l + 0.08f, CastleMason.Side.None);
        m.Box(-w - 0.18f, w + 0.18f, high - 0.12f, high, 0f, l + 0.18f, Footed);
        Use(CastleStuff.Gilt, Gold);
        for (float u = -w; u < w + 0.05f; u += 0.3f) m.Box(u - 0.03f, u + 0.03f, high - 0.26f, high - 0.16f, l + 0.08f, l + 0.1f, Hung);
        foreach (var (u, v) in Four) m.Drum(u * w, v < 0f ? 0.1f : l, 0.07f, 0.02f, high, high + 0.22f, 7);
        Soft(() => Bedding(w, l, high, cloth, lining));
    });

    void Bedding(float w, float l, float high, Color32 cloth, Color32 lining)
    {
        Use(CastleStuff.Cloth, Linen);
        m.Box(-w + 0.1f, w - 0.1f, 0.62f, 0.8f, 0.14f, l - 0.12f, Footed);
        m.Loft(new[] { P(-w + 0.18f, 0.9f, 0.38f), P(0f, 0.92f, 0.38f), P(w - 0.18f, 0.9f, 0.38f) }, new[] { new Vector2(0.1f, 0.09f), new Vector2(0.15f, 0.13f), new Vector2(0.1f, 0.09f) }, 8);
        Use(CastleStuff.Cloth, cloth);
        m.Box(-w + 0.07f, w - 0.07f, 0.78f, 0.88f, 0.85f, l - 0.1f, Footed);
        Use(CastleStuff.Cloth, lining);
        m.Box(-w + 0.06f, w - 0.06f, 0.79f, 0.895f, 0.72f, 0.98f, Footed);
        for (int s = -1; s <= 1; s += 2)
        {
            In(s * (w + 0.02f), 0f, l * 0.5f, s * 90f, () =>
            {
                Folds(-l * 0.5f + 0.02f, -l * 0.5f + 0.6f, 0.2f, high - 0.3f, cloth, 0.055f, 0.085f, 0.02f);
                Folds(l * 0.5f - 0.66f, l * 0.5f - 0.08f, 0.2f, high - 0.3f, cloth, 0.055f, 0.085f, 0.02f);
                Folds(-l * 0.5f, l * 0.5f, high - 0.62f, high - 0.3f, cloth, 0.03f, 0.13f, 0.06f);
            });
            In(0f, 0f, l + 0.02f, 0f, () => Folds(s < 0 ? -w : w - 0.42f, s < 0 ? -w + 0.42f : w, 0.2f, high - 0.3f, cloth, 0.055f, 0.085f, 0.02f));
        }
        In(0f, 0f, l + 0.02f, 0f, () => Folds(-w, w, high - 0.62f, high - 0.3f, cloth, 0.03f, 0.13f, 0.06f));
        Use(CastleStuff.Gilt, Gold);
        m.Box(-w, w, high - 0.64f, high - 0.61f, l + 0.07f, l + 0.1f);
    }
}

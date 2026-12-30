using System;
using UnityEngine;

// What years and wars left on the castle town's walls (#1824): dark damp under the battlements and moss at the foot (told a corner at a time, for the painter), the holes the builders' poles stood in, arrow slits with their stone, ivy, wooden galleries hung out over the battlements, and flags.
public sealed partial class CastleWalls
{
    public const float Damp = 2.6f, Moss = 2.4f;

    static readonly Color32 Hollow = new(22, 20, 18, 255), Grey = new(142, 124, 100, 255);
    static readonly Color32[] Ivies = { new(74, 100, 46, 255), new(92, 118, 54, 255), new(60, 84, 42, 255), new(112, 126, 58, 255) };

    void Weathers(float foot, float top) => m.wear = p =>
    {
        float damp = Mathf.Clamp01(1f - (top - p.y) / Damp), moss = Mathf.Clamp01(1f - (p.y - foot - 0.8f) / Moss);
        return (byte)Mathf.Clamp(Mathf.RoundToInt(CastleMason.Plain + 120f * damp - 120f * moss), 1, 255);
    };

    public static Func<Vector3, byte> Blown(Vector3 held, float reach) => p => (byte)Mathf.Clamp(Mathf.RoundToInt(CastleMason.Plain + 120f * Mathf.Clamp01((p - held).magnitude / reach)), 0, 255);

    void Holes(Func<float, float, float, Vector3> p, bool turned, float u, float v, Func<float, float> foot, Func<float, float> top, float half)
    {
        m.solid = false;
        m.Use(CastleStuff.Iron, Hollow, CastleSeen.Near);
        for (float x = Mathf.Ceil(u / 2.7f) * 2.7f; x < v; x += 2.7f)
            for (float y = Mathf.Ceil(foot(x) / 2.3f) * 2.3f; y < top(x) - 1f; y += 2.3f)
                if (Seeded.Unit(66, (int)(x * 3f), (int)(y * 3f)) < 0.8f) m.World(p(x - 0.08f, y, half + 0.015f), p(x + 0.08f, y, half + 0.015f), p(x + 0.08f, y + 0.17f, half + 0.015f), p(x - 0.08f, y + 0.17f, half + 0.015f), false, turned);
        m.solid = true;
    }

    void Slit(Func<float, float, float, Vector3> p, bool turned, float u, float y, float half)
    {
        m.solid = false;
        m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Close);
        m.World(p(u - 0.36f, y - 0.35f, half + 0.02f), p(u + 0.36f, y - 0.35f, half + 0.02f), p(u + 0.36f, y + 1.95f, half + 0.02f), p(u - 0.36f, y + 1.95f, half + 0.02f), false, turned);
        m.Use(CastleStuff.Iron, Hollow, CastleSeen.Close);
        m.World(p(u - 0.09f, y - 0.1f, half + 0.035f), p(u + 0.09f, y - 0.1f, half + 0.035f), p(u + 0.09f, y + 1.7f, half + 0.035f), p(u - 0.09f, y + 1.7f, half + 0.035f), false, turned);
        m.World(p(u - 0.24f, y + 0.72f, half + 0.035f), p(u + 0.24f, y + 0.72f, half + 0.035f), p(u + 0.24f, y + 0.9f, half + 0.035f), p(u - 0.24f, y + 0.9f, half + 0.035f), false, turned);
        m.solid = true;
    }

    void RoundSlit(float r, float turn, float y)
    {
        m.solid = false;
        void Plate(CastleStuff stuff, Color32 tint, float half, float low, float high, float proud)
        {
            float by = half / r * Mathf.Rad2Deg;
            Vector2 a = CastleMason.Round(r + proud, turn - by), b = CastleMason.Round(r + proud, turn + by);
            m.Use(stuff, tint, CastleSeen.Close);
            m.Quad(new Vector3(a.x, low, a.y), new Vector3(a.x, high, a.y), new Vector3(b.x, high, b.y), new Vector3(b.x, low, b.y));
        }
        Plate(CastleStuff.Ashlar, Dressed, 0.36f, y - 0.35f, y + 1.95f, 0.02f);
        Plate(CastleStuff.Iron, Hollow, 0.09f, y - 0.1f, y + 1.7f, 0.05f);
        Plate(CastleStuff.Iron, Hollow, 0.24f, y + 0.72f, y + 0.9f, 0.05f);
        m.solid = true;
    }

    void Hoarding(float r, float y, Func<Vector2, bool> walked)
    {
        const int sides = 16;
        float out_ = r + 1.55f, floor = y - 0.35f, top = y + 2.75f;
        m.solid = false;
        for (int k = 0; k < sides; k++)
        {
            float from = k * 360f / sides, to = (k + 1f) * 360f / sides;
            if (walked(CastleMason.Round(r - 0.2f, (from + to) * 0.5f))) continue;
            void Boards(CastleStuff stuff, Color32 tint, CastleSeen seen, float at, float low, float high)
            {
                Vector2 a = CastleMason.Round(at, from), b = CastleMason.Round(at, to);
                m.Use(stuff, tint, seen);
                m.Quad(new Vector3(a.x, low, a.y), new Vector3(a.x, high, a.y), new Vector3(b.x, high, b.y), new Vector3(b.x, low, b.y));
            }
            Boards(CastleStuff.Planks, Grey, CastleSeen.All, out_, floor, y + 1.15f);
            Boards(CastleStuff.Planks, Grey, CastleSeen.All, out_ + 0.05f, y + 1.65f, top + 0.3f);
            Boards(CastleStuff.Iron, Hollow, CastleSeen.Wide, out_ - 0.12f, y + 1.1f, y + 1.7f);
        }
        m.Use(CastleStuff.Planks, Grey, CastleSeen.Wide);
        m.Ring(0f, 0f, r, out_, floor - 0.1f, floor, sides, 0f, 0f, 360f, CastleMason.Side.Left | CastleMason.Side.Top);
        m.Use(CastleStuff.Timber, Oak, CastleSeen.Close);
        for (int k = 0; k < sides; k++)
        {
            Vector2 way = CastleMason.Round(1f, k * 360f / sides);
            if (walked(way * (r - 0.2f))) continue;
            m.Beam(new Vector3(way.x * (r - 0.1f), floor - 0.22f, way.y * (r - 0.1f)), new Vector3(way.x * (out_ + 0.25f), floor - 0.22f, way.y * (out_ + 0.25f)), 0.17f, 0.2f);
            m.Beam(new Vector3(way.x * (r + 0.02f), floor - 1.7f, way.y * (r + 0.02f)), new Vector3(way.x * (out_ - 0.1f), floor - 0.3f, way.y * (out_ - 0.1f)), 0.13f, 0.13f);
            m.Beam(new Vector3(way.x * (out_ + 0.08f), floor, way.y * (out_ + 0.08f)), new Vector3(way.x * (out_ + 0.08f), top + 0.3f, way.y * (out_ + 0.08f)), 0.13f, 0.13f);
        }
        m.solid = true;
    }

    void Brattice(Func<float, float, float, Vector3> p, bool turned, float from, float to, Func<float, float> top, float half)
    {
        m.solid = false;
        int bays = Mathf.Max(2, Mathf.RoundToInt((to - from) / 2.4f));
        for (int k = 0; k < bays; k++)
        {
            float u = Mathf.Lerp(from, to, k / (float)bays), v = Mathf.Lerp(from, to, (k + 1f) / bays), y = Mathf.Max(top(u), top(v));
            const float near = 0.25f, far = 1.7f;
            m.Use(CastleStuff.Planks, Grey);
            Block(p, turned, u, v, y - 0.3f, y + 1.1f, half + far - 0.1f, half + far);
            m.Use(CastleStuff.Planks, Grey, CastleSeen.Wide);
            Block(p, turned, u, v, y - 0.36f, y - 0.28f, half + near, half + far);
            Block(p, turned, u, v, y + 1.6f, y + 2.5f, half + far - 0.1f, half + far);
            m.Use(CastleStuff.Slate, Roof, CastleSeen.Wide);
            m.World(p(u - 0.02f, y + 2.35f, half + far + 0.45f), p(v + 0.02f, y + 2.35f, half + far + 0.45f), p(v + 0.02f, y + 3.6f, half - WalkIn - 0.2f), p(u - 0.02f, y + 3.6f, half - WalkIn - 0.2f), false, turned);
            m.Use(CastleStuff.Timber, Oak, CastleSeen.Close);
            var was = m.Held;
            m.Set(CastleMason.Flat);
            m.Beam(p(u, y - 0.42f, half - 0.1f), p(u, y - 0.42f, half + far + 0.2f), 0.18f, 0.18f);
            m.Beam(p(u, y - 1.9f, half), p(u, y - 0.5f, half + far - 0.1f), 0.14f, 0.14f);
            m.Beam(p(u, y - 0.4f, half + far + 0.03f), p(u, y + 2.5f, half + far + 0.03f), 0.13f, 0.13f);
            m.Beam(p(u, y + Merlon - 0.1f, half - WalkIn - 0.1f), p(u, y + 3.5f, half - WalkIn - 0.1f), 0.13f, 0.13f);
            m.Set(was);
        }
        m.solid = true;
    }

    void Ivy(Func<float, float, float, Vector3> p, bool turned, float mid, Func<float, float> foot, Func<float, float> top, float half)
    {
        float wide = 1.8f + 2.2f * Seeded.Unit(67, (int)(mid * 7f)), climbs = Mathf.Min(top(mid) - foot(mid) - 0.6f, 3.5f + 4f * Seeded.Unit(68, (int)(mid * 7f)));
        Leaves(1100, (int)(mid * 13f), (x, y) =>
        {
            float u = mid + x * wide, low = foot(u) - 0.2f, up = y * climbs, lean = Mathf.Max(0f, 1.1f * (1f - up / 4.5f));
            return (p(u, low + up, half + lean + 0.03f), p(u, low + up, half + lean + 1.03f) - p(u, low + up, half + lean + 0.03f));
        });
    }

    void TowerIvy(float r, float low, float y, float turn)
    {
        float climbs = Mathf.Min(9f, y - low - 2f);
        Leaves(1000, (int)turn, (x, h) =>
        {
            float up = h * climbs + 0.5f, out_ = r + Mathf.Max(0f, 1.3f * (1f - up / 5f)) + 0.03f, a = turn + x * 34f;
            Vector2 at = CastleMason.Round(out_, a), way = CastleMason.Round(1f, a);
            Vector3 foot = m.At(at.x, low + up, at.y);
            return (foot, m.At(at.x + way.x, low + up, at.y + way.y) - foot);
        });
    }

    void Leaves(int many, int seed, Func<float, float, (Vector3 at, Vector3 out_)> on)
    {
        var was = m.Held;
        m.Set(CastleMason.Flat);
        m.solid = false;
        for (int k = 0; k < many; k++)
        {
            float x = Seeded.Unit(seed, k, 1) * 2f - 1f, y = Seeded.Unit(seed, k, 2), reach = 0.35f + 0.65f * CastleNoise.Rolling(new Vector2(x * 3f, seed), 1f, 70);
            if (y > (1f - x * x) * reach + 0.08f) continue;
            var (at, n) = on(x, y);
            Vector3 side = Vector3.Cross(Vector3.up, n).normalized, up = Vector3.Cross(n, side).normalized;
            bool large = k % 5 == 0;
            float size = (large ? 0.62f : 0.27f) * (0.8f + 0.5f * Seeded.Unit(seed, k, 3)), a = Seeded.Unit(seed, k, 4) * 6.28f;
            Vector3 s = (side * Mathf.Cos(a) + up * Mathf.Sin(a)) * size, t = (up * Mathf.Cos(a) - side * Mathf.Sin(a)) * size, tip = n * (0.05f + 0.13f * Seeded.Unit(seed, k, 5));
            m.Use(CastleStuff.Leaf, Ivies[(int)(Seeded.Unit(seed, k, 6) * 4f) % 4], large ? CastleSeen.Wide : CastleSeen.Near);
            Vector3 way = (n + up * 0.4f + s * 0.8f).normalized;
            m.Soft(at - s * 0.5f, at - t * 0.5f + tip, at + s * 0.6f + tip * 0.6f, at + t * 0.5f + tip, way, way, way, way);
        }
        m.solid = true;
        m.Set(was);
    }

    void Pennant(float low, float high, float wide)
    {
        m.wear = Blown(m.At(0f, (low + high) * 0.5f, 0f), wide);
        for (int k = 0; k < 4; k++)
        {
            float a = k / 4f, b = (k + 1f) / 4f, mid = (low + high) * 0.5f, half = (high - low) * 0.5f;
            m.Quad(new Vector3(0.05f + a * wide, mid - half * (1f - a), 0f), new Vector3(0.05f + a * wide, mid + half * (1f - a), 0f), new Vector3(0.05f + b * wide, mid + half * (1f - b) + 0.001f, 0f), new Vector3(0.05f + b * wide, mid - half * (1f - b) - 0.001f, 0f));
        }
        m.wear = null;
    }

    public static void Banner(CastleMason m, float x, float top, float z, float half, float fall, Color32 field, Color32 charge)
    {
        bool was = m.solid;
        m.solid = false;
        m.Use(CastleStuff.Timber, Oak, CastleSeen.Close);
        m.Beam(new Vector3(x - half - 0.15f, top + 0.05f, z), new Vector3(x + half + 0.15f, top + 0.05f, z), 0.08f, 0.08f);
        m.wear = Blown(m.At(x, top, z), fall * 1.6f);
        const int rows = 6;
        for (int k = 0; k < rows; k++)
        {
            float a = top - fall * k / rows, b = top - fall * (k + 1f) / rows;
            m.Use(CastleStuff.Cloth, k is 1 or 4 ? charge : field, CastleSeen.Wide);
            if (k == rows - 1)
            {
                m.Three(new Vector3(x - half, a, z), new Vector3(x - half, b, z), new Vector3(x, a, z));
                m.Three(new Vector3(x + half, a, z), new Vector3(x, a, z), new Vector3(x + half, b, z));
            }
            else m.Quad(new Vector3(x + half, a, z), new Vector3(x - half, a, z), new Vector3(x - half, b, z), new Vector3(x + half, b, z));
        }
        m.wear = null;
        m.solid = was;
    }
}

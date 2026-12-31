using System.Collections.Generic;
using UnityEngine;

// The roof of the lord's house (#1824), a village to walk about in: steep slate roofs over the four corners with dormers, chimneys set with slate, turrets, a rail round it all, and the great lantern over the stair, whose arches fly in from eight sides.
public sealed partial class CastleHouse
{
    const float Taller = 1.45f;

    void RoofQuarter(int quarter)
    {
        const float y = Terrace, low = 9.6f, high = 26.4f, attics = 5.2f;
        Body();
        var attic = new List<Vector2> { V(low, 15.6f), V(low, high), V(high - 3f, high), V(high, high - 3f), V(high, low), V(15.6f, low) };
        attic.Reverse();
        m.Slab(attic, y, y + attics, false, false);
        for (int k = 0; k < attic.Count; k++) m.Moulding(attic[k], attic[(k + 1) % attic.Count], y + attics - 0.5f, 0.75f, 0.7f);
        m.Use(CastleStuff.Slate, Roof);
        m.Pavilion(low - 0.6f, high + 0.6f, low - 0.6f, high + 0.6f, y + attics, y + attics + 4.4f, 2.6f, 2.6f, false);
        m.Pavilion(low + 2f, high - 2f, low + 2f, high - 2f, y + attics + 4.4f, y + 28.5f, 5.3f, 5.3f);
        const float ridge = low + 7.3f, end = high - 7.3f;
        m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
        m.Box(ridge - 0.25f, end + 0.25f, y + 28.3f, y + 28.9f, ridge - 0.25f, end + 0.25f);
        Drummed((ridge + end) * 0.5f, (ridge + end) * 0.5f, y + 28.9f, 0.95f);
        foreach (float at in new[] { 13.6f, 21.6f })
        {
            Set(high - 0.7f, y + attics - 0.9f, at, -90f, 1.45f, 5.2f, 3.2f);
            Set(at, y + attics - 0.9f, high - 0.7f, 0f, 1.45f, 5.2f, 3.2f);
            Set(high - 2.9f, y + attics + 6.6f, at + (at < 18f ? 1.7f : -1.1f), -90f, 0.85f, 2.5f, 1.8f);
            Set(at + (at < 18f ? 1.7f : -1.1f), y + attics + 6.6f, high - 2.9f, 0f, 0.85f, 2.5f, 1.8f);
        }
        Set(low + 0.7f, y + attics - 0.9f, 20.6f, 90f, 1.45f, 5.2f, 3.2f);
        Set(20.6f, y + attics - 0.9f, low + 0.7f, 180f, 1.45f, 5.2f, 3.2f);
        foreach (var (x, z, tall) in new[] { (10.9f, 24.9f, 30f), (24.9f, 10.9f, 28.4f), (25f, 24.4f, 33.5f), (12.8f, 13.2f, 35f), (17.6f, 26f, 26.5f), (26f, 17.6f, 27.5f), (10.8f, 18f, 31.5f), (18f, 10.8f, 32.6f) }) Chimney(x, z, y + attics - 0.4f, y + tall);
        Turret(33.4f, 9.4f, y, 11f, 13.5f);
        Turret(9.4f, 33.4f, y, 11f, 13.5f);
        Turret(33.2f, 21.4f, y, 7.4f, 10f);
        Turret(21.4f, 33.2f, y, 7.4f, 10f);
        Frontispiece(y);
        const float edge = 27.6f;
        m.Rail(V(Half - 0.3f, -edge), V(Half - 0.3f, edge), y, 1.15f, 0f, 0.4f);

        void Set(float x, float at, float z, float turn, float half, float tall, float back)
        {
            var was = m.Within(x, at, z, turn);
            Lucarne(half, tall, back);
            m.Set(was);
        }
    }

    void Drummed(float x, float z, float y, float r)
    {
        m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
        for (int k = 0; k < 6; k++)
        {
            Vector2 at = V(x, z) + CastleMason.Round(r, k * 60f);
            m.Drum(at.x, at.y, 0.16f, 0.16f, y, y + 2.2f, 5, 0f, false);
        }
        m.Drum(x, z, r + 0.3f, r + 0.4f, y + 2.2f, y + 2.6f, 8);
        m.Use(CastleStuff.Slate, Roof);
        m.Drum(x, z, r + 0.35f, 0f, y + 2.6f, y + 6.4f, 8);
        Finial(x, z, y + 6.1f, 2f);
    }

    void Frontispiece(float y)
    {
        const float x = Half - 1.6f, half = 4.6f, high = 7.4f;
        Body(CastleSeen.Wide);
        m.Wall(V(x, -half), V(x, half), y, y + high, 1.2f, new[] { new CastleHole(half, 2.6f, 0f, 4.8f, CastleHoleFill.Open, true) }, CastleMason.Side.Under);
        Body(CastleSeen.Sky);
        m.Box(x - 0.6f, x + 0.6f, y, y + high, -half, half, CastleMason.Side.Under);
        for (int s = -1; s <= 1; s += 2)
        {
            m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
            m.Cube(x, y, s * (half - 0.4f), 1.9f, high + 0.8f, 1f, CastleMason.Side.Under);
            m.Cube(x, y, s * 2.3f, 1.7f, high, 0.6f, CastleMason.Side.Under);
            m.Drum(x, s * (half - 0.4f), 0.75f, 0.05f, y + high + 0.8f, y + high + 5f, 4, 45f, false);
            Scroll(x, y + high + 0.7f, s);
        }
        m.Use(CastleStuff.Ashlar, Trim);
        m.Box(x - 0.95f, x + 0.95f, y + high, y + high + 0.7f, -half - 0.3f, half + 0.3f);
        var was = m.Within(x, y + high + 0.7f, 0f, -90f);
        Body();
        m.Box(-1.9f, 1.9f, 0f, 4.4f, -0.5f, 0.5f, CastleMason.Side.Under);
        m.Use(CastleStuff.Ashlar, Trim);
        m.Box(-2.2f, 2.2f, 4.4f, 4.9f, -0.75f, 0.75f);
        m.GableEnd(-2.2f, 2.2f, 4.9f, 3f, 0.6f, true);
        m.GableEnd(-2.2f, 2.2f, 4.9f, 3f, -0.6f, false);
        m.Gable(-2.2f, 2.2f, -0.6f, 0.6f, 4.9f, 3f, 0.1f, 0.2f, true);
        m.Use(CastleStuff.Glass, m.glass, CastleSeen.Wide);
        foreach (float n in new[] { 0.53f, -0.53f }) m.Quad(new Vector3(-0.8f, 0.9f, n), new Vector3(-0.8f, 3.6f, n), new Vector3(0.8f, 3.6f, n), new Vector3(0.8f, 0.9f, n));
        m.Set(was);
        Finial(x, 0f, y + high + 8.5f, 2.4f);
    }

    void Scroll(float x, float y, int side)
    {
        for (int k = 0; k < 5; k++)
        {
            float a = k / 5f, b = (k + 1f) / 5f, za = Mathf.Lerp(1.9f, 4.2f, a), zb = Mathf.Lerp(1.9f, 4.2f, b), ya = 3.8f * (1f - a) * (1f - a), yb = 3.8f * (1f - b) * (1f - b);
            m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
            m.Eight(i => new Vector3(x + ((i & 1) == 0 ? -0.35f : 0.35f), (i & 2) == 0 ? y : y + ((i & 4) == 0 == side > 0 ? ya : yb), side > 0 ? (i & 4) == 0 ? za : zb : (i & 4) == 0 ? -zb : -za), CastleMason.Side.Under | CastleMason.Side.Back | CastleMason.Side.Front);
        }
    }

    void Chimney(float x, float z, float y0, float y1)
    {
        const float wide = 1.15f, deep = 0.85f;
        Body();
        m.Box(x - wide, x + wide, y0, y1, z - deep, z + deep, CastleMason.Side.Under);
        m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
        m.Cube(x, y1 - 0.2f, z, wide * 2f + 0.5f, 0.45f, deep * 2f + 0.5f);
        m.Cube(x, y1 - 1.9f, z, wide * 2f + 0.24f, 0.22f, deep * 2f + 0.24f);
        m.seen = CastleSeen.Close;
        m.Cube(x, y1 + 0.25f, z, wide * 1.5f, 0.8f, deep * 1.4f);
        for (float y = y1 - 4.4f; y > Mathf.Max(y0, y1 - 16f); y -= 2.6f)
        {
            m.Lozenge(V(x - wide, z - deep), V(x + wide, z - deep), wide, y, 1.1f, 1.7f, 0.04f);
            m.Lozenge(V(x + wide, z + deep), V(x - wide, z + deep), wide, y, 1.1f, 1.7f, 0.04f);
            m.Lozenge(V(x + wide, z - deep), V(x + wide, z + deep), deep, y, 0.8f, 1.7f, 0.04f);
            m.Lozenge(V(x - wide, z + deep), V(x - wide, z - deep), deep, y, 0.8f, 1.7f, 0.04f);
        }
    }

    void Turret(float x, float z, float y, float tall, float cone)
    {
        Body();
        m.Drum(x, z, 1.9f, 1.8f, y, y + tall - 0.3f, 10, 0f, false);
        m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
        m.Drum(x, z, 1.8f, 2.35f, y + tall - 0.7f, y + tall, 10, 0f, true);
        m.Use(CastleStuff.Slate, new Color32(74, 77, 84, 255), CastleSeen.Close);
        for (int k = 0; k < 10; k += 2)
        {
            Vector2 a = V(x, z) + CastleMason.Round(1.9f, k * 36f), b = V(x, z) + CastleMason.Round(1.9f, (k + 1) * 36f);
            m.Lozenge(b, a, (b - a).magnitude * 0.5f, y + 2.6f, 0.8f, 2.2f, 0.06f);
        }
        m.Use(CastleStuff.Slate, Roof);
        m.Drum(x, z, 2.3f, 0f, y + tall, y + tall + cone, 10, 0f, false);
        Finial(x, z, y + tall + cone - 0.3f, 1.9f);
    }

    void Lantern()
    {
        float y = Terrace;
        static float U(float up) => Terrace + up * Taller;
        const float r = Well + 0.75f;
        Pillars(r, 20, y, 6.2f * Taller, 0.42f, 0.36f, true);
        Crown(r, U(6.2f), 1.1f, 20);
        for (int k = 0; k < 8; k++) Flying(22.5f + k * 45f, y);
        Body();
        m.Ring(0f, 0f, r - 1.4f, r - 0.5f, U(7.3f), U(11.4f), 20);
        m.Use(CastleStuff.Glass, new Color32(60, 78, 92, 255), CastleSeen.Wide);
        for (int k = 0; k < 20; k += 2)
        {
            Vector2 a = CastleMason.Round(r - 0.46f, k * 18f + 3f), b = CastleMason.Round(r - 0.46f, k * 18f + 15f);
            m.Quad(Lift(a, U(7.9f)), Lift(a, U(10.6f)), Lift(b, U(10.6f)), Lift(b, U(7.9f)));
        }
        Crown(r - 0.7f, U(11.4f), 0.8f, 20);
        m.Use(CastleStuff.Slate, Roof);
        Dome(r - 0.5f, 4.4f, U(12.2f), U(19f), 20);
        Pillars(3.9f, 10, U(19.4f), 5.2f * Taller, 0.34f, 0.3f, false);
        Body();
        m.Drum(0f, 0f, 2.1f, 2.1f, U(19f), U(24.8f), 10, 0f, false);
        Crown(4.2f, U(24.6f), 0.9f, 20);
        m.Use(CastleStuff.Slate, Roof);
        Dome(3.9f, 1.9f, U(25.5f), U(30.2f), 16);
        Pillars(1.7f, 6, U(30.4f), 4f * Taller, 0.22f, 0.2f, false);
        Body();
        m.Drum(0f, 0f, 0.8f, 0.8f, U(30.2f), U(34.6f), 6, 0f, false);
        Crown(1.9f, U(34.4f), 0.6f, 12);
        m.Use(CastleStuff.Slate, Roof);
        m.Drum(0f, 0f, 1.7f, 0.18f, U(35f), U(41.6f), 8, 0f, true);
        m.Use(CastleStuff.Gilt, new Color32(222, 178, 80, 255));
        m.Drum(0f, 0f, 0.2f, 0.12f, U(41.4f), U(44.4f), 6);
        m.Drum(0f, 0f, 0.16f, 0.75f, U(42.5f), U(43.1f), 6, 0f, false);
        m.Drum(0f, 0f, 0.75f, 0.06f, U(43.1f), U(44.9f), 6, 0f, false);
    }

    void Pillars(float r, int many, float y, float high, float low, float top, bool doors)
    {
        for (int k = 0; k < many; k++)
        {
            float t = 360f * (k + 0.5f) / many;
            if (doors && k % 2 == 1) continue;
            Vector2 at = CastleMason.Round(r, t);
            m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
            m.Drum(at.x, at.y, low, top, y, y + high - 0.4f, 8, 22.5f, false);
            m.seen = CastleSeen.Close;
            m.Drum(at.x, at.y, low * 1.4f, low * 1.4f, y, y + 0.35f, 8, 22.5f, true);
            m.Drum(at.x, at.y, top, top * 1.8f, y + high - 0.5f, y + high, 8, 22.5f, false);
        }
    }

    void Crown(float r, float y, float high, int sides)
    {
        m.Use(CastleStuff.Ashlar, Trim);
        m.Ring(0f, 0f, r - 0.6f, r + 0.35f, y, y + high * 0.65f, sides, 0f, 0f, 360f, CastleMason.Side.Top);
        m.Ring(0f, 0f, r - 0.6f, r + 0.7f, y + high * 0.65f, y + high, sides);
    }

    void Dome(float low, float high, float y0, float y1, int sides)
    {
        const int cuts = 4;
        for (int k = 0; k < cuts; k++)
        {
            float a = k / (float)cuts, b = (k + 1f) / cuts;
            m.Drum(0f, 0f, R(a), R(b), Mathf.Lerp(y0, y1, a), Mathf.Lerp(y0, y1, b), sides, 0f, false);
        }

        float R(float t) => Mathf.Lerp(high, low, Mathf.Sqrt(Mathf.Max(0f, 1f - t * t)));
    }

    void Flying(float turn, float y)
    {
        var was = m.Within(0f, 0f, 0f, -turn);
        const float out_ = 13f, r = Well + 1f;
        Body();
        m.Cube(out_, y, 0f, 1.5f, 6.4f * Taller, 1.05f, CastleMason.Side.Under);
        m.Use(CastleStuff.Ashlar, Trim, CastleSeen.All);
        m.Cube(out_, y + 6.4f * Taller, 0f, 1.7f, 0.4f, 1.3f);
        m.Drum(out_, 0f, 0.62f, 0.05f, y + 6.8f * Taller, y + 10.4f * Taller, 4, 45f, false);
        for (int k = 0; k < 6; k++)
        {
            Vector2 a = On(k), b = On(k + 1);
            m.Eight(i => new Vector3((i & 1) == 0 ? b.x : a.x, ((i & 1) == 0 ? b.y : a.y) + ((i & 2) == 0 ? 0f : 0.85f), (i & 4) == 0 ? -0.3f : 0.3f), CastleMason.Side.Ends);
        }
        m.Set(was);

        Vector2 On(int k)
        {
            float t = k / 6f;
            return V(Mathf.Lerp(out_ - 0.5f, r - 0.7f, t), y + 4.6f * Taller + Mathf.Sin(t * Mathf.PI * 0.5f) * 4.6f * Taller);
        }
    }
}

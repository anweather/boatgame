using System.Collections.Generic;
using UnityEngine;

// The roof of the lord's house (#1824), a village to walk about in: steep slate roofs over the four corners with dormers, chimneys set with slate, turrets, a rail round it all, and the great lantern over the stair, whose arches fly in from eight sides.
public sealed partial class CastleHouse
{
    void RoofQuarter(int quarter)
    {
        const float y = Terrace, low = 9.6f, high = 26.4f;
        Body();
        var attic = new List<Vector2> { V(low, 15.6f), V(low, high), V(high - 3f, high), V(high, high - 3f), V(high, low), V(15.6f, low) };
        attic.Reverse();
        m.Slab(attic, y, y + 3.6f, false, false);
        for (int k = 0; k < attic.Count; k++) m.Moulding(attic[k], attic[(k + 1) % attic.Count], y + 3.3f, 0.45f, 0.4f);
        m.Use(CastleStuff.Slate, Roof);
        m.Pavilion(low - 0.3f, high + 0.3f, low - 0.3f, high + 0.3f, y + 3.7f, y + 14.6f, 6f, 6f);
        m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
        m.Box(low + 5.4f, high - 5.4f, y + 14.4f, y + 14.9f, low + 5.4f, high - 5.4f);
        foreach (var (x, z) in new[] { (low + 6f, low + 6f), (high - 6f, high - 6f), (low + 6f, high - 6f), (high - 6f, low + 6f) }) Finial(x, z, y + 14.8f, 1.7f);
        foreach (float at in new[] { 14.4f, 21f })
        {
            Set(high + 0.5f, y + 4.2f, at, -90f);
            Set(at, y + 4.2f, high + 0.5f, 0f);
        }
        Set(low - 0.5f, y + 4.2f, 20f, 90f);
        Set(20f, y + 4.2f, low - 0.5f, 180f);
        foreach (var (x, z, tall) in new[] { (11f, 24.6f, 19f), (24.6f, 11f, 18f), (24.4f, 24f, 20.5f), (13f, 13.4f, 21.5f), (17.8f, 26f, 17f), (26f, 17.8f, 17.6f) }) Chimney(x, z, y + 3.4f, y + tall);
        Turret(33.4f, 9.4f, y);
        Turret(9.4f, 33.4f, y);
        const float edge = 27.6f;
        m.Rail(V(Half - 0.3f, -edge), V(Half - 0.3f, edge), y, 1.15f, 0f, 0.4f);

        void Set(float x, float at, float z, float turn)
        {
            var was = m.Within(x, at, z, turn);
            Lucarne(1.15f, 3f, 2.4f);
            m.Set(was);
        }
    }

    void Chimney(float x, float z, float y0, float y1)
    {
        const float wide = 0.95f, deep = 0.7f;
        Body();
        m.Box(x - wide, x + wide, y0, y1, z - deep, z + deep, CastleMason.Side.Under);
        m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
        m.Cube(x, y1 - 0.2f, z, wide * 2f + 0.5f, 0.45f, deep * 2f + 0.5f);
        m.Cube(x, y1 - 1.9f, z, wide * 2f + 0.24f, 0.22f, deep * 2f + 0.24f);
        m.seen = CastleSeen.Close;
        m.Cube(x, y1 + 0.25f, z, wide * 1.5f, 0.8f, deep * 1.4f);
        for (float y = y1 - 4.4f; y > Mathf.Max(y0, y1 - 10f); y -= 2.4f)
        {
            m.Lozenge(V(x - wide, z - deep), V(x + wide, z - deep), wide, y, 1.1f, 1.7f, 0.04f);
            m.Lozenge(V(x + wide, z + deep), V(x - wide, z + deep), wide, y, 1.1f, 1.7f, 0.04f);
            m.Lozenge(V(x + wide, z - deep), V(x + wide, z + deep), deep, y, 0.8f, 1.7f, 0.04f);
            m.Lozenge(V(x - wide, z + deep), V(x - wide, z - deep), deep, y, 0.8f, 1.7f, 0.04f);
        }
    }

    void Turret(float x, float z, float y)
    {
        Body();
        m.Drum(x, z, 1.9f, 1.8f, y, y + 7.2f, 10, 0f, false);
        m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
        m.Drum(x, z, 1.8f, 2.35f, y + 6.8f, y + 7.5f, 10, 0f, true);
        m.Use(CastleStuff.Slate, new Color32(66, 72, 86, 255), CastleSeen.Close);
        for (int k = 0; k < 10; k += 2)
        {
            Vector2 a = V(x, z) + CastleMason.Round(1.9f, k * 36f), b = V(x, z) + CastleMason.Round(1.9f, (k + 1) * 36f);
            m.Lozenge(b, a, (b - a).magnitude * 0.5f, y + 2.6f, 0.8f, 2.2f, 0.06f);
        }
        m.Use(CastleStuff.Slate, Roof);
        m.Drum(x, z, 2.3f, 0f, y + 7.5f, y + 14f, 10, 0f, false);
        Finial(x, z, y + 13.7f, 1.4f);
    }

    void Lantern()
    {
        float y = Terrace;
        const float r = Well + 0.75f;
        Pillars(r, 20, y, 6.2f, 0.42f, 0.36f, true);
        Crown(r, y + 6.2f, 1.1f, 20);
        for (int k = 0; k < 8; k++) Flying(22.5f + k * 45f, y);
        Body();
        m.Ring(0f, 0f, r - 1.4f, r - 0.5f, y + 7.3f, y + 11.4f, 20);
        m.Use(CastleStuff.Glass, new Color32(60, 78, 92, 255), CastleSeen.Wide);
        for (int k = 0; k < 20; k += 2)
        {
            Vector2 a = CastleMason.Round(r - 0.46f, k * 18f + 3f), b = CastleMason.Round(r - 0.46f, k * 18f + 15f);
            m.Quad(Lift(a, y + 7.9f), Lift(a, y + 10.6f), Lift(b, y + 10.6f), Lift(b, y + 7.9f));
        }
        Crown(r - 0.7f, y + 11.4f, 0.8f, 20);
        m.Use(CastleStuff.Slate, Roof);
        Dome(r - 0.5f, 4.4f, y + 12.2f, y + 19f, 20);
        Pillars(3.9f, 10, y + 19.4f, 5.2f, 0.34f, 0.3f, false);
        Body();
        m.Drum(0f, 0f, 2.1f, 2.1f, y + 19f, y + 24.8f, 10, 0f, false);
        Crown(4.2f, y + 24.6f, 0.9f, 20);
        m.Use(CastleStuff.Slate, Roof);
        Dome(3.9f, 1.9f, y + 25.5f, y + 30.2f, 16);
        Pillars(1.7f, 6, y + 30.4f, 4f, 0.22f, 0.2f, false);
        Body();
        m.Drum(0f, 0f, 0.8f, 0.8f, y + 30.2f, y + 34.6f, 6, 0f, false);
        Crown(1.9f, y + 34.4f, 0.6f, 12);
        m.Use(CastleStuff.Slate, Roof);
        m.Drum(0f, 0f, 1.7f, 0.18f, y + 35f, y + 41.6f, 8, 0f, true);
        m.Use(CastleStuff.Gilt, new Color32(222, 178, 80, 255));
        m.Drum(0f, 0f, 0.2f, 0.12f, y + 41.4f, y + 44.4f, 6);
        m.Drum(0f, 0f, 0.16f, 0.75f, y + 42.5f, y + 43.1f, 6, 0f, false);
        m.Drum(0f, 0f, 0.75f, 0.06f, y + 43.1f, y + 44.9f, 6, 0f, false);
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
        m.Cube(out_, y, 0f, 1.3f, 6.4f, 0.95f, CastleMason.Side.Under);
        m.Use(CastleStuff.Ashlar, Trim, CastleSeen.All);
        m.Cube(out_, y + 6.4f, 0f, 1.7f, 0.4f, 1.3f);
        m.Drum(out_, 0f, 0.62f, 0.05f, y + 6.8f, y + 10.4f, 4, 45f, false);
        for (int k = 0; k < 6; k++)
        {
            Vector2 a = On(k), b = On(k + 1);
            m.Eight(i => new Vector3((i & 1) == 0 ? b.x : a.x, ((i & 1) == 0 ? b.y : a.y) + ((i & 2) == 0 ? 0f : 0.85f), (i & 4) == 0 ? -0.3f : 0.3f), CastleMason.Side.Ends);
        }
        m.Set(was);

        Vector2 On(int k)
        {
            float t = k / 6f;
            return V(Mathf.Lerp(out_ - 0.5f, r - 0.7f, t), y + 4.6f + Mathf.Sin(t * Mathf.PI * 0.5f) * 4.6f);
        }
    }
}

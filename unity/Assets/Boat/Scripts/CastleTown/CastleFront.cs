using System.Collections.Generic;
using UnityEngine;

// One outer face of a town house (#1824): its plaster or stone, the timbers on it, windows with shutters, and doors, laid flat on the face. The outside is to the right of the way from one end to the other.
public readonly struct CastleFront
{
    static readonly Color32 Dark = new(24, 22, 20, 255);

    readonly CastleMason m;
    readonly Vector2 from, way, outward;
    public readonly float length;

    public CastleFront(CastleMason m, Vector2 a, Vector2 b)
    {
        this.m = m;
        from = a;
        length = (b - a).magnitude;
        way = (b - a) / length;
        outward = new Vector2(way.y, -way.x);
    }

    public Vector3 P(float u, float y, float n)
    {
        Vector2 p = from + way * u + outward * n;
        return new Vector3(p.x, y, p.y);
    }

    void Lay(Vector3 a, Vector3 b, Vector3 c, Vector3 d) => m.Quad(d, c, b, a);

    public void Flat(float u0, float u1, float y0, float y1, float n = 0f) => Lay(P(u0, y0, n), P(u1, y0, n), P(u1, y1, n), P(u0, y1, n));

    public void Stick(float u0, float y0, float u1, float y1, float half, float n = 0.045f)
    {
        Vector2 along = new Vector2(u1 - u0, y1 - y0).normalized, side = new Vector2(-along.y, along.x) * half;
        Lay(P(u0 - side.x, y0 - side.y, n), P(u1 - side.x, y1 - side.y, n), P(u1 + side.x, y1 + side.y, n), P(u0 + side.x, y0 + side.y, n));
    }

    public void Proud(float u0, float u1, float y0, float y1, float n0, float n1)
    {
        Flat(u0, u1, y0, y1, n1);
        Lay(P(u0, y0, n0), P(u0, y0, n1), P(u0, y1, n1), P(u0, y1, n0));
        Lay(P(u1, y0, n1), P(u1, y0, n0), P(u1, y1, n0), P(u1, y1, n1));
        Lay(P(u0, y1, n1), P(u1, y1, n1), P(u1, y1, n0), P(u0, y1, n0));
        Lay(P(u0, y0, n0), P(u1, y0, n0), P(u1, y0, n1), P(u0, y0, n1));
    }

    public void Frame(float y0, float y1, Color32 timber, int pattern, int seed, IReadOnlyList<float> windows, float windowWide, float sill, float head)
    {
        bool was = m.solid;
        m.solid = false;
        m.Use(CastleStuff.Timber, timber, CastleSeen.Close);
        const float h = 0.085f;
        Stick(0f, y0 + h, length, y0 + h, h);
        Stick(0f, y1 - h, length, y1 - h, h);
        m.seen = CastleSeen.Close;
        int posts = Mathf.Max(2, Mathf.RoundToInt(length / 1.35f));
        for (int k = 0; k <= posts; k++)
        {
            float u = Mathf.Clamp(length * k / posts, h, length - h);
            bool cut = false;
            if (windows != null)
                foreach (float w in windows) cut |= Mathf.Abs(u - w) < windowWide * 0.5f + 0.12f;
            if (!cut) Stick(u, y0, u, y1, h);
            if (k == posts || length < 2.5f) continue;
            float v = Mathf.Clamp(length * (k + 1f) / posts, h, length - h), mid = (y0 + y1) * 0.5f;
            bool blind = true;
            if (windows != null)
                foreach (float w in windows) blind &= w < u - 0.2f || w > v + 0.2f;
            if (!blind) continue;
            float dice = Seeded.Unit(seed, k, pattern);
            if (pattern == 0 && (k == 0 || k == posts - 1)) Stick(k == 0 ? u : v, y0 + 0.1f, k == 0 ? v : u, y1 - 0.1f, h * 0.85f);
            else if (pattern == 1)
            {
                Stick(u, y0 + 0.1f, v, y1 - 0.1f, h * 0.8f);
                Stick(v, y0 + 0.1f, u, y1 - 0.1f, h * 0.8f, 0.05f);
            }
            else if (pattern == 2 && dice < 0.6f) Stick(u, mid, v, mid, h);
            else if (pattern == 3)
            {
                Stick(u, mid, (u + v) * 0.5f, y1 - 0.1f, h * 0.7f);
                Stick((u + v) * 0.5f, y1 - 0.1f, v, mid, h * 0.7f);
            }
        }
        if (windows != null)
            foreach (float w in windows)
            {
                Stick(w - windowWide * 0.5f - h, y0, w - windowWide * 0.5f - h, y1, h);
                Stick(w + windowWide * 0.5f + h, y0, w + windowWide * 0.5f + h, y1, h);
                Stick(w - windowWide * 0.5f, sill - h, w + windowWide * 0.5f, sill - h, h);
                Stick(w - windowWide * 0.5f, head + h, w + windowWide * 0.5f, head + h, h);
            }
        m.solid = was;
    }

    public void Window(float u, float y0, float y1, float wide, Color32 shutter, bool shutters, bool stone, bool box = false)
    {
        bool was = m.solid;
        m.solid = false;
        float half = wide * 0.5f;
        m.Use(CastleStuff.Glass, new Color32(58, 70, 78, 255), CastleSeen.Wide);
        Flat(u - half, u + half, y0, y1, 0.03f);
        m.Use(stone ? CastleStuff.Ashlar : CastleStuff.Timber, stone ? new Color32(214, 204, 184, 255) : new Color32(84, 62, 44, 255), CastleSeen.Near);
        float t = stone ? 0.07f : 0.03f;
        Flat(u - t, u + t, y0, y1, 0.06f);
        Flat(u - half, u + half, Mathf.Lerp(y0, y1, 0.62f) - t, Mathf.Lerp(y0, y1, 0.62f) + t, 0.065f);
        if (stone)
        {
            m.seen = CastleSeen.Close;
            Flat(u - half - 0.16f, u - half, y0, y1, 0.07f);
            Flat(u + half, u + half + 0.16f, y0, y1, 0.07f);
            Proud(u - half - 0.24f, u + half + 0.24f, y0 - 0.14f, y0, 0f, 0.14f);
            Proud(u - half - 0.22f, u + half + 0.22f, y1, y1 + 0.18f, 0f, 0.12f);
        }
        if (shutters)
        {
            m.Use(CastleStuff.Planks, shutter, CastleSeen.Close);
            Flat(u - half * 2f, u - half - 0.02f, y0, y1, 0.09f);
            Flat(u + half + 0.02f, u + half * 2f, y0, y1, 0.09f);
        }
        if (box)
        {
            m.Use(CastleStuff.Planks, new Color32(96, 72, 48, 255), CastleSeen.Near);
            Proud(u - half, u + half, y0 - 0.24f, y0 - 0.04f, 0.04f, 0.26f);
            m.Use(CastleStuff.Leaf, new Color32(142, 78, 74, 255), CastleSeen.Close);
            for (float v = u - half + 0.12f; v < u + half; v += 0.22f) m.Beam(P(v, y0 - 0.08f, 0.16f), P(v + 0.05f, y0 + 0.16f, 0.2f), 0.2f, 0.18f, CastleMason.Side.Back);
        }
        m.solid = was;
    }

    public void Door(float u, float y0, float wide, float high, Color32 leaf, bool stone)
    {
        bool was = m.solid;
        m.solid = false;
        float half = wide * 0.5f;
        m.Use(CastleStuff.Planks, leaf, CastleSeen.Wide);
        Flat(u - half, u + half, y0, y0 + high, 0.03f);
        m.Use(CastleStuff.Iron, Dark, CastleSeen.Near);
        foreach (float y in new[] { 0.3f, high - 0.4f }) Flat(u - half + 0.04f, u + half - 0.22f, y0 + y, y0 + y + 0.06f, 0.04f);
        Flat(u + half - 0.16f, u + half - 0.1f, y0 + 0.95f, y0 + 1.12f, 0.05f);
        m.Use(stone ? CastleStuff.Ashlar : CastleStuff.Timber, stone ? new Color32(214, 204, 184, 255) : new Color32(78, 58, 42, 255), CastleSeen.Close);
        Proud(u - half - 0.15f, u - half, y0, y0 + high, 0f, 0.1f);
        Proud(u + half, u + half + 0.15f, y0, y0 + high, 0f, 0.1f);
        Proud(u - half - 0.2f, u + half + 0.2f, y0 + high, y0 + high + 0.2f, 0f, 0.13f);
        m.solid = was;
        m.Use(CastleStuff.Ashlar, new Color32(158, 150, 132, 255), CastleSeen.Close);
        Threshold(u, half + 0.1f, y0);
    }

    public const float Tread = 0.27f, Riser = 0.19f, Sill = 0.38f, Landing = 0.85f, OutMost = 2.2f * Riser;

    float Down(float u, float y0, float n)
    {
        Vector3 at = m.At(P(u, y0, n));
        return at.y - m.ground(new Vector2(at.x, at.z));
    }

    public void Threshold(float u, float half, float y0)
    {
        float drop = m.ground == null ? 0f : Down(u, y0, Sill + Tread);
        if (drop > OutMost) Aside(u, half, y0);
        else Proud(u - half, u + half, y0 - 0.5f, y0, 0f, Sill);
        for (int k = 1; drop <= OutMost && k * Riser + 0.04f < drop; k++) Proud(u - half, u + half, y0 - drop - 0.3f, y0 - k * Riser, 0f, Sill + k * Tread);
    }

    void Aside(float u, float half, float y0)
    {
        int way = Down(u - half - 1f, y0, Landing * 0.5f) < Down(u + half + 1f, y0, Landing * 0.5f) ? -1 : 1;
        Proud(u - half, u + half, y0 - Down(u, y0, Landing) - 0.5f, y0, 0f, Landing);
        for (int k = 1; k < 14; k++)
        {
            float near = u + way * (half + (k - 1) * Tread), far = near + way * Tread, down = Down(far, y0, Landing * 0.5f);
            if (k * Riser + 0.04f > down) return;
            near -= way * 0.01f;
            Proud(Mathf.Min(near, far), Mathf.Max(near, far), y0 - down - 0.5f, y0 - k * Riser, 0f, Landing);
        }
    }
}

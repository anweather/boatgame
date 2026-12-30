using System.Collections.Generic;
using UnityEngine;

// Walls with openings, steep roofs, railings and mouldings for the castle town's mason (#1824): only the faces one can see are laid, and what is small is laid for near eyes alone.
public enum CastleHoleFill : byte { Open, Window, Tall, Door, Shutter, Slit }

public struct CastleHole
{
    public float mid, wide, sill, high;
    public bool arched, plain;
    public CastleHoleFill fill;

    public CastleHole(float mid, float wide, float sill, float high, CastleHoleFill fill = CastleHoleFill.Open, bool arched = false, bool plain = false)
    {
        this.mid = mid;
        this.wide = wide;
        this.sill = sill;
        this.high = high;
        this.fill = fill;
        this.arched = arched;
        this.plain = plain;
    }
}

public sealed partial class CastleMason
{
    public Color32 trim = new(214, 206, 188, 255), glass = new(52, 66, 78, 255), leaf = new(104, 74, 48, 255), lead = new(60, 62, 66, 255);
    public bool insideSeen = true;

    readonly struct WallLine
    {
        public readonly Vector2 from, way, left;
        public readonly float half;

        public WallLine(Vector2 a, Vector2 b, float thick)
        {
            from = a;
            way = (b - a).normalized;
            left = new Vector2(-way.y, way.x);
            half = thick * 0.5f;
        }

        public Vector3 P(float u, float y, float n)
        {
            Vector2 p = from + way * u + left * n;
            return new Vector3(p.x, y, p.y);
        }
    }

    public void Wall(Vector2 a, Vector2 b, float y0, float y1, float thick, IReadOnlyList<CastleHole> holes = null, Side open = Side.Under)
    {
        var w = new WallLine(a, b, thick);
        float length = (b - a).magnitude, at = 0f;
        Color32 body = tint;
        var of = stuff;
        var near = seen;
        if (holes != null)
            foreach (var h in holes)
            {
                Both(w, at, h.mid - h.wide * 0.5f, y0, y1);
                Opening(w, h, y0, y1);
                (stuff, tint, seen) = (of, body, near);
                at = h.mid + h.wide * 0.5f;
            }
        Both(w, at, length, y0, y1);
        if ((open & Side.Top) == 0) Quad(w.P(0f, y1, w.half), w.P(length, y1, w.half), w.P(length, y1, -w.half), w.P(0f, y1, -w.half));
        if ((open & Side.Left) == 0) Quad(w.P(0f, y0, w.half), w.P(0f, y1, w.half), w.P(0f, y1, -w.half), w.P(0f, y0, -w.half));
        if ((open & Side.Right) == 0) Quad(w.P(length, y0, -w.half), w.P(length, y1, -w.half), w.P(length, y1, w.half), w.P(length, y0, w.half));
    }

    void Both(WallLine w, float u, float v, float y0, float y1)
    {
        if (v - u < 0.005f || y1 - y0 < 0.005f) return;
        Quad(w.P(u, y0, -w.half), w.P(u, y1, -w.half), w.P(v, y1, -w.half), w.P(v, y0, -w.half));
        if (!insideSeen) return;
        Inner(w.P(v, y0, w.half), w.P(v, y1, w.half), w.P(u, y1, w.half), w.P(u, y0, w.half));
    }

    void Inner(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        bool was = indoors;
        indoors = indoors || insideDark;
        Quad(a, b, c, d);
        indoors = was;
    }

    public bool insideDark;

    void Opening(WallLine w, CastleHole h, float y0, float y1)
    {
        float u = h.mid - h.wide * 0.5f, v = h.mid + h.wide * 0.5f, low = y0 + h.sill, top = low + h.high, r = h.wide * 0.5f, spring = h.arched ? top - r : top;
        if (h.sill > 0.01f)
        {
            Both(w, u, v, y0, low);
            Quad(w.P(u, low, w.half), w.P(v, low, w.half), w.P(v, low, -w.half), w.P(u, low, -w.half));
        }
        Quad(w.P(u, low, -w.half), w.P(u, spring, -w.half), w.P(u, spring, w.half), w.P(u, low, w.half));
        Quad(w.P(v, low, w.half), w.P(v, spring, w.half), w.P(v, spring, -w.half), w.P(v, low, -w.half));
        int cuts = h.arched ? h.wide > 2.4f ? 8 : 6 : 1;
        Vector2 On(int k, float grow) => h.arched ? new Vector2(h.mid - (r + grow) * Mathf.Cos(Mathf.PI * k / cuts), spring + (r + grow) * Mathf.Sin(Mathf.PI * k / cuts)) : new Vector2(k == 0 ? u - grow : v + grow, top + grow);
        for (int k = 0; k < cuts; k++)
        {
            Vector2 p = On(k, 0f), q = On(k + 1, 0f);
            Quad(w.P(p.x, p.y, -w.half), w.P(p.x, y1, -w.half), w.P(q.x, y1, -w.half), w.P(q.x, q.y, -w.half));
            if (insideSeen) Inner(w.P(q.x, q.y, w.half), w.P(q.x, y1, w.half), w.P(p.x, y1, w.half), w.P(p.x, p.y, w.half));
            Quad(w.P(p.x, p.y, -w.half), w.P(q.x, q.y, -w.half), w.P(q.x, q.y, w.half), w.P(p.x, p.y, w.half));
        }
        if (!h.plain) Framed(w, h, low, spring, cuts, On);
        Filled(w, h, low, top, spring);
    }

    void Framed(WallLine w, CastleHole h, float low, float spring, int cuts, System.Func<int, float, Vector2> on)
    {
        const float proud = 0.09f;
        float broad = Mathf.Clamp(h.wide * 0.13f, 0.12f, 0.34f), n = -w.half - proud, u = h.mid - h.wide * 0.5f, v = h.mid + h.wide * 0.5f;
        (stuff, tint, seen) = (CastleStuff.Ashlar, trim, CastleSeen.Close);
        void Bar(float p, float q, float a, float b)
        {
            Quad(w.P(p, a, n), w.P(p, b, n), w.P(q, b, n), w.P(q, a, n));
            Quad(w.P(p, a, -w.half), w.P(p, b, -w.half), w.P(p, b, n), w.P(p, a, n));
            Quad(w.P(q, a, n), w.P(q, b, n), w.P(q, b, -w.half), w.P(q, a, -w.half));
            Quad(w.P(p, b, n), w.P(p, b, -w.half), w.P(q, b, -w.half), w.P(q, b, n));
        }
        Bar(u - broad, u, low, spring);
        Bar(v, v + broad, low, spring);
        if (h.sill > 0.01f) Bar(u - broad * 1.6f, v + broad * 1.6f, low - broad * 0.8f, low);
        for (int k = 0; k < cuts; k++)
        {
            Vector2 a = on(k, 0f), b = on(k + 1, 0f), c = on(k + 1, broad), d = on(k, broad);
            Quad(w.P(a.x, a.y, n), w.P(d.x, d.y, n), w.P(c.x, c.y, n), w.P(b.x, b.y, n));
            Quad(w.P(d.x, d.y, n), w.P(d.x, d.y, -w.half), w.P(c.x, c.y, -w.half), w.P(c.x, c.y, n));
        }
    }

    void Filled(WallLine w, CastleHole h, float low, float top, float spring)
    {
        if (h.fill == CastleHoleFill.Open) return;
        float u = h.mid - h.wide * 0.5f, v = h.mid + h.wide * 0.5f;
        bool was = solid;
        if (h.fill is CastleHoleFill.Window or CastleHoleFill.Tall or CastleHoleFill.Slit)
        {
            (stuff, tint, seen) = (h.fill == CastleHoleFill.Slit ? CastleStuff.Iron : CastleStuff.Glass, h.fill == CastleHoleFill.Slit ? new Color32(16, 15, 14, 255) : glass, CastleSeen.Wide);
            Quad(w.P(u, low, -0.04f), w.P(u, top, -0.04f), w.P(v, top, -0.04f), w.P(v, low, -0.04f));
            if (h.fill == CastleHoleFill.Slit) return;
            (stuff, tint, seen) = (CastleStuff.Ashlar, trim, CastleSeen.Close);
            float t = Mathf.Clamp(h.wide * 0.05f, 0.05f, 0.1f);
            Mullion(w, h.mid - t, h.mid + t, low, top);
            int bars = Mathf.Clamp(Mathf.RoundToInt((top - low) / 1.7f), 1, 3);
            for (int k = 1; k <= bars; k++)
            {
                float y = Mathf.Lerp(low, top, k / (bars + 1f));
                if (y < spring + 0.1f) Mullion(w, u, v, y - t, y + t);
            }
            return;
        }
        (stuff, tint, seen) = (CastleStuff.Planks, leaf, CastleSeen.Wide);
        if (h.fill == CastleHoleFill.Door)
        {
            Quad(w.P(u, low, 0f), w.P(u, top, 0f), w.P(v, top, 0f), w.P(v, low, 0f));
            (stuff, tint, seen) = (CastleStuff.Iron, new Color32(40, 38, 36, 255), CastleSeen.Near);
            foreach (float y in new[] { 0.35f, h.high * 0.62f }) Mullion(w, u + 0.05f, v - 0.12f, low + y, low + y + 0.07f);
            return;
        }
        solid = false;
        float half = h.wide * 0.5f;
        seen = CastleSeen.Close;
        foreach (var (p, q) in new[] { (u - half * 0.96f, u - 0.03f), (v + 0.03f, v + half * 0.96f) })
            Quad(w.P(p, low, -w.half - 0.06f), w.P(p, top, -w.half - 0.06f), w.P(q, top, -w.half - 0.06f), w.P(q, low, -w.half - 0.06f));
        solid = was;
        (stuff, tint, seen) = (CastleStuff.Glass, glass, CastleSeen.Wide);
        Quad(w.P(u, low, -0.02f), w.P(u, top, -0.02f), w.P(v, top, -0.02f), w.P(v, low, -0.02f));
        (stuff, tint, seen) = (CastleStuff.Timber, leaf, CastleSeen.Near);
        Mullion(w, h.mid - 0.03f, h.mid + 0.03f, low, top);
        Mullion(w, u, v, (low + top) * 0.5f - 0.03f, (low + top) * 0.5f + 0.03f);
    }

    void Mullion(WallLine w, float p, float q, float a, float b)
    {
        const float n = -0.12f;
        Quad(w.P(p, a, n), w.P(p, b, n), w.P(q, b, n), w.P(q, a, n));
        Quad(w.P(p, a, 0f), w.P(p, b, 0f), w.P(p, b, n), w.P(p, a, n));
        Quad(w.P(q, a, n), w.P(q, b, n), w.P(q, b, 0f), w.P(q, a, 0f));
    }

    public void Gable(float x0, float x1, float z0, float z1, float eave, float rise, float over, float thick, bool ridgeAhead, float hip = 0f)
    {
        float mid = ridgeAhead ? (x0 + x1) * 0.5f : (z0 + z1) * 0.5f, half = ridgeAhead ? (x1 - x0) * 0.5f : (z1 - z0) * 0.5f, a = (ridgeAhead ? z0 : x0) - over, b = (ridgeAhead ? z1 : x1) + over;
        float drop = over * rise / half, out_ = half + over;
        Vector3 P(float along, float side, float y) => ridgeAhead ? new Vector3(mid + side, y, along) : new Vector3(along, y, mid + side);
        for (int s = -1; s <= 1; s += 2)
        {
            Vector3 e0 = P(a, s * out_, eave - drop), e1 = P(b, s * out_, eave - drop), r0 = P(a + hip, 0f, eave + rise), r1 = P(b - hip, 0f, eave + rise), down = Vector3.up * -thick;
            bool turn = s > 0 != ridgeAhead;
            Facing(e0, r0, r1, e1, turn);
            Facing(e0 + down, e1 + down, r1 + down, r0 + down, turn);
            Facing(e0 + down, e0, e1, e1 + down, turn);
            Facing(e0, e0 + down, r0 + down, r0, turn);
            Facing(e1 + down, e1, r1, r1 + down, turn);
            if (hip <= 0f) continue;
            Vector3 o0 = s < 0 ? e0 : e1, o1 = s < 0 ? P(a, out_, eave - drop) : P(b, -out_, eave - drop), o = s < 0 ? r0 : r1;
            if (ridgeAhead) Three(o0, o, o1);
            else Three(o1, o, o0);
        }
    }

    void Facing(Vector3 a, Vector3 b, Vector3 c, Vector3 d, bool turned)
    {
        if (turned) Quad(d, c, b, a);
        else Quad(a, b, c, d);
    }

    public void GableEnd(float x0, float x1, float y, float rise, float z, bool front)
    {
        Vector3 a = new(x0, y, z), b = new((x0 + x1) * 0.5f, y + rise, z), c = new(x1, y, z);
        if (front) Three(c, b, a);
        else Three(a, b, c);
    }

    public void Pavilion(float x0, float x1, float z0, float z1, float y0, float y1, float inX, float inZ, bool cap = true)
    {
        Vector3 P(int k) => new((k & 1) == 0 ? x0 + ((k & 2) == 0 ? 0f : inX) : x1 - ((k & 2) == 0 ? 0f : inX), (k & 2) == 0 ? y0 : y1, (k & 4) == 0 ? z0 + ((k & 2) == 0 ? 0f : inZ) : z1 - ((k & 2) == 0 ? 0f : inZ));
        Eight(P, Side.Under | (cap ? Side.None : Side.Top));
    }

    public void Rail(Vector2 a, Vector2 b, float y, float high = 1.05f, float rise = 0f, float each = 0.34f)
    {
        var w = new WallLine(a, b, 0.2f);
        float length = (b - a).magnitude;
        int many = Mathf.Max(1, Mathf.RoundToInt(length / each));
        var near = seen;
        (stuff, tint) = (CastleStuff.Ashlar, trim);
        float Y(float u) => y + rise * u / length;
        void Bar(float low, float top, float n, CastleSeen when)
        {
            seen = when;
            Vector3 P(int k) => w.P((k & 1) == 0 ? 0f : length, Y((k & 1) == 0 ? 0f : length) + ((k & 2) == 0 ? low : top), (k & 4) == 0 ? -n : n);
            Eight(P, Side.Ends);
        }
        Bar(0f, 0.12f, 0.11f, CastleSeen.Close);
        Bar(high - 0.14f, high, 0.13f, CastleSeen.Close);
        Bar(0f, high, 0.08f, CastleSeen.Far);
        solid = false;
        seen = CastleSeen.Mid;
        Quad(w.P(0f, Y(0f) + 0.12f, 0f), w.P(0f, Y(0f) + high - 0.14f, 0f), w.P(length, Y(length) + high - 0.14f, 0f), w.P(length, Y(length) + 0.12f, 0f));
        solid = true;
        seen = CastleSeen.Near;
        for (int k = 0; k < many; k++)
        {
            float u = (k + 0.5f) * length / many, low = Y(u) + 0.12f, top = Y(u) + high - 0.14f, belly = Mathf.Lerp(low, top, 0.35f);
            Baluster(w, u, low, belly, 0.045f, 0.075f);
            Baluster(w, u, belly, top, 0.075f, 0.035f);
        }
        seen = near;
    }

    void Baluster(WallLine w, float u, float y0, float y1, float r0, float r1)
    {
        for (int k = 0; k < 4; k++)
        {
            Vector2 a = Round(1f, 90f * k), b = Round(1f, 90f * k + 90f);
            Quad(w.P(u + a.x * r0, y0, a.y * r0), w.P(u + a.x * r1, y1, a.y * r1), w.P(u + b.x * r1, y1, b.y * r1), w.P(u + b.x * r0, y0, b.y * r0));
        }
    }

    public void Moulding(Vector2 a, Vector2 b, float y, float high, float proud, CastleSeen when = CastleSeen.Wide)
    {
        var w = new WallLine(a, b, 0f);
        float length = (b - a).magnitude;
        (stuff, tint, seen) = (CastleStuff.Ashlar, trim, when);
        Vector3 P(float u, float yy, float n) => w.P(u, yy, -n);
        Quad(P(0f, y, proud * 0.45f), P(0f, y + high * 0.6f, proud), P(length, y + high * 0.6f, proud), P(length, y, proud * 0.45f));
        Quad(P(0f, y + high * 0.6f, proud), P(0f, y + high, proud), P(length, y + high, proud), P(length, y + high * 0.6f, proud));
        Quad(P(0f, y + high, proud), P(0f, y + high, 0f), P(length, y + high, 0f), P(length, y + high, proud));
        Quad(P(length, y, 0f), P(0f, y, 0f), P(0f, y, proud * 0.45f), P(length, y, proud * 0.45f));
    }

    public void Lozenge(Vector2 a, Vector2 b, float along, float y, float wide, float high, float proud, CastleSeen when = CastleSeen.Close)
    {
        var w = new WallLine(a, b, 0f);
        (stuff, tint, seen) = (CastleStuff.Slate, new Color32(74, 77, 84, 255), when);
        Quad(w.P(along, y, -proud), w.P(along - wide * 0.5f, y + high * 0.5f, -proud), w.P(along, y + high, -proud), w.P(along + wide * 0.5f, y + high * 0.5f, -proud));
    }
}

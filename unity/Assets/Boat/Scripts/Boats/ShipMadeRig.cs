using System;
using System.Collections.Generic;
using UnityEngine;

// The rig of the ship made as a home (ShipMade): her three masts with their caps and bands, stays and backstays, the plan's rope ladders with their deadeyes, the crow's nest of staves and hoops with a rail to lean on, the pole over the bow, her long pennant; each mast's yards with blocks, lifts and foot ropes; her sails cut on the outline the game's own cloth is hung on (SailShape.ShipHang), a course and a topsail a mast, sewn of cloths of different ages, patched, reef points hanging, the crew's mark (a greylag crossing the sun) on the main course; or furled along their yards. What turns with the brace is laid square, as the look turns it.
public static class ShipMadeRig
{
    const string Mast = CityLooks.Pole, Beam = CityLooks.ShipBeam, Tar = CityLooks.ShipTar, Canvas = CityLooks.ShipCanvas, Old = CityLooks.ShipCanvasOld, Tan = CityLooks.TanSail, Orange = CityLooks.BillOrange, Rope = CityLooks.Rope;
    public const float Truck = 0.12f;

    public static float YardZ(ShipPlan.Mast m) => m.z + m.diameter * 0.5f + m.diameter * 0.225f;

    public static void Standing(ShipWright w, ShipDress d, ShipPlan.Mast m)
    {
        float split = m.yards[1].high - 1.2f, topZ = m.z - m.diameter * 0.6f;
        w.Spar(Mast, new Vector3(0f, m.Deck - 0.05f, m.z), new Vector3(0f, split + 1.6f, m.z), m.diameter, m.diameter * 0.82f, 12);
        w.Spar(Mast, new Vector3(0f, split, topZ), new Vector3(0f, m.truck, topZ), m.diameter * 0.6f, m.diameter * 0.32f, 9);
        for (float y = m.Deck + 2.4f; y < split - 0.4f; y += 1.7f) w.Band(new Vector3(0f, y, m.z), Vector3.up, m.diameter * 0.47f, 0.035f, 1);
        w.Box(Tar, new Vector3(0f, split + 1.6f, m.z - m.diameter * 0.3f), new Vector3(m.diameter * 1.3f, 0.2f, m.diameter * 2.2f));
        w.Box(Tar, new Vector3(0f, split + 0.1f, m.z - m.diameter * 0.3f), new Vector3(1.5f, 0.12f, 0.9f));
        w.Spar(Orange, new Vector3(0f, m.truck, topZ), new Vector3(0f, m.truck + 0.14f, topZ), 0.26f, 0.2f, 8);
        Wedges(w, m);
        foreach (var l in ShipPlan.Ladders) if (l.mast == m) Ladder(w, l);
        if (m == ShipPlan.MainMast) Nest(w, d);
    }

    static void Wedges(ShipWright w, ShipPlan.Mast m)
    {
        float h = ShipParts.CollarHalf(m.diameter);
        w.Spar(Tar, new Vector3(0f, m.Deck - 0.02f, m.z), new Vector3(0f, m.Deck + 0.13f, m.z), h * 1.95f, h * 1.75f, 12);
    }

    public static IEnumerable<(string name, int[] heldBy, Action<ShipWright> lay)> Stays()
    {
        ShipPlan.Mast main = ShipPlan.Masts[0], fore = ShipPlan.Masts[1], mizzen = ShipPlan.Masts[2];
        Vector3 Head(ShipPlan.Mast m, float share) => new(0f, Mathf.Lerp(m.yards[0].high, m.truck, share), m.z);
        Vector3 tip = ShipPlan.BowspritTip, heel = ShipPlan.BowspritHeel;
        yield return ("stays to the pole", new[] { fore.index }, w =>
        {
            w.Rope(Head(fore, 0.95f), Vector3.Lerp(heel, tip, 0.96f), 0.1f, 0.04f, 3);
            w.Rope(Head(fore, 0.4f), Vector3.Lerp(heel, tip, 0.62f), 0.1f, 0.055f, 3);
        });
        yield return ("stay main to fore", new[] { main.index, fore.index }, w => w.Rope(Head(main, 0.92f), Head(fore, 0.45f), 0.12f, 0.045f, 3));
        yield return ("stay mizzen to main", new[] { mizzen.index, main.index }, w => w.Rope(Head(mizzen, 0.92f), Head(main, 0.35f), 0.12f, 0.04f, 3));
        foreach (var m in ShipPlan.Masts)
            yield return ($"backstays {m.index}", new[] { m.index }, w =>
            {
                foreach (float s in new[] { -1f, 1f })
                {
                    float z = m == mizzen ? -9.3f : m.z + m.shrouds - 1.25f;
                    var foot = new Vector3(s * (ShipParts.Half(z) + 0.02f), ShipParts.SideTop(z) + 0.05f, z);
                    w.Rope(foot, Head(m, 0.85f), 0f, 0.032f);
                    Deadeye(w, foot + (Head(m, 0.85f) - foot).normalized * 0.35f, s);
                }
            });
    }

    static void Deadeye(ShipWright w, Vector3 at, float side)
    {
        w.g.Tube(new[] { at - Vector3.right * 0.04f, at + Vector3.right * 0.04f }, _ => 0.085f, 8, (_, _) => CityLooks.Soot);
    }

    static void Ladder(ShipWright w, ShipPlan.Ladder l)
    {
        var foot = new Vector3(l.foot.x, ShipParts.RailTop(l.foot.z), l.foot.z);
        var along = l.head - foot;
        var across = Vector3.Cross(along, Vector3.up).normalized;
        if (across.sqrMagnitude < 0.5f) across = Vector3.forward;
        var half = across * (ShipParts.LadderWide * 0.5f);
        foreach (float s in new[] { -1f, 1f })
        {
            w.Rope(foot + half * s, l.head + half * s, 0f, ShipParts.RopeThick);
            var low = new Vector3(foot.x + l.side * 0.1f, ShipParts.SideTop(foot.z) - 0.02f, foot.z) + half * s;
            w.Rope(low, foot + half * s + along.normalized * 0.5f, 0f, 0.05f);
            Deadeye(w, low + Vector3.up * 0.12f, l.side);
            Deadeye(w, foot + half * s + along.normalized * 0.12f, l.side);
        }
        int rungs = Mathf.FloorToInt(along.magnitude / ShipParts.RungEvery);
        for (int k = 1; k < rungs; k++)
        {
            var at = foot + along * (k / (float)rungs);
            w.Rope(at - half * 1.12f, at + half * 1.12f, 0.015f, ShipParts.RungThick, 1, k % 7 == 3 ? CityLooks.OldRope : Rope, 3);
        }
    }

    static void Nest(ShipWright w, ShipDress d)
    {
        var m = ShipPlan.MainMast;
        float r = ShipPlan.NestRadius, y = ShipPlan.NestFloor;
        var c = new Vector3(0f, y, m.z);
        const int boards = 9;
        for (int k = 0; k < boards; k++)
        {
            float x0 = Mathf.Lerp(-r, r, k / (float)boards) + 0.008f, x1 = Mathf.Lerp(-r, r, (k + 1f) / boards) - 0.008f;
            float a0 = Mathf.Sqrt(Mathf.Max(0f, r * r - x0 * x0)), a1 = Mathf.Sqrt(Mathf.Max(0f, r * r - x1 * x1));
            foreach (bool up in new[] { true, false })
                w.Flat(k % 3 == 1 ? CityLooks.ShipTrodden : CityLooks.ShipBoard, c + new Vector3(x0, up ? 0f : -0.07f, -a0), c + new Vector3(x0, up ? 0f : -0.07f, a0), c + new Vector3(x1, up ? 0f : -0.07f, a1), c + new Vector3(x1, up ? 0f : -0.07f, -a1), up ? Vector3.up : Vector3.down, k + 60);
        }
        foreach (float x in new[] { -0.5f, 0.5f }) w.Box(Tar, c + new Vector3(x, -0.17f, 0f), new Vector3(0.14f, 0.16f, r * 2f - 0.15f));
        var gaps = new List<float>();
        foreach (var l in ShipPlan.Ladders) if (l.mast == m) gaps.Add(Mathf.Atan2(l.head.z - m.z, l.head.x) * Mathf.Rad2Deg);
        bool Open(float a)
        {
            foreach (float g in gaps) if (Mathf.Abs(Mathf.DeltaAngle(a, g)) < 0.45f / r * Mathf.Rad2Deg) return true;
            return false;
        }
        const int round = 32;
        Vector3 On(int k, float up, float wave = 0f)
        {
            float a = 2f * Mathf.PI * k / round, q = r - 0.03f + 0.1f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(up)) + wave;
            return c + new Vector3(Mathf.Cos(a) * q, up, Mathf.Sin(a) * q);
        }
        int start = 0;
        while (start < round && !Open(start * 360f / round)) start++;
        var run = new List<int>();
        void Flush()
        {
            if (run.Count < 3)
            {
                run.Clear();
                return;
            }
            float Wide(float up) => r - 0.02f + 0.09f * Mathf.Clamp01(up / ShipPlan.Rail);
            Vector3 At(float k, float up, float out_)
            {
                float a = 2f * Mathf.PI * k / round, q = Wide(up) + out_;
                return c + new Vector3(Mathf.Cos(a) * q, up, Mathf.Sin(a) * q);
            }
            float first = run[0] - 0.5f, last = run[^1] + 0.5f;
            int staves = Mathf.RoundToInt((last - first) * 1.15f);
            for (int n = 0; n < staves; n++)
            {
                float k = Mathf.Lerp(first, last, (n + 0.5f) / staves), foot = -0.12f - 0.05f * ShipWright.U(n + run[0], 61);
                w.Timber(CityLooks.DeckWood, At(k, foot, 0.006f * (n % 2)), At(k, ShipPlan.Rail - 0.03f, 0.006f * (n % 2)), 2f * Mathf.PI * r / round * (last - first) / staves - 0.004f, 0.034f, At(k, 0f, 1f) - At(k, 0f, 0f), false);
            }
            var ring = run.ConvertAll(k => (float)k);
            ring[0] = first;
            ring[^1] = last;
            foreach (float up in new[] { 0.16f, 0.68f })
                w.g.Sheet(ring.Count - 1, up > 0.5f ? 2 : 1, (i, j) => At(ring[i], up + (j == 0 ? -0.032f : 0.032f), j == 2 ? 0.01f : 0.034f), (_, _) => CityLooks.Soot);
            w.Bent(CityLooks.DeckWoodTrod, ring.ConvertAll(k => At(k, ShipPlan.Rail - 0.01f, 0.01f)), _ => 0.15f, _ => 0.05f, Vector3.up);
            for (int n = 1; n < 4; n++)
            {
                float k = Mathf.Lerp(first, last, n / 4f);
                var way = (At(k + 0.1f, 0f, 0f) - At(k - 0.1f, 0f, 0f)).normalized;
                for (int turn = -1; turn <= 1; turn++) Served(w, At(k, ShipPlan.Rail - 0.01f, 0.01f) + way * (0.03f * turn), way);
            }
            run.Clear();
        }
        for (int i = 1; i <= round; i++)
        {
            int k = start + i;
            if (Open(k * 360f / round)) Flush();
            else run.Add(k);
        }
        Flush();
        w.Bent(Tar, new List<int>(System.Linq.Enumerable.Range(0, round + 1)).ConvertAll(k => On(k, -0.1f, -0.06f)), _ => 0.06f, _ => 0.1f, Vector3.up, false);
        for (int k = 0; k < 7; k++)
        {
            float a = 2f * Mathf.PI * k / 7f + 0.2f;
            w.Rope(c + new Vector3(Mathf.Cos(a) * (r - 0.05f), -0.1f, Mathf.Sin(a) * (r - 0.05f)), new Vector3(Mathf.Cos(a) * m.diameter * 0.48f, y - 1.5f, m.z + Mathf.Sin(a) * m.diameter * 0.48f), 0f, 0.04f);
        }
        w.Lantern(c + new Vector3(0f, 1.15f, m.diameter * 0.5f + 0.28f), 0.05f, 0.12f);
        w.Timber(Beam, c + new Vector3(0f, 1.18f, m.diameter * 0.4f), c + new Vector3(0f, 1.18f, m.diameter * 0.5f + 0.33f), 0.05f, 0.05f, Vector3.up);
    }

    static void Served(ShipWright w, Vector3 at, Vector3 way)
    {
        var side = Vector3.Cross(Vector3.up, way).normalized;
        const float x = 0.085f, y = 0.034f, thick = 0.03f;
        var corners = new[] { new Vector2(-x, -y), new Vector2(-x, y), new Vector2(x, y), new Vector2(x, -y), new Vector2(-x, -y) };
        w.Hawser(System.Array.ConvertAll(corners, p => at + side * p.x + Vector3.up * p.y), thick * 0.5f, 3, false);
    }

    public static void Pole(ShipWright w)
    {
        Vector3 a = ShipPlan.BowspritHeel, b = ShipPlan.BowspritTip;
        foreach (float s in new[] { -1f, 1f }) w.Rope(Vector3.Lerp(a, b, 0.8f), new Vector3(s * 0.72f, 1.2f, 13.25f), 0f, 0.04f, 1, CityLooks.OldRope);
        w.Spar(Mast, new[] { a, Vector3.Lerp(a, b, 0.4f), Vector3.Lerp(a, b, 0.8f), b }, t => ShipPlan.BowspritDiameter * 0.5f * (1f - 0.45f * t * t), 10);
        w.Box(Tar, a + new Vector3(0f, -0.12f, 0.1f), new Vector3(0.55f, 0.4f, 0.4f));
        for (int k = 0; k < 3; k++) w.Band(Vector3.Lerp(a, b, 0.17f + 0.02f * k), (b - a).normalized, 0.2f, 0.04f, k);
        for (int k = 0; k < 3; k++) w.Band(Vector3.Lerp(a, b, 0.6f + 0.012f * k), (b - a).normalized, 0.17f, 0.035f, k);
        w.Spar(Orange, Vector3.Lerp(a, b, 0.985f), Vector3.Lerp(a, b, 1.01f), 0.23f, 0.2f, 8);
        foreach (float s in new[] { -1f, 1f }) w.Net(Vector3.Lerp(a, b, 0.24f) + Vector3.right * s * 0.1f, Vector3.Lerp(a, b, 0.6f) + Vector3.right * s * 0.1f, Vector3.Lerp(a, b, 0.52f) + new Vector3(s * 0.8f, -0.12f, 0f), new Vector3(s * 0.75f, 2.0f, 13.5f), 0.12f, 0.62f);
    }

    public static readonly Vector3 PennantWay = new Vector3(0.55f, 0.02f, 0.83f).normalized;

    public static Vector3 PennantFrom(ShipPlan.Mast m) => new(0f, m.truck - 0.35f, m.z - m.diameter * 0.6f);

    public static void Pennant(ShipWright w, ShipPlan.Mast m)
    {
        float long_ = m.index == 0 ? 4.6f : 1.7f, high = m.index == 0 ? 0.62f : 0.42f;
        var from = PennantFrom(m) + Vector3.right * 0.05f;
        var way = PennantWay;
        var side = Vector3.Cross(Vector3.up, way).normalized;
        int along = m.index == 0 ? 18 : 8;
        Vector3 P(int i, int j)
        {
            float t = i / (float)along, half = high * 0.5f * (1f - 0.86f * t);
            return from + way * (long_ * t) + side * (0.3f * t * Mathf.Sin(7f * t + 0.6f)) + Vector3.up * ((j * 2f - 1f) * half - 0.35f * t * t);
        }
        w.g.Leaf(along, 1, P, m.index == 0 ? CityLooks.SunMark : CityLooks.ShipCanvas);
    }

    public static void Yards(ShipWright w, ShipDress d, ShipPlan.Mast m)
    {
        float z = YardZ(m);
        for (int y = 0; y < 2; y++)
        {
            var (high, long_) = m.yards[y];
            float thick = m.diameter * 0.45f, half = long_ * 0.5f;
            var mid = new Vector3(0f, high, z);
            w.Spar(Mast, new[] { mid - Vector3.right * half, mid - Vector3.right * half * 0.45f, mid + Vector3.right * half * 0.45f, mid + Vector3.right * half }, t => thick * 0.5f * (t is < 0.1f or > 0.9f ? 0.5f : 1f), 8);
            foreach (float s in new[] { -1f, 1f })
            {
                w.Band(mid + Vector3.right * s * (half - 0.25f), Vector3.right, thick * 0.36f, 0.03f, y);
                w.Band(mid + Vector3.right * s * (m.diameter * 0.5f + 0.12f), Vector3.right, thick * 0.52f, 0.04f, y);
                Block(w, mid + new Vector3(s * (half - 0.3f), -thick * 0.5f - 0.1f, -0.05f));
                w.Rope(mid + Vector3.right * s * (half - 0.2f), new Vector3(0f, high + (y == 0 ? 2.6f : 1.7f), m.z), 0.05f, 0.025f);
                w.Rope(mid + new Vector3(s * (half - 0.35f), -0.05f, -0.05f), mid + new Vector3(s * 0.5f, -0.05f, -0.1f), 0.42f, 0.022f, 6);
                if (d.Built(ShipStage.SailsAndName) && y == 0 && d.sailsSet) w.Rope(mid + new Vector3(s * half * 0.55f, thick * 0.4f, 0f), mid + new Vector3(s * half * 0.55f, -1.4f, -0.16f), 0f, 0.016f);
            }
            for (int k = 0; k < 2; k++) w.Band(new Vector3(0f, high - 0.06f + 0.1f * k, m.z), Vector3.up, m.diameter * 0.56f, 0.035f, k);
        }
    }

    static void Block(ShipWright w, Vector3 at)
    {
        w.g.Tube(new[] { at + Vector3.up * 0.1f, at, at - Vector3.up * 0.13f }, t => t is > 0.2f and < 0.8f ? 0.075f : 0.035f, 6, (_, _) => CityLooks.ShipBeam);
    }

    public sealed class Cloth
    {
        public const int Down = 7;
        public float top, foot, belly, roach, headHalf, footHalf, z;
        public int Panels => Mathf.RoundToInt(footHalf * 2f / 0.95f);
        public Func<float, float> clear;

        public float HalfAt(float t) => Mathf.Lerp(headHalf, footHalf, t) * (1f - 0.035f * Mathf.Sin(Mathf.PI * t));

        public Vector3 At(float x, float t)
        {
            float half = HalfAt(t), u = Mathf.Clamp(x / half, -1.2f, 1.2f), a = Mathf.Min(1f, Mathf.Abs(u));
            float y = Mathf.Lerp(top, foot + roach * (1f - a * a), t);
            float full = Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.8f) * 0.86f) * (1f - Mathf.Pow(a, 2.4f)) + 0.12f * t * (1f - a);
            return new Vector3(x, y, z + clear(y) + belly * full);
        }

        public Vector3 Node(int half, int row)
        {
            float t = row / (float)Down;
            return At((half / (float)Panels - 1f) * HalfAt(t), t) + Vector3.forward * (half % 2 == 1 ? 0.025f * Mathf.Sin(Mathf.PI * t) : 0f);
        }

        public Vector3 Drawn(float across, float t)
        {
            float u = Mathf.Clamp((across + 1f) * Panels, 0f, 2f * Panels - 0.001f), v = Mathf.Clamp01(t) * Down;
            int i = (int)u, j = Mathf.Min(Down - 1, (int)v);
            return Vector3.Lerp(Vector3.Lerp(Node(i, j), Node(i + 1, j), u - i), Vector3.Lerp(Node(i, j + 1), Node(i + 1, j + 1), u - i), v - j);
        }

        public Vector3 Metres(float x, float down)
        {
            float t = Mathf.Clamp01(down / (top - foot));
            return Drawn(x / HalfAt(t), t);
        }

        public Vector3 Facing(int half, int row)
        {
            var n = Vector3.Cross(Node(Mathf.Min(2 * Panels, half + 1), row) - Node(Mathf.Max(0, half - 1), row), Node(half, Mathf.Min(Down, row + 1)) - Node(half, Mathf.Max(0, row - 1))).normalized;
            return n.z < 0f ? -n : n;
        }
    }

    public static Cloth[] Cloths(ShipPlan.Mast m)
    {
        var h = SailShape.ShipHang(new SailShape.Hang(), m, 1f, m.diameter * 0.225f);
        float Clear(float y)
        {
            for (int j = 1; j <= SailShape.Up; j++)
                if (h.y[j] >= y) return Mathf.Lerp(h.clear[j - 1], h.clear[j], Mathf.InverseLerp(h.y[j - 1], h.y[j], y));
            return h.clear[SailShape.Up];
        }
        var (courseHigh, course) = m.yards[0];
        var (topHigh, top) = m.yards[1];
        float under = m.diameter * 0.26f;
        return new[]
        {
            new Cloth { top = courseHigh - under, foot = SailShape.ShipFoot(m), headHalf = course * 0.46f, footHalf = course * 0.48f, belly = course * 0.13f, roach = 0.75f, z = m.z, clear = Clear },
            new Cloth { top = topHigh - under, foot = courseHigh + 0.28f, headHalf = top * 0.45f, footHalf = course * 0.45f, belly = top * 0.15f, roach = m.index == 0 ? 2.35f : 0.95f, z = m.z, clear = Clear },
        };
    }

    public static string Tone(ShipDress d, ShipPlan.Mast m, int sail, int panel)
    {
        float u = ShipWright.U(m.index * 40 + sail * 20 + panel, 21);
        if (m.index == 2 && sail == 0) return d.Worn && u < 0.2f ? Old : Tan;
        if (!d.Worn) return Canvas;
        return u < 0.42f ? Old : u < 0.5f ? CityLooks.OldSail : Canvas;
    }

    public static void Set(ShipWright w, ShipDress d, ShipPlan.Mast m)
    {
        var cloths = Cloths(m);
        for (int s = 0; s < 2; s++)
        {
            var c = cloths[s];
            int panels = c.Panels, down = Cloth.Down;
            var plain = Vector2.one * 0.5f;
            for (int i = 0; i < panels * 2; i++)
                for (int j = 0; j < down; j++)
                {
                    string look = j == 0 || (j == 3 && s == 0) ? Old : Tone(d, m, s, i / 2);
                    Vector3 a = c.Node(i, j), b = c.Node(i + 1, j), e = c.Node(i + 1, j + 1), g = c.Node(i, j + 1), na = c.Facing(i, j), nb = c.Facing(i + 1, j), ne = c.Facing(i + 1, j + 1), ng = c.Facing(i, j + 1);
                    w.Quad(look, a, b, e, g, plain, plain, plain, plain, Vector3.forward, na, nb, ne, ng);
                    w.Quad(look, a, b, e, g, plain, plain, plain, plain, Vector3.back, -na, -nb, -ne, -ng);
                }
            for (int p = 1; p < panels; p++)
                foreach (float lift in new[] { 0.012f, -0.012f })
                    for (int j = 0; j < down; j++)
                    {
                        Vector3 out_ = Vector3.forward * lift, a = c.Node(p * 2, j) + out_, b = c.Node(p * 2, j + 1) + out_, half = Vector3.right * 0.02f;
                        w.Flat(CityLooks.OldSail, a - half, b - half, b + half, a + half, Vector3.forward * lift);
                    }
            foreach (float side in new[] { -1f, 1f })
            {
                var leech = new List<Vector3>();
                for (int j = 0; j <= 6; j++) leech.Add(c.At(side * c.HalfAt(j / 6f), j / 6f));
                w.g.Tube(leech, _ => 0.03f, 4, (_, _) => Rope, null, false);
            }
            var foot = new List<Vector3>();
            for (int i = 0; i <= 14; i++) foot.Add(c.At((2f * i / 14f - 1f) * c.HalfAt(1f), 1f));
            w.g.Tube(foot, _ => 0.03f, 4, (_, _) => Rope, null, false);
            for (int k = 0; k < panels; k++)
            {
                float x = (2f * (k + 0.5f) / panels - 1f) * c.HalfAt(0f);
                if (k % 2 == 0) w.Band(new Vector3(x, c.top + 0.1f, YardZ(m)), Vector3.right, m.diameter * 0.24f, 0.022f, k);
                if (s != 0) continue;
                float xr = (2f * (k + 0.5f) / panels - 1f) * c.HalfAt(0.36f);
                foreach (float off in new[] { -0.05f, 0.05f })
                {
                    var p = c.At(xr, 0.36f) + Vector3.forward * off;
                    w.Rope(p, p + new Vector3(0.06f, -0.45f, Mathf.Sign(off) * 0.05f), 0f, 0.018f, 1, null, 3);
                }
            }
            if (d.Worn) Patches(w, m, s, c, c.Metres);
        }
        if (m.index == 1) Mark(w, cloths[0].Metres, MarkAt(1).middle, MarkAt(1).round);
        if (m.index == 2) Mark(w, cloths[1].Metres, MarkAt(2).middle, MarkAt(2).round);
    }

    public static (int cloth, Vector2 middle, float round) MarkAt(int mast) => mast switch
    {
        1 => (0, new Vector2(0f, 2.55f), 1.75f),
        2 => (1, new Vector2(0f, 2.75f), 1.5f),
        _ => (-1, Vector2.zero, 0f),
    };

    public static void Patches(ShipWright w, ShipPlan.Mast m, int s, Cloth c, Func<float, float, Vector3> on)
    {
        int n = s == 0 ? 4 : 2;
        for (int k = 0; k < n; k++)
        {
            int key = m.index * 100 + s * 30 + k;
            float tall = c.top - c.foot, x = (2f * ShipWright.U(key, 41) - 1f) * c.HalfAt(0.5f) * 0.8f, y = tall * (0.14f + 0.62f * ShipWright.U(key, 42));
            if ((m.index == 1 && s == 0 || m.index == 2 && s == 1) && Mathf.Abs(x) < 2.6f) x = (x < 0f ? -1f : 1f) * (2.8f + 1f * ShipWright.U(key, 45));
            float wide = 0.5f + 0.5f * ShipWright.U(key, 43), high = 0.45f + 0.6f * ShipWright.U(key, 44), lean = 0.16f * (ShipWright.U(key, 46) - 0.5f);
            string look = new[] { Tan, CityLooks.Woad, CityLooks.OldSail, CityLooks.Linen, CityLooks.Russet }[(int)(4.99f * ShipWright.U(key, 47))];
            Vector3 On(float px, float py) => on(px, py);
            w.Plate(look, On, new[] { new Vector2(x, y), new Vector2(x + lean * 0.5f, y + high * 0.5f), new Vector2(x + lean, y + high) }, _ => wide * 0.5f, 0.02f, 3, true);
            for (int e = 0; e < 4; e++)
                foreach (float side in new[] { -1f, 1f })
                {
                    float ty = y + high * (e + 0.5f) / 4f, tx = x + lean * (e + 0.5f) / 4f + side * wide * 0.5f;
                    w.Flat(CityLooks.OldRope, On(tx - 0.05f, ty) + Vector3.forward * 0.035f, On(tx + 0.05f, ty + 0.02f) + Vector3.forward * 0.035f, On(tx + 0.05f, ty + 0.036f) + Vector3.forward * 0.035f, On(tx - 0.05f, ty + 0.016f) + Vector3.forward * 0.035f, Vector3.forward);
                    w.Flat(CityLooks.OldRope, On(tx - 0.05f, ty) - Vector3.forward * 0.035f, On(tx + 0.05f, ty + 0.02f) - Vector3.forward * 0.035f, On(tx + 0.05f, ty + 0.036f) - Vector3.forward * 0.035f, On(tx - 0.05f, ty + 0.016f) - Vector3.forward * 0.035f, Vector3.back);
                }
        }
    }

    public static void Mark(ShipWright w, Func<float, float, Vector3> On, Vector2 middle, float round)
    {
        w.Disc(CityLooks.SunMark, On, middle, round, 0.03f);
        Vector2 P(float x, float up) => middle + new Vector2(x, -up) * (round / 1.95f);
        const string Bird = CityLooks.ShipGreyDark;
        float[] body = { 0.34f, 0.2f, 0.3f, 0.36f, 0.34f, 0.24f, 0.13f, 0.09f, 0.085f, 0.13f, 0.1f };
        w.Plate(Bird, On, new[] { P(-1.75f, -0.5f), P(-1.45f, -0.42f), P(-1f, -0.3f), P(-0.45f, -0.14f), P(0.1f, 0.02f), P(0.6f, 0.2f), P(1f, 0.36f), P(1.45f, 0.52f), P(1.95f, 0.66f), P(2.35f, 0.74f), P(2.55f, 0.74f) }, t => body[Mathf.RoundToInt(t * 10f)] * round / 1.95f, 0.045f, 2, true);
        w.Plate(Bird, On, new[] { P(0.3f, 0.1f), P(0.05f, 0.7f), P(-0.4f, 1.3f), P(-1.05f, 1.8f), P(-1.75f, 2.05f) }, t => (0.46f * (1f - 0.88f * t) + 0.1f * Mathf.Sin(Mathf.PI * t)) * round / 1.95f, 0.055f, 2, true);
        w.Plate(Bird, On, new[] { P(0.05f, 0f), P(-0.3f, -0.6f), P(-0.85f, -1.1f), P(-1.5f, -1.45f) }, t => (0.38f * (1f - 0.88f * t) + 0.08f * Mathf.Sin(Mathf.PI * t)) * round / 1.95f, 0.055f, 2, true);
        w.Plate(CityLooks.ShipCanvas, On, new[] { P(-1.2f, -0.52f), P(-0.6f, -0.36f), P(0f, -0.2f) }, t => (0.05f + 0.09f * t) * round / 1.95f, 0.065f, 1, true);
        w.Plate(CityLooks.SunMark, On, new[] { P(2.55f, 0.74f), P(2.95f, 0.68f) }, t => (0.085f * (1f - t) + 0.012f) * round / 1.95f, 0.05f, 1, true);
    }

    public static void Furled(ShipWright w, ShipDress d, ShipPlan.Mast m)
    {
        for (int y = 0; y < 2; y++)
        {
            var (high, long_) = m.yards[y];
            float z = YardZ(m), fat = Mathf.Lerp(0.19f, 0.27f, long_ / 13f);
            var mid = new Vector3(0f, high - m.diameter * 0.22f - fat * 0.7f, z + 0.05f);
            Roll(w, mid - Vector3.right * long_ * 0.44f, mid + Vector3.right * long_ * 0.44f, fat, m.index * 3 + y, m.index == 2 && y == 0 ? Tan : d.Worn && y == 1 ? Old : Canvas);
        }
    }

    static void Roll(ShipWright w, Vector3 a, Vector3 b, float fat, int number, string look)
    {
        const int parts = 14;
        var path = new Vector3[parts + 1];
        for (int i = 0; i <= parts; i++) path[i] = Vector3.Lerp(a, b, i / (float)parts) - Vector3.up * (0.12f * Mathf.Abs(Mathf.Sin(Mathf.PI * 3.5f * i / parts)));
        w.g.Tube(path, t => fat * (0.55f + 0.45f * Mathf.Sin(Mathf.PI * t)) * (0.9f + 0.2f * ShipWright.U(number, (int)(t * 40f))), 7, (i, _) => i == 2 ? CityLooks.OldSail : look);
        for (int k = 0; k <= 7; k++) w.Band(Vector3.Lerp(a, b, (k + 0.5f) / 8f), (b - a).normalized, fat * (0.55f + 0.4f * Mathf.Sin(Mathf.PI * (k + 0.5f) / 8f)), 0.03f, k);
    }
}

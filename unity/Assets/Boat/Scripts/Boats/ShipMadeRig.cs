using System;
using System.Collections.Generic;
using UnityEngine;

// The rig of the ship made as a home (ShipMade): her three masts with their caps and bands, stays and backstays, the plan's rope ladders with their deadeyes, the crow's nest woven like a nest, the pole over the bow, her long pennant; each mast's yards with blocks, lifts and foot ropes; her sails cut on the outline the game's own cloth is hung on (SailShape.ShipHang), a course and a topsail a mast, sewn of cloths of different ages, patched, reef points hanging, the crew's mark (a greylag crossing the sun) on the main course; or furled along their yards. What turns with the brace is laid square, as the look turns it.
public static class ShipMadeRig
{
    const string Mast = CityLooks.Pole, Beam = CityLooks.ShipBeam, Tar = CityLooks.ShipTar, Canvas = CityLooks.ShipCanvas, Old = CityLooks.ShipCanvasOld, Tan = CityLooks.TanSail, Orange = CityLooks.BillOrange, Rope = CityLooks.Rope;
    public const float Truck = 0.12f;

    public static float YardZ(ShipPlan.Mast m) => m.z + m.diameter * 0.5f + m.diameter * 0.225f;

    public static void Standing(ShipWright w, ShipDress d)
    {
        foreach (var m in ShipPlan.Masts)
        {
            float split = m.yards[1].high - 1.2f, topZ = m.z - m.diameter * 0.6f;
            w.Spar(Mast, new Vector3(0f, m.Deck - 0.05f, m.z), new Vector3(0f, split + 1.6f, m.z), m.diameter, m.diameter * 0.82f, 12);
            w.Spar(Mast, new Vector3(0f, split, topZ), new Vector3(0f, m.truck, topZ), m.diameter * 0.6f, m.diameter * 0.32f, 9);
            for (float y = m.Deck + 2.4f; y < split - 0.4f; y += 1.7f) w.Band(new Vector3(0f, y, m.z), Vector3.up, m.diameter * 0.47f, 0.035f, 1);
            w.Box(Tar, new Vector3(0f, split + 1.6f, m.z - m.diameter * 0.3f), new Vector3(m.diameter * 1.3f, 0.2f, m.diameter * 2.2f));
            w.Box(Tar, new Vector3(0f, split + 0.1f, m.z - m.diameter * 0.3f), new Vector3(1.5f, 0.12f, 0.9f));
            w.Spar(Orange, new Vector3(0f, m.truck, topZ), new Vector3(0f, m.truck + 0.14f, topZ), 0.26f, 0.2f, 8);
            Wedges(w, m);
        }
        Stays(w);
        Ladders(w);
        Nest(w, d);
        Pole(w);
        Pennant(w);
    }

    static void Wedges(ShipWright w, ShipPlan.Mast m)
    {
        float h = ShipParts.CollarHalf(m.diameter);
        w.Spar(Tar, new Vector3(0f, m.Deck - 0.02f, m.z), new Vector3(0f, m.Deck + 0.13f, m.z), h * 1.95f, h * 1.75f, 12);
    }

    static void Stays(ShipWright w)
    {
        ShipPlan.Mast main = ShipPlan.Masts[0], fore = ShipPlan.Masts[1], mizzen = ShipPlan.Masts[2];
        Vector3 Head(ShipPlan.Mast m, float share) => new(0f, Mathf.Lerp(m.yards[0].high, m.truck, share), m.z);
        Vector3 tip = ShipPlan.BowspritTip, heel = ShipPlan.BowspritHeel;
        w.Rope(Head(fore, 0.95f), Vector3.Lerp(heel, tip, 0.96f), 0.1f, 0.04f, 3);
        w.Rope(Head(fore, 0.4f), Vector3.Lerp(heel, tip, 0.62f), 0.1f, 0.055f, 3);
        w.Rope(Head(main, 0.92f), Head(fore, 0.45f), 0.12f, 0.045f, 3);
        w.Rope(Head(mizzen, 0.92f), Head(main, 0.35f), 0.12f, 0.04f, 3);
        foreach (float s in new[] { -1f, 1f }) w.Rope(Vector3.Lerp(heel, tip, 0.8f), new Vector3(s * 0.72f, 1.2f, 13.25f), 0f, 0.04f, 1, CityLooks.OldRope);
        foreach (var m in ShipPlan.Masts)
            foreach (float s in new[] { -1f, 1f })
            {
                float z = m.z + m.shrouds - 1.25f;
                if (m == mizzen) z = -9.3f;
                var foot = new Vector3(s * (ShipParts.Half(z) + 0.02f), ShipParts.SideTop(z) + 0.05f, z);
                w.Rope(foot, Head(m, 0.85f), 0f, 0.032f);
                Deadeye(w, foot + (Head(m, 0.85f) - foot).normalized * 0.35f, s);
            }
    }

    static void Deadeye(ShipWright w, Vector3 at, float side)
    {
        w.g.Tube(new[] { at - Vector3.right * 0.04f, at + Vector3.right * 0.04f }, _ => 0.085f, 8, (_, _) => CityLooks.Soot);
    }

    static void Ladders(ShipWright w)
    {
        foreach (var l in ShipPlan.Ladders)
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
        const int round = 40;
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
            for (int row = 0; row < 6; row++)
            {
                float up = 0.06f + 0.155f * row;
                string look = row % 3 == 1 ? CityLooks.OldRope : row % 3 == 0 ? CityLooks.Mat : Rope;
                w.g.Tube(run.ConvertAll(k => On(k, up, (k + row) % 2 == 0 ? 0.035f : -0.02f)), _ => 0.08f, 4, (_, _) => look, null, false);
            }
            w.g.Tube(run.ConvertAll(k => On(k, ShipPlan.Rail)), _ => 0.06f, 6, (i, j) => j % 4 == 0 ? CityLooks.OldRope : Rope);
            foreach (int k in run) if (k % 3 == 0) w.Spar(Beam, On(k, -0.1f), On(k, ShipPlan.Rail), 0.05f, 0.04f, 5, false);
            run.Clear();
        }
        for (int i = 1; i <= round; i++)
        {
            int k = start + i;
            if (Open(k * 360f / round)) Flush();
            else run.Add(k);
        }
        Flush();
        w.g.Tube(new List<int>(System.Linq.Enumerable.Range(0, round + 1)).ConvertAll(k => On(k, -0.09f)), _ => 0.09f, 6, (_, j) => j % 5 == 0 ? CityLooks.OldRope : Rope, null, false);
        for (int k = 0; k < 7; k++)
        {
            float a = 2f * Mathf.PI * k / 7f + 0.2f;
            w.Rope(c + new Vector3(Mathf.Cos(a) * (r - 0.05f), -0.1f, Mathf.Sin(a) * (r - 0.05f)), new Vector3(Mathf.Cos(a) * m.diameter * 0.48f, y - 1.5f, m.z + Mathf.Sin(a) * m.diameter * 0.48f), 0f, 0.04f);
        }
        w.Lantern(c + new Vector3(0f, 1.15f, m.diameter * 0.5f + 0.28f), 0.05f, 0.12f);
        w.Timber(Beam, c + new Vector3(0f, 1.18f, m.diameter * 0.4f), c + new Vector3(0f, 1.18f, m.diameter * 0.5f + 0.33f), 0.05f, 0.05f, Vector3.up);
    }

    static void Pole(ShipWright w)
    {
        Vector3 a = ShipPlan.BowspritHeel, b = ShipPlan.BowspritTip;
        w.Spar(Mast, new[] { a, Vector3.Lerp(a, b, 0.4f), Vector3.Lerp(a, b, 0.8f), b }, t => ShipPlan.BowspritDiameter * 0.5f * (1f - 0.45f * t * t), 10);
        w.Box(Tar, a + new Vector3(0f, -0.12f, 0.1f), new Vector3(0.55f, 0.4f, 0.4f));
        for (int k = 0; k < 3; k++) w.Band(Vector3.Lerp(a, b, 0.17f + 0.02f * k), (b - a).normalized, 0.2f, 0.04f, k);
        for (int k = 0; k < 3; k++) w.Band(Vector3.Lerp(a, b, 0.6f + 0.012f * k), (b - a).normalized, 0.17f, 0.035f, k);
        w.Spar(Orange, Vector3.Lerp(a, b, 0.985f), Vector3.Lerp(a, b, 1.01f), 0.23f, 0.2f, 8);
        foreach (float s in new[] { -1f, 1f }) w.Net(Vector3.Lerp(a, b, 0.24f) + Vector3.right * s * 0.1f, Vector3.Lerp(a, b, 0.6f) + Vector3.right * s * 0.1f, Vector3.Lerp(a, b, 0.52f) + new Vector3(s * 0.8f, -0.12f, 0f), new Vector3(s * 0.75f, 2.0f, 13.5f), 0.12f, 0.42f);
    }

    static void Pennant(ShipWright w)
    {
        foreach (var m in ShipPlan.Masts)
        {
            float z = m.z - m.diameter * 0.6f, long_ = m.index == 0 ? 4.6f : 1.7f, high = m.index == 0 ? 0.62f : 0.42f;
            var from = new Vector3(0.05f, m.truck - 0.35f, z);
            var way = new Vector3(0.55f, 0.02f, 0.83f).normalized;
            var side = Vector3.Cross(Vector3.up, way).normalized;
            int along = m.index == 0 ? 18 : 8;
            Vector3 P(int i, int j)
            {
                float t = i / (float)along, half = high * 0.5f * (1f - 0.86f * t);
                return from + way * (long_ * t) + side * (0.3f * t * Mathf.Sin(7f * t + 0.6f)) + Vector3.up * ((j * 2f - 1f) * half - 0.35f * t * t);
            }
            w.g.Leaf(along, 1, P, m.index == 0 ? CityLooks.SunMark : CityLooks.ShipCanvas);
        }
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
        public float top, foot, belly, roach, headHalf, footHalf, z, sweep;
        public Func<float, float> clear;

        public float HalfAt(float t) => Mathf.Lerp(headHalf, footHalf, t) * (1f - 0.035f * Mathf.Sin(Mathf.PI * t));

        public Vector3 At(float x, float t)
        {
            float half = HalfAt(t), u = Mathf.Clamp(x / half, -1.2f, 1.2f), a = Mathf.Min(1f, Mathf.Abs(u));
            float y = Mathf.Lerp(top, foot + roach * (1f - a * a), t);
            float full = Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.8f) * 0.86f) * (1f - Mathf.Pow(a, 2.4f)) + 0.12f * t * (1f - a);
            return new Vector3(x, y, z + clear(y) + belly * full);
        }

        public Vector3 Metres(float x, float down) => At(x, Mathf.Clamp(down / (top - foot), -0.01f, 1.02f));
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

    static string Tone(ShipDress d, ShipPlan.Mast m, int sail, int panel)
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
            int panels = Mathf.RoundToInt(c.footHalf * 2f / 0.95f), down = 7;
            float X(int p, float f, float t) => (2f * (p + f) / panels - 1f) * c.HalfAt(t);
            for (int p = 0; p < panels; p++)
                for (int j = 0; j < down; j++)
                {
                    string look = j == 0 || (j == 3 && s == 0) ? Old : Tone(d, m, s, p);
                    foreach (var (f0, f1, l) in new[] { (0f, 0.05f, CityLooks.OldSail), (0.05f, 0.53f, look), (0.53f, 1f, look) })
                    {
                        float t0 = j / (float)down, t1 = (j + 1f) / down;
                        Vector3 At(float f, float t) => c.At(X(p, f, t), t) + Vector3.forward * 0.025f * Mathf.Sin(Mathf.PI * Mathf.Max(0f, f - 0.05f)) * Mathf.Sin(Mathf.PI * t);
                        Vector3 N(float f, float t)
                        {
                            float x = X(p, f, t);
                            var n = Vector3.Cross(c.At(x + 0.1f, t) - c.At(x - 0.1f, t), c.At(x, Mathf.Min(1f, t + 0.03f)) - c.At(x, Mathf.Max(0f, t - 0.03f))).normalized;
                            return n.z < 0f ? -n : n;
                        }
                        Vector3 a = At(f0, t0), b = At(f1, t0), e = At(f1, t1), g = At(f0, t1), na = N(f0, t0), nb = N(f1, t0), ne = N(f1, t1), ng = N(f0, t1);
                        var mid = Vector2.one * 0.5f;
                        w.Quad(l, a, b, e, g, mid, mid, mid, mid, Vector3.forward, na, nb, ne, ng);
                        w.Quad(l, a, b, e, g, mid, mid, mid, mid, Vector3.back, -na, -nb, -ne, -ng);
                    }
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
            if (d.Worn) Patches(w, m, s, c);
        }
        if (m.index == 1) Mark(w, cloths[0], new Vector2(0f, 2.55f), 1.75f);
        if (m.index == 2) Mark(w, cloths[1], new Vector2(0f, 2.75f), 1.5f);
    }

    static void Patches(ShipWright w, ShipPlan.Mast m, int s, Cloth c)
    {
        int n = s == 0 ? 4 : 2;
        for (int k = 0; k < n; k++)
        {
            int key = m.index * 100 + s * 30 + k;
            float tall = c.top - c.foot, x = (2f * ShipWright.U(key, 41) - 1f) * c.HalfAt(0.5f) * 0.8f, y = tall * (0.14f + 0.62f * ShipWright.U(key, 42));
            if ((m.index == 1 && s == 0 || m.index == 2 && s == 1) && Mathf.Abs(x) < 2.6f) x = (x < 0f ? -1f : 1f) * (2.8f + 1f * ShipWright.U(key, 45));
            float wide = 0.5f + 0.5f * ShipWright.U(key, 43), high = 0.45f + 0.6f * ShipWright.U(key, 44), lean = 0.16f * (ShipWright.U(key, 46) - 0.5f);
            string look = new[] { Tan, CityLooks.Woad, CityLooks.OldSail, CityLooks.Linen, CityLooks.Russet }[(int)(4.99f * ShipWright.U(key, 47))];
            Vector3 On(float px, float py) => c.Metres(px, py);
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

    public static void Mark(ShipWright w, Cloth c, Vector2 middle, float round)
    {
        Vector3 On(float x, float down) => c.Metres(x, down);
        w.Disc(CityLooks.SunMark, On, middle, round, 0.03f);
        Vector2 P(float x, float up) => middle + new Vector2(x, -up) * (round / 1.95f);
        const string Bird = CityLooks.ShipGreyDark;
        float lift = 0.05f;
        w.Plate(Bird, On, new[] { P(-1.55f, -0.62f), P(-1.0f, -0.34f), P(-0.3f, -0.05f), P(0.45f, 0.2f), P(1.15f, 0.42f), P(1.9f, 0.6f), P(2.45f, 0.66f), P(2.75f, 0.6f) }, t => 0.02f + 0.31f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 1.7f)), 0.8f) * (t < 0.58f ? 1f : 0f) + (t > 0.45f ? 0.1f : 0f) + (t > 0.8f && t < 0.95f ? 0.05f : 0f), lift, 2, true);
        w.Plate(Bird, On, new[] { P(0.25f, 0.1f), P(-0.05f, 0.75f), P(-0.55f, 1.35f), P(-1.3f, 1.95f), P(-2.1f, 2.3f) }, t => 0.42f * (1f - 0.9f * t) + 0.12f * Mathf.Sin(Mathf.PI * t), lift + 0.01f, 2, true);
        w.Plate(Bird, On, new[] { P(0.1f, 0f), P(-0.3f, -0.65f), P(-0.95f, -1.2f), P(-1.75f, -1.6f) }, t => 0.36f * (1f - 0.9f * t) + 0.1f * Mathf.Sin(Mathf.PI * t), lift + 0.01f, 2, true);
        w.Plate(CityLooks.ShipCanvas, On, new[] { P(2.72f, 0.6f), P(3.05f, 0.5f) }, t => 0.07f * (1f - t) + 0.01f, lift + 0.02f, 1, true);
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

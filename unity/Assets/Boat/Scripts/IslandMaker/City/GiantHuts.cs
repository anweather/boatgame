using System;
using System.Linq;
using UnityEngine;

// The poor's huts of the giant landing beside the lean-to (GiantLandingHomes.Hut): three more ways to roof a raft with what the giant and the shore leave: the turned scale (one great old scale, belly up on six posts like a boat turned over for the winter), the hung basket (a round woven room slung on ropes from three tall poles tied in a ring over it, that swings level when the back moves) and the shaggy tent (a ridge thatched so deep in weed that it has no eaves). Each is a door, its walls and roof as sheets of weave, and the shape its room has inside (GiantShape).
public static class GiantHuts
{
    const string Weed = GiantGrowth.Weed, WornWeed = GiantGrowth.WornWeed, Thicket = GiantGrowth.Thicket, WornThicket = GiantGrowth.WornThicket;
    const float Round = 2f * Mathf.PI, Door = 0.48f, DoorHigh = GiantLandingKit.DoorHigh;

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    static float U(int seed, int k) => CapGrowth.U(seed, k, 9601);

    static bool Indoors(GiantShape s, Vector3 p) => p.z > s.z0 && p.z < s.z1 && Mathf.Abs(p.x - s.cx) < s.half(p.z);

    static void Walls(Grown g, GiantShape s, Func<float, Vector2> round, int across, int up)
    {
        GiantGrowth.Woven(g, (u, v) =>
        {
            var q = round(u);
            return V(s.cx + q.x, v * (s.roof(q.x, q.y) - 0.02f), q.y);
        }, across, up, within: V(s.cx, 1f, (s.z0 + s.z1) * 0.5f));
        float wide = s.half(s.z0);
        foreach (float side in new[] { -1f, 1f }) GiantGrowth.Woven(g, (u, v) => V(s.cx + side * Mathf.Lerp(Door, wide, u), v * (s.roof(Mathf.Lerp(Door, wide, u), s.z0) - 0.02f), s.z0), 12, up, within: V(s.cx, 1f, (s.z0 + s.z1) * 0.5f));
        GiantGrowth.Woven(g, (u, v) => V(s.cx + Mathf.Lerp(-Door, Door, u), Mathf.Lerp(DoorHigh, s.roof(Mathf.Lerp(-Door, Door, u), s.z0) - 0.02f, v), s.z0), 6, 3, within: V(s.cx, 1f, (s.z0 + s.z1) * 0.5f));
        foreach (float side in new[] { -1f, 1f }) GiantGrowth.Pole(g, V(s.cx + side * (Door + 0.04f), 0f, s.z0 - 0.03f), V(s.cx + side * (Door + 0.04f), s.roof(Door, s.z0) + 0.04f, s.z0 - 0.03f), 0.05f, 3 + (int)side);
        GiantGrowth.Pole(g, V(s.cx - Door - 0.15f, DoorHigh + 0.02f, s.z0 - 0.05f), V(s.cx + Door + 0.15f, DoorHigh + 0.02f, s.z0 - 0.05f), 0.045f, 4);
    }

    static Func<float, Vector2> Boxed(GiantShape s) => u =>
    {
        float side = s.z1 - s.z0, back = 2f * s.half(s.z1), d = u * (2f * side + back);
        return d < side ? new Vector2(-s.half(s.z0 + d), s.z0 + d) : d < side + back ? new Vector2(-back * 0.5f + d - side, s.z1) : new Vector2(s.half(s.z1), s.z1 - (d - side - back));
    };

    public static GiantShape TurnedScale(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        float half = h.wide * 0.5f - 0.2f, reach = half + 0.42f;
        var s = new GiantShape { cx = h.wide * 0.5f, z0 = 1f, z1 = h.deep - 0.35f, half = _ => half };
        float mid = h.deep * 0.5f, along = h.deep * 0.5f + 0.55f;
        float Over(float x, float z) => 1.05f + 2.05f * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Min(1f, Mathf.Abs(x) / reach), 2.6f)), 0.55f) * (1f - 0.22f * Mathf.Pow(Mathf.Min(1.2f, Mathf.Abs((z - mid) / along)), 3f)) + 0.1f * Mathf.Exp(-x * x * 30f);
        s.roof = (x, z) => Over(x, z) - 0.06f;
        Vector3 On(int i, int j, float under)
        {
            float a = -1f + i / 8f, v = -1f + j / 9f, x = reach * Mathf.Sign(a) * Mathf.Pow(Mathf.Abs(a), 0.8f), z = mid + along * v, notch = 0.35f * Mathf.Pow(Mathf.Abs(a), 2.2f) * Mathf.Sign(v) * Mathf.Pow(Mathf.Abs(v), 6f);
            return V(s.cx + x, Over(x, z) - under + 0.05f * Mathf.Sin(7f * a + 3f * v), z - notch * 2f);
        }
        g.Sheet(16, 18, (i, j) => On(i, j, 0f), (i, j) => j is 0 or 17 || i is 0 or 15 ? CityLooks.ScaleEdge : (j + Mathf.Abs(i - 8) / 3) % 4 == 0 ? CityLooks.OldScale : (j + i) % 7 == 2 ? GiantGrowth.WornScale : GiantGrowth.Scale);
        foreach (bool inside in new[] { false, true })
        {
            g.within = inside;
            g.Sheet(16, 18, (i, j) => On(i, j, 0.07f), (_, j) => j % 5 == 0 ? CityLooks.OldWeed : CityLooks.ScaleInner, false, true, (i, j) => Indoors(s, (On(i, j, 0f) + On(i + 1, j + 1, 0f)) * 0.5f) != inside);
        }
        g.within = false;
        foreach (float x in new[] { -half - 0.11f, half + 0.11f })
            foreach (float z in new[] { 0.35f, h.deep * 0.5f, h.deep - 0.2f })
            {
                GiantGrowth.Pole(g, V(s.cx + x, -0.25f, z), V(s.cx + x * 0.97f, Over(x, z) - 0.02f, z), 0.07f, h.seed + (int)(z * 3f));
                GiantGrowth.Turns(g, V(s.cx + x, 0.05f, z), Vector3.up, 0.085f, 3, 0.022f);
            }
        for (int k = 0; k < 3; k++)
        {
            float z = 0.6f + (h.deep - 1.2f) * k / 2f;
            g.Tube(Enumerable.Range(0, 13).Select(i => reach * 1.01f * (-1f + i / 6f)).Select(x => V(s.cx + x, Over(x, z) + 0.05f, z)).ToArray(), _ => 0.035f, 6, (_, _) => k == 1 ? CityLooks.Dulse : CityLooks.GreatRope);
            foreach (float e in new[] { -1f, 1f }) CapGrowth.Boulder(g, V(s.cx + e * reach * 1.02f, Over(reach, z) - 0.3f, z), V(0.13f, 0.17f, 0.12f), 0f, k, GiantGrowth.Barnacle);
        }
        Walls(g, s, Boxed(s), 44, 12);
        return s;
    }

    public static GiantShape Shaggy(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        float half = h.wide * 0.5f - 0.2f;
        const float ridge = 3.35f, fall = 1.02f;
        var s = new GiantShape { cx = h.wide * 0.5f, z0 = 1f, z1 = h.deep - 0.35f, half = _ => half, roof = (x, _) => ridge - fall * Mathf.Abs(x) - 0.1f };
        for (int k = 0; k < 3; k++)
        {
            float z = 0.3f + (h.deep - 0.5f) * k / 2f;
            foreach (float side in new[] { -1f, 1f })
            {
                float out_ = half + 0.12f, foot = ground(new Vector2(s.cx + side * out_, z)), eave = ridge + 0.2f - fall * out_;
                GiantGrowth.Pole(g, V(s.cx + side * out_, foot, z), V(s.cx + side * out_, eave, z), 0.07f, h.seed + k);
                GiantGrowth.Pole(g, V(s.cx + side * (out_ + 0.35f), eave - 0.36f, z), V(s.cx - side * 0.5f, ridge + 0.28f + fall * 0.5f, z), 0.06f, h.seed + k + 3);
                GiantGrowth.Pad(g, V(s.cx + side * out_, foot, z), 0.24f, k);
            }
            GiantGrowth.Turns(g, V(s.cx, ridge + 0.1f, z), Vector3.forward, 0.12f, 4, 0.028f, k == 0 ? CityLooks.Dulse : null);
        }
        GiantGrowth.Pole(g, V(s.cx, ridge, -0.3f), V(s.cx, ridge, h.deep + 0.3f), 0.065f, 2);
        foreach (float side in new[] { -1f, 1f })
        {
            float[] along = { 0f, s.z0, s.z1, h.deep };
            float Off(int j) => j < 7 ? half * j / 6f : half + 0.3f;
            foreach (bool inside in new[] { false, true })
            {
                g.within = inside;
                foreach (bool turned in new[] { false, true }) g.Sheet(3, 7, (i, j) => V(s.cx + side * Off(j), ridge - 0.07f - fall * Off(j), along[i]), (_, j) => j % 2 == 0 ? CityLooks.DriedWeed : CityLooks.OldWeed, false, turned, (i, j) => (i == 1 && j < 6) != inside);
            }
            g.within = false;
            foreach (bool turned in new[] { false, true }) g.Sheet(1, 6, (i, j) => V(s.cx + side * (half + 0.3f) * j / 6f, ridge - 0.045f - fall * (half + 0.3f) * j / 6f, Mathf.Lerp(0f, h.deep, i)), (_, j) => j % 2 == 0 ? CityLooks.DriedWeed : CityLooks.OldWeed, false, turned);
            g.Sheet(1, 6, (i, j) => V(s.cx + side * (half + 0.3f) * j / 6f, ridge - 0.02f - fall * (half + 0.3f) * j / 6f, Mathf.Lerp(0f, h.deep, i)), (_, _) => WornWeed, false, side < 0f);
            for (int row = 6; row >= 0; row--)
            {
                float from = row / 7f * (half + 0.35f), step = (half + 0.35f) / 7f;
                g.Sheet(46, 3, (i, j) =>
                {
                    float z = -0.18f + (h.deep + 0.36f) * i / 46f, rag = j == 3 ? 0.32f * U(h.seed + row * 50, i) : 0f, x = from + step * (j * 0.52f) + rag * 0.6f;
                    return V(s.cx + side * x, ridge + 0.12f - fall * x + 0.05f * j * (1f - j / 3.4f) + 0.04f * ((i + row) % 2) - rag * 0.5f, z);
                }, (i, j) => (i / 2 + row) % 5 == 0 ? CityLooks.DriedWeed : (i + j + row) % 3 == 0 ? CityLooks.OldWeed : (i / 3 + row) % 4 == 1 ? WornWeed : Weed, false, side > 0f);
            }
        }
        Walls(g, s, Boxed(s), 40, 9);
        foreach (float z in new[] { 0.15f, h.deep - 0.1f }) for (int k = 0; k < 3; k++) CapGrowth.Boulder(g, V(s.cx - 0.9f + 0.9f * k, ridge + 0.16f - fall * Mathf.Abs(-0.9f + 0.9f * k), z), V(0.13f, 0.1f, 0.13f), 0f, k, GiantGrowth.Barnacle);
        return s;
    }

    public static GiantShape HungBasket(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        float reach = Mathf.Min(h.wide * 0.5f, (h.deep - 0.9f) * 0.5f + 0.25f) + 0.02f, mid = h.deep - reach - 0.02f, front = mid - 0.72f * reach;
        var s = new GiantShape { cx = h.wide * 0.5f, z0 = front, z1 = mid + reach - 0.03f };
        s.half = z => Mathf.Sqrt(Mathf.Max(0.05f, reach * reach - (z - mid) * (z - mid)));
        s.roof = (x, z) => 2.12f + 1.35f * Mathf.Pow(Mathf.Clamp01(1f - new Vector2(x, z - mid).magnitude / (reach + 0.3f)), 0.8f);
        Vector3 Head(int k, float up, float in_) => V(s.cx + Mathf.Cos(Round * (k + 0.75f) / 3f) * (reach + 0.45f - in_), up, mid + Mathf.Sin(Round * (k + 0.75f) / 3f) * (reach + 0.45f - in_));
        for (int k = 0; k < 3; k++)
        {
            var foot = Head(k, 0f, 0f);
            foot.y = ground(new Vector2(foot.x, foot.z));
            GiantGrowth.Pole(g, foot, Head(k, 4.6f, 0.25f), 0.1f, k);
            GiantGrowth.Pad(g, foot, 0.32f, k);
            GiantGrowth.Pole(g, Vector3.LerpUnclamped(Head(k, 3.75f, 0.2f), Head(k + 1, 3.75f, 0.2f), -0.14f), Vector3.LerpUnclamped(Head(k, 3.75f, 0.2f), Head(k + 1, 3.75f, 0.2f), 1.14f), 0.07f, k + 5);
            GiantGrowth.Turns(g, Head(k, 3.75f, 0.2f), Vector3.up, 0.12f, 6, 0.035f, CityLooks.Dulse);
            GiantGrowth.KnottedCord(g, Head(k, 4.5f, 0.35f), 0.6f, 3, k);
        }
        for (int k = 0; k < 9; k++)
        {
            float a = Round * (k + 2.25f) / 9f;
            var rim = V(s.cx + Mathf.Cos(a) * reach, 2.1f, mid + Mathf.Sin(a) * reach);
            CapGrowth.Rope(g, k % 3 == 0 ? Head(k / 3, 3.75f, 0.2f) : Vector3.Lerp(Head(k / 3, 3.75f, 0.2f), Head(k / 3 + 1, 3.75f, 0.2f), k % 3 / 3f), rim + V(Mathf.Cos(a) * 0.05f, 0.1f, Mathf.Sin(a) * 0.05f), 0f, 0.045f, 1, CityLooks.GreatRope);
            if (Mathf.Sin(a) > -0.75f) CapGrowth.Rope(g, rim, V(s.cx + Mathf.Cos(a) * reach * 1.01f, -0.2f, mid + Mathf.Sin(a) * reach * 1.01f), 0f, 0.05f, 1, CityLooks.GreatRope);
        }
        float Ring(int j) => j == 0 ? reach + 0.32f : reach * (1f - (j - 1f) / 7f);
        Vector3 Roofed(int i, int j, float under)
        {
            float off = Ring(j), a = Round * i / 24f;
            return V(s.cx + Mathf.Cos(a) * off, 2.14f + 1.35f * Mathf.Pow(1f - off / (reach + 0.32f), 0.8f) - under - (j == 0 ? 0.1f * U(h.seed, i) : 0f), mid + Mathf.Sin(a) * off);
        }
        string Weave(int i, int j) => (i + j) % 2 == 0 ? CityLooks.OldWeed : j % 3 == 0 ? CityLooks.DriedWeed : WornWeed;
        g.Sheet(24, 8, (i, j) => Roofed(i, j, 0f), Weave, true);
        foreach (bool inside in new[] { false, true })
        {
            g.within = inside;
            g.Sheet(24, 8, (i, j) => Roofed(i, j, 0.05f), Weave, true, true, (_, j) => j > 0 != inside);
        }
        g.within = false;
        float corner = Mathf.Asin(Mathf.Clamp((front - mid) / reach, -1f, 1f));
        foreach (float y in new[] { -0.16f, 0.75f, 1.5f }) g.Tube(Enumerable.Range(0, 25).Select(k => Mathf.PI - corner - k / 24f * (Mathf.PI - 2f * corner)).Select(a => V(s.cx + Mathf.Cos(a) * reach * 1.035f, y, mid + Mathf.Sin(a) * reach * 1.035f)).ToArray(), _ => y < 0f ? 0.07f : 0.035f, 6, (_, _) => y < 0f ? WornThicket : Thicket);
        Walls(g, s, u =>
        {
            float a = Mathf.PI - corner - u * (Mathf.PI - 2f * corner);
            return new Vector2(Mathf.Cos(a) * reach, mid + Mathf.Sin(a) * reach);
        }, 44, 14);
        g.Sheet(24, 3, (i, j) => V(s.cx + Mathf.Cos(Round * i / 24f) * reach * (j / 3f), -0.06f - 0.12f * (1f - j / 3f), mid + Mathf.Sin(Round * i / 24f) * reach * (j / 3f)), (i, j) => (i + j) % 2 == 0 ? CityLooks.OldWeed : WornWeed, true);
        return s;
    }
}

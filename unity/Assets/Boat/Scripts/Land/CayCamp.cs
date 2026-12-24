using System;
using UnityEngine;

// What somebody left on the made cay before this crew (CayPlan, -cay-made): Maru, who keeps the stall on the first landfall and never says from where. Small, old, unexplained: a hollow slept in behind a palm that fell and grew up again, laid with dry leaves; the days cut in that palm's lying trunk; three stones round an old fire and a shell cup on a stick; six stumps and two rollers toward the lee shore, as many as a raft has logs; and on the palm's neck, on the cup and in the hollow the clover knot with one saffron tail. The landfall's stall is to show the knot, the saffron cord and the cup again.
public static class CayCamp
{
    public const int Days = 47, AWeek = 7, Stumps = 6, Stones = 3, Knots = 3;
    public const float TrunkFrom = 0.31f, TrunkTo = 0.25f;
    const string Cord = CloverKnot.Cord, Leaf = CityLooks.DryLeaf, Bark = CityLooks.TreeBark;

    public static Vector3[] LyingTrunk(CayLaid c, PalmGroves.Palm grown)
    {
        const int parts = 14;
        var line = new Vector3[parts + 5];
        var (from, to) = (CayPlan.LyingFrom, CayPlan.LyingTo);
        for (int i = 0; i <= parts; i++)
        {
            float t = i / (float)parts, s = Mathf.Lerp(from.side, to.side, t), a = Mathf.Lerp(from.ahead, to.ahead, t) - 0.7f * Mathf.Sin(Mathf.PI * t);
            line[i] = c.On(s, a, Mathf.Lerp(0.42f, 0.2f, Mathf.Sin(Mathf.PI * 0.5f * Mathf.Clamp01(t * 1.5f))));
        }
        for (int k = 1; k <= 4; k++) line[parts + k] = Spine(c, grown, 0.1f * k);
        return line;
    }

    static Vector3 Spine(CayLaid c, PalmGroves.Palm p, float up)
    {
        float tall = PalmPlan.Height(p.shape);
        return p.at + Quaternion.Euler(0f, p.turn, 0f) * PalmPlan.Spine(PalmPlan.Seed(c.world, p.shape), tall, up / (tall * p.size)) * p.size;
    }

    public static CayLaid Lay(CayPlan cay, PalmGroves.Palm grown, Func<Vector2, float> high, int seed)
    {
        var c = new CayLaid(cay, high, seed * 31 + 3) { world = seed };
        var g = c.g;
        var trunk = LyingTrunk(c, grown);
        g.Tube(trunk, t => Mathf.Lerp(TrunkFrom, TrunkTo, t) * (t < 0.05f ? 1.25f : t > 0.8f ? 0.8f : 1f) * (1f + 0.035f * Mathf.Sin(t * 90f)), 10, (_, _) => Bark);
        for (int k = 0; k < 15; k++)
        {
            float a = 2f * Mathf.PI * k / 15f + 0.3f * c.U(), long_ = c.Vary(0.35f, 0.85f);
            var back = (trunk[0] - trunk[2]).normalized;
            var side = Vector3.Cross(back, Vector3.up).normalized;
            var out_ = side * Mathf.Cos(a) + Vector3.up * Mathf.Sin(a);
            var foot = trunk[0] + out_ * TrunkFrom * 0.8f;
            g.Tube(new[] { foot, foot + (out_ * 0.7f + back * 0.6f) * long_ * 0.6f, foot + (out_ * 1.1f + back * 0.5f) * long_ - Vector3.up * 0.12f }, t => Mathf.Lerp(0.05f, 0.012f, t), 4, (_, _) => CityLooks.DarkWood);
        }
        for (int i = 0; i + 2 < trunk.Length - 4; i += 2)
        {
            var way = trunk[i + 2] - trunk[i];
            c.Solid("the lying palm", (trunk[i] + trunk[i + 2]) * 0.5f, new Vector3(0.52f, 0.5f, way.magnitude), Quaternion.LookRotation(way.normalized, Vector3.up));
        }
        TheDays(c, trunk, grown);
        TheHollow(c, trunk);
        TheFire(c);
        TheStumps(c);
        return c;
    }

    public static CayLaid TheLampsStick(CayPlan cay, Vector3 lamp, Func<Vector2, float> high, int seed)
    {
        var c = new CayLaid(cay, high, seed * 31 + 7) { world = seed };
        var toTheFire = (c.On(CayPlan.FireRing.side, CayPlan.FireRing.ahead) - lamp).normalized;
        toTheFire = new Vector3(toTheFire.x, 0f, toTheFire.z).normalized;
        var foot = lamp + toTheFire * 0.42f;
        foot.y = high(new Vector2(foot.x, foot.z)) - 0.25f;
        Vector3 hook = lamp + Vector3.up * FirstLamp.High, fork = new(foot.x, hook.y - 0.16f, foot.z);
        RigShapes.Spar(c.g, foot, fork, 0.062f, 0.05f, CityLooks.Drift, 6);
        RigShapes.Spar(c.g, fork - Vector3.up * 0.03f, fork + Vector3.up * 0.34f - toTheFire * -0.1f, 0.044f, 0.024f, CityLooks.Drift, 5);
        RigShapes.Spar(c.g, fork, hook - toTheFire * 0.06f + Vector3.up * 0.05f, 0.044f, 0.028f, CityLooks.Drift, 5);
        c.Turns(hook + Vector3.up * 0.02f, toTheFire + Vector3.down * 0.3f, 0.018f, 0.012f, 3, Cord);
        c.Turns(fork - Vector3.up * 0.06f, Vector3.up, 0.032f, 0.014f, 4, Cord);
        c.Clover(fork - Vector3.up * 0.2f - toTheFire * 0.05f, Quaternion.LookRotation(toTheFire, Vector3.up), 0.07f);
        c.Solid("the lamp's stick", new Vector3(foot.x, (foot.y + fork.y) * 0.5f, foot.z), new Vector3(0.08f, fork.y - foot.y, 0.08f), Quaternion.identity);
        return c;
    }

    static void TheDays(CayLaid c, Vector3[] trunk, PalmGroves.Palm grown)
    {
        var lee = c.Way(0f);
        float along = 0f;
        for (int k = 0; k < Days; k++)
        {
            along += k > 0 && k % AWeek == 0 ? 0.13f : 0.058f;
            float t = 6.1f + along / 0.58f;
            int i = Mathf.FloorToInt(t);
            Vector3 at = Vector3.Lerp(trunk[i], trunk[i + 1], t - i), way = (trunk[i + 1] - trunk[i]).normalized;
            float round = Mathf.Lerp(TrunkFrom, TrunkTo, t / (trunk.Length - 1f)) * 1.03f;
            var face = Vector3.Cross(way, Vector3.Cross(lee + Vector3.up * 1.1f, way)).normalized;
            var up = Vector3.Cross(face, way).normalized;
            float half = k % AWeek == AWeek - 1 ? 0.115f : 0.075f, lean = c.Vary(-0.012f, 0.012f);
            Vector3 P(float x, float y) => at + Quaternion.AngleAxis(y / round * Mathf.Rad2Deg, way) * face * round + way * (x + lean * y / half);
            foreach (var (x, wide, look) in new[] { (0f, 0.011f, CityLooks.Soot), (0.012f, 0.006f, CityLooks.ShipOakPale) })
            {
                Vector3 a = P(x - wide, -half), b = P(x + wide, -half), d = P(x - wide, half), e = P(x + wide, half), m = P(x - wide, 0f), n = P(x + wide, 0f), lift = face * (look == CityLooks.Soot ? 0.004f : 0.002f);
                RigShapes.Flat(c.g.Of(look), a + lift, b + lift, n + lift, m + lift, face);
                RigShapes.Flat(c.g.Of(look), m + lift, n + lift, e + lift, d + lift, face);
            }
        }
        var neck = Spine(c, grown, 1.3f);
        c.Turns(neck, Spine(c, grown, 1.5f) - Spine(c, grown, 1.1f), 0.215f * (grown.height / 7f) + 0.01f, 0.03f, 6, Cord);
        c.Clover(neck + lee * 0.3f - Vector3.up * 0.08f, Quaternion.LookRotation(-lee, Vector3.up), 0.085f);
    }

    static void TheHollow(CayLaid c, Vector3[] trunk)
    {
        var h = CayPlan.Hollow;
        for (int k = 0; k < 9; k++)
        {
            float s = h.side + c.Vary(-0.55f, 0.55f), a = h.ahead + c.Vary(-0.35f, 0.35f), turn = 84f + c.Vary(-14f, 14f) + 180f * (k % 2);
            var way = c.Way(turn);
            c.PalmLeaf(k % 4 == 3 ? CityLooks.PalmLeaf : Leaf, c.On(s, a, 0.05f + 0.018f * k) - way * 1.05f, way, Vector3.up, 2.2f, 0.44f, 0.05f, 24);
        }
        for (int k = 0; k < 6; k++)
        {
            var top = Vector3.Lerp(trunk[1], trunk[6], k / 5f) + Vector3.up * 0.34f;
            var own = c.cay.Own(new Vector2(top.x, top.z));
            var foot = c.On(own.x + c.Vary(-0.2f, 0.3f), own.y + c.Vary(1.15f, 1.4f), 0.03f);
            c.PalmLeaf(k % 3 == 1 ? CityLooks.Pandanus : Leaf, top - (foot - top) * 0.35f, foot - top, c.Way(0f) * 0.6f + Vector3.up, (foot - top).magnitude * 1.45f, 0.4f, 0.05f, 20);
        }
        c.Lump(CityLooks.Coral, c.On(h.side - 1.15f, h.ahead + 0.25f, 0.06f), new Vector3(0.34f, 0.16f, 0.26f), 20f);
        var peg = c.On(h.side + 1.35f, h.ahead - 0.45f);
        RigShapes.Spar(c.g, peg - Vector3.up * 0.1f, peg + Vector3.up * 0.55f, 0.045f, 0.035f, CityLooks.Drift, 5);
        c.Turns(peg + Vector3.up * 0.45f, Vector3.up, 0.02f, 0.014f, 3, Cord);
        c.Clover(peg + Vector3.up * 0.36f + c.Way(20f) * 0.04f, Quaternion.LookRotation(-c.Way(20f), Vector3.up), 0.05f);
        foreach (var (s, a) in new[] { (-18.4f, -2.7f), (-18.8f, -2.4f), (-18.5f, -2.1f), (-18.1f, -2.4f), (-18.3f, -2.45f), (-19.2f, -2.8f), (-17.7f, -2.9f), (-18.65f, -2.85f) })
        {
            float up = s == -18.3f ? 0.24f : 0.08f;
            c.Lump(CityLooks.Drift, c.On(s, a, up), new Vector3(0.25f, 0.19f, 0.22f), c.U() * 360f, 7, 4);
        }
    }

    static void TheFire(CayLaid c)
    {
        var f = CayPlan.FireRing;
        var at = c.On(f.side, f.ahead);
        for (int k = 0; k < Stones; k++)
        {
            float a = k * 120f + 25f, r = 0.42f;
            float s = f.side + r * Mathf.Sin(a * Mathf.Deg2Rad), v = f.ahead + r * Mathf.Cos(a * Mathf.Deg2Rad);
            c.Lump(k == 1 ? CityLooks.Soot : CityLooks.Stone, c.On(s, v, 0.1f), new Vector3(0.36f, 0.3f, 0.32f), a, 7, 4);
            c.Solid("a hearth stone", c.On(s, v, 0.08f), new Vector3(0.3f, 0.24f, 0.3f), Quaternion.identity);
        }
        c.Slab(CityLooks.Dulled, at + Vector3.up * 0.005f, 0.62f, 0.58f, 0.03f, Quaternion.identity, 11);
        c.Slab(CityLooks.Soot, at + Vector3.up * 0.014f, 0.34f, 0.3f, 0.03f, Quaternion.identity, 9);
        foreach (float a in new[] { 70f, 200f, 318f })
        {
            var way = c.Way(a);
            RigShapes.Spar(c.g, at + way * 0.08f + Vector3.up * 0.03f, at + way * 0.3f + Vector3.up * 0.045f, 0.055f, 0.06f, CityLooks.Soot, 5);
            RigShapes.Spar(c.g, at + way * 0.3f + Vector3.up * 0.045f, at + way * 0.62f + Vector3.up * 0.05f, 0.06f, 0.045f, CityLooks.Drift, 5);
        }
        var stick = c.On(f.side + 0.95f, f.ahead - 0.35f);
        var over = c.On(f.side + 0.42f, f.ahead - 0.16f, 0.98f);
        RigShapes.Spar(c.g, stick - Vector3.up * 0.15f, stick + Vector3.up * 0.72f, 0.05f, 0.042f, CityLooks.Drift, 5);
        RigShapes.Spar(c.g, stick + Vector3.up * 0.72f, over, 0.042f, 0.026f, CityLooks.Drift, 5);
        var cup = over - Vector3.up * 0.4f;
        c.Turns(over, over - stick - Vector3.up * 0.7f, 0.016f, 0.012f, 2, Cord);
        c.Clover(over - Vector3.up * 0.09f, Quaternion.LookRotation(-c.Way(0f), Vector3.up), 0.045f);
        CloverKnot.ThreeCords(c.g, over - Vector3.up * 0.13f, cup, 0.058f, 0.007f);
        foreach (bool inner in new[] { false, true })
            c.g.Sheet(12, 4, (i, j) =>
            {
                float a = 2f * Mathf.PI * i / 12f, b = Mathf.PI * 0.5f * j / 4f, r = inner ? 0.054f : 0.062f;
                return cup + new Vector3(Mathf.Cos(a) * Mathf.Cos(b) * r, -Mathf.Sin(b) * r, Mathf.Sin(a) * Mathf.Cos(b) * r);
            }, (_, _) => inner ? CityLooks.EggShell : CityLooks.GourdSkin, true, !inner);
    }

    static void TheStumps(CayLaid c)
    {
        var o = CayPlan.Stumps;
        (float s, float a)[] at = { (0f, 0f), (1.7f, 1.5f), (-1.8f, 1.1f), (0.5f, 2.9f), (-1.5f, -1.6f), (2.4f, -1.1f) };
        for (int k = 0; k < Stumps; k++)
        {
            float tall = c.Vary(0.3f, 0.48f), round = c.Vary(0.17f, 0.21f);
            var foot = c.On(o.side + at[k].s, o.ahead + at[k].a, -0.1f);
            var lean = c.Way(c.U() * 360f) * 0.06f;
            c.g.Tube(new[] { foot, foot + Vector3.up * 0.16f, foot + Vector3.up * (tall + 0.1f) + lean }, t => round * (1.35f - 0.35f * Mathf.Min(1f, t * 2.5f)), 9, (_, _) => Bark, null, false);
            c.Slab(CityLooks.HullBleached, foot + Vector3.up * (tall + 0.09f) + lean, round * 2f, round * 2f, 0.05f, Quaternion.FromToRotation(Vector3.up, new Vector3(c.Vary(-0.25f, 0.25f), 1f, c.Vary(-0.25f, 0.25f)).normalized), 9);
            c.Solid("a stump", foot + Vector3.up * (tall * 0.5f + 0.05f), new Vector3(round * 1.8f, tall + 0.1f, round * 1.8f), Quaternion.identity);
        }
        foreach (float a in new[] { 6.4f, 10.2f })
        {
            var mid = c.On(-28.4f - (a - 6.4f) * 0.3f, a, 0.02f);
            var way = c.Way(68f + a);
            RigShapes.Spar(c.g, mid - way * 1.1f, mid + way * 1.1f, 0.15f, 0.13f, CityLooks.Drift, 7);
        }
    }
}

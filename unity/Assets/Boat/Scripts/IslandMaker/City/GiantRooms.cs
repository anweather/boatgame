using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The giant landing from inside (docs/design/studies/city-from-ground/quarters/giant/inside.md): a room's shape as its walls and roof give it (GiantShape), and who lives there laid out in it one of five ways (GiantLay: hammock along the wall, across the back, round a fire in the middle, down both sides of a long table, or under a loft hung for the children), the free side and the door's side told apart so no leaf meets a pot; then the inn with its row of hammocks and its long table, the pontoon store with goods by kind and its loft on ropes up a real ladder, and the hall on the brow: the hearth, the cross-poles everything hangs from, the breath stone over its ring of shells, the year's breaths in knots, and the watchers' stage of logs before the inside of the eye.
public sealed class GiantShape
{
    public float cx, z0, z1;
    public Func<float, float> half;
    public Func<float, float, float> roof;

    public float Least(float from, float to) => Enumerable.Range(0, 5).Min(k => half(Mathf.Lerp(from, to, k / 4f)));
}

public static class GiantRooms
{
    const string WornThicket = GiantGrowth.WornThicket, Thicket = GiantGrowth.Thicket, Weed = GiantGrowth.Weed, WornWeed = GiantGrowth.WornWeed;
    const float Round = 2f * Mathf.PI;

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    public static KitStorey Lit(KitRecipe r, GiantShape s, float doorWide, float high, bool smoked = true)
    {
        float wide = Enumerable.Range(0, 9).Max(k => s.half(Mathf.Lerp(s.z0, s.z1, k / 8f)));
        var room = new KitStorey { lo = V(s.cx - wide - 0.1f, 0f, s.z0 - 0.02f), hi = V(s.cx + wide + 0.1f, high, s.z1 + 0.12f) };
        room.doors.Add(V(s.cx, 1.1f, s.z0));
        r.storeys.Add(room);
        if (!smoked) return room;
        float smoke = Mathf.Lerp(s.z0, s.z1, 0.42f), top = s.roof(0f, smoke);
        room.windows.Add((V(s.cx, top - 0.55f, smoke), 0.42f, CityLooks.Linen));
        return room;
    }

    public static void Clear(KitRecipe r, float x0, float x1, float z0, float z1) => r.Room(V(x0, GiantLandingKit.FloorTop, z0), V(x1, GiantLandingKit.FloorTop + GiantLandingKit.LeafHigh, z1));

    static void SmokeHole(Grown g, GiantShape s)
    {
        float z = Mathf.Lerp(s.z0, s.z1, 0.42f);
        g.Leaf(6, 2, (i, j) => V(s.cx - 0.24f + 0.08f * i, s.roof(-0.24f + 0.08f * i, z) - 0.075f - 0.02f * j, z - 0.2f + 0.2f * j), CityLooks.Linen);
        foreach (float e in new[] { -0.24f, 0.24f }) GiantGrowth.Pole(g, V(s.cx + e, s.roof(e, z) - 0.1f, z - 0.3f), V(s.cx + e, s.roof(e, z) - 0.1f, z + 0.3f), 0.03f, 2);
    }

    static float BackAt(GiantShape s)
    {
        float z = s.z1;
        while (z > s.z0 && s.half(z) < 0.6f) z -= 0.02f;
        return z;
    }

    static void Frame(Grown g, GiantShape s, int ribs, int number)
    {
        for (int k = 0; k < ribs; k++)
        {
            float z = Mathf.Lerp(s.z0 + 0.25f, s.z1 - 0.1f, (k + 0.35f) / ribs), half = s.half(z) - 0.07f;
            var arch = Enumerable.Range(0, 13).Select(i => -half + 2f * half * (0.5f - 0.5f * Mathf.Cos(Mathf.PI * i / 12f))).Select(x => V(s.cx + x, s.roof(x, z) - 0.11f, z)).ToList();
            g.Tube(arch, _ => 0.042f, 6, (_, _) => k % 2 == 0 ? WornThicket : Thicket);
            foreach (float side in new[] { -1f, 1f }) GiantGrowth.Pole(g, V(s.cx + side * half, 0f, z), V(s.cx + side * half, s.roof(half, z) - 0.08f, z), 0.045f, number + k);
        }
        foreach (float x in new[] { -0.5f, 0f, 0.5f })
            g.Tube(Enumerable.Range(0, 9).Select(k => Mathf.Lerp(s.z0 + 0.05f, s.z1 - 0.15f, k / 8f)).Select(z => V(s.cx + x * s.half(z), s.roof(x * s.half(z), z) - 0.17f, z)).ToArray(), _ => 0.035f, 6, (_, _) => Thicket);
    }

    public static void Furnish(KitRecipe r, Grown g, KitStorey room, GiantShape s, GiantHousehold who, int leaf, int seed, bool poor)
    {
        g.within = true;
        bool loft = who.lay == GiantLay.Loft;
        float from = s.z0 - 1.45f, end = BackAt(s) - 0.17f, loftFrom = 3.55f, loftHigh = 1.99f;
        float Roof(Vector3 p) => loft && p.z > loftFrom && p.y < loftHigh ? loftHigh : s.roof(Mathf.Clamp(p.x - s.cx, -s.half(p.z), s.half(p.z)), Mathf.Clamp(p.z, s.z0, s.z1));
        var t = new GiantThings(r, g, room, who, Roof, seed);
        void Side(float side, float z, float reach, Action draw)
        {
            t.number++;
            float at = Mathf.Min(z + from, end - reach);
            t.In(V(s.cx + side * (s.Least(at - reach, at + reach) - 0.05f), 0f, at), side < 0f ? 90f : -90f, draw);
        }
        void Back(Action draw)
        {
            t.number++;
            t.In(V(s.cx, 0f, end), 180f, draw);
        }
        float open = -leaf, wide = who.grown > 1 ? 0.98f : 0.74f, bed = poor ? 1.75f : 1.95f;
        Frame(g, s, poor ? 3 : 4, seed);
        SmokeHole(g, s);
        float High(float to)
        {
            while (to > s.z0 + 1.65f && s.roof(0f, to) < 2.24f) to -= 0.05f;
            return to;
        }
        void Bed(float shift)
        {
            t.Hammock(bed, 0.5f, 0.5f + shift, who.cover, who.second, true, wide);
            if (who.own.StartsWith("a second hammock")) t.Hammock(bed, 1.2f, 0.4f + shift, CityLooks.Linen, who.cover, true, 0.7f);
            if (who.children > 0 && !loft) t.Hammock(1.35f, 1.22f, 0.36f + shift, who.second, who.cover, true, 0.6f);
        }
        t.In(V(s.cx + open * 0.72f, 0f, s.z0 + 0.42f), 0f, () => t.Bell(0f, 0f));
        int hung = seed % 7;
        void Wall(float side, float z)
        {
            if (poor && side == leaf && z < 2.4f) return;
            Side(side, z, 0.45f, () => t.OnTheWall(hung++ * 3 + 1, 0.42f));
        }
        int seats = poor ? 1 : who.People;
        switch (who.lay)
        {
            case GiantLay.Along:
                Side(open, 2.95f, 1f, () => Bed(0f));
                if (who.children == 0) Wall(open, 2.5f);
                Side(open, 4.85f, 0.5f, () => t.Own(who.home));
                Side(leaf, 3.3f, 0.4f, () => t.Fire(0.6f));
                if (poor) Side(leaf, 4.4f, 0.35f, () => t.Store(0.38f, seed));
                else Side(leaf, 4.65f, 0.5f, () => t.Table(0.58f, 0.36f, seats, true, false, false));
                Wall(leaf, 2.2f);
                Back(() => t.Work(who.work));
                t.Lamp(s.cx + open * 0.55f, 1.75f, end - 0.8f, 0.11f);
                Clear(r, s.cx - 0.36f, s.cx + 0.36f, s.z0 + 1f, High(end - (poor ? 1f : 1.1f)));
                break;
            case GiantLay.Across:
            case GiantLay.Loft:
                Back(() => Bed(0f));
                Side(open, 2.55f, 0.6f, () => t.Work(who.work));
                t.Lamp(s.cx + leaf * 0.5f, 1.9f, end - 1.1f, 0.11f);
                if (poor) Side(open, 3.75f, 0.3f, () => t.In(V(0f, 0f, 0.36f), 0f, () => t.Seat(0f, 0f, who.cover)));
                else Side(open, 4f, 0.5f, () => t.Table(0.55f, 0.36f, Mathf.Min(seats, 3), true, false, true));
                Side(leaf, loft ? 4.55f : 3.25f, 0.4f, () => t.Fire(0.6f));
                if (!loft) Side(leaf, 4.35f, 0.4f, () => t.Own(who.home));
                else Side(open, 4.95f, 0.3f, () => t.Own(who.home));
                Wall(leaf, 2.2f);
                Clear(r, s.cx - 0.36f, s.cx + 0.36f, s.z0 + 1f, High(end - 1.15f));
                break;
            case GiantLay.Round:
                t.Mat(s.cx, 4.25f + from, 1.15f, who.cover, CityLooks.DriedWeed);
                t.In(V(s.cx, 0f, 4.25f + from), 0f, () => t.Fire(0f));
                foreach (float a in who.grown > 1 ? new[] { 60f, 180f, 300f } : new[] { 120f, 240f }) t.In(V(s.cx, 0f, 4.25f + from), a, () => t.In(V(0f, 0f, 0.86f), 0f, () => t.Seat(0f, 0f, who.second)));
                Side(open, 2.9f, 1f, () => Bed(-0.08f));
                Side(leaf, 3.35f, 0.55f, () => t.Work(who.work));
                t.Lamp(s.cx + leaf * 0.75f, 1.85f, 3f + from, 0.12f);
                Side(open, 4.95f, 0.4f, () => t.Own(who.home));
                Back(() => t.Table(0.5f, 0.32f, 2, false, false, false));
                Clear(r, s.cx - 0.38f, s.cx + 0.38f, s.z0 + 1f, s.z0 + 1.7f);
                break;
            default:
                t.In(V(s.cx, 0f, 4.05f + from), 90f, () => t.Table(0.78f, 0f, Mathf.Max(3, who.People), true, true, false));
                Side(open, 2.75f, 1f, () => Bed(-0.1f));
                Side(leaf, 3.05f, 0.35f, () => t.Own(who.home));
                Side(leaf, 4.5f, 0.55f, () => t.Work(who.work));
                t.Lamp(s.cx + open * 0.6f, 1.85f, 2.5f + from, 0.12f);
                Back(() => t.Fire(0.5f));
                Side(open, 4.75f, 0.4f, () => t.Shelf(0.42f, 1.25f, 4));
                Side(open, 4.75f, 0.4f, () => t.Store(0.4f, seed));
                Clear(r, s.cx - 0.38f, s.cx + 0.38f, s.z0 + 1f, s.z0 + 1.65f);
                break;
        }
        if (who.lay != GiantLay.Round) t.Mat(s.cx, s.z0 + 1.9f, 0.62f, who.cover, who.second);
        if (loft) Loft(t, s, leaf, loftFrom, loftHigh, who);
        g.within = false;
    }

    static void Loft(GiantThings t, GiantShape s, float leaf, float from, float high, GiantHousehold who)
    {
        float to = s.z1 - 0.35f;
        for (float z = from; z < to; z += 0.16f)
        {
            float half = s.half(z) - 0.12f;
            t.Stick(V(s.cx - half, high + 0.05f, z), V(s.cx + half, high + 0.05f, z), 0.075f, z % 0.48f < 0.16f ? WornThicket : Thicket);
        }
        foreach (float x in new[] { -1.4f, -0.5f, 0.5f, 1.4f })
            foreach (float z in new[] { from + 0.05f, to - 0.3f }) t.Cord(V(s.cx + x, high, z), V(s.cx + x, s.roof(x, z) - 0.12f, z), 0.032f, CityLooks.GreatRope);
        for (int k = 0; k < 4; k++)
        {
            float x = -1.2f + 0.8f * k;
            CapGrowth.Boulder(t.g, V(s.cx + x, high + 0.16f, from + 1.1f), V(0.36f, 0.11f, 0.55f), 0f, k, CityLooks.DriedWeed);
            CapGrowth.Boulder(t.g, V(s.cx + x, high + 0.22f, from + 0.97f), V(0.31f, 0.1f, 0.36f), 0f, k + 3, k % 2 == 0 ? who.cover : k == 1 ? CityLooks.Woad : CityLooks.Linen);
        }
        for (int k = 0; k < 2; k++) t.Cord(V(s.cx - leaf * 0.35f, high + 0.35f + 0.25f * k, from), V(s.cx - leaf * 1.7f, high + 0.35f + 0.25f * k, from), 0.022f, CityLooks.Dulse, 0.04f);
        Ladder(t.r, t.g, V(s.cx + leaf * 0.98f, 0f, from - 0.72f), V(s.cx + leaf * 0.98f, high + 0.85f, from - 0.02f), 0.24f, 0.27f, high);
        t.Lamp(s.cx + leaf * 0.2f, high + 0.75f, from + 0.7f, 0.1f);
    }

    public static void Ladder(KitRecipe r, Grown g, Vector3 foot, Vector3 top, float half, float every, float to)
    {
        r.climbs.Add(new KitClimb("the ladder to the loft", Enumerable.Range(0, Mathf.FloorToInt((to + 0.05f) / every) + 1).Select(k => Vector3.Lerp(foot, top, k * every / (top.y - foot.y)))));
        g.Ladder(foot, Vector3.Lerp(foot, top, to / (top.y - foot.y)), 2f * half);
        foreach (float x in new[] { -half, half }) GiantGrowth.Pole(g, foot + V(x, 0f, 0f), top + V(x, 0f, 0f), 0.042f, 3);
        for (float y = every; y <= to + 0.05f; y += every)
        {
            var at = Vector3.Lerp(foot, top, y / (top.y - foot.y));
            g.Tube(new[] { at - V(half + 0.07f, 0f, 0f), at + V(half + 0.07f, 0f, 0f) }, _ => 0.032f, 6, (_, _) => Thicket);
            foreach (float x in new[] { -half, half }) GiantGrowth.Turns(g, at + V(x, 0f, 0f), Vector3.up, 0.045f, 2, 0.011f);
        }
    }

    public static void Inn(KitRecipe r, Grown g, KitStorey room, GiantShape s, GiantHousehold who)
    {
        g.within = true;
        var t = new GiantThings(r, g, room, who, p => s.roof(Mathf.Clamp(p.x - s.cx, -s.half(p.z), s.half(p.z)), Mathf.Clamp(p.z, s.z0, s.z1)), 60) { shine = 0.9f };
        Frame(g, s, 5, 60);
        for (int k = 0; k < 2; k++)
        {
            float z = s.z0 + 1.65f + 2.6f * k, x = s.cx - s.Least(z - 1f, z + 1f) + 0.05f;
            t.In(V(x, 0f, z), 90f, () =>
            {
                t.Hammock(1.95f, 0.45f, 0.5f, k == 0 ? CityLooks.DulseWeave : CityLooks.Woad, CityLooks.Linen, true, 0.78f);
                t.Hammock(1.95f, 1.25f, 0.42f, k == 0 ? CityLooks.DriedWeed : CityLooks.Madder, CityLooks.OldWeed, k == 1, 0.74f);
                foreach (float o in new[] { -1.26f, 1.26f })
                {
                    t.Stick(V(o, 0f, 0.62f), V(o, t.Up(o, 0.62f), 0.62f), 0.07f, CityLooks.OldLog);
                    GiantGrowth.Turns(g, V(o, 1.15f, 0.62f), Vector3.up, 0.08f, 5, 0.02f, CityLooks.Dulse);
                }
            });
        }
        float right = s.cx + 1.35f;
        t.In(V(right + 0.1f, 0f, s.z0 + 3.15f), 90f, () => t.Table(1.15f, 0f, 6, true, true, false));
        t.In(V(right + 0.1f, 0f, s.z0 + 3.15f), 90f, () =>
        {
            foreach (float x in new[] { -0.95f, 0.95f }) foreach (float z in new[] { -0.55f, 0.55f }) t.Seat(x, z, CityLooks.DulseWeave);
        });
        t.In(V(s.cx + s.Least(s.z0 + 0.6f, s.z0 + 1.5f) - 0.05f, 0f, s.z0 + 1.05f), -90f, () => t.Work(GiantWork.Cook));
        t.In(V(s.cx, 0f, s.z1 - 0.06f), 180f, () =>
        {
            t.Fire(0.75f, false);
            t.In(V(-1.1f, 0f, 0f), 0f, () => t.Work(GiantWork.Water));
            t.In(V(1.05f, 0f, 0f), 0f, () => t.Own("the inn"));
        });
        t.In(V(s.cx - 0.85f, 0f, s.z0 + 0.35f), 0f, () => t.Bell(0f, 0f));
        t.Lamp(s.cx - 0.5f, 2.32f, s.z0 + 1.5f, 0.15f);
        t.Lamp(s.cx - 0.5f, 2.3f, s.z0 + 3.9f, 0.15f);
        t.Mat(s.cx - 0.35f, s.z0 + 2.6f, 0.85f, CityLooks.DulseWeave, CityLooks.DriedWeed);
        Clear(r, s.cx - 0.75f, s.cx + 0.3f, s.z0 + 1.15f, s.z1 - 1.5f);
        g.within = false;
    }

    public static void Store(KitRecipe r, Grown g, KitStorey room, GiantShape s)
    {
        g.within = true;
        const float loft = 2.42f, from = 8.2f, ladder = 7.35f, aside = -0.42f;
        var t = new GiantThings(r, g, room, GiantHousehold.Of("the big family's house"), p => p.z > from && p.y < loft && Mathf.Abs(p.x - s.cx) < 2.1f ? loft : s.roof(p.x - s.cx, p.z), 91) { shine = 0.9f };
        foreach (float z in new[] { 4f, 11f }) room.windows.Add((V(s.cx, 3.4f, z), 0.6f, CityLooks.Linen));
        for (int k = 0; k < 6; k++)
        {
            float z = 3.85f + 1.88f * k;
            foreach (float side in new[] { -1f, 1f })
            {
                float x = side * 2.25f;
                t.In(V(s.cx + x, 0f, z), side < 0f ? 90f : -90f, () =>
                {
                    switch ((k * 2 + (side > 0f ? 1 : 0)) % 6)
                    {
                        case 0: for (int i = 0; i < 3; i++) GiantLandingYards.Stack(g, V(-0.6f + 0.6f * i, 0.02f, 0.3f), 8 + 3 * i, i + k, 0.75f); break;
                        case 1: for (int i = 0; i < 4; i++) t.HungSkin(-0.7f + 0.46f * i, 0.55f, 0.45f, 0.8f, i % 2 == 0 ? CityLooks.OldLog : CityLooks.OldWeed); break;
                        case 2: for (int i = 0; i < 5; i++) GiantLandingYards.Coil(g, V(-0.45f + 0.9f * (i % 2), 0.02f + 0.36f * (i / 2), 0.4f), 0.42f - 0.03f * i, i == 3 ? CityLooks.Dulse : null); break;
                        case 3: for (int i = 0; i < 3; i++) GiantLandingYards.Basket(g, V(-0.65f + 0.62f * i, 0.02f, 0.42f), 0.3f, i + k, i == 0 ? CityLooks.Stockfish : i == 1 ? GiantGrowth.Pearl : CityLooks.Dulse); t.Store(0.9f, 30 + k); break;
                        case 4: t.Store(0.95f, 50 + k); for (int i = 0; i < 6; i++) GiantLandingWorks.Fish(g, V(-0.75f + 0.3f * i, 1.9f, 0.55f), 0.5f, i); break;
                        default: for (int i = 0; i < 9; i++) t.Stick(V(-0.95f, 0.1f + 0.14f * (i / 3), 0.15f + 0.15f * (i % 3)), V(0.95f, 0.12f + 0.14f * (i / 3), 0.17f + 0.15f * (i % 3)), 0.065f, i % 3 == 1 ? WornThicket : Thicket); break;
                    }
                });
            }
        }
        for (float z = from; z < 13.6f; z += 0.2f) t.Stick(V(s.cx - 1.95f, loft + 0.06f, z), V(s.cx + 1.95f, loft + 0.06f, z), 0.095f, z % 0.6f < 0.2f ? WornThicket : Thicket);
        foreach (float x in new[] { -1.8f, 1.8f }) foreach (float z in new[] { from + 0.1f, 10.8f, 13.4f }) t.Cord(V(s.cx + x, loft, z), V(s.cx + x * 0.55f, s.roof(x * 0.55f, z) - 0.1f, z), 0.07f, CityLooks.GreatRope);
        foreach (var (x, z, k) in new[] { (-1.2f, 9.4f, 0), (1.25f, 9.7f, 1), (-1.15f, 11.2f, 2), (1.2f, 11.6f, 3), (0f, 12.9f, 4) })
        {
            CapGrowth.Boulder(g, V(s.cx + x, loft + 0.42f, z), V(0.5f, 0.34f, 0.55f), 25f * k, k, k % 2 == 0 ? CityLooks.DriedWeed : WornWeed);
            GiantGrowth.Net(g, (u, v) => V(s.cx + x - 0.6f + 1.2f * u, loft + 0.16f + 0.72f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * v)), 0.6f) * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * (0.12f + 0.76f * u))), 0.5f), z - 0.65f + 1.3f * v), 5, 5, 0.014f);
        }
        foreach (float y in new[] { 0.5f, 0.95f }) t.Cord(V(s.cx + aside + 0.45f, loft + 0.1f + y, from), V(s.cx + 1.8f, loft + 0.1f + y, from), 0.045f, y > 0.6f ? CityLooks.Dulse : CityLooks.GreatRope, 0.06f);
        Ladder(r, g, V(s.cx + aside, 0f, ladder), V(s.cx + aside, loft + 1.1f, from + 0.1f), 0.3f, 0.28f, loft);
        for (int k = 0; k < 3; k++) t.Lamp(s.cx + (k == 2 ? 0.9f : 0.25f), k == 2 ? 3.4f : 2.3f, new[] { 4f, 7f, 10.6f }[k], 0.17f, k == 0);
        t.In(V(s.cx + 1.32f, 0f, 2.9f), 0f, () => t.Bell(0f, 0f));
        Clear(r, s.cx - 0.55f, s.cx + 1.1f, 3.1f, ladder - 0.45f);
        Clear(r, s.cx + 0.25f, s.cx + 1.1f, 3.1f, 13.2f);
        r.Room(V(s.cx - 0.42f, loft + 0.16f, from + 0.2f), V(s.cx + 0.42f, loft + 0.16f + 1.95f, 11.9f));
        g.within = false;
    }

    public static void Hall(KitRecipe r, Grown g, KitStorey room, GiantShape s, float eyeAt, float eyeUp)
    {
        g.within = true;
        const float cross = 4.3f, stage = 1.05f;
        var t = new GiantThings(r, g, room, GiantHousehold.Of("the breath-counter's house"), p => p.y < cross ? cross : s.roof(p.x - s.cx, p.z), 33) { shine = 2.1f };
        for (int k = 0; k < 7; k++) room.windows.Add((V(s.cx, 5.7f, 5.6f + 3f * k), 1.2f, CityLooks.Linen));
        Frame(g, s, 8, 33);
        for (int k = 0; k < 9; k++)
        {
            float z = 4.6f + 3f * k, half = s.half(z) + 0.05f;
            foreach (float o in new[] { -0.09f, 0.09f }) GiantGrowth.Pole(g, V(s.cx - half, cross + 0.06f, z + o), V(s.cx + half, cross + 0.06f, z + o), 0.085f, k);
            foreach (float x in new[] { -1f, 1f }) t.Cord(V(s.cx + x * half * 0.5f, cross + 0.1f, z), V(s.cx + x * half * 0.5f, s.roof(half * 0.5f, z) - 0.15f, z), 0.05f, CityLooks.GreatRope);
            GiantGrowth.Turns(g, V(s.cx, cross + 0.06f, z), Vector3.right, 0.2f, 5, 0.035f, k % 2 == 0 ? CityLooks.Dulse : null);
        }
        t.In(V(s.cx, 0f, 10.2f), 0f, () => t.Fire(0f, true));
        t.Mat(s.cx, 10.2f, 2.1f, CityLooks.DulseWeave, CityLooks.DriedWeed);
        for (int k = 0; k < 6; k++)
        {
            float a = 60f * k + 30f;
            t.In(V(s.cx, 0f, 10.2f), a, () => t.In(V(0f, 0f, 1.75f), 0f, () => t.Seat(0f, 0f, k % 2 == 0 ? CityLooks.DulseWeave : CityLooks.Bleached)));
        }
        t.In(V(s.cx + 2.55f, 0f, 15.6f), 90f, () =>
        {
            t.Table(1.7f, 0f, 6, true, true, false);
            foreach (float x in new[] { -1.35f, 1.35f }) foreach (float z in new[] { -0.55f, 0.55f }) t.Seat(x, z, CityLooks.Bleached);
        });
        float stone = 15.4f;
        t.Cord(V(s.cx - 1.1f, 0.62f, stone), V(s.cx - 1.1f, s.roof(-1.1f, stone) - 0.2f, stone), 0.045f, CityLooks.Dulse);
        g.Tube(new[] { V(s.cx - 1.1f, 0.68f, stone), V(s.cx - 1.1f, 0.5f, stone), V(s.cx - 1.1f, 0.3f, stone), V(s.cx - 1.1f, 0.12f, stone) }, u => 0.17f * (1.15f - u), 11, (_, _) => CityLooks.Slate);
        for (int k = 0; k < 22; k++) foreach (float reach in new[] { 0.42f, 0.72f }) CapGrowth.Puffball(g, V(s.cx - 1.1f + reach * Mathf.Cos(Round * k / 22f), 0.05f, stone + reach * Mathf.Sin(Round * k / 22f)), reach > 0.5f ? 0.055f : 0.038f, k, k % 11 == 0 ? CityLooks.Dulse : GiantGrowth.Pearl);
        for (int k = 0; k < 34; k++)
        {
            float x = -3.3f + 0.2f * k;
            if (Mathf.Abs(x) < 0.62f) continue;
            GiantGrowth.KnottedCord(g, V(s.cx + x, cross, 25.6f + 0.05f * (k % 2)), 2.6f + 0.5f * Mathf.Sin(0.7f * k), 9 + k % 4, k, k % 5 == 2 ? CityLooks.Dulse : k % 2 == 0 ? CityLooks.Bleached : CityLooks.GreatRope);
        }
        for (int k = 0; k < 3; k++)
        {
            float z = 5.9f + 7f * k;
            t.In(V(s.cx + s.Least(z - 1f, z + 1f) - 0.1f, 0f, z), -90f, () =>
            {
                t.Hammock(2f, 0.5f, 0.55f, k % 2 == 0 ? CityLooks.DulseWeave : CityLooks.DriedWeed, CityLooks.Linen, true, 0.8f);
                t.Hammock(2f, 1.45f, 0.5f, k % 2 == 0 ? CityLooks.Woad : CityLooks.OldWeed, CityLooks.Bleached, k == 1, 0.76f);
            });
        }
        t.In(V(s.cx - s.Least(4.6f, 7f) + 0.1f, 0f, 5.8f), 90f, () => t.Work(GiantWork.Drums));
        t.In(V(s.cx - s.Least(7.5f, 9f) + 0.1f, 0f, 8.3f), 90f, () => t.Store(0.8f, 4));
        t.In(V(s.cx - s.Least(12f, 14f) + 0.1f, 0f, 12.9f), 90f, () => t.Work(GiantWork.Tally));
        t.In(V(s.cx + s.Least(22f, 24f) - 0.1f, 0f, 23.2f), -90f, () => t.Work(GiantWork.Lashing));
        float wall = s.cx - s.Least(eyeAt - 2.4f, eyeAt + 2.4f) + 0.12f, edge = wall + 2.05f;
        for (float z = eyeAt - 2.5f; z < eyeAt + 2.5f; z += 0.2f) t.Stick(V(wall, stage - 0.09f, z), V(edge, stage - 0.09f, z), 0.095f, z % 0.6f < 0.2f ? WornThicket : Thicket);
        foreach (float z in new[] { eyeAt - 2.3f, eyeAt, eyeAt + 2.3f }) foreach (float x in new[] { wall + 0.15f, edge - 0.12f }) t.Stick(V(x, 0f, z), V(x, stage - 0.15f, z), 0.09f, CityLooks.OldLog);
        for (int k = 0; k < 5; k++)
            foreach (float o in new[] { -0.07f, 0.07f }) t.Stick(V(edge + 1.32f - 0.29f * k + o, 0.13f + 0.185f * k, eyeAt - 0.75f), V(edge + 1.32f - 0.29f * k + o, 0.13f + 0.185f * k, eyeAt + 0.75f), 0.075f, k % 2 == 0 ? Thicket : WornThicket);
        foreach (float z in new[] { eyeAt - 0.8f, eyeAt + 0.8f }) t.Stick(V(edge + 1.45f, 0.02f, z), V(edge - 0.05f, stage - 0.1f, z), 0.07f, CityLooks.OldLog);
        foreach (float side in new[] { -1f, 1f })
        {
            foreach (float z in new[] { eyeAt + side * 0.95f, eyeAt + side * 2.4f }) t.Stick(V(edge - 0.08f, stage, z), V(edge - 0.08f, stage + 0.95f, z), 0.05f);
            foreach (float y in new[] { 0.5f, 0.88f }) t.Cord(V(edge - 0.08f, stage + y, eyeAt + side * 0.95f), V(edge - 0.08f, stage + y, eyeAt + side * 2.4f), 0.045f, y > 0.6f ? CityLooks.Dulse : CityLooks.GreatRope, 0.05f);
            t.In(V(wall + 1.15f, stage, eyeAt + side * 1.25f), -90f, () => t.Seat(0f, 0f, side < 0f ? CityLooks.DulseWeave : CityLooks.Woad));
        }
        t.In(V(edge + 0.9f, 0f, eyeAt - 2.6f), 0f, () => t.Bell(0f, 0f));
        Vector3 Eye(float a, float b, float proud) => V(wall + 0.02f + proud + 0.25f * (1f - a * a) * (1f - b * b), eyeUp + 0.3f * (1f - a * a) - 0.2f + 1.25f * Mathf.Pow(Mathf.Max(0f, 1f - a * a), 0.8f) * b, eyeAt + 3.2f * a);
        g.Leaf(18, 6, (i, j) => Eye(-1f + i / 9f, -1f + j / 3f, 0f), CityLooks.PearlLit);
        foreach (var (reach, proud, look) in new[] { (0.95f, 0.05f, CityLooks.Dulse), (0.4f, 0.09f, CityLooks.HideDark) })
            foreach (bool turned in new[] { false, true }) g.Sheet(20, 2, (i, j) => Eye(Mathf.Cos(Round * i / 20f) * reach * (1f - j / 2f) / 3.2f, Mathf.Sin(Round * i / 20f) * reach * (1f - j / 2f) / 1.25f, proud), (_, _) => look, true, turned);
        for (int k = 1; k < 8; k++) if (k is not (3 or 4 or 5)) g.Tube(new[] { Eye(-1f + k / 4f, -1f, 0.02f), Eye(-1f + k / 4f, 0f, 0.03f), Eye(-1f + k / 4f, 1f, 0.02f) }, _ => 0.04f, 6, (_, _) => Thicket);
        foreach (float b in new[] { -1f, 1f }) g.Tube(Enumerable.Range(0, 19).Select(k => Eye(-1f + k / 9f, b, 0.03f)).ToArray(), _ => 0.12f, 8, (_, _) => WornThicket);
        room.small.Add((V(wall + 0.7f, eyeUp, eyeAt - 1.4f), 0.9f, CityLooks.PearlLit));
        room.small.Add((V(wall + 0.7f, eyeUp, eyeAt + 1.4f), 0.9f, CityLooks.PearlLit));
        foreach (var (x, z) in new[] { (-2.6f, 7.6f), (2.6f, 7.6f), (-2.4f, 13.6f), (0.6f, 19.6f), (2.6f, 22.6f), (-2.9f, 18.9f), (-1.6f, 27.4f), (1.6f, 27.4f) }) t.Lamp(s.cx + x, 2.7f, z, 0.24f);
        room.lamp = V(s.cx + 2.55f, 2.2f, 15.6f);
        Clear(r, s.cx - 2.45f, s.cx + 2.45f, 4.4f, 7.9f);
        Clear(r, s.cx - 3.1f, s.cx - 1.95f, 7.8f, 12.5f);
        Clear(r, s.cx - 3f, s.cx + 0.2f, 12.45f, 14.4f);
        Clear(r, s.cx - 0.3f, s.cx + 1.4f, 14.3f, 25f);
        g.within = false;
    }
}

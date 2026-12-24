using System;
using UnityEngine;
using static GiantLandingKit;
using static GiantLandingShell;

// The giant landing's common places: the inn, the store under its tent and the well house over the blowhole, with the signs and drums they hang.
public static class GiantLandingCommons
{
    const string Scale = GiantGrowth.Scale;

    static void Sign(Grown g, Vector3 foot, float high, string thing, int number)
    {
        GiantGrowth.Pole(g, foot, foot + Vector3.up * high, 0.055f, number);
        GiantGrowth.Pole(g, foot + new Vector3(-0.55f, high - 0.18f, 0f), foot + new Vector3(0.55f, high - 0.12f, 0f), 0.035f, number + 1);
        GiantGrowth.Turns(g, foot + Vector3.up * (high - 0.15f), Vector3.right, 0.06f, 3, 0.018f);
        for (int k = 0; k < 6; k++) GiantGrowth.KnottedCord(g, foot + new Vector3(-0.45f + 0.18f * k, high - 0.15f, -0.02f), 0.5f + 0.35f * Mathf.Sin(1f + k), 2 + k % 3, number + k);
        CapGrowth.Puffball(g, foot + Vector3.up * (high + 0.1f), 0.12f, number, GiantGrowth.Pearl);
        if (thing != "cup") return;
        var at = foot + new Vector3(0f, high - 1.15f, -0.08f);
        g.Tube(new[] { at, at + Vector3.up * 0.06f, at + Vector3.up * 0.22f, at + Vector3.up * 0.4f }, t => 0.1f + 0.14f * t, 12, (_, _) => GiantGrowth.Pearl);
        CapGrowth.Rope(g, foot + new Vector3(0f, high - 0.15f, -0.08f), at + Vector3.up * 0.4f, 0f, 0.02f, 1);
    }

    public static void InnOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var g = new Grown(r) { thrifty = true };
        float cx = h.wide * 0.5f, half = cx - 0.15f, porch = 2.6f;
        var f = new ShellForm { at = new Vector3(cx, 0f, 0f), half = half, eaves = h.eaves, rise = h.rise, front = porch - 0.6f, wall = porch, ends = h.deep - 0.8f, back = h.deep - 0.05f, lip = 1.2f, droop = 0.4f, close = 0.86f, number = 77, bands = 3, rows = 15, across = 13, crest = true };
        Raft(r, g, h, ground, 0.3f, h.wide - 0.3f, 0f, h.deep - 0.9f);
        GiantGrowth.Shell(g, f);
        var shape = Shape(f, porch, h.deep - 0.8f, 0.38f);
        var room = GiantRooms.Lit(r, shape, 1.2f, 4.8f);
        Walls(r, g, f, porch, h.deep - 0.8f, 0.34f, 1.2f, DoorHigh, true, room);
        Hoop(g, f, 0.012f, 0.07f, 1.4f, h.seed);
        Vector3 Awning(float u, float v) => new(Mathf.Lerp(0.05f, h.wide - 0.05f, u), Mathf.Lerp(2.75f, 2.35f, v) - 0.12f * Mathf.Sin(Mathf.PI * u * 3f) * Mathf.Sin(Mathf.PI * u * 3f), Mathf.Lerp(porch - 0.5f, -0.5f, v));
        g.shown = GrownShown.Whole;
        GiantGrowth.Woven(g, Awning, 30, 12, 0.035f);
        g.shown = GrownShown.Plain;
        g.Leaf(1, 1, (i, j) => Awning(i, j), Weed);
        g.shown = GrownShown.Always;
        for (int k = 0; k < 4; k++)
        {
            float x = Mathf.Lerp(0.2f, h.wide - 0.2f, k / 3f), low = ground(new Vector2(x, -0.35f));
            GiantGrowth.Pole(g, new Vector3(x, low, -0.35f), new Vector3(x, 2.65f, -0.35f), 0.075f, k);
            GiantGrowth.Pad(g, new Vector3(x, low, -0.35f), 0.28f, k);
            if (k < 3) GiantGrowth.Lamp(r, g, new Vector3(Mathf.Lerp(0.2f, h.wide - 0.2f, (k + 0.5f) / 3f), 2.36f, -0.4f), 0.35f, 0.19f);
        }
        GiantGrowth.Pole(g, new Vector3(-0.2f, 2.42f, -0.36f), new Vector3(h.wide + 0.2f, 2.42f, -0.36f), 0.065f, 6);
        foreach (float x in new[] { 1.1f, h.wide - 1.1f })
        {
            foreach (float s in new[] { -0.32f, 0.32f }) CapGrowth.Rope(g, new Vector3(x + s, 2.4f, 1f), new Vector3(x + s, 0.48f, 1f), 0f, 0.025f, 1);
            r.Box(WornThicket, new Vector3(x - 0.42f, 0.44f, 0.82f), new Vector3(x + 0.42f, 0.49f, 1.18f));
        }
        Poled(g, cx, z => GiantGrowth.Narrowed(f, (z - f.front) / f.Length) - 0.35f, porch - 0.2f, h.deep - 0.81f);
        Stairs(r, g, cx, 1.8f, 0.45f, ground);
        Entered(r, cx, porch, 1.2f, LeafHigh);
        GiantRooms.Inn(r, g, room, shape, GiantHousehold.Of(h.household.name));
        Sign(g, new Vector3(-0.35f, ground(new Vector2(-0.35f, 0.2f)), 0.2f), 3.4f - ground(new Vector2(-0.35f, 0.2f)), "cup", 5);
    }

    public static void Tent(KitRecipe r, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var g = new Grown(r) { thrifty = true };
        float cx = h.wide * 0.5f, ridge = h.eaves + h.rise, z0 = 0.9f, z1 = h.deep - 0.5f;
        const int frames = 6;
        Raft(r, g, h, ground, 0.6f, h.wide - 0.6f, 0f, h.deep - 0.3f, 0.3f);
        float Sag(float t) => ridge - 0.5f * Mathf.Sin(Mathf.PI * Mathf.Repeat(t * (frames - 1f), 1f)) * 0.35f;
        for (int k = 0; k < frames; k++)
        {
            float z = Mathf.Lerp(z0, z1, k / (frames - 1f));
            foreach (float side in new[] { -1f, 1f })
            {
                float foot = ground(new Vector2(cx + side * (cx + 0.1f), z));
                GiantGrowth.Pole(g, new Vector3(cx + side * (cx + 0.1f), foot, z), new Vector3(cx - side * 0.75f, ridge + 0.95f, z + 0.05f * side), 0.1f, k * 2 + (int)side);
                GiantGrowth.Pad(g, new Vector3(cx + side * (cx + 0.1f), foot, z), 0.38f, k);
            }
            GiantGrowth.Turns(g, new Vector3(cx, ridge + 0.1f, z), Vector3.forward, 0.2f, 5, 0.035f, k is 0 or frames - 1 ? CityLooks.Dulse : null);
        }
        GiantGrowth.Pole(g, new Vector3(cx, ridge, -0.4f), new Vector3(cx, ridge, h.deep + 0.3f), 0.09f, 3);
        Vector3 Side(float side, float u, float v)
        {
            float z = Mathf.Lerp(-0.1f, h.deep - 0.1f, u), panel = Mathf.Sin(Mathf.PI * Mathf.Repeat(u * (frames - 1f), 1f));
            float x = cx + side * Mathf.Lerp(0.05f, cx - 0.1f, v), y = Mathf.Lerp(Sag(u), -0.12f, v) - 0.3f * panel * Mathf.Sin(Mathf.PI * v);
            return new Vector3(x, y + 0.08f, z);
        }
        g.shown = GrownShown.Whole;
        foreach (float side in new[] { -1f, 1f })
        {
            GiantGrowth.Woven(g, (u, v) => Side(side, u, v), 80, 30, 0.04f, CityLooks.OldWeed, CityLooks.DriedWeed, within: new Vector3(cx, 0.5f, 6f), indoors: p => p.y > 0f && p.z > z0 + 0.6f && p.z < h.deep - 0.4f);
            GiantGrowth.Woven(g, (u, v) => Side(side, u, 0.97f) - new Vector3(side * 0.12f * v, 0.6f * v, 0f), 80, 5, 0.02f, CityLooks.OldWeed, CityLooks.DriedWeed, within: new Vector3(cx, -0.3f, 6f), indoors: _ => false);
            GiantGrowth.Net(g, (u, v) => Side(side, 0.05f + 0.9f * u, 0.42f + 0.56f * v) + new Vector3(side * 0.16f, 0.12f, 0f), 20, 6, 0.022f);
        }
        GiantGrowth.Woven(g, (u, v) => { float t = Mathf.Lerp(0.002f, 0.998f, u), x = -0.42f + 0.84f * v; return Side(Mathf.Sign(x), t, Mathf.Abs(x) / (cx - 0.15f)) + new Vector3(0f, 0.05f, 0f); }, 60, 4, 0.02f);
        g.shown = GrownShown.Plain;
        foreach (float side in new[] { -1f, 1f }) g.Leaf(1, 1, (i, j) => Side(side, i, j), Weed);
        g.shown = GrownShown.Always;
        float wall = z0 + 0.6f, wide = 2.2f, high = 2.4f, door = wide * 0.5f + 0.04f;
        float Slope(float x) => Mathf.Lerp(ridge, -0.12f, Mathf.Abs(x) / (cx - 0.1f)) - 0.12f;
        foreach (float z in new[] { wall, h.deep - 0.4f })
            foreach (float side in new[] { -1f, 1f })
            {
                bool front = z < 3f;
                float from = front ? door : 0f;
                GiantGrowth.Woven(g, (u, v) => new Vector3(cx + side * Mathf.Lerp(from, cx - 0.35f, u), v * Slope(Mathf.Lerp(from, cx - 0.35f, u)), z), 14, 14, 0.03f);
                if (!front) continue;
                GiantGrowth.Woven(g, (u, v) => new Vector3(cx + side * door * u, Mathf.Lerp(high + 0.05f, Slope(door * u), v), z), 6, 8, 0.03f);
                GiantGrowth.Pole(g, new Vector3(cx + side * (door + 0.05f), 0f, z - 0.03f), new Vector3(cx + side * (door + 0.05f), Slope(door), z - 0.03f), 0.08f, 5);
            }
        g.within = true;
        g.Sheet(6, 10, (i, j) => new Vector3(Mathf.Lerp(0.7f, h.wide - 0.7f, i / 6f), FloorTop, Mathf.Lerp(wall, z1, j / 10f)), (_, j) => j % 2 == 0 ? Thicket : WornThicket);
        g.within = false;
        Stairs(r, g, cx, 2.6f, 0.2f, ground);
        Entered(r, cx, wall, wide, high, true);
        var shape = new GiantShape { cx = cx, z0 = wall, z1 = h.deep - 0.4f, half = _ => cx - 0.9f, roof = (x, _) => Slope(x) - 0.25f };
        var room = GiantRooms.Lit(r, shape, wide, 5.6f);
        GiantRooms.Store(r, g, room, shape);
        GiantGrowth.Lamp(r, g, new Vector3(cx + 0.5f, ridge - 0.5f, 0.2f), 0.7f, 0.24f);
        GiantGrowth.Lamp(r, g, new Vector3(cx - 0.6f, ridge - 0.6f, 0.2f), 1.05f, 0.2f);
    }

    public static void Well(KitRecipe r, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var g = new Grown(r) { thrifty = true };
        var mid = new Vector3(h.wide * 0.5f, 0f, h.deep * 0.5f);
        Vector3 On(float a, float reach, float up) => mid + new Vector3(Mathf.Cos(a) * reach, up, Mathf.Sin(a) * reach);
        float Low(float a, float reach) => ground(new Vector2(mid.x + Mathf.Cos(a) * reach, mid.z + Mathf.Sin(a) * reach));
        const int frames = 9;
        g.Sheet(36, 5, (i, j) => On(Round * i / 36f, 3.35f * (1f - j / 5f), -0.42f + 0.012f * CapGrowth.Wave(Round * i / 36f + j, 4, 2, 6)), (_, j) => j == 0 ? CityLooks.HidePale : CityLooks.Slate, true);
        g.Sheet(40, 4, (i, j) =>
        {
            float a = Round * i / 40f, v = j / 4f, lip = 1f + 0.05f * CapGrowth.Wave(a, 9, 3, 7);
            return On(a, Mathf.Lerp(4.6f, 2.75f, v) * lip, Mathf.Lerp(Low(a, 4.6f) - 0.08f, -0.5f, Mathf.Pow(v, 3f)) + 0.62f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, v * 1.12f)));
        }, (_, j) => j == 3 ? CityLooks.HideDark : j == 2 ? CityLooks.HidePale : CityLooks.Hide, true);
        for (int k = 0; k < frames; k++)
        {
            float a = Round * (k + 0.25f) / frames, next = Round * (k + 1.25f) / frames;
            foreach (float s in new[] { -0.13f, 0.13f })
            {
                float foot = Low(a + s, 4.85f);
                GiantGrowth.Pole(g, On(a + s, 4.85f, foot), On(a - 0.4f * s, 3.7f, h.eaves + 0.75f), 0.085f, k * 2 + (s > 0f ? 1 : 0));
                GiantGrowth.Pad(g, On(a + s, 4.85f, foot), 0.3f, k);
            }
            GiantGrowth.Turns(g, On(a, 3.86f, h.eaves + 0.2f), On(a, 3.7f, 1f) - On(a, 4.85f, 0f), 0.17f, 5, 0.03f, k % 3 == 0 ? CityLooks.Dulse : null);
            GiantGrowth.Pole(g, On(a, 3.9f, h.eaves), On(next, 3.9f, h.eaves), 0.065f, k);
            if (k % 3 == 1) continue;
            GiantGrowth.Lamp(r, g, On((a + next) * 0.5f, 3.75f, h.eaves), 0.35f + 0.2f * (k % 2), 0.21f);
        }
        Vector3 Petal(float u, float v)
        {
            float a = u, flare = Mathf.Lerp(3.2f, 5.35f, v), up = h.eaves + 0.35f + 1.25f * Mathf.Pow(v, 0.7f) + 0.1f * Mathf.Sin(frames * a);
            return On(a, flare, up);
        }
        g.shown = GrownShown.Whole;
        for (int row = 1; row >= 0; row--)
        {
            int n = 20;
            for (int k = 0; k < n; k++)
                foreach (bool under in new[] { false, true })
                {
                    float a = Round * (k + 0.5f * row) / n, off = under ? -0.05f - 0.07f * row - 0.03f * (k % 2) : 0f;
                    string look = under ? k % 3 == row ? GiantGrowth.WornScale : Scale : k % 7 == 3 ? CityLooks.OldScale : k % 3 == 0 ? GiantGrowth.WornScale : Scale;
                    if (under) g.Sheet(5, 4, (i, j) => Petal(a + (i / 5f - 0.5f) * 0.36f * Mathf.Sqrt(1f - 0.8f * Mathf.Pow(j / 4f, 3f)), 0.42f * row + 0.62f * j / 4f) + Vector3.up * off, (_, _) => look, false, false);
                    else GiantGrowth.ScaleOn(g, (u, v) => Petal(-u, v), -a, 0.42f * row, 0.38f, 0.62f, 0.07f, look, CityLooks.ScaleEdge, true, false);
                }
        }
        g.shown = GrownShown.Plain;
        g.Sheet(18, 1, (i, j) => Petal(Round * i / 18f, j), (_, _) => Scale, true);
        g.Sheet(18, 1, (i, j) => Petal(Round * i / 18f, j), (_, _) => CityLooks.ScaleInner, true, true);
        g.shown = GrownShown.Always;
        for (int k = 0; k < 3; k++)
        {
            float a = Round * (k + 0.2f) / 3f;
            CapGrowth.Rope(g, On(a, 3.3f, h.eaves), On(a, 2.5f, 0.15f), 0f, 0.03f, 2);
            CapGrowth.Boulder(g, On(a, 2.5f, -0.1f), new Vector3(0.2f, 0.3f, 0.2f), 0f, k, WornWeed);
        }
        float lipTop = Low(-Mathf.PI * 0.5f, 4.6f) + 0.47f;
        r.Threshold(new Vector3(mid.x - 0.5f, lipTop, 0f), new Vector3(mid.x + 0.5f, lipTop + 1.95f, 0.85f), 0f);
        r.Room(new Vector3(mid.x - 0.45f, lipTop, 0.68f), new Vector3(mid.x + 0.45f, lipTop + 1.95f, 1.3f), false);
        r.Door(mid.x, 1.1f, 2.1f, 0f, lipTop);
    }

    public static void Drum(Grown g, Vector3 foot, float size)
    {
        g.Handled(HandWords.Drum, () =>
        {
            foreach (float s in new[] { -1f, 1f })
            {
                GiantGrowth.Pole(g, foot + new Vector3(s * size * 0.75f, 0f, 0.12f), foot + new Vector3(s * size * 0.62f, size * 1.55f, 0f), 0.05f * size + 0.02f, 3 + (int)s);
                GiantGrowth.Pad(g, foot + new Vector3(s * size * 0.75f, 0f, 0.12f), 0.2f * size, 4);
            }
            GiantGrowth.Pole(g, foot + new Vector3(-size * 0.8f, size * 1.42f, 0f), foot + new Vector3(size * 0.8f, size * 1.42f, 0f), 0.05f * size, 2);
            var at = foot + Vector3.up * size * 0.78f;
            for (int k = 0; k < 4; k++)
            {
                float a = Round * (k + 0.5f) / 4f;
                CapGrowth.Rope(g, at + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * size * 0.45f, foot + new Vector3(Mathf.Sign(Mathf.Cos(a)) * size * 0.68f, size * (Mathf.Sin(a) > 0f ? 1.4f : 0.2f), 0f), 0f, 0.03f, 1);
            }
            g.Sheet(20, 4, (i, j) =>
            {
                float a = Round * i / 20f, v = j / 4f;
                return at + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * (size * 0.45f * (1f + 0.12f * Mathf.Sin(Mathf.PI * v))) + Vector3.forward * (size * 0.34f * (v - 0.5f));
            }, (i, j) => j is 0 or 3 ? CityLooks.Dulse : i % 5 == 0 ? CityLooks.Rope : CityLooks.OldScale, true, true);
            foreach (float s in new[] { -1f, 1f })
                g.Sheet(20, 2, (i, j) => at + new Vector3(Mathf.Cos(Round * i / 20f), Mathf.Sin(Round * i / 20f), 0f) * (size * 0.45f * (1f - j / 2f)) + Vector3.forward * (s * size * 0.17f), (_, j) => j == 0 ? GiantGrowth.Pearl : CityLooks.HidePale, true, s > 0f);
        });
    }
}

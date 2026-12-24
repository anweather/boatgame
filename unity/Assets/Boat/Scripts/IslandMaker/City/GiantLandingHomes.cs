using System;
using UnityEngine;
using static GiantLandingKit;
using static GiantLandingShell;

// The giant landing's homes: the girth house and its hut slung on the flank, and the brow house with the window that looks out over the giant's eye.
public static class GiantLandingHomes
{
    public const float WallAt = 1.45f, Gangboard = 1.25f;

    public static void House(KitRecipe r, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var g = new Grown(r) { thrifty = true };
        int form = Form(h);
        float inset = form == 3 ? 0.55f : 0f, half = h.wide * 0.5f - 0.12f - inset * 0.5f, cx = h.wide * 0.5f + (form == 3 ? -inset * 0.5f : 0f);
        var f = new ShellForm { at = new Vector3(cx, 0f, 0f), half = half, eaves = h.eaves + 0.15f * U(h.seed, 1, 8811), rise = h.rise + 0.35f * U(h.seed, 2, 8811), front = 0.75f, wall = WallAt, ends = h.deep - 0.75f, back = h.deep - 0.05f, lip = 0.75f + 0.45f * U(h.seed, 3, 8811), droop = 0.42f + 0.16f * U(h.seed, 4, 8811), close = 0.88f, number = Mathf.Abs(h.seed) % 1000, bands = (form & 1) == 1 ? 2 : 1, rows = 11, across = 11, crest = (form & 2) == 2, patched = h.household.standing == Standing.Middle };
        Raft(r, g, h, ground, cx - half + 0.22f, cx + half - 0.22f, 0f, h.deep - 0.9f);
        GiantGrowth.Shell(g, f);
        var shape = Shape(f, WallAt, h.deep - 0.75f, 0.36f);
        var room = GiantRooms.Lit(r, shape, 1f, 4.2f);
        Walls(r, g, f, WallAt, h.deep - 0.75f, 0.32f, 1f, DoorHigh, true, room);
        Hoop(g, f, 0.015f, 0.055f, 1f, h.seed);
        foreach (float side in new[] { -1f, 1f })
        {
            float x = side * (half - 0.16f);
            GiantGrowth.Pole(g, new Vector3(cx + x, -0.3f, 0.85f), new Vector3(cx + x, f.eaves + 0.1f, 0.85f), 0.075f, h.seed + 9);
            g.shown = GrownShown.Whole;
            GiantGrowth.Turns(g, new Vector3(cx + x, f.eaves - 0.05f, 0.85f), Vector3.up, 0.09f, 5, 0.022f);
            GiantGrowth.Turns(g, new Vector3(cx + x, 0.02f, 0.85f), Vector3.up, 0.09f, 4, 0.022f);
            g.shown = GrownShown.Always;
        }
        Poled(g, cx, z => GiantGrowth.Narrowed(f, (z - f.front) / f.Length) - 0.33f, 0.95f, h.deep - 0.76f);
        float step = StepAt(h, ground);
        Stairs(r, g, step, 1.05f, Gangboard, ground);
        Entered(r, cx, WallAt, 1f, LeafHigh);
        GiantRooms.Furnish(r, g, room, shape, GiantHousehold.Of(h.household.name), -TimberParts.FirstHinge(h.seed), Mathf.Abs(h.seed) % 9973, false);
        float hook = step < h.wide * 0.5f ? 0.62f : -0.62f;
        var eave = GiantGrowth.OnShell(f, hook, 0.01f);
        GiantGrowth.Lamp(r, g, eave - Vector3.up * 0.1f, 0.34f, 0.16f);
        for (int k = 0; k < 4; k++)
        {
            var at = GiantGrowth.OnShell(f, -hook * (0.35f + 0.2f * k), 0.005f) - Vector3.up * 0.12f;
            GiantGrowth.KnottedCord(g, at, 0.45f + 0.4f * U(h.seed, k, 8812), 2 + k % 3, h.seed + k, k == 2 ? CityLooks.GreatRope : null);
        }
        if (form == 3)
        {
            float x0 = cx + half - 0.1f, x1 = h.wide + 0.1f, z0 = 2f, z1 = h.deep - 2f;
            GiantGrowth.Woven(g, (u, v) => new Vector3(Mathf.Lerp(x0 - 0.25f, x1, v), 1.75f - 0.55f * v - 0.1f * Mathf.Sin(Mathf.PI * u), Mathf.Lerp(z0, z1, u)), 12, 5, 0.03f);
            foreach (float z in new[] { z0, z1 })
            {
                float low = ground(new Vector2(x1 - 0.05f, z));
                GiantGrowth.Pole(g, new Vector3(x1 - 0.05f, low, z), new Vector3(x1 - 0.05f, 1.3f, z), 0.05f, h.seed + (int)z);
                GiantGrowth.Pad(g, new Vector3(x1 - 0.05f, low, z), 0.2f, 3);
            }
        }
    }

    public static void Hut(KitRecipe r, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var g = new Grown(r) { thrifty = true };
        int form = Form(h);
        if (form > 0)
        {
            var made = form == 1 ? GiantHuts.TurnedScale(r, g, h, ground) : form == 2 ? GiantHuts.HungBasket(r, g, h, ground) : GiantHuts.Shaggy(r, g, h, ground);
            Raft(r, g, h, ground, 0.2f, h.wide - 0.2f, 0f, form == 2 ? made.z0 + 0.1f : h.deep - 0.2f);
            Hutted(r, g, h, made, ground);
            return;
        }
        float x0 = 0.2f, x1 = h.wide - 0.2f, high = 2.75f, low = 1.55f, z0 = 1f, z1 = h.deep - 0.35f;
        float cx = h.wide * 0.5f;
        float Roof(float z) => Mathf.Lerp(high, low, Mathf.InverseLerp(0.25f, h.deep, z));
        Raft(r, g, h, ground, x0, x1, 0f, h.deep - 0.2f);
        Vector3 Mat(float u, float v)
        {
            float x = Mathf.Lerp(-0.12f, h.wide + 0.12f, u), z = Mathf.Lerp(-0.15f, h.deep + 0.15f, v), rag = v > 0.99f ? 0.12f * CapGrowth.Wave(9f * u, h.seed, 2, 6) : 0f;
            return new Vector3(x, Roof(z) + 0.12f + 0.16f * Mathf.Sin(Mathf.PI * u) - 0.1f * Mathf.Sin(Mathf.PI * v) + 0.03f * CapGrowth.Wave(5f * u + 7f * v, h.seed, 1, 4), z + rag);
        }
        g.shown = GrownShown.Whole;
        GiantGrowth.Woven(g, Mat, 30, 26, 0.045f, WornWeed, CityLooks.OldWeed, within: new Vector3(cx, 0.5f, 3f), indoors: p => p.x > x0 && p.x < x1 && p.z > z0 && p.z < z1);
        for (int k = 0; k < 9; k++)
        {
            float u = 0.12f + 0.76f * U(h.seed, k, 8821), v = 0.06f + 0.5f * U(h.seed, k, 8822);
            GiantGrowth.ScaleOn(g, Mat, u, v, 0.2f, 0.24f, 0.05f, k % 2 == 0 ? CityLooks.OldScale : GiantGrowth.WornScale, CityLooks.HideDark);
        }
        g.shown = GrownShown.Plain;
        g.Leaf(1, 1, (i, j) => Mat(i, j), WornWeed);
        g.shown = GrownShown.Always;
        for (int k = 0; k < 5; k++)
        {
            float u = 0.08f + 0.21f * k;
            CapGrowth.Rope(g, Mat(u, 1f), Mat(u, 1f) - Vector3.up * 0.45f, 0f, 0.02f, 1);
            CapGrowth.Boulder(g, Mat(u, 1f) - Vector3.up * 0.55f, new Vector3(0.11f, 0.14f, 0.1f), 30f * k, k, GiantGrowth.Barnacle);
        }
        foreach (float x in new[] { x0 + 0.05f, x1 - 0.05f })
        {
            GiantGrowth.Pole(g, new Vector3(x, -0.25f, 0.3f), new Vector3(x + (x < cx ? -0.12f : 0.12f), high + 0.75f, 0.2f), 0.075f, h.seed);
            GiantGrowth.Pole(g, new Vector3(x, -0.2f, z1), new Vector3(x, Roof(z1) + 0.1f, z1), 0.07f, h.seed + 2);
            GiantGrowth.Turns(g, new Vector3(x, high + 0.02f, 0.27f), Vector3.up, 0.085f, 4, 0.024f);
            GiantGrowth.Pole(g, new Vector3(x, high, 0.25f), new Vector3(x, low + 0.12f, h.deep), 0.055f, h.seed + 3);
        }
        GiantGrowth.Pole(g, new Vector3(-0.15f, high, 0.27f), new Vector3(h.wide + 0.15f, high, 0.27f), 0.06f, h.seed + 4);
        float door = 0.48f;
        float Above(float x, float z) => Mat(Mathf.InverseLerp(-0.12f, h.wide + 0.12f, x), Mathf.InverseLerp(-0.15f, h.deep + 0.15f, z)).y - 0.02f;
        g.shown = GrownShown.Whole;
        foreach (float side in new[] { -1f, 1f })
        {
            GiantGrowth.Woven(g, (u, v) => new Vector3(side < 0f ? x0 : x1, v * Above(side < 0f ? x0 : x1, Mathf.Lerp(z0, z1, u)), Mathf.Lerp(z0, z1, u)), 20, 15, within: new Vector3(cx, 1f, 3f));
            GiantGrowth.Woven(g, (u, v) => new Vector3(Mathf.Lerp(cx + side * door, side < 0f ? x0 : x1, u), v * Above(Mathf.Lerp(cx + side * door, side < 0f ? x0 : x1, u), z0), z0), 14, 18, within: new Vector3(cx, 1f, 3f));
        }
        GiantGrowth.Woven(g, (u, v) => new Vector3(Mathf.Lerp(cx - door, cx + door, u), Mathf.Lerp(DoorHigh, Above(Mathf.Lerp(cx - door, cx + door, u), z0), v), z0), 6, 3, within: new Vector3(cx, 1f, 3f));
        GiantGrowth.Woven(g, (u, v) => new Vector3(Mathf.Lerp(x0, x1, u), v * Above(Mathf.Lerp(x0, x1, u), z1), z1), 14, 7, within: new Vector3(cx, 1f, 3f));
        g.shown = GrownShown.Plain;
        foreach (float x in new[] { x0, x1 }) g.Leaf(1, 1, (i, j) => new Vector3(x, j * Roof(i == 0 ? z0 : z1), i == 0 ? z0 : z1), Weed);
        g.shown = GrownShown.Always;
        foreach (float side in new[] { -1f, 1f }) GiantGrowth.Pole(g, new Vector3(cx + side * (door + 0.04f), 0f, z0 - 0.03f), new Vector3(cx + side * (door + 0.04f), Roof(z0) + 0.08f, z0 - 0.03f), 0.05f, h.seed + (int)side);
        Hutted(r, g, h, new GiantShape { cx = cx, z0 = z0, z1 = z1, half = _ => cx - x0, roof = (_, z) => Roof(z) - 0.05f }, ground);
        GiantGrowth.Lamp(r, g, new Vector3(U(h.seed, 5, 8821) < 0.5f ? 0.55f : h.wide - 0.55f, high, 0.27f), 0.45f, 0.14f);
        for (int k = 0; k < 3; k++) GiantGrowth.KnottedCord(g, new Vector3(cx - 0.35f + 0.35f * k, high, 0.27f), 0.3f + 0.1f * (k % 2), 2, h.seed + k, k == 1 ? null : CityLooks.GreatRope);
        g.shown = GrownShown.Whole;
        for (int k = 0; k < 6; k++) CapGrowth.Boulder(g, new Vector3(Mathf.Lerp(x0, x1, U(h.seed, k, 8823)), ground(new Vector2(cx, 0.6f + 0.7f * k)) + 0.1f, 0.6f + 0.7f * k), Vector3.one * (0.16f + 0.14f * U(h.seed, k, 8824)), 40f * k, k, k % 2 == 0 ? WornWeed : GiantGrowth.Barnacle);
        g.shown = GrownShown.Always;
    }

    static void Hutted(KitRecipe r, Grown g, SettlementBuilding h, GiantShape s, Func<Vector2, float> ground)
    {
        Poled(g, s.cx, s.half, s.z0, s.z1);
        Stairs(r, g, StepAt(h, ground), 0.9f, 0.2f, ground);
        Entered(r, s.cx, s.z0, 0.94f, 1.95f);
        int leaf = -TimberParts.FirstHinge(h.seed);
        var room = GiantRooms.Lit(r, s, 0.94f, 3.4f);
        float x = -leaf * Mathf.Min(h.sideOn ? 0.92f : 1.15f, 0.5f * (0.56f + s.half(s.z0)));
        GiantGrowth.Pane(g, new Vector3(s.cx + x, 1.4f, s.z0 - 0.04f), 0.17f, CityLooks.PearlLit);
        GiantGrowth.Turns(g, new Vector3(s.cx + x, 1.4f, s.z0 - 0.03f), Vector3.forward, 0.17f, 1, 0.03f, Thicket);
        room.windows.Add((new Vector3(s.cx + x, 1.4f, s.z0 + 0.4f), 0.2f, CityLooks.PearlLit));
        GiantRooms.Furnish(r, g, room, s, GiantHousehold.Of(h.household.name), leaf, Mathf.Abs(h.seed) % 9973, true);
        if (Form(h) == 0) return;
        GiantGrowth.Lamp(r, g, new Vector3(s.cx + leaf * 0.85f, s.roof(0.85f, s.z0), s.z0 - 0.3f), 0.35f, 0.14f);
    }

    public static void Brow(KitRecipe r, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var g = new Grown(r) { thrifty = true };
        float cx = h.wide * 0.5f, half = cx - 0.55f, wall = 3f, back = h.deep - 1f;
        var f = new ShellForm { at = new Vector3(cx, 0f, 0f), half = half, eaves = h.eaves, rise = h.rise, front = 1.2f, wall = wall, ends = back, back = h.deep - 0.1f, lip = 1.9f, droop = 0.3f, close = 0.8f, number = 41, bands = 7, rows = 35, across = 17, crest = true };
        GiantGrowth.Shell(g, f);
        Walls(r, g, f, wall, back, 0.5f, 2.6f, 2.75f, false);
        Hoop(g, f, 0.006f, 0.15f, 2.7f, 3);
        int n = 0;
        for (int k = 0; k <= 7; k++)
        {
            float z = Mathf.Lerp(1.5f, h.deep - 1.2f, k / 7f), wide = GiantGrowth.Narrowed(f, (z - f.front) / f.Length);
            foreach (float side in new[] { -1f, 1f })
            {
                float x = cx + side * (wide + 0.18f), low = ground(new Vector2(x, z));
                GiantGrowth.Pole(g, new Vector3(x + side * 0.35f, low, z), new Vector3(x - side * 0.15f, GiantGrowth.RoofAt(f, wide * 0.93f, z) + 0.5f, z), 0.17f, n++);
                GiantGrowth.Pad(g, new Vector3(x + side * 0.35f, low, z), 0.55f, n);
                GiantGrowth.Turns(g, new Vector3(x - side * 0.02f, h.eaves * 0.8f, z), Vector3.up, 0.2f, 6, 0.045f, k % 2 == 0 ? CityLooks.Dulse : null);
            }
        }
        g.within = true;
        g.Sheet(26, 84, (i, j) =>
        {
            float z = Mathf.Lerp(1.4f, back, j / 84f), wide = GiantGrowth.Narrowed(f, (z - f.front) / f.Length) - 0.5f, x = cx + Mathf.Lerp(-wide, wide, i / 26f);
            return new Vector3(x, FloorTop, z);
        }, (i, j) => U(i, j, 8841) < 0.05f ? CityLooks.HidePale : CityLooks.Hide);
        g.within = false;
        g.Sheet(8, 1, (i, j) => new Vector3(cx - half + half * i / 4f, j == 0 ? FloorTop : ground(new Vector2(cx - half + half * i / 4f, 1.4f)) - 0.05f, 1.4f), (_, _) => CityLooks.HideDark);
        for (float y = FloorTop - 0.04f, z = 1.36f; y - ground(new Vector2(cx, z)) > 0.06f && z > -3f; y -= 0.17f, z -= 0.3f)
            foreach (float o in new[] { -0.08f, 0.07f }) g.Tube(new[] { new Vector3(cx - 1.9f, y - 0.06f, z + o), new Vector3(cx, y - 0.06f, z + o), new Vector3(cx + 1.9f, y - 0.06f, z + o) }, _ => 0.085f, 7, (_, _) => o < 0f ? Thicket : WornThicket);
        Eye(r, g, f, h);
        Entered(r, cx, wall, 2.6f, 2.68f, true);
        var shape = Shape(f, wall, back, 0.55f);
        var room = GiantRooms.Lit(r, shape, 2.6f, 9f, false);
        GiantRooms.Hall(r, g, room, shape, 20.5f, h.eaves * 0.98f);
        foreach (float side in new[] { -1f, 1f })
        {
            GiantGrowth.Lamp(r, g, GiantGrowth.OnShell(f, side * 0.42f, 0.004f) - Vector3.up * 0.3f, 1.3f, 0.42f);
            GiantGrowth.Lamp(r, g, GiantGrowth.OnShell(f, side * 0.68f, 0.004f) - Vector3.up * 0.3f, 0.7f, 0.3f);
            for (int k = 0; k < 5; k++) GiantGrowth.KnottedCord(g, GiantGrowth.OnShell(f, side * (0.12f + 0.05f * k), 0.004f) - Vector3.up * 0.3f, 1.6f - 0.22f * k, 5, k * 3 + (int)side);
        }
        GiantGrowth.Fist(g, GiantGrowth.OnShell(f, 0f, 0.004f) - Vector3.up * 0.55f, 0.6f, 5);
        GiantLandingCommons.Drum(g, new Vector3(cx + 3.6f, ground(new Vector2(cx + 3.6f, -1.6f)), -1.6f), 1.5f);
    }

    static void Eye(KitRecipe r, Grown g, ShellForm f, SettlementBuilding h)
    {
        const float middle = 20.5f, long_ = 3.4f, tall = 1.25f;
        float up = h.eaves * 0.98f, out_ = f.at.x - GiantGrowth.Narrowed(f, (middle - f.front) / f.Length) - 0.42f;
        Vector3 At(float u, float v)
        {
            float lens = tall * Mathf.Pow(Mathf.Max(0f, 1f - u * u), 0.8f);
            return new Vector3(out_ - 0.32f * (1f - u * u) * (1f - v * v), up + lens * v + 0.35f * (1f - u * u) - 0.2f, middle + long_ * u);
        }
        g.Leaf(16, 6, (a, b) => At(-1f + a / 8f, -1f + b / 3f), CityLooks.PearlLit);
        foreach (var (reach, proud, look) in new[] { (1f, 0.06f, CityLooks.Dulse), (0.42f, 0.12f, CityLooks.HideDark) })
            g.Sheet(20, 2, (i, j) =>
            {
                float a = Round * i / 20f, off = reach * (1f - j / 2f);
                var p = At(Mathf.Cos(a) * off / long_, Mathf.Sin(a) * off / tall);
                return p - Vector3.right * proud;
            }, (_, _) => look, true, false);
        for (int k = 1; k < 9; k++)
        {
            if (k is 4 or 5) continue;
            float u = -1f + 2f * k / 9f;
            g.Tube(new[] { At(u, -1f), At(u, 0f) - Vector3.right * 0.03f, At(u, 1f) }, _ => 0.03f, 4, (_, _) => Thicket);
        }
        foreach (float v in new[] { -1f, 1f })
            foreach (float past in new[] { 1f, 1.22f })
            {
                var path = new Vector3[17];
                for (int k = 0; k < 17; k++)
                {
                    float u = -1.06f + 2.12f * k / 16f;
                    var p = At(Mathf.Clamp(u, -1f, 1f), v * past);
                    p.z = middle + long_ * u * past;
                    path[k] = p - Vector3.right * 0.05f;
                }
                g.Tube(path, _ => past > 1f ? 0.14f : 0.1f, 7, (_, _) => past > 1f ? CityLooks.OldScale : Thicket);
            }
        r.Glow(SolidShape.Dome, CityLooks.PearlLit, new Vector3(out_ - 0.8f, up, middle - 1.6f), Vector3.one * 1.3f, Quaternion.identity);
        r.Glow(SolidShape.Dome, CityLooks.PearlLit, new Vector3(out_ - 0.8f, up, middle + 1.6f), Vector3.one * 1.3f, Quaternion.identity);
    }
}

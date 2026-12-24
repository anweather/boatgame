using System;
using System.Collections.Generic;
using UnityEngine;
using static GiantLandingKit;

// What every kind of the giant landing is built of: the raft of lashed poles under it, the steps up to it, its shell of woven walls on hoops, and the way in.
public static class GiantLandingShell
{
    public const float WallThick = 0.08f;
    public const float Round = 2f * Mathf.PI;
    public const string Weed = GiantGrowth.Weed, WornWeed = GiantGrowth.WornWeed, Thicket = GiantGrowth.Thicket, WornThicket = GiantGrowth.WornThicket;

    public static float U(int seed, int k, int salt) => CapGrowth.U(seed, k, salt);

    public static void Raft(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground, float x0, float x1, float z0, float z1, float every = 0.24f)
    {
        r.Begin(KitPart.Post, Thicket);
        int n = 0;
        foreach (float x in new[] { x0 + 0.3f, (x0 + x1) * 0.5f, x1 - 0.3f })
        {
            g.Tube(new[] { new Vector3(x, -0.24f, z0 - 0.3f), new Vector3(x, -0.25f, z1 + 0.3f) }, _ => 0.1f, 7, (_, _) => WornThicket);
            int posts = Mathf.Max(3, Mathf.RoundToInt((z1 - z0) / 2.4f) + 1);
            for (int k = 0; k < posts; k++, n++)
            {
                float z = Mathf.Lerp(z0 + 0.15f, z1 - 0.15f, k / (posts - 1f)), low = ground(new Vector2(x, z));
                if (low > -0.3f) low = -0.3f;
                GiantGrowth.Pole(g, new Vector3(x, low - 0.02f, z), new Vector3(x, -0.12f, z), 0.085f, r.seed + n);
                GiantGrowth.Pad(g, new Vector3(x, ground(new Vector2(x, z)), z), 0.27f, Mathf.Abs(r.seed) % 97 + n);
                g.shown = GrownShown.Whole;
                GiantGrowth.Turns(g, new Vector3(x, -0.2f, z), Vector3.up, 0.09f, 3, 0.018f);
                if (low < -1.3f && k > 0) GiantGrowth.Pole(g, new Vector3(x, low + 0.25f, z), new Vector3(x, -0.35f, Mathf.Lerp(z0 + 0.15f, z1 - 0.15f, (k - 1f) / (posts - 1f))), 0.045f, r.seed + n * 3);
                g.shown = GrownShown.Always;
            }
        }
        g.shown = GrownShown.Whole;
        int logs = Mathf.RoundToInt((z1 - z0) / every);
        for (int k = 0; k < logs; k++)
        {
            float z = z0 + every * (k + 0.5f), past = 0.14f + 0.16f * U(r.seed, k, 8801);
            g.Tube(new[] { new Vector3(x0 - past, -0.09f, z), new Vector3(x1 + 0.3f - past, -0.09f, z) }, _ => every * 0.46f, 6, (_, _) => U(r.seed, k, 8802) < 0.35f ? WornThicket : Thicket);
        }
        g.shown = GrownShown.Plain;
        g.Sheet(1, 1, (i, j) => new Vector3(i == 0 ? x0 : x1, 0f, j == 0 ? z0 : z1), (_, _) => Thicket);
        g.shown = GrownShown.Always;
    }

    public static void Poled(Grown g, float cx, Func<float, float> half, float z0, float z1)
    {
        g.within = true;
        int poles = Mathf.RoundToInt((z1 - z0) / 0.17f);
        g.Sheet(4, poles * 2, (i, j) =>
        {
            float z = Mathf.Lerp(z0, z1, j / (poles * 2f)), wide = half(z);
            return new Vector3(cx + Mathf.Lerp(-wide, wide, i / 4f), FloorTop - (j % 2 == 0 ? 0.03f : 0f) - 0.012f * Mathf.Sin(Mathf.PI * i / 4f), z);
        }, (i, j) => U(j / 2, 3, 8803) < 0.14f ? CityLooks.OldLog : Thicket);
        g.within = false;
    }

    public static float Stairs(KitRecipe r, Grown g, float x, float wide, float out_, Func<Vector2, float> ground)
    {
        for (int k = 0; k < 5; k++)
        {
            float at = x - wide * 0.5f + wide * (k + 0.5f) / 5f;
            if (out_ > 0.3f) r.Box(k % 2 == 0 ? Thicket : WornThicket, new Vector3(at - wide * 0.09f, -0.1f, -out_ - 0.04f * (k % 3)), new Vector3(at + wide * 0.09f, -0.02f, 0.1f));
        }
        float z = -out_, y = 0f;
        bool ladder = -ground(new Vector2(x, z - 0.4f)) > 1.75f;
        float rise = ladder ? 0.27f : 0.2f, run = ladder ? 0.1f : 0.29f;
        var treads = new List<Vector3> { new(x, -0.02f, z + 0.15f) };
        for (int k = 0; k < 26; k++)
        {
            float land = ground(new Vector2(x, z - 0.2f));
            if (y - land < 0.24f) break;
            y -= Mathf.Min(rise, y - land - 0.04f);
            z -= run;
            treads.Add(new Vector3(x, y + 0.016f, z + 0.13f));
            foreach (float off in ladder ? new[] { 0f } : new[] { -0.07f, 0.07f }) g.Tube(new[] { new Vector3(x - wide * 0.55f, y - 0.05f, z + 0.13f + off), new Vector3(x + wide * 0.55f, y - 0.05f, z + 0.13f + off) }, _ => 0.066f, 6, (_, _) => k % 2 == 0 ? Thicket : WornThicket);
        }
        if (ladder && y < -0.6f) r.Ladder(new Vector3(x, y, z + 0.13f), new Vector3(x, 0f, -out_), wide);
        foreach (float side in new[] { -1f, 1f })
        {
            float low = ground(new Vector2(x + side * wide * 0.42f, z + 0.05f));
            g.Tube(new[] { new Vector3(x + side * wide * 0.42f, -0.14f, 0f), new Vector3(x + side * wide * 0.42f, -0.14f, -out_), new Vector3(x + side * wide * 0.42f, Mathf.Min(low, y) - 0.02f, z + 0.05f) }, _ => 0.055f, 6, (_, _) => WornThicket);
            GiantGrowth.Pad(g, new Vector3(x + side * wide * 0.42f, low, z + 0.05f), 0.2f, 7 + (int)side);
            if (ladder || treads.Count > RopedFrom) CapGrowth.Rope(g, new Vector3(x + side * wide * 0.56f, 0.85f, 0f), new Vector3(x + side * wide * 0.56f, Mathf.Min(low, y) + 0.95f, z - 0.1f), 0.05f, 0.03f, 8, CityLooks.GreatRope);
        }
        treads.Reverse();
        if (treads.Count > 2) r.climbs.Add(new KitClimb(ladder ? "its ladder of poles" : "its steps", treads));
        return z;
    }

    public static void Walls(KitRecipe r, Grown g, ShellForm f, float z0, float z1, float inset, float doorWide, float doorHigh, bool lit, KitStorey room = null)
    {
        float cx = f.at.x;
        float Half(float z) => GiantGrowth.Narrowed(f, (z - f.front) / f.Length) - inset;
        Vector3 Up(float x, float z, float v, float from) => new(cx + x, Mathf.Lerp(from, GiantGrowth.RoofAt(f, x, z) - 0.05f, v), z);
        int run = Mathf.Max(8, Mathf.RoundToInt((z1 - z0) / 0.2f));
        g.shown = GrownShown.Whole;
        foreach (float side in new[] { -1f, 1f }) GiantGrowth.Woven(g, (u, v) => Up(side * Half(Mathf.Lerp(z0, z1, u)), Mathf.Lerp(z0, z1, u), v, 0f), run, 14, within: new Vector3(cx, 1f, (z0 + z1) * 0.5f));
        GiantGrowth.Woven(g, (u, v) => Up(Mathf.Lerp(-Half(z1), Half(z1), u), z1, v, 0f), 14, 8, within: new Vector3(cx, 1f, (z0 + z1) * 0.5f));
        float wide = Half(z0), door = doorWide * 0.5f + 0.03f;
        foreach (float side in new[] { -1f, 1f }) GiantGrowth.Woven(g, (u, v) => Up(side * Mathf.Lerp(door, wide, u), z0, v, 0f), Mathf.Max(6, Mathf.RoundToInt((wide - door) / 0.11f)), 20, within: new Vector3(cx, 1f, (z0 + z1) * 0.5f));
        GiantGrowth.Woven(g, (u, v) => Up(Mathf.Lerp(-door, door, u), z0, v, doorHigh), 10, 9, within: new Vector3(cx, 1f, (z0 + z1) * 0.5f));
        g.shown = GrownShown.Plain;
        foreach (float side in new[] { -1f, 1f })
        {
            g.Leaf(3, 1, (i, j) => Up(side * Half(Mathf.Lerp(z0, z1, i / 3f)), Mathf.Lerp(z0, z1, i / 3f), j, 0f), Weed);
            g.Leaf(2, 1, (i, j) => Up(side * Mathf.Lerp(door, wide, i / 2f), z0, j, 0f), Weed);
        }
        g.shown = GrownShown.Always;
        foreach (float side in new[] { -1f, 1f })
        {
            GiantGrowth.Pole(g, new Vector3(cx + side * (door + 0.05f), -0.05f, z0 - 0.03f), new Vector3(cx + side * (door + 0.05f), GiantGrowth.RoofAt(f, door, z0), z0 - 0.03f), 0.06f, r.seed + (int)side);
            GiantGrowth.Pole(g, new Vector3(cx + side * wide, -0.05f, z0), new Vector3(cx + side * wide, GiantGrowth.RoofAt(f, wide, z0), z0), 0.07f, r.seed + 5 + (int)side);
            if (!lit) continue;
            float x = side * Mathf.Lerp(door, wide, 0.52f), y = 1.45f, eye = Mathf.Min(0.24f, (wide - door) * 0.26f);
            GiantGrowth.Pane(g, new Vector3(cx + x, y, z0 - 0.04f), eye, CityLooks.PearlLit);
            GiantGrowth.Turns(g, new Vector3(cx + x, y, z0 - 0.03f), Vector3.forward, eye, 1, 0.035f, Thicket);
            r.Glow(SolidShape.Dome, CityLooks.PearlLit, new Vector3(cx + x, y, z0 - 0.25f), Vector3.one * 0.34f, Quaternion.identity);
            room?.windows.Add((new Vector3(cx + x, y, z0 + 0.4f), 0.2f, CityLooks.PearlLit));
        }
        g.Tube(new[] { new Vector3(cx - door - 0.15f, doorHigh + 0.03f, z0 - 0.05f), new Vector3(cx + door + 0.15f, doorHigh + 0.03f, z0 - 0.05f) }, _ => 0.06f, 6, (_, _) => WornThicket);
    }

    public static void Entered(KitRecipe r, float x, float z0, float doorWide, float high, bool pair = false)
    {
        float half = doorWide * 0.5f, face = z0 - 0.04f, plane = z0 + WallThick + 0.02f + TimberParts.LeafThick, front = plane + KitRecipe.Body + (pair ? 0.55f : 0.62f) * doorWide;
        r.Door(x, doorWide, high, face, FloorTop);
        r.Threshold(new Vector3(x - half + 0.08f, FloorTop, face), new Vector3(x + half - 0.08f, FloorTop + high - 0.06f, front), face);
        TimberParts.Hang(r, WornWeed, x, plane, doorWide - 0.03f, high, FloorTop, face, 1, pair);
    }

    public static void Hoop(Grown g, ShellForm f, float v, float round, float horns, int number)
    {
        foreach (float off in new[] { 0f, round * 2f })
        {
            var path = new Vector3[15];
            for (int k = 0; k < 15; k++) path[k] = GiantGrowth.OnShell(f, -1f + 2f * k / 14f, v) + new Vector3(0f, -round * 1.2f, off - 0.02f);
            g.Tube(path, _ => round, 6, (_, _) => off > 0f ? WornThicket : Thicket);
        }
        g.shown = GrownShown.Whole;
        for (int k = 1; k < 8; k++)
        {
            float u = -1f + 2f * k / 8f;
            GiantGrowth.Turns(g, GiantGrowth.OnShell(f, u, v) + new Vector3(0f, -round * 1.2f, round), GiantGrowth.OnShell(f, u + 0.04f, v) - GiantGrowth.OnShell(f, u - 0.04f, v), round * 1.9f, 3, 0.017f);
        }
        g.shown = GrownShown.Always;
        if (horns <= 0f) return;
        var top = GiantGrowth.OnShell(f, 0f, v) + new Vector3(0f, -0.02f, -0.06f);
        foreach (float side in new[] { -1f, 1f }) GiantGrowth.Pole(g, top + new Vector3(-side * 0.42f * horns, -0.52f * horns, 0.05f), top + new Vector3(side * 0.62f * horns, 0.78f * horns, -0.12f), 0.05f + 0.02f * horns, number + (int)side);
        GiantGrowth.Turns(g, top + new Vector3(0f, 0.04f, 0f), Vector3.right, 0.13f * horns, 4, 0.03f, CityLooks.Dulse);
    }

    public static GiantShape Shape(ShellForm f, float z0, float z1, float inset) => new() { cx = f.at.x, z0 = z0, z1 = z1, half = z => GiantGrowth.Narrowed(f, (z - f.front) / f.Length) - inset, roof = (x, z) => GiantGrowth.RoofAt(f, x, z) - 0.16f };

    public static float OffSteps(SettlementBuilding b, Vector2 p, Func<Vector2, float> height)
    {
        if (b.kit is WellHouse or BrowHouse) return float.MaxValue;
        float x = b.kit is Inn or Store ? b.wide * 0.5f : StepAt(b, CottageDress.Below(b, (u, v) => height(new Vector2(u, v))));
        var along = Quaternion.Euler(0f, b.Turn, 0f) * Vector3.right;
        var head = CottageDress.Corner(b) + new Vector2(along.x, along.z) * x;
        return SettlementSums.Nearest(new[] { head, head + b.front * StepsReach }, p, out _);
    }

    const float StepsReach = 3.4f;
    const int RopedFrom = 8;

    public static float StepAt(SettlementBuilding h, Func<Vector2, float> ground) => h.sideOn || ground(new Vector2(h.wide - 0.75f, -0.5f)) >= ground(new Vector2(0.75f, -0.5f)) ? h.wide - 0.75f : 0.75f;
}

using System;
using System.Collections.Generic;
using UnityEngine;

// The fjord town's lofts on posts and its boathouses (FjordTownKit).
public static class FjordLoftKit
{
    public static bool LogLoft(SettlementBuilding h) => h.kit == FjordTownKit.Loft && h.wall == CityLooks.WornPlank && FjordTownKit.U(h.seed, 4, 3237) < 0.34f;

    public static bool Galleried(SettlementBuilding h) => h.kit == FjordTownKit.Loft && !LogLoft(h) && (h.wide > 6f || FjordTownKit.U(h.seed, 5, 3237) < 0.6f);

    internal static void LoftOf(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        float wide = h.wide, deep = h.deep, door = wide * 0.5f, lift = 0.85f, jetty = 0.62f, t = TimberParts.Thick;
        bool gable = deep >= wide - 0.01f;
        int seed = h.seed;
        string logs = CityLooks.GreyLog, boards = h.wall == CityLooks.WornPlank ? (FjordTownKit.U(seed, 2, 3231) < 0.5f ? CityLooks.WornPlank : CityLooks.Tarred) : h.wall, frame = logs;
        float eaves = h.eaves + lift * 0.55f, first = lift + 2.3f, top = lift + FjordTownKit.FloorTop + 0.1f;
        r.floor = top;
        float x0 = jetty, z0 = jetty, x1 = wide - jetty, z1 = deep - jetty;
        LoftPosts(r, h, down, door, lift, frame, x0, z0, x1, z1);

        float high = Mathf.Min(1.98f, first - top - 0.06f);
        var entry = new TimberHole(door - x0, top, 0.95f, high);
        TimberParts.Logs(r, x0, z0, x1, z1, lift + 0.08f, first, logs, new[] { entry }, seed);
        var under = TimberFace.Round(x0, z0, x1, z1);
        r.Begin(KitPart.Post, CityLooks.WornPlank);
        under[0].Box(r, CityLooks.WornPlank, entry.x - 0.2f, entry.x, top - 0.02f, entry.Top + 0.02f, -0.17f, 0.12f);
        under[0].Box(r, CityLooks.WornPlank, entry.Right, entry.Right + 0.2f, top - 0.02f, entry.Top + 0.02f, -0.17f, 0.12f);

        LoftSill(r, h, jetty, frame, first);

        var over = TimberFace.Round(0f, 0f, wide, deep);
        float foot = first + 0.24f, rail = foot + 0.78f, head = eaves - 0.16f;
        for (int k = 0; k < 4; k++)
        {
            var f = over[k];
            bool gabled = gable == (k % 2 == 0);
            if (LogLoft(h))
            {
                if (k == 0) TimberParts.Logs(r, 0.1f, 0.1f, wide - 0.1f, deep - 0.1f, foot, eaves, logs, new[] { new TimberHole(wide * 0.5f - 0.1f, foot + 0.3f, 0.6f, 0.8f) }, seed + 9);
                if (k == 0) TimberParts.Hatch(r, new TimberFace(new Vector3(0f, 0f, 0.02f), 0f, wide), new TimberHole(wide * 0.5f, foot + 0.3f, 0.6f, 0.8f), CityLooks.WornPlank, CityLooks.WornPlank, 1);
                if (gabled) TimberParts.Clad(r, f, boards, TimberCladding.Standing, eaves - 0.02f, eaves, h.rise, new[] { new TimberHole(f.length * 0.5f, eaves + h.rise * 0.3f, 0.3f, 0.34f) }, seed + 8 + k);
                continue;
            }
            if (k == 0 && Galleried(h) && head - rail > 0.35f)
            {
                TimberParts.Clad(r, f, boards, TimberCladding.Standing, foot, rail, 0f, Array.Empty<TimberHole>(), seed + 5);
                int n = Mathf.Max(3, Mathf.RoundToInt(f.length / 1.15f));
                r.Begin(KitPart.Post, frame);
                f.Box(r, frame, 0f, f.length, rail - 0.03f, rail + 0.09f, -0.06f, 0.16f);
                f.Box(r, frame, 0f, f.length, head - 0.04f, eaves + 0.02f, -0.03f, 0.17f);
                for (int i = 0; i <= n; i++)
                {
                    float x = Mathf.Lerp(0.12f, f.length - 0.12f, i / (float)n);
                    f.Box(r, frame, x - 0.09f, x + 0.09f, rail, head, -0.03f, 0.14f);
                    foreach (float s in new[] { -1f, 1f })
                        if (x + s * 0.2f > 0.1f && x + s * 0.2f < f.length - 0.1f) f.Box(r, frame, x + s * 0.2f - 0.05f, x + s * 0.2f + 0.05f, head - 0.33f, head + 0.02f, 0f, 0.1f, 0f, -s * 45f);
                }
                var behind = new TimberFace(new Vector3(0f, 0f, jetty + 0.3f), 0f, wide);
                TimberParts.Clad(r, behind, CityLooks.OldPlank, TimberCladding.Standing, foot, eaves + 0.1f, 0f, Array.Empty<TimberHole>(), seed + 6);
                if (gabled) TimberParts.Clad(r, f, boards, TimberCladding.Standing, eaves - 0.02f, eaves, h.rise, new[] { new TimberHole(f.length * 0.5f, eaves + h.rise * 0.36f, 0.32f, 0.36f) }, seed + 7);
                continue;
            }
            var slit = new List<TimberHole> { new(f.length * 0.5f, foot + 0.75f, 0.34f, 0.42f) };
            TimberParts.Clad(r, f, boards, TimberCladding.Standing, foot, eaves, gabled ? h.rise : 0f, slit, seed + 8 + k);
            TimberParts.Window(r, f, slit[0], frame, 1, 1);
        }
        if (!LogLoft(h)) r.Begin(KitPart.Post, frame);
        if (!LogLoft(h)) foreach (float x in new[] { 0f, wide }) foreach (float z in new[] { 0f, deep }) r.Add(SolidShape.Smooth, frame, new Vector3(Mathf.Clamp(x, 0.08f, wide - 0.08f), (foot + eaves) * 0.5f, Mathf.Clamp(z, 0.08f, deep - 0.08f)), new Vector3(0.3f, eaves - foot, 0.3f), Quaternion.identity);
        TimberParts.Roof(r, h.roof, CityLooks.OldPlank, 0f, 0f, wide, deep, eaves, h.rise, gable, seed, 0.5f, 0.5f);

        float face = LoftSteps(r, down, ground, door, top, z0);

        r.Begin(KitPart.Plank, CityLooks.WornPlank);
        r.Box(CityLooks.WornPlank, new Vector3(door - 0.5f, top - 0.05f, face - 0.06f), new Vector3(door + 0.5f, top, z0 + 0.02f));
        FjordTownKit.Floored(r, x0 + t, z0 - 0.02f, x1 - t, z1 - t, top);
        FjordTownKit.Entered(r, x0, z0, x1, z1, door, entry.wide, high, z0 - 0.17f, top, 0.1f);
        TimberParts.Hang(r, CityLooks.WornPlank, door, z0 + 0.24f + 0.01f + TimberParts.LeafThick, entry.wide, high, top, z0 - 0.17f, 1, false);
        r.Block(SolidShape.Box, logs, new Vector3(x0, 0f, z0), new Vector3(x1, first, z1));
        r.Block(SolidShape.Box, boards, new Vector3(0f, first, 0f), new Vector3(wide, eaves, deep));
        FjordTownKit.FarRoof(r, h.roof, new Vector3(-0.4f, eaves, -0.4f), new Vector3(wide + 0.4f, eaves + h.rise, deep + 0.4f), gable ? 0f : 90f);
    }

    static void LoftPosts(KitRecipe r, SettlementBuilding h, float down, float door, float lift, string frame, float x0, float z0, float x1, float z1)
    {
        float wide = h.wide, deep = h.deep;
        int seed = h.seed;
        int nx = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / 2.6f)), nz = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / 2.6f));
        for (int i = 0; i <= nx; i++)
            for (int j = 0; j <= nz; j++)
            {
                var at = new Vector3(Mathf.Lerp(x0 + 0.18f, x1 - 0.18f, i / (float)nx), 0f, Mathf.Lerp(z0 + 0.18f, z1 - 0.18f, j / (float)nz));
                r.Begin(KitPart.Footing, CityLooks.Dulled);
                r.Add(SolidShape.Box, CityLooks.Dulled, at + Vector3.up * (0.06f - (down + 0.06f) * 0.5f), new Vector3(0.62f, down + 0.06f, 0.6f), Quaternion.Euler(0f, 24f * (FjordTownKit.U(seed, i * 7 + j, 3233) - 0.5f), 0f));
                r.Begin(KitPart.Post, frame);
                r.Add(SolidShape.Smooth, frame, at + Vector3.up * 0.3f, new Vector3(0.34f, 0.56f, 0.34f), Quaternion.identity);
                r.Add(SolidShape.Smooth, frame, at + Vector3.up * 0.52f, new Vector3(0.24f, 0.2f, 0.24f), Quaternion.identity);
                r.Begin(KitPart.Footing, CityLooks.Slate);
                r.Add(SolidShape.Smooth, CityLooks.Slate, at + Vector3.up * 0.61f, new Vector3(0.78f, 0.09f, 0.74f), Quaternion.Euler(0f, 40f * FjordTownKit.U(seed, i * 7 + j, 3235), 0f));
            }
        r.Begin(KitPart.Beam, frame);
        foreach (float z in new[] { z0 + 0.12f, z1 - 0.12f }) r.Add(SolidShape.Smooth, frame, new Vector3(door, lift - 0.06f, z), new Vector3(0.3f, wide - 0.5f, 0.3f), Quaternion.Euler(0f, 0f, 90f));
        foreach (float x in new[] { x0 + 0.12f, x1 - 0.12f }) r.Add(SolidShape.Smooth, frame, new Vector3(x, lift + 0.04f, deep * 0.5f), new Vector3(0.28f, deep - 0.5f, 0.28f), Quaternion.Euler(90f, 0f, 0f));
    }

    static void LoftSill(KitRecipe r, SettlementBuilding h, float jetty, string frame, float first)
    {
        float wide = h.wide, deep = h.deep;
        r.Begin(KitPart.Beam, frame);
        foreach (float z in new[] { 0.12f, deep - 0.12f }) r.Box(frame, new Vector3(0f, first, z - 0.13f), new Vector3(wide, first + 0.24f, z + 0.13f));
        foreach (float x in new[] { 0.12f, wide - 0.12f }) r.Box(frame, new Vector3(x - 0.12f, first + 0.02f, 0f), new Vector3(x + 0.12f, first + 0.22f, deep));
        int joists = Mathf.Max(2, Mathf.RoundToInt(wide / 1.2f));
        for (int i = 0; i <= joists; i++)
        {
            float x = Mathf.Lerp(0.3f, wide - 0.3f, i / (float)joists);
            foreach (float z in new[] { 0f, deep - jetty }) r.Add(SolidShape.Smooth, frame, new Vector3(x, first - 0.08f, z + jetty * 0.5f), new Vector3(0.2f, jetty + 0.16f, 0.2f), Quaternion.Euler(90f, 0f, 0f));
        }
        KitParts.Decking(r, CityLooks.WornPlank, new Vector3(0.05f, first + 0.2f, 0.05f), wide - 0.1f, deep - 0.1f, 0.05f, 0.26f, true);
    }

    static float LoftSteps(KitRecipe r, float down, Func<Vector2, float> ground, float door, float top, float z0)
    {
        r.Begin(KitPart.Stair, CityLooks.Dulled);
        float gap = 0.14f, face = z0 - 0.17f - gap;
        int flight = 4;
        while (flight < 12 && top - 0.16f - (flight - 1) * 0.2f - ground(new Vector2(door, face - 0.2f - flight * 0.29f)) > 0.22f) flight++;
        for (int k = 0; k < flight; k++) r.Box(k % 2 == 0 ? CityLooks.Dulled : CityLooks.Rubble, new Vector3(door - 0.62f, Mathf.Min(-down, top - 0.6f - k * 0.2f), face - (k + 1) * 0.29f), new Vector3(door + 0.62f, top - 0.16f - k * 0.2f, face - k * 0.29f));
        return face;
    }

    public static bool BoatIn(SettlementBuilding h) => h.kit == FjordTownKit.Boathouse && FjordTownKit.U(h.seed, 6, 3241) < 0.7f;

    internal static void BoathouseOf(KitRecipe r, SettlementBuilding h, float down)
    {
        float wide = h.wide, deep = h.deep, door = wide * 0.5f, stone = 0.55f, t = TimberParts.Thick, eaves = h.eaves, setBack = 0.35f;
        int seed = h.seed;
        string boards = h.wall == CityLooks.Rubble ? (FjordTownKit.U(seed, 1, 3241) < 0.5f ? CityLooks.Tarred : FjordTownKit.U(seed, 2, 3241) < 0.35f ? CityLooks.RedBoard : CityLooks.WornPlank) : h.wall, frame = CityLooks.OldLog;
        var faces = TimberFace.Round(0f, 0f, wide, deep);
        TimberParts.Stone(r, faces[1], 0f, deep, -down, eaves - 0.1f, stone, seed + 1, 0.24f, 0.1f);
        TimberParts.Stone(r, faces[3], 0f, deep, -down, eaves - 0.1f, stone, seed + 2, 0.24f, 0.1f);
        foreach (float x in new[] { 0f, wide - stone }) TimberParts.Stone(r, faces[0], x, x + stone, -down, eaves - 0.1f, setBack, seed + 8 + (int)x, 0.24f, 0.06f);
        TimberParts.Stone(r, faces[2], stone * 0.8f, wide - stone * 0.8f, -down, eaves * 0.6f, stone, seed + 3, 0.24f, 0.1f);
        r.Begin(KitPart.Beam, frame);
        foreach (float x in new[] { stone * 0.5f, wide - stone * 0.5f }) r.Box(frame, new Vector3(x - 0.13f, eaves - 0.12f, 0.02f), new Vector3(x + 0.13f, eaves + 0.06f, deep - 0.02f));
        float gate = Mathf.Min(2.3f, wide - 2f * stone - 0.5f), high = Mathf.Min(FjordTownKit.DoorHigh, eaves - 0.1f);
        var entry = new TimberHole(door, FjordTownKit.FloorTop, gate, high);
        var shore = new TimberFace(new Vector3(0f, 0f, setBack), 0f, wide);
        var hatch = new TimberHole(door, eaves + h.rise * 0.28f, 0.6f, 0.55f);
        TimberParts.Clad(r, shore, boards, TimberCladding.Standing, 0f, eaves, h.rise, new[] { entry, hatch }, seed + 4);
        TimberParts.Cased(r, shore, entry, CityLooks.WornPlank, false);
        TimberParts.Hatch(r, shore, hatch, CityLooks.OldPlank, CityLooks.WornPlank, 1);
        var land = faces[2];
        TimberParts.Clad(r, land, boards, TimberCladding.Standing, eaves * 0.6f, eaves, h.rise, new[] { new TimberHole(door, eaves + 0.15f, 0.5f, 0.45f) }, seed + 5);
        TimberParts.Window(r, land, new TimberHole(door, eaves + 0.15f, 0.5f, 0.45f), CityLooks.WornPlank, 2, 1);
        TimberParts.Roof(r, h.roof, CityLooks.OldPlank, 0f, 0f, wide, deep, eaves, h.rise, true, seed, 0.25f, 0.25f, 0.3f);

        r.Within = true;
        r.Begin(KitPart.Beam, frame);
        for (float z = 1.4f; z < deep - 0.8f; z += 1.9f) r.Box(frame, new Vector3(stone * 0.5f, eaves + 0.02f, z - 0.08f), new Vector3(wide - stone * 0.5f, eaves + 0.2f, z + 0.08f));
        r.Within = false;
        r.Begin(KitPart.Beam, frame);
        for (int k = 0; k < 3; k++)
            r.Add(SolidShape.Smooth, frame, new Vector3(door, 0.06f, -0.5f - k * 0.75f), new Vector3(0.15f, 1.7f, 0.15f), Quaternion.Euler(0f, 0f, 90f) * Quaternion.Euler(0f, 0f, 0f));
        FjordTownKit.Floored(r, stone, setBack, wide - stone, deep - stone, FjordTownKit.FloorTop, CityLooks.EarthFloor);
        float b = KitRecipe.Body + 0.09f;
        r.Door(door, gate, high, setBack, FjordTownKit.FloorTop);
        r.Threshold(new Vector3(door - gate * 0.5f + 0.06f, FjordTownKit.FloorTop, setBack), new Vector3(door + gate * 0.5f - 0.06f, FjordTownKit.FloorTop + high - 0.12f, setBack + t + 0.15f), setBack);
        float swung = setBack + t + gate * 0.5f + 0.15f, clear = gate * 0.5f - KitRecipe.Body - 0.12f;
        r.Room(new Vector3(door - clear, FjordTownKit.FloorTop, setBack + t + 0.1f), new Vector3(door + clear, FjordTownKit.FloorTop + high, swung + b + 0.02f));
        float roomFrom = stone, roomTo = wide - stone;
        if (BoatIn(h))
        {
            bool left = FjordTownSteads.AtTheLeft(h);
            float beam = FjordTownThings.RowboatWide, x = left ? stone + 0.1f + beam * 0.5f : wide - stone - 0.1f - beam * 0.5f, long1 = FjordTownThings.RowboatLong;
            foreach (var s in FjordTownThings.Rowboat(seed, false).near) r.within.Add(s.Moved(Quaternion.Euler(0f, 90f, 0f), new Vector3(x, FjordTownKit.FloorTop, Mathf.Min(deep - stone - 0.2f - long1 * 0.5f, swung + 0.85f + long1 * 0.5f)), -1));
            if (left) roomFrom = x + beam * 0.5f;
            else roomTo = x - beam * 0.5f;
        }
        r.Room(new Vector3(roomFrom + b, FjordTownKit.FloorTop, swung + b), new Vector3(roomTo - b, FjordTownKit.FloorTop + high, deep - stone - b));
        TimberParts.Hang(r, boards == CityLooks.Tarred ? CityLooks.WornPlank : boards, door, setBack + t + 0.01f + TimberParts.LeafThick, gate, high, FjordTownKit.FloorTop, setBack, 1, true);
        r.Block(SolidShape.Box, CityLooks.Dulled, Vector3.zero, new Vector3(wide, eaves, deep));
        FjordTownKit.FarRoof(r, h.roof, new Vector3(-0.2f, eaves, -0.2f), new Vector3(wide + 0.2f, eaves + h.rise, deep + 0.2f));
    }
}

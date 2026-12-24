using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static FjordTownKit;

// The fjord town's mills (FjordTownKit): the grain mill with its wheel, the saw mill with its stacked planks.
public static class FjordMillKit
{
    const float Thick = TimberParts.Thick;

    public static void MillOf(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        if (h.wide > 9f) SawMill(r, h, down);
        else GrainMill(r, h, down, ground);
    }

    static void GrainMill(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        float wide = h.wide, deep = h.deep, eaves = h.eaves, door = wide * 0.5f, lift = 0.3f, top = lift + FloorTop, base1 = 1.05f, high = 1.98f;
        int seed = h.seed;
        string logs = FjordTownSteads.LogsOf(seed);
        r.floor = top;
        var faces = TimberFace.Round(0f, 0f, wide, deep);
        var entry = new TimberHole(door, top, 1f, high);
        for (int k = 0; k < 4; k++) FjordTownSteads.StoneWall(r, faces[k], 0f, faces[k].length, -down, base1, seed + 20 * k, k == 0 ? new[] { new TimberHole(door, lift, 1f, base1 - lift + 0.02f) } : Array.Empty<TimberHole>());
        FjordTownSteads.LogHouse(r, 0.12f, 0.12f, wide - 0.12f, deep - 0.12f, base1, eaves, h.rise, false, logs, CityLooks.WornPlank, new[] { new TimberHole(door - 0.12f, top, 1f, high) }, seed);
        r.Begin(KitPart.Post, CityLooks.WornPlank);
        faces[0].Box(r, CityLooks.WornPlank, entry.x - 0.16f, entry.x, top, entry.Top, -0.06f, 0.3f);
        faces[0].Box(r, CityLooks.WornPlank, entry.Right, entry.Right + 0.16f, top, entry.Top, -0.06f, 0.3f);
        faces[0].Box(r, CityLooks.WornPlank, entry.x - 0.25f, entry.Right + 0.25f, entry.Top, entry.Top + 0.14f, -0.08f, 0.3f);
        foreach (float x in new[] { 1.1f, wide - 1.1f }) FjordTownSteads.LogWindow(r, faces[0], new TimberHole(x, 1.4f, 0.6f, 0.65f), CityLooks.OldLimewash);
        foreach (int k in new[] { 1, 3 }) FjordTownSteads.LogWindow(r, faces[k], new TimberHole(deep * 0.5f, 1.4f, 0.6f, 0.65f), CityLooks.OldLimewash);
        TimberParts.Roof(r, h.roof, CityLooks.OldPlank, 0f, 0f, wide, deep, eaves, h.rise, false, seed);
        Wheel(r, wide * 0.5f, deep, FjordTownSteads.WheelAxle, FjordTownSteads.WheelAcross, down, seed);
        FjordTownKit.Steps(r, door, 1f, -0.05f, top, 0.1f, ground);
        FjordTownKit.Floored(r, FjordTownSteads.StoneThick, FjordTownSteads.StoneThick, wide - FjordTownSteads.StoneThick, deep - FjordTownSteads.StoneThick, top);
        r.Within = true;
        r.Begin(KitPart.Tub, CityLooks.Rubble);
        float sx = wide * 0.5f, sz = deep - FjordTownSteads.StoneThick - 0.72f;
        r.Box(CityLooks.WornPlank, new Vector3(sx - 0.8f, top, sz - 0.65f), new Vector3(sx + 0.8f, top + 0.5f, sz + 0.65f));
        r.Add(SolidShape.Smooth, CityLooks.Rubble, new Vector3(sx, top + 0.6f, sz), new Vector3(1.15f, 0.2f, 1.15f), Quaternion.identity);
        r.Add(SolidShape.Smooth, CityLooks.Dulled, new Vector3(sx, top + 0.79f, sz), new Vector3(1.1f, 0.17f, 1.1f), Quaternion.identity);
        r.Add(SolidShape.Pyramid, CityLooks.WornPlank, new Vector3(sx, top + 1.35f, sz), new Vector3(0.8f, 0.6f, 0.8f), Quaternion.Euler(180f, 0f, 0f));
        r.Within = false;
        float b = KitRecipe.Body + 0.09f, t = FjordTownSteads.StoneThick, near = t + TimberParts.LeafThick + 0.05f + b;
        r.Door(door, 1f, high, 0f, top);
        r.Threshold(new Vector3(door - 0.44f, top, 0f), new Vector3(door + 0.44f, top + high - 0.1f, near), 0f);
        r.Room(new Vector3(t + b, top, near), new Vector3(wide - t - b, top + high, sz - 0.65f - b));
        TimberParts.Hang(r, CityLooks.WornPlank, door, t + 0.01f + TimberParts.LeafThick, 1f, high, top, 0f, 1, false);
        r.Block(SolidShape.Box, logs, Vector3.zero, new Vector3(wide, eaves, deep));
        FjordTownKit.FarRoof(r, h.roof, new Vector3(-0.3f, eaves, -0.3f), new Vector3(wide + 0.3f, eaves + h.rise, deep + 0.3f), 90f);
    }

    static void Wheel(KitRecipe r, float x, float deep, float y, float across, float down, int seed)
    {
        r.Fine();
        float z = deep + FjordTownSteads.WheelOff + FjordTownSteads.WheelWide * 0.5f, reach = across * 0.5f;
        string wood = CityLooks.OldLog, plank = CityLooks.WornPlank;
        r.Begin(KitPart.Beam, wood);
        r.Add(SolidShape.Smooth, wood, new Vector3(x, y, deep + (FjordTownSteads.WheelOff + FjordTownSteads.WheelWide + 0.5f) * 0.5f), new Vector3(0.3f, FjordTownSteads.WheelOff + FjordTownSteads.WheelWide + 0.5f, 0.3f), Quaternion.Euler(90f, 0f, 0f));
        const int parts = 14;
        for (int i = 0; i < parts; i++)
        {
            float a = 360f * (i + 0.5f) / parts;
            var turn = Quaternion.Euler(0f, 0f, a);
            float chord = 2f * reach * Mathf.Sin(Mathf.PI / parts) + 0.03f;
            foreach (float s in new[] { -1f, 1f }) r.Add(SolidShape.Box, wood, new Vector3(x, y, z + s * FjordTownSteads.WheelWide * 0.46f) + turn * new Vector3(0f, reach - 0.1f, 0f), new Vector3(chord, 0.2f, 0.07f), turn);
            r.Add(SolidShape.Box, plank, new Vector3(x, y, z) + Quaternion.Euler(0f, 0f, a + 180f / parts) * new Vector3(0f, reach - 0.12f, 0f), new Vector3(0.05f, 0.34f, FjordTownSteads.WheelWide * 0.9f), Quaternion.Euler(0f, 0f, a + 180f / parts + 24f));
        }
        for (int i = 0; i < 3; i++)
            foreach (float s in new[] { -1f, 1f }) r.Add(SolidShape.Box, wood, new Vector3(x, y, z + s * FjordTownSteads.WheelWide * 0.46f), new Vector3(0.12f, across - 0.2f, 0.07f), Quaternion.Euler(0f, 0f, 60f * i));
        float outer = deep + FjordTownSteads.WheelOff + FjordTownSteads.WheelWide + 0.3f;
        TimberParts.Stone(r, new TimberFace(new Vector3(x + 0.35f, 0f, outer + 0.3f), 180f, 0.7f), 0f, 0.7f, -down, y - 0.16f, 0.35f, seed + 95, 0.24f, 0.03f);
        r.FineTo();
        r.Plain(SolidShape.Round, wood, new Vector3(x, y, z), new Vector3(across, FjordTownSteads.WheelWide, across), Quaternion.Euler(90f, 0f, 0f));
    }

    static void SawMill(KitRecipe r, SettlementBuilding h, float down)
    {
        float wide = h.wide, deep = h.deep, eaves = h.eaves, door = wide * 0.5f, bay = 4.3f, gate = 1.5f, high = DoorHigh;
        int seed = h.seed;
        string wall = CityLooks.WornPlank, post = CityLooks.OldLog;
        var whole = TimberFace.Round(0f, 0f, wide, deep);
        var body = TimberFace.Round(bay, 0f, wide, deep);
        for (int i = 0; i < 4; i++) TimberParts.Stone(r, body[i], 0.02f, body[i].length - 0.02f, -down, FloorTop, Thick + 0.05f, seed * 5 + i, 0.24f, 0.05f);
        var entry = new TimberHole(door - bay, FloorTop, gate, high);
        for (int k = 0; k < 4; k++)
        {
            var f = body[k];
            var holes = new List<TimberHole>();
            if (k == 0) foreach (float x in new[] { 4.4f, 6.4f }) holes.Add(new TimberHole(x, 1.05f, 0.8f, 0.75f));
            if (k == 2) foreach (float x in new[] { 1.5f, 3.9f, 6.2f }) holes.Add(new TimberHole(x, 1.05f, 0.8f, 0.75f));
            var cut = k == 0 ? holes.Append(entry).ToList() : k == 3 ? new List<TimberHole> { new(deep * 0.5f, 0.4f, 1.5f, 1.5f) } : holes;
            TimberParts.Clad(r, f, wall, TimberCladding.Standing, FloorTop, eaves, k == 1 ? h.rise : 0f, cut, seed + 11 + k);
            foreach (var p in holes) TimberParts.Window(r, f, p, CityLooks.OldPlank, 2, 2);
        }
        FjordBarnKit.Dark(r, body[3], new[] { new TimberHole(deep * 0.5f, 0.4f, 1.5f, 1.5f) });
        TimberParts.Clad(r, whole[3], wall, TimberCladding.Standing, eaves - 0.02f, eaves, h.rise, Array.Empty<TimberHole>(), seed + 19);
        TimberParts.Cased(r, body[0], entry, CityLooks.OldPlank, false);
        TimberParts.Corners(r, body, CityLooks.OldPlank, 0f, eaves);
        r.Begin(KitPart.Post, post);
        foreach (float x in new[] { 0.12f, bay * 0.52f })
            foreach (float z in new[] { 0.12f, deep - 0.12f })
            {
                r.Box(CityLooks.Dulled, new Vector3(x - 0.2f, -down, z - 0.2f), new Vector3(x + 0.2f, 0.08f, z + 0.2f));
                r.Box(post, new Vector3(x - 0.1f, 0.06f, z - 0.1f), new Vector3(x + 0.1f, eaves, z + 0.1f));
                foreach (float s in new[] { -1f, 1f })
                    if (x + s * 0.35f > 0f) r.Add(SolidShape.Box, post, new Vector3(x + s * 0.32f, eaves - 0.36f, z), new Vector3(0.09f, 0.85f, 0.09f), Quaternion.Euler(0f, 0f, -s * 45f));
            }
        foreach (float z in new[] { 0.12f, deep - 0.12f }) r.Box(post, new Vector3(0f, eaves - 0.1f, z - 0.09f), new Vector3(bay + 0.1f, eaves + 0.06f, z + 0.09f));
        TimberParts.Roof(r, h.roof, CityLooks.OldPlank, 0f, 0f, wide, deep, eaves, h.rise, false, seed);
        float sz = deep * 0.5f;
        r.Begin(KitPart.Beam, CityLooks.WornPlank);
        foreach (float s in new[] { -0.4f, 0.4f }) r.Box(CityLooks.WornPlank, new Vector3(0.15f, 0.42f, sz + s - 0.07f), new Vector3(bay - 0.05f, 0.56f, sz + s + 0.07f));
        foreach (float x in new[] { 0.5f, 1.7f, 2.9f, 4.0f }) r.Box(post, new Vector3(x - 0.08f, -down, sz - 0.5f), new Vector3(x + 0.08f, 0.42f, sz + 0.5f));
        r.Add(SolidShape.Smooth, CityLooks.Log, new Vector3(1.75f, 0.8f, sz), new Vector3(0.46f, 3f, 0.46f), Quaternion.Euler(0f, 0f, 90f));
        foreach (float s in new[] { -0.55f, 0.55f }) r.Box(post, new Vector3(3.3f, 0.05f, sz + s - 0.08f), new Vector3(3.46f, eaves - 0.1f, sz + s + 0.08f));
        foreach (float y in new[] { 0.3f, 1.95f }) r.Box(post, new Vector3(3.32f, y, sz - 0.5f), new Vector3(3.44f, y + 0.14f, sz + 0.5f));
        r.Box(CityLooks.Dulled, new Vector3(3.32f, 0.4f, sz - 0.01f), new Vector3(3.44f, 1.96f, sz + 0.01f));
        Wheel(r, bay + 1.2f, deep, 0.75f, 2.1f, down, seed);
        FjordTownKit.Floored(r, bay + Thick, Thick, wide - Thick, deep - Thick, FloorTop);
        r.Begin(KitPart.Footing, CityLooks.Slate);
        r.Box(CityLooks.Slate, new Vector3(door - 0.9f, -down, -0.6f), new Vector3(door + 0.9f, FloorTop, 0.02f));
        FjordTownSteads.Gated(r, bay, 0f, wide, deep, door, gate, high, 0f, FloorTop, Thick, CityLooks.OldPlank);
        r.Block(SolidShape.Box, wall, new Vector3(bay, 0f, 0f), new Vector3(wide, eaves, deep));
        FjordTownKit.FarRoof(r, h.roof, new Vector3(-0.3f, eaves, -0.3f), new Vector3(wide + 0.3f, eaves + h.rise, deep + 0.3f), 90f);
    }

    internal static void Stacked(KitRecipe r, float x0, float x1, float y0, float y1, float z, float longest, int seed)
    {
        r.Fine();
        r.Begin(KitPart.Beam, CityLooks.Log);
        int row = 0;
        for (float y = y0; y < y1 - 0.08f; y += 0.15f, row++)
            for (float x = x0 + (row % 2) * 0.08f; x < x1 - 0.08f; x += 0.17f)
            {
                int k = row * 61 + (int)(x * 10f);
                float thick = 0.13f + 0.045f * U(seed, k, 3421);
                r.Add(SolidShape.Round, U(seed, k, 3423) < 0.3f ? CityLooks.OldLog : CityLooks.Log, new Vector3(x + 0.08f, y + 0.075f, z + longest * 0.5f + 0.05f * KitNoise.Hash(seed, k, 3425)), new Vector3(thick, longest, thick), Quaternion.Euler(90f, 0f, 0f));
            }
        r.FineTo();
        r.PlainBox(CityLooks.Log, new Vector3(x0, y0, z), new Vector3(x1, y1, z + longest));
    }
}

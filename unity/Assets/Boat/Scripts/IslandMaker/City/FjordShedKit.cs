using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static FjordTownKit;

// The fjord town's sheds (FjordTownKit): the tar house, the smokehouse of logs, the open bay with its stacked wood, the slatted fish shed.
public static class FjordShedKit
{
    const float Thick = TimberParts.Thick;

    public static FjordTownSteads.ShedForm ShedOf(SettlementBuilding h) => h.household.use == "TarHouse" ? FjordTownSteads.ShedForm.Tar : h.household.use == "Smokehouse" ? FjordTownSteads.ShedForm.Smoke : U(h.seed, 1, 3403) < 0.5f ? FjordTownSteads.ShedForm.Slatted : FjordTownSteads.ShedForm.OpenBay;

    public static void ShedOf(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        var form = ShedOf(h);
        float wide = h.wide, deep = h.deep, eaves = h.eaves, door = wide * 0.5f, gate = 0.95f, high = Mathf.Min(1.98f, eaves - 0.16f);
        int seed = h.seed;
        bool gable = deep > wide, left = FjordTownSteads.AtTheLeft(h), logged = form == FjordTownSteads.ShedForm.Smoke;
        string wall = FjordTownSteads.BoardsOf(h), trim = wall == CityLooks.RedBoard ? CityLooks.WhiteBoard : CityLooks.OldPlank;
        float bay = form == FjordTownSteads.ShedForm.OpenBay ? 1.45f : 0f, x0 = left ? bay : 0f, x1 = wide - (left ? 0f : bay);
        var body = TimberFace.Round(x0, 0f, x1, deep);
        for (int i = 0; i < 4; i++) TimberParts.Stone(r, body[i], 0.02f, body[i].length - 0.02f, -down, 0.02f, Thick + 0.05f, seed * 5 + i, 0.24f, 0.06f);
        var entry = new TimberHole(door - x0, FloorTop, gate, high);
        float face = logged ? -0.17f : 0f;
        if (logged) FjordTownSteads.LogHouse(r, 0f, 0f, wide, deep, 0.02f, eaves, h.rise, gable, CityLooks.OldLog, CityLooks.WornPlank, new[] { entry }, seed);
        else
            for (int k = 0; k < 4; k++)
            {
                ShedWall(r, h, form, gable, left, wall, body, entry, k);
            }
        if (!logged)
        {
            TimberParts.Corners(r, body, trim, 0f, eaves);
            TimberParts.Cased(r, body[0], entry, trim, false);
        }
        else
        {
            r.Begin(KitPart.Post, CityLooks.WornPlank);
            body[0].Box(r, CityLooks.WornPlank, entry.x - 0.16f, entry.x, 0f, entry.Top + 0.02f, -0.17f, 0.12f);
            body[0].Box(r, CityLooks.WornPlank, entry.Right, entry.Right + 0.16f, 0f, entry.Top + 0.02f, -0.17f, 0.12f);
        }
        if (bay > 0f)
        {
            OpenBay(r, h, down, gable, left, wall, x0, x1);
        }
        if (form == FjordTownSteads.ShedForm.Slatted)
        {
            FishRacks(r, h);
        }
        TimberParts.Roof(r, h.roof, CityLooks.OldPlank, 0f, 0f, wide, deep, eaves, h.rise, gable, seed);
        if (form == FjordTownSteads.ShedForm.Smoke)
        {
            SmokeVent(r, h);
        }
        if (form == FjordTownSteads.ShedForm.Tar) TimberParts.Chimney(r, wide * 0.5f, deep * 0.72f, eaves + h.rise * 0.3f, eaves + h.rise + 0.75f, seed, 0.75f, 0.75f);
        r.Begin(KitPart.Footing, CityLooks.Slate);
        r.Box(CityLooks.Slate, new Vector3(door - 0.6f, -down, face - 0.5f), new Vector3(door + 0.6f, FloorTop, logged ? Thick + 0.02f : face - 0.01f));
        if (FloorTop - ground(new Vector2(door, face - 0.65f)) > 0.24f) FjordTownKit.Steps(r, door, 0.8f, face - 0.48f, FloorTop - 0.14f, 0.1f, ground);
        FjordTownKit.Floored(r, x0 + Thick, Thick, x1 - Thick, deep - Thick, FloorTop, form == FjordTownSteads.ShedForm.Smoke ? CityLooks.Smoked : CityLooks.EarthFloor);
        float into = logged ? 0.1f : 0f, inside = form == FjordTownSteads.ShedForm.Slatted ? 0.62f : 0f;
        FjordTownKit.Entered(r, x0 + inside, 0f, x1 - inside, deep, door, gate, high, 0f, FloorTop, into);
        if (logged)
        {
            r.thresholds.Clear();
            r.Threshold(new Vector3(door - gate * 0.5f + 0.06f, FloorTop, face), new Vector3(door + gate * 0.5f - 0.06f, FloorTop + high - 0.08f, r.rooms[0].lo.z), face);
        }
        TimberParts.Hang(r, wall == CityLooks.Tarred ? CityLooks.WornPlank : CityLooks.OldPlank, door, Thick + into + 0.01f + TimberParts.LeafThick, gate, high, FloorTop, 0f, 1, false);
        r.Block(SolidShape.Box, wall, new Vector3(x0, 0f, 0f), new Vector3(x1, eaves, deep));
        FjordTownKit.FarRoof(r, h.roof, new Vector3(-0.3f, eaves, -0.3f), new Vector3(wide + 0.3f, eaves + h.rise, deep + 0.3f), gable ? 0f : 90f);
    }

    static void ShedWall(KitRecipe r, SettlementBuilding h, FjordTownSteads.ShedForm form, bool gable, bool left, string wall, TimberFace[] body, TimberHole entry, int k)
    {
        float eaves = h.eaves;
        int seed = h.seed;
        var f = body[k];
        bool gabled = gable == (k % 2 == 0);
        var holes = new List<TimberHole>();
        if (form == FjordTownSteads.ShedForm.Tar && k != 0 && !gabled) holes.Add(new TimberHole(f.length * 0.5f, 1.1f, 0.6f, 0.5f));
        if (form == FjordTownSteads.ShedForm.OpenBay && gabled && k != (left ? 3 : 1)) holes.Add(new TimberHole(f.length * 0.5f, 1.15f, 0.5f, 0.45f));
        if (form == FjordTownSteads.ShedForm.Slatted)
        {
            r.Begin(KitPart.Plank, wall);
            f.Box(r, wall, 0f, f.length, eaves - 0.18f, eaves, 0f, 0.1f);
            if (gabled) TimberParts.Clad(r, f, wall, TimberCladding.Standing, eaves - 0.02f, eaves, h.rise, Array.Empty<TimberHole>(), seed + 11 + k);
            r.Begin(KitPart.Plank, wall);
            for (float x = 0.02f; x < f.length - 0.1f; x += 0.21f)
                if (k != 0 || x + 0.14f < entry.x || x > entry.Right) f.Box(r, wall, x, x + 0.14f, 0f, eaves - 0.05f, 0.01f, 0.05f);
            f.Box(r, wall, 0f, k == 0 ? entry.x : f.length, 1f, 1.12f, 0.05f, 0.1f);
            if (k == 0) f.Box(r, wall, entry.Right, f.length, 1f, 1.12f, 0.05f, 0.1f);
        }
        else TimberParts.Clad(r, f, wall, TimberCladding.Standing, 0f, eaves, gabled ? h.rise : 0f, k == 0 ? holes.Append(entry).ToList() : holes, seed + 11 + k);
        foreach (var p in holes) TimberParts.Window(r, f, p, CityLooks.OldLimewash, 2, 1);
    }

    static void OpenBay(KitRecipe r, SettlementBuilding h, float down, bool gable, bool left, string wall, float x0, float x1)
    {
        float wide = h.wide, deep = h.deep, eaves = h.eaves;
        int seed = h.seed;
        float a = left ? 0f : x1, b = left ? x0 : wide, edge = left ? 0.09f : wide - 0.09f;
        r.Begin(KitPart.Post, CityLooks.OldLog);
        foreach (float z in new[] { 0.09f, deep - 0.09f }) r.Box(CityLooks.OldLog, new Vector3(edge - 0.08f, -down, z - 0.08f), new Vector3(edge + 0.08f, eaves, z + 0.08f));
        foreach (float z in new[] { 0.08f, deep - 0.08f }) r.Box(CityLooks.OldLog, new Vector3(a, eaves - 0.12f, z - 0.07f), new Vector3(b, eaves + 0.04f, z + 0.07f));
        TimberParts.Clad(r, TimberFace.Round(0f, 0f, wide, deep)[left ? 3 : 1], wall, TimberCladding.Standing, eaves - 0.02f, eaves, gable ? 0f : h.rise, Array.Empty<TimberHole>(), seed + 21);
        FjordMillKit.Stacked(r, a + 0.12f, b - 0.12f, 0.02f, 1.55f + 0.3f * U(seed, 6, 3403), 0.25f, 0.55f, seed);
        FjordMillKit.Stacked(r, a + 0.12f, b - 0.12f, 0.02f, 1.2f, 0.95f, 0.55f, seed + 1);
    }

    static void FishRacks(KitRecipe r, SettlementBuilding h)
    {
        float wide = h.wide, deep = h.deep;
        int seed = h.seed;
        foreach (float s in new[] { -1f, 1f })
        {
            r.Within = true;
            r.Begin(KitPart.Beam, CityLooks.Log);
            float a = s < 0f ? 0.16f : wide - 0.72f;
            for (int row = 0; row < 7; row++)
                for (float z = 0.4f; z < deep - 0.3f; z += 0.19f)
                    r.Add(SolidShape.Box, CityLooks.Log, new Vector3(a + 0.28f, FloorTop + 0.09f + row * 0.17f, z + (row % 2) * 0.05f), new Vector3(0.55f, 0.15f, 0.16f), Quaternion.Euler(12f * KitNoise.Hash(seed, row * 31 + (int)(z * 9f), 3427), 0f, 0f));
            r.Within = false;
        }
    }

    static void SmokeVent(KitRecipe r, SettlementBuilding h)
    {
        float wide = h.wide, deep = h.deep, eaves = h.eaves;
        int seed = h.seed;
        float y = eaves + h.rise;
        r.Begin(KitPart.Panel, CityLooks.OldPlank);
        r.Box(CityLooks.Soot, new Vector3(wide * 0.5f - 0.45f, y, deep * 0.5f - 0.25f), new Vector3(wide * 0.5f + 0.45f, y + 0.62f, deep * 0.5f + 0.25f));
        foreach (float x in new[] { -0.45f, 0.45f }) foreach (float z in new[] { -0.25f, 0.25f }) r.Box(CityLooks.OldPlank, new Vector3(wide * 0.5f + x - 0.05f, y, deep * 0.5f + z - 0.05f), new Vector3(wide * 0.5f + x + 0.05f, y + 0.68f, deep * 0.5f + z + 0.05f));
        TimberParts.Roof(r, CityLooks.OldPlank, null, wide * 0.5f - 0.5f, deep * 0.5f - 0.32f, wide * 0.5f + 0.5f, deep * 0.5f + 0.32f, y + 0.66f, 0.25f, false, seed, 0.1f, 0.1f, 0.1f);
    }
}

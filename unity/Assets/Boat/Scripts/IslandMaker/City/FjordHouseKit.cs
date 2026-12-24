using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The fjord town's town house (FjordTownKit): long or gable to the street, its porch or its hood over the door, the ark over the biggest.
public static class FjordHouseKit
{
    internal static void House(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground, float ahead)
    {
        bool gable = h.deep > h.wide, two = h.eaves > 4f, rich = h.household.standing == Standing.High, poor = h.household.standing == Standing.Low, passage = h.household.use == "WharfHouse";
        int slots = Slots(h.wide, poor);
        int seed = h.seed;
        float wide = h.wide, deep = h.deep, t = TimberParts.Thick, door = wide * 0.5f + h.doorOff, lift = passage ? 0.12f : poor ? 0.16f : rich ? 0.52f : 0.36f, top = lift + FjordTownKit.FloorTop, eaves = h.eaves + lift - (poor && !two ? 0f : 0.1f);
        string wall = h.wall, trim = FjordTownKit.TrimOf(wall), frame = FjordTownKit.FrameOf(wall);
        string leaf = wall switch { CityLooks.WhiteBoard => CityLooks.Tarred, CityLooks.RedBoard => FjordTownKit.U(seed, 1, 3211) < 0.5f ? CityLooks.WhiteBoard : CityLooks.Tarred, CityLooks.OchreBoard => CityLooks.RedBoard, _ => CityLooks.WornPlank };
        r.floor = top;
        var faces = TimberFace.Round(0f, 0f, wide, deep);
        FjordTownKit.Footing(r, faces, down, lift);
        float high = FjordHomes.DoorHigh(h, Mathf.Min(FjordTownKit.DoorHigh, eaves - top - 0.14f), h.rise), glassWide = rich ? 0.95f : poor ? 0.72f : 0.86f, glassHigh = rich ? 1.35f : poor ? 0.82f : 1.18f, sill = lift + (poor ? 0.95f : 0.8f);
        var cladding = poor && !two && wall != CityLooks.RedBoard ? TimberCladding.Standing : TimberCladding.Lapped;
        var entry = new TimberHole(door, top, rich ? 1.15f : 1.0f, high);
        bool home = FjordHomes.Furnishes(h);
        var holes = new List<TimberHole>[5];
        holes[4] = new List<TimberHole> { entry };
        float up = lift + FjordTownKit.Storey + 0.25f;
        for (int k = 0; k < 4; k++)
        {
            var f = faces[k];
            bool gabled = gable == (k % 2 == 0), dormer = k == 0 && Ark(h);
            var panes = new List<TimberHole>();
            int across = k == 0 ? slots : Mathf.Max(1, Mathf.FloorToInt((f.length - 0.9f) / (poor ? 2.5f : 1.95f)));
            if (k != 0 && passage) across = Mathf.Max(1, across - 1);
            for (int i = 0; i < across; i++)
            {
                float x = f.length * (i + 0.5f) / across;
                if (k == 0 && i == Mathf.Clamp(Mathf.FloorToInt(door / wide * across), 0, across - 1))
                {
                    if (two && !dormer) panes.Add(new TimberHole(slots > 3 ? x : door, up + 0.55f, glassWide, glassHigh));
                    continue;
                }
                if (k == 0 && Mathf.Abs(x - door) < 1.25f) x = door + Mathf.Sign(x - door) * 1.3f;
                if (x < 0.62f || x > f.length - 0.62f) continue;
                if (k != 2 || FjordTownKit.U(seed, i, 3213) < 0.75f) panes.Add(new TimberHole(x, sill, glassWide, Mathf.Min(glassHigh, eaves - sill - 0.25f)));
                if (two) panes.Add(new TimberHole(x, up + 0.55f, glassWide, glassHigh));
            }
            if (dormer && Mathf.Abs(h.doorOff) < 0.05f) panes.Add(new TimberHole(door, up + 0.55f, glassWide, glassHigh));
            if (gabled && h.rise > 2.3f) panes.Add(new TimberHole(f.length * 0.5f, eaves + 0.5f, poor ? 0.5f : 0.7f, poor ? 0.6f : 0.95f));
            TimberParts.Clad(r, f, wall, cladding, lift, eaves, gabled ? h.rise : 0f, k == 0 ? panes.Append(entry).ToList() : panes, seed + 11 + k);
            holes[k] = panes;
            foreach (var p in panes) TimberParts.Window(r, f, p, frame, 2, poor ? 2 : 3, home);
            TimberParts.Band(r, f, trim, lift - 0.04f, 0.18f, 0.085f, 0.06f, k == 0 ? entry : null);
            if (two) TimberParts.Band(r, f, trim, lift + FjordTownKit.Storey + 0.18f, 0.16f);
            if (gabled && !poor) TimberParts.Band(r, f, trim, eaves - 0.03f, 0.16f);
        }
        TimberParts.Corners(r, faces, trim, lift, eaves);
        TimberParts.Cased(r, faces[0], entry, frame, false);
        if (Ark(h)) ArkOf(r, h, eaves, trim, frame, wall);
        TimberParts.Roof(r, h.roof, trim, 0f, 0f, wide, deep, eaves, h.rise, gable, seed);
        if (h.porch > 0f) Porch(r, door, h.porch, top, ahead + 0.1f, trim, wall, seed);
        else if (rich && !passage) Hood(r, door, entry, trim, h.roof);
        else if (!poor && !passage && FjordTownKit.U(seed, 5, 3215) < 0.6f)
        {
            r.Begin(KitPart.Plank, trim);
            faces[0].Box(r, trim, entry.x - 0.35f, entry.Right + 0.35f, entry.Top + 0.3f, entry.Top + 0.35f, -0.62f, 0f, -16f);
            foreach (float x in new[] { entry.x - 0.22f, entry.Right + 0.22f }) r.Add(SolidShape.Box, trim, new Vector3(x, entry.Top + 0.02f, -0.24f), new Vector3(0.07f, 0.62f, 0.07f), Quaternion.Euler(-42f, 0f, 0f));
        }
        Chimneys(r, h, gable, two, eaves, home ? eaves + h.rise - 0.36f : eaves + h.rise * 0.6f);
        if (!passage || ahead > 0.12f) FjordTownKit.Steps(r, door, h.porch > 0f ? 1.25f : entry.wide, -0.05f - h.porch, top, ahead, ground);
        if (!home)
        {
            FjordTownKit.Floored(r, t, t, wide - t, deep - t, top);
            FjordTownKit.Ceiled(r, t, t, wide - t, deep - t, two ? lift + FjordTownKit.Storey : eaves - 0.06f, two || !poor);
        }
        FjordTownKit.Entered(r, 0f, 0f, wide, deep, door, entry.wide, high, 0f, top, 0f, !home);
        if (home) FjordHomes.Lay(r, h, 0f, 0f, wide, deep, top, eaves, h.rise, gable, door, entry.wide, two, holes);
        TimberParts.Hang(r, leaf, door, t + 0.01f + TimberParts.LeafThick, entry.wide, high, top, 0f, 1, false);
        r.Block(SolidShape.Box, wall, Vector3.zero, new Vector3(wide, eaves, deep));
        FjordTownKit.FarRoof(r, h.roof, new Vector3(-0.3f, eaves, -0.3f), new Vector3(wide + 0.3f, eaves + h.rise, deep + 0.3f), gable ? 0f : 90f);
    }

    static void Chimneys(KitRecipe r, SettlementBuilding h, bool gable, bool two, float eaves, float foot)
    {
        int seed = h.seed;
        float wide = h.wide, deep = h.deep;
        if (h.chimney)
        {
            float cap = eaves + h.rise + 0.75f, along = gable ? deep : wide;
            int stacks = along > 10f && two ? 2 : 1;
            for (int i = 0; i < stacks; i++)
            {
                float at = stacks == 2 ? along * (i == 0 ? 0.27f : 0.73f) : along * (FjordTownKit.U(seed, 3, 3217) < 0.5f ? 0.38f : 0.62f);
                TimberParts.Chimney(r, gable ? wide * 0.5f : at, gable ? at : deep * 0.5f, foot, cap, seed + i);
            }
        }
    }

    public static bool Ark(SettlementBuilding h) => h.kit == FjordTownKit.TownHouse && h.wide > h.deep && h.eaves > 4f && h.wide > 9.5f && h.household.standing != Standing.Low && (h.household.standing == Standing.High || FjordTownKit.U(h.seed, 7, 3219) < 0.4f);

    static void ArkOf(KitRecipe r, SettlementBuilding h, float eaves, string trim, string frame, string wall)
    {
        float half = 1.45f, door = h.wide * 0.5f, over = 1.05f, rise = 1.15f, slope = h.rise / (h.deep * 0.5f);
        var f = new TimberFace(new Vector3(door - half, 0f, -0.02f), 0f, half * 2f);
        var pane = new TimberHole(half, eaves + 0.22f, 0.85f, 1.0f);
        TimberParts.Clad(r, f, wall, TimberCladding.Lapped, eaves - 0.05f, eaves + over, rise, new[] { pane }, h.seed + 31);
        TimberParts.Window(r, f, pane, frame, 2, 3);
        float back = (over + rise) / slope + 0.1f;
        r.Begin(KitPart.Wall, wall);
        foreach (float x in new[] { door - half, door + half - 0.12f }) r.Box(wall, new Vector3(x, eaves - 0.05f, 0f), new Vector3(x + 0.12f, eaves + over, over / slope + 0.3f));
        TimberParts.Corners(r, new[] { f }, trim, eaves - 0.05f, eaves + over);
        TimberParts.Roof(r, h.roof == CityLooks.Turf ? CityLooks.OldPlank : h.roof, trim, door - half, 0f, door + half, back, eaves + over, rise, true, h.seed + 33, 0.3f, 0f, 0.28f);
    }

    public static int Slots(float wide, bool poor)
    {
        int across = Mathf.Max(2, Mathf.FloorToInt((wide - 0.9f) / (poor ? 2.5f : 1.95f)));
        return across % 2 == 0 ? across + 1 : across;
    }

    public static float DoorOff(float wide, float deep, FjordTownUse use, FjordTownPaint paint, int floors, int seed)
    {
        bool cottage = use == FjordTownUse.Cottage, bare = paint is FjordTownPaint.Tar or FjordTownPaint.Bare;
        if (!cottage && (use is not (FjordTownUse.TownHouse or FjordTownUse.Bakery or FjordTownUse.FarmHouse) || paint == FjordTownPaint.White && floors > 1) || wide < 5.4f || FjordTownKit.U(seed, 1, 3251) > 0.62f) return 0f;
        float hand = FjordTownKit.U(seed, 2, 3251) < 0.5f ? -1f : 1f;
        if (cottage && bare) return deep > 5.3f ? hand * wide * 0.13f : 0f;
        int slots = Slots(wide, cottage || bare);
        float each = wide / slots, off = hand * each * (slots > 4 ? (FjordTownKit.U(seed, 3, 3251) < 0.5f ? 2f : 1f) : 0.5f + 0.5f * FjordTownKit.U(seed, 4, 3251));
        return wide * 0.5f - Mathf.Abs(off) < 1.05f ? 0f : off;
    }

    static void Porch(KitRecipe r, float door, float deep, float top, float down, string trim, string wall, int seed)
    {
        float half = 0.98f, head = top + 2.08f, rise = 0.72f;
        bool boarded = FjordTownKit.U(seed, 8, 3253) < 0.5f;
        foreach (float s in new[] { -1f, 1f })
        {
            float x = door + s * (half - 0.07f);
            r.Begin(KitPart.Post, trim);
            r.Box(CityLooks.Dulled, new Vector3(x - 0.16f, -down, -deep - 0.02f), new Vector3(x + 0.16f, top - 0.1f, -deep + 0.3f));
            r.Box(trim, new Vector3(x - 0.065f, top - 0.1f, -deep), new Vector3(x + 0.065f, head, -deep + 0.13f));
            r.Box(trim, new Vector3(x - 0.08f, head, -deep - 0.08f), new Vector3(x + 0.08f, head + 0.13f, 0.02f));
            r.Add(SolidShape.Box, trim, new Vector3(x - s * 0.2f, head - 0.17f, -deep + 0.065f), new Vector3(0.07f, 0.5f, 0.07f), Quaternion.Euler(0f, 0f, -s * 45f));
            r.Box(trim, new Vector3(x - 0.05f, top + 0.84f, -deep + 0.1f), new Vector3(x + 0.05f, top + 0.92f, 0f));
            r.Begin(KitPart.Plank, boarded ? wall : trim);
            int n = Mathf.RoundToInt((deep - 0.13f) / (boarded ? 0.16f : 0.15f));
            for (int k = 0; k < n; k++)
            {
                float z = -deep + 0.13f + (deep - 0.13f) * (k + 0.5f) / n, w = boarded ? 0.075f : 0.025f;
                r.Box(boarded ? wall : trim, new Vector3(x - 0.02f, top, z - w), new Vector3(x + 0.02f, top + 0.85f, z + w));
            }
            r.Box(CityLooks.WornPlank, new Vector3(Mathf.Min(x - s * 0.04f, x - s * 0.3f), top + 0.4f, -deep + 0.16f), new Vector3(Mathf.Max(x - s * 0.04f, x - s * 0.3f), top + 0.45f, -0.12f));
        }
        r.Begin(KitPart.Decking, CityLooks.WornPlank);
        for (int k = 0; k < 6; k++) r.Box(CityLooks.WornPlank, new Vector3(door - half, top - 0.07f, -deep + deep * k / 6f), new Vector3(door + half, top - 0.015f, -deep + deep * (k + 1) / 6f - 0.01f));
        r.Box(CityLooks.Dulled, new Vector3(door - half + 0.05f, -down, -deep + 0.06f), new Vector3(door + half - 0.05f, top - 0.09f, -0.02f));
        r.Box(trim, new Vector3(door - half, head, -deep), new Vector3(door + half, head + 0.13f, -deep + 0.13f));
        TimberParts.Clad(r, new TimberFace(new Vector3(door - half, 0f, -deep + 0.01f), 0f, half * 2f), wall, TimberCladding.Standing, head + 0.1f, head + 0.12f, rise, Array.Empty<TimberHole>(), seed + 41);
        TimberParts.Roof(r, CityLooks.OldPlank, trim, door - half, -deep, door + half, 0f, head + 0.12f, rise, true, seed + 42, 0.2f, 0f, 0.2f);
    }

    static void Hood(KitRecipe r, float door, TimberHole entry, string trim, string roof)
    {
        float half = entry.wide * 0.5f + 0.42f, y = entry.Top + 0.32f, outBy = 0.95f, rise = 0.55f;
        r.Begin(KitPart.Beam, trim);
        foreach (float s in new[] { -1f, 1f })
        {
            r.Box(trim, new Vector3(door + s * (half - 0.08f) - 0.07f, y - 0.14f, -outBy), new Vector3(door + s * (half - 0.08f) + 0.07f, y, 0.02f));
            r.Add(SolidShape.Box, trim, new Vector3(door + s * (half - 0.08f), y - 0.42f, -0.36f), new Vector3(0.09f, 0.95f, 0.09f), Quaternion.Euler(-45f, 0f, 0f));
            float a = Mathf.Atan2(rise, half) * Mathf.Rad2Deg, len = Mathf.Sqrt(half * half + rise * rise) + 0.16f;
            r.Add(SolidShape.Box, roof == CityLooks.Turf ? CityLooks.OldPlank : roof, new Vector3(door + s * half * 0.5f, y + rise * 0.5f + 0.05f, -outBy * 0.5f - 0.03f), new Vector3(len, 0.07f, outBy + 0.12f), Quaternion.Euler(0f, 0f, -s * a));
            r.Add(SolidShape.Box, trim, new Vector3(door + s * half * 0.5f, y + rise * 0.5f + 0.03f, -outBy - 0.1f), new Vector3(len, 0.15f, 0.04f), Quaternion.Euler(0f, 0f, -s * a));
        }
        r.Add(SolidShape.Prism, trim, new Vector3(door, y + rise * 0.5f - 0.03f, -outBy + 0.03f), new Vector3(half * 2f - 0.1f, rise, 0.05f), Quaternion.identity);
    }
}

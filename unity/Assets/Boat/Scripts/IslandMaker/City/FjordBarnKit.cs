using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static FjordTownKit;

// The fjord town's barns (FjordTownKit): a farm's on a stone byre with an earth and stone ramp up to its drive doors in the gable, a street's low with a short ramp to its wide doors.
public static class FjordBarnKit
{
    const float Thick = TimberParts.Thick;

    public static void BarnOf(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        if (FjordTownSteads.Ramped(h)) FarmBarn(r, h, down);
        else LowBarn(r, h, down, ground);
    }

    static void Vents(List<TimberHole> into, float length, float y, int count, float wide = 0.16f, float high = 0.5f)
    {
        for (int i = 0; i < count; i++) into.Add(new TimberHole(length * (i + 0.5f) / count, y, wide, high));
    }

    internal static void Dark(KitRecipe r, TimberFace f, IEnumerable<TimberHole> holes)
    {
        r.Begin(KitPart.Panel, CityLooks.Opening);
        foreach (var h in holes) f.Box(r, CityLooks.Opening, h.x, h.Right, h.y, h.Top, 0.08f, 0.1f);
    }

    static void FarmBarn(KitRecipe r, SettlementBuilding h, float down)
    {
        float wide = h.wide, deep = h.deep, eaves = h.eaves, door = wide * 0.5f, up = FjordTownSteads.ByreHigh;
        int seed = h.seed;
        string wall = FjordTownSteads.BoardsOf(h), trim = FjordTownSteads.TrimOf(wall);
        var faces = TimberFace.Round(0f, 0f, wide, deep);
        var entry = new TimberHole(door, FloorTop, 1.5f, 1.97f);
        for (int k = 0; k < 4; k++)
        {
            var f = faces[k];
            var holes = new List<TimberHole>();
            if (k == 0)
            {
                holes.Add(entry);
                foreach (float x in new[] { 0.13f, 0.3f, 0.7f, 0.87f }) holes.Add(new TimberHole(wide * x, 1.05f, 0.75f, 0.55f));
            }
            else if (k != 3) foreach (float x in new[] { 0.25f, 0.75f }) holes.Add(new TimberHole(f.length * x, 1.05f, 0.7f, 0.5f));
            FjordTownSteads.StoneWall(r, f, k % 2 == 0 ? 0f : 0.02f, f.length, -down, up - 0.04f, seed + 20 * k, holes.ToArray());
            foreach (var p in holes.Where(p => p.y > 0.5f)) FjordTownSteads.DeepWindow(r, f, p, CityLooks.OldPlank);
        }
        r.Begin(KitPart.Beam, CityLooks.OldLog);
        foreach (var f in faces) f.Box(r, CityLooks.OldLog, -0.05f, f.length + 0.05f, up - 0.08f, up + 0.12f, -0.05f, 0.2f);
        var drive = new TimberHole(deep * 0.5f, up + 0.1f, 2.7f, 2.65f);
        for (int k = 0; k < 4; k++)
        {
            var f = faces[k];
            bool gabled = k % 2 == 1;
            var slits = new List<TimberHole>();
            if (!gabled) Vents(slits, f.length, eaves - 0.95f, 7);
            else foreach (float x in new[] { 0.32f, 0.5f, 0.68f }) slits.Add(new TimberHole(f.length * x, eaves + h.rise * (x == 0.5f ? 0.52f : 0.36f), 0.18f, 0.55f));
            var cut = new List<TimberHole>(slits);
            if (k == 0) cut.Add(new TimberHole(door, up + 0.35f, 1.3f, 1.35f));
            if (k == 3) cut.Add(drive);
            if (k == 0) cut.RemoveAll(p => p.wide < 1f && Mathf.Abs(p.Middle - door) < 0.9f);
            if (k == 3) cut.RemoveAll(p => p.wide < 1f && p.y < drive.Top + 0.2f && Mathf.Abs(p.Middle - deep * 0.5f) < 1.6f);
            TimberParts.Clad(r, f, wall, TimberCladding.Standing, up, eaves, gabled ? h.rise : 0f, cut, seed + 11 + k);
            Dark(r, f, cut.Where(p => p.wide < 1f));
            if (k == 0) TimberParts.Hatch(r, f, cut.First(p => p.wide > 1f), CityLooks.WornPlank, trim);
            if (k == 3) TimberParts.Hatch(r, f, drive, CityLooks.WornPlank, trim);
            if (gabled) TimberParts.Band(r, f, trim, eaves - 0.03f, 0.16f, 0.075f, 0.06f, k == 3 ? drive : null);
        }
        TimberParts.Corners(r, faces, trim, up, eaves);
        TimberParts.Roof(r, h.roof, trim == CityLooks.WhiteBoard ? trim : CityLooks.OldPlank, 0f, 0f, wide, deep, eaves, h.rise, false, seed);
        Ramp(r, faces[3], deep * 0.5f, FjordTownSteads.RampWide, up + 0.06f, FjordTownSteads.RampLong, down, seed);
        TimberParts.Cased(r, faces[0], entry, CityLooks.OldLog, false);
        FjordTownKit.Floored(r, FjordTownSteads.StoneThick, FjordTownSteads.StoneThick, wide - FjordTownSteads.StoneThick, deep - FjordTownSteads.StoneThick, FloorTop, CityLooks.EarthFloor);
        FjordTownKit.Ceiled(r, 0.3f, 0.3f, wide - 0.3f, deep - 0.3f, up + 0.06f);
        FjordTownSteads.Gated(r, 0f, 0f, wide, deep, door, entry.wide, entry.high, 0f, FloorTop, FjordTownSteads.StoneThick, CityLooks.WornPlank);
        r.Block(SolidShape.Box, CityLooks.Dulled, Vector3.zero, new Vector3(wide, up, deep));
        r.Block(SolidShape.Box, wall, new Vector3(0f, up, 0f), new Vector3(wide, eaves, deep));
        FjordTownKit.FarRoof(r, h.roof, new Vector3(-0.3f, eaves, -0.3f), new Vector3(wide + 0.3f, eaves + h.rise, deep + 0.3f), 90f);
    }

    static void Ramp(KitRecipe r, TimberFace f, float middle, float wide, float high, float length, float down, int seed, float foot = 0f)
    {
        r.Fine();
        int n = Mathf.RoundToInt(length / 0.62f);
        float half = wide * 0.5f, flat = 0.7f;
        float High(float outBy) => foot + (high - foot) * Mathf.Clamp01((length - outBy) / (length - flat));
        for (int i = 0; i < n; i++)
        {
            float a = length * i / n, b = length * (i + 1) / n, top = High((a + b) * 0.5f) - 0.1f;
            if (top < foot + 0.06f) continue;
            r.Begin(KitPart.Wall, CityLooks.Damp);
            f.Box(r, CityLooks.Damp, middle - half + 0.12f, middle + half - 0.12f, -down, top - 0.02f, -b, -a);
            foreach (float s in new[] { -1f, 1f })
            {
                int rows = Mathf.Max(1, Mathf.RoundToInt((top - foot) / 0.3f));
                for (int k = 0; k < rows; k++)
                {
                    float y0 = k == 0 ? Mathf.Min(foot, 0f) - down : foot + (top - foot) * k / rows, y1 = foot + (top - foot) * (k + 1) / rows, x = middle + s * (half - 0.13f + 0.05f * U(seed, i * 9 + k, 3411));
                    f.Box(r, U(seed, i * 9 + k + 4, 3411) < 0.5f ? CityLooks.Dulled : CityLooks.Rubble, x - 0.17f, x + 0.17f, y0, y1 - 0.01f, -b + 0.01f, -a - 0.01f, 0f, 2f * (U(seed, i * 9 + k + 2, 3411) - 0.5f));
                }
            }
        }
        float run = length - flat, rise = high - foot, midway = (high + foot) * 0.5f, tilt = Mathf.Atan2(rise, run) * Mathf.Rad2Deg, slope = Mathf.Sqrt(run * run + rise * rise);
        r.Begin(KitPart.Floor, CityLooks.EarthFloor);
        f.Box(r, CityLooks.EarthFloor, middle - half + 0.3f, middle + half - 0.3f, midway - 0.12f, midway + 0.02f, -flat - run * 0.5f - slope * 0.5f, -flat - run * 0.5f + slope * 0.5f, -tilt);
        foreach (float s in new[] { -1f, 1f }) f.Box(r, CityLooks.Turf, middle + s * (half - 0.2f) - 0.24f, middle + s * (half - 0.2f) + 0.24f, midway - 0.1f, midway + 0.06f, -flat - run * 0.5f - slope * 0.46f, -flat - run * 0.5f + slope * 0.5f, -tilt);
        r.Begin(KitPart.Decking, CityLooks.WornPlank);
        for (int k = 0; k < 5; k++) f.Box(r, CityLooks.WornPlank, middle - half + 0.05f, middle + half - 0.05f, high - 0.08f, high + 0.02f, -(k + 1) * 0.19f, -k * 0.19f - 0.012f);
        r.FineTo();
        for (int k = 0; k < 4; k++) f.PlainBox(r, k == 0 ? CityLooks.WornPlank : CityLooks.EarthFloor, middle - half, middle + half, foot < 0f ? foot - down : 0f, High(length * (k + 0.3f) / 4f), -length * (k + 1) / 4f, -length * k / 4f);
    }

    static void LowBarn(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        float wide = h.wide, deep = h.deep, eaves = h.eaves, door = wide * 0.5f, lift = 0.5f, top = lift + FloorTop, gate = 2.3f, high = 2.35f;
        int seed = h.seed;
        string wall = FjordTownSteads.BoardsOf(h), trim = FjordTownSteads.TrimOf(wall);
        r.floor = top;
        var faces = TimberFace.Round(0f, 0f, wide, deep);
        var entry = new TimberHole(door, top, gate, high);
        for (int k = 0; k < 4; k++)
        {
            var f = faces[k];
            bool gabled = k % 2 == 1;
            TimberParts.Stone(r, f, 0.02f, f.length - 0.02f, -down, lift, Thick + 0.1f, seed * 5 + k, 0.24f, 0.06f);
            var slits = new List<TimberHole>();
            if (gabled)
            {
                slits.Add(new TimberHole(f.length * 0.5f, eaves + h.rise * 0.42f, 0.2f, 0.6f));
                foreach (float x in new[] { 0.3f, 0.7f }) slits.Add(new TimberHole(f.length * x, eaves - 1f, 0.16f, 0.6f));
            }
            else if (k == 2) Vents(slits, f.length, eaves - 1f, 5);
            else foreach (float x in new[] { 0.09f, 0.2f, 0.8f, 0.91f }) slits.Add(new TimberHole(wide * x, eaves - 1f, 0.16f, 0.6f));
            TimberHole? hay = k == (FjordTownSteads.AtTheLeft(h) ? 3 : 1) ? new TimberHole(f.length * 0.5f, eaves - 0.75f, 1.1f, 1.25f) : null;
            if (hay is { } over) slits.RemoveAll(p => Mathf.Abs(p.Middle - over.Middle) < 0.8f && p.y < over.Top + 0.1f);
            var cut = new List<TimberHole>(slits);
            if (k == 0) cut.Add(entry);
            if (hay is { } hole) cut.Add(hole);
            TimberParts.Clad(r, f, wall, TimberCladding.Standing, lift, eaves, gabled ? h.rise : 0f, cut, seed + 11 + k);
            Dark(r, f, slits);
            if (hay is { } hatch) TimberParts.Hatch(r, f, hatch, CityLooks.WornPlank, trim);
            TimberParts.Band(r, f, trim, lift - 0.04f, 0.17f, 0.085f, 0.06f, k == 0 ? entry : null);
        }
        TimberParts.Corners(r, faces, trim, lift, eaves);
        TimberParts.Cased(r, faces[0], entry, trim, false);
        TimberParts.Roof(r, h.roof, trim == CityLooks.WhiteBoard ? trim : CityLooks.OldPlank, 0f, 0f, wide, deep, eaves, h.rise, false, seed);
        float foot = 0f, length = FjordTownSteads.LowRampLong;
        for (int k = 0; k < 4; k++)
        {
            foot = Mathf.Min(0f, ground(new Vector2(door, -length)));
            length = FjordTownSteads.LowRampLong + Mathf.Min(0.2f, -foot * 3f);
        }
        Ramp(r, faces[0], door, gate + 0.5f, top - 0.02f, length, down, seed, foot);
        FjordTownKit.Floored(r, Thick, Thick, wide - Thick, deep - Thick, top);
        r.Within = true;
        r.Begin(KitPart.Beam, CityLooks.OldLog);
        for (float x = 2f; x < wide - 1f; x += 2f) r.Box(CityLooks.OldLog, new Vector3(x - 0.09f, eaves - 0.2f, Thick), new Vector3(x + 0.09f, eaves, deep - Thick));
        r.Within = false;
        FjordTownSteads.Gated(r, 0f, 0f, wide, deep, door, gate, high, 0f, top, Thick, CityLooks.WornPlank);
        r.Block(SolidShape.Box, wall, Vector3.zero, new Vector3(wide, eaves, deep));
        FjordTownKit.FarRoof(r, h.roof, new Vector3(-0.3f, eaves, -0.3f), new Vector3(wide + 0.3f, eaves + h.rise, deep + 0.3f), 90f);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static FjordTownKit;

// The fjord town's homes and working buildings of bare wood and stone (#1028), beside FjordTownKit's painted ones and made as they are: the cottage of bare boards or logs (a porch, a lean-to outshot at one end, or plain), the barn (a farm's on a stone byre with an earth and stone ramp up to its drive doors in the gable, a street's low with a short ramp to its wide doors), the byre (low, logs or boards on a stone foot, its hay door in the gable), the stone hearth house (the smithy with its forge, anvil and wide doors, the wharf's fire houses), the mill (the grain mill with its wheel, the saw mill with its open bay) and the shed (firewood behind slats, an open bay of stacked wood, the tar house, the smokehouse).
public static class FjordTownSteads
{
    public const float StoneThick = 0.5f, RampLong = 6.2f, RampWide = 3.1f, ByreHigh = 2.15f, LowRampLong = 2.3f, WheelAcross = 2.5f, WheelAxle = 1.15f, WheelWide = 0.75f, WheelOff = 0.45f;
    const float Thick = TimberParts.Thick;

    public enum CottageForm { Plain, Porch, Outshot }

    public enum ShedForm { Slatted, OpenBay, Tar, Smoke }

    public static CottageForm FormOf(SettlementBuilding h) => h.wide < 4.4f ? CottageForm.Plain : h.deep > 5.3f && U(h.seed, 1, 3401) < 0.6f ? CottageForm.Porch : U(h.seed, 2, 3401) < 0.6f && h.wide > 5.8f && Mathf.Abs(h.doorOff) < 0.1f ? CottageForm.Outshot : CottageForm.Plain;

    public static bool Logged(SettlementBuilding h) => h.kit switch
    {
        FjordTownKit.Cottage => h.wall == CityLooks.WornPlank && (FormOf(h) == CottageForm.Plain || U(h.seed, 3, 3401) < 0.45f),
        FjordTownKit.Byre => U(h.seed, 3, 3405) < 0.6f,
        FjordTownKit.Mill => h.wide < 9f,
        FjordTownKit.Shed => ShedOf(h) == ShedForm.Smoke,
        _ => false,
    };

    public static ShedForm ShedOf(SettlementBuilding h) => h.household.use == "TarHouse" ? ShedForm.Tar : h.household.use == "Smokehouse" ? ShedForm.Smoke : U(h.seed, 1, 3403) < 0.5f ? ShedForm.Slatted : ShedForm.OpenBay;

    public static bool Ramped(SettlementBuilding h) => h.kit == FjordTownKit.Barn && h.eaves > 4f;

    public static bool Smithy(SettlementBuilding h) => h.kit == FjordTownKit.HearthHouse && h.wide > 5f;

    public static bool AtTheLeft(SettlementBuilding h) => U(h.seed, 5, 3401) < 0.5f;

    public static string BoardsOf(SettlementBuilding h) => h.kit switch
    {
        FjordTownKit.Barn => h.wall is CityLooks.WornPlank or CityLooks.Tarred ? h.wall : h.eaves > 4f || U(h.seed, 4, 3405) < 0.6f ? CityLooks.RedBoard : CityLooks.WornPlank,
        FjordTownKit.Shed => ShedOf(h) == ShedForm.Tar || h.wall == CityLooks.Tarred ? CityLooks.Tarred : h.wall == CityLooks.RedBoard && U(h.seed, 4, 3405) < 0.4f ? CityLooks.RedBoard : CityLooks.WornPlank,
        FjordTownKit.HearthHouse => U(h.seed, 4, 3405) < 0.5f ? CityLooks.Tarred : CityLooks.WornPlank,
        _ => h.wall == CityLooks.Rubble ? CityLooks.WornPlank : h.wall,
    };

    internal static string LogsOf(int seed) => U(seed, 7, 3413) < 0.75f ? CityLooks.GreyLog : CityLooks.OldLog;

    internal static string TrimOf(string wall) => wall == CityLooks.RedBoard ? CityLooks.WhiteBoard : CityLooks.OldPlank;

    internal static void StoneWall(KitRecipe r, TimberFace f, float x0, float x1, float y0, float y1, int seed, params TimberHole[] holes)
    {
        var at = new List<float> { x0, x1 };
        foreach (var h in holes)
        {
            at.Add(Mathf.Clamp(h.x, x0, x1));
            at.Add(Mathf.Clamp(h.Right, x0, x1));
        }
        at.Sort();
        for (int i = 1; i < at.Count; i++)
        {
            float a = at[i - 1], b = at[i], y = y0;
            if (b - a < 0.03f) continue;
            foreach (var h in holes.Where(h => h.x < b - 0.01f && h.Right > a + 0.01f).OrderBy(h => h.y))
            {
                TimberParts.Stone(r, f, a, b, y, h.y, StoneThick, seed + i * 7, 0.26f, 0.05f);
                y = h.Top;
            }
            TimberParts.Stone(r, f, a, b, y, y1, StoneThick, seed + i * 7 + 3, 0.26f, 0.05f);
        }
        r.Begin(KitPart.Beam, CityLooks.OldLog);
        foreach (var h in holes)
            if (h.Top < y1 - 0.1f) f.Box(r, CityLooks.OldLog, h.x - 0.2f, h.Right + 0.2f, h.Top, h.Top + 0.17f, -0.03f, StoneThick - 0.05f);
    }

    internal static void DeepWindow(KitRecipe r, TimberFace f, TimberHole h, string frame)
    {
        r.Fine();
        r.Begin(KitPart.Screen, frame);
        f.Box(r, CityLooks.Opening, h.x, h.Right, h.y, h.Top, 0.2f, 0.23f);
        Vector3 a = f.At(h.x, h.y, 0.2f - KitParts.WindowProud), b = f.At(h.Right, h.Top, 0.23f);
        r.Window(Vector3.Min(a, b), Vector3.Max(a, b));
        f.Box(r, frame, h.Middle - 0.025f, h.Middle + 0.025f, h.y, h.Top, 0.15f, 0.2f);
        f.Box(r, frame, h.x, h.Right, h.y + h.high * 0.5f - 0.02f, h.y + h.high * 0.5f + 0.02f, 0.155f, 0.2f);
        foreach (var (x0, x1) in new[] { (h.x, h.x + 0.07f), (h.Right - 0.07f, h.Right) }) f.Box(r, frame, x0, x1, h.y, h.Top, 0.1f, 0.2f);
        foreach (var (y0, y1) in new[] { (h.y, h.y + 0.07f), (h.Top - 0.07f, h.Top) }) f.Box(r, frame, h.x, h.Right, y0, y1, 0.1f, 0.2f);
        r.FineTo();
        f.PlainBox(r, CityLooks.Opening, h.x, h.Right, h.y, h.Top, -0.05f, 0.05f);
    }

    internal static void Gated(KitRecipe r, float x0, float z0, float x1, float z1, float door, float gate, float high, float face, float top, float t, string leaf, float backOff = 0f)
    {
        float b = KitRecipe.Body + 0.09f, swung = z0 + t + gate * 0.5f + 0.15f, clear = gate * 0.5f - KitRecipe.Body - 0.12f;
        r.Door(door, gate, high, face, top);
        r.Threshold(new Vector3(door - gate * 0.5f + 0.06f, top, face), new Vector3(door + gate * 0.5f - 0.06f, top + high - 0.12f, z0 + t + 0.15f), face);
        r.Room(new Vector3(door - clear, top, z0 + t + 0.1f), new Vector3(door + clear, top + high, swung + b + 0.02f));
        r.Room(new Vector3(x0 + t + b, top, swung + b), new Vector3(x1 - t - b, top + high, z1 - t - b - backOff));
        TimberParts.Hang(r, leaf, door, z0 + t + 0.01f + TimberParts.LeafThick, gate, high, top, face, 1, true);
    }

    internal static void LogHouse(KitRecipe r, float x0, float z0, float x1, float z1, float foot, float eaves, float rise, bool gable, string logs, string boards, IReadOnlyList<TimberHole> front, int seed)
    {
        TimberParts.Logs(r, x0, z0, x1, z1, foot, eaves, logs, front, seed);
        var f = TimberFace.Round(x0, z0, x1, z1);
        for (int k = 0; k < 4; k++)
            if (gable == (k % 2 == 0))
            {
                var vent = new TimberHole(f[k].length * 0.5f, eaves + rise * 0.3f, 0.34f, 0.4f);
                TimberParts.Clad(r, f[k], boards, TimberCladding.Standing, eaves - 0.02f, eaves, rise, new[] { vent }, seed + 8 + k);
                TimberParts.Window(r, f[k], vent, CityLooks.OldPlank, 1, 1);
            }
    }

    internal static void LogWindow(KitRecipe r, TimberFace f, TimberHole h, string frame)
    {
        var proud = f.Proud(0.13f);
        r.Begin(KitPart.Screen, frame);
        f.Box(r, CityLooks.OldPlank, h.x - 0.05f, h.Right + 0.05f, h.y - 0.05f, h.Top + 0.05f, -0.09f, 0.05f);
        TimberParts.Window(r, proud, h, frame, 2, 2);
    }

    public static void CottageOf(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        var form = FormOf(h);
        int seed = h.seed;
        bool gable = h.deep > h.wide, logged = Logged(h), left = AtTheLeft(h);
        float wide = h.wide, deep = h.deep, door = wide * 0.5f + h.doorOff, lift = 0.18f, top = lift + FloorTop, eaves = h.eaves + lift, porch = form == CottageForm.Porch ? 1.15f : 0f, shot = form == CottageForm.Outshot ? 1.45f : 0f;
        float x0 = left ? shot : 0f, x1 = wide - (left ? 0f : shot), z0 = porch;
        string wall = h.wall, trim = CityLooks.OldPlank, frame = CityLooks.OldLimewash;
        float rise = gable ? h.rise * (x1 - x0) / wide : h.rise * (deep - z0) / deep, high = Mathf.Min(DoorHigh, eaves - top - 0.14f);
        r.floor = top;
        var body = TimberFace.Round(x0, z0, x1, deep);
        for (int i = 0; i < 4; i++) TimberParts.Stone(r, body[i], 0.02f, body[i].length - 0.02f, -down, lift, Thick, seed * 5 + i, 0.2f, 0.05f);
        var entry = new TimberHole(door - x0, top, 0.95f, high);
        for (int k = 0; k < 4; k++)
        {
            var f = body[k];
            bool gabled = gable == (k % 2 == 0);
            var panes = new List<TimberHole>();
            if (k == 0)
            {
                foreach (float s in new[] { -1f, 1f })
                {
                    float room = s < 0f ? entry.x : f.length - entry.Right;
                    if (room < 1.15f) continue;
                    float x = s < 0f ? entry.x - room * 0.5f : entry.Right + room * 0.5f;
                    panes.Add(new TimberHole(x, lift + 0.95f, room > 2.4f ? 0.95f : 0.7f, 0.78f));
                }
            }
            else if (f.length > 3f && !(shot > 0f && k == (left ? 3 : 1))) panes.Add(new TimberHole(f.length * (0.36f + 0.28f * U(seed, k, 3407)), lift + 1f, 0.62f, 0.7f));
            if (!logged)
            {
                if (gabled && rise > 1.2f) panes.Add(new TimberHole(f.length * 0.5f, eaves + 0.22f, 0.42f, 0.42f));
                TimberParts.Clad(r, f, wall, TimberCladding.Standing, lift, eaves, gabled ? rise : 0f, k == 0 ? panes.Append(entry).ToList() : panes, seed + 11 + k);
                foreach (var p in panes) TimberParts.Window(r, f, p, frame, 2, 2);
                TimberParts.Band(r, f, trim, lift - 0.05f, 0.16f, 0.085f, 0.06f, k == 0 ? entry : null);
            }
            else foreach (var p in panes) LogWindow(r, f, p, frame);
        }
        if (logged)
        {
            LogHouse(r, x0, z0, x1, deep, lift, eaves, rise, gable, LogsOf(seed), CityLooks.WornPlank, new[] { entry }, seed);
            r.Begin(KitPart.Post, CityLooks.WornPlank);
            body[0].Box(r, CityLooks.WornPlank, entry.x - 0.16f, entry.x, top - 0.02f, entry.Top + 0.02f, -0.17f, 0.12f);
            body[0].Box(r, CityLooks.WornPlank, entry.Right, entry.Right + 0.16f, top - 0.02f, entry.Top + 0.02f, -0.17f, 0.12f);
            body[0].Box(r, CityLooks.WornPlank, entry.x - 0.2f, entry.Right + 0.2f, entry.Top + 0.02f, entry.Top + 0.14f, -0.18f, 0.12f);
        }
        else
        {
            TimberParts.Corners(r, body, trim, lift, eaves);
            TimberParts.Cased(r, body[0], entry, trim, false);
        }
        TimberParts.Roof(r, h.roof, CityLooks.OldPlank, x0, z0, x1, deep, eaves, rise, gable, seed);
        if (shot > 0f) Outshot(r, left ? 0f : x1, left ? x0 : wide, deep, eaves, down, left, wall, seed);
        float face = 0f;
        if (porch > 0f) Porch(r, door, z0, top, down, wall, seed);
        else
        {
            face = logged ? z0 - 0.17f : z0;
            r.Begin(KitPart.Plank, trim);
            var f = new TimberFace(new Vector3(0f, 0f, z0), 0f, wide);
            if (!gable && eaves - entry.Top < 0.5f) { }
            else f.Box(r, CityLooks.OldPlank, door - 0.85f, door + 0.85f, entry.Top + 0.26f, entry.Top + 0.31f, -0.6f, 0f, -14f);
        }
        if (h.chimney)
        {
            float along = gable ? deep - z0 : x1 - x0, at = along * (left ? 0.62f : 0.38f);
            TimberParts.Chimney(r, gable ? (x0 + x1) * 0.5f : x0 + at, gable ? z0 + at : (z0 + deep) * 0.5f, eaves + rise * 0.6f, eaves + rise + 0.7f, seed, 0.7f, 0.6f);
        }
        FjordTownKit.Steps(r, door, 0.95f, face - 0.05f, top, 0.05f, ground);
        if (logged)
        {
            r.Begin(KitPart.Plank, CityLooks.WornPlank);
            r.Box(CityLooks.WornPlank, new Vector3(door - 0.47f, top - 0.08f, z0 - 0.18f), new Vector3(door + 0.47f, top, z0 + Thick + 0.02f));
        }
        FjordTownKit.Floored(r, x0 + Thick, z0 + Thick, x1 - Thick, deep - Thick, top);
        FjordTownKit.Ceiled(r, x0 + Thick, z0 + Thick, x1 - Thick, deep - Thick, eaves - 0.06f, false);
        FjordTownKit.Entered(r, x0, z0, x1, deep, door, 0.95f, high, z0, top, logged ? 0.1f : 0f);
        if (porch > 0f || logged)
        {
            r.thresholds.Clear();
            r.Threshold(new Vector3(door - 0.4f, top, face), new Vector3(door + 0.4f, top + high - 0.08f, r.rooms[0].lo.z), face);
        }
        TimberParts.Hang(r, wall == CityLooks.Tarred ? CityLooks.WornPlank : CityLooks.OldPlank, door, z0 + Thick + (logged ? 0.1f : 0f) + 0.01f + TimberParts.LeafThick, 0.95f, high, top, z0, 1, false);
        r.Block(SolidShape.Box, wall, new Vector3(x0, 0f, z0), new Vector3(x1, eaves, deep));
        FjordTownKit.FarRoof(r, h.roof, new Vector3(x0 - 0.3f, eaves, z0 - 0.3f), new Vector3(x1 + 0.3f, eaves + rise, deep + 0.3f), gable ? 0f : 90f);
    }

    static void Porch(KitRecipe r, float door, float deep, float top, float down, string wall, int seed)
    {
        float half = 0.95f, post = top + 1.98f, rise = 0.6f;
        var faces = TimberFace.Round(door - half, 0f, door + half, deep);
        foreach (int k in new[] { 1, 3 })
        {
            TimberParts.Stone(r, faces[k], 0f, deep, -down, top - 0.06f, 0.2f, seed + 60 + k, 0.2f, 0.03f);
            TimberParts.Clad(r, faces[k], wall, TimberCladding.Standing, top - 0.05f, U(seed, 9, 3409) < 0.5f ? post : top + 0.95f, 0f, Array.Empty<TimberHole>(), seed + 62 + k);
        }
        r.Begin(KitPart.Post, CityLooks.OldLog);
        foreach (float s in new[] { -1f, 1f }) r.Box(CityLooks.OldLog, new Vector3(door + s * (half - 0.07f) - 0.07f, -down, 0f), new Vector3(door + s * (half - 0.07f) + 0.07f, post, 0.14f));
        foreach (float s in new[] { -1f, 1f }) r.Box(CityLooks.OldLog, new Vector3(door + s * (half - 0.07f) - 0.08f, post, -0.05f), new Vector3(door + s * (half - 0.07f) + 0.08f, post + 0.14f, deep));
        r.Box(CityLooks.OldLog, new Vector3(door - half, post, 0f), new Vector3(door + half, post + 0.14f, 0.13f));
        TimberParts.Roof(r, CityLooks.OldPlank, null, door - half, 0f, door + half, deep, post + 0.12f, rise, true, seed + 5, 0.22f, 0f, 0.18f);
        r.Begin(KitPart.Decking, CityLooks.OldPlank);
        for (int k = 0; k < 5; k++) r.Box(CityLooks.OldPlank, new Vector3(door - half + 0.1f, top - 0.06f, deep * k / 5f), new Vector3(door + half - 0.1f, top, deep * (k + 1) / 5f - 0.012f));
    }

    static void Outshot(KitRecipe r, float x0, float x1, float deep, float eaves, float down, bool left, string wall, int seed)
    {
        float inner = eaves - 0.12f, outer = 1.55f, z0 = 0.35f, z1 = deep - 0.2f, run = x1 - x0;
        var faces = TimberFace.Round(x0, z0, x1, z1);
        int outside = left ? 3 : 1;
        TimberParts.Stone(r, faces[outside], 0f, z1 - z0, -down, 0.12f, Thick, seed + 71, 0.2f, 0.04f);
        TimberParts.Clad(r, faces[outside], wall, TimberCladding.Standing, 0.1f, outer, 0f, Array.Empty<TimberHole>(), seed + 72);
        r.Begin(KitPart.Plank, wall);
        foreach (int k in new[] { 0, 2 })
        {
            var f = faces[k];
            int n = Mathf.RoundToInt(run / 0.2f);
            for (int i = 0; i < n; i++)
            {
                float a = run * i / n, b = run * (i + 1) / n, share = (a + b) * 0.5f / run;
                bool toHouse = (k == 0) != left;
                float high = Mathf.Lerp(outer, inner, toHouse ? 1f - share : share);
                f.Box(r, wall, a + 0.003f, b - 0.003f, -down, high, i % 2 == 0 ? -0.03f : 0f, Thick - 0.03f);
            }
        }
        float slope = Mathf.Atan2(inner - outer, run) * Mathf.Rad2Deg, length = Mathf.Sqrt(run * run + (inner - outer) * (inner - outer)) + 0.32f, s = left ? 1f : -1f;
        var mid = new Vector3((x0 + x1) * 0.5f - s * 0.12f, (inner + outer) * 0.5f + 0.04f, (z0 + z1) * 0.5f);
        r.Begin(KitPart.ShingleRoof, CityLooks.OldPlank);
        int boards = Mathf.RoundToInt((z1 - z0 + 0.5f) / 0.24f);
        for (int i = 0; i < boards; i++)
        {
            float z = z0 - 0.25f + (z1 - z0 + 0.5f) * (i + 0.5f) / boards;
            r.Add(SolidShape.Box, CityLooks.OldPlank, new Vector3(mid.x, mid.y + (i % 2) * 0.03f, z), new Vector3(length, 0.05f, 0.235f), Quaternion.Euler(0f, 0f, s * slope));
        }
    }

    public static void ByreOf(KitRecipe r, SettlementBuilding h, float down)
    {
        float wide = h.wide, deep = h.deep, eaves = h.eaves + 0.05f, door = wide * 0.5f, lift = Logged(h) ? 0.32f : 0.7f, foot = lift, gate = 1.15f;
        int seed = h.seed;
        bool logged = Logged(h);
        string wall = CityLooks.WornPlank;
        var faces = TimberFace.Round(0f, 0f, wide, deep);
        float high = Mathf.Min(1.98f, eaves - FloorTop - 0.12f);
        var entry = new TimberHole(door, FloorTop, gate, high);
        ByreWalls(r, h, down, eaves, lift, foot, logged, wall, faces, entry);
        if (logged) TimberParts.Logs(r, 0f, 0f, wide, deep, foot, eaves, LogsOf(seed), new[] { entry }, seed);
        else TimberParts.Corners(r, faces, CityLooks.OldPlank, foot, eaves);
        float face = logged ? -0.17f : 0f;
        r.Begin(KitPart.Post, CityLooks.OldLog);
        faces[0].Box(r, CityLooks.OldLog, entry.x - 0.16f, entry.x, -down, entry.Top + 0.02f, face - 0.03f, 0.13f);
        faces[0].Box(r, CityLooks.OldLog, entry.Right, entry.Right + 0.16f, -down, entry.Top + 0.02f, face - 0.03f, 0.13f);
        faces[0].Box(r, CityLooks.OldLog, entry.x - 0.25f, entry.Right + 0.25f, entry.Top + 0.02f, entry.Top + 0.16f, face - 0.04f, 0.13f);
        TimberParts.Roof(r, h.roof, CityLooks.OldPlank, 0f, 0f, wide, deep, eaves, h.rise, false, seed);
        r.Begin(KitPart.Footing, CityLooks.Slate);
        r.Box(CityLooks.Slate, new Vector3(door - 0.75f, -down, face - 0.8f), new Vector3(door + 0.75f, FloorTop, face - 0.02f));
        FjordTownKit.Floored(r, Thick, Thick, wide - Thick, deep - Thick, FloorTop, CityLooks.EarthFloor);
        r.Within = true;
        r.Begin(KitPart.Panel, CityLooks.OldPlank);
        foreach (float x in new[] { 1.1f, 2.4f, wide - 2.4f, wide - 1.1f }) r.Box(CityLooks.OldPlank, new Vector3(x - 0.03f, FloorTop, deep - 1.6f), new Vector3(x + 0.03f, 1.15f, deep - Thick));
        r.Box(CityLooks.OldPlank, new Vector3(Thick, 0.1f, deep - 0.55f), new Vector3(wide - Thick, 0.5f, deep - 0.5f));
        r.Within = false;
        float b = KitRecipe.Body + FjordTownKit.InFromWall, into = logged ? 0.1f : 0f, near = Thick + into + TimberParts.LeafThick + 0.05f + b;
        r.Door(door, gate, high, 0f, FloorTop);
        r.Threshold(new Vector3(door - gate * 0.5f + 0.06f, FloorTop, face), new Vector3(door + gate * 0.5f - 0.06f, FloorTop + high - 0.08f, near), face);
        r.Room(new Vector3(Thick + into + b, FloorTop, near), new Vector3(wide - Thick - into - b, FloorTop + high, deep - 1.6f - b));
        TimberParts.Hang(r, CityLooks.OldPlank, door, Thick + into + 0.01f + TimberParts.LeafThick, gate, high, FloorTop, 0f, 1, false);
        r.Block(SolidShape.Box, wall, Vector3.zero, new Vector3(wide, eaves, deep));
        FjordTownKit.FarRoof(r, h.roof, new Vector3(-0.3f, eaves, -0.3f), new Vector3(wide + 0.3f, eaves + h.rise, deep + 0.3f), 90f);
    }

    static void ByreWalls(KitRecipe r, SettlementBuilding h, float down, float eaves, float lift, float foot, bool logged, string wall, TimberFace[] faces, TimberHole entry)
    {
        float wide = h.wide;
        int seed = h.seed;
        for (int k = 0; k < 4; k++)
        {
            var f = faces[k];
            if (k == 0)
            {
                TimberParts.Stone(r, f, 0.02f, entry.x, -down, lift, logged ? Thick + 0.08f : Thick - 0.02f, seed * 5, 0.24f, 0.05f);
                TimberParts.Stone(r, f, entry.Right, f.length - 0.02f, -down, lift, logged ? Thick + 0.08f : Thick - 0.02f, seed * 5 + 7, 0.24f, 0.05f);
                TimberParts.Stone(r, f, entry.x, entry.Right, -down, 0f, Thick, seed * 5 + 9, 0.24f, 0.02f);
            }
            else TimberParts.Stone(r, f, 0.02f, f.length - 0.02f, -down, lift, logged ? Thick + 0.08f : Thick - 0.02f, seed * 5 + k, 0.24f, 0.05f);
            var panes = new List<TimberHole>();
            if (k == 0) foreach (float x in new[] { 0.17f, 0.33f, 0.67f, 0.83f }) panes.Add(new TimberHole(wide * x, 1.2f, 0.5f, 0.42f));
            if (k == 2) foreach (float x in new[] { 0.25f, 0.75f }) panes.Add(new TimberHole(wide * x, 0.85f, 0.7f, 0.65f));
            bool gabled = k % 2 == 1;
            var hay = new TimberHole(f.length * 0.5f, eaves + 0.05f, 0.95f, 0.95f);
            bool hayed = k == (AtTheLeft(h) ? 3 : 1);
            if (!logged)
            {
                var cut = new List<TimberHole>(panes);
                if (k == 0) cut.Add(entry);
                if (hayed) cut.Add(hay);
                TimberParts.Clad(r, f, wall, TimberCladding.Standing, foot, eaves, gabled ? h.rise : 0f, cut, seed + 11 + k);
            }
            else if (gabled) TimberParts.Clad(r, f, wall, TimberCladding.Standing, eaves - 0.02f, eaves, h.rise, hayed ? new[] { hay } : new[] { new TimberHole(f.length * 0.5f, eaves + 0.4f, 0.3f, 0.35f) }, seed + 11 + k);
            var over = logged ? f.Proud(0.13f) : f;
            if (k == 0) foreach (var p in panes) TimberParts.Window(r, over, p, CityLooks.OldPlank, 2, 1);
            if (k == 2) foreach (var p in panes) TimberParts.Hatch(r, over, p, CityLooks.OldPlank, CityLooks.OldPlank, 1);
            if (hayed) TimberParts.Hatch(r, f, hay, CityLooks.OldPlank, CityLooks.OldPlank, 1);
        }
    }

    public static void HearthHouseOf(KitRecipe r, SettlementBuilding h, float down)
    {
        bool forge = Smithy(h);
        float wide = h.wide, deep = h.deep, eaves = h.eaves, door = wide * 0.5f, gate = forge ? 2.1f : 1.05f, high = Mathf.Min(DoorHigh, eaves - 0.2f);
        int seed = h.seed;
        string boards = BoardsOf(h), frame = CityLooks.OldPlank;
        bool gable = deep > wide + 0.01f, left = AtTheLeft(h);
        var faces = TimberFace.Round(0f, 0f, wide, deep);
        var entry = new TimberHole(door, FloorTop, gate, high);
        HearthHouseWalls(r, h, down, forge, boards, frame, gable, left, faces, entry);
        r.Begin(KitPart.Beam, CityLooks.OldLog);
        faces[0].Box(r, CityLooks.OldLog, entry.x - 0.12f, entry.x, FloorTop, entry.Top, -0.02f, StoneThick * 0.6f);
        faces[0].Box(r, CityLooks.OldLog, entry.Right, entry.Right + 0.12f, FloorTop, entry.Top, -0.02f, StoneThick * 0.6f);
        TimberParts.Roof(r, h.roof, CityLooks.OldPlank, 0f, 0f, wide, deep, eaves, h.rise, gable, seed);
        float hx = forge ? (left ? 1.5f : wide - 1.5f) : door, hz = deep - StoneThick - 0.5f;
        TimberParts.Chimney(r, hx, forge ? hz : deep * 0.5f, eaves + 0.2f, eaves + h.rise + 0.95f, seed, forge ? 1.25f : 1.35f, forge ? 1f : 1.05f);
        FjordTownKit.Floored(r, StoneThick, StoneThick, wide - StoneThick, deep - StoneThick, FloorTop, CityLooks.EarthFloor);
        Hearth(r, hx, hz, forge ? 1.7f : 1.5f, seed);
        if (forge)
        {
            float ax = hx + (left ? 1.5f : -1.5f), az = deep - StoneThick - 0.55f;
            Anvil(r, ax, az);
        }
        if (gate > 1.5f) Gated(r, 0f, 0f, wide, deep, door, gate, high, 0f, FloorTop, StoneThick, CityLooks.WornPlank, 1.1f);
        else
        {
            float b = KitRecipe.Body + 0.09f, near = StoneThick + TimberParts.LeafThick + 0.05f + b;
            r.Door(door, gate, high, 0f, FloorTop);
            r.Threshold(new Vector3(door - gate * 0.5f + 0.06f, FloorTop, 0f), new Vector3(door + gate * 0.5f - 0.06f, FloorTop + high - 0.12f, near), 0f);
            r.Room(new Vector3(StoneThick + b, FloorTop, near), new Vector3(wide - StoneThick - b, FloorTop + high, deep - StoneThick - 1.05f - b));
            TimberParts.Hang(r, CityLooks.WornPlank, door, StoneThick + 0.01f + TimberParts.LeafThick, gate, high, FloorTop, 0f, 1, false);
        }
        r.Begin(KitPart.Footing, CityLooks.Slate);
        r.Box(CityLooks.Slate, new Vector3(door - gate * 0.5f - 0.2f, -down, -0.7f), new Vector3(door + gate * 0.5f + 0.2f, FloorTop, 0.05f));
        r.Block(SolidShape.Box, CityLooks.Dulled, Vector3.zero, new Vector3(wide, eaves, deep));
        FjordTownKit.FarRoof(r, h.roof, new Vector3(-0.3f, eaves, -0.3f), new Vector3(wide + 0.3f, eaves + h.rise, deep + 0.3f), gable ? 0f : 90f);
    }

    static void HearthHouseWalls(KitRecipe r, SettlementBuilding h, float down, bool forge, string boards, string frame, bool gable, bool left, TimberFace[] faces, TimberHole entry)
    {
        float wide = h.wide, eaves = h.eaves;
        int seed = h.seed;
        for (int k = 0; k < 4; k++)
        {
            var f = faces[k];
            var holes = new List<TimberHole>();
            if (k == 0)
            {
                holes.Add(entry);
                if (forge) foreach (float x in new[] { 1.25f, wide - 1.25f }) holes.Add(new TimberHole(x, 0.95f, 0.9f, 0.8f));
                else holes.Add(new TimberHole(left ? 0.85f : wide - 0.85f, 1.05f, 0.45f, 0.6f));
            }
            else if (k != 2) holes.Add(new TimberHole(f.length * 0.5f, 1f, forge ? 0.8f : 0.5f, 0.65f));
            StoneWall(r, f, 0f, f.length, -down, eaves, seed + 20 * k, holes.ToArray());
            foreach (var p in holes.Where(p => p.y > 0.5f)) DeepWindow(r, f, p, frame);
            if (gable == (k % 2 == 0))
            {
                var vent = new TimberHole(f.length * 0.5f, eaves + h.rise * 0.32f, 0.5f, 0.42f);
                TimberParts.Clad(r, f, boards, TimberCladding.Standing, eaves - 0.02f, eaves, h.rise, new[] { vent }, seed + 11 + k);
                FjordBarnKit.Dark(r, f, new[] { vent });
                r.Begin(KitPart.Screen, frame);
                for (int j = 0; j < 3; j++) f.Box(r, frame, vent.x, vent.Right, vent.y + j * 0.14f, vent.y + j * 0.14f + 0.11f, 0f, 0.03f, 35f);
            }
        }
    }

    static void Anvil(KitRecipe r, float ax, float az)
    {
        r.Within = true;
        r.Begin(KitPart.Tub, CityLooks.Log);
        r.Add(SolidShape.Smooth, CityLooks.Log, new Vector3(ax, FloorTop + 0.28f, az), new Vector3(0.46f, 0.56f, 0.46f), Quaternion.identity);
        r.Box(CityLooks.Soot, new Vector3(ax - 0.12f, FloorTop + 0.56f, az - 0.1f), new Vector3(ax + 0.12f, FloorTop + 0.68f, az + 0.1f));
        r.Box(CityLooks.Soot, new Vector3(ax - 0.34f, FloorTop + 0.68f, az - 0.08f), new Vector3(ax + 0.24f, FloorTop + 0.82f, az + 0.08f));
        r.Within = false;
    }

    static void Hearth(KitRecipe r, float x, float z, float wide, int seed)
    {
        r.Within = true;
        var f = new TimberFace(new Vector3(x - wide * 0.5f, 0f, z - 0.5f), 0f, wide);
        TimberParts.Stone(r, f, 0f, wide, 0f, 0.72f, 1f, seed + 90, 0.24f, 0.03f);
        r.Begin(KitPart.Panel, CityLooks.Soot);
        r.Box(CityLooks.Soot, new Vector3(x - 0.42f, 0.72f, z - 0.3f), new Vector3(x + 0.42f, 0.76f, z + 0.35f));
        r.Add(SolidShape.Dome, CityLooks.Ember, new Vector3(x, 0.8f, z), new Vector3(0.45f, 0.12f, 0.4f), Quaternion.identity);
        r.Begin(KitPart.Wall, CityLooks.OldLimewash);
        r.Add(SolidShape.Prism, CityLooks.OldLimewash, new Vector3(x, 2.55f, z), new Vector3(wide, 0.9f, 1f), Quaternion.identity);
        r.Within = false;
    }

    public static void ShedOf(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        var form = ShedOf(h);
        float wide = h.wide, deep = h.deep, eaves = h.eaves, door = wide * 0.5f, gate = 0.95f, high = Mathf.Min(1.98f, eaves - 0.16f);
        int seed = h.seed;
        bool gable = deep > wide, left = AtTheLeft(h), logged = form == ShedForm.Smoke;
        string wall = BoardsOf(h), trim = wall == CityLooks.RedBoard ? CityLooks.WhiteBoard : CityLooks.OldPlank;
        float bay = form == ShedForm.OpenBay ? 1.45f : 0f, x0 = left ? bay : 0f, x1 = wide - (left ? 0f : bay);
        var body = TimberFace.Round(x0, 0f, x1, deep);
        for (int i = 0; i < 4; i++) TimberParts.Stone(r, body[i], 0.02f, body[i].length - 0.02f, -down, 0.02f, Thick + 0.05f, seed * 5 + i, 0.24f, 0.06f);
        var entry = new TimberHole(door - x0, FloorTop, gate, high);
        float face = logged ? -0.17f : 0f;
        if (logged) LogHouse(r, 0f, 0f, wide, deep, 0.02f, eaves, h.rise, gable, CityLooks.OldLog, CityLooks.WornPlank, new[] { entry }, seed);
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
        if (form == ShedForm.Slatted)
        {
            FishRacks(r, h);
        }
        TimberParts.Roof(r, h.roof, CityLooks.OldPlank, 0f, 0f, wide, deep, eaves, h.rise, gable, seed);
        if (form == ShedForm.Smoke)
        {
            SmokeVent(r, h);
        }
        if (form == ShedForm.Tar) TimberParts.Chimney(r, wide * 0.5f, deep * 0.72f, eaves + h.rise * 0.3f, eaves + h.rise + 0.75f, seed, 0.75f, 0.75f);
        r.Begin(KitPart.Footing, CityLooks.Slate);
        r.Box(CityLooks.Slate, new Vector3(door - 0.6f, -down, face - 0.5f), new Vector3(door + 0.6f, FloorTop, logged ? Thick + 0.02f : face - 0.01f));
        if (FloorTop - ground(new Vector2(door, face - 0.65f)) > 0.24f) FjordTownKit.Steps(r, door, 0.8f, face - 0.48f, FloorTop - 0.14f, 0.1f, ground);
        FjordTownKit.Floored(r, x0 + Thick, Thick, x1 - Thick, deep - Thick, FloorTop, form == ShedForm.Smoke ? CityLooks.Smoked : CityLooks.EarthFloor);
        float into = logged ? 0.1f : 0f, inside = form == ShedForm.Slatted ? 0.62f : 0f;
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

    static void ShedWall(KitRecipe r, SettlementBuilding h, ShedForm form, bool gable, bool left, string wall, TimberFace[] body, TimberHole entry, int k)
    {
        float eaves = h.eaves;
        int seed = h.seed;
        var f = body[k];
        bool gabled = gable == (k % 2 == 0);
        var holes = new List<TimberHole>();
        if (form == ShedForm.Tar && k != 0 && !gabled) holes.Add(new TimberHole(f.length * 0.5f, 1.1f, 0.6f, 0.5f));
        if (form == ShedForm.OpenBay && gabled && k != (left ? 3 : 1)) holes.Add(new TimberHole(f.length * 0.5f, 1.15f, 0.5f, 0.45f));
        if (form == ShedForm.Slatted)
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

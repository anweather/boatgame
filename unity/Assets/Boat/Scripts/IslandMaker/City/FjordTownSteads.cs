using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The fjord town's homes and working buildings of bare wood and stone (#1028), beside FjordTownKit's painted ones and made as they are: the cottage of bare boards or logs (a porch, a lean-to outshot at one end, or plain), the barn (a farm's on a stone byre with an earth and stone ramp up to its drive doors in the gable, a street's low with a short ramp to its wide doors), the byre (low, logs or boards on a stone foot, its hay door in the gable), the stone hearth house (the smithy with its forge, anvil and wide doors, the wharf's fire houses), the mill (the grain mill with its wheel, the saw mill with its open bay) and the shed (firewood behind slats, an open bay of stacked wood, the tar house, the smokehouse).
public static class FjordTownSteads
{
    public const float StoneThick = 0.5f, RampLong = 6.2f, RampWide = 3.1f, ByreHigh = 2.15f, LowRampLong = 2.3f, WheelAcross = 2.5f, WheelAxle = 1.15f, WheelWide = 0.75f, WheelOff = 0.45f;
    const float FloorTop = FjordTownKit.FloorTop, DoorHigh = FjordTownKit.DoorHigh, Thick = TimberParts.Thick;

    static float U(int seed, int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(seed, k, salt);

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

    static string LogsOf(int seed) => U(seed, 7, 3413) < 0.75f ? CityLooks.GreyLog : CityLooks.OldLog;

    static string TrimOf(string wall) => wall == CityLooks.RedBoard ? CityLooks.WhiteBoard : CityLooks.OldPlank;

    static void StoneWall(KitRecipe r, TimberFace f, float x0, float x1, float y0, float y1, int seed, params TimberHole[] holes)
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

    static void DeepWindow(KitRecipe r, TimberFace f, TimberHole h, string frame)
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

    static void Gated(KitRecipe r, float x0, float z0, float x1, float z1, float door, float gate, float high, float face, float top, float t, string leaf, float backOff = 0f)
    {
        float b = KitRecipe.Body + 0.09f, swung = z0 + t + gate * 0.5f + 0.15f, clear = gate * 0.5f - KitRecipe.Body - 0.12f;
        r.Door(door, gate, high, face, top);
        r.Threshold(new Vector3(door - gate * 0.5f + 0.06f, top, face), new Vector3(door + gate * 0.5f - 0.06f, top + high - 0.12f, z0 + t + 0.15f), face);
        r.Room(new Vector3(door - clear, top, z0 + t + 0.1f), new Vector3(door + clear, top + high, swung + b + 0.02f));
        r.Room(new Vector3(x0 + t + b, top, swung + b), new Vector3(x1 - t - b, top + high, z1 - t - b - backOff));
        TimberParts.Hang(r, leaf, door, z0 + t + 0.01f + TimberParts.LeafThick, gate, high, top, face, 1, true);
    }

    static void LogHouse(KitRecipe r, float x0, float z0, float x1, float z1, float foot, float eaves, float rise, bool gable, string logs, string boards, IReadOnlyList<TimberHole> front, int seed, IReadOnlyList<TimberHole>[] around = null, bool open = false)
    {
        TimberParts.Logs(r, x0, z0, x1, z1, foot, eaves, logs, front, seed, around);
        var f = TimberFace.Round(x0, z0, x1, z1);
        for (int k = 0; k < 4; k++)
            if (gable == (k % 2 == 0))
            {
                var vent = new TimberHole(f[k].length * 0.5f, eaves + rise * 0.3f, 0.34f, 0.4f);
                TimberParts.Clad(r, f[k], boards, TimberCladding.Standing, eaves - 0.02f, eaves, rise, new[] { vent }, seed + 8 + k);
                TimberParts.Window(r, f[k], vent, CityLooks.OldPlank, 1, 1, open);
            }
    }

    static void LogWindow(KitRecipe r, TimberFace f, TimberHole h, string frame, bool open = false)
    {
        var proud = f.Proud(0.13f);
        r.Begin(KitPart.Screen, frame);
        if (!open) f.Box(r, CityLooks.OldPlank, h.x - 0.05f, h.Right + 0.05f, h.y - 0.05f, h.Top + 0.05f, -0.09f, 0.05f);
        else
        {
            foreach (var (a, b) in new[] { (h.x - 0.05f, h.x), (h.Right, h.Right + 0.05f) }) f.Box(r, CityLooks.OldPlank, a, b, h.y - 0.05f, h.Top + 0.05f, -0.09f, 0.05f);
            foreach (var (a, b) in new[] { (h.y - 0.05f, h.y), (h.Top, h.Top + 0.05f) }) f.Box(r, CityLooks.OldPlank, h.x, h.Right, a, b, -0.09f, 0.05f);
        }
        TimberParts.Window(r, proud, h, frame, 2, 2, open);
    }

    public static void CottageOf(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        var form = FormOf(h);
        int seed = h.seed;
        bool gable = h.deep > h.wide, logged = Logged(h), left = AtTheLeft(h);
        float wide = h.wide, deep = h.deep, door = wide * 0.5f + h.doorOff, lift = 0.18f, top = lift + FloorTop, eaves = h.eaves + lift, porch = form == CottageForm.Porch ? 1.15f : 0f, shot = form == CottageForm.Outshot ? 1.45f : 0f;
        float x0 = left ? shot : 0f, x1 = wide - (left ? 0f : shot), z0 = porch;
        string wall = h.wall, trim = CityLooks.OldPlank, frame = CityLooks.OldLimewash;
        float rise = gable ? h.rise * (x1 - x0) / wide : h.rise * (deep - z0) / deep, high = FjordHomes.DoorHigh(h, Mathf.Min(DoorHigh, eaves - top - 0.14f), rise);
        r.floor = top;
        var body = TimberFace.Round(x0, z0, x1, deep);
        for (int i = 0; i < 4; i++) TimberParts.Stone(r, body[i], 0.02f, body[i].length - 0.02f, -down, lift, Thick, seed * 5 + i, 0.2f, 0.05f);
        var entry = new TimberHole(door - x0, top, 0.95f, high);
        bool home = FjordHomes.Furnishes(h);
        var holes = new List<TimberHole>[5];
        holes[4] = new List<TimberHole> { entry };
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
                foreach (var p in panes) TimberParts.Window(r, f, p, frame, 2, 2, home);
                TimberParts.Band(r, f, trim, lift - 0.05f, 0.16f, 0.085f, 0.06f, k == 0 ? entry : null);
            }
            else foreach (var p in panes) LogWindow(r, f, p, frame, home);
            holes[k] = panes;
        }
        if (logged)
        {
            LogHouse(r, x0, z0, x1, deep, lift, eaves, rise, gable, LogsOf(seed), CityLooks.WornPlank, new[] { entry }, seed, home ? Enumerable.Range(0, 4).Select(k => (IReadOnlyList<TimberHole>)(k == 0 ? holes[0].Append(entry).ToList() : holes[k])).ToArray() : null, home);
            if (home)
                for (int k = 0; k < 4; k++) if (gable == (k % 2 == 0)) holes[k].Add(new TimberHole(body[k].length * 0.5f, eaves + rise * 0.3f, 0.34f, 0.4f));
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
        if (porch > 0f) Porch(r, door, z0, top, eaves, down, wall, seed);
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
            TimberParts.Chimney(r, gable ? (x0 + x1) * 0.5f : x0 + at, gable ? z0 + at : (z0 + deep) * 0.5f, home ? eaves + rise - 0.3f : eaves + rise * 0.6f, eaves + rise + 0.7f, seed, 0.7f, 0.6f);
        }
        FjordTownKit.Steps(r, door, 0.95f, face - 0.05f, top, 0.05f, ground);
        if (logged)
        {
            r.Begin(KitPart.Plank, CityLooks.WornPlank);
            r.Box(CityLooks.WornPlank, new Vector3(door - 0.47f, top - 0.08f, z0 - 0.18f), new Vector3(door + 0.47f, top, z0 + Thick + 0.02f));
        }
        if (!home)
        {
            FjordTownKit.Floored(r, x0 + Thick, z0 + Thick, x1 - Thick, deep - Thick, top);
            FjordTownKit.Ceiled(r, x0 + Thick, z0 + Thick, x1 - Thick, deep - Thick, eaves - 0.06f, false);
        }
        FjordTownKit.Entered(r, x0, z0, x1, deep, door, 0.95f, high, z0, top, logged ? 0.1f : 0f, !home);
        if (porch > 0f || logged)
        {
            r.thresholds.Clear();
            r.Threshold(new Vector3(door - 0.4f, top, face), new Vector3(door + 0.4f, top + high - 0.08f, home ? z0 + Thick + 0.1f + FjordHomes.EntryIn : r.rooms[0].lo.z), face);
        }
        if (home) FjordHomes.Lay(r, h, x0, z0, x1, deep, top, eaves, rise, gable, door, 0.95f, false, holes);
        TimberParts.Hang(r, wall == CityLooks.Tarred ? CityLooks.WornPlank : CityLooks.OldPlank, door, z0 + Thick + (logged ? 0.1f : 0f) + 0.01f + TimberParts.LeafThick, 0.95f, high, top, z0, 1, false);
        r.Block(SolidShape.Box, wall, new Vector3(x0, 0f, z0), new Vector3(x1, eaves, deep));
        FjordTownKit.FarRoof(r, h.roof, new Vector3(x0 - 0.3f, eaves, z0 - 0.3f), new Vector3(x1 + 0.3f, eaves + rise, deep + 0.3f), gable ? 0f : 90f);
    }

    static void Porch(KitRecipe r, float door, float deep, float top, float eaves, float down, string wall, int seed)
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

    public static void BarnOf(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        if (Ramped(h)) FarmBarn(r, h, down);
        else LowBarn(r, h, down, ground);
    }

    static void Vents(List<TimberHole> into, float length, float y, int count, float wide = 0.16f, float high = 0.5f)
    {
        for (int i = 0; i < count; i++) into.Add(new TimberHole(length * (i + 0.5f) / count, y, wide, high));
    }

    static void Dark(KitRecipe r, TimberFace f, IEnumerable<TimberHole> holes)
    {
        r.Begin(KitPart.Panel, CityLooks.Opening);
        foreach (var h in holes) f.Box(r, CityLooks.Opening, h.x, h.Right, h.y, h.Top, 0.08f, 0.1f);
    }

    static void FarmBarn(KitRecipe r, SettlementBuilding h, float down)
    {
        float wide = h.wide, deep = h.deep, eaves = h.eaves, door = wide * 0.5f, up = ByreHigh;
        int seed = h.seed;
        string wall = BoardsOf(h), trim = TrimOf(wall);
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
            StoneWall(r, f, k % 2 == 0 ? 0f : 0.02f, f.length, -down, up - 0.04f, seed + 20 * k, holes.ToArray());
            foreach (var p in holes.Where(p => p.y > 0.5f)) DeepWindow(r, f, p, CityLooks.OldPlank);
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
        Ramp(r, faces[3], deep * 0.5f, RampWide, up + 0.06f, RampLong, down, seed);
        TimberParts.Cased(r, faces[0], entry, CityLooks.OldLog, false);
        FjordTownKit.Floored(r, StoneThick, StoneThick, wide - StoneThick, deep - StoneThick, FloorTop, CityLooks.EarthFloor);
        FjordTownKit.Ceiled(r, 0.3f, 0.3f, wide - 0.3f, deep - 0.3f, up + 0.06f);
        Gated(r, 0f, 0f, wide, deep, door, entry.wide, entry.high, 0f, FloorTop, StoneThick, CityLooks.WornPlank);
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
        string wall = BoardsOf(h), trim = TrimOf(wall);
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
            TimberHole? hay = k == (AtTheLeft(h) ? 3 : 1) ? new TimberHole(f.length * 0.5f, eaves - 0.75f, 1.1f, 1.25f) : null;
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
        float foot = 0f, length = LowRampLong;
        for (int k = 0; k < 4; k++)
        {
            foot = Mathf.Min(0f, ground(new Vector2(door, -length)));
            length = LowRampLong + Mathf.Min(0.2f, -foot * 3f);
        }
        Ramp(r, faces[0], door, gate + 0.5f, top - 0.02f, length, down, seed, foot);
        FjordTownKit.Floored(r, Thick, Thick, wide - Thick, deep - Thick, top);
        r.Within = true;
        r.Begin(KitPart.Beam, CityLooks.OldLog);
        for (float x = 2f; x < wide - 1f; x += 2f) r.Box(CityLooks.OldLog, new Vector3(x - 0.09f, eaves - 0.2f, Thick), new Vector3(x + 0.09f, eaves, deep - Thick));
        r.Within = false;
        Gated(r, 0f, 0f, wide, deep, door, gate, high, 0f, top, Thick, CityLooks.WornPlank);
        r.Block(SolidShape.Box, wall, Vector3.zero, new Vector3(wide, eaves, deep));
        FjordTownKit.FarRoof(r, h.roof, new Vector3(-0.3f, eaves, -0.3f), new Vector3(wide + 0.3f, eaves + h.rise, deep + 0.3f), 90f);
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

    public static void HearthHouseOf(KitRecipe r, SettlementBuilding h, float down)
    {
        bool forge = Smithy(h);
        float wide = h.wide, deep = h.deep, eaves = h.eaves, door = wide * 0.5f, gate = forge ? 2.1f : 1.05f, high = Mathf.Min(DoorHigh, eaves - 0.2f);
        int seed = h.seed;
        string boards = BoardsOf(h), frame = CityLooks.OldPlank;
        bool gable = deep > wide + 0.01f, left = AtTheLeft(h);
        var faces = TimberFace.Round(0f, 0f, wide, deep);
        var entry = new TimberHole(door, FloorTop, gate, high);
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
                Dark(r, f, new[] { vent });
                r.Begin(KitPart.Screen, frame);
                for (int j = 0; j < 3; j++) f.Box(r, frame, vent.x, vent.Right, vent.y + j * 0.14f, vent.y + j * 0.14f + 0.11f, 0f, 0.03f, 35f);
            }
        }
        r.Begin(KitPart.Beam, CityLooks.OldLog);
        faces[0].Box(r, CityLooks.OldLog, entry.x - 0.12f, entry.x, FloorTop, entry.Top, -0.02f, StoneThick * 0.6f);
        faces[0].Box(r, CityLooks.OldLog, entry.Right, entry.Right + 0.12f, FloorTop, entry.Top, -0.02f, StoneThick * 0.6f);
        TimberParts.Roof(r, h.roof, CityLooks.OldPlank, 0f, 0f, wide, deep, eaves, h.rise, gable, seed);
        float hx = forge ? (left ? 1.5f : wide - 1.5f) : door, hz = deep - StoneThick - 0.5f;
        TimberParts.Chimney(r, hx, forge ? hz : deep * 0.5f, eaves + 0.2f, eaves + h.rise + 0.95f, seed, forge ? 1.25f : 1.35f, forge ? 1f : 1.05f);
        FjordTownKit.Floored(r, StoneThick, StoneThick, wide - StoneThick, deep - StoneThick, FloorTop, CityLooks.EarthFloor);
        Hearth(r, hx, hz, forge ? 1.7f : 1.5f, eaves, seed);
        if (forge)
        {
            float ax = hx + (left ? 1.5f : -1.5f), az = deep - StoneThick - 0.55f;
            r.Within = true;
            r.Begin(KitPart.Tub, CityLooks.Log);
            r.Add(SolidShape.Smooth, CityLooks.Log, new Vector3(ax, FloorTop + 0.28f, az), new Vector3(0.46f, 0.56f, 0.46f), Quaternion.identity);
            r.Box(CityLooks.Soot, new Vector3(ax - 0.12f, FloorTop + 0.56f, az - 0.1f), new Vector3(ax + 0.12f, FloorTop + 0.68f, az + 0.1f));
            r.Box(CityLooks.Soot, new Vector3(ax - 0.34f, FloorTop + 0.68f, az - 0.08f), new Vector3(ax + 0.24f, FloorTop + 0.82f, az + 0.08f));
            r.Within = false;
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

    static void Hearth(KitRecipe r, float x, float z, float wide, float eaves, int seed)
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

    public static void MillOf(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        if (h.wide > 9f) SawMill(r, h, down);
        else GrainMill(r, h, down, ground);
    }

    static void GrainMill(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        float wide = h.wide, deep = h.deep, eaves = h.eaves, door = wide * 0.5f, lift = 0.3f, top = lift + FloorTop, base1 = 1.05f, high = 1.98f;
        int seed = h.seed;
        string logs = LogsOf(seed);
        r.floor = top;
        var faces = TimberFace.Round(0f, 0f, wide, deep);
        var entry = new TimberHole(door, top, 1f, high);
        for (int k = 0; k < 4; k++) StoneWall(r, faces[k], 0f, faces[k].length, -down, base1, seed + 20 * k, k == 0 ? new[] { new TimberHole(door, lift, 1f, base1 - lift + 0.02f) } : Array.Empty<TimberHole>());
        LogHouse(r, 0.12f, 0.12f, wide - 0.12f, deep - 0.12f, base1, eaves, h.rise, false, logs, CityLooks.WornPlank, new[] { new TimberHole(door - 0.12f, top, 1f, high) }, seed);
        r.Begin(KitPart.Post, CityLooks.WornPlank);
        faces[0].Box(r, CityLooks.WornPlank, entry.x - 0.16f, entry.x, top, entry.Top, -0.06f, 0.3f);
        faces[0].Box(r, CityLooks.WornPlank, entry.Right, entry.Right + 0.16f, top, entry.Top, -0.06f, 0.3f);
        faces[0].Box(r, CityLooks.WornPlank, entry.x - 0.25f, entry.Right + 0.25f, entry.Top, entry.Top + 0.14f, -0.08f, 0.3f);
        foreach (float x in new[] { 1.1f, wide - 1.1f }) LogWindow(r, faces[0], new TimberHole(x, 1.4f, 0.6f, 0.65f), CityLooks.OldLimewash);
        foreach (int k in new[] { 1, 3 }) LogWindow(r, faces[k], new TimberHole(deep * 0.5f, 1.4f, 0.6f, 0.65f), CityLooks.OldLimewash);
        TimberParts.Roof(r, h.roof, CityLooks.OldPlank, 0f, 0f, wide, deep, eaves, h.rise, false, seed);
        Wheel(r, wide * 0.5f, deep, WheelAxle, WheelAcross, down, seed);
        FjordTownKit.Steps(r, door, 1f, -0.05f, top, 0.1f, ground);
        FjordTownKit.Floored(r, StoneThick, StoneThick, wide - StoneThick, deep - StoneThick, top);
        r.Within = true;
        r.Begin(KitPart.Tub, CityLooks.Rubble);
        float sx = wide * 0.5f, sz = deep - StoneThick - 0.72f;
        r.Box(CityLooks.WornPlank, new Vector3(sx - 0.8f, top, sz - 0.65f), new Vector3(sx + 0.8f, top + 0.5f, sz + 0.65f));
        r.Add(SolidShape.Smooth, CityLooks.Rubble, new Vector3(sx, top + 0.6f, sz), new Vector3(1.15f, 0.2f, 1.15f), Quaternion.identity);
        r.Add(SolidShape.Smooth, CityLooks.Dulled, new Vector3(sx, top + 0.79f, sz), new Vector3(1.1f, 0.17f, 1.1f), Quaternion.identity);
        r.Add(SolidShape.Pyramid, CityLooks.WornPlank, new Vector3(sx, top + 1.35f, sz), new Vector3(0.8f, 0.6f, 0.8f), Quaternion.Euler(180f, 0f, 0f));
        r.Within = false;
        float b = KitRecipe.Body + 0.09f, t = StoneThick, near = t + TimberParts.LeafThick + 0.05f + b;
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
        float z = deep + WheelOff + WheelWide * 0.5f, reach = across * 0.5f;
        string wood = CityLooks.OldLog, plank = CityLooks.WornPlank;
        r.Begin(KitPart.Beam, wood);
        r.Add(SolidShape.Smooth, wood, new Vector3(x, y, deep + (WheelOff + WheelWide + 0.5f) * 0.5f), new Vector3(0.3f, WheelOff + WheelWide + 0.5f, 0.3f), Quaternion.Euler(90f, 0f, 0f));
        const int parts = 14;
        for (int i = 0; i < parts; i++)
        {
            float a = 360f * (i + 0.5f) / parts;
            var turn = Quaternion.Euler(0f, 0f, a);
            float chord = 2f * reach * Mathf.Sin(Mathf.PI / parts) + 0.03f;
            foreach (float s in new[] { -1f, 1f }) r.Add(SolidShape.Box, wood, new Vector3(x, y, z + s * WheelWide * 0.46f) + turn * new Vector3(0f, reach - 0.1f, 0f), new Vector3(chord, 0.2f, 0.07f), turn);
            r.Add(SolidShape.Box, plank, new Vector3(x, y, z) + Quaternion.Euler(0f, 0f, a + 180f / parts) * new Vector3(0f, reach - 0.12f, 0f), new Vector3(0.05f, 0.34f, WheelWide * 0.9f), Quaternion.Euler(0f, 0f, a + 180f / parts + 24f));
        }
        for (int i = 0; i < 3; i++)
            foreach (float s in new[] { -1f, 1f }) r.Add(SolidShape.Box, wood, new Vector3(x, y, z + s * WheelWide * 0.46f), new Vector3(0.12f, across - 0.2f, 0.07f), Quaternion.Euler(0f, 0f, 60f * i));
        float outer = deep + WheelOff + WheelWide + 0.3f;
        TimberParts.Stone(r, new TimberFace(new Vector3(x + 0.35f, 0f, outer + 0.3f), 180f, 0.7f), 0f, 0.7f, -down, y - 0.16f, 0.35f, seed + 95, 0.24f, 0.03f);
        r.FineTo();
        r.Plain(SolidShape.Round, wood, new Vector3(x, y, z), new Vector3(across, WheelWide, across), Quaternion.Euler(90f, 0f, 0f));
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
        Dark(r, body[3], new[] { new TimberHole(deep * 0.5f, 0.4f, 1.5f, 1.5f) });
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
        Gated(r, bay, 0f, wide, deep, door, gate, high, 0f, FloorTop, Thick, CityLooks.OldPlank);
        r.Block(SolidShape.Box, wall, new Vector3(bay, 0f, 0f), new Vector3(wide, eaves, deep));
        FjordTownKit.FarRoof(r, h.roof, new Vector3(-0.3f, eaves, -0.3f), new Vector3(wide + 0.3f, eaves + h.rise, deep + 0.3f), 90f);
    }

    static void Stacked(KitRecipe r, float x0, float x1, float y0, float y1, float z, float longest, int seed)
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
            float a = left ? 0f : x1, b = left ? x0 : wide, edge = left ? 0.09f : wide - 0.09f;
            r.Begin(KitPart.Post, CityLooks.OldLog);
            foreach (float z in new[] { 0.09f, deep - 0.09f }) r.Box(CityLooks.OldLog, new Vector3(edge - 0.08f, -down, z - 0.08f), new Vector3(edge + 0.08f, eaves, z + 0.08f));
            foreach (float z in new[] { 0.08f, deep - 0.08f }) r.Box(CityLooks.OldLog, new Vector3(a, eaves - 0.12f, z - 0.07f), new Vector3(b, eaves + 0.04f, z + 0.07f));
            TimberParts.Clad(r, TimberFace.Round(0f, 0f, wide, deep)[left ? 3 : 1], wall, TimberCladding.Standing, eaves - 0.02f, eaves, gable ? 0f : h.rise, Array.Empty<TimberHole>(), seed + 21);
            Stacked(r, a + 0.12f, b - 0.12f, 0.02f, 1.55f + 0.3f * U(seed, 6, 3403), 0.25f, 0.55f, seed);
            Stacked(r, a + 0.12f, b - 0.12f, 0.02f, 1.2f, 0.95f, 0.55f, seed + 1);
        }
        if (form == ShedForm.Slatted)
        {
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
        TimberParts.Roof(r, h.roof, CityLooks.OldPlank, 0f, 0f, wide, deep, eaves, h.rise, gable, seed);
        if (form == ShedForm.Smoke)
        {
            float y = eaves + h.rise;
            r.Begin(KitPart.Panel, CityLooks.OldPlank);
            r.Box(CityLooks.Soot, new Vector3(wide * 0.5f - 0.45f, y, deep * 0.5f - 0.25f), new Vector3(wide * 0.5f + 0.45f, y + 0.62f, deep * 0.5f + 0.25f));
            foreach (float x in new[] { -0.45f, 0.45f }) foreach (float z in new[] { -0.25f, 0.25f }) r.Box(CityLooks.OldPlank, new Vector3(wide * 0.5f + x - 0.05f, y, deep * 0.5f + z - 0.05f), new Vector3(wide * 0.5f + x + 0.05f, y + 0.68f, deep * 0.5f + z + 0.05f));
            TimberParts.Roof(r, CityLooks.OldPlank, null, wide * 0.5f - 0.5f, deep * 0.5f - 0.32f, wide * 0.5f + 0.5f, deep * 0.5f + 0.32f, y + 0.66f, 0.25f, false, seed, 0.1f, 0.1f, 0.1f);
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
}

using System.Collections.Generic;
using UnityEngine;
using static FjordTownKit;

// The fjord town's byre (FjordTownKit): low, logs or boards on a stone foot, its hay door in the gable.
public static class FjordByreKit
{
    const float Thick = TimberParts.Thick;

    public static void ByreOf(KitRecipe r, SettlementBuilding h, float down)
    {
        float wide = h.wide, deep = h.deep, eaves = h.eaves + 0.05f, door = wide * 0.5f, lift = FjordTownSteads.Logged(h) ? 0.32f : 0.7f, foot = lift, gate = 1.15f;
        int seed = h.seed;
        bool logged = FjordTownSteads.Logged(h);
        string wall = CityLooks.WornPlank;
        var faces = TimberFace.Round(0f, 0f, wide, deep);
        float high = Mathf.Min(1.98f, eaves - FloorTop - 0.12f);
        var entry = new TimberHole(door, FloorTop, gate, high);
        ByreWalls(r, h, down, eaves, lift, foot, logged, wall, faces, entry);
        if (logged) TimberParts.Logs(r, 0f, 0f, wide, deep, foot, eaves, FjordTownSteads.LogsOf(seed), new[] { entry }, seed);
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
            bool hayed = k == (FjordTownSteads.AtTheLeft(h) ? 3 : 1);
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
}

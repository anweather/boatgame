using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The fjord town's wharf store (FjordTownKit): its long side with the gallery on the passage, its gable with the loading doors and the hoist on the quay.
public static class FjordWharfKit
{
    const float StairFoot = 0.85f, StairRun = 2.5f, StairBack = 0.94f, HeadOver = 2f;

    static float Level(int k) => k * FjordTownKit.Storey + 0.1f;

    internal static void Store(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> below)
    {
        float wide = h.wide, deep = h.deep, eaves = h.eaves, g = FjordTownKit.GalleryDeep, t = TimberParts.Thick, door = wide * 0.5f, over = 1.5f;
        string wall = h.wall, trim = FjordTownKit.TrimOf(wall), frame = FjordTownKit.FrameOf(wall), post = CityLooks.OldLog;
        int floors = Mathf.Max(2, Mathf.RoundToInt((eaves - 0.4f) / FjordTownKit.Storey)), seed = h.seed;
        var body = TimberFace.Round(0f, g, wide, deep);
        var whole = TimberFace.Round(0f, 0f, wide, deep);
        FjordTownKit.Footing(r, body, down, 0f);

        var (ground, upper) = QuayGable(r, h, g, trim, frame, floors, body, whole);

        var inland = InlandGable(r, h, trim, frame, floors, body, whole);

        var back = StoreBack(r, h, frame, floors, body);

        var entry = StoreFront(r, h, door, trim, frame, floors, body);

        GalleryPosts(r, h, down, door, post, floors);
        GalleryFloors(r, h, g, t, trim, post, floors, whole);
        GalleryStair(r, below);

        TimberParts.Corners(r, new[] { upper, inland }, trim, FjordTownKit.Storey, eaves);
        TimberParts.Corners(r, new[] { ground, back, body[3] }, trim, 0f, FjordTownKit.Storey);
        TimberParts.Corners(r, new[] { back }, trim, FjordTownKit.Storey, eaves);
        TimberParts.Roof(r, h.roof, trim, 0f, 0f, wide, deep, eaves, h.rise, false, seed);

        Hoist(r, h, over, trim, post);

        FjordTownKit.Floored(r, t, g + t, wide - t, deep - t, FjordTownKit.FloorTop);
        FjordTownKit.Ceiled(r, t, g + t, wide - t, deep - t, FjordTownKit.Storey);
        FjordTownKit.Entered(r, 0f, g, wide, deep, door, entry.wide, FjordTownKit.DoorHigh, g, FjordTownKit.FloorTop);
        TimberParts.Hang(r, CityLooks.WornPlank, door, g + t + 0.01f + TimberParts.LeafThick, entry.wide, FjordTownKit.DoorHigh, FjordTownKit.FloorTop, g, 1, false);
        r.Block(SolidShape.Box, wall, Vector3.zero, new Vector3(wide, eaves, deep));
        FjordTownKit.FarRoof(r, h.roof, new Vector3(-0.3f, eaves, -0.3f), new Vector3(wide + 0.3f, eaves + h.rise, deep + 0.3f), 90f);
    }

    static (TimberFace ground, TimberFace upper) QuayGable(KitRecipe r, SettlementBuilding h, float g, string trim, string frame, int floors, TimberFace[] body, TimberFace[] whole)
    {
        float deep = h.deep, eaves = h.eaves;
        string wall = h.wall;
        int seed = h.seed;
        float mid = deep * 0.5f - g;
        var quay = new List<TimberHole> { new(mid + 0.1f, 0.1f, 1.9f, 2.15f) };
        for (int k = 1; k < floors; k++) quay.Add(new TimberHole(deep * 0.5f, Level(k) + 0.12f, 1.5f, 1.95f));
        quay.Add(new TimberHole(deep * 0.5f, eaves + 0.55f, 1.05f, 1.35f));
        var panes = new List<TimberHole>();
        for (int k = 1; k < floors; k++)
            foreach (float x in new[] { 0.58f, deep - 0.58f }) panes.Add(new TimberHole(x, Level(k) + 0.95f, 0.5f, 0.9f));
        var ground = body[1];
        TimberParts.Clad(r, ground, wall, TimberCladding.Standing, 0f, FjordTownKit.Storey, 0f, new[] { quay[0] }, seed + 1);
        TimberParts.Hatch(r, ground, quay[0], CityLooks.WornPlank, trim);
        var upper = whole[1];
        var cut = quay.Skip(1).Concat(panes).ToList();
        TimberParts.Clad(r, upper, wall, TimberCladding.Standing, FjordTownKit.Storey, eaves, h.rise, cut, seed + 2);
        foreach (var q in quay.Skip(1)) TimberParts.Hatch(r, upper, q, q.y > eaves ? CityLooks.OldPlank : CityLooks.WornPlank, trim);
        foreach (var p in panes) TimberParts.Window(r, upper, p, frame, 2, 2);
        for (int k = 1; k < floors; k++) TimberParts.Band(r, upper, trim, k * FjordTownKit.Storey - 0.08f, 0.17f);
        TimberParts.Band(r, upper, trim, eaves - 0.06f, 0.17f);
        return (ground, upper);
    }

    static TimberFace InlandGable(KitRecipe r, SettlementBuilding h, string trim, string frame, int floors, TimberFace[] body, TimberFace[] whole)
    {
        float deep = h.deep, eaves = h.eaves;
        string wall = h.wall;
        int seed = h.seed;
        var inland = whole[3];
        var rear = new List<TimberHole>();
        for (int k = 1; k < floors; k++) rear.Add(new TimberHole(deep * 0.42f, Level(k) + 0.85f, 0.7f, 0.95f));
        TimberParts.Clad(r, body[3], wall, TimberCladding.Standing, 0f, FjordTownKit.Storey, 0f, Array.Empty<TimberHole>(), seed + 3);
        TimberParts.Clad(r, inland, wall, TimberCladding.Standing, FjordTownKit.Storey, eaves, h.rise, rear, seed + 4);
        foreach (var p in rear) TimberParts.Window(r, inland, p, frame, 2, 2);
        TimberParts.Band(r, inland, trim, eaves - 0.06f, 0.17f);
        return inland;
    }

    static TimberFace StoreBack(KitRecipe r, SettlementBuilding h, string frame, int floors, TimberFace[] body)
    {
        float wide = h.wide, eaves = h.eaves;
        string wall = h.wall;
        int seed = h.seed;
        var back = body[2];
        var side = new List<TimberHole>();
        for (int k = 1; k < floors; k++)
            for (int i = 0; i < 3; i++) side.Add(new TimberHole(wide * (i + 0.5f) / 3f, Level(k) + 0.95f, 0.55f, 0.7f));
        TimberParts.Clad(r, back, wall, TimberCladding.Standing, 0f, eaves, 0f, side, seed + 5);
        foreach (var p in side) TimberParts.Window(r, back, p, frame, 2, 1);
        return back;
    }

    static TimberHole StoreFront(KitRecipe r, SettlementBuilding h, float door, string trim, string frame, int floors, TimberFace[] body)
    {
        float wide = h.wide, eaves = h.eaves;
        string wall = h.wall;
        int seed = h.seed;
        var front = body[0];
        var entry = new TimberHole(door, FjordTownKit.FloorTop, 1.15f, FjordTownKit.DoorHigh);
        var low = new List<TimberHole> { entry, new(wide * 0.8f, 1f, 0.8f, 0.7f) };
        for (int k = 1; k < floors; k++)
            for (int i = 0; i < 3; i++) low.Add(new TimberHole(wide * (i + 0.6f) / 3.2f + 0.4f, Level(k) + 0.02f, 0.9f, 1.9f));
        TimberParts.Clad(r, front, wall, TimberCladding.Standing, 0f, eaves, 0f, low, seed + 6);
        r.Begin(KitPart.Panel, CityLooks.OldPlank);
        TimberParts.Cased(r, front, entry, trim, false);
        TimberParts.Window(r, front, low[1], frame, 2, 1);
        foreach (var d in low.Skip(2)) TimberParts.Hatch(r, front, d, CityLooks.WornPlank, trim, 1);
        return entry;
    }

    static void GalleryPosts(KitRecipe r, SettlementBuilding h, float down, float door, string post, int floors)
    {
        float wide = h.wide, eaves = h.eaves;
        int seed = h.seed;
        int bays = Mathf.Max(3, Mathf.RoundToInt(wide / 2.6f));
        for (int i = 0; i <= bays; i++)
        {
            float x = Mathf.Clamp(wide * i / bays, 0.1f, wide - 0.1f);
            if (Mathf.Abs(x - door) < 0.75f) continue;
            TimberParts.Stone(r, new TimberFace(new Vector3(x - 0.2f, 0f, 0.0f), 0f, 0.4f), 0f, 0.4f, -down, 0.1f, 0.36f, seed + 40 + i, 0.3f, 0.02f);
            r.Begin(KitPart.Post, post);
            r.Box(post, new Vector3(x - 0.09f, 0.1f, 0.06f), new Vector3(x + 0.09f, eaves - 0.12f, 0.24f));
            for (int k = 1; k <= floors; k++)
                foreach (float s in new[] { -1f, 1f })
                {
                    float y = k == floors ? eaves - 0.12f : k * FjordTownKit.Storey - 0.08f, at = x + s * 0.3f;
                    if (at < 0.05f || at > wide - 0.05f) continue;
                    r.Add(SolidShape.Box, post, new Vector3(at, y - 0.3f, 0.15f), new Vector3(0.1f, 0.78f, 0.09f), Quaternion.Euler(0f, 0f, -s * 45f));
                }
        }
        r.Begin(KitPart.Beam, post);
        r.Box(post, new Vector3(0f, eaves - 0.14f, 0.05f), new Vector3(wide, eaves + 0.06f, 0.25f));
    }

    static void GalleryFloors(KitRecipe r, SettlementBuilding h, float g, float t, string trim, string post, int floors, TimberFace[] whole)
    {
        float wide = h.wide;
        string wall = h.wall;
        for (int k = 1; k < floors; k++)
        {
            float y = k * FjordTownKit.Storey;
            r.Begin(KitPart.Beam, post);
            r.Box(post, new Vector3(0f, y - 0.1f, 0.05f), new Vector3(wide, y + 0.08f, 0.25f));
            if (k > 1) KitParts.Decking(r, CityLooks.WornPlank, new Vector3(t, y + 0.04f, 0.1f), wide - 2f * t, g - 0.08f, 0.05f, 0.24f, false);
            else
            {
                float from = StairFoot + StairRun * (1f - HeadOver / FjordTownKit.Storey), to = StairFoot + StairRun + 0.02f, behind = StairBack + 0.06f;
                KitParts.Decking(r, CityLooks.WornPlank, new Vector3(t, y + 0.04f, 0.1f), from - t, g - 0.08f, 0.05f, 0.24f, false);
                KitParts.Decking(r, CityLooks.WornPlank, new Vector3(to, y + 0.04f, 0.1f), wide - t - to, g - 0.08f, 0.05f, 0.24f, false);
                if (g + 0.02f - behind > 0.1f) KitParts.Decking(r, CityLooks.WornPlank, new Vector3(from, y + 0.04f, behind), to - from, g + 0.02f - behind, 0.05f, 0.24f, false);
            }
            r.Begin(KitPart.Plank, wall);
            for (int j = 0; j < 5; j++) whole[0].Box(r, wall, t, wide - t, y + 0.1f + j * 0.19f, y + 0.1f + (j + 1) * 0.19f + 0.02f, 0.02f, 0.07f, TimberParts.Lean);
            whole[0].Box(r, trim, 0.02f, wide - 0.02f, y + 1.07f, y + 1.15f, -0.02f, 0.13f);
        }
    }

    static void GalleryStair(KitRecipe r, Func<Vector2, float> below)
    {
        float climb = StairRun, foot = StairFoot;
        if (below(new Vector2(foot * 0.6f, -0.6f)) < -0.2f) FjordTownKit.Steps(r, foot * 0.6f, 0.5f, 0.1f, 0.05f, 0.1f, below);
        r.Begin(KitPart.Stair, CityLooks.WornPlank);
        int steps = 12;
        for (int k = 0; k < steps; k++)
        {
            float y = (k + 1) * FjordTownKit.Storey / (steps + 1), x = foot + climb * k / steps;
            r.Box(CityLooks.WornPlank, new Vector3(x, y - 0.045f, 0.34f), new Vector3(x + 0.24f, y, 0.94f));
        }
        foreach (float z in new[] { 0.31f, 0.94f })
            r.Add(SolidShape.Box, CityLooks.WornPlank, new Vector3(foot + climb * 0.5f, FjordTownKit.Storey * 0.5f, z), new Vector3(Mathf.Sqrt(climb * climb + FjordTownKit.Storey * FjordTownKit.Storey) - 0.15f, 0.2f, 0.05f), Quaternion.Euler(0f, 0f, Mathf.Atan2(FjordTownKit.Storey, climb) * Mathf.Rad2Deg));
    }

    static void Hoist(KitRecipe r, SettlementBuilding h, float over, string trim, string post)
    {
        float wide = h.wide, deep = h.deep, eaves = h.eaves;
        float ridge = eaves + h.rise, hz = deep * 0.5f, hang = wide + over * 0.8f, beam = eaves + 2.35f;
        r.Begin(KitPart.Beam, post);
        r.Box(post, new Vector3(wide - 1f, beam - 0.12f, hz - 0.11f), new Vector3(wide + over, beam + 0.12f, hz + 0.11f));
        r.Begin(KitPart.ShingleRoof, h.roof);
        float hood = Mathf.Min(1.05f, ridge - beam - 0.3f), fall = hood * 0.95f;
        for (int s = -1; s <= 1; s += 2)
        {
            float a = Mathf.Atan2(fall, hood) * Mathf.Rad2Deg, len = Mathf.Sqrt(hood * hood + fall * fall) + 0.15f;
            for (int k = 0; k < 7; k++)
                r.Add(SolidShape.Box, h.roof, new Vector3(wide + (over + 0.25f) * (k + 0.5f) / 7f, beam + 0.2f + fall * 0.5f, hz + s * hood * 0.5f), new Vector3((over + 0.25f) / 7f - 0.01f, 0.05f + (k % 2) * 0.03f, len), Quaternion.Euler(s * a, 0f, 0f));
            r.Add(SolidShape.Box, trim, new Vector3(wide + over + 0.27f, beam + 0.2f + fall * 0.5f, hz + s * hood * 0.5f), new Vector3(0.04f, 0.2f, len), Quaternion.Euler(s * a, 0f, 0f));
            r.Add(SolidShape.Box, post, new Vector3(wide + 0.6f, beam - 0.42f, hz + s * 0.62f), new Vector3(0.11f, 1.55f, 0.11f), Quaternion.Euler(0f, 0f, -52f));
            r.Box(post, new Vector3(wide, beam + 0.08f, hz + s * 0.62f - 0.06f), new Vector3(wide + over + 0.1f, beam + 0.2f, hz + s * 0.62f + 0.06f));
        }
        KitParts.Beam(r, CityLooks.Tarred, new Vector3(hang, beam - 0.3f, hz - 0.07f), new Vector3(hang, beam - 0.3f, hz + 0.07f), 0.3f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(hang, beam - 0.1f, hz), new Vector3(hang, 2.4f, hz), 0.05f);
        KitParts.Beam(r, CityLooks.Tarred, new Vector3(hang, 2.42f, hz), new Vector3(hang, 2.16f, hz), 0.09f);
    }
}

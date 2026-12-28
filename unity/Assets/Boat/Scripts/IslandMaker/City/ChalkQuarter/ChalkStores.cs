using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static ChalkFloors;

// The chalk quarter's store on its staddles and its works under one roof.
public static class ChalkStores
{
    public static void StoreOf(KitRecipe r, SettlementBuilding h, float foot)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, y0 = 0.72f, up = y0 + 2.95f, top = h.eaves + y0, z0 = 1.5f, x0 = 0.3f, x1 = w - 0.3f, zb = d - 0.3f, mid = w * 0.5f;
        r.Begin(KitPart.Footing, Sarsen);
        int nz = 5;
        foreach (float x in new[] { x0 + 0.4f, mid - 1.5f, mid + 1.5f, x1 - 0.4f })
            for (int k = 0; k < nz; k++)
            {
                float z = Mathf.Lerp(z0 + 0.35f, zb - 0.35f, k / (nz - 1f));
                r.Add(SolidShape.Cone, Sarsen, new Vector3(x, (foot + y0 - 0.3f) * 0.5f, z), new Vector3(0.8f, y0 - 0.3f - foot, 0.8f), Quaternion.identity);
                r.Add(SolidShape.Round, Sarsen, new Vector3(x, y0 - 0.28f, z), new Vector3(0.9f, 0.16f, 0.9f), Quaternion.identity);
            }
        const float within = 0.5f, thick = 0.24f;
        foreach (float x in new[] { x0 + within, x1 - within - thick }) r.Box(Sarsen, new Vector3(x, foot, z0 + within), new Vector3(x + thick, y0 - 0.18f, zb - within));
        foreach (float z in new[] { z0 + within, zb - within - thick }) r.Box(Sarsen, new Vector3(x0 + within, foot, z), new Vector3(x1 - within, y0 - 0.18f, z + thick));
        ChalkParts.Flight(r, new Vector3(mid, -0.16f, 0.1f), new Vector3(mid, y0, z0 - 0.05f), 3f, Sarsen, null, true);
        r.Begin(KitPart.Floor, Oak);
        r.Box(Oak, new Vector3(x0, y0 - 0.18f, z0 - 0.02f), new Vector3(x1, y0, zb));
        var door = new ChalkHole(mid, y0, 2.4f, 2.4f, true);
        var f0 = new ChalkFace(true, z0, -1);
        var fb = new ChalkFace(true, zb, 1);
        var none = new List<ChalkHole>();
        Boards(r, f0, x0, x1, y0, up, new List<ChalkHole> { door }, seed);
        var loftDoor = new ChalkHole(mid, up + 0.1f, 1.7f, 1.95f);
        var ups = new List<ChalkHole> { loftDoor, new(x0 + 1.6f, up + 0.9f, 1f, 1f), new(x1 - 1.6f, up + 0.9f, 1f, 1f) };
        Boards(r, f0, x0, x1, up, top, ups, seed + 1);
        foreach (var p in ups.Skip(1)) ChalkParts.Window(r, f0, p, seed, Oak, true, 0.14f);
        for (int s = 0; s < 2; s++)
        {
            var f = new ChalkFace(false, s == 0 ? x0 : x1, s == 0 ? -1 : 1);
            var wins = Enumerable.Range(0, 3).Select(i => new ChalkHole(Mathf.Lerp(z0, zb, (i + 0.5f) / 3f), up + 0.95f, 0.9f, 0.9f)).ToList();
            var low = Enumerable.Range(0, 2).Select(i => new ChalkHole(Mathf.Lerp(z0, zb, (i + 0.5f) / 2f), y0 + 1.5f, 0.9f, 0.7f)).ToList();
            Boards(r, f, z0, zb, y0, up, low, seed + 3 + s);
            Boards(r, f, z0, zb, up, top, wins, seed + 5 + s);
            foreach (var p in wins.Concat(low)) ChalkParts.Window(r, f, p, seed, null, true, 0.14f);
        }
        Boards(r, fb, x0, x1, y0, up, none, seed + 7);
        Boards(r, fb, x0, x1, up, top, none, seed + 8);
        r.Begin(KitPart.Post, Dark);
        foreach (float x in new[] { x0, x1 })
            for (int k = 0; k <= 5; k++)
            {
                float z = Mathf.Lerp(z0, zb, k / 5f);
                r.Box(Dark, new Vector3(x - 0.13f, y0, z - 0.13f), new Vector3(x + 0.13f, top, z + 0.13f));
            }
        foreach (float y in new[] { up, top })
            foreach (float z in new[] { z0, zb }) r.Box(Dark, new Vector3(x0 - 0.16f, y - 0.22f, z - 0.16f), new Vector3(x1 + 0.16f, y, z + 0.16f));
        foreach (float x in new[] { door.Lo - 0.2f, door.Hi }) r.Box(Dark, new Vector3(x, y0, z0 - 0.08f), new Vector3(x + 0.2f, up, z0 + 0.1f));
        float sz0 = zb - 4.6f, sz1 = sz0 + 3.05f;
        (float, float, float, float) gap = (x1 - 1.35f, sz0 + 0.6f, x1 - 0.16f, sz1 - 0.02f);
        Floored(r, Oak, x0 + 0.14f, z0 + 0.14f, x1 - 0.14f, zb - 0.14f, up, 0.14f, gap, true, true);
        r.Within = true;
        ChalkParts.Flight(r, new Vector3(x1 - 0.76f, y0, sz0), new Vector3(x1 - 0.76f, up, sz1), 1f);
        ChalkParts.Rail(r, new Vector3(x1 - 1.4f, up, sz0 + 0.6f), new Vector3(x1 - 1.4f, up, sz1), 0.95f, Oak);
        foreach (float z in new[] { z0 + 4f, z0 + 8f, z0 + 12f }) foreach (float x in new[] { mid - 1.9f, mid + 1.9f }) if (z < zb - 0.5f) r.Box(Dark, new Vector3(x - 0.14f, y0, z - 0.14f), new Vector3(x + 0.14f, up - 0.3f, z + 0.14f));
        r.Within = false;
        var t = new ChalkParts.Thatch { alongZ = true, a0 = x0, a1 = x1, l0 = z0, l1 = zb, y = top, rise = h.rise, age = 0.42f, over = 0.75f, before = 1.7f, hipBefore = 0.24f, hipAfter = 0.45f, thick = 0.42f, hipRun = 1.2f };
        t.Lay(r, seed);
        t.Rafters(r, z0 + 0.5f, zb - 0.5f, 1.6f, up);
        var eye = new[] { new ChalkHole(mid, top + 0.7f, 1.1f, 1.5f) };
        ChalkParts.Gable(r, t, f0, Grey, eye, 0.14f);
        ChalkParts.Window(r, f0, eye[0], seed, null, true, 0.14f, false);
        ChalkParts.Gable(r, t, fb, Grey, null, 0.14f);
        float beam = top + h.rise * 0.52f;
        r.Begin(KitPart.Beam, Dark);
        r.Box(Dark, new Vector3(mid - 0.14f, beam, -0.55f), new Vector3(mid + 0.14f, beam + 0.3f, z0 + 0.6f));
        foreach (int s in new[] { -1, 1 }) ChalkParts.Bar(r, Dark, new Vector3(mid + s * 0.9f, beam - 1.2f, z0 - 0.05f), new Vector3(mid, beam + 0.05f, 0.1f), 0.14f, SolidShape.Box);
        r.Add(SolidShape.Round, Oak, new Vector3(mid, beam - 0.2f, -0.35f), new Vector3(0.44f, 0.12f, 0.44f), Quaternion.Euler(0f, 0f, 90f));
        ChalkParts.Bar(r, ChalkParts.Rope, new Vector3(mid + 0.2f, beam - 0.2f, -0.35f), new Vector3(mid + 0.2f, up + 1.5f, -0.35f), 0.05f);
        ChalkParts.Sack(r, new Vector3(mid + 0.2f, up + 0.45f, -0.35f), 0.95f, 1.1f, 0.8f, ChalkParts.Wool, 12f, seed);
        ChalkParts.Bar(r, ChalkParts.Rope, new Vector3(mid - 0.2f, beam - 0.2f, -0.35f), new Vector3(mid - 0.45f, 1.1f, -0.1f), 0.04f);
        TimberParts.Hang(r, Oak, mid, z0 + 0.14f + 0.012f + TimberParts.LeafThick, door.wide, door.high, y0, z0, 1, true);
        r.Door(mid, door.wide, door.high, z0, y0);
        r.Threshold(new Vector3(door.Lo + 0.05f, y0, z0), new Vector3(door.Hi - 0.05f, y0 + 2.3f, z0 + 1.1f), z0);
        r.Room(new Vector3(mid - 1.2f, y0, z0 + 1.7f), new Vector3(mid + 1.2f, y0 + 2.4f, zb - 1f), false);
        var ground = new KitStorey { lo = new Vector3(x0 + 0.1f, y0, z0 + 0.1f), hi = new Vector3(x1 - 0.1f, up - 0.1f, zb - 0.1f), faces = true, doors = { new Vector3(mid, y0 + 1.2f, z0 - 0.7f) } };
        var above = new KitStorey { lo = new Vector3(x0 + 0.1f, up, z0 + 0.1f), hi = new Vector3(x1 - 0.1f, top + h.rise, zb - 0.1f), faces = true, doors = { new Vector3(mid, up + 1f, z0 - 0.6f) } };
        for (int s = 0; s < 2; s++)
        {
            ground.Open((new Vector3(s == 0 ? x0 - 0.3f : x1 + 0.3f, y0 + 1.8f, Mathf.Lerp(z0, zb, 0.5f)), 1.2f));
            above.Open((new Vector3(s == 0 ? x0 - 0.3f : x1 + 0.3f, up + 1.4f, Mathf.Lerp(z0, zb, 0.6f)), 1.4f));
        }
        r.storeys.Add(ground);
        r.storeys.Add(above);
        ChalkRooms.Store(r, x0 + 0.2f, x1 - 0.2f, z0 + 0.2f, zb - 0.2f, y0, up, (x1 - 1.45f, sz0 - 0.9f, x1, zb), seed);
        ChalkThings.Sign(r, new Vector3(x0 + 1f, y0 + 2.6f, z0), "fleece", 1.2f);
        ChalkParts.Lamp(r, new Vector3(door.Hi + 0.6f, y0 + 2.3f, z0 - 0.4f), 0.2f);
        ChalkParts.Bar(r, Iron, new Vector3(door.Hi + 0.6f, y0 + 2.3f, z0), new Vector3(door.Hi + 0.6f, y0 + 2.3f, z0 - 0.4f), 0.04f);
        r.Block(SolidShape.Box, Grey, new Vector3(x0, 0f, z0), new Vector3(x1, top, zb));
        r.Block(SolidShape.Prism, ChalkParts.Straw, new Vector3(-0.3f, top - 0.2f, 0f), new Vector3(w + 0.3f, top + h.rise + 0.4f, d + 0.3f));
    }

    public static void WorksOf(KitRecipe r, SettlementBuilding h, float foot)
    {
        int seed = h.seed;
        bool dyes = h.household.use == "dye house";
        float w = h.wide, d = h.deep, up = 3.1f, top = h.eaves, doorX = dyes ? w * 0.5f : w * 0.36f;
        var door = new ChalkHole(doorX, 0f, 1.9f, 2.35f, true);
        var f0 = new ChalkFace(true, 0f, -1);
        var fb = new ChalkFace(true, d, 1);
        var holes = new List<ChalkHole> { door };
        int bays = Mathf.RoundToInt(w / 2.6f);
        for (int k = 0; k < bays; k++)
        {
            float x = w * (k + 0.5f) / bays;
            if (Mathf.Abs(x - doorX) > 1.95f) holes.Add(new ChalkHole(x, 0.75f, 1.55f, 1.65f));
        }
        var lit = new KitStorey { lo = new Vector3(T, 0f, T), hi = new Vector3(w - T, up - 0.1f, d - T), faces = true, doors = { new Vector3(doorX, 1.2f, -0.6f) } };
        foreach (var p in holes.Skip(1).Take(3)) lit.Open((new Vector3(p.middle, 1.5f, -0.35f), 1.5f));
        ChalkParts.Plinth(r, 0f, 0f, w, d, foot, 0.4f, seed, door);
        ChalkParts.Wall(r, f0, 0f, w, 0f, up, holes, dyes ? ChalkDress.Bands : ChalkDress.Flint, seed, OldLime);
        ChalkParts.Doorway(r, f0, door);
        foreach (var p in holes.Skip(1)) ChalkParts.Window(r, f0, p, seed);
        var rear = Enumerable.Range(0, bays - 1).Select(k => new ChalkHole(w * (k + 1f) / bays, 0.8f, 1.5f, 1.6f)).ToList();
        ChalkParts.Wall(r, fb, 0f, w, 0f, up, rear, ChalkDress.Flint, seed + 1, OldLime);
        foreach (var p in rear) ChalkParts.Window(r, fb, p, seed);
        lit.Open((new Vector3(rear[rear.Count / 2].middle, 1.5f, d + 0.35f), 1.6f));
        for (int s = 0; s < 2; s++) ChalkParts.Wall(r, new ChalkFace(false, s == 0 ? 0f : w, s == 0 ? -1 : 1), 0f, d, 0f, up, Array.Empty<ChalkHole>(), ChalkDress.Flint, seed + 3 + s, OldLime);
        Floored(r, Sarsen, T, T, w - T, d - T, 0f, 0.12f, null, false);
        float sx0 = w - T - 3.35f, sx1 = w - T - 0.95f, sz = d - T - 0.5f;
        (float, float, float, float) gap = (sx0 + 0.02f, d - T - 1.02f, sx1 + 0.05f, d - T);
        Floored(r, Oak, 0.02f, 0.02f, w - 0.02f, d - 0.02f, up, 0.14f, gap, true, true, false);
        r.Within = true;
        ChalkParts.Flight(r, new Vector3(sx1 + 0.35f, 0f, sz), new Vector3(sx0, up, sz), 0.9f);
        ChalkParts.Rail(r, new Vector3(sx0, up, d - T - 1.08f), new Vector3(sx1 + 0.05f, up, d - T - 1.08f), 0.95f, Oak);
        OpenLoft(r, w, d, up, top, bays);
        var t = new ChalkParts.Thatch { alongZ = false, a0 = 0f, a1 = d, l0 = 0f, l1 = w, y = top, rise = h.rise, age = 0.35f, over = 0.8f, before = 0.8f, after = 0.8f, hipBefore = 0.62f, hipAfter = 0.62f, hipRun = 1.9f, thick = 0.42f };
        t.Lay(r, seed, true);
        t.Rafters(r, 1.2f, w - 1.2f, 1.5f, up);
        ClothsHung(r, seed, dyes, w, top, door, bays);
        TimberParts.Hang(r, Oak, doorX, T + 0.012f + TimberParts.LeafThick, door.wide, door.high, 0f, 0f, 1, true);
        Entered(r, T, T, w - T, d - T, 2.5f, door, 0f, T, 1.2f);
        r.storeys.Add(lit);
        ChalkRooms.Works(r, dyes, w, d, up, top, (sx0 - 0.9f, d - T - 1.15f, w, d), seed, lit, door);
        ChalkThings.Sign(r, new Vector3(door.Hi + 0.75f, 2.9f, 0f), dyes ? "dye house" : "loom house", 1.2f);
        ChalkParts.Bar(r, Iron, new Vector3(door.Lo - 0.4f, 2.6f, 0f), new Vector3(door.Lo - 0.4f, 2.6f, -0.45f), 0.04f);
        ChalkParts.Lamp(r, new Vector3(door.Lo - 0.4f, 2.6f, -0.45f), 0.25f);
        if (dyes) ChalkParts.Stack(r, new Vector3(0.5f, 0f, d - T - 0.9f), 0.9f, 0.8f, top + h.rise + 0.4f, seed);
        r.Block(SolidShape.Box, White, new Vector3(0f, foot, 0f), new Vector3(w, up, d));
        r.Block(SolidShape.Prism, ChalkParts.Straw, new Vector3(-0.5f, top - 0.2f, -0.6f), new Vector3(w + 0.5f, top + h.rise, d + 0.6f), 90f);
    }

    static void OpenLoft(KitRecipe r, float w, float d, float up, float top, int bays)
    {
        r.Within = false;
        r.Begin(KitPart.Post, Dark);
        int posts = bays + 1;
        for (int k = 0; k < posts; k++)
        {
            float x = Mathf.Lerp(0.14f, w - 0.14f, k / (posts - 1f));
            foreach (float z in new[] { 0.14f, d - 0.14f })
            {
                r.Box(Dark, new Vector3(x - 0.12f, up, z - 0.12f), new Vector3(x + 0.12f, top, z + 0.12f));
                foreach (int s in new[] { -1, 1 })
                    if (x + s * 0.6f > 0f && x + s * 0.6f < w) ChalkParts.Bar(r, Dark, new Vector3(x, top - 0.75f, z), new Vector3(x + s * 0.6f, top - 0.1f, z), 0.1f, SolidShape.Box);
            }
        }
        foreach (float z in new[] { 0.14f, d - 0.14f })
        {
            r.Box(Dark, new Vector3(0f, top - 0.2f, z - 0.14f), new Vector3(w, top, z + 0.14f));
            ChalkParts.Rail(r, new Vector3(0.14f, up, z), new Vector3(w - 0.14f, up, z), 0.95f, Oak, 0.75f);
        }
        foreach (float x in new[] { 0.14f, w - 0.14f })
        {
            r.Box(Dark, new Vector3(x - 0.14f, top - 0.2f, 0f), new Vector3(x + 0.14f, top, d));
            ChalkParts.Rail(r, new Vector3(x, up, 0.14f), new Vector3(x, up, d - 0.14f), 0.95f, Oak, 0.75f);
        }
    }

    static void ClothsHung(KitRecipe r, int seed, bool dyes, float w, float top, ChalkHole door, int bays)
    {
        string[] cloths = dyes ? new[] { ChalkParts.Blue, ChalkParts.PaleBlue, ChalkParts.Gold, ChalkParts.Blue, ChalkParts.Wool, ChalkParts.PaleBlue } : new[] { ChalkParts.Wool, ChalkParts.Linen, ChalkParts.PaleBlue, ChalkParts.Wool, ChalkParts.Blue, ChalkParts.Gold };
        for (int k = 0; k < bays; k++)
        {
            if (k == bays / 2 && !dyes) continue;
            float a = w * (k + 0.16f) / bays, b = w * (k + 0.84f) / bays;
            float drop = dyes ? 2.5f + 1.1f * U(seed, k, 8531) : 1.9f + 1.3f * U(seed, k, 8531);
            bool overDoor = b > door.Lo - 0.2f && a < door.Hi + 0.2f;
            ChalkParts.Cloth(r, cloths[k % cloths.Length], new Vector3(a, top - 0.25f, -0.12f), new Vector3(b, top - 0.25f, -0.12f), overDoor ? Mathf.Min(drop, top - 0.25f - 2.75f) : drop, seed + k, 0.12f);
        }
    }
}

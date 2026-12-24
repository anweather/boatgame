using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The chalk quarter's working and watching buildings: the mould loft beside the slip (a long shed on curved oak crucks, open to the yard below, its upper floor one white board on which the ship's ribs are drawn full size), the open yard sheds (the tar house with its copper, the smithy with its forge), the windmill on its post with a ladder at its tail, and the harbour watch, a banded tower with a stair round its walls to a thatched look-out and its light.
public static class ChalkYardKit
{
    const string White = ChalkParts.White, Flint = ChalkParts.Flint, Sarsen = ChalkParts.Sarsen, Oak = ChalkParts.Oak, Dark = ChalkParts.DarkOak, Grey = ChalkParts.GreyOak, Ash = ChalkParts.Ash, Iron = ChalkParts.Iron;
    public const float LoftUp = 3.3f, MillUp = 3.3f, TowerWall = 0.45f;

    static float U(int seed, int k, int salt) => ChalkParts.U(seed, k, salt);

    static void Boarded(KitRecipe r, ChalkFace f, float a0, float a1, float y0, float y1, IReadOnlyList<ChalkHole> holes, int seed, string look = Grey)
    {
        ChalkParts.Wall(r, f, a0, a1, y0, y1, holes, ChalkDress.Plain, seed, null, look, 0.12f);
        int n = Mathf.Max(1, Mathf.RoundToInt((a1 - a0) / 0.46f));
        for (int k = 0; k < n; k++)
        {
            float a = Mathf.Lerp(a0, a1, (k + 0.5f) / n);
            if (!holes.Any(p => a > p.Lo - 0.14f && a < p.Hi + 0.14f && p.y < y1 && p.y + p.high > y0)) ChalkParts.Patch(r, f, U(seed, k, 8601) < 0.4f ? Oak : U(seed, k, 8602) < 0.4f ? Dark : ChalkParts.Worn, a - 0.14f, a + 0.14f, y0 + 0.05f, y1 - 0.04f, 0.014f);
        }
    }

    public static void LoftOf(KitRecipe r, SettlementBuilding h, float foot)
    {
        int seed = h.seed, bays = 4;
        float w = h.wide, d = h.deep, top = h.eaves;
        var none = Array.Empty<ChalkHole>();
        var fb = new ChalkFace(true, d, 1);
        var f0 = new ChalkFace(true, 0f, -1);
        LoftPosts(r, h, foot, bays, w, d, top);
        ChalkParts.Plinth(r, 0f, d - 0.5f, w, d, foot, 0.7f, seed);
        var rear = Enumerable.Range(0, bays).Select(k => new ChalkHole(w * (k + 0.5f) / bays, 1.2f, 1.6f, 1.2f)).ToList();
        Boarded(r, fb, 0f, w, 0.6f, LoftUp, rear, seed);
        foreach (var p in rear) ChalkParts.Window(r, fb, p, seed, null, true, 0.12f, false);
        for (int s = 0; s < 2; s++)
        {
            var f = new ChalkFace(false, s == 0 ? 0f : w, s == 0 ? -1 : 1);
            Boarded(r, f, 0f, d, 0f, LoftUp, none, seed + s + 2);
            Boarded(r, f, 0f, d, LoftUp, top, none, seed + s + 4);
        }
        var wins = Enumerable.Range(0, bays * 2).Select(k => new ChalkHole(w * (k + 0.5f) / (bays * 2), LoftUp + 0.62f, 1.9f, 0.86f)).ToList();
        foreach (var f in new[] { f0, fb })
        {
            Boarded(r, f, 0f, w, LoftUp - 0.02f, top, wins, seed + 6);
            foreach (var p in wins) ChalkParts.Window(r, f, p, seed, null, true, 0.12f, false);
        }
        LoftFloor(r, h, seed, bays, w, d, top);
    }

    static void LoftFloor(KitRecipe r, SettlementBuilding h, int seed, int bays, float w, float d, float top)
    {
        float sx0 = w - 4.9f, sx1 = w - 1.6f, sz = d - 0.85f;
        (float, float, float, float) gap = (sx0 + 0.55f, d - 1.5f, sx1 - 0.02f, d - 0.14f);
        ChalkFloors.Floored(r, White, 0.14f, 0.14f, w - 0.14f, d - 0.14f, LoftUp, 0.14f, gap, true, true, false);
        ChalkParts.Flight(r, new Vector3(sx0, 0f, sz), new Vector3(sx1, LoftUp, sz), 1.05f);
        r.Within = true;
        ChalkParts.Rail(r, new Vector3(sx0 + 0.55f, LoftUp, d - 1.55f), new Vector3(sx1, LoftUp, d - 1.55f), 0.95f, Oak);
        r.Within = false;
        ChalkFloors.Floored(r, Sarsen, 0.14f, 0f, w - 0.14f, d - 0.14f, 0f, 0.12f, null, false);
        var t = new ChalkParts.Thatch { alongZ = false, a0 = 0f, a1 = d, l0 = 0f, l1 = w, y = top, rise = h.rise, age = 0.62f, over = 0.95f, before = 0.8f, after = 0.8f, hipBefore = 0.5f, hipAfter = 0.5f, hipRun = 2.6f, thick = 0.48f, sag = 0.35f };
        t.Lay(r, seed, true, 0.8f);
        t.Rafters(r, 1.4f, w - 1.4f, w / bays / 2f, LoftUp);
        ChalkParts.Gable(r, t, new ChalkFace(false, 0f, -1), Grey, null, 0.12f);
        ChalkParts.Gable(r, t, new ChalkFace(false, w, 1), Grey, null, 0.12f);
        float bay = w / bays, mid = bay * 1.5f;
        r.Door(mid, bay - 0.8f, LoftUp - 0.6f, 0f, 0f);
        r.Threshold(new Vector3(mid - 1.4f, 0f, 0f), new Vector3(mid + 1.4f, 2.2f, 1.2f), 0f);
        r.Room(new Vector3(1f, 0f, 1f), new Vector3(w - 1f, 2.2f, d - 2f), false);
        var low = new KitStorey { lo = new Vector3(0.14f, 0f, 0.1f), hi = new Vector3(w - 0.14f, LoftUp - 0.15f, d - 0.14f), faces = true, doors = { new Vector3(mid, 1.4f, -1f), new Vector3(w - mid, 1.4f, -1f) } };
        for (int k = 0; k < 4; k++) low.Open((new Vector3(w * (k + 0.5f) / 4f, 1.7f, k < 2 ? -0.7f : -0.7f), 3.6f));
        var up = new KitStorey { lo = new Vector3(0.14f, LoftUp, 0.14f), hi = new Vector3(w - 0.14f, top + h.rise, d - 0.14f), faces = true, doors = { new Vector3(w * 0.25f, LoftUp + 1f, -0.5f), new Vector3(w * 0.75f, LoftUp + 1f, -0.5f) } };
        foreach (var (x, z) in new[] { (0.3f, -0.4f), (0.7f, -0.4f), (0.3f, d + 0.4f), (0.7f, d + 0.4f) }) up.Open((new Vector3(w * x, LoftUp + 1.05f, z), 4.5f));
        r.storeys.Add(low);
        r.storeys.Add(up);
        ChalkRooms.Loft(r, w, d, LoftUp, (sx0 - 1.2f, d - 1.8f, w, d), seed);
        ChalkParts.Lamp(r, new Vector3(bay, LoftUp - 0.5f, -0.35f), 0.25f);
        ChalkParts.Bar(r, Iron, new Vector3(bay, LoftUp - 0.5f, 0.2f), new Vector3(bay, LoftUp - 0.5f, -0.35f), 0.04f);
        ChalkParts.Lamp(r, new Vector3(bay * 3f, LoftUp - 0.5f, -0.35f), 0.25f);
        ChalkParts.Bar(r, Iron, new Vector3(bay * 3f, LoftUp - 0.5f, 0.2f), new Vector3(bay * 3f, LoftUp - 0.5f, -0.35f), 0.04f);
        r.Block(SolidShape.Box, Grey, new Vector3(0f, 0f, 0f), new Vector3(w, top, d));
        r.Block(SolidShape.Prism, ChalkParts.OldStraw, new Vector3(-0.6f, top - 0.2f, -0.7f), new Vector3(w + 0.6f, top + h.rise, d + 0.7f), 90f);
    }

    static void LoftPosts(KitRecipe r, SettlementBuilding h, float foot, int bays, float w, float d, float top)
    {
        r.Begin(KitPart.Footing, Sarsen);
        for (int k = 0; k <= bays; k++)
        {
            float x = Mathf.Lerp(0.3f, w - 0.3f, (float)k / bays);
            foreach (float z in new[] { 0.3f, d - 0.3f })
            {
                r.Box(Sarsen, new Vector3(x - 0.42f, foot, z - 0.42f), new Vector3(x + 0.42f, 0.35f, z + 0.42f));
                r.Box(Dark, new Vector3(x - 0.2f, 0.35f, z - 0.2f), new Vector3(x + 0.2f, top, z + 0.2f));
                foreach (int s in new[] { -1, 1 })
                    if (x + s * 1.3f > 0f && x + s * 1.3f < w) ChalkParts.Slat(r, Oak, new Vector3(x, LoftUp - 1.25f, z), new Vector3(x + s * 1.3f, LoftUp - 0.2f, z), 0.16f, 0.24f, Vector3.forward);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 a = new(x, LoftUp - 1.4f, d * 0.5f + s * (d * 0.5f - 0.35f)), b = new(x, top + h.rise * 0.42f, d * 0.5f + s * d * 0.33f), c = new(x, top + h.rise * 0.93f, d * 0.5f + s * 0.15f);
                Vector3 last = a;
                for (int q = 1; q <= 5; q++)
                {
                    float t0 = q / 5f;
                    var p = Vector3.Lerp(Vector3.Lerp(a, b, t0), Vector3.Lerp(b, c, t0), t0);
                    ChalkParts.Slat(r, Oak, last, p, 0.24f, 0.34f, Vector3.right);
                    last = p;
                }
            }
        }
    }

    public static void ShedOf(KitRecipe r, SettlementBuilding h, float foot)
    {
        int seed = h.seed;
        bool tar = h.household.use == "tar house";
        float w = h.wide, d = h.deep, top = h.eaves, mid = d * 0.5f;
        var none = Array.Empty<ChalkHole>();
        var fb = new ChalkFace(true, d, 1);
        ChalkParts.Plinth(r, 0f, 0f, w, d, foot, -0.02f, seed);
        ChalkParts.Wall(r, fb, 0f, w, 0f, top, none, ChalkDress.Flint, seed, null);
        for (int s = 0; s < 2; s++) ChalkParts.Wall(r, new ChalkFace(false, s == 0 ? 0f : w, s == 0 ? -1 : 1), d * 0.42f, d, 0f, top, none, ChalkDress.Flint, seed + s + 1, null);
        r.Begin(KitPart.Post, Dark);
        foreach (float x in new[] { 0.2f, w * 0.5f, w - 0.2f })
        {
            if (x > 1f && x < w - 1f && tar) continue;
            r.Box(Dark, new Vector3(x - 0.14f, 0f, 0.1f), new Vector3(x + 0.14f, top, 0.38f));
            foreach (int s in new[] { -1, 1 })
                if (x + s * 0.8f > 0f && x + s * 0.8f < w) ChalkParts.Bar(r, Dark, new Vector3(x, top - 0.8f, 0.24f), new Vector3(x + s * 0.8f, top - 0.05f, 0.24f), 0.12f, SolidShape.Box);
        }
        foreach (float z in new[] { 0.24f, d - 0.14f }) r.Box(Dark, new Vector3(-0.3f, top - 0.02f, z - 0.13f), new Vector3(w + 0.3f, top + 0.22f, z + 0.13f));
        r.Begin(KitPart.Plank, Grey);
        const float past = 0.55f;
        float slope = new Vector2(mid + past, h.rise * (mid + past) / mid).magnitude;
        int n = Mathf.RoundToInt((w + 0.9f) / 0.42f);
        for (int s = -1; s <= 1; s += 2)
            for (int k = 0; k < n; k++)
            {
                float x = Mathf.Lerp(-0.45f, w + 0.45f, (k + 0.5f) / n), lift = 0.05f * (k % 2) + 0.03f * U(seed, k, 8603);
                Vector3 low = new(x, top + 0.2f + lift - h.rise * past / mid, mid + s * (mid + past)), up = new(x, top + 0.2f + lift + h.rise, mid + s * 0.03f);
                ChalkParts.Slat(r, U(seed, k * 2 + s, 8604) < 0.45f ? Grey : U(seed, k * 2 + s, 8605) < 0.5f ? ChalkParts.Worn : Dark, low, up, 0.46f, 0.05f, Vector3.up);
            }
        r.Box(Dark, new Vector3(-0.45f, top + h.rise + 0.18f, mid - 0.16f), new Vector3(w + 0.45f, top + h.rise + 0.36f, mid + 0.16f));
        for (int s = 0; s < 2; s++)
        {
            float x = s == 0 ? 0.08f : w - 0.08f;
            r.Add(SolidShape.Prism, Grey, new Vector3(x, top + 0.18f + h.rise * 0.5f, mid), new Vector3(d, h.rise, 0.12f), Quaternion.Euler(0f, 90f, 0f));
        }
        ChalkFloors.Floored(r, Sarsen, 0f, 0f, w, d - 0.26f, 0f, 0.12f, null, false);
        r.Door(w * (tar ? 0.5f : 0.3f), 1.6f, top - 0.4f, 0f, 0f);
        float dx = w * (tar ? 0.5f : 0.3f);
        r.Threshold(new Vector3(dx - 0.6f, 0f, 0f), new Vector3(dx + 0.6f, 2f, 1f), 0f);
        r.Room(new Vector3(dx - 0.6f, 0f, 0.6f), new Vector3(dx + 0.6f, 2f, d * 0.5f), false);
        var lit = new KitStorey { lo = new Vector3(0.1f, 0f, 0.2f), hi = new Vector3(w - 0.1f, top + h.rise, d - 0.2f), faces = true, doors = { new Vector3(dx, 1.3f, -0.6f) }, fireMost = 1f };
        lit.Open((new Vector3(w * 0.25f, 1.5f, -0.4f), 2.4f));
        lit.Open((new Vector3(w * 0.75f, 1.5f, -0.4f), 2.4f));
        r.storeys.Add(lit);
        if (tar) ChalkRooms.Tar(r, w, d, top + h.rise + 1.6f, seed, lit);
        else ChalkRooms.Forge(r, w, d, top + h.rise + 1.2f, seed, lit);
        ChalkParts.Lamp(r, new Vector3(w - 0.2f, top - 0.25f, -0.1f), 0.25f);
        r.Block(SolidShape.Box, Flint, new Vector3(0f, foot, 0f), new Vector3(w, top, d));
        r.Block(SolidShape.Prism, Grey, new Vector3(-0.4f, top, -0.5f), new Vector3(w + 0.4f, top + h.rise, d + 0.5f), 90f);
    }

    public static void MillOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below)
    {
        int seed = h.seed;
        float cx = h.wide * 0.5f, cz = 5.2f, wide = 3.9f, deep = 4.6f, y0 = MillUp - 0.2f, top = y0 + 5.6f, x0 = cx - wide * 0.5f, x1 = cx + wide * 0.5f, z0 = cz - deep * 0.5f, z1 = cz + deep * 0.5f;
        MillPost(r, below, cx, cz);
        r.Begin(KitPart.Floor, Oak);
        r.Box(Oak, new Vector3(x0, y0, z0), new Vector3(x1, MillUp, z1));
        var door = new ChalkHole(cx, MillUp, 1f, 2f, true);
        var f0 = new ChalkFace(true, z0, -1);
        var fb = new ChalkFace(true, z1, 1);
        Boarded(r, f0, x0, x1, y0, top, new[] { door }, seed, White);
        Boarded(r, fb, x0, x1, y0, top, Array.Empty<ChalkHole>(), seed + 1, White);
        for (int s = 0; s < 2; s++)
        {
            var f = new ChalkFace(false, s == 0 ? x0 : x1, s == 0 ? -1 : 1);
            var eye = new[] { new ChalkHole(cz, MillUp + 1.1f, 0.9f, 0.9f) };
            Boarded(r, f, z0, z1, y0, top, eye, seed + 2 + s, White);
            ChalkParts.Window(r, f, eye[0], seed, null, true, 0.12f);
        }
        var t = new ChalkParts.Thatch { alongZ = true, a0 = x0, a1 = x1, l0 = z0, l1 = z1, y = top, rise = 2.9f, over = 0.35f, before = 0.35f, after = 0.35f, thick = 0.3f, hipBefore = 0.3f, hipAfter = 0.3f, hipRun = 0.8f, age = 0.4f };
        t.Lay(r, seed, true);
        ChalkParts.Gable(r, t, f0, White, null, 0.12f);
        ChalkParts.Gable(r, t, fb, White, null, 0.12f);
        float footing = below(new Vector2(cx, 0f));
        ChalkParts.Flight(r, new Vector3(cx, footing, 0.15f), new Vector3(cx, MillUp, z0 - 0.62f), 0.95f);
        r.Begin(KitPart.Floor, Oak);
        r.Box(Oak, new Vector3(cx - 0.8f, MillUp - 0.12f, z0 - 0.66f), new Vector3(cx + 0.8f, MillUp, z0 + 0.02f));
        foreach (float x in new[] { cx - 0.55f, cx + 0.55f }) ChalkParts.Rail(r, new Vector3(x, footing, 0.15f), new Vector3(x, MillUp, z0 - 0.62f), 0.92f, Ash, 1.2f, false);
        ChalkParts.Hung(r, ChalkParts.PaleBlue, door, z0, 0.12f);
        var hub = new Vector3(cx, top - 0.9f, z1 + 0.62f);
        r.Add(SolidShape.Round, Dark, hub, new Vector3(0.6f, 1.4f, 0.6f), Quaternion.Euler(90f, 0f, 0f));
        for (int k = 0; k < 4; k++)
        {
            float a = (28f + 90f * k) * Mathf.Deg2Rad;
            Vector3 way = new(Mathf.Cos(a), Mathf.Sin(a), 0f), off = new(-way.y, way.x, 0f), from = hub + new Vector3(0f, 0f, 0.35f);
            const float reach = 6.9f, sail = 1.75f;
            ChalkParts.Slat(r, Oak, from, from + way * reach, 0.2f, 0.16f, Vector3.forward);
            for (int j = 0; j < 9; j++) ChalkParts.Bar(r, Ash, from + way * (1.5f + j * 0.66f), from + way * (1.5f + j * 0.66f) + off * sail, 0.055f, SolidShape.Box);
            foreach (float o in new[] { sail * 0.5f, sail }) ChalkParts.Bar(r, Ash, from + way * 1.5f + off * o, from + way * 6.8f + off * o, 0.055f, SolidShape.Box);
            var g = new Grown(r);
            ChalkParts.TwoSided(g, 2, 6, (i, j) => from + way * (1.45f + 5.4f * j / 6f) + off * (0.12f + (sail - 0.12f) * i / 2f) + new Vector3(0f, 0f, 0.07f + (i == 1 ? 0.13f : 0f)), k == 2 ? ChalkParts.Linen : ChalkParts.Wool);
        }
        r.Door(cx, door.wide, door.high, z0, MillUp);
        r.Threshold(new Vector3(door.Lo + 0.05f, MillUp, z0), new Vector3(door.Hi - 0.05f, MillUp + 1.95f, z0 + 0.9f), z0);
        r.Room(new Vector3(x0 + 0.5f, MillUp, z0 + 0.9f), new Vector3(x1 - 0.5f, MillUp + 2f, cz), false);
        var lit = new KitStorey { lo = new Vector3(x0 + 0.1f, MillUp, z0 + 0.1f), hi = new Vector3(x1 - 0.1f, top + 2.9f, z1 - 0.1f), faces = true, doors = { new Vector3(cx, MillUp + 1f, z0 - 0.5f) } };
        foreach (int s in new[] { 0, 1 }) lit.Open((new Vector3(s == 0 ? x0 - 0.3f : x1 + 0.3f, MillUp + 1.5f, cz), 1.5f));
        r.storeys.Add(lit);
        ChalkRooms.Mill(r, x0 + 0.14f, x1 - 0.14f, z0 + 0.14f, z1 - 0.14f, MillUp, seed);
        r.Block(SolidShape.Box, White, new Vector3(x0, y0, z0), new Vector3(x1, top, z1));
        r.Block(SolidShape.Prism, ChalkParts.Straw, new Vector3(x0 - 0.3f, top, z0 - 0.3f), new Vector3(x1 + 0.3f, top + 2.9f, z1 + 0.3f));
    }

    static void MillPost(KitRecipe r, Func<Vector2, float> below, float cx, float cz)
    {
        r.Begin(KitPart.Footing, Sarsen);
        foreach (var (a, b) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1) })
        {
            var p = new Vector3(cx + a * 2.4f, 0f, cz + b * 2.4f);
            if (b == -1) p.x += 1.35f;
            float g = below(new Vector2(p.x, p.z)) - 0.5f;
            r.Add(SolidShape.Box, Sarsen, new Vector3(p.x, (g + 0.95f) * 0.5f, p.z), new Vector3(1f, 0.95f - g, 1f), Quaternion.Euler(0f, 6f, 0f));
            ChalkParts.Slat(r, Dark, p + Vector3.up * 1f, new Vector3(cx, MillUp - 0.6f, cz), 0.3f, 0.34f, Vector3.up);
        }
        r.Add(SolidShape.Round, Oak, new Vector3(cx, 1.75f, cz), new Vector3(0.75f, 3.1f, 0.75f), Quaternion.identity);
        ChalkParts.Slat(r, Dark, new Vector3(cx - 2.4f, 1.1f, cz), new Vector3(cx + 2.4f, 1.1f, cz), 0.34f, 0.34f, Vector3.up);
    }

    public static void TowerOf(KitRecipe r, SettlementBuilding h, float foot)
    {
        int seed = h.seed;
        float w = h.wide, up = h.eaves, a0 = TowerWall, a1 = w - TowerWall, turn = 1.08f;
        var door = new ChalkHole(w * 0.6f, 0f, 1.02f, 2.06f, true);
        ChalkParts.Plinth(r, 0f, 0f, w, w, foot, 0.6f, seed, door);
        for (int side = 0; side < 4; side++)
        {
            var f = new ChalkFace(side is 0 or 2, side is 0 or 3 ? 0f : w, side is 0 or 3 ? -1 : 1);
            var holes = new List<ChalkHole>();
            if (side == 0) holes.Add(door);
            holes.Add(new ChalkHole(w * 0.5f, side switch { 1 => 6.7f, 2 => 4.2f, 3 => 2.2f, _ => 9.2f - 2.2f }, 0.55f, 1f));
            ChalkParts.Wall(r, f, 0f, w, 0f, up - 0.2f, holes, ChalkDress.Bands, seed + side, ChalkParts.OldLime, White, TowerWall - 0.1f);
            foreach (var p in holes.Where(p => !p.door)) ChalkParts.Window(r, f, p, seed, null, true, TowerWall);
        }
        ChalkParts.Doorway(r, new ChalkFace(true, 0f, -1), door);
        r.Begin(KitPart.Wall, Sarsen);
        foreach (var f in new[] { new ChalkFace(true, 0f, -1), new ChalkFace(true, w, 1), new ChalkFace(false, 0f, -1), new ChalkFace(false, w, 1) })
        {
            f.Box(r, Sarsen, -0.25f, w + 0.25f, up - 0.2f, up, -TowerWall, 0.25f);
            f.Box(r, White, -0.2f, w + 0.2f, up, up + 0.62f, -0.12f, 0.2f);
            f.Box(r, Sarsen, -0.25f, w + 0.25f, up + 0.62f, up + 0.74f, -0.17f, 0.25f);
        }
        ChalkFloors.Floored(r, Sarsen, a0, a0, a1, a1, 0f, 0.12f, null, false);
        float c0 = a0 + turn, c1 = a1 - turn, each = up / 4f, m0 = a0 + turn * 0.5f, m1 = a1 - turn * 0.5f;
        r.Begin(KitPart.Floor, Oak);
        void Landing(float x, float z, float y) => r.Box(Oak, new Vector3(x - turn * 0.5f, y - 0.12f, z - turn * 0.5f), new Vector3(x + turn * 0.5f, y, z + turn * 0.5f));
        r.Within = true;
        ChalkParts.Flight(r, new Vector3(m0, 0f, c0), new Vector3(m0, each, c1), 1f);
        Landing(m0, m1, each);
        ChalkParts.Flight(r, new Vector3(c0, each, m1), new Vector3(c1, each * 2f, m1), 1f);
        Landing(m1, m1, each * 2f);
        ChalkParts.Flight(r, new Vector3(m1, each * 2f, c1), new Vector3(m1, each * 3f, c0), 1f);
        Landing(m1, m0, each * 3f);
        ChalkParts.Flight(r, new Vector3(c1, each * 3f, m0), new Vector3(c0, up, m0), 1f);
        r.Within = false;
        (float, float, float, float) gap = (c0 + 0.02f, a0, a1, a0 + turn + 0.02f);
        ChalkFloors.Floored(r, Oak, a0 - 0.1f, a0 - 0.1f, a1 + 0.1f, a1 + 0.1f, up, 0.16f, gap, false, true, false);
        ChalkParts.Rail(r, new Vector3(c0 + 0.1f, up, a0 + turn + 0.08f), new Vector3(a1, up, a0 + turn + 0.08f), 0.95f, Oak);
        r.Begin(KitPart.Post, Dark);
        float eave = up + 2.75f;
        foreach (float x in new[] { 0.1f, w - 0.1f }) foreach (float z in new[] { 0.1f, w - 0.1f }) r.Box(Dark, new Vector3(x - 0.13f, up + 0.7f, z - 0.13f), new Vector3(x + 0.13f, eave, z + 0.13f));
        foreach (float z in new[] { 0.1f, w - 0.1f }) r.Box(Dark, new Vector3(0f, eave - 0.2f, z - 0.12f), new Vector3(w, eave, z + 0.12f));
        foreach (float x in new[] { 0.1f, w - 0.1f }) r.Box(Dark, new Vector3(x - 0.12f, eave - 0.2f, 0f), new Vector3(x + 0.12f, eave, w));
        var t = new ChalkParts.Thatch { alongZ = true, a0 = 0f, a1 = w, l0 = 0f, l1 = w, y = eave, rise = h.rise, over = 0.75f, before = 0.75f, after = 0.75f, thick = 0.4f, hipBefore = 0.94f, hipAfter = 0.94f, hipRun = 3.5f, age = 0.4f, sag = 0f };
        t.Lay(r, seed);
        ChalkParts.Bar(r, Iron, new Vector3(w * 0.5f, eave + h.rise, w * 0.5f), new Vector3(w * 0.5f, eave + h.rise + 2f, w * 0.5f), 0.07f);
        ChalkParts.Cloth(r, ChalkParts.Blue, new Vector3(w * 0.5f, eave + h.rise + 1.95f, w * 0.5f), new Vector3(w * 0.5f + 1.7f, eave + h.rise + 1.85f, w * 0.5f + 0.4f), 0.7f, seed, 0.3f);
        ChalkParts.Hung(r, ChalkParts.PaleBlue, door, 0f, TowerWall);
        ChalkFloors.Entered(r, a0, a0, a1, a1, 2.2f, door, 0f, TowerWall, 0.7f);
        var low = new KitStorey { lo = new Vector3(a0, 0f, a0), hi = new Vector3(a1, up - 0.2f, a1), faces = true, doors = { new Vector3(door.middle, 1f, -0.5f), new Vector3(w * 0.5f, up, a0 + 0.6f) } };
        foreach (var p in new[] { new Vector4(w * 0.5f, 7.5f, -0.3f, 1.8f), new Vector4(w + 0.3f, 7.2f, w * 0.5f, 1.8f), new Vector4(w * 0.5f, 4.7f, w + 0.3f, 1.8f), new Vector4(-0.3f, 2.7f, w * 0.5f, 1.8f) }) low.Open((new Vector3(p.x, p.y, p.z), p.w));
        r.storeys.Add(low);
        ChalkRooms.Watch(r, w, up, seed);
        r.Block(SolidShape.Box, White, new Vector3(0f, foot, 0f), new Vector3(w, up + 0.7f, w));
        r.Block(SolidShape.Pyramid, ChalkParts.Straw, new Vector3(-0.7f, eave, -0.7f), new Vector3(w + 0.7f, eave + h.rise, w + 0.7f));
    }
}

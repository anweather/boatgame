using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The cap landing's working buildings beside its lantern works (docs/design/studies/city-from-ground/quarters/cap/town/README.md, the guide docs/design/cities/cap/architecture.md): the dye house (a tuff shed under a shelf roof, its twin flues, cloth over its eaves), the eel smokehouse (a leaning tuff kiln under a tall vented cap, eels on its rails) and the spore mill (a low flesh house under a flat shelf, its tuff hopper tower behind with a hoist, gills drying down its side), each entered by a real door.
public static partial class CapLandingKit
{
    static void Dyers(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        var g = new Grown(r);
        const float high = 2.7f;
        var w = new WallForm { at = new Vector3(h.wide * 0.5f, 0f, h.deep * 0.5f + 0.3f), across = (h.wide - 1.2f) * 0.5f, deep = (h.deep - 1.7f) * 0.5f, square = 4.4f, low = 0f, high = high, thick = 0.32f, number = h.seed, sides = 44, rows = 6, look = CapGrowth.WornTuff, footLook = Tuff, inside = CapGrowth.WornTuff };
        var holes = new List<WallHole> { new() { angle = Front, half = 0.7f, low = 0f, high = 2.3f, frame = Shelf } };
        foreach (float a in new[] { -0.85f, 0.85f, 1.75f, -1.75f })
        {
            holes.Add(new WallHole { angle = Front + a, half = 0.3f, low = 1.2f, high = 1.8f, round = true, frame = Shelf, pane = Lantern });
            r.Glow(SolidShape.Dome, Lantern, CapGrowth.OnWall(w, Front + a, 1.5f, 0.15f), Vector3.one * 0.4f, Quaternion.identity);
        }
        var lit = LitBy(r, w, FloorTop - 0.02f, high);
        DoorLight(lit, w, FloorTop);
        foreach (var o in holes.Where(o => o.angle != Front && o.low < 2f)) DaylitBy(lit, w, o.angle, (o.low + o.high) * 0.5f, o.half * 1.2f, o.pane);
        CapGrowth.Wall(g, w, holes);
        CapGrowth.Stones(r, w, -down, 0f, 0.12f, h.seed);
        for (int row = 0; row < 9; row++)
        {
            float y0 = high * row / 9f, y1 = high * (row + 1) / 9f, y = (y0 + y1) * 0.5f;
            CapGrowth.Stones(r, w, y0, y1, 0.07f, h.seed + row, a => holes.Any(o => Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, o.angle * Mathf.Rad2Deg)) * Mathf.Deg2Rad * w.across < o.half + 0.45f && y > o.low - 0.12f && y < o.high + 0.12f));
        }
        Floored(g, w, FloorTop, Lilac);
        CapGrowth.Plate(g, new Vector3(w.at.x, high + 0.3f, w.at.z - 0.1f), w.across + 0.75f, w.deep + 0.8f, 0.32f, 3.2f, Quaternion.Euler(6f, 0f, -3f), h.seed);
        foreach (var (x, tall, lean) in new[] { (-0.55f, 6.3f, -0.3f), (0.35f, 5.2f, 0.25f) })
        {
            var foot = new Vector3(w.at.x + x * w.across, -down, w.at.z + w.deep + 0.45f);
            g.Tube(new[] { foot, foot + new Vector3(lean * 0.4f, tall * 0.55f, -0.05f), foot + new Vector3(lean, tall, 0f) }, t => 0.62f - 0.3f * t, 11, (_, j) => j % 2 == 0 ? Tuff : CapGrowth.WornTuff, (a, t) => 1f + 0.05f * CapGrowth.Wave(a + 7f * t, h.seed, 2, 5));
            CapGrowth.Cap(g, new CapForm { at = foot + new Vector3(lean, tall + 0.3f, 0f), reach = 0.62f, high = 0.32f, inner = 0.08f, number = h.seed + (int)(tall * 3f), sides = 14, rings = 4, skin = CapGrowth.WornTuff, crown = CityLooks.Soot, rim = Tuff });
            foreach (float a in new[] { 0.6f, 2.7f, 4.8f }) g.Tube(new[] { foot + new Vector3(lean + 0.24f * Mathf.Cos(a), tall - 0.05f, 0.24f * Mathf.Sin(a)), foot + new Vector3(lean + 0.28f * Mathf.Cos(a), tall + 0.32f, 0.28f * Mathf.Sin(a)) }, _ => 0.05f, 4, (_, _) => Tuff);
        }
        string[] looks = { Dye, CityLooks.Madder, CityLooks.Woad, Dye };
        for (int k = 0; k < 4; k++)
        {
            float x = w.at.x + (k < 2 ? -1f : 1f) * (1.55f + 0.95f * (k % 2)), z = w.at.z - w.deep - 0.62f;
            Cloth(g, new Vector3(x - 0.36f, high + 0.12f, z), new Vector3(x + 0.36f, high + 0.12f, z), 1f + 0.35f * U(h.seed, k, 7201), looks[k], h.seed + k);
        }
        foreach (float s in new[] { -1f, 1f }) Lamp(r, g, CapGrowth.OnWall(w, Front + 0.36f * s, 2.55f, 0.55f), 0.4f, 0.2f);
        Steps(r, w.at.x, CapGrowth.OnWall(w, Front, 0.1f).z, 1.4f, ground);
        float back = w.at.z + 0.3f * w.deep;
        Entered(r, w, 1.3f, back);
        foreach (float x in new[] { -0.4f, 0.4f }) lit.stands.Add((x < 0f ? "the work" : "the goods", new Vector3(w.at.x + x, FloorTop, back - 0.35f)));
        lit.small.Add((new Vector3(w.at.x, 1.4f, back + 0.3f), 0.5f, Lantern));
        Furnished(g, r, w, back + 0.4f, h.seed);
        FootCrowd(g, h, w, ground, 4, 0.45f);
    }

    static void Smoke(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        var g = new Grown(r);
        const float high = 4.6f;
        var w = new WallForm { at = new Vector3(h.wide * 0.5f, 0f, h.deep * 0.5f + 0.2f), across = 1.75f, deep = 1.75f, square = 2.1f, low = 0f, high = high, thick = 0.3f, flare = 0.38f, bend = 1.15f, lean = new Vector2(0.35f, 0.1f), number = h.seed, sides = 40, rows = 11, look = CapGrowth.WornTuff, footLook = Tuff, inside = CityLooks.Soot };
        var holes = new List<WallHole> { new() { angle = Front, half = 0.5f, low = 0f, high = 2.2f, frame = Shelf } };
        foreach (float a in new[] { 0.9f, 1.9f, 2.9f, 4f, 5.1f }) holes.Add(new WallHole { angle = Front + a, half = 0.17f, low = 3.3f, high = 3.95f, frame = Shelf, pane = CityLooks.Soot });
        var lit = LitBy(r, w, FloorTop - 0.02f, high);
        DoorLight(lit, w, FloorTop);
        foreach (var o in holes.Where(o => o.angle != Front && o.low < 2f)) DaylitBy(lit, w, o.angle, (o.low + o.high) * 0.5f, o.half * 1.2f, o.pane);
        CapGrowth.Wall(g, w, holes);
        CapGrowth.Stones(r, w, -down, 0.02f, 0.14f, h.seed);
        for (int row = 0; row < 5; row++)
        {
            float y0 = 0.62f * row, y1 = 0.62f * (row + 1), ease = 0.11f - 0.09f * row;
            CapGrowth.Stones(r, w, y0, y0 + 0.3f, ease, h.seed + row, a => Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, Front * Mathf.Rad2Deg)) < 24f || U(h.seed + row, (int)(a * 5f), 7211) < 0.35f);
        }
        Floored(g, w, FloorTop, Lilac);
        var top = w.at + new Vector3(w.lean.x, high, w.lean.y);
        foreach (float a in new[] { 0.3f, 1.4f, 2.4f, 3.5f, 4.5f, 5.6f }) g.Tube(new[] { top + new Vector3(Mathf.Cos(a), -0.15f, Mathf.Sin(a)) * 1.68f - Vector3.up * 0.1f, top + new Vector3(1.5f * Mathf.Cos(a), 0.55f, 1.5f * Mathf.Sin(a)) }, _ => 0.07f, 6, (_, _) => Shelf);
        CapGrowth.Cap(g, new CapForm { at = top + Vector3.up * 0.42f, reach = 2.55f, high = 2.5f, droop = 0.4f, inner = 0.2f, tilt = new Vector2(0.05f, -0.04f), number = h.seed + 5, sides = 34, rings = 12, gills = 44, skin = CityLooks.CapBrown, crown = CityLooks.CapCrown });
        foreach (float s in new[] { -1f, 1f })
        {
            float x0 = w.at.x + s * 2.35f, x1 = w.at.x + s * 3.25f;
            for (int row = 0; row < 2; row++)
            {
                float y = 1.35f + 0.75f * row, z0 = 1.2f, z1 = h.deep - 1f, x = row == 0 ? x1 : x1 - s * 0.2f;
                foreach (float z in new[] { z0, z1 }) if (row == 0) g.Tube(new[] { new Vector3(x, ground(new Vector2(x, z)) - 0.3f, z), new Vector3(x - s * 0.22f, 2.25f, z) }, _ => 0.05f, 6, (_, _) => Shelf);
                g.Tube(new[] { new Vector3(x, y, z0 - 0.15f), new Vector3(x, y, z1 + 0.15f) }, _ => 0.032f, 5, (_, _) => Shelf);
                for (int k = 0; k < 15; k++)
                {
                    float z = Mathf.Lerp(z0 + 0.15f, z1 - 0.15f, k / 14f), long_ = 0.5f + 0.16f * U(h.seed, k + row * 20, 7212);
                    g.Tube(new[] { new Vector3(x, y, z), new Vector3(x + 0.04f * Mathf.Sin(k), y - long_ * 0.5f, z + 0.02f), new Vector3(x, y - long_, z) }, t => 0.036f - 0.022f * t, 5, (_, _) => k % 3 == 0 ? CityLooks.Stockfish : CityLooks.Smoked);
                }
            }
            _ = x0;
        }
        Lamp(r, g, CapGrowth.OnWall(w, Front - 0.5f, 2.5f, 0.4f), 0.35f, 0.21f);
        r.Glow(SolidShape.Dome, Lantern, CapGrowth.OnWall(w, Front, 1.4f, -0.2f), Vector3.one * 0.7f, Quaternion.identity);
        Steps(r, w.at.x, CapGrowth.OnWall(w, Front, 0.1f).z, 1f, ground);
        Entered(r, w, 1f, w.at.z + 0.35f);
        foreach (float x in new[] { -0.3f, 0.3f }) lit.stands.Add((x < 0f ? "the fire's rake" : "the hooks", new Vector3(w.at.x + x, FloorTop, w.at.z)));
        lit.small.Add((CapGrowth.OnWall(w, Front, 1.4f, -0.6f), 0.4f, Lantern));
        FootCrowd(g, h, w, ground, 3, 0.4f);
    }

    static void Mill(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        var g = new Grown(r);
        const float high = 2.7f;
        var w = new WallForm { at = new Vector3(h.wide * 0.5f, 0f, 3.6f), across = (h.wide - 1.3f) * 0.5f, deep = 2.7f, square = 3f, low = 0f, high = high, thick = 0.28f, belly = 0.05f, flare = 0.08f, number = h.seed, sides = 42, rows = 8, look = Flesh, inside = Flesh };
        var holes = new List<WallHole> { new() { angle = Front, half = 0.65f, low = 0f, high = 2.3f, frame = Shelf } };
        foreach (float a in new[] { -0.95f, 0.95f, -1.6f, 1.6f })
        {
            holes.Add(new WallHole { angle = Front + a, half = 0.32f, low = 1.15f, high = 1.79f, round = true, frame = Shelf, pane = Mathf.Abs(a) < 1f ? Lantern : Puff });
            if (Mathf.Abs(a) < 1f) r.Glow(SolidShape.Dome, Lantern, CapGrowth.OnWall(w, Front + a, 1.45f, 0.15f), Vector3.one * 0.45f, Quaternion.identity);
        }
        var lit = LitBy(r, w, FloorTop - 0.02f, high);
        DoorLight(lit, w, FloorTop);
        foreach (var o in holes.Where(o => o.angle != Front && o.low < 2f)) DaylitBy(lit, w, o.angle, (o.low + o.high) * 0.5f, o.half * 1.2f, o.pane);
        CapGrowth.Wall(g, w, holes);
        CapGrowth.Stones(r, w, -down, 0f, 0.12f, h.seed);
        CapGrowth.Stones(r, w, 0f, 0.55f, 0.1f, h.seed + 3, a => Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, Front * Mathf.Rad2Deg)) < 21f);
        Floored(g, w, FloorTop, Lilac);
        CapGrowth.Plate(g, new Vector3(w.at.x, high + 0.24f, w.at.z - 0.1f), w.across + 0.6f, w.deep + 0.55f, 0.36f, 3f, Quaternion.Euler(4f, 0f, 1f), h.seed);
        var t0 = new Vector3(w.at.x + 0.3f, 0f, 7.75f);
        var tower = new WallForm { at = t0, across = 1.35f, deep = 1.3f, square = 2.3f, low = 0f, high = 6.6f, thick = 0f, flare = 0.22f, bend = 1.4f, number = h.seed + 9, sides = 28, rows = 12, look = CapGrowth.WornTuff, footLook = Tuff };
        CapGrowth.Wall(g, tower, new List<WallHole>());
        for (int row = 0; row < 7; row++) CapGrowth.Stones(r, tower, row == 0 ? -down : 0.9f * row, 0.9f * row + 0.28f, 0.1f - 0.035f * row, h.seed + 20 + row, a => row > 0 && U(h.seed + row, (int)(a * 4f), 7221) < 0.4f);
        CapGrowth.Cap(g, new CapForm { at = t0 + Vector3.up * 6.75f, reach = 2.1f, high = 1.35f, droop = 0.35f, inner = 0.2f, tilt = new Vector2(-0.05f, 0.05f), number = h.seed + 21, sides = 30, rings = 10, gills = 40, skin = CityLooks.CapRim, crown = CityLooks.CapSkin });
        var arm = t0 + new Vector3(1.15f, 5.7f, -0.2f);
        g.Tube(new[] { arm, arm + new Vector3(1.3f, 0.35f, -0.1f), arm + new Vector3(1.9f, 0.3f, -0.15f) }, _ => 0.09f, 7, (_, _) => Shelf);
        var hook = arm + new Vector3(1.75f, 0.25f, -0.15f);
        CapGrowth.Rope(g, hook, hook - Vector3.up * 3.1f, 0f, 0.05f, 2);
        CapLandingWorks.Sack(g, hook - Vector3.up * 4f, 0.42f, h.seed, Puff);
        g.Tube(new[] { t0 + new Vector3(0f, 4.4f, -1.2f), t0 + new Vector3(-0.1f, 3.7f, -2.2f), t0 + new Vector3(-0.15f, 3f, -2.9f) }, t => 0.34f - 0.08f * t, 9, (_, j) => j % 2 == 0 ? Shelf : CapGrowth.WornShelf);
        float xr = 0.22f;
        foreach (float z in new[] { 1.6f, 5.8f }) g.Tube(new[] { new Vector3(xr, ground(new Vector2(xr, z)) - 0.3f, z), new Vector3(xr, 2.3f, z) }, _ => 0.05f, 6, (_, _) => Shelf);
        foreach (float y in new[] { 1.35f, 2.2f })
        {
            g.Tube(new[] { new Vector3(xr, y, 1.5f), new Vector3(xr, y, 5.9f) }, _ => 0.03f, 5, (_, _) => Shelf);
            for (int k = 0; k < 17; k++)
            {
                float z = 1.75f + 0.24f * k;
                if (y > 2f && Mathf.Abs(z - w.at.z) < 0.5f) continue;
                float long_ = 0.5f + 0.2f * U(h.seed, k, 7222);
                g.Leaf(2, 3, (i, j) => new Vector3(xr + 0.05f * Mathf.Sin(2f * j + k), y - 0.03f - long_ * j / 3f, z + 0.075f * (i - 1f)), k % 3 == 0 ? CityLooks.CapFoot : CityLooks.CapRim);
            }
        }
        for (int k = 0; k < 4; k++) CapLandingWorks.Sack(g, new Vector3(w.at.x + 1.55f + 0.55f * (k % 2), ground(new Vector2(w.at.x + 1.7f, 0.4f)) + 0.62f * (k / 3), 0.35f + 0.3f * (k / 2)), 0.32f, h.seed + k, Puff);
        Lamp(r, g, CapGrowth.OnWall(w, Front - 0.4f, 2.6f, 0.5f), 0.4f, 0.22f);
        Steps(r, w.at.x, CapGrowth.OnWall(w, Front, 0.1f).z, 1.3f, ground);
        float back = w.at.z + 0.35f * w.deep;
        Entered(r, w, 1.3f, back);
        foreach (float x in new[] { -0.4f, 0.4f }) lit.stands.Add((x < 0f ? "the work" : "the goods", new Vector3(w.at.x + x, FloorTop, back - 0.35f)));
        lit.small.Add((new Vector3(w.at.x, 1.4f, back + 0.3f), 0.5f, Lantern));
        Furnished(g, r, w, back + 0.35f, h.seed);
        FootCrowd(g, h, w, ground, 4, 0.5f);
    }

    static void Floored(Grown g, WallForm w, float y, string look, float inset = 0f)
    {
        g.within = true;
        g.Sheet(28, 1, (i, j) =>
        {
            var p = j == 0 ? CapGrowth.OnWall(w, Round * i / 28f, y, -w.thick * 0.5f - inset) : w.at;
            return new Vector3(p.x, w.at.y + y, p.z);
        }, (_, _) => look, true);
        g.within = false;
    }

    static void Entered(KitRecipe r, WallForm w, float wide, float back, float side = 0f, string leaf = null, float high = LeafHigh)
    {
        float x = w.at.x, face = CapGrowth.OnWall(w, Front, 0.3f).z, plane = Plane(w);
        float half = wide * 0.5f, inner = 0.72f * (w.across - w.thick) - KitRecipe.Body - 0.05f - side, front = plane + (wide < 2f ? KitRecipe.Body + 0.62f * wide : KitRecipe.Body + 0.06f);
        r.Door(x, wide, high, face, FloorTop);
        r.Threshold(new Vector3(x - half + 0.08f, FloorTop, face), new Vector3(x + half - 0.08f, FloorTop + high - 0.06f, front), face);
        r.Room(new Vector3(x - inner, FloorTop, front), new Vector3(x + inner, FloorTop + high, back));
        var lit = LitBy(r, w, FloorTop - 0.02f, w.high);
        DoorLight(lit, w, FloorTop);
        for (int k = 0; k < 40; k++)
        {
            var ring = new[] { 0.3f, 1f, 1.75f }.Select(y => Flat(CapGrowth.OnWall(w, Round * k / 40f, y, -w.thick - 0.12f)));
            lit.outline.Add(ring.OrderBy(q => Vector2.Distance(q, Flat(w.at))).First());
        }
        lit.stands.Add(("inside the door", new Vector3(x, FloorTop, front + 0.1f)));
        lit.stands.Add(("the middle of the floor", new Vector3(x, FloorTop, back - 0.1f)));
        r.Within = true;
        r.Begin(KitPart.Post, Tuff);
        foreach (float s in new[] { -1f, 1f }) r.Add(SolidShape.Round, Tuff, new Vector3(x + s * (half + 0.74f * wide), FloorTop + 0.14f, plane + 0.43f * wide), new Vector3(0.1f, 0.28f, 0.1f), Quaternion.identity);
        r.Within = false;
        TimberParts.Hang(r, leaf ?? Shelf, x, plane, wide - 0.03f, high, FloorTop, face, 1, wide > 1.4f);
    }

    static void Furnished(Grown g, KitRecipe r, WallForm w, float from, int seed)
    {
        g.within = true;
        float x = w.at.x, reach = w.across - w.thick;
        CapGrowth.Little(g, new Vector3(x - 0.45f * reach, 0f, from + 0.35f), 0.72f, 0.42f, seed);
        CapGrowth.Puffball(g, new Vector3(x + 0.1f * reach, 0.2f, from + 0.25f), 0.27f, seed);
        CapGrowth.Puffball(g, new Vector3(x + 0.55f * reach, 0.22f, from + 0.2f), 0.3f, seed + 1);
        CapGrowth.Little(g, new Vector3(x + 0.3f * reach, 0f, from + 0.55f), 1.35f, 0.24f, seed + 2, Lantern);
        r.Glow(SolidShape.Dome, Lantern, new Vector3(x, 1.4f, from), Vector3.one * 0.5f, Quaternion.identity);
        g.within = false;
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);
}

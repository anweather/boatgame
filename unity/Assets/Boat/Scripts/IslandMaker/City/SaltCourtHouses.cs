using System;
using UnityEngine;
using Hole = SaltParts.Hole;
using HoleKind = SaltParts.HoleKind;
using static SaltFloors;

// The white salt city's court house: rooms round a shaded court with its tree, a flat roof with spouts and poles, and a shop's front to the street.
public static class SaltCourtHouses
{
    public const string Inn = "inn", Salter = "salter", Dyer = "dyer", DateSeller = "date seller";

    static Action<KitRecipe> NicheGoods(int seed) => k =>
    {
        switch (seed % 4)
        {
            case 0: SaltParts.Jar(k, V(-0.1f, 0f, 0.1f), 0.24f, 0.42f, Rose, 9, Deep); SaltParts.Jar(k, V(0.13f, 0f, 0.09f), 0.17f, 0.26f, Pillar, 9); break;
            case 1: SaltParts.Lantern(k, V(0f, 0.17f, 0.11f), 0.26f, false); break;
            case 2:
                for (int i = 0; i < 3; i++) k.Add(SolidShape.Smooth, i == 1 ? Pink : Glass, V(-0.15f + 0.15f * i, 0.13f + 0.04f * i, 0.1f), V(0.1f, 0.26f + 0.08f * i, 0.1f), Quaternion.identity);
                break;
            default: SaltParts.Cone(k, V(0f, 0f, 0.11f), 0.2f, 0.4f); k.Add(SolidShape.Dome, Deep, V(0.16f, 0.05f, 0.08f), V(0.12f, 0.1f, 0.12f), Quaternion.identity); break;
        }
    };

    public readonly struct CourtPlan
    {
        public readonly float t, ti, w, d, front, back, court0, court1, passage, stairX, stairFrom, split, kitchen;
        public readonly bool tall, shop, inn;

        public CourtPlan(SettlementBuilding h)
        {
            shop = h.kit == SaltQuarterKit.Shop;
            inn = h.household.use == Inn;
            tall = SaltQuarterKit.Tall(h);
            w = h.wide;
            d = h.deep;
            t = 0.44f;
            ti = 0.32f;
            front = t + (inn ? 4.1f : shop ? 3.5f : 2.9f);
            court0 = front + ti;
            back = d - t - (tall ? 3.8f : 3.4f);
            court1 = back;
            passage = shop ? 0f : 1.5f;
            stairX = w - t - 0.98f;
            stairFrom = back - 3.62f;
            split = Mathf.Clamp(t + (w - 2f * t) * 0.56f, t + 3.4f, w - t - 2.5f);
            float inside = w - 2f * t - passage;
            kitchen = !shop && inside > 6.4f ? w - t - 2.7f : 0f;
        }

        public Vector3 Pool => new(t + (stairX - t) * 0.54f, 0f, (court0 + court1) * 0.5f + 0.1f);

        public Vector3 Tree => new(t + 0.75f, 0f, court1 - 0.95f);
    }

    public static (Vector3 at, float high, float crown)? CourtTree(SettlementBuilding h)
    {
        if (h.kit is not (SaltQuarterKit.House or SaltQuarterKit.Shop)) return null;
        var c = new CourtPlan(h);
        if (c.court1 - c.court0 < 4.4f) return null;
        return (c.Tree, 3.6f + 1.8f * U(h.seed, 3, 8209), 2.5f + 0.7f * U(h.seed, 4, 8211));
    }

    public static void CourtHouse(KitRecipe r, SettlementBuilding h)
    {
        var c = new CourtPlan(h);
        int seed = h.seed;
        float w = c.w, d = c.d, t = c.t, ti = c.ti, low = -Under, front = c.front, back = c.back, top = SaltQuarterKit.Roof + 0.82f, upper = SaltQuarterKit.Roof + 2.75f, door = t + 0.76f;
        bool rich = h.household.standing == Standing.High, brine = h.lean;
        string dado = (seed % 3) switch { 0 => Rose, 1 => Old, _ => Block };

        var face = Form(seed, t);
        StreetOpenings(c, w, t, door, face);
        SaltWalls.Wall(r, V(0f, 0f, 0f), V(w, 0f, 0f), low, top, Vector3.back, face);
        for (int side = 0; side < 2; side++)
        {
            float x = side == 0 ? 0f : w;
            var o = side == 0 ? Vector3.left : Vector3.right;
            var wall = Form(seed + 11 + side, t);
            float rear = c.tall ? upper + 0.7f : top;
            if (c.tall)
            {
                SaltWalls.Wall(r, V(x, 0f, 0f), V(x, 0f, back), low, top, o, wall);
                SaltWalls.Wall(r, V(x, 0f, back), V(x, 0f, d), low, rear, o, Form(seed + 13 + side, t).With(new Hole((d - back) * 0.62f, SaltQuarterKit.Roof + 1.0f, 0.44f, 0.8f, 0.46f, HoleKind.Pane)));
            }
            else SaltWalls.Wall(r, V(x, 0f, 0f), V(x, 0f, d), low, top, o, wall);
        }
        var rearWall = Form(seed + 17, t);
        if (brine) rearWall.stain = 1.1f;
        rearWall.With(new Hole(c.split + (w - c.split) * 0.45f, 1.35f, 0.62f, 1.0f, 0.55f, HoleKind.Pane), new Hole(t + (c.split - t) * 0.68f, 1.5f, 0.5f, 0.9f, 0.5f, HoleKind.Pane));
        float nook = t + (c.split - t) * 0.44f;
        rearWall.With(new Hole(nook, 1.15f, 0.62f, 0.95f, 0.5f, HoleKind.Niche), new Hole(c.split - 0.45f, 1.15f, 0.5f, 0.8f, 0.4f, HoleKind.Niche));
        if (c.tall) rearWall.With(new Hole(w * 0.52f, SaltQuarterKit.Roof + 0.95f, 0.95f, 1.35f, 0.7f, HoleKind.Pane), new Hole(w * 0.78f, SaltQuarterKit.Roof + 1.1f, 0.5f, 0.9f, 0.5f, HoleKind.Pane));
        SaltWalls.Wall(r, V(0f, 0f, d), V(w, 0f, d), low, c.tall ? upper + 0.7f : top, Vector3.forward, rearWall);

        float work0 = t + (c.shop ? 0f : c.passage + 0.25f), work1 = c.kitchen > 0f ? c.kitchen - 0.13f : w - t;
        foreach (var (x, k) in new[] { (nook, 0), (c.split - 0.45f, 1) }) SaltThings.Put(r, "in a niche", x, 1.15f, d - t + 0.02f, 0f, NicheGoods(seed + k));
        var inner = Form(seed + 19, ti);
        inner.crust = 0f;
        inner.capped = false;
        var gate = new Hole(door, 0f, 1.16f, 2.45f, 1.5f);
        inner.With(gate);
        float workDoor = c.shop ? 0f : Mathf.Clamp((work0 + work1) * 0.5f, work0 + 0.7f, Mathf.Min(work1, c.stairX) - 0.65f);
        if (!c.shop) inner.With(new Hole(workDoor, 0f, 0.98f, 2.3f, 1.5f));
        else inner.With(new Hole((t + c.stairX) * 0.62f, 1.05f, 1.3f, 1.25f, 0.5f));
        float cookDoor = Mathf.Min(c.kitchen + 0.75f, c.stairX - 0.62f);
        if (c.kitchen > 0f) cookDoor = c.kitchen + 0.6f;
        if (c.kitchen > 0f) inner.With(new Hole(cookDoor, 0f, 0.94f, 2.3f, 1.5f));
        SaltWalls.Wall(r, V(t - 0.01f, 0f, c.court0), V(w - t + 0.01f, 0f, c.court0), 0f, SaltQuarterKit.Ceiling, Vector3.forward, inner);
        var rim = new SaltWalling { seed = seed + 21, thick = 0.24f, crust = 0f };
        SaltWalls.Wall(r, V(t - 0.01f, 0f, c.court0 + 0.06f), V(w - t + 0.01f, 0f, c.court0 + 0.06f), SaltQuarterKit.Ceiling, SaltQuarterKit.Roof + 0.42f, Vector3.forward, rim);
        void Across(float x, float z0, float z1, float high, params Hole[] holes)
        {
            var f = new SaltWalling { seed = seed + (int)(x * 10f), thick = 0.25f, crust = 0f, batter = 0f, capped = false, ends = false };
            SaltWalls.Wall(r, V(x, 0f, z0), V(x, 0f, z1), 0f, high, Vector3.left, f.With(holes));
        }
        if (!c.shop) Across(t + c.passage, t - 0.01f, front + 0.01f, SaltQuarterKit.Ceiling);
        if (c.kitchen > 0f) Across(c.kitchen - 0.13f, t - 0.01f, front + 0.01f, SaltQuarterKit.Ceiling);
        Slab(r, t - 0.02f, t - 0.02f, w - t + 0.02f, c.court0, SaltQuarterKit.Ceiling, SaltQuarterKit.Roof, Sand);
        Joists(r, t, w - t, t, front, SaltQuarterKit.Ceiling, false, seed);

        float arch = Mathf.Min(c.split - t - 0.7f, 3.5f);
        var great = Form(seed + 23, ti);
        great.crust = 0f;
        great.capped = false;
        great.With(new Hole((t + c.split) * 0.5f, 0f, arch, 2.78f, 1.25f), new Hole((c.split + 0.25f + c.stairX) * 0.5f + 0.02f, 1.1f, 0.5f, 1.05f, 0.6f, HoleKind.Pane));
        SaltWalls.Wall(r, V(t - 0.01f, 0f, back), V(w - t + 0.01f, 0f, back), 0f, SaltQuarterKit.Ceiling, Vector3.back, great);
        Across(c.split, back + ti - 0.01f, d - t + 0.01f, SaltQuarterKit.Ceiling, new Hole(0.72f, 0f, 0.92f, 2.2f, 1.45f));
        float towerWide = rich ? 2.35f : 2.05f, tx = t + towerWide * 0.5f - 0.1f, tz = d - t - towerWide * 0.5f + 0.1f, in_ = towerWide * 0.5f - 0.26f;
        var shaft = (tx - in_, tz - in_, tx + in_, tz + in_);
        Slab(r, t - 0.02f, back - 0.02f, w - t + 0.02f, d - t + 0.02f, SaltQuarterKit.Ceiling, SaltQuarterKit.Roof, Sand, shaft);
        Joists(r, t, w - t, back + ti, tz - in_ - 0.05f, SaltQuarterKit.Ceiling, false, seed + 3);
        float high = Mathf.Max(h.rise, c.tall ? upper + 3.6f : SaltQuarterKit.Roof + 4.6f);
        SaltWalls.WindTower(r, tx, tz, towerWide, SaltQuarterKit.Roof, high, seed);
        if (c.inn) SaltWalls.WindTower(r, w - tx, tz, towerWide, upper, high - 1.6f, seed + 1, false);

        SaltParts.Stairs(r, V(c.stairX + 0.49f, 0f, c.stairFrom), Vector3.forward, 0.98f, SaltQuarterKit.Roof, back - c.stairFrom);
        r.Begin(KitPart.Wall, Pillar);
        SaltParts.Slat(r, Pillar, V(c.stairX - 0.06f, 0.35f, c.stairFrom), V(c.stairX - 0.06f, SaltQuarterKit.Roof + 0.35f, back), 0.13f, 0.34f, Vector3.right);

        if (c.tall)
        {
            float set = back + 1.12f, roof = upper;
            var lip = new SaltWalling { seed = seed + 27, thick = 0.18f, crust = 0f, batter = 0f };
            SaltWalls.Wall(r, V(t, 0f, back - 0.02f), V(c.stairX - 0.02f, 0f, back - 0.02f), SaltQuarterKit.Roof, SaltQuarterKit.Roof + 0.85f, Vector3.back, lip);
            var f = new SaltWalling { seed = seed + 29, thick = 0.28f, crust = 0f };
            f.With(new Hole(w * 0.62f - t, SaltQuarterKit.Roof, 0.98f, 2.25f, 1.5f), new Hole(w * 0.37f - t, SaltQuarterKit.Roof + 0.8f, 0.85f, 1.3f, 0.7f, HoleKind.Pane));
            SaltWalls.Wall(r, V(t - 0.01f, 0f, set), V(w - t + 0.01f, 0f, set), SaltQuarterKit.Roof, roof + 0.5f, Vector3.back, f);
            Slab(r, t - 0.02f, set + 0.1f, w - t + 0.02f, d - t + 0.02f, roof - 0.26f, roof, Sand);
            Joists(r, t, w - t, set + 0.28f, d - t, roof - 0.26f, false, seed + 5);
            r.Room(V(t + 0.3f, SaltQuarterKit.Roof, set + 0.6f), V(w - t - 0.3f, SaltQuarterKit.Roof + 2f, d - t - 0.3f));
            r.Threshold(V(w * 0.62f - 0.3f, SaltQuarterKit.Roof, set - 0.4f), V(w * 0.62f + 0.3f, SaltQuarterKit.Roof + 2f, set + 0.65f), set);
        }
        else
        {
            var lip = new SaltWalling { seed = seed + 27, thick = 0.2f, crust = 0f, batter = 0f };
            SaltWalls.Wall(r, V(t, 0f, back), V(c.stairX - 0.02f, 0f, back), SaltQuarterKit.Roof, SaltQuarterKit.Roof + 0.72f, Vector3.back, lip);
        }

        Slab(r, 0.05f, 0.05f, w - 0.05f, d - 0.05f, low, 0f, Sand);
        Paved(r, t, c.court0, w - t, c.court1, 0f, seed, Sand, Old);
        Paved(r, t, t * 0.2f, c.shop ? w - t : t + c.passage, front + ti, 0f, seed + 2, Old, Sand, 0.8f);
        Courtyard(r, h, c, seed);
        SaltRooms.Furnish(r, h, c, work0, work1, workDoor, cookDoor, dado);

        float wide = 1.04f;
        if (!c.shop)
        {
            StreetDoor(r, c, t, front, door, dado, wide);
            r.Box(Old, V(door - 0.75f, low - 0.1f, -0.42f), V(door + 0.75f, -0.02f, 0.02f));
        }
        else
        {
            float each = (w - 1.2f) / (c.inn ? 3 : 2);
            r.Door(0.6f + each * 0.5f, each - 0.75f, 2.4f, 0f, 0f);
            r.Threshold(V(0.6f + each * 0.5f - 0.5f, 0f, 0f), V(0.6f + each * 0.5f + 0.5f, 2.2f, t + 0.45f), 0f);
            r.Box(Old, V(0.3f, low - 0.1f, -0.5f), V(w - 0.3f, -0.03f, 0.02f));
            ShopFront(r, h, c, seed);
        }
        r.Room(V(t + 0.3f, 0f, c.court0 + 0.1f), V(c.stairX - 0.3f, 2f, c.court1 - 0.1f), false);
        r.Room(V(t + 0.3f, 0f, back + ti + 0.1f), V(c.split - 0.3f, 2f, d - t - 0.3f));
        r.Block(SolidShape.Box, Block, V(0f, 0f, 0f), V(w, SaltQuarterKit.Roof, front));
        r.Block(SolidShape.Box, Block, V(0f, 0f, back), V(w, c.tall ? upper : SaltQuarterKit.Roof, d));
        if (r.block.Count > 0) r.Block(SolidShape.Box, Block, V(tx - towerWide * 0.5f, SaltQuarterKit.Roof, tz - towerWide * 0.5f), V(tx + towerWide * 0.5f, high, tz + towerWide * 0.5f));
        if (U(seed, 6, 8213) < 0.6f || rich) SpoutsAndPoles(r, w, seed);
    }

    static void StreetOpenings(CourtPlan c, float w, float t, float door, SaltWalling face)
    {
        face.stain = 0f;
        if (c.shop)
        {
            int arches = c.inn ? 3 : 2;
            float each = (w - 1.2f) / arches;
            for (int k = 0; k < arches; k++) face.With(new Hole(0.6f + each * (k + 0.5f), 0f, each - 0.75f, c.inn ? 2.85f : 2.75f, 1.35f));
        }
        else
        {
            face.With(new Hole(door, 0f, 1.04f, 2.5f, 1.98f));
            int panes = w > 11f ? 3 : 2;
            for (int k = 0; k < panes; k++) face.With(new Hole(Mathf.Lerp(t + 3f, w - 1.3f, panes == 1 ? 0.5f : (float)k / (panes - 1)), 1.95f + 0.25f * (k % 2), 0.42f, 0.78f, 0.45f, HoleKind.Pane));
        }
    }

    static void StreetDoor(KitRecipe r, CourtPlan c, float t, float front, float door, string dado, float wide)
    {
        r.Door(door, wide, 2.05f, 0f, 0f);
        r.Threshold(V(door - 0.36f, 0f, 0f), V(door + 0.36f, 2.2f, t + 1.42f), 0f);
        r.Begin(KitPart.Panel, dado);
        foreach (float x in new[] { t + 0.055f, t + c.passage - 0.055f })
        {
            r.Box(dado, V(x - 0.055f, 0f, t + 0.02f), V(x + 0.055f, 0.92f, front));
            r.Box(Deep, V(x - 0.065f, 0.92f, t + 0.02f), V(x + 0.065f, 0.98f, front));
        }
        Leaf(r, door, wide, 1.94f, t);
        SaltParts.BlueTile(r, V(door + 0.95f, 1.5f, -0.05f), Vector3.back, 0.3f);
        r.Room(V(t + 0.3f, 0f, t + 1.42f), V(t + c.passage - 0.3f, 2f, front - 0.1f));
        r.Begin(KitPart.Stair, Old);
    }

    static void SpoutsAndPoles(KitRecipe r, float w, int seed)
    {
        r.Begin(KitPart.Beam, Grey);
        for (float x = 1.1f + U(seed, 1, 8215); x < w - 0.8f; x += 1.9f + 0.8f * U(seed, (int)(x * 3f), 8217)) SaltParts.Bar(r, Grey, V(x, SaltQuarterKit.Roof - 0.16f, 0.3f), V(x, SaltQuarterKit.Roof - 0.2f, -0.42f), 0.12f);
    }

    static void Courtyard(KitRecipe r, SettlementBuilding h, CourtPlan c, int seed)
    {
        var p = c.Pool;
        float a = 0.85f + 0.15f * U(seed, 7, 8219), b = 0.62f + 0.2f * U(seed, 8, 8221), kerb = 0.34f;
        r.Begin(KitPart.Tub, Blue);
        foreach (var (x0, z0, x1, z1) in new[] { (-a, -b, a, -b + 0.2f), (-a, b - 0.2f, a, b), (-a, -b + 0.2f, -a + 0.2f, b - 0.2f), (a - 0.2f, -b + 0.2f, a, b - 0.2f) })
        {
            r.Box(Pillar, p + V(x0, 0f, z0), p + V(x1, kerb - 0.04f, z1));
            r.Box(Blue, p + V(x0 - 0.015f, kerb - 0.13f, z0 - 0.015f), p + V(x1 + 0.015f, kerb, z1 + 0.015f));
        }
        var s = new SaltParts.Shape(r);
        s.Face(SaltParts.Sweet, Vector3.up, p + V(-a + 0.18f, kerb - 0.09f, -b + 0.18f), p + V(a - 0.18f, kerb - 0.09f, -b + 0.18f), p + V(a - 0.18f, kerb - 0.09f, b - 0.18f), p + V(-a + 0.18f, kerb - 0.09f, b - 0.18f));
        if (CourtTree(h) is { } tree)
        {
            r.Begin(KitPart.Tub, Old);
            foreach (var (x0, z0, x1, z1) in new[] { (-0.62f, -0.62f, 0.62f, -0.5f), (-0.62f, 0.5f, 0.62f, 0.62f), (-0.62f, -0.5f, -0.5f, 0.5f), (0.5f, -0.5f, 0.62f, 0.5f) }) r.Box(Old, tree.at + V(x0, 0f, z0), tree.at + V(x1, 0.24f, z1));
            r.Box(CityLooks.EarthFloor, tree.at + V(-0.5f, 0f, -0.5f), tree.at + V(0.5f, 0.17f, 0.5f));
        }
        if (h.household.use == Dyer)
        {
            r.Begin(KitPart.Tub, Old);
            for (int k = 0; k < 3; k++)
            {
                var at = V(c.t + 0.85f + 1.75f * k, 0f, c.court1 + 0.9f - 1.75f + 0.1f * k);
                if (k == 0) continue;
                r.Add(SolidShape.Smooth, Old, at + Vector3.up * 0.42f, V(1.3f, 0.84f, 1.3f), Quaternion.identity);
                r.Add(SolidShape.Smooth, k == 1 ? Deep : Pink, at + Vector3.up * 0.845f, V(1.12f, 0.02f, 1.12f), Quaternion.identity);
            }
            for (int k = 0; k < 4; k++) SaltParts.Washing(r, V(c.t, 5.2f + 0.2f * (k % 2), c.court0 + 0.6f + 1.1f * k), V(c.w - c.t, 5.4f, c.court0 + 0.5f + 1.1f * k), seed + k, Pink, Deep, Rose);
        }
        float jx = c.stairX - 0.42f, jz = c.stairFrom + 2.2f;
        for (int k = 0; k < 2 + seed % 2; k++) SaltParts.Jar(r, V(jx - 0.05f * k, 0f, jz + 0.62f * k), 0.5f - 0.08f * k, 0.72f - 0.14f * k, k == 1 ? Old : Rose, 10, k == 0 ? Blue : null);
        SaltParts.Lantern(r, V(c.t + 0.32f, 2.1f, c.court1 - 0.02f - 0.2f), 0.3f, true);
        if (U(seed, 9, 8223) < 0.62f)
        {
            float z0 = c.court0 + 0.05f, z1 = z0 + 1.5f;
            r.Begin(KitPart.Beam, Palm);
            foreach (float z in new[] { z0 + 0.1f, z1 }) SaltParts.Bar(r, Palm, V(c.t, 2.92f, z), V(c.w - c.t, 2.92f, z), 0.09f);
            SaltParts.Matting(r, V(c.t + 0.1f, 2.99f, z0), c.stairX - c.t - 0.4f, z1 - z0, true, seed);
        }
        else SaltParts.Washing(r, V(c.t, 3.95f, c.court0 + 0.9f), V(c.w - c.t, 4.05f, c.court0 + 1.2f), seed, Pink, CityLooks.Linen, Bush, Deep);
    }

    static void ShopFront(KitRecipe r, SettlementBuilding h, CourtPlan c, int seed)
    {
        float w = c.w, y = 2.95f, out_ = c.inn ? 3.1f : 2.5f;
        r.Begin(KitPart.Post, Palm);
        int posts = c.inn ? 4 : 3;
        for (int k = 0; k < posts; k++)
        {
            float x = Mathf.Lerp(0.25f, w - 0.25f, k / (posts - 1f));
            SaltParts.Bar(r, Palm, V(x, -Under - 0.1f, -out_), V(x, y - 0.35f, -out_), 0.11f);
        }
        SaltParts.Bar(r, Palm, V(0f, y - 0.36f, -out_), V(w, y - 0.36f, -out_), 0.09f);
        for (int k = 0; k < posts - 1; k++)
        {
            float a = Mathf.Lerp(0.2f, w - 0.2f, k / (posts - 1f)), b = Mathf.Lerp(0.2f, w - 0.2f, (k + 1f) / (posts - 1f));
            SaltParts.Awning(r, V(a, y + 0.15f, 0.02f), V(b, y + 0.15f, 0.02f), V(b, y - 0.36f, -out_), V(a, y - 0.36f, -out_), (k + seed) % 2 == 0 ? Pink : Deep, 0.28f, seed + k, (k + seed) % 3 == 0 ? CityLooks.Linen : null);
        }
        var hook = V(w * 0.5f, 2.55f, -0.12f);
        r.sign = h.household.use switch { Inn => "tankard", Salter => "barrel", Dyer => "cloth", DateSeller => "palm", _ => "glass" };
        r.Begin(KitPart.Panel, Grey);
        r.Box(CityLooks.WhiteBoard, hook + V(-0.6f, -0.22f, -0.05f), hook + V(0.6f, 0.2f, 0f));
        for (int k = 0; k < 5; k++) r.Box(Deep, hook + V(-0.46f + 0.2f * k, -0.1f, -0.065f), hook + V(-0.33f + 0.2f * k, 0.08f + 0.05f * (k % 2), -0.05f));
        SaltParts.Lantern(r, V(0.6f + (w - 1.2f) / (c.inn ? 3 : 2), 2.35f, -0.32f), 0.34f, true);
        SaltParts.Lantern(r, V(0.32f, 2.35f, -0.32f), 0.34f, true);
    }
}

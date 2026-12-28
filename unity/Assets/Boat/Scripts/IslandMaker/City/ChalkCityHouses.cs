using UnityEngine;
using static ChalkCityParts;
using static ChalkKit;

// The chalk city's homes and great houses: the flint house, the lean-to cottage, the wool hall with its chalk bands and white horse, the market house on its posts, and the inn.
public static class ChalkCityHouses
{
    public const float WoolHallWalls = 6f, WoolHallBand = 1.6f, BandHigh = 0.3f, BandProud = 0.04f;

    public static void FlintHouse(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f, bd = Mathf.Min(r.depth - Inset * 2f, v.extra == 1 ? 9f : 10.5f);
        float high = v.tall == 1 ? KitBuildings.Storey * 2f : KitBuildings.Storey + 0.9f;
        float door = Beside(v.DoorAt(0f, w, KitBuildings.DoorWide), w);
        var front = KitBuildings.Front(r, w, door, 2, 0.9f, v.tall == 1 ? KitBuildings.Storey + 0.7f : -1f);
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, bd, high, Thick, Plinth, front);
        r.Door(Inset + door, KitBuildings.DoorWide, KitBuildings.DoorHigh, Inset);
        if (v.tall == 1) KitParts.Beam(r, Oak, new Vector3(Inset + 0.1f, KitBuildings.Storey, Inset + 0.15f), new Vector3(Inset + w - 0.1f, KitBuildings.Storey, Inset + 0.15f), 0.25f, false);
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(Inset - BandProud, high - BandHigh * 0.5f, Inset - BandProud), new Vector3(Inset + w + BandProud, high + BandHigh * 0.5f, Inset + 0.1f));
        float rise = w * (0.75f + 0.08f * v.age);
        StrawRoof(r, Flint, new Vector3(Inset - 0.2f, high, Inset - 0.2f), w + 0.4f, bd + 0.4f, rise, true, 0.2f, 0.2f);
        float chimney = Inset + (v.door == 2 ? 0.6f : w - 0.6f);
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(chimney - 0.35f, 0f, Inset + bd * 0.5f - 0.45f), new Vector3(chimney + 0.35f, high + rise * 0.6f + 0.6f, Inset + bd * 0.5f + 0.45f));
        if (v.extra == 1)
        {
            float z0 = Inset + bd, ld = Mathf.Min(2.6f, r.depth - z0 - Inset);
            if (ld > 1.2f)
            {
                KitBuildings.Shell(r, Flint, null, Sarsen, Inset + 0.6f, z0, w - 1.2f, ld, 2.2f, 0.35f, 0.3f, null);
                StrawRoof(r, Flint, new Vector3(Inset + 0.5f, 2.2f, z0), w - 1f, ld, 1.2f, false, 0f, 0.1f);
            }
        }
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + bd));
        r.Block(SolidShape.Prism, RoofStraw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, Inset + bd + 0.2f));
    }

    public static void WoolHall(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = WoolHallWalls;
        float door = w * 0.5f, doorWide = 3.2f;
        var front = new[] { new KitOpening(door - doorWide * 0.5f, doorWide, 4f), new KitOpening(1.2f, 1f, 1.6f, 4.4f), new KitOpening(w - 2.2f, 1f, 1.6f, 4.4f) };
        var sides = new System.Collections.Generic.List<KitOpening>();
        for (float z = 2f; z < d - 3f; z += 4f) sides.Add(new KitOpening(z, 1.1f, 3f, 1.9f));
        var side = sides.ToArray();
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, d, high, 0.6f, Plinth, front, null, side, side);
        ChalkBands(r, new Vector3(Inset, r.floor, Inset), true, w, high, front, -1f);
        ChalkBands(r, new Vector3(Inset, r.floor, Inset + d - 0.6f), true, w, high, new KitOpening[0], 1f);
        ChalkBands(r, new Vector3(Inset, r.floor, Inset + 0.6f), false, d - 1.2f, high, side, -1f);
        ChalkBands(r, new Vector3(Inset + w - 0.6f, r.floor, Inset + 0.6f), false, d - 1.2f, high, side, 1f);
        r.Door(Inset + door, doorWide, 4f, Inset);
        WhiteHorse(r, new Vector3(Inset + door, r.floor + 4.5f, Inset));
        float rise = w * (0.75f + 0.08f * v.age);
        StrawRoof(r, Flint, new Vector3(Inset - 0.2f, high, Inset - 0.2f), w + 0.4f, d + 0.4f, rise, true, 0.2f, 0.2f);
        KitParts.Tower(r, Oak, Oak, new Vector3(Inset + w * 0.5f, high + rise - 0.9f, Inset + d * 0.5f), 2.4f, 3.6f, 3f, TowerHead.Slats, 1.8f);
        KitBuildings.Inner(r, Chalk, Chalk, Inset, Inset, w, d, 0.6f, high);
        for (float z = 4f; z < d - 2f; z += 4f)
        {
            KitParts.Post(r, Oak, new Vector3(Inset + w * 0.3f, 0f, Inset + z), high, 0.35f);
            KitParts.Post(r, Oak, new Vector3(Inset + w * 0.7f, 0f, Inset + z), high, 0.35f);
        }
        var stall = KitBuildings.Furniture(Id, "wool stall");
        var chest = KitBuildings.Furniture(Id, "oak chest");
        for (float z = 5.5f; z < d - 4f; z += 4f)
        {
            r.Place(stall, Inset + 1.6f, Inset + z, 90f);
            r.Place(stall, Inset + w - 1.6f, Inset + z, 270f);
        }
        r.Place(chest, Inset + w * 0.5f, Inset + d - 1.2f, 180f);
        r.Place(KitBuildings.Furniture(Id, "oak settle"), Inset + w * 0.5f - 1.6f, Inset + d - 1.3f, 180f);
        r.Place(KitBuildings.Furniture(Id, "chalk cresset"), Inset + w * 0.5f + 1.4f, Inset + d - 1.2f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + d));
        r.Block(SolidShape.Prism, RoofStraw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, Inset + d + 0.2f));
    }

    static float Beside(float door, float wall) => Mathf.Clamp(door, KitParts.CornerLong + KitBuildings.DoorWide * 0.5f + 0.06f, wall - KitParts.CornerLong - KitBuildings.DoorWide * 0.5f - 0.06f);

    static void ChalkBands(KitRecipe r, Vector3 lo, bool alongX, float length, float high, KitOpening[] openings, float outward)
    {
        Vector3 a = alongX ? Vector3.right : Vector3.forward, n = alongX ? Vector3.forward : Vector3.right;
        var from = lo + n * (outward < 0f ? -BandProud : 0f);
        for (float y = WoolHallBand; y < high - 0.5f; y += WoolHallBand)
        {
            float x = 0f;
            var cuts = new System.Collections.Generic.List<KitOpening>();
            foreach (var o in openings)
            {
                float bottom = o.IsDoor ? 0f : o.sill;
                if (bottom < y + BandHigh && bottom + o.high > y) cuts.Add(o);
            }
            cuts.Sort((p, q) => p.at.CompareTo(q.at));
            foreach (var o in cuts)
            {
                if (o.at - x > 0.05f) KitParts.Wall(r, Chalk, null, null, from + a * x + Vector3.up * y, alongX, o.at - x, BandHigh, 0.6f + BandProud, 0f);
                x = Mathf.Max(x, o.at + o.wide);
            }
            if (length - x > 0.05f) KitParts.Wall(r, Chalk, null, null, from + a * x + Vector3.up * y, alongX, length - x, BandHigh, 0.6f + BandProud, 0f);
        }
    }

    static void WhiteHorse(KitRecipe r, Vector3 over)
    {
        r.Begin(KitPart.Panel, Oak);
        float z = over.z - 0.08f;
        r.Box(Oak, new Vector3(over.x - 1.3f, over.y, z), new Vector3(over.x + 1.3f, over.y + 1.3f, over.z));
        float f = z - 0.06f;
        void Piece(float x0, float y0, float x1, float y1) => r.Box(Chalk, new Vector3(over.x + x0, over.y + y0, f), new Vector3(over.x + x1, over.y + y1, z));
        Piece(-0.75f, 0.55f, 0.55f, 0.85f);
        Piece(0.45f, 0.75f, 0.65f, 1.05f);
        Piece(0.55f, 0.95f, 0.95f, 1.12f);
        Piece(-0.7f, 0.15f, -0.58f, 0.6f);
        Piece(-0.45f, 0.15f, -0.33f, 0.6f);
        Piece(0.2f, 0.15f, 0.32f, 0.6f);
        Piece(0.42f, 0.15f, 0.54f, 0.6f);
        Piece(-1.0f, 0.62f, -0.72f, 0.72f);
    }

    public static void MarketHouse(KitRecipe r)
    {
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f, high = 3.2f;
        int cols = Mathf.Max(2, Mathf.RoundToInt(w / 3.5f)), rows = Mathf.Max(1, Mathf.RoundToInt(d / 3.5f));
        for (int i = 0; i <= cols; i++)
            for (int j = 0; j <= rows; j++)
            {
                var p = new Vector3(x0 + w * i / cols, 0f, z0 + d * j / rows);
                KitParts.Footing(r, Sarsen, p, 0.25f, 0.3f, i * 7 + j, 4);
                KitParts.Post(r, Oak, p + Vector3.up * 0.2f, high - 0.2f, 0.3f);
            }
        for (int j = 0; j <= rows; j++)
            KitParts.Beam(r, Oak, new Vector3(x0, high, z0 + d * j / rows), new Vector3(x0 + w, high, z0 + d * j / rows), 0.28f, false);
        KitParts.Pitch(r, RoofStraw, new Vector3(x0 + w * 0.5f, high + 0.15f, z0 + d * 0.5f), w + 0.8f, d + 0.8f, w * 0.35f, false);
        r.Door(x0 + w * 0.5f, 2f, high, z0);
        KitBuildings.Inner(r, Chalk, null, x0 - 0.3f, z0 - 0.3f, w + 0.6f, d + 0.6f, 0.3f, 0f);
        var stall = KitBuildings.Furniture(Id, "wool stall");
        r.Place(stall, x0 + 1.6f, z0 + d * 0.5f, 90f);
        r.Place(stall, x0 + w - 1.6f, z0 + d * 0.5f, 270f);
        r.Place(KitBuildings.Furniture(Id, "trestle table"), x0 + w * 0.5f, z0 + d - 0.8f, 180f);
        r.Inside = false;
        r.Block(SolidShape.Box, Oak, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Pyramid, RoofStraw, new Vector3(x0 - 0.4f, high, z0 - 0.4f), new Vector3(x0 + w + 0.4f, high + w * 0.35f, z0 + d + 0.4f));
    }

    public static void LeanToCottage(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f, d = (r.depth - Inset * 2f) * 0.72f, high = 2.3f;
        float door = Beside(v.DoorAt(0f, w, KitBuildings.DoorWide), w);
        float jamb = KitBuildings.DoorWide * 0.5f, before = door - jamb, after = w - door - jamb, window = after >= before ? (door + jamb + w) * 0.5f - 0.16f : (door - jamb) * 0.5f + 0.16f;
        var front = new[] { new KitOpening(door - jamb, KitBuildings.DoorWide, KitBuildings.DoorHigh), new KitOpening(window - KitBuildings.WindowWide * 0.5f, KitBuildings.WindowWide, KitBuildings.WindowHigh, 0.8f) };
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, d, high, 0.4f, 0.3f, front);
        r.Door(Inset + door, KitBuildings.DoorWide, KitBuildings.DoorHigh, Inset);
        float rise = d * 0.5f;
        StrawRoof(r, Flint, new Vector3(Inset - 0.3f, high, Inset - 0.25f), w + 0.6f, d + 0.5f, rise, false, 0.25f, 0.3f);
        float z0 = Inset + d, z1 = r.depth - 0.15f;
        float lx0 = Inset + 0.2f + (v.extra == 1 ? w * 0.35f : 0f), lx1 = lx0 + w * 0.65f - 0.2f;
        foreach (float x in new[] { lx0, lx1 }) KitParts.Post(r, Ash, new Vector3(x, 0f, z1 - 0.12f), 1.3f, 0.12f);
        Slope(r, RoofStraw, lx0 - 0.1f, lx1 + 0.1f, high - 0.3f, z0, 1.3f, z1 - 0.05f);
        KitParts.Screen(r, Ash, Ash, new Vector3(lx0, 0f, z1 - 0.2f), true, lx1 - lx0, 1.1f, 4, 1, 0.06f);
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + d));
        r.Block(SolidShape.Prism, RoofStraw, new Vector3(Inset - 0.3f, high, Inset - 0.25f), new Vector3(Inset + w + 0.3f, high + rise, Inset + d + 0.25f), 90f);
    }

    public static void Inn(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, rd = (r.depth - Inset * 2f) * 0.4f, high = 5.4f, low = 2.8f;
        float ww = w * 0.48f, wz = Inset + rd, wd = r.depth - Inset - wz;
        var front = KitBuildings.Front(r, w, w * 0.5f, 4, 0.9f, KitBuildings.Storey + 0.7f);
        var back = new[] { new KitOpening(ww * 0.5f - 0.7f, 1.4f, KitBuildings.DoorHigh) };
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, rd, high, Thick, Plinth, front, back);
        r.Door(Inset + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, Inset);
        KitParts.Wall(r, Flint, null, Sarsen, new Vector3(Inset, 0f, wz), false, wd - Thick, low, Thick, Plinth);
        KitParts.Wall(r, Flint, null, Sarsen, new Vector3(Inset + ww - Thick, 0f, wz), false, wd - Thick, low, Thick, Plinth, new KitOpening(wd * 0.5f, KitBuildings.WindowWide, KitBuildings.WindowHigh, 0.9f));
        KitParts.Wall(r, Flint, Chalk, Sarsen, new Vector3(Inset, 0f, r.depth - Inset - Thick), true, ww, low, Thick, Plinth);
        float rise = rd * 0.6f, wrise = ww * 0.6f;
        StrawRoof(r, Flint, new Vector3(Inset - 0.2f, high, Inset - 0.2f), w + 0.4f, rd + 0.4f, rise, false, 0.2f, 0.2f);
        StrawRoof(r, Flint, new Vector3(Inset - 0.2f, low, wz), ww + 0.4f, wd + 0.2f, wrise, true, 0.2f, 0.2f);
        float sx = Inset + w - 0.8f, sz = Inset + rd * 0.5f;
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(sx, 0f, sz - 0.5f), new Vector3(Inset + w, high + rise + 0.8f, sz + 0.5f));
        KitBuildings.Sign(r, Oak, Chalk, Oak, new Vector3(Inset + 0.3f, 3f, 0.2f), 1f, SolidShape.Round, new Vector3(0.3f, 0.4f, 0.3f));
        r.sign = "a tankard";
        KitBuildings.Inner(r, Chalk, null, Inset, Inset, w, rd, Thick, high);
        KitBuildings.Inner(r, Chalk, null, Inset, wz - Thick, ww, wd + Thick, Thick, low);
        var settle = KitBuildings.Furniture(Id, "oak settle");
        var table = KitBuildings.Furniture(Id, "trestle table");
        var chest = KitBuildings.Furniture(Id, "oak chest");
        r.Place(KitBuildings.Furniture(Id, "flint hearth"), sx - 0.5f, sz, 90f);
        r.Place(settle, sx - 2.6f, sz, 270f);
        r.Place(settle, Inset + w * 0.6f, wz - Thick - 0.35f, 0f);
        r.Place(table, Inset + 2.2f, sz, 0f);
        r.Place(table, Inset + w * 0.5f - 0.3f, sz + 0.4f, 0f);
        r.Place(KitBuildings.Furniture(Id, "chalk cresset"), Inset + Thick + 0.3f, Inset + Thick + 0.3f, 0f);
        r.Place(KitBuildings.Furniture(Id, "box bed"), Inset + ww * 0.5f, r.depth - Inset - Thick - 0.7f, 0f);
        r.Place(chest, Inset + Thick + 0.35f, wz + wd * 0.5f, 90f);
        r.Inside = false;
        r.Place(KitBuildings.Furniture(Id, "well-head"), Inset + ww + (w - ww) * 0.5f, wz + wd * 0.5f, 0f);
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, wz));
        r.Block(SolidShape.Prism, RoofStraw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, wz + 0.2f), 90f);
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, wz), new Vector3(Inset + ww, low + wrise * 0.5f, r.depth - Inset));
    }
}

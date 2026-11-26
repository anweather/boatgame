using UnityEngine;

// The chalk city on the green downs (C31; the design's A.1): knapped flint walls with chalk-block corners on sarsen plinths, oak frames, ash poles, steep straw thatch with its gable to the street; the house on its plot, the wool hall over the market, the market house, the loom hall with its north windows, the cider and cheese house, the tithe barn, the post mill and the shipyard's shed; and its furniture, oak settles, box beds stuffed with straw under wool, trestle tables, chests, chalk cresset lamps, flint hearths, wool-awned stalls, a sarsen well-head and mounting block, and its signs: a thing hung from an oak bracket over a board whose letters are cut into chalk and filled with flint.
public static class ChalkKit
{
    const string Id = "chalk";
    const string Flint = "chalk.flint", Chalk = "chalk.chalk", Sarsen = "chalk.sarsen", Oak = "chalk.oak", Ash = "chalk.ash", Straw = "chalk.straw", Wool = "chalk.wool";
    const float Plinth = 0.5f, Thick = KitBuildings.WallThick, Inset = 0.3f;

    public static readonly KitCity City = new KitCity(Id, "downs", "city", "the chalk city", "letters cut into a chalk block, the cuts filled with flint so they read black",
        new[]
        {
            new KitType("house", BuildingRole.House, false, 7f, 12f, House, "two floors of flint on a sarsen plinth, chalk corners, steep straw thatch with its gable to the street"),
            new KitType("wool hall", BuildingRole.Great, true, 14f, 40f, WoolHall, "the great building: a long flint hall with chalk bands and a louvre on its thatch, the market's covered half"),
            new KitType("market house", BuildingRole.Market, true, 12f, 8f, MarketHouse, "an open oak frame on sarsen pads under a hipped thatch, stalls beneath"),
            new KitType("loom hall", BuildingRole.Shop, true, 8f, 20f, LoomHall, "a long low flint house with tall windows on its north side for the weavers' even light"),
            new KitType("cider and cheese house", BuildingRole.Shop, true, 7f, 12f, CiderHouse, "a house with its whole front open as a shop: a press, cheese on shelves, a counter"),
            new KitType("tithe barn", BuildingRole.Works, false, 10f, 30f, TitheBarn, "oak aisles under a thatch that comes down nearly to the ground; the grain store"),
            new KitType("windmill", BuildingRole.Works, false, 8f, 8f, Windmill, "a post mill: an oak body on a trestle and sarsen piers, four cloth sails"),
            new KitType("shipyard shed", BuildingRole.Works, false, 12f, 36f, ShipShed, "an open oak frame over the slip, a thatched roof and ash sheer legs"),
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Seat, "oak settle", 1.6f, 0.6f, Settle, "a high-backed oak seat for two by the hearth, its sides and back against the draught; sit"),
            KitType.Piece(FurnitureKind.Bed, "box bed", 2.1f, 1.3f, BoxBed, "a bed shut in an oak cupboard against the winter, straw under wool, its doors drawn to; lie"),
            KitType.Piece(FurnitureKind.Table, "trestle table", 2f, 0.8f, Table, "an oak board on two splayed ash trestles, taken down after the meal"),
            KitType.Piece(FurnitureKind.Store, "oak chest", 1f, 0.5f, Chest, "an oak hutch: a chest standing on four tall stiles at knee height, clear of the damp floor and the mice"),
            KitType.Piece(FurnitureKind.Lamp, "chalk cresset", 0.4f, 0.4f, Cresset, "a waist-high chalk pillar on a sarsen foot, four cups of tallow cut in its top"),
            KitType.Piece(FurnitureKind.Hearth, "flint hearth", 1.8f, 1f, Hearth, "a wide sarsen hearthstone, a flint fireback, an oak bressummer over it and an ash spit on sarsen firedogs"),
            KitType.Piece(FurnitureKind.MarketStall, "wool stall", 2.4f, 1.4f, Stall, "a trestle counter under a wool awning on ash poles: market day's stall"),
            KitType.Piece(FurnitureKind.Water, "well-head", 1.8f, 1.8f, WellHead, "a sarsen ring with an oak windlass and its rope"),
            KitType.Piece("", "mounting block", 1.4f, 0.6f, MountingBlock, "two sarsen steps by a door, a seat for the street; sit"),
            KitType.Piece(FurnitureKind.Sign, "sign", 1.4f, 0.5f, SignPiece, "a fleece hung from an oak bracket on the wall over a chalk name board"),
            KitType.Piece("", "oak loom", 1.8f, 1.6f, MakeLoom, "an upright oak loom on ash rails, its warp and its cloth, the weaver's bench before it; sit"),
            KitType.Piece("", "cider press", 1.4f, 1.2f, MakePress, "the cider screw: an oak frame, a great oak screw through its head turned by an ash bar, pressing a cheese of apples on a sarsen bed into a tub",
                "in the cider and cheese house and in the orchards' yards at the town's edge", "push the bar round with both hands to drive the screw down; the juice runs into the tub, a cup dipped in it with a hand"),
            KitType.Piece("", "cheese shelves", 1.6f, 0.5f, MakeShelves, "oak shelves of wheels between chalk-block ends"),
            KitType.Piece("", "wool press", 2.6f, 0.9f, WoolPress, "a slatted oak box a fleece is trodden into, pressed by a long oak lever on a post, weighted with a sarsen: the bale for the ships",
                "in the wool hall's back aisle, the tithe barn and the shipyard shed where bales are loaded", "drop a fleece in with both hands, then pull the lever down and hang on it; a pressed bale lifts out to be carried"),
            KitType.Piece("", "hurdle fold", 2.2f, 2.2f, HurdleFold, "a square fold of four woven ash hurdles, one left as the gate, where sheep wait to be sold or shorn",
                "in the market square on market days, by the wool hall's doors and on the downs' edge of the town", "lift the gate hurdle with both hands to let the sheep in or out, and stand it back"),
        });

    static void House(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f, bd = Mathf.Min(r.depth - Inset * 2f, v.extra == 1 ? 9f : 10.5f);
        float high = v.tall == 1 ? KitBuildings.Storey * 2f : KitBuildings.Storey + 0.9f;
        float door = v.DoorAt(0f, w, KitBuildings.DoorWide);
        var front = KitBuildings.Front(r, w, door, 2, 0.9f, v.tall == 1 ? KitBuildings.Storey + 0.7f : -1f);
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, bd, high, Thick, Plinth, front);
        r.Door(Inset + door, KitBuildings.DoorWide, KitBuildings.DoorHigh, Inset);
        if (v.tall == 1) KitParts.Beam(r, Oak, new Vector3(Inset + 0.1f, KitBuildings.Storey, Inset + 0.15f), new Vector3(Inset + w - 0.1f, KitBuildings.Storey, Inset + 0.15f), 0.25f, false);
        float rise = w * (0.75f + 0.08f * v.age);
        KitParts.ShingleRoof(r, Straw, Flint, new Vector3(Inset - 0.2f, high, Inset - 0.2f), w + 0.4f, bd + 0.4f, rise, true);
        float chimney = Inset + (v.door == 2 ? 0.6f : w - 0.6f);
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(chimney - 0.35f, 0f, Inset + bd * 0.5f - 0.45f), new Vector3(chimney + 0.35f, high + rise * 0.6f + 0.6f, Inset + bd * 0.5f + 0.45f));
        if (v.extra == 1)
        {
            float z0 = Inset + bd, ld = Mathf.Min(2.6f, r.depth - z0 - Inset);
            if (ld > 1.2f)
            {
                KitBuildings.Shell(r, Flint, null, Sarsen, Inset + 0.6f, z0, w - 1.2f, ld, 2.2f, 0.35f, 0.3f, null);
                KitParts.ShingleRoof(r, Straw, Flint, new Vector3(Inset + 0.5f, 2.2f, z0), w - 1f, ld, 1.2f, false);
            }
        }
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + bd));
        r.Block(SolidShape.Prism, Straw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, Inset + bd + 0.2f));
    }

    static void WoolHall(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 6f;
        float door = w * 0.5f, doorWide = 3.2f;
        var front = new[] { new KitOpening(door - doorWide * 0.5f, doorWide, 4f), new KitOpening(1.2f, 1f, 1.6f, 4.4f), new KitOpening(w - 2.2f, 1f, 1.6f, 4.4f) };
        var sides = new System.Collections.Generic.List<KitOpening>();
        for (float z = 2f; z < d - 3f; z += 4f) sides.Add(new KitOpening(z, 1.1f, 2.2f, 2.4f));
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, d, high, 0.6f, Plinth, front, null, sides.ToArray(), sides.ToArray());
        for (float y = 1.6f; y < high - 0.5f; y += 1.6f)
            KitParts.Wall(r, Chalk, null, null, new Vector3(Inset, y, Inset + d - 0.6f), true, w, 0.3f, 0.62f, 0f);
        r.Door(Inset + door, doorWide, 4f, Inset);
        float rise = w * 0.6f;
        KitParts.ShingleRoof(r, Straw, Flint, new Vector3(Inset - 0.2f, high, Inset - 0.2f), w + 0.4f, d + 0.4f, rise, true);
        KitParts.Tower(r, Oak, Oak, new Vector3(Inset + w * 0.5f, high + rise - 0.6f, Inset + d * 0.5f), 1.6f, 2.4f, 2.2f, TowerHead.Slats, 1.4f);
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
        r.Block(SolidShape.Prism, Straw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, Inset + d + 0.2f));
    }

    static void MarketHouse(KitRecipe r)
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
        KitParts.Pitch(r, Straw, new Vector3(x0 + w * 0.5f, high + 0.15f, z0 + d * 0.5f), w + 0.8f, d + 0.8f, w * 0.35f, false);
        r.Door(x0 + w * 0.5f, 2f, high, z0);
        KitBuildings.Inner(r, Chalk, null, x0 - 0.3f, z0 - 0.3f, w + 0.6f, d + 0.6f, 0.3f, 0f);
        var stall = KitBuildings.Furniture(Id, "wool stall");
        r.Place(stall, x0 + 1.6f, z0 + d * 0.5f, 90f);
        r.Place(stall, x0 + w - 1.6f, z0 + d * 0.5f, 270f);
        r.Place(KitBuildings.Furniture(Id, "trestle table"), x0 + w * 0.5f, z0 + d - 0.8f, 180f);
        r.Inside = false;
        r.Block(SolidShape.Box, Oak, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Pyramid, Straw, new Vector3(x0 - 0.4f, high, z0 - 0.4f), new Vector3(x0 + w + 0.4f, high + w * 0.35f, z0 + d + 0.4f));
    }

    static void LoomHall(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 3.6f;
        var north = new System.Collections.Generic.List<KitOpening>();
        for (float z = 1f; z < d - 2f; z += 2.2f) north.Add(new KitOpening(z, 1f, 2.4f, 0.9f));
        var front = KitBuildings.Front(r, w, w * 0.5f, 2);
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, d, high, Thick, Plinth, front, null, north.ToArray());
        r.Door(Inset + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, Inset);
        float rise = w * 0.55f;
        KitParts.ShingleRoof(r, Straw, Flint, new Vector3(Inset - 0.2f, high, Inset - 0.2f), w + 0.4f, d + 0.4f, rise, true);
        KitBuildings.Sign(r, Oak, Chalk, CityLooks.Cloth, new Vector3(Inset + 0.3f, 2.9f, 0.2f), 1f, SolidShape.Box, new Vector3(0.45f, 0.6f, 0.04f));
        r.sign = "a length of woven cloth";
        KitBuildings.Inner(r, Chalk, Chalk, Inset, Inset, w, d, Thick, high);
        var loom = KitBuildings.Furniture(Id, "oak loom");
        for (float z = 3f; z < d - 2.5f; z += 3.2f) r.Place(loom, Inset + 1.6f, Inset + z, 90f);
        r.Place(KitBuildings.Furniture(Id, "oak chest"), Inset + w - 0.8f, Inset + d - 1f, 270f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + d));
        r.Block(SolidShape.Prism, Straw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, Inset + d + 0.2f));
    }

    static void CiderHouse(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = Mathf.Min(r.depth - Inset * 2f, 10f), high = KitBuildings.Storey + 0.9f;
        float shop = Mathf.Min(3.2f, w - 2f);
        var front = new[] { new KitOpening((w - shop) * 0.5f, shop, 2.4f) };
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, d, high, Thick, Plinth, front);
        r.Door(Inset + w * 0.5f, shop, 2.4f, Inset);
        float rise = w * 0.75f;
        KitParts.ShingleRoof(r, Straw, Flint, new Vector3(Inset - 0.2f, high, Inset - 0.2f), w + 0.4f, d + 0.4f, rise, true);
        KitBuildings.Sign(r, Oak, Chalk, Oak, new Vector3(Inset + 0.2f, 2.9f, 0.2f), 1f, SolidShape.Round, new Vector3(0.45f, 0.18f, 0.45f));
        r.sign = "a carved oak cheese";
        KitBuildings.Inner(r, Chalk, Chalk, Inset, Inset, w, d, Thick, high);
        r.Place(KitBuildings.Furniture(Id, "trestle table"), Inset + w * 0.5f, Inset + 2.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "cider press"), Inset + 1.4f, Inset + d - 1.4f, 90f);
        r.Place(KitBuildings.Furniture(Id, "cheese shelves"), Inset + w - 0.8f, Inset + d * 0.6f, 270f);
        r.Place(KitBuildings.Furniture(Id, "oak settle"), Inset + w * 0.5f + 0.4f, Inset + d - 0.8f, 180f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + d));
        r.Block(SolidShape.Prism, Straw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, Inset + d + 0.2f));
    }

    static void TitheBarn(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 1.8f;
        var front = new[] { new KitOpening(w * 0.5f - 2f, 4f, high) };
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, d, high, 0.6f, Plinth, front);
        KitParts.Wall(r, Oak, null, null, new Vector3(Inset + w * 0.5f - 2f, high, Inset), true, 4f, 2.4f, 0.2f, 0f, new KitOpening(0.1f, 3.8f, 2.3f));
        r.Door(Inset + w * 0.5f, 4f, 4f, Inset);
        for (float z = 3f; z < d - 1f; z += 4f)
        {
            KitParts.Post(r, Oak, new Vector3(Inset + w * 0.25f, 0f, Inset + z), 5.2f, 0.4f);
            KitParts.Post(r, Oak, new Vector3(Inset + w * 0.75f, 0f, Inset + z), 5.2f, 0.4f);
        }
        float rise = w * 0.75f;
        KitParts.ShingleRoof(r, Straw, Oak, new Vector3(Inset - 0.2f, high, Inset - 0.2f), w + 0.4f, d + 0.4f, rise, true);
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + d));
        r.Block(SolidShape.Prism, Straw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, Inset + d + 0.2f));
    }

    static void Windmill(KitRecipe r)
    {
        float cx = r.frontage * 0.5f, cz = r.depth * 0.5f;
        for (int i = 0; i < 4; i++)
        {
            float a = Mathf.PI * 0.5f * i + Mathf.PI * 0.25f;
            var p = new Vector3(cx + Mathf.Cos(a) * 1.6f, 0f, cz + Mathf.Sin(a) * 1.6f);
            KitBuildings.Slab(r, KitPart.Footing, Sarsen, p - new Vector3(0.4f, 0f, 0.4f), p + new Vector3(0.4f, 0.8f, 0.4f));
            KitParts.Beam(r, Oak, p + Vector3.up * 0.8f, new Vector3(cx, 3f, cz), 0.25f, false);
        }
        KitParts.Post(r, Oak, new Vector3(cx, 0.8f, cz), 3.4f, 0.5f);
        float bw = 3f, bd = 4f, y0 = 3.6f, bh = 4.4f;
        KitParts.Wall(r, Oak, null, null, new Vector3(cx - bw * 0.5f, y0, cz - bd * 0.5f), true, bw, bh, 0.15f, 0f, new KitOpening(bw * 0.5f - 0.4f, 0.8f, 1.6f));
        KitParts.Wall(r, Oak, null, null, new Vector3(cx - bw * 0.5f, y0, cz + bd * 0.5f - 0.15f), true, bw, bh, 0.15f, 0f);
        KitParts.Wall(r, Oak, null, null, new Vector3(cx - bw * 0.5f, y0, cz - bd * 0.5f + 0.15f), false, bd - 0.3f, bh, 0.15f, 0f);
        KitParts.Wall(r, Oak, null, null, new Vector3(cx + bw * 0.5f - 0.15f, y0, cz - bd * 0.5f + 0.15f), false, bd - 0.3f, bh, 0.15f, 0f);
        KitParts.ShingleRoof(r, Oak, Oak, new Vector3(cx - bw * 0.5f - 0.1f, y0 + bh, cz - bd * 0.5f - 0.1f), bw + 0.2f, bd + 0.2f, 1.2f, true, 1f, 3);
        KitParts.Stair(r, Oak, null, new Vector3(cx - 0.4f, 0f, 0.1f), 0.8f, cz - bd * 0.5f - 0.1f, 0f, y0, true);
        r.Door(cx, 0.8f, 1.6f, cz - bd * 0.5f, y0);
        var hub = new Vector3(cx, y0 + bh * 0.6f, cz - bd * 0.5f - 0.3f);
        r.Begin(KitPart.Beam, CityLooks.SailLook);
        for (int i = 0; i < 4; i++)
        {
            float a = 90f * i + 45f;
            var dir = Quaternion.Euler(0f, 0f, a) * Vector3.right;
            float reach = Mathf.Min(3.6f, Mathf.Min(cx, hub.y) - 0.3f);
            r.Add(SolidShape.Box, CityLooks.SailLook, hub + dir * (reach * 0.55f), new Vector3(reach * 0.9f, 0.7f, 0.04f), Quaternion.Euler(0f, 0f, a));
            r.Add(SolidShape.Box, Ash, hub + dir * (reach * 0.5f), new Vector3(reach, 0.1f, 0.1f), Quaternion.Euler(0f, 0f, a));
        }
        r.Block(SolidShape.Box, Oak, new Vector3(cx - bw * 0.5f, y0, cz - bd * 0.5f), new Vector3(cx + bw * 0.5f, y0 + bh, cz + bd * 0.5f));
        r.Block(SolidShape.Prism, Oak, new Vector3(cx - bw * 0.5f, y0 + bh, cz - bd * 0.5f), new Vector3(cx + bw * 0.5f, y0 + bh + 1.2f, cz + bd * 0.5f));
        r.Block(SolidShape.Box, CityLooks.SailLook, new Vector3(cx - 3.2f, y0 - 1f, cz - bd * 0.5f - 0.4f), new Vector3(cx + 3.2f, y0 + bh + 1.8f, cz - bd * 0.5f - 0.3f));
    }

    static void ShipShed(KitRecipe r)
    {
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f, high = 5.5f;
        for (float z = 0f; z <= d + 0.01f; z += d / 6f)
        {
            KitParts.Post(r, Oak, new Vector3(x0, 0f, z0 + z), high, 0.35f);
            KitParts.Post(r, Oak, new Vector3(x0 + w, 0f, z0 + z), high, 0.35f);
            KitParts.Beam(r, Oak, new Vector3(x0, high, z0 + z), new Vector3(x0 + w, high, z0 + z), 0.3f, false);
        }
        KitParts.ShingleRoof(r, Straw, null, new Vector3(x0 - 0.3f, high, z0), w + 0.6f, d, w * 0.4f, true);
        KitParts.Decking(r, Oak, new Vector3(x0 + w * 0.5f - 1.5f, 0f, z0), 3f, d, 0.12f, 0.4f, true);
        KitParts.Beam(r, Ash, new Vector3(x0 + 1.5f, 0f, z0 + 1f), new Vector3(x0 + w * 0.5f, 9f, z0 + 2f), 0.25f);
        KitParts.Beam(r, Ash, new Vector3(x0 + w - 1.5f, 0f, z0 + 1f), new Vector3(x0 + w * 0.5f, 9f, z0 + 2f), 0.25f);
        KitParts.Lashing(r, new Vector3(x0 + w * 0.5f, 8.9f, z0 + 2f), 0.3f);
        r.Door(x0 + w * 0.5f, 3f, high, z0);
        r.Block(SolidShape.Prism, Straw, new Vector3(x0, high, z0), new Vector3(x0 + w, high + w * 0.4f, z0 + d));
        r.Block(SolidShape.Box, Oak, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
    }

    static void Settle(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.05f, 0.42f, 0.05f), new Vector3(1.55f, 0.47f, 0.5f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0.05f, 0f, 0.48f), new Vector3(1.55f, 1.4f, 0.55f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0f, 0f, 0.05f), new Vector3(0.06f, 0.75f, 0.55f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(1.54f, 0f, 0.05f), new Vector3(1.6f, 0.75f, 0.55f));
        r.Rest(new Vector3(0.8f, 0.47f, 0.3f), 180f, false, 2);
    }

    static void BoxBed(KitRecipe r)
    {
        const float high = 1.9f;
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0f, 0f, 1.24f), new Vector3(2.1f, high, 1.3f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0f, 0f, 0f), new Vector3(0.06f, high, 1.24f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(2.04f, 0f, 0f), new Vector3(2.1f, high, 1.24f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0f, high - 0.06f, 0f), new Vector3(2.1f, high, 1.24f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0.06f, 0f, 0f), new Vector3(2.04f, 0.5f, 0.06f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0.06f, 0.5f, 0f), new Vector3(0.55f, high - 0.06f, 0.06f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(1.55f, 0.5f, 0f), new Vector3(2.04f, high - 0.06f, 0.06f));
        KitBuildings.Slab(r, KitPart.Floor, Straw, new Vector3(0.06f, 0.15f, 0.06f), new Vector3(2.04f, 0.45f, 1.24f));
        KitBuildings.Slab(r, KitPart.Panel, Wool, new Vector3(0.5f, 0.45f, 0.06f), new Vector3(2.04f, 0.5f, 1.24f));
        r.Rest(new Vector3(1.05f, 0.5f, 0.65f), 90f, true);
    }

    static void Table(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0f, 0.72f, 0f), new Vector3(2f, 0.78f, 0.8f));
        foreach (float x in new[] { 0.3f, 1.7f })
        {
            KitParts.Beam(r, Ash, new Vector3(x, 0f, 0.1f), new Vector3(x, 0.72f, 0.4f), 0.06f);
            KitParts.Beam(r, Ash, new Vector3(x, 0f, 0.7f), new Vector3(x, 0.72f, 0.4f), 0.06f);
        }
    }

    static void Chest(KitRecipe r)
    {
        foreach (float x in new[] { 0.04f, 0.88f })
            foreach (float z in new[] { 0.04f, 0.38f })
                KitBuildings.Slab(r, KitPart.Post, Oak, new Vector3(x, 0f, z), new Vector3(x + 0.08f, 0.9f, z + 0.08f));
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.06f, 0.38f, 0.06f), new Vector3(0.94f, 0.82f, 0.44f));
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0f, 0.9f, 0f), new Vector3(1f, 0.95f, 0.5f));
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0.02f, 0f, 0.02f), new Vector3(0.14f, 0.06f, 0.14f));
    }

    static void Cresset(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0.02f, 0f, 0.02f), new Vector3(0.38f, 0.12f, 0.38f));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(0.06f, 0.12f, 0.06f), new Vector3(0.34f, 0.95f, 0.34f));
        r.Begin(KitPart.Tub, Chalk);
        foreach (float x in new[] { 0.13f, 0.27f })
            foreach (float z in new[] { 0.13f, 0.27f })
                r.Add(SolidShape.Dome, Chalk, new Vector3(x, 0.98f, z), new Vector3(0.11f, 0.06f, 0.11f), Quaternion.Euler(180f, 0f, 0f));
    }

    static void Hearth(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Floor, Sarsen, new Vector3(0f, 0f, 0f), new Vector3(1.8f, 0.08f, 0.9f));
        KitParts.Wall(r, Flint, null, null, new Vector3(0.1f, 0f, 0.75f), true, 1.6f, 1.8f, 0.25f, 0f);
        KitParts.Beam(r, Oak, new Vector3(0f, 1.3f, 0.5f), new Vector3(1.8f, 1.3f, 0.5f), 0.2f, false);
        KitParts.Footing(r, Sarsen, new Vector3(0.9f, 0.08f, 0.45f), 0.3f, 0.14f, 3, 5);
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0.3f, 0.08f, 0.4f), new Vector3(0.42f, 0.6f, 0.5f));
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(1.38f, 0.08f, 0.4f), new Vector3(1.5f, 0.6f, 0.5f));
        KitParts.Beam(r, Ash, new Vector3(0.25f, 0.62f, 0.45f), new Vector3(1.55f, 0.62f, 0.45f), 0.04f);
    }

    static void Stall(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.1f, 0.8f, 0.1f), new Vector3(2.3f, 0.86f, 0.9f));
        foreach (float x in new[] { 0.3f, 2.1f })
        {
            KitParts.Beam(r, Ash, new Vector3(x, 0f, 0.2f), new Vector3(x, 0.8f, 0.5f), 0.06f);
            KitParts.Beam(r, Ash, new Vector3(x, 0f, 0.8f), new Vector3(x, 0.8f, 0.5f), 0.06f);
        }
        KitParts.Post(r, Ash, new Vector3(0.1f, 0f, 1.25f), 2.2f, 0.07f);
        KitParts.Post(r, Ash, new Vector3(2.3f, 0f, 1.25f), 2.2f, 0.07f);
        KitParts.Post(r, Ash, new Vector3(0.1f, 0f, 0.05f), 1.9f, 0.07f);
        KitParts.Post(r, Ash, new Vector3(2.3f, 0f, 0.05f), 1.9f, 0.07f);
        r.Begin(KitPart.Panel, Wool);
        r.Add(SolidShape.Box, Wool, new Vector3(1.2f, 2.05f, 0.65f), new Vector3(2.35f, 0.03f, 1.3f), Quaternion.Euler(-13f, 0f, 0f));
    }

    static void WellHead(KitRecipe r)
    {
        KitParts.Footing(r, Sarsen, new Vector3(0.9f, 0f, 0.9f), 0.65f, 0.4f, 5, 8);
        KitParts.Post(r, Oak, new Vector3(0.15f, 0f, 0.9f), 1.6f, 0.15f);
        KitParts.Post(r, Oak, new Vector3(1.65f, 0f, 0.9f), 1.6f, 0.15f);
        KitParts.Beam(r, Oak, new Vector3(0.1f, 1.3f, 0.9f), new Vector3(1.7f, 1.3f, 0.9f), 0.16f);
        KitParts.Lashing(r, new Vector3(0.9f, 1.3f, 0.9f), 0.17f, false);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.9f, 0.3f, 0.9f), new Vector3(0.9f, 1.25f, 0.9f), 0.02f);
    }

    static void MountingBlock(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0f, 0f, 0f), new Vector3(1.4f, 0.45f, 0.6f));
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0.8f, 0.45f, 0.1f), new Vector3(1.4f, 0.8f, 0.6f));
        r.Rest(new Vector3(0.4f, 0.45f, 0.3f), 180f, false);
    }

    static void SignPiece(KitRecipe r) => KitBuildings.Sign(r, Oak, Chalk, Wool, new Vector3(0.1f, 1.2f, 0.15f), 1f, SolidShape.Dome, new Vector3(0.5f, 0.3f, 0.2f));

    static void MakeLoom(KitRecipe r)
    {
        KitParts.Post(r, Oak, new Vector3(0.1f, 0f, 1.1f), 1.9f, 0.12f);
        KitParts.Post(r, Oak, new Vector3(1.7f, 0f, 1.1f), 1.9f, 0.12f);
        KitParts.Beam(r, Ash, new Vector3(0.1f, 1.8f, 1.1f), new Vector3(1.7f, 1.8f, 1.1f), 0.1f);
        KitParts.Beam(r, Ash, new Vector3(0.1f, 0.5f, 1.05f), new Vector3(1.7f, 0.5f, 1.05f), 0.1f);
        KitParts.Panel(r, CityLooks.Cloth, new Vector3(0.2f, 0.55f, 1.08f), new Vector3(1.6f, 1.75f, 1.1f));
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.4f, 0.42f, 0.25f), new Vector3(1.4f, 0.47f, 0.55f));
        KitBuildings.Legs(r, Oak, 0.5f, 0.3f, 1.3f, 0.5f, 0.42f, 0.05f);
        r.Rest(new Vector3(0.9f, 0.47f, 0.4f), 0f, false);
    }

    static void MakePress(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Floor, Sarsen, new Vector3(0.1f, 0f, 0.3f), new Vector3(1.3f, 0.3f, 1.1f));
        KitParts.Post(r, Oak, new Vector3(0.15f, 0f, 0.6f), 2f, 0.2f);
        KitParts.Post(r, Oak, new Vector3(1.25f, 0f, 0.6f), 2f, 0.2f);
        KitParts.Beam(r, Oak, new Vector3(0.05f, 1.85f, 0.6f), new Vector3(1.35f, 1.85f, 0.6f), 0.28f, false);
        KitParts.Post(r, Oak, new Vector3(0.7f, 0.75f, 0.6f), 1.5f, 0.16f);
        KitParts.Beam(r, Ash, new Vector3(0.2f, 1.35f, 0.6f), new Vector3(1.2f, 1.35f, 0.6f), 0.05f);
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.35f, 0.65f, 0.3f), new Vector3(1.05f, 0.75f, 0.9f));
        KitBuildings.Slab(r, KitPart.Panel, Straw, new Vector3(0.38f, 0.3f, 0.33f), new Vector3(1.02f, 0.65f, 0.87f));
        KitParts.Tub(r, Oak, new Vector3(0.7f, 0f, 0.16f), 0.28f, 0.25f);
    }

    static void MakeShelves(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(0f, 0f, 0f), new Vector3(0.2f, 1.8f, 0.5f));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(1.4f, 0f, 0f), new Vector3(1.6f, 1.8f, 0.5f));
        for (int k = 0; k < 4; k++)
        {
            float y = 0.3f + k * 0.45f;
            KitParts.Plank(r, Oak, new Vector3(0.2f, y, 0f), new Vector3(1.4f, y + 0.04f, 0.5f));
            KitParts.Tub(r, Oak, new Vector3(0.5f, y + 0.04f, 0.25f), 0.35f, 0.15f);
            KitParts.Tub(r, Oak, new Vector3(1.05f, y + 0.04f, 0.25f), 0.35f, 0.15f);
        }
    }

    static void WoolPress(KitRecipe r)
    {
        KitParts.Screen(r, Oak, Oak, new Vector3(0.1f, 0f, 0.15f), true, 0.8f, 0.9f, 4, 1, 0.06f);
        KitParts.Screen(r, Oak, Oak, new Vector3(0.1f, 0f, 0.75f), true, 0.8f, 0.9f, 4, 1, 0.06f);
        KitParts.Screen(r, Oak, Oak, new Vector3(0.1f, 0f, 0.15f), false, 0.66f, 0.9f, 3, 1, 0.06f);
        KitParts.Screen(r, Oak, Oak, new Vector3(0.84f, 0f, 0.15f), false, 0.66f, 0.9f, 3, 1, 0.06f);
        KitBuildings.Slab(r, KitPart.Panel, Wool, new Vector3(0.18f, 0f, 0.23f), new Vector3(0.82f, 0.6f, 0.73f));
        KitParts.Post(r, Oak, new Vector3(0.1f, 0f, 0.48f), 1.5f, 0.2f);
        KitParts.Beam(r, Oak, new Vector3(0.1f, 1.35f, 0.48f), new Vector3(2.4f, 0.95f, 0.48f), 0.14f, false);
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.2f, 1.02f, 0.28f), new Vector3(0.8f, 1.1f, 0.68f));
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(2.2f, 0.55f, 0.33f), new Vector3(2.55f, 0.85f, 0.63f));
    }

    static void HurdleFold(KitRecipe r)
    {
        const float s = 2.1f, high = 1f;
        KitParts.Screen(r, Ash, Ash, new Vector3(0.05f, 0f, 0.05f), true, s, high, 6, 2, 0.06f);
        KitParts.Screen(r, Ash, Ash, new Vector3(0.05f, 0f, s - 0.01f), true, s, high, 6, 2, 0.06f);
        KitParts.Screen(r, Ash, Ash, new Vector3(0.05f, 0f, 0.11f), false, s - 0.12f, high, 6, 2, 0.06f);
        KitParts.Screen(r, Ash, Ash, new Vector3(s - 0.01f, 0f, 0.11f), false, s * 0.5f, high, 3, 2, 0.06f);
        foreach (var p in new[] { new Vector3(0.08f, 0f, 0.08f), new Vector3(s, 0f, 0.08f), new Vector3(0.08f, 0f, s + 0.02f), new Vector3(s, 0f, s + 0.02f) })
            KitParts.Post(r, Oak, p, high + 0.2f, 0.08f);
        KitParts.Lashing(r, new Vector3(s, high * 0.7f, 0.08f), 0.08f);
    }
}

using UnityEngine;

// The cliff city of the birds (C31; the bird mountain's great settlement in Sites, "houses cut in the cliff among a million nests; guano traders"): fronts of guano-white rock in blocks with basalt corners closing caves cut back into the cliff, basalt sills and ledges, floors of burrow earth, tussock-grass thatch on the porches, low scrub for poles and rails, feathers for bedding and eggs for its trade; the cliff house, the eyrie hall, the egg market on its gallery, the feather house, the nest gallery, the cliff stair, the rope lift and the guano store; and its furniture, basalt seats, feather beds on stone shelves, basalt tables, scrub egg baskets, fulmar-oil lamps in basalt bowls, the basalt hearth, egg stalls under tussock shades, the lift's windlass, a cistern, and its signs: an egg hung from a scrub bracket over a board whose letters are pecked into basalt and whitened.
public static class RookeryKit
{
    const string Id = "rookery";
    const string Guano = "rookery.guano", Basalt = "rookery.basalt", Burrow = "rookery.burrow", Tussock = "rookery.tussock", Scrub = "rookery.scrub", Feather = "rookery.feather", Egg = "rookery.egg";
    const float Inset = 0.3f;

    public static readonly KitCity City = new KitCity(Id, "birdmount", "rookerycity", "the cliff city of the birds", "letters pecked into a basalt slab and whitened with guano",
        new[]
        {
            new KitType("cliff house", BuildingRole.House, false, 6f, 8f, House, "a front of guano-white blocks with basalt corners closing a cave cut back into the cliff, a basalt ledge over the door, a tussock-thatched porch"),
            new KitType("eyrie hall", BuildingRole.Great, true, 20f, 16f, Hall, "the great building: a hall cut deep into the cliff behind a tall white front and a gallery, where the guano traders meet"),
            new KitType("egg market", BuildingRole.Market, true, 16f, 8f, Market, "a long gallery of decking on scrub posts along the cliff, egg stalls under tussock shades"),
            new KitType("feather house", BuildingRole.Shop, true, 6f, 9f, FeatherHouse, "where down is sorted and quilts sewn: a white front, the cave behind, feathers in baskets"),
            new KitType("guano store", BuildingRole.Works, false, 8f, 8f, Store, "a cave closed with a basalt wall and a wide door, sacks within"),
            new KitType("nest gallery", BuildingRole.Street, false, 12f, 2.4f, Gallery, "a walk of decking on scrub brackets along the cliff among the nests"),
            new KitType("cliff stair", BuildingRole.Street, false, 2.4f, 10f, Stair, "a stair of basalt steps up the cliff face between white cheeks"),
            new KitType("rope lift", BuildingRole.Street, false, 4f, 4f, Lift, "a tall frame of scrub poles over the drop with a windlass and a basket on its rope"),
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Seat, "basalt seat", 1.2f, 1f, Seat, "a ledge seat: a slab left jutting from the rock when the room was cut, nothing under it, sat on with the legs hanging, a tussock cushion; sit"),
            KitType.Piece(FurnitureKind.Bed, "feather bed", 2f, 1.1f, Bed, "a shelf cut in the cliff: a basalt shelf jutting from the rock under an overhang, a feather quilt on it; lie"),
            KitType.Piece(FurnitureKind.Table, "basalt table", 1.3f, 0.9f, Table, "a slab jutting from a rock pillar at a table's height, a scrub strut wedged under its edge"),
            KitType.Piece(FurnitureKind.Store, "cleit", 1.2f, 1f, Cleit, "a cleit: a little dry-stone basalt hut with gaps left in its courses and a tussock turf cap, where the wind dries the birds and eggs are kept"),
            KitType.Piece(FurnitureKind.Lamp, "oil bowl", 0.4f, 0.4f, Lamp, "seabird oil burning in a basalt bowl on a scrub stand"),
            KitType.Piece(FurnitureKind.Hearth, "basalt hearth", 1.4f, 1f, Hearth, "a hearthstone behind a curved wind wall of basalt stones, open away from the cliff's wind, tussock for the fire"),
            KitType.Piece(FurnitureKind.MarketStall, "egg stall", 2f, 1.2f, Stall, "a counter ledge cut out of the rock face under an overhang, egg baskets on it"),
            KitType.Piece("", "windlass", 1.6f, 1f, Windlass, "the lift's drum on two basalt blocks, its rope down the cliff",
                "at the head of every lift between the ledges and at the landing", "turn the drum's ends with both hands to bring the lift up; a second pair of hands makes it quick"),
            KitType.Piece(FurnitureKind.Water, "cistern", 1.2f, 1.2f, Cistern, "a basalt-walled cistern catching rain off the rock"),
            KitType.Piece("", "ledge rail", 2.4f, 0.3f, Rail, "a scrub rail on posts at a ledge's edge, leaned on to watch the birds",
                "along every ledge street's open edge", "lean on it to look down the cliff; hold it with a hand in the wind; sit"),
            KitType.Piece("", "egg basket", 0.6f, 0.6f, Basket, "a fowler's basket: a deep scrub-wicker basket with a rope bail and its coil of line, lowered over the edge to the nest ledges",
                "on every gallery porch, by the windlasses and at the egg sellers'", "take its line in both hands and lower it over a ledge's edge to a fowler below, or haul it up full; carry it by its bail"),
            KitType.Piece("", "nest ledge", 2f, 0.5f, NestLedge, "a face of basalt cut with rows of little ledges and holes where the birds are let nest within a fowler's reach",
                "on the gallery houses' fronts and at the nest-ledge huts", "reach into a ledge with one hand and take an egg, or leave it; a marked ledge is someone's"),
            KitType.Piece(FurnitureKind.Sign, "sign", 0.9f, 0.5f, SignPiece, "a pecked basalt slab stood leaning against the rock on a step, a guano-whitened egg in a cup on its top"),
        });

    static void Cave(KitRecipe r, float x0, float z0, float w, float d, float high)
    {
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, 0f, z0 + d - 0.4f), new Vector3(x0 + w, high + 1.5f, z0 + d));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, high, z0), new Vector3(x0 + w, high + 1.5f, z0 + d - 0.4f));
    }

    static void House(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f, x0 = Inset, porch = v.extra == 1 ? 1.6f : 0f, z0 = Inset + porch, d = r.depth - z0 - Inset, high = v.tall == 1 ? 5f : 2.8f;
        float door = v.DoorAt(0f, w, KitBuildings.DoorWide);
        var front = new System.Collections.Generic.List<KitOpening>(KitBuildings.Front(r, w, door, 2, 1f));
        if (v.tall == 1) front.Add(new KitOpening(w * 0.5f - 0.4f, 0.8f, 0.9f, 3.4f));
        KitParts.Wall(r, Guano, Basalt, Basalt, new Vector3(x0, 0f, z0), true, w, high, 0.5f, 0.4f, front.ToArray());
        r.Door(x0 + door, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        Cave(r, x0, z0, w, d, high);
        KitBuildings.Slab(r, KitPart.FlatRoof, Basalt, new Vector3(x0 - 0.1f, high, Mathf.Max(0f, z0 - 0.4f)), new Vector3(x0 + w + 0.1f, high + 0.25f, z0 + 0.5f));
        KitParts.Floor(r, Burrow, new Vector3(x0, 0f, Inset), new Vector3(x0 + w, 0.06f, z0 + 0.5f));
        if (porch > 0f)
        {
            KitParts.Post(r, Scrub, new Vector3(x0 + 0.15f, 0f, Inset + 0.15f), 2.3f, 0.1f);
            KitParts.Post(r, Scrub, new Vector3(x0 + w - 0.15f, 0f, Inset + 0.15f), 2.3f, 0.1f);
            r.Begin(KitPart.Pitch, Tussock);
            r.Add(SolidShape.Box, Tussock, new Vector3(x0 + w * 0.5f, 2.45f, Inset + porch * 0.5f + 0.05f), new Vector3(w, 0.18f, porch + 0.1f), Quaternion.Euler(-10f, 0f, 0f), 400);
        }
        r.Place(KitBuildings.Furniture(Id, "egg basket"), x0 + (v.door == 0 ? w - 0.5f : 0.5f), Inset + 0.35f + porch * 0.5f, 0f, 0.06f);
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 1.5f, z0 + d));
        r.Block(SolidShape.Box, Basalt, new Vector3(x0 - 0.1f, high, Mathf.Max(0f, z0 - 0.4f)), new Vector3(x0 + w + 0.1f, high + 0.25f, z0 + 0.5f));
    }

    static void Hall(KitRecipe r)
    {
        float w = r.frontage - 1f, x0 = 0.5f, z0 = 2.4f, d = r.depth - z0 - 0.4f, high = 7f;
        var front = new[] { new KitOpening(w * 0.5f - 1.6f, 3.2f, 3.6f), new KitOpening(1.5f, 1.2f, 2.4f, 1.2f), new KitOpening(w - 2.7f, 1.2f, 2.4f, 1.2f), new KitOpening(1.5f, 1.2f, 1.6f, 4.6f), new KitOpening(w - 2.7f, 1.2f, 1.6f, 4.6f) };
        KitParts.Wall(r, Guano, Basalt, Basalt, new Vector3(x0, 0f, z0), true, w, high, 0.7f, 0.6f, front);
        r.Door(x0 + w * 0.5f, 3.2f, 3.6f, z0);
        Cave(r, x0, z0, w, d, high);
        KitParts.Wall(r, Guano, null, null, new Vector3(x0, 0f, z0 + 0.7f), false, d - 1.1f, high, 0.5f, 0f);
        KitParts.Wall(r, Guano, null, null, new Vector3(x0 + w - 0.5f, 0f, z0 + 0.7f), false, d - 1.1f, high, 0.5f, 0f);
        for (float x = x0 + 0.6f; x < x0 + w; x += 3f) KitParts.Post(r, Scrub, new Vector3(x, 0f, 0.6f), 3.5f, 0.14f);
        KitParts.Decking(r, Scrub, new Vector3(x0, 3.5f, 0.3f), w, z0 - 0.3f, 0.08f, 0.3f, true);
        KitParts.Beam(r, Scrub, new Vector3(x0, 4.5f, 0.35f), new Vector3(x0 + w, 4.5f, 0.35f), 0.07f);
        KitParts.Floor(r, Burrow, new Vector3(x0, 0f, 0.3f), new Vector3(x0 + w, 0.06f, z0));
        KitBuildings.Inner(r, Burrow, null, x0, z0, w, d, 0.6f, 0f);
        r.Place(KitBuildings.Furniture(Id, "basalt hearth"), x0 + w * 0.5f, z0 + d - 1.2f, 180f);
        var seat = KitBuildings.Furniture(Id, "basalt seat");
        for (float z = z0 + 3f; z < z0 + d - 3f; z += 2f)
        {
            r.Place(seat, x0 + 1.6f, z, 90f);
            r.Place(seat, x0 + w - 1.6f, z, 270f);
        }
        r.Place(KitBuildings.Furniture(Id, "basalt table"), x0 + w * 0.5f, z0 + d * 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "oil bowl"), x0 + 1.2f, z0 + d - 1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "oil bowl"), x0 + w - 1.2f, z0 + d - 1f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 1.5f, z0 + d));
        r.Block(SolidShape.Box, Scrub, new Vector3(x0, 3.4f, 0.3f), new Vector3(x0 + w, 4.6f, z0));
    }

    static void Market(KitRecipe r)
    {
        float w = r.frontage - 1f, x0 = 0.5f, z0 = 0.4f, d = r.depth - 0.8f, deck = 1.2f;
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, 0f, z0 + d - 0.6f), new Vector3(x0 + w, 5f, z0 + d));
        for (float x = x0 + 0.3f; x < x0 + w; x += 3f) KitParts.Post(r, Scrub, new Vector3(x, 0f, z0 + 0.3f), deck, 0.16f);
        KitParts.Decking(r, Scrub, new Vector3(x0, deck, z0), w, d - 0.6f, 0.08f, 0.3f, true);
        r.floor = deck + 0.08f;
        KitParts.Stair(r, Basalt, null, new Vector3(x0 + w * 0.5f - 0.8f, 0f, 0.05f), 1.6f, 1.6f, 0f, r.floor, true);
        r.Door(x0 + w * 0.5f, 1.6f, 2.4f, z0 + 1.6f);
        KitParts.Beam(r, Scrub, new Vector3(x0, r.floor + 1f, z0 + 0.1f), new Vector3(x0 + w * 0.5f - 0.9f, r.floor + 1f, z0 + 0.1f), 0.06f);
        KitParts.Beam(r, Scrub, new Vector3(x0 + w * 0.5f + 0.9f, r.floor + 1f, z0 + 0.1f), new Vector3(x0 + w, r.floor + 1f, z0 + 0.1f), 0.06f);
        r.Inside = true;
        var stall = KitBuildings.Furniture(Id, "egg stall");
        for (float x = x0 + 1.4f; x < x0 + w - 1f; x += 3f)
        {
            if (Mathf.Abs(x - (x0 + w * 0.5f)) < 1.6f) continue;
            r.Place(stall, x, z0 + d - 1.3f, 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "egg basket"), x0 + w * 0.5f + 1.6f, z0 + d - 1.1f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Scrub, new Vector3(x0, 0f, z0), new Vector3(x0 + w, deck + 2.3f, z0 + d));
    }

    static void FeatherHouse(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = Inset + 0.6f, d = r.depth - z0 - Inset, high = 3f;
        KitParts.Wall(r, Guano, Basalt, Basalt, new Vector3(x0, 0f, z0), true, w, high, 0.5f, 0.4f, KitBuildings.Front(r, w, w * 0.5f, 2, 1f));
        r.Door(x0 + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        Cave(r, x0, z0, w, d, high);
        KitParts.Wall(r, Guano, null, null, new Vector3(x0, 0f, z0 + 0.5f), false, d - 0.9f, high, 0.4f, 0f);
        KitParts.Wall(r, Guano, null, null, new Vector3(x0 + w - 0.4f, 0f, z0 + 0.5f), false, d - 0.9f, high, 0.4f, 0f);
        KitBuildings.Slab(r, KitPart.FlatRoof, Basalt, new Vector3(x0 - 0.1f, high, z0 - 0.4f), new Vector3(x0 + w + 0.1f, high + 0.25f, z0 + 0.5f));
        KitBuildings.Sign(r, Scrub, Basalt, Feather, new Vector3(x0 + 0.1f, 2.6f, Inset + 0.2f), 1f, SolidShape.Prism, new Vector3(0.12f, 0.6f, 0.04f));
        r.sign = "a great white feather";
        KitBuildings.Inner(r, Burrow, null, x0, z0, w, d, 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "basalt table"), x0 + w * 0.5f, z0 + d * 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "basalt seat"), x0 + w * 0.5f, z0 + d * 0.5f + 1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "egg basket"), x0 + 0.9f, z0 + d - 0.9f, 0f);
        r.Place(KitBuildings.Furniture(Id, "egg basket"), x0 + 1.6f, z0 + d - 0.9f, 0f);
        r.Place(KitBuildings.Furniture(Id, "feather bed"), x0 + w - 1.2f, z0 + d - 1.4f, 270f);
        r.Inside = false;
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 1.5f, z0 + d));
    }

    static void Store(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = Inset, d = r.depth - Inset * 2f, high = 3.4f;
        KitParts.Wall(r, Basalt, Guano, null, new Vector3(x0, 0f, z0), true, w, high, 0.6f, 0f, new KitOpening(w * 0.5f - 1.4f, 2.8f, 2.6f));
        r.Door(x0 + w * 0.5f, 2.8f, 2.6f, z0);
        Cave(r, x0, z0, w, d, high);
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 1.5f, z0 + d));
    }

    static void Gallery(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, deck = 1.5f;
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(0f, 0f, d - 0.3f), new Vector3(w, 4f, d));
        for (float x = 0.5f; x < w; x += 2.5f)
        {
            KitParts.Post(r, Scrub, new Vector3(x, 0f, 0.3f), deck, 0.12f);
            KitParts.Beam(r, Scrub, new Vector3(x, deck - 0.6f, d - 0.3f), new Vector3(x, deck, 0.3f), 0.08f);
        }
        KitParts.Decking(r, Scrub, new Vector3(0f, deck, 0.1f), w, d - 0.4f, 0.06f, 0.3f, false);
        KitParts.Beam(r, Scrub, new Vector3(0.1f, deck + 1f, 0.15f), new Vector3(w - 0.1f, deck + 1f, 0.15f), 0.06f);
        r.Block(SolidShape.Box, Scrub, new Vector3(0f, deck - 0.2f, 0.1f), new Vector3(w, deck + 1f, d - 0.3f));
    }

    static void Stair(KitRecipe r)
    {
        KitParts.Stair(r, Basalt, Guano, new Vector3(0.4f, 0f, 0f), r.frontage - 0.8f, r.depth, 0f, r.depth * 0.45f, true);
        r.Block(SolidShape.Prism, Basalt, new Vector3(0.2f, 0f, 0f), new Vector3(r.frontage - 0.2f, r.depth * 0.45f, r.depth), 90f);
    }

    static void Lift(KitRecipe r)
    {
        float c = r.frontage * 0.5f, high = 7f;
        foreach (var f in new[] { new Vector3(0.4f, 0f, 0.4f), new Vector3(r.frontage - 0.4f, 0f, 0.4f), new Vector3(c, 0f, r.depth - 0.4f) })
            KitParts.Beam(r, Scrub, f, new Vector3(c, high, c), 0.14f);
        KitParts.Lashing(r, new Vector3(c, high - 0.1f, c), 0.3f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(c, high - 0.2f, c), new Vector3(c, 1.4f, c), 0.03f);
        r.Begin(KitPart.Tub, Scrub);
        r.Add(SolidShape.Round, Scrub, new Vector3(c, 1f, c), new Vector3(1f, 0.8f, 1f), Quaternion.identity);
        r.Place(KitBuildings.Furniture(Id, "windlass"), c, r.depth - 0.6f, 180f, 0f);
        r.Block(SolidShape.Pyramid, Scrub, new Vector3(0.4f, 0f, 0.4f), new Vector3(r.frontage - 0.4f, high, r.depth - 0.4f));
    }

    static void Seat(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(0f, 0f, 0.6f), new Vector3(1.2f, 1.2f, 1f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(0f, 0.32f, 0f), new Vector3(1.2f, 0.45f, 0.6f));
        KitParts.Panel(r, Tussock, new Vector3(0.05f, 0.45f, 0.1f), new Vector3(1.15f, 0.5f, 0.55f));
        r.Rest(new Vector3(0.6f, 0.5f, 0.2f), 180f, RestPose.Edge, 2);
    }

    static void Bed(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(0f, 0f, 0.8f), new Vector3(2f, 1.7f, 1.1f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(0f, 0.36f, 0f), new Vector3(2f, 0.5f, 0.8f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(0f, 1.55f, 0.35f), new Vector3(2f, 1.7f, 0.8f));
        KitBuildings.Slab(r, KitPart.Floor, Feather, new Vector3(0.05f, 0.5f, 0.05f), new Vector3(1.95f, 0.66f, 0.78f));
        r.Rest(new Vector3(1f, 0.66f, 0.42f), 90f, true);
    }

    static void Table(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(0.35f, 0f, 0.6f), new Vector3(0.95f, 0.72f, 0.9f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(0f, 0.62f, 0f), new Vector3(1.3f, 0.74f, 0.9f));
        KitParts.Beam(r, Scrub, new Vector3(0.15f, 0f, 0.2f), new Vector3(0.15f, 0.62f, 0.15f), 0.05f);
    }

    static void Cleit(KitRecipe r)
    {
        for (int k = 0; k < 4; k++)
        {
            float y = k * 0.24f, o = k * 0.04f;
            KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(0.05f + o, y, 0.05f + o), new Vector3(1.15f - o, y + 0.2f, 0.2f + o));
            KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(0.05f + o, y, 0.8f - o), new Vector3(1.15f - o, y + 0.2f, 0.95f - o));
            KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(0.05f + o, y, 0.2f + o), new Vector3(0.2f + o, y + 0.2f, 0.8f - o));
            KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(1f - o, y, 0.2f + o), new Vector3(1.15f - o, y + 0.2f, 0.8f - o));
        }
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(0.45f, 0f, 0.04f), new Vector3(0.75f, 0.7f, 0.06f));
        r.Begin(KitPart.Pitch, Tussock);
        r.Add(SolidShape.Dome, Tussock, new Vector3(0.6f, 1.08f, 0.5f), new Vector3(1.05f, 0.3f, 0.85f), Quaternion.identity);
    }

    static void Lamp(KitRecipe r)
    {
        KitBuildings.Legs(r, Scrub, 0.08f, 0.08f, 0.32f, 0.32f, 0.9f, 0.04f);
        r.Begin(KitPart.Tub, Basalt);
        r.Add(SolidShape.Dome, Basalt, new Vector3(0.2f, 0.98f, 0.2f), new Vector3(0.34f, 0.16f, 0.34f), Quaternion.Euler(180f, 0f, 0f));
    }

    static void Hearth(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Floor, Basalt, new Vector3(0.3f, 0f, 0.1f), new Vector3(1.1f, 0.08f, 0.7f));
        r.Begin(KitPart.Footing, Basalt);
        for (int i = 0; i < 6; i++)
        {
            float a = Mathf.PI * (0.1f + 0.8f * i / 5f);
            r.Add(SolidShape.Box, Basalt, new Vector3(0.7f - Mathf.Cos(a) * 0.55f, 0.28f, 0.35f + Mathf.Sin(a) * 0.5f), new Vector3(0.36f, 0.56f, 0.18f), Quaternion.Euler(0f, 90f - a * Mathf.Rad2Deg, 0f));
        }
        KitParts.Panel(r, Tussock, new Vector3(0.95f, 0.08f, 0.15f), new Vector3(1.25f, 0.3f, 0.4f));
    }

    static void Stall(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(0f, 0f, 0.9f), new Vector3(2f, 2.4f, 1.2f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(0f, 0.75f, 0.2f), new Vector3(2f, 0.88f, 0.9f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(0f, 2.25f, 0.1f), new Vector3(2f, 2.4f, 0.9f));
        KitParts.Tub(r, Scrub, new Vector3(0.5f, 0.88f, 0.55f), 0.4f, 0.2f);
        KitParts.Tub(r, Scrub, new Vector3(1.5f, 0.88f, 0.55f), 0.4f, 0.2f);
        r.Begin(KitPart.Panel, Egg);
        r.Add(SolidShape.Dome, Egg, new Vector3(0.5f, 1.1f, 0.55f), new Vector3(0.32f, 0.1f, 0.32f), Quaternion.identity);
        r.Add(SolidShape.Dome, Egg, new Vector3(1.5f, 1.1f, 0.55f), new Vector3(0.32f, 0.1f, 0.32f), Quaternion.identity);
    }

    static void Windlass(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(0f, 0f, 0.2f), new Vector3(0.35f, 0.8f, 0.8f));
        KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(1.25f, 0f, 0.2f), new Vector3(1.6f, 0.8f, 0.8f));
        KitParts.Beam(r, Scrub, new Vector3(0.1f, 0.7f, 0.5f), new Vector3(1.5f, 0.7f, 0.5f), 0.22f);
        KitParts.Lashing(r, new Vector3(0.8f, 0.7f, 0.5f), 0.24f, false);
    }

    static void Cistern(KitRecipe r) => KitParts.Wall(r, Basalt, null, null, new Vector3(0.1f, 0f, 0.1f), true, 1f, 0.7f, 1f, 0f);

    static void Rail(KitRecipe r)
    {
        KitParts.Post(r, Scrub, new Vector3(0.1f, 0f, 0.15f), 1f, 0.08f);
        KitParts.Post(r, Scrub, new Vector3(2.3f, 0f, 0.15f), 1f, 0.08f);
        KitParts.Beam(r, Scrub, new Vector3(0.05f, 1f, 0.15f), new Vector3(2.35f, 1f, 0.15f), 0.08f);
        r.Rest(new Vector3(1.2f, 1f, 0.15f), 0f, RestPose.Lean, 2);
    }

    static void Basket(KitRecipe r)
    {
        KitParts.Tub(r, Scrub, new Vector3(0.25f, 0f, 0.3f), 0.38f, 0.5f);
        r.Begin(KitPart.Panel, Egg);
        r.Add(SolidShape.Dome, Egg, new Vector3(0.25f, 0.5f, 0.3f), new Vector3(0.3f, 0.08f, 0.3f), Quaternion.identity);
        KitParts.Arch(r, CityLooks.Rope, null, 0.08f, 0.42f, 0.3f, 0.02f, 0.5f, 0f, 0.3f, 0.02f);
        r.Begin(KitPart.Lashing, CityLooks.Rope);
        r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(0.48f, 0.05f, 0.42f), new Vector3(0.22f, 0.1f, 0.22f), Quaternion.identity);
    }

    static void NestLedge(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(0f, 0f, 0.3f), new Vector3(2f, 1.9f, 0.5f));
        for (int row = 0; row < 3; row++)
            for (int k = 0; k < 4; k++)
            {
                float x = 0.15f + k * 0.47f, y = 0.5f + row * 0.48f;
                KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(x, y, 0.05f), new Vector3(x + 0.35f, y + 0.05f, 0.3f));
                KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(x + 0.05f, y + 0.05f, 0.29f), new Vector3(x + 0.3f, y + 0.3f, 0.3f));
            }
        r.Begin(KitPart.Panel, Tussock);
        r.Add(SolidShape.Dome, Tussock, new Vector3(0.32f, 1.51f, 0.17f), new Vector3(0.26f, 0.08f, 0.2f), Quaternion.identity);
    }

    static void SignPiece(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(0.05f, 0f, 0.1f), new Vector3(0.85f, 0.15f, 0.45f));
        r.Begin(KitPart.Panel, Basalt);
        r.Add(SolidShape.Box, Basalt, new Vector3(0.45f, 0.82f, 0.3f), new Vector3(0.7f, 1.3f, 0.14f), Quaternion.Euler(-9f, 0f, 0f));
        KitParts.Panel(r, Guano, new Vector3(0.18f, 0.7f, 0.2f), new Vector3(0.72f, 1.1f, 0.22f));
        r.Begin(KitPart.Tub, Egg);
        r.Add(SolidShape.Dome, Egg, new Vector3(0.45f, 1.53f, 0.3f), new Vector3(0.14f, 0.2f, 0.14f), Quaternion.identity);
    }
}

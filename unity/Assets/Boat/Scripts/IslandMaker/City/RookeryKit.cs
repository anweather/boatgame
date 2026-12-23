using UnityEngine;

// The cliff city of the birds (C31; the bird mountain's great settlement in Sites, "houses cut in the cliff among a million nests; guano traders"): fronts of guano-white rock in blocks with basalt corners closing caves cut back into the cliff, basalt sills and ledges, floors of burrow earth, tussock-grass thatch on the porches, low scrub for poles and rails, feathers for bedding and eggs for its trade, plank and tar bought in for the ships; a recipe of its own for each of the cliff theme's building types (C36): the gallery house, the nest-ledge hut, the gannet hall, the cave slip (the yard, a sea cave at the cliff's foot with the ship on her slip), the guano store, the rope lift house, the egg cellar, the net loft, the egg seller, the feather seller, the guano trader, the fishmonger, the inn, the rock store, the sky burial ledge and the fish landing; the egg market on its gallery, the nest gallery and the cliff stair; and its furniture, basalt seats, feather beds on stone shelves, basalt tables, scrub egg baskets, fulmar-oil lamps in basalt bowls, the basalt hearth, egg stalls under tussock shades, the lift's windlass, a cistern, and its signs: an egg hung from a scrub bracket over a board whose letters are pecked into basalt and whitened.
public static class RookeryKit
{
    const string Id = "rookery";
    const string Guano = "rookery.guano", Basalt = "rookery.basalt", Burrow = "rookery.burrow", Tussock = "rookery.tussock", Scrub = "rookery.scrub", Feather = "rookery.feather", Egg = "rookery.egg";
    const float Inset = 0.3f;

    public static readonly KitCity City = new KitCity(Id, "birdmount", "rookerycity", "the cliff city of the birds", "letters pecked into a basalt slab and whitened with guano",
        new[]
        {
            new KitType("gallery house", BuildingRole.House, false, 6f, 4f, GalleryHouse, "a two-floored front of guano-white blocks with basalt corners on the gallery, closing rooms cut back into the cliff, a basalt ledge at each floor, a nest ledge on its face, a tussock-thatched porch on some") { floors = 2 },
            new KitType("nest-ledge hut", BuildingRole.PoorHouse, false, 4f, 3.5f, NestLedgeHut, "the poor's hut among the nests: a low dry-stone basalt hut under a tussock turf dome, its door to one side and a nest ledge built into its face"),
            new KitType("gannet hall", BuildingRole.Great, true, 18f, 12f, GannetHall, "the great building: a hall cut deep into the cliff behind a tall white front and a gallery, where the guano traders meet") { floors = 2 },
            new KitType("egg market", BuildingRole.Market, true, 16f, 8f, Market, "a long gallery of decking on scrub posts along the cliff, egg stalls under tussock shades"),
            new KitType("guano store", BuildingRole.Works, false, 8f, 6f, GuanoStore, "a cave closed with a basalt wall and a wide door behind a drying floor, a heap of guano and its sacks out front") { trade = "guano trader", smoky = true },
            new KitType("rope lift house", BuildingRole.Works, false, 4f, 4f, RopeLiftHouse, "a tall frame of scrub poles over the drop with a basket on its rope, the windlass under a basalt hood against the cliff behind"),
            new KitType("egg cellar", BuildingRole.Works, false, 6f, 4f, EggCellar, "eggs kept cool in the rock: a low white front under a tussock turf mound, a cleit either side of its door"),
            new KitType("net loft", BuildingRole.Works, false, 6f, 4f, NetLoft, "a white front with the cave behind and, on the rock above it, an open loft of scrub poles under a tussock lean-to where the nets hang, a hoist beam out over the door") { floors = 2, trade = "net maker", noisy = true },
            new KitType("cave slip", BuildingRole.Shipyard, false, CityThemes.YardWide, CityThemes.YardDeep, CaveSlip, "the yard: a sea cave at the cliff's foot, its mouth walled white on the street with a door, a basalt-paved slip running out of it down to the water, the ship on keel blocks with scrub shores at her sides, bought plank and tar beside her, windlasses in the cave to haul her up"),
            new KitType("egg seller", BuildingRole.Shop, true, 6f, 4f, EggSeller, "the egg shop: a court under a tussock shade on scrub poles before a white rock face with a dark door into its cave, the egg stall against the rock and baskets on the burrow floor") { sign = "an egg", word = "egg shop" },
            new KitType("feather seller", BuildingRole.Shop, true, 6f, 4f, FeatherSeller, "where down is sorted and quilts sewn: a low white front under a flat basalt roof, two scrub frames of feathers drying in the wind on the roof, a quilt on the shelf bed within") { sign = "a feather", word = "feather shop" },
            new KitType("guano trader", BuildingRole.Shop, true, 6f, 4f, GuanoTrader, "the guano shop: a narrow low hut of dark basalt with a whitened parapet and a wide door, beside it a scrub balance with its two baskets and a pile of sacks in the open") { sign = "a sack", word = "guano shop" },
            new KitType("fishmonger", BuildingRole.Shop, true, 6f, 4f, Fishmonger, "the fish shop: a cave mouth open between two white piers under a basalt lintel, the cliff rising sheer behind, gutting slabs with their fish baskets either side of the way in, a cistern within") { sign = "a fish", word = "fish shop" },
            new KitType("inn", BuildingRole.Shop, true, 8f, 5f, Inn, "a tall two-floored white front with a scrub balcony on brackets over its door and a basalt stair up to it, a hearth, a seat, a table and a feather bed in the rock behind") { floors = 2, zone = CityZone.Waterfront, sign = "a cup", word = "inn" },
            new KitType("rock store", BuildingRole.Store, false, 10f, 16f, RockStore, "the city's store: a deep cave behind a tall white front with a wide door below, a loading door above on a basalt ledge and a scrub hoist beam over it, a cleit by the door") { floors = 2 },
            new KitType("sky burial ledge", BuildingRole.Sacred, false, 24f, 24f, SkyBurialLedge, "the sacred ground: a basalt-paved ledge entered between two ledge rails, rows of laying slabs for the dead with a cairn at each head and perching posts for the birds, a rail along the drop"),
            new KitType("fish landing", BuildingRole.Works, false, 6f, 12f, FishLanding, "a basalt-paved landing running down into the water, a windlass at its head to haul the boats up, a gutting slab, fish baskets and a scrub rack of drying lines") { zone = CityZone.Waterfront, trade = "fisher", water = true, wades = true },
            new KitType("nest gallery", BuildingRole.Street, false, 12f, 2.4f, Gallery, "a walk of decking on scrub brackets along the cliff among the nests"),
            new KitType("cliff stair", BuildingRole.Street, false, 2.4f, 10f, Stair, "a stair of basalt steps up the cliff face between white cheeks"),
            new KitType("workshop", BuildingRole.Works, false, 6f, 4f, Workshop, "a guano-white front open to the gallery under a steep tussock gable, its room cut back into the rock, a basalt bench at the ledge edge, scrub racked inside and an egg basket by the bench") { floors = 2 },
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

    static void Rock(KitRecipe r, float x0, float z0, float w, float d, float high)
    {
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + 0.4f, high, z0 + d));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0 + w - 0.4f, 0f, z0), new Vector3(x0 + w, high, z0 + d));
    }

    static void GalleryHouse(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f, x0 = Inset, porch = v.extra == 1 ? 1f : 0f, z0 = Inset + porch, d = r.depth - z0 - Inset, high = v.tall == 1 ? 6.2f : 5.4f;
        float door = v.DoorAt(0f, w, KitBuildings.DoorWide);
        var front = new System.Collections.Generic.List<KitOpening>(KitBuildings.Front(r, w, door, 2, 1f)) { new KitOpening(door - 0.4f, 0.8f, 1f, 3.4f) };
        KitParts.Wall(r, Guano, Basalt, Basalt, new Vector3(x0, 0f, z0), true, w, high, 0.5f, 0.4f, front.ToArray());
        r.Door(x0 + door, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        Cave(r, x0, z0, w, d, high);
        KitBuildings.Slab(r, KitPart.FlatRoof, Basalt, new Vector3(x0 - 0.1f, high, Mathf.Max(0f, z0 - 0.4f)), new Vector3(x0 + w + 0.1f, high + 0.25f, z0 + 0.5f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(x0, 2.75f, Mathf.Max(0f, z0 - 0.3f)), new Vector3(x0 + w, 2.9f, z0));
        r.Place(KitBuildings.Furniture(Id, "nest ledge"), x0 + (door > w * 0.6f ? 1.2f : w - 1.2f), Mathf.Max(z0 - 0.25f, 0.25f), 0f, 3f);
        if (porch > 0f)
        {
            KitParts.Floor(r, Burrow, new Vector3(x0, 0f, Inset), new Vector3(x0 + w, 0.06f, z0));
            KitParts.Post(r, Scrub, new Vector3(x0 + 0.15f, 0f, Inset + 0.15f), 2.3f, 0.1f);
            KitParts.Post(r, Scrub, new Vector3(x0 + w - 0.15f, 0f, Inset + 0.15f), 2.3f, 0.1f);
            r.Begin(KitPart.Pitch, Tussock);
            r.Add(SolidShape.Box, Tussock, new Vector3(x0 + w * 0.5f, 2.45f, Inset + porch * 0.5f + 0.05f), new Vector3(w, 0.18f, porch + 0.1f), Quaternion.Euler(-10f, 0f, 0f), 400);
            r.Place(KitBuildings.Furniture(Id, "egg basket"), x0 + (door < w * 0.5f ? w - 0.5f : 0.5f), Inset + porch * 0.5f, 0f, 0.06f);
        }
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 1.5f, z0 + d));
        r.Block(SolidShape.Box, Basalt, new Vector3(x0 - 0.1f, high, Mathf.Max(0f, z0 - 0.4f)), new Vector3(x0 + w + 0.1f, high + 0.25f, z0 + 0.5f));
    }

    static void NestLedgeHut(KitRecipe r)
    {
        float w = r.frontage - 0.4f, x0 = 0.2f, z0 = 0.6f, d = r.depth - z0 - 0.2f, high = 1.9f;
        KitBuildings.Shell(r, Basalt, null, null, x0, z0, w, d, high, 0.35f, 0f, new[] { new KitOpening(0.4f, 0.9f, 1.7f) });
        r.Door(x0 + 0.85f, 0.9f, 1.7f, z0);
        r.Place(KitBuildings.Furniture(Id, "nest ledge"), x0 + w - 1.05f, z0 - 0.25f, 0f, 0f);
        r.Begin(KitPart.Pitch, Tussock);
        r.Add(SolidShape.Dome, Tussock, new Vector3(x0 + w * 0.5f, high + 0.5f, z0 + d * 0.5f), new Vector3(w + 0.2f, 1f, d + 0.2f), Quaternion.identity);
        r.Block(SolidShape.Box, Basalt, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Dome, Tussock, new Vector3(x0 - 0.1f, high, z0 - 0.1f), new Vector3(x0 + w + 0.1f, high + 1f, z0 + d + 0.1f));
    }

    const float StepHigh = 3.4f, StepDeep = 2.4f;

    static void GannetHall(KitRecipe r)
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
        float under = high + 1.5f;
        for (int k = 1; k <= 2; k++)
        {
            float half = w * (0.5f - 0.15f * k), to = under + StepHigh, mid = x0 + w * 0.5f;
            KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(mid - half, under, z0), new Vector3(mid + half, to - 0.25f, z0 + StepDeep));
            KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(mid - half - 0.3f, to - 0.25f, z0 - 0.3f), new Vector3(mid + half + 0.3f, to, z0 + StepDeep + 0.3f));
            r.Block(SolidShape.Box, Guano, new Vector3(mid - half, under, z0), new Vector3(mid + half, to, z0 + StepDeep));
            under = to;
        }
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 1.5f, z0 + d));
        r.Block(SolidShape.Box, Scrub, new Vector3(x0, 3.4f, 0.3f), new Vector3(x0 + w, 4.6f, z0));
    }

    static void CaveSlip(KitRecipe r)
    {
        var ship = ShipBerth.Needs;
        float wide = r.frontage, deep = r.depth, cx = wide * 0.5f, keel = 0.6f, side = 0.8f;
        float sx0 = cx - ship.x * 0.5f - 0.1f, sx1 = cx + ship.x * 0.5f + 0.1f, sz1 = deep - 0.6f, sz0 = sz1 - ship.z - 0.4f, top = keel + ship.y + 0.2f;
        float cave = Mathf.Max(deep * 0.5f, sz0 + 6f), roof = top + 0.6f, rock = roof + 2.4f;
        KitParts.Wall(r, Guano, Basalt, Basalt, new Vector3(0f, 0f, 0.3f), true, wide, roof, 0.6f, 0.4f,
            new KitOpening(cx - 0.7f, 1.4f, 2.4f), new KitOpening(2.2f, 1.2f, 1.6f, 3.6f), new KitOpening(wide - 3.4f, 1.2f, 1.6f, 3.6f));
        r.Door(cx, 1.4f, 2.4f, 0.3f);
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(0f, 0f, 0.9f), new Vector3(side, rock, cave));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(wide - side, 0f, 0.9f), new Vector3(wide, rock, cave));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(0f, roof, 0.3f), new Vector3(wide, rock, cave));
        KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(0f, 0f, cave), new Vector3(0.4f, 1f, deep));
        KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(wide - 0.4f, 0f, cave), new Vector3(wide, 1f, deep));
        KitParts.Floor(r, Basalt, new Vector3(sx0 - 0.6f, 0f, 0.9f), new Vector3(sx1 + 0.6f, 0.1f, deep));
        KitParts.Plank(r, CityLooks.FreshPlank, new Vector3(cx - 1.3f, 0.1f, sz0 - 1f), new Vector3(cx - 0.9f, 0.3f, deep));
        KitParts.Plank(r, CityLooks.FreshPlank, new Vector3(cx + 0.9f, 0.1f, sz0 - 1f), new Vector3(cx + 1.3f, 0.3f, deep));
        for (float z = sz0 + 0.5f; z < sz1 - 0.6f; z += 2.4f)
            KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(cx - 0.45f, 0.1f, z), new Vector3(cx + 0.45f, keel, z + 0.6f));
        for (int k = 0; k < 5; k++)
        {
            float z = sz0 + 2f + k * (sz1 - sz0 - 4f) / 4f;
            KitParts.Beam(r, Scrub, new Vector3(sx0 - 1.7f, 0.1f, z), new Vector3(sx0 - 0.15f, 3.2f, z), 0.14f);
            KitParts.Beam(r, Scrub, new Vector3(sx1 + 1.7f, 0.1f, z), new Vector3(sx1 + 0.15f, 3.2f, z), 0.14f);
        }
        var windlass = KitBuildings.Furniture(Id, "windlass");
        r.Place(windlass, 2f, 2.4f, 0f, 0f);
        r.Place(windlass, wide - 2f, 2.4f, 0f, 0f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(2f, 0.7f, 2.9f), new Vector3(cx - 0.3f, 0.5f, sz0 - 0.3f), 0.03f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(wide - 2f, 0.7f, 2.9f), new Vector3(cx + 0.3f, 0.5f, sz0 - 0.3f), 0.03f);
        r.Place(KitBuildings.Furniture(Id, "oil bowl"), side + 0.4f, cave - 1.5f, 0f, 0f);
        r.Place(KitBuildings.Furniture(Id, "oil bowl"), wide - side - 0.4f, cave - 1.5f, 0f, 0f);
        float stack = sx0 - 1.9f;
        KitParts.Beam(r, Scrub, new Vector3(0.6f, 0.1f, cave + 1.5f), new Vector3(stack, 0.1f, cave + 1.5f), 0.12f, false);
        KitParts.Beam(r, Scrub, new Vector3(0.6f, 0.1f, cave + 6.5f), new Vector3(stack, 0.1f, cave + 6.5f), 0.12f, false);
        for (int k = 0; k < 4; k++)
            KitParts.Plank(r, CityLooks.FreshPlank, new Vector3(0.6f, 0.17f + k * 0.22f, cave + 1f), new Vector3(stack, 0.37f + k * 0.22f, cave + 7f));
        KitParts.Tub(r, CityLooks.Tarred, new Vector3(wide - 1.2f, 0f, cave + 2f), 0.7f, 0.9f);
        KitParts.Tub(r, CityLooks.Tarred, new Vector3(wide - 1.2f, 0f, cave + 3f), 0.7f, 0.9f);
        KitParts.Beam(r, Scrub, new Vector3(wide - 1.1f, 0.15f, cave + 4.5f), new Vector3(wide - 1.1f, 0.15f, cave + 10f), 0.3f);
        r.ShipOn(new Vector3(sx0, keel, sz0), new Vector3(sx1, top, sz1));
        r.Block(SolidShape.Box, Guano, new Vector3(0f, 0f, 0.3f), new Vector3(wide, rock, cave));
        r.Block(SolidShape.Box, Basalt, new Vector3(sx0 - 0.6f, 0f, cave), new Vector3(sx1 + 0.6f, 1f, deep));
    }

    static void GuanoStore(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = 1.8f, d = r.depth - z0 - Inset, high = 3.4f;
        KitParts.Wall(r, Basalt, Guano, null, new Vector3(x0, 0f, z0), true, w, high, 0.6f, 0f, new KitOpening(w * 0.5f - 1.4f, 2.8f, 2.6f));
        r.Door(x0 + w * 0.5f, 2.8f, 2.6f, z0);
        Cave(r, x0, z0, w, d, high);
        KitParts.Floor(r, Burrow, new Vector3(x0, 0f, Inset), new Vector3(x0 + w, 0.06f, z0));
        r.Begin(KitPart.Floor, Guano);
        r.Add(SolidShape.Dome, Guano, new Vector3(x0 + 1.3f, 0.43f, 1.05f), new Vector3(2f, 0.75f, 1.2f), Quaternion.identity);
        r.Begin(KitPart.Panel, CityLooks.Cloth);
        for (int k = 0; k < 4; k++)
        {
            float x = x0 + w - 1.6f + (k % 2) * 0.7f, y = 0.06f + (k / 2) * 0.4f;
            r.Box(CityLooks.Cloth, new Vector3(x, y, 0.5f + (k / 2) * 0.2f), new Vector3(x + 0.6f, y + 0.4f, 1.4f));
        }
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 1.5f, z0 + d));
    }

    static void RopeLiftHouse(KitRecipe r)
    {
        float c = r.frontage * 0.5f, high = 12f, back = r.depth, mid = r.depth * 0.45f, face = 3.4f;
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(0f, 0f, back - 0.3f), new Vector3(r.frontage, face, back));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(0.2f, 0f, back - 1.5f), new Vector3(0.6f, 2.2f, back - 1.1f));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(r.frontage - 0.6f, 0f, back - 1.5f), new Vector3(r.frontage - 0.2f, 2.2f, back - 1.1f));
        KitBuildings.Slab(r, KitPart.FlatRoof, Basalt, new Vector3(0.2f, 2.2f, back - 1.5f), new Vector3(r.frontage - 0.2f, 2.45f, back - 0.3f));
        foreach (var f in new[] { new Vector3(0.3f, 0f, mid), new Vector3(r.frontage - 0.3f, 0f, mid), new Vector3(c, face, back - 0.15f) })
            KitParts.Beam(r, Scrub, f, new Vector3(c, high, mid), 0.2f);
        KitBuildings.Slab(r, KitPart.FlatRoof, Basalt, new Vector3(c - 0.9f, high - 1.3f, mid - 0.9f), new Vector3(c + 0.9f, high - 1.1f, mid + 0.9f));
        r.Begin(KitPart.Pitch, Tussock);
        r.Add(SolidShape.Dome, Tussock, new Vector3(c, high + 0.4f, mid), new Vector3(2.4f, 1.2f, 2.4f), Quaternion.identity);
        KitParts.Lashing(r, new Vector3(c, high - 0.1f, mid), 0.3f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(c, high - 0.2f, mid), new Vector3(c, 1.4f, mid), 0.03f);
        r.Begin(KitPart.Tub, Scrub);
        r.Add(SolidShape.Round, Scrub, new Vector3(c, 1f, mid), new Vector3(1f, 0.8f, 1f), Quaternion.identity);
        r.Place(KitBuildings.Furniture(Id, "windlass"), c, back - 0.8f, 180f, 0f);
        KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(0.1f, 0f, 0.1f), new Vector3(r.frontage - 0.1f, 0.12f, back - 1.5f));
        r.Door(c, 1.6f, 2.4f, 0.4f);
        r.Block(SolidShape.Pyramid, Scrub, new Vector3(0.3f, 0f, mid - 0.6f), new Vector3(r.frontage - 0.3f, high, back - 0.3f));
        r.Block(SolidShape.Cone, Tussock, new Vector3(c - 1.2f, high - 0.2f, mid - 1.2f), new Vector3(c + 1.2f, high + 1f, mid + 1.2f));
        r.Block(SolidShape.Box, Guano, new Vector3(0f, 0f, back - 1.5f), new Vector3(r.frontage, face, back));
    }

    static void EggCellar(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = 1.3f, d = r.depth - z0 - Inset, high = 2f;
        KitBuildings.Shell(r, Guano, Basalt, null, x0, z0, w, d, high, 0.45f, 0f, new[] { new KitOpening(w * 0.5f - 0.45f, 0.9f, 1.8f) });
        r.Door(x0 + w * 0.5f, 0.9f, 1.8f, z0);
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(0f, 0f, z0 + d), new Vector3(r.frontage, 4.6f, r.depth));
        r.Begin(KitPart.Pitch, Tussock);
        r.Add(SolidShape.Dome, Tussock, new Vector3(x0 + w * 0.5f, high + 0.55f, z0 + d * 0.5f), new Vector3(w + 0.3f, 1.1f, d + 0.3f), Quaternion.identity);
        var cleit = KitBuildings.Furniture(Id, "cleit");
        r.Place(cleit, x0 + 0.9f, 0.75f, 0f, 0f);
        r.Place(cleit, x0 + w - 0.9f, 0.75f, 0f, 0f);
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, r.depth));
        r.Block(SolidShape.Dome, Tussock, new Vector3(x0 - 0.15f, high, z0 - 0.15f), new Vector3(x0 + w + 0.15f, high + 1.1f, z0 + d + 0.15f));
    }

    static void NetLoft(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = 0.9f, d = r.depth - z0 - Inset, low = 2.8f, loft = 3.05f, top = 5.45f, cx = x0 + w * 0.5f;
        KitParts.Wall(r, Guano, Basalt, Basalt, new Vector3(x0, 0f, z0), true, w, low, 0.5f, 0.4f, KitBuildings.Front(r, w, w * 0.5f, 2, 1f));
        r.Door(cx, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, 0f, z0 + d - 0.4f), new Vector3(x0 + w, 6.4f, z0 + d));
        Rock(r, x0, z0 + 0.5f, w, d - 0.9f, low);
        KitBuildings.Slab(r, KitPart.FlatRoof, Basalt, new Vector3(x0 - 0.1f, low, z0), new Vector3(x0 + w + 0.1f, loft, z0 + d - 0.4f));
        foreach (float x in new[] { x0 + 0.2f, x0 + w - 0.2f })
            foreach (float z in new[] { z0 + 0.2f, z0 + d - 0.6f })
                KitParts.Post(r, Scrub, new Vector3(x, loft, z), top - loft, 0.1f);
        KitParts.Beam(r, Scrub, new Vector3(x0, top - 0.05f, z0 + 0.2f), new Vector3(x0 + w, top - 0.05f, z0 + 0.2f), 0.08f);
        KitParts.Panel(r, CityLooks.Rope, new Vector3(x0 + 0.3f, 3.4f, z0 + 0.18f), new Vector3(cx - 0.2f, top - 0.15f, z0 + 0.22f));
        KitParts.Panel(r, CityLooks.Rope, new Vector3(cx + 0.3f, 3.9f, z0 + 0.18f), new Vector3(x0 + w - 0.3f, top - 0.15f, z0 + 0.22f));
        r.Begin(KitPart.Pitch, Tussock);
        r.Add(SolidShape.Box, Tussock, new Vector3(cx, top + 0.15f, z0 + (d - 0.4f) * 0.5f), new Vector3(w + 0.2f, 0.15f, d - 0.5f), Quaternion.Euler(-8f, 0f, 0f), 400);
        KitParts.Beam(r, Scrub, new Vector3(cx, 5.1f, z0 + 0.4f), new Vector3(cx, 5.1f, 0.15f), 0.1f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(cx, 5.05f, 0.2f), new Vector3(cx, 3.4f, 0.2f), 0.03f);
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, loft, z0 + d));
        r.Block(SolidShape.Box, Scrub, new Vector3(x0, loft, z0), new Vector3(x0 + w, top + 0.3f, z0 + d));
    }

    static void EggSeller(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, face = r.depth - 1.2f, high = 4.2f, shade = 2.3f;
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, 0f, face), new Vector3(x0 + w, high, r.depth - 0.1f));
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(x0 + w - 1.8f, 0f, face - 0.02f), new Vector3(x0 + w - 0.9f, 1.9f, face));
        KitBuildings.Slab(r, KitPart.FlatRoof, Basalt, new Vector3(x0 - 0.1f, high, face - 0.3f), new Vector3(x0 + w + 0.1f, high + 0.2f, r.depth - 0.1f));
        KitParts.Post(r, Scrub, new Vector3(x0 + 0.15f, 0f, 0.45f), shade, 0.1f);
        KitParts.Post(r, Scrub, new Vector3(x0 + w - 0.15f, 0f, 0.45f), shade, 0.1f);
        KitParts.Beam(r, Scrub, new Vector3(x0 + 0.1f, shade, 0.45f), new Vector3(x0 + w - 0.1f, shade, 0.45f), 0.07f);
        r.Begin(KitPart.Pitch, Tussock);
        r.Add(SolidShape.Box, Tussock, new Vector3(x0 + w * 0.5f, shade + 0.25f, (face + 0.3f) * 0.5f), new Vector3(w, 0.15f, face - 0.3f), Quaternion.Euler(-6f, 0f, 0f), 400);
        r.Door(x0 + w * 0.5f, 1.6f, 2.1f, 0.3f);
        KitBuildings.Sign(r, Scrub, Basalt, Egg, new Vector3(x0 + 0.3f, 2.2f, Inset), 1f, SolidShape.Dome, new Vector3(0.24f, 0.3f, 0.24f));
        r.sign = "an egg";
        KitBuildings.Inner(r, Burrow, null, x0, 0.3f, w, face - 0.3f, 0.1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "egg stall"), x0 + 1.5f, face - 0.6f, 0f);
        r.Place(KitBuildings.Furniture(Id, "egg basket"), x0 + w - 0.6f, face - 0.9f, 0f);
        r.Place(KitBuildings.Furniture(Id, "egg basket"), x0 + 0.6f, 0.9f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, face), new Vector3(x0 + w, high + 0.2f, r.depth - 0.1f));
        r.Block(SolidShape.Box, Tussock, new Vector3(x0, shade - 0.1f, 0.3f), new Vector3(x0 + w, shade + 0.6f, face));
    }

    static void FeatherSeller(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = 1f, d = r.depth - z0 - Inset, high = 2.6f, roof = high + 0.25f, frame = 2.5f, door = 1f;
        KitParts.Wall(r, Guano, Basalt, Basalt, new Vector3(x0, 0f, z0), true, w, high, 0.5f, 0.4f, new KitOpening(door - KitBuildings.DoorWide * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh), new KitOpening(w - 2.4f, 1.6f, 1f, 1f));
        r.Door(x0 + door, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, 0f, z0 + d - 0.4f), new Vector3(x0 + w, high, z0 + d));
        Rock(r, x0, z0 + 0.5f, w, d - 0.9f, high);
        KitBuildings.Slab(r, KitPart.FlatRoof, Basalt, new Vector3(x0 - 0.1f, high, z0 - 0.4f), new Vector3(x0 + w + 0.1f, roof, z0 + d));
        foreach (float z in new[] { z0 + 0.5f, z0 + d - 0.6f })
        {
            KitParts.Post(r, Scrub, new Vector3(x0 + 0.2f, roof, z), frame, 0.08f);
            KitParts.Post(r, Scrub, new Vector3(x0 + w - 0.2f, roof, z), frame, 0.08f);
            KitParts.Beam(r, Scrub, new Vector3(x0 + 0.15f, roof + frame - 0.05f, z), new Vector3(x0 + w - 0.15f, roof + frame - 0.05f, z), 0.06f);
            KitParts.Panel(r, Feather, new Vector3(x0 + 0.35f, roof + frame - 0.9f, z - 0.03f), new Vector3(x0 + w - 0.35f, roof + frame - 0.12f, z + 0.03f));
        }
        KitBuildings.Sign(r, Scrub, Basalt, Feather, new Vector3(x0 + 0.1f, 2.4f, Inset), 1f, SolidShape.Prism, new Vector3(0.12f, 0.6f, 0.04f));
        r.sign = "a feather";
        KitBuildings.Inner(r, Burrow, null, x0, z0, w, d, 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "feather bed"), x0 + w - 1.4f, z0 + d - 0.95f, 0f);
        r.Place(KitBuildings.Furniture(Id, "egg basket"), x0 + 0.9f, z0 + d - 0.75f, 0f);
        r.Place(KitBuildings.Furniture(Id, "egg basket"), x0 + 1.6f, z0 + d - 0.75f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, roof, z0 + d));
        r.Block(SolidShape.Box, Feather, new Vector3(x0 + 0.2f, roof, z0 + 0.4f), new Vector3(x0 + w - 0.2f, roof + frame, z0 + d - 0.5f));
    }

    static void GuanoTrader(KitRecipe r)
    {
        float x0 = Inset, bw = 3.8f, z0 = 0.6f, d = r.depth - z0 - Inset, high = 2.8f, scale = x0 + bw + 1.1f;
        KitBuildings.Shell(r, Basalt, Guano, null, x0, z0, bw, d, high, 0.5f, 0f, new[] { new KitOpening(0.6f, 1.6f, 2.2f) });
        r.Door(x0 + 1.4f, 1.6f, 2.2f, z0);
        KitParts.FlatRoof(r, Basalt, Guano, new Vector3(x0 - 0.1f, high, z0 - 0.1f), bw + 0.2f, d + 0.2f, 0.2f, 0.3f, 0.2f);
        KitParts.Post(r, Scrub, new Vector3(scale, 0f, 1f), 2f, 0.1f);
        KitParts.Beam(r, Scrub, new Vector3(scale - 0.6f, 1.95f, 1f), new Vector3(scale + 0.6f, 1.95f, 1f), 0.06f);
        foreach (float x in new[] { scale - 0.55f, scale + 0.55f })
        {
            KitParts.Beam(r, CityLooks.Rope, new Vector3(x, 1.92f, 1f), new Vector3(x, 1.2f, 1f), 0.02f);
            KitParts.Tub(r, Scrub, new Vector3(x, 0.9f, 1f), 0.4f, 0.3f);
        }
        r.Begin(KitPart.Panel, CityLooks.Cloth);
        for (int k = 0; k < 5; k++)
        {
            float x = x0 + bw + 0.3f + (k % 2) * 0.65f, y = (k / 2) * 0.4f, z = 2f + (k / 2) * 0.15f;
            if (k == 4) x += 0.3f;
            r.Box(CityLooks.Cloth, new Vector3(x, y, z), new Vector3(x + 0.6f, y + 0.4f, z + 0.9f));
        }
        KitBuildings.Sign(r, Scrub, Basalt, CityLooks.Cloth, new Vector3(x0 + bw - 0.1f, 2.6f, z0 - 0.1f), -1f, SolidShape.Box, new Vector3(0.3f, 0.35f, 0.2f));
        r.sign = "a sack";
        KitBuildings.Inner(r, Burrow, null, x0, z0, bw, d, 0.5f, 0f);
        r.Begin(KitPart.Panel, CityLooks.Cloth);
        r.Box(CityLooks.Cloth, new Vector3(x0 + 0.55f, 0.05f, z0 + d - 1.3f), new Vector3(x0 + 1.15f, 0.45f, z0 + d - 0.55f));
        r.Place(KitBuildings.Furniture(Id, "basalt table"), x0 + bw - 1.2f, z0 + d - 1f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Basalt, new Vector3(x0, 0f, z0), new Vector3(x0 + bw, high + 0.5f, z0 + d));
        r.Block(SolidShape.Box, CityLooks.Cloth, new Vector3(x0 + bw + 0.3f, 0f, 0.9f), new Vector3(r.frontage - 0.05f, 2f, 3.2f));
    }

    static void Fishmonger(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = 1.2f, d = r.depth - z0 - Inset, high = 2.4f, pier = 0.7f, lintel = high + 0.35f, cx = x0 + w * 0.5f;
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + pier, high, z0 + 0.7f));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0 + w - pier, 0f, z0), new Vector3(x0 + w, high, z0 + 0.7f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(x0 - 0.1f, high, z0 - 0.2f), new Vector3(x0 + w + 0.1f, lintel, z0 + 0.8f));
        Rock(r, x0, z0 + 0.7f, w, d - 1.1f, lintel);
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, lintel, z0), new Vector3(x0 + w, lintel + 0.6f, z0 + d - 0.4f));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, 0f, z0 + d - 0.4f), new Vector3(x0 + w, 5.5f, z0 + d));
        r.Door(cx, w - pier * 2f - 0.2f, high - 0.1f, z0);
        foreach (float x in new[] { x0 + 0.2f, x0 + w - 1.8f })
        {
            KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(x + 0.5f, 0f, 0.4f), new Vector3(x + 1.1f, 0.75f, 0.9f));
            KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(x, 0.75f, 0.3f), new Vector3(x + 1.6f, 0.88f, 1f));
        }
        KitParts.Tub(r, Scrub, new Vector3(x0 + 0.6f, 0.88f, 0.65f), 0.45f, 0.25f);
        KitParts.Tub(r, Scrub, new Vector3(x0 + w - 0.6f, 0.88f, 0.65f), 0.45f, 0.25f);
        KitBuildings.Sign(r, Scrub, Basalt, Guano, new Vector3(x0 + 0.3f, 2.3f, Inset), 1f, SolidShape.Prism, new Vector3(0.5f, 0.18f, 0.06f));
        r.sign = "a fish";
        KitBuildings.Inner(r, Burrow, null, x0, z0, w, d, 0.4f, 0f);
        r.Place(KitBuildings.Furniture(Id, "cistern"), x0 + w - 1.1f, z0 + d - 1.05f, 0f);
        r.Place(KitBuildings.Furniture(Id, "basalt table"), x0 + 1.2f, z0 + d - 0.85f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, lintel + 0.6f, z0 + d));
        r.Block(SolidShape.Box, Guano, new Vector3(x0, lintel + 0.6f, z0 + d - 0.4f), new Vector3(x0 + w, 5.5f, z0 + d));
    }

    static void Inn(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = 1.2f, d = r.depth - z0 - Inset, high = 5.8f, deck = 2.9f;
        KitParts.Wall(r, Guano, Basalt, Basalt, new Vector3(x0, 0f, z0), true, w, high, 0.5f, 0.4f, KitBuildings.Front(r, w, w * 0.5f, 3, 1f, 3.6f));
        r.Door(x0 + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        Cave(r, x0, z0, w, d, high);
        Rock(r, x0, z0 + 0.5f, w, d - 0.9f, high);
        KitBuildings.Slab(r, KitPart.FlatRoof, Basalt, new Vector3(x0 - 0.1f, high, z0 - 0.4f), new Vector3(x0 + w + 0.1f, high + 0.25f, z0 + 0.5f));
        float landing = x0 + 4.5f;
        KitParts.Decking(r, Scrub, new Vector3(x0 + 0.4f, deck, 0.2f), landing - x0 - 0.4f, z0 - 0.2f, 0.08f, 0.3f, false);
        foreach (float x in new[] { x0 + 1.4f, x0 + 2.6f })
            KitParts.Beam(r, Scrub, new Vector3(x, deck - 0.6f, z0), new Vector3(x, deck, 0.35f), 0.08f);
        foreach (float x in new[] { x0 + 0.45f, landing - 0.05f })
            KitParts.Post(r, Scrub, new Vector3(x, deck + 0.08f, 0.25f), 0.9f, 0.06f);
        KitParts.Beam(r, Scrub, new Vector3(x0 + 0.4f, deck + 0.95f, 0.25f), new Vector3(landing, deck + 0.95f, 0.25f), 0.05f);
        KitParts.Stair(r, Basalt, Guano, new Vector3(landing, 0f, 0.3f), 0.8f, x0 + w - 0.3f - landing, 0f, deck + 0.08f, false, false);
        KitBuildings.Sign(r, Scrub, Basalt, Guano, new Vector3(x0 + 0.1f, 2.75f, Inset), 1f, SolidShape.Round, new Vector3(0.22f, 0.25f, 0.22f));
        r.sign = "a cup";
        KitBuildings.Inner(r, Burrow, null, x0, z0, w, d, 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "basalt hearth"), x0 + 1.4f, z0 + d - 0.95f, 180f);
        r.Place(KitBuildings.Furniture(Id, "basalt table"), x0 + w * 0.5f, z0 + d * 0.5f + 0.1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "basalt seat"), x0 + w * 0.5f, z0 + d - 0.9f, 0f);
        r.Place(KitBuildings.Furniture(Id, "feather bed"), x0 + w - 1.5f, z0 + d - 0.95f, 0f);
        r.Place(KitBuildings.Furniture(Id, "oil bowl"), x0 + 0.8f, z0 + 0.9f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 1.5f, z0 + d));
        r.Block(SolidShape.Box, Scrub, new Vector3(x0 + 0.4f, 0f, 0.2f), new Vector3(x0 + w - 0.3f, deck + 1f, z0));
    }

    static void RockStore(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = 1.4f, d = r.depth - z0 - Inset, high = 6.6f, cx = x0 + w * 0.5f;
        var front = new[] { new KitOpening(w * 0.5f - 1.2f, 2.4f, 2.6f), new KitOpening(w * 0.5f - 0.7f, 1.4f, 1.8f, 3.6f), new KitOpening(1.2f, 0.8f, 1f, 3.8f), new KitOpening(w - 2f, 0.8f, 1f, 3.8f) };
        KitParts.Wall(r, Guano, Basalt, Basalt, new Vector3(x0, 0f, z0), true, w, high, 0.6f, 0.4f, front);
        r.Door(cx, 2.4f, 2.6f, z0);
        Cave(r, x0, z0, w, d, high);
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, 0f, z0 + 0.6f), new Vector3(x0 + 0.6f, high, z0 + d - 0.4f));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0 + w - 0.6f, 0f, z0 + 0.6f), new Vector3(x0 + w, high, z0 + d - 0.4f));
        KitBuildings.Slab(r, KitPart.FlatRoof, Basalt, new Vector3(cx - 1.2f, 3.45f, z0 - 0.9f), new Vector3(cx + 1.2f, 3.6f, z0));
        KitParts.Beam(r, Scrub, new Vector3(cx, 5.8f, z0 + 0.4f), new Vector3(cx, 5.8f, 0.3f), 0.14f);
        KitParts.Lashing(r, new Vector3(cx, 5.8f, 0.4f), 0.14f, false);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(cx, 5.75f, 0.4f), new Vector3(cx, 3.8f, 0.4f), 0.03f);
        r.Place(KitBuildings.Furniture(Id, "cleit"), x0 + 1f, 0.8f, 0f, 0f);
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 1.5f, z0 + d));
        r.Block(SolidShape.Box, Basalt, new Vector3(cx - 1.2f, 3.45f, z0 - 0.9f), new Vector3(cx + 1.2f, 3.6f, z0));
    }

    static void SkyBurialLedge(KitRecipe r)
    {
        float wide = r.frontage, deep = r.depth, c = wide * 0.5f;
        KitParts.Floor(r, Basalt, new Vector3(0.2f, 0f, 0.5f), new Vector3(wide - 0.2f, 0.12f, deep - 0.2f));
        var rail = KitBuildings.Furniture(Id, "ledge rail");
        r.Place(rail, c - 2.4f, 0.3f, 0f, 0f);
        r.Place(rail, c + 2.4f, 0.3f, 0f, 0f);
        r.Door(c, 2f, 2.2f, 0.3f, 0f);
        KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(0.2f, 0f, 0.15f), new Vector3(c - 3.7f, 0.6f, 0.45f));
        KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(c + 3.7f, 0f, 0.15f), new Vector3(wide - 0.2f, 0.6f, 0.45f));
        int seed = 0;
        foreach (float fz in new[] { 0.42f, 0.6f, 0.78f })
            foreach (float fx in new[] { 0.18f, 0.36f, 0.64f, 0.82f })
            {
                float x = wide * fx, z = deep * fz;
                KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(x - 0.5f, 0.12f, z - 1.1f), new Vector3(x + 0.5f, 0.7f, z + 1.1f));
                KitParts.Footing(r, Basalt, new Vector3(x, 0.12f, z - 1.6f), 0.22f, 0.32f, seed++, 5);
                KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(x - 0.15f, 0.35f, z - 1.75f), new Vector3(x + 0.15f, 0.65f, z - 1.45f));
                if (seed % 2 == 0) KitParts.Post(r, Scrub, new Vector3(x + 0.7f, 0.12f, z + 1.3f), 3.2f, 0.12f);
            }
        for (float x = 1.4f; x < wide - 1.2f; x += 2.5f) r.Place(rail, x, deep - 0.4f, 0f, 0f);
        var seat = KitBuildings.Furniture(Id, "basalt seat");
        r.Place(seat, 1f, deep * 0.5f, 270f, 0.12f);
        r.Place(seat, wide - 1f, deep * 0.5f, 90f, 0.12f);
        r.Block(SolidShape.Box, Basalt, new Vector3(0.2f, 0f, 0.15f), new Vector3(wide - 0.2f, 0.7f, deep - 0.2f));
    }

    static void FishLanding(KitRecipe r)
    {
        float wide = r.frontage, deep = r.depth, rack0 = deep * 0.55f, rack1 = deep * 0.8f;
        KitParts.Floor(r, Basalt, new Vector3(0.3f, 0f, 0.3f), new Vector3(wide - 0.3f, 0.15f, deep));
        KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(0.3f, 0f, 2.5f), new Vector3(0.6f, 0.5f, deep));
        KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(wide - 0.6f, 0f, 2.5f), new Vector3(wide - 0.3f, 0.5f, deep));
        r.Door(1.8f, 1.4f, 2.2f, 0.3f, 0.15f);
        r.Place(KitBuildings.Furniture(Id, "windlass"), wide - 1.4f, 1.2f, 0f, 0.15f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(wide - 1.4f, 0.85f, 1.7f), new Vector3(wide * 0.5f, 0.3f, rack1), 0.03f);
        KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(0.8f, 0.15f, deep * 0.32f), new Vector3(1.2f, 0.8f, deep * 0.32f + 0.7f));
        KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(2.4f, 0.15f, deep * 0.32f), new Vector3(2.8f, 0.8f, deep * 0.32f + 0.7f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(0.7f, 0.8f, deep * 0.32f - 0.05f), new Vector3(2.9f, 0.92f, deep * 0.32f + 0.75f));
        for (int k = 0; k < 3; k++) KitParts.Tub(r, Scrub, new Vector3(3.5f + k * 0.55f, 0.15f, deep * 0.32f + 0.35f), 0.45f, 0.45f);
        foreach (float x in new[] { 1f, wide - 1f })
            foreach (float z in new[] { rack0, rack1 })
                KitParts.Post(r, Scrub, new Vector3(x, 0.15f, z), 2.2f, 0.1f);
        foreach (float z in new[] { rack0, rack1 })
            KitParts.Beam(r, Scrub, new Vector3(0.95f, 2.3f, z), new Vector3(wide - 0.95f, 2.3f, z), 0.08f);
        for (float x = 1.6f; x < wide - 1.2f; x += 0.9f)
            KitParts.Beam(r, CityLooks.Rope, new Vector3(x, 2.25f, rack0), new Vector3(x, 2.25f, rack1), 0.02f);
        r.Block(SolidShape.Box, Basalt, new Vector3(0.3f, 0f, 0.3f), new Vector3(wide - 0.3f, 0.5f, deep));
        r.Block(SolidShape.Box, Scrub, new Vector3(0.95f, 0.15f, rack0), new Vector3(wide - 0.95f, 2.35f, rack1));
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

    static void Workshop(KitRecipe r) => KitWorkshop.Make(r, new WorkshopOf { wall = Guano, corner = Basalt, plinth = null, roof = Tussock, frame = Scrub, bench = Basalt, stock = Scrub, trade = Egg, kind = WorkshopRoof.Gable, high = 2.4f, awning = 0.6f, rise = 1.6f, tradeShape = SolidShape.Round, tradeSize = new Vector3(0.6f, 0.5f, 0.6f) });
}

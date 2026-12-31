using UnityEngine;

// The cliff city of the birds (C31; the bird mountain's great settlement in Sites, "houses cut in the cliff among a million nests; guano traders"): fronts of guano-white rock in blocks with basalt corners closing caves cut back into the cliff, basalt sills and ledges, floors of burrow earth, tussock-grass thatch on the porches, low scrub for poles and rails, feathers for bedding and eggs for its trade, plank and tar bought in for the ships; a recipe of its own for each of the cliff theme's building types (C36): the gallery house, the nest-ledge hut, the gannet hall, the cave slip (the yard, a sea cave at the cliff's foot with the ship on her slip), the guano store, the rope lift house, the egg cellar, the net loft, the egg seller, the feather seller, the guano trader, the fishmonger, the inn, the rock store, the sky burial ledge and the fish landing; the egg market on its gallery, the nest gallery and the cliff stair; and its furniture, basalt seats, feather beds on stone shelves, basalt tables, scrub egg baskets, fulmar-oil lamps in basalt bowls, the basalt hearth, egg stalls under tussock shades, the lift's windlass, a cistern, and its signs: an egg hung from a scrub bracket over a board whose letters are pecked into basalt and whitened. The shops are in RookeryShops, the works and stores in RookeryWorkBuildings, the furniture in RookeryFurniture.
public static class RookeryKit
{
    const string Id = "rookery";
    internal const string Guano = "rookery.guano", Basalt = "rookery.basalt", Burrow = "rookery.burrow", Tussock = "rookery.tussock", Scrub = "rookery.scrub", Feather = "rookery.feather", Egg = "rookery.egg";
    const float Inset = 0.3f;

    public static readonly KitCity City = RookeryStreetKit.Filled(new KitCity(Id, "birdmount", "rookerycity", "the cliff city of the birds", "letters pecked into a basalt slab and whitened with guano",
        new[]
        {
            new KitType("gallery house", BuildingRole.House, false, 6f, 4f, GalleryHouse, "a two-floored front of guano-white blocks with basalt corners on the gallery, closing rooms cut back into the cliff, a basalt ledge at each floor, a nest ledge on its face, a tussock-thatched porch on some") { floors = 2 },
            new KitType("nest-ledge hut", BuildingRole.PoorHouse, false, 4f, 3.5f, NestLedgeHut, "the poor's hut among the nests: a low dry-stone basalt hut under a tussock turf dome, its door to one side and a nest ledge built into its face"),
            new KitType("gannet hall", BuildingRole.Great, true, 18f, 12f, GannetHall, "the great building: a hall cut deep into the cliff behind a tall white front and a gallery, where the guano traders meet") { floors = 2 },
            new KitType("egg market", BuildingRole.Market, true, 16f, 8f, Market, "a long gallery of decking on scrub posts along the cliff, egg stalls under tussock shades"),
            new KitType("guano store", BuildingRole.Works, false, 8f, 6f, RookeryWorkBuildings.GuanoStore, "a cave closed with a basalt wall and a wide door behind a drying floor, a heap of guano and its sacks out front") { trade = "guano trader", smoky = true },
            new KitType("rope lift house", BuildingRole.Works, false, 4f, 4f, RookeryWorkBuildings.RopeLiftHouse, "a tall frame of scrub poles over the drop with a basket on its rope, the windlass under a basalt hood against the cliff behind"),
            new KitType("egg cellar", BuildingRole.Works, false, 6f, 4f, RookeryWorkBuildings.EggCellar, "eggs kept cool in the rock: a low white front under a tussock turf mound, a cleit either side of its door"),
            new KitType("net loft", BuildingRole.Works, false, 6f, 4f, RookeryWorkBuildings.NetLoft, "a white front with the cave behind and, on the rock above it, an open loft of scrub poles under a tussock lean-to where the nets hang, a hoist beam out over the door") { floors = 2, trade = "net maker", noisy = true },
            new KitType("cave slip", BuildingRole.Shipyard, false, CityThemes.YardWide, CityThemes.YardDeep, RookeryWorkBuildings.CaveSlip, "the yard: a sea cave at the cliff's foot, its mouth walled white on the street with a door, a basalt-paved slip running out of it down to the water, the ship on keel blocks with scrub shores at her sides, bought plank and tar beside her, windlasses in the cave to haul her up"),
            new KitType("egg seller", BuildingRole.Shop, true, 6f, 4f, RookeryShops.EggSeller, "the egg shop: a court under a tussock shade on scrub poles before a white rock face with a dark door into its cave, the egg stall against the rock and baskets on the burrow floor") { sign = "an egg", word = "egg shop" },
            new KitType("feather seller", BuildingRole.Shop, true, 6f, 4f, RookeryShops.FeatherSeller, "where down is sorted and quilts sewn: a low white front under a flat basalt roof, two scrub frames of feathers drying in the wind on the roof, a quilt on the shelf bed within") { sign = "a feather", word = "feather shop" },
            new KitType("guano trader", BuildingRole.Shop, true, 6f, 4f, RookeryShops.GuanoTrader, "the guano shop: a narrow low hut of dark basalt with a whitened parapet and a wide door, beside it a scrub balance with its two baskets and a pile of sacks in the open") { sign = "a sack", word = "guano shop" },
            new KitType("fishmonger", BuildingRole.Shop, true, 6f, 4f, RookeryShops.Fishmonger, "the fish shop: a cave mouth open between two white piers under a basalt lintel, the cliff rising sheer behind, gutting slabs with their fish baskets either side of the way in, a cistern within") { sign = "a fish", word = "fish shop" },
            new KitType("inn", BuildingRole.Shop, true, 8f, 5f, RookeryShops.Inn, "a tall two-floored white front with a scrub balcony on brackets over its door and a basalt stair up to it, a hearth, a seat, a table and a feather bed in the rock behind") { floors = 2, zone = CityZone.Waterfront, sign = "a cup", word = "inn" },
            new KitType("rock store", BuildingRole.Store, false, 10f, 16f, RookeryWorkBuildings.RockStore, "the city's store: a deep cave behind a tall white front with a wide door below, a loading door above on a basalt ledge and a scrub hoist beam over it, a cleit by the door") { floors = 2 },
            new KitType("sky burial ledge", BuildingRole.Sacred, false, 24f, 24f, SkyBurialLedge, "the sacred ground: a basalt-paved ledge entered between two ledge rails, rows of laying slabs for the dead with a cairn at each head and perching posts for the birds, a rail along the drop"),
            new KitType("fish landing", BuildingRole.Works, false, 6f, 12f, RookeryWorkBuildings.FishLanding, "a basalt-paved landing running down into the water, a windlass at its head to haul the boats up, a gutting slab, fish baskets and a scrub rack of drying lines") { zone = CityZone.Waterfront, trade = "fisher", water = true, wades = true },
            new KitType("nest gallery", BuildingRole.Street, false, 12f, 2.4f, RookeryFurniture.Gallery, "a walk of decking on scrub brackets along the cliff among the nests"),
            new KitType("cliff stair", BuildingRole.Street, false, 2.4f, 10f, RookeryFurniture.Stair, "a stair of basalt steps up the cliff face between white cheeks"),
            new KitType("workshop", BuildingRole.Works, false, 6f, 4f, Workshop, "a guano-white front open to the gallery under a steep tussock gable, its room cut back into the rock, a basalt bench at the ledge edge, scrub racked inside and an egg basket by the bench") { floors = 2 },
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Seat, "basalt seat", 1.2f, 1f, RookeryFurniture.Seat, "a ledge seat: a slab left jutting from the rock when the room was cut, nothing under it, sat on with the legs hanging, a tussock cushion; sit"),
            KitType.Piece(FurnitureKind.Bed, "feather bed", 2f, 1.1f, RookeryFurniture.Bed, "a shelf cut in the cliff: a basalt shelf jutting from the rock under an overhang, a feather quilt on it; lie"),
            KitType.Piece(FurnitureKind.Table, "basalt table", 1.3f, 0.9f, RookeryFurniture.Table, "a slab jutting from a rock pillar at a table's height, a scrub strut wedged under its edge"),
            KitType.Piece(FurnitureKind.Store, "cleit", 1.2f, 1f, RookeryFurniture.Cleit, "a cleit: a little dry-stone basalt hut with gaps left in its courses and a tussock turf cap, where the wind dries the birds and eggs are kept"),
            KitType.Piece(FurnitureKind.Lamp, "oil bowl", 0.4f, 0.4f, RookeryFurniture.Lamp, "seabird oil burning in a basalt bowl on a scrub stand"),
            KitType.Piece(FurnitureKind.Hearth, "basalt hearth", 1.4f, 1f, RookeryFurniture.Hearth, "a hearthstone behind a curved wind wall of basalt stones, open away from the cliff's wind, tussock for the fire"),
            KitType.Piece(FurnitureKind.MarketStall, "egg stall", 2f, 1.2f, RookeryFurniture.Stall, "a counter ledge between a stub of rock and a pier under an overhang, egg baskets on it, room behind it for who sells"),
            KitType.Piece("", "windlass", 1.6f, 1f, RookeryFurniture.Windlass, "the lift's drum on two basalt blocks, its rope down the cliff",
                "at the head of every lift between the ledges and at the landing", "turn the drum's ends with both hands to bring the lift up; a second pair of hands makes it quick"),
            KitType.Piece(FurnitureKind.Water, "cistern", 1.2f, 1.2f, RookeryFurniture.Cistern, "a basalt-walled cistern catching rain off the rock"),
            KitType.Piece("", "ledge rail", 2.4f, 0.3f, RookeryFurniture.Rail, "a scrub rail on posts at a ledge's edge, leaned on to watch the birds",
                "along every ledge street's open edge", "lean on it to look down the cliff; hold it with a hand in the wind; sit"),
            KitType.Piece("", "egg basket", 0.6f, 0.6f, RookeryFurniture.Basket, "a fowler's basket: a deep scrub-wicker basket with a rope bail and its coil of line, lowered over the edge to the nest ledges",
                "on every gallery porch, by the windlasses and at the egg sellers'", "take its line in both hands and lower it over a ledge's edge to a fowler below, or haul it up full; carry it by its bail"),
            KitType.Piece("", "nest ledge", 2f, 0.5f, RookeryFurniture.NestLedge, "a face of basalt cut with rows of little ledges and holes where the birds are let nest within a fowler's reach",
                "on the gallery houses' fronts and at the nest-ledge huts", "reach into a ledge with one hand and take an egg, or leave it; a marked ledge is someone's"),
            KitType.Piece(FurnitureKind.Sign, "sign", 0.9f, 0.5f, RookeryFurniture.SignPiece, "a pecked basalt slab stood leaning against the rock on a step, a guano-whitened egg in a cup on its top"),
        })
    {
        paving = new PavingSubstance(SubstanceKind.Basalt, PavingLaying.Flags),
        floors = KitFloors.FlaggedMain,
        earthwork = new("rookery.basalt", CityLooks.CliffBare, CityLooks.Mossed, "rookery.guano", "rookery.basalt", "rookery.basalt", CityLooks.CliffDeep, "rookery.basalt", CityLooks.CliffBare, CityLooks.CliffDeep, CityLooks.CliffDeep, "rookery.guano", "rookery.tussock") { face = CityLooks.BlackCourse, step = CityLooks.BasaltBlocks, post = Scrub, roped = CityLooks.Rope, hewn = CityLooks.LedgeRock, hewnSides = new[] { CityLooks.CliffBare, CityLooks.CliffDeep, CityLooks.CliffWorn } },
        braced = true,
        dyes = new Color[] { new(0.66f, 0.54f, 0.3f), new(0.43f, 0.46f, 0.48f), new(0.48f, 0.34f, 0.28f) },
        dress = (r, street, house) => HillLooks.On ? HillLooks.Cliff.Fewer(SevenCitiesDress.Cliff.Of(r, street, house)) : SevenCitiesDress.Cliff.Of(r, street, house),
        streetWall = CityLooks.BlackCourse,
        livingRock = CityLooks.LedgeRock,
        hill = HillLooks.Cliff,
        underFloor = Basalt,
        waiting = new[] { "gallery house", "nest-ledge hut", "gannet hall", "egg market", "guano store", "rope lift house", "egg cellar", "net loft", "cave slip", "egg seller", "feather seller", "guano trader", "rock store", "sky burial ledge" },
    });

    internal static void Cave(KitRecipe r, float x0, float z0, float w, float d, float high)
    {
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, 0f, z0 + d - 0.4f), new Vector3(x0 + w, high + 1.5f, z0 + d));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, high, z0), new Vector3(x0 + w, high + 1.5f, z0 + d - 0.4f));
        Rock(r, x0, z0 + 0.5f, w, d - 0.9f, high);
    }

    internal static void Rock(KitRecipe r, float x0, float z0, float w, float d, float high)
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

    static void Workshop(KitRecipe r) => KitWorkshop.Make(r, new WorkshopOf { wall = Guano, corner = Basalt, plinth = null, roof = Tussock, frame = Scrub, bench = Basalt, stock = Scrub, trade = Egg, kind = WorkshopRoof.Gable, high = 2.4f, awning = 0.6f, rise = 1.6f, tradeShape = SolidShape.Round, tradeSize = new Vector3(0.6f, 0.5f, 0.6f) });
}

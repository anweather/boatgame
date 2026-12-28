using UnityEngine;
using static StiltParts;

// The stilt city over the mangrove channels (C31, C36; the mangrove's great settlement in Sites, "boats for streets; a market on the water"): red mangrove stilts and poles, black mangrove planks and decks, walls of wattle daubed with grey mud and limed with burnt shell, nipa thatch, cloth dyed with tannin bark and light from honey's wax; a recipe of its own for every building type of its theme: the stilt house with its ladder, the raft hut of the poor, the tide temple, the water market, the canoe yards where the ship is built on a mud slip at the tide's edge, the smokehouse, the bark tannery, the honey store, the crab seller, the tanner's bark shop, the honey seller, the fishmonger, the inn, the stilt store on crab-guarded legs, the burial island of canoe biers behind its mooring post and the fish landing's jetty, and the walkways between; and its furniture, root stools, sleeping platforms under tannin nets, low plank tables, hung baskets and crab pots, wax candles in shells, the mud hearth box on the deck, canoe stalls moored as the market's counters, a mooring post with a shell bell, a rain barrel, and its signs: a carved crab hung from a mangrove bracket over a board whose letters are set in white shell. The shops are in StiltShops, the works and stores in StiltWorkBuildings, the furniture in StiltFurniture.
public static class StiltKit
{
    internal const string Id = "stilt";
    const float Inset = 0.4f, DeckHeight = 2.2f;

    public static readonly KitCity City = StiltStreetKit.Filled(new KitCity(Id, "mangrove", "stiltcity", "the stilt city", "letters set in white shell on a black mangrove board",
        new[]
        {
            new KitType("stilt house", BuildingRole.House, false, 5f, 8f, House, "a black mangrove deck on red mangrove stilts over the mud, mud-daubed walls limed with shell, a steep nipa roof, a ladder from the boat"),
            new KitType("raft hut", BuildingRole.PoorHouse, false, 4f, 5f, RaftHut, "the poor's house: a low nipa hut on a raft of lashed mangrove logs lying on the mud at the tide's edge, its roof down to the logs, floated when the water comes"),
            new KitType("tide temple", BuildingRole.Great, true, 16f, 16f, Temple, "the great building: a high nipa roof over a deck on the tallest stilts, its sides open to the channels, the tide marks cut on its posts"),
            new KitType("water market", BuildingRole.Market, true, 18f, 12f, Market, "a low deck over the water, nipa awnings, canoes moored along it as stalls"),
            new KitType("canoe yards", BuildingRole.Shipyard, false, CityThemes.YardWide, CityThemes.YardDeep, StiltWorkBuildings.CanoeYards, "the yard where the ship is built: a mud slip from the yard's gate down into the channel with two log ways, her keel on blocks and her bilge on mangrove shores, two tall sheer frames over her, mangrove logs and black planks stacked beside her, a canoe shed on stilts at her side"),
            new KitType("smokehouse", BuildingRole.Works, true, 6f, 8f, StiltWorkBuildings.Smokehouse, "mud walls round racks of crab and fish over a slow fire, smoke through the louvre") { trade = "fisher", smoky = true },
            new KitType("bark tannery", BuildingRole.Works, false, 8f, 10f, StiltWorkBuildings.BarkTannery, "bark pits under a nipa roof on poles, cloth hung to dry red-brown") { trade = "tanner", smoky = true },
            new KitType("honey store", BuildingRole.Works, false, 4f, 4f, StiltWorkBuildings.HoneyStore, "a little wax house on four tall legs out of the ants' and crabs' reach, a steep nipa hat, honey pots on its deck and a hive log hung beside"),
            new KitType("crab seller", BuildingRole.Shop, true, 5f, 8f, StiltShops.CrabSeller, "a low open-fronted shed on short stilts, its roof's long side to the boardwalk, a pen of stakes behind it in the water where the crabs are kept alive in pots") { sign = "a crab", word = "crab shop" },
            new KitType("tanner", BuildingRole.Shop, true, 5f, 8f, StiltShops.Tanner, "the bark shop: a roof on poles gable to the boardwalk, its sides hung with red-brown cloth, bark rolls stacked at the door and a high rail of cloth drying behind") { sign = "a bark roll", word = "bark shop" },
            new KitType("honey seller", BuildingRole.Shop, true, 5f, 8f, StiltShops.HoneySeller, "a tall mud house on stilts under a steep pyramid of nipa, a deck in front where the honey pots stand, wax candles burning inside") { sign = "a hive", word = "honey shop" },
            new KitType("fishmonger", BuildingRole.Shop, true, 5f, 8f, StiltShops.Fishmonger, "on the mud by the landing: a tall mud back wall, a long nipa awning sloping down to the boardwalk on two poles, fish hung on a rail along the front, gutting boards under it") { sign = "a fish", word = "fish shop" },
            new KitType("inn", BuildingRole.Shop, true, 8f, 10f, StiltShops.Inn, "the widest house on stilts: a verandah the width of its front, one long room under a nipa roof, sleeping platforms under nets along the back and a mud hearth in the middle") { zone = CityZone.Waterfront, sign = "a cup", word = "inn" },
            new KitType("burial island", BuildingRole.Sacred, false, 16f, 16f, BurialIsland, "a low bank of white shell where the dead lie in their canoes on biers on short stilts, round a shell cairn on a mound of mud; the mooring post with its shell bell at the landing is its gate"),
            new KitType("stilt store", BuildingRole.Store, false, 10f, 16f, StiltWorkBuildings.StiltStore, "two storeys of mud wall on tall stilts, each stilt collared in shell against the crabs, a steep roof gable to the water with a hoist beam out over it") { floors = 2 },
            new KitType("fish landing", BuildingRole.Works, false, 6f, 12f, StiltWorkBuildings.FishLanding, "a jetty on stilts wading out from the boardwalk to a broad head over the channel, a nipa shade, gutting boards and baskets on the head, a canoe tied alongside") { zone = CityZone.Waterfront, trade = "fisher", water = true, wades = true },
            new KitType("walkway", BuildingRole.Street, false, 12f, 2f, Walkway, "a plank walkway on rope between two houses' decks over a channel"),
            new KitType("spoke bell", BuildingRole.Works, false, 5f, 5f, SpokeBell, "a tall frame of four red mangrove legs on the mud with a great shell bell hung high under a steep nipa hat, a rope down from it: the ferry's bell at a spoke's end, heard and seen over the roofs") { laid = false },
            new KitType("workshop", BuildingRole.Works, false, 5f, 8f, Workshop, "a mud-daubed workshop on the boardwalk open to the street under a steep nipa awning, a blackwood bench at its front, mangrove poles racked inside and a tannin vat by the bench"),
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Seat, "root stool", 0.6f, 0.6f, StiltFurniture.Stool, "a stool of mangrove prop roots: four roots arching down from a round seat as they grow into the mud; sit"),
            KitType.Piece(FurnitureKind.Bed, "sleeping platform", 2.2f, 1.6f, StiltFurniture.Bed, "a nipa mat on the deck under a tannin-dyed net hung from the rafters in a cone against the flies, rolled away by day; lie"),
            KitType.Piece(FurnitureKind.Table, "plank table", 1.2f, 0.8f, StiltFurniture.Table, "a low black mangrove board on two plank cheeks, eaten at sitting on the deck"),
            KitType.Piece(FurnitureKind.Store, "hung shelf", 1.2f, 0.5f, StiltFurniture.HungShelf, "a plank shelf hung on four ropes from a beam, out of the damp and the crabs' reach, a nipa pot and a bundle on it"),
            KitType.Piece(FurnitureKind.Lamp, "shell candle", 0.3f, 0.3f, StiltFurniture.Candle, "a wax candle stood in a shell on a mangrove peg"),
            KitType.Piece(FurnitureKind.Hearth, "mud hearth", 1.2f, 1f, StiltFurniture.Hearth, "a mud-filled plank box on short legs so the fire never scorches the deck, a pot hung over it from a post's arm"),
            KitType.Piece(FurnitureKind.MarketStall, "canoe stall", 4f, 1.2f, StiltFurniture.CanoeStall, "a dugout moored as a stall, its goods on a board across the gunwales and in baskets and jars along it").EachItsOwn(),
            KitType.Street("dugout", 4f, 1.2f, StiltFurniture.Dugout, "a hollowed canoe with its bow and stern, tied to a pole", "in the channels and along the boardwalks"),
            KitType.Piece(FurnitureKind.Tie, "mooring post", 0.6f, 0.6f, StiltFurniture.MooringPost, "a mangrove post with a shell bell to call the ferry"),
            KitType.Piece(FurnitureKind.Water, "rain barrel", 1f, 0.8f, StiltFurniture.Barrel, "a mangrove-staved rain barrel on a plank stand under a nipa-rib gutter from the eaves; fresh water"),
            KitType.Piece(FurnitureKind.Sign, "sign", 1.4f, 0.4f, StiltFurniture.SignPiece, "a shell-lettered board hung on two ropes from a pole across two forked posts, a carved crab hanging under it"),
            KitType.Piece("", "tide stair", 1.2f, 3f, StiltFurniture.TideStair, "a black mangrove stair from a deck down to the water with a landing halfway, its foot post banded in shell at each tide's height",
                "at the water side of every stilt house, the tide temple and the water market", "walk down it to a boat whatever the tide; read the tide's height against the shell bands on its post"),
            KitType.Piece("", "crab pot", 1.4f, 0.5f, StiltFurniture.CrabPot, "crab pots hung under the house: a beam between two short stilts, three nipa pots on ropes just above the water",
                "under one stilt house in two, in the water market, in the smokehouse and in the crab seller's pen", "haul a pot up by its rope with both hands, take the crabs out, drop it back"),
            KitType.Piece("", "hive log", 1.4f, 0.6f, StiltFurniture.HiveLog, "a hollow mangrove log hung level from a post's arm, the bees' door at one end, sealed with wax at the other: honey and wax for the candles",
                "in the canoe yards, beside the honey store and on the tide temple's eaves", "hold a smoking torch to its door in one hand and lift the wax plug with the other to take a comb"),
        })
    {
        braced = true,
        floors = new KitFloors(CityFloor.Worn, CityFloor.Worn, CityFloor.Boards, 3.2f),
        earthwork = new(Black, Pale, GreyPole, null, Black, Pale, CityLooks.Opening, CityLooks.CliffBare, CityLooks.CliffWorn, CityLooks.CliffDeep, CityLooks.CliffDeep, null, CityLooks.CliffTurf) { boarded = Mangrove },
        ashore = LowHut,
        dyes = new Color[] { new(0.46f, 0.3f, 0.21f), new(0.66f, 0.54f, 0.32f), new(0.33f, 0.36f, 0.4f) },
        dress = (r, street, house) => SevenCitiesDress.Stilt.Of(r, street, house),
        streetWall = CityLooks.BlackCourse,
        underFloor = Mud,
        waiting = new[] { "stilt house", "raft hut", "tide temple", "water market", "canoe yards", "smokehouse", "bark tannery", "honey store", "crab seller", "tanner", "honey seller", "burial island", "stilt store", "spoke bell" },
    });

    internal static void Stilts(KitRecipe r, float x0, float z0, float w, float d, float deck, float every)
    {
        for (float x = x0; x <= x0 + w + 0.01f; x += w / Mathf.Max(1, Mathf.RoundToInt(w / every)))
            for (float z = z0; z <= z0 + d + 0.01f; z += d / Mathf.Max(1, Mathf.RoundToInt(d / every)))
                KitParts.Post(r, Mangrove, new Vector3(x, 0f, z), deck, 0.2f);
        KitParts.Decking(r, Black, new Vector3(x0 - 0.1f, deck, z0 - 0.1f), w + 0.2f, d + 0.2f, 0.08f, 0.3f, false);
    }

    internal static void Walls(KitRecipe r, float x0, float z0, float w, float d, float high, float door, float doorWide)
    {
        float y = r.floor, t = 0.12f;
        KitParts.Panel(r, Mud, new Vector3(x0, y, z0), new Vector3(x0 + door - doorWide * 0.5f, y + high, z0 + t));
        KitParts.Panel(r, Mud, new Vector3(x0 + door + doorWide * 0.5f, y, z0), new Vector3(x0 + w, y + high, z0 + t));
        KitParts.Panel(r, Mud, new Vector3(x0 + door - doorWide * 0.5f, y + 2f, z0), new Vector3(x0 + door + doorWide * 0.5f, y + high, z0 + t));
        KitBuildings.Slab(r, KitPart.Panel, CityLooks.Opening, new Vector3(x0 + door - doorWide * 0.5f, y, z0 + 0.03f), new Vector3(x0 + door + doorWide * 0.5f, y + 2f, z0 + 0.09f));
        KitParts.Panel(r, Mud, new Vector3(x0, y, z0 + d - t), new Vector3(x0 + w, y + high, z0 + d));
        KitParts.Panel(r, Mud, new Vector3(x0, y, z0 + t), new Vector3(x0 + t, y + high, z0 + d - t));
        KitParts.Panel(r, Mud, new Vector3(x0 + w - t, y, z0 + t), new Vector3(x0 + w, y + high, z0 + d - t));
        KitParts.Panel(r, Shell, new Vector3(x0, y + high - 0.25f, z0 - 0.02f), new Vector3(x0 + w, y + high, z0));
        foreach (float x in new[] { x0, x0 + w - 0.15f })
            foreach (float z in new[] { z0, z0 + d - 0.15f })
                KitParts.Post(r, Black, new Vector3(x + 0.075f, y, z + 0.075f), high, 0.15f);
    }

    static void House(KitRecipe r)
    {
        var v = r.variant;
        float stair = Mathf.Min(2.8f, r.depth * 0.3f), w = r.frontage - Inset * 2f, x0 = Inset, z0 = Inset + stair, d = Mathf.Min(r.depth - z0 - Inset, v.extra == 1 ? 6.4f : 7.6f);
        float deck = v.tall == 1 ? DeckHeight + 0.6f : DeckHeight;
        float porch = v.extra == 1 ? 1.4f : 0f;
        Stilts(r, x0, z0, w, d, deck, 2.2f);
        r.floor = deck + 0.08f;
        float door = v.DoorAt(0.3f, w - 0.3f, 0.9f);
        KitParts.Stair(r, Black, null, new Vector3(x0 + door - 0.45f, 0f, Inset), 0.9f, stair - 0.1f, 0f, r.floor, true);
        Walls(r, x0, z0 + porch, w, d - porch, 2.3f, door, 0.9f);
        r.Door(x0 + door, 0.9f, 2f, z0);
        if (porch > 0f)
        {
            KitParts.Post(r, Mangrove, new Vector3(x0 + 0.1f, r.floor, z0 + 0.1f), 2.1f, 0.1f);
            KitParts.Post(r, Mangrove, new Vector3(x0 + w - 0.1f, r.floor, z0 + 0.1f), 2.1f, 0.1f);
        }
        float rise = d * (0.5f + 0.04f * v.age);
        KitParts.ShingleRoof(r, Nipa, Mud, new Vector3(x0 - 0.3f, r.floor + 2.2f, z0 - 0.3f), w + 0.6f, d + 0.6f, rise, false);
        r.Place(KitBuildings.Furniture(Id, "rain barrel"), x0 + (v.door == 2 ? 0.5f : w - 0.5f), Inset + 0.45f, 0f, 0f);
        if (v.age % 2 == 0) r.Place(KitBuildings.Furniture(Id, "crab pot"), x0 + w * 0.5f, z0 + d * 0.5f, 0f, 0f);
        r.floor = 0f;
        r.Block(SolidShape.Box, Mud, new Vector3(x0, deck, z0), new Vector3(x0 + w, deck + 2.4f, z0 + d));
        r.Block(SolidShape.Prism, Nipa, new Vector3(x0 - 0.3f, deck + 2.3f, z0 - 0.3f), new Vector3(x0 + w + 0.3f, deck + 2.3f + rise, z0 + d + 0.3f), 90f);
        r.Block(SolidShape.Box, Mangrove, new Vector3(x0, 0f, z0), new Vector3(x0 + w, deck, z0 + d));
    }

    static void Temple(KitRecipe r)
    {
        float x0 = 0.6f, z0 = 3.6f, w = r.frontage - 1.2f, d = r.depth - z0 - 0.6f, deck = 3f;
        Stilts(r, x0, z0, w, d, deck, 2.5f);
        r.floor = deck + 0.08f;
        KitParts.Stair(r, Black, Mangrove, new Vector3(x0 + w * 0.5f - 1.5f, 0f, 0.3f), 3f, z0 - 0.4f, 0f, r.floor, true);
        for (float x = x0; x <= x0 + w + 0.01f; x += w / 4f)
        {
            if (Mathf.Abs(x - (x0 + w * 0.5f)) > 1f) KitParts.Post(r, Mangrove, new Vector3(x, r.floor, z0), 3.4f, 0.3f);
            KitParts.Post(r, Mangrove, new Vector3(x, r.floor, z0 + d), 3.4f, 0.3f);
        }
        KitParts.Panel(r, Shell, new Vector3(x0, r.floor, z0 + d - 0.2f), new Vector3(x0 + w, r.floor + 1.1f, z0 + d));
        KitParts.Panel(r, Shell, new Vector3(x0, r.floor, z0), new Vector3(x0 + w * 0.5f - 1.5f, r.floor + 1.1f, z0 + 0.2f));
        KitParts.Panel(r, Shell, new Vector3(x0 + w * 0.5f + 1.5f, r.floor, z0), new Vector3(x0 + w, r.floor + 1.1f, z0 + 0.2f));
        KitParts.Pitch(r, Nipa, new Vector3(x0 + w * 0.5f, r.floor + 3.4f, z0 + d * 0.5f), w + 0.8f, d + 0.8f, w * 0.6f, true);
        r.Door(x0 + w * 0.5f, 3f, 3f, z0);
        r.Inside = true;
        var bench = KitBuildings.Furniture(Id, "root stool");
        for (float z = z0 + 3f; z < z0 + d - 3f; z += 2f)
        {
            r.Place(bench, x0 + w * 0.3f, z, 0f);
            r.Place(bench, x0 + w * 0.7f, z, 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "mud hearth"), x0 + w * 0.5f, z0 + d - 2f, 0f);
        var candle = KitBuildings.Furniture(Id, "shell candle");
        r.Place(candle, x0 + 1f, z0 + d - 1f, 0f);
        r.Place(candle, x0 + w - 1f, z0 + d - 1f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Mangrove, new Vector3(x0, 0f, z0), new Vector3(x0 + w, deck + 3.4f, z0 + d));
        r.Block(SolidShape.Cone, Nipa, new Vector3(x0 - 0.4f, deck + 3.4f, z0 - 0.4f), new Vector3(x0 + w + 0.4f, deck + 3.4f + w * 0.6f, z0 + d + 0.4f));
    }

    static void Market(KitRecipe r)
    {
        float x0 = 0.5f, z0 = 0.5f, w = r.frontage - 1f, d = r.depth - 1f, deck = 0.9f;
        Stilts(r, x0, z0 + 1.4f, w, d - 2.8f, deck, 3f);
        r.floor = deck + 0.08f;
        KitParts.Stair(r, Black, null, new Vector3(x0 + w * 0.5f - 1.2f, 0f, z0), 2.4f, 1.3f, 0f, r.floor, true);
        r.Door(x0 + w * 0.5f, 2.4f, 2.4f, z0 + 1.4f);
        for (float x = x0 + 0.2f; x <= x0 + w; x += 4.4f)
        {
            KitParts.Post(r, Mangrove, new Vector3(x, r.floor, z0 + 1.6f), 2.4f, 0.14f);
            KitParts.Post(r, Mangrove, new Vector3(x, r.floor, z0 + d - 1.6f), 2.4f, 0.14f);
        }
        KitParts.ShingleRoof(r, Nipa, null, new Vector3(x0 + 0.1f, r.floor + 2.4f, z0 + 1.4f), w - 0.2f, d - 2.8f, 1.6f, false);
        r.Inside = true;
        r.Place(KitBuildings.Furniture(Id, "canoe stall"), x0 + w * 0.3f, z0 + 0.6f, 0f, 0f);
        r.Place(KitBuildings.Furniture(Id, "canoe stall"), x0 + w * 0.75f, z0 + 0.6f, 0f, 0f);
        r.Place(KitBuildings.Furniture(Id, "canoe stall"), x0 + w * 0.3f, z0 + d - 0.6f, 180f, 0f);
        r.Place(KitBuildings.Furniture(Id, "canoe stall"), x0 + w * 0.75f, z0 + d - 0.6f, 180f, 0f);
        r.Place(KitBuildings.Furniture(Id, "plank table"), x0 + w * 0.25f, z0 + d * 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "plank table"), x0 + w * 0.75f, z0 + d * 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "crab pot"), x0 + 1f, z0 + d * 0.5f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Black, new Vector3(x0, 0f, z0 + 1.4f), new Vector3(x0 + w, deck, z0 + d - 1.4f));
        r.Block(SolidShape.Prism, Nipa, new Vector3(x0, deck + 2.4f, z0 + 1.4f), new Vector3(x0 + w, deck + 4f, z0 + d - 1.4f), 90f);
    }

    static void RaftHut(KitRecipe r) => Hut(r, true);

    const float LowStilts = 0.75f;

    static KitRecipe LowHut(float frontage, float depth, int seed)
    {
        var r = new KitRecipe(Id, "raft hut", BuildingRole.PoorHouse, false, frontage, depth, seed, new KitVariant(Mathf.FloorToInt(Seeded.Unit(seed, 71) * KitVariant.Count)));
        Hut(r, false);
        KitBraces.Hold(r);
        return r;
    }

    static void Hut(KitRecipe r, bool raft)
    {
        float x0 = 0.2f, w = r.frontage - 0.4f, z0 = 0.5f, d = r.depth - 0.8f, log = 0.3f;
        int logs = Mathf.FloorToInt(d / (log + 0.02f));
        for (int i = 0; i < logs && raft; i++) KitParts.Beam(r, Mangrove, new Vector3(x0, log * 0.5f, z0 + log * 0.5f + i * (d / logs)), new Vector3(x0 + w, log * 0.5f, z0 + log * 0.5f + i * (d / logs)), log);
        if (!raft)
        {
            Stilts(r, x0 + 0.1f, z0 + 0.1f, w - 0.2f, d - 0.2f, LowStilts, 1.7f);
            log = LowStilts + 0.08f;
        }
        else foreach (float x in new[] { x0 + 0.3f, x0 + w - 0.3f }) KitParts.Beam(r, CityLooks.Rope, new Vector3(x, log + 0.01f, z0), new Vector3(x, log + 0.01f, z0 + d), 0.03f);
        r.floor = log;
        float hx = x0 + 0.3f, hw = w - 0.6f, hz = z0 + Mathf.Min(1.2f, d * 0.3f), hd = z0 + d - hz - 0.1f, high = 1.5f, doorWide = 0.85f, door = hx + hw * (r.variant.door == 0 ? 0.3f : r.variant.door == 2 ? 0.7f : 0.5f);
        KitParts.Panel(r, Nipa, new Vector3(hx, r.floor, hz), new Vector3(door - doorWide * 0.5f, r.floor + high, hz + 0.08f));
        KitParts.Panel(r, Nipa, new Vector3(door + doorWide * 0.5f, r.floor, hz), new Vector3(hx + hw, r.floor + high, hz + 0.08f));
        KitParts.Panel(r, Nipa, new Vector3(hx, r.floor, hz + hd - 0.08f), new Vector3(hx + hw, r.floor + high, hz + hd));
        KitParts.Panel(r, Nipa, new Vector3(hx, r.floor, hz + 0.08f), new Vector3(hx + 0.08f, r.floor + high, hz + hd - 0.08f));
        KitParts.Panel(r, Nipa, new Vector3(hx + hw - 0.08f, r.floor, hz + 0.08f), new Vector3(hx + hw, r.floor + high, hz + hd - 0.08f));
        KitBuildings.Slab(r, KitPart.Panel, CityLooks.Opening, new Vector3(door - doorWide * 0.5f, r.floor, hz + 0.02f), new Vector3(door + doorWide * 0.5f, r.floor + 1.45f, hz + 0.06f));
        r.Door(door, doorWide, 1.45f, hz);
        float rise = 1.1f + 0.1f * r.variant.age;
        KitParts.ShingleRoof(r, Nipa, null, new Vector3(x0 + 0.05f, r.floor + high - 0.05f, hz - 0.3f), w - 0.1f, hd + 0.4f, rise, true);
        if (raft) r.Place(KitBuildings.Furniture(Id, "mooring post"), door < x0 + w * 0.5f ? x0 + w - 0.35f : x0 + 0.35f, 0.35f, 0f, 0f);
        r.floor = 0f;
        r.Block(SolidShape.Box, Mangrove, new Vector3(x0, 0f, z0), new Vector3(x0 + w, log + high, z0 + d));
        r.Block(SolidShape.Prism, Nipa, new Vector3(x0, log + high, hz - 0.3f), new Vector3(x0 + w, log + high + rise, z0 + d));
    }

    static void SpokeBell(KitRecipe r)
    {
        float c = r.frontage * 0.5f, m = r.depth * 0.5f, high = 13f, foot = 1.7f, head = 1f, deck = 9.4f;
        for (int i = 0; i < 4; i++)
        {
            float sx = (i & 1) == 0 ? -1f : 1f, sz = (i & 2) == 0 ? -1f : 1f;
            var from = new Vector3(c + sx * foot, 0f, m + sz * foot);
            KitParts.Beam(r, Mangrove, from, new Vector3(c + sx * head, high, m + sz * head), 0.26f);
            r.Begin(KitPart.Footing, Shell);
            r.Add(SolidShape.Cone, Shell, from + Vector3.up * 1.2f, new Vector3(0.6f, 0.3f, 0.6f), Quaternion.Euler(180f, 0f, 0f));
        }
        KitParts.Decking(r, Black, new Vector3(c - 1.4f, deck, m - 1.4f), 2.8f, 2.8f, 0.1f, 0.25f, false);
        r.Begin(KitPart.Tub, Shell);
        r.Add(SolidShape.Dome, Shell, new Vector3(c, high - 1.2f, m), new Vector3(1.5f, 1.6f, 1.5f), Quaternion.identity);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(c, high - 2f, m), new Vector3(c, 1.3f, m), 0.04f);
        KitParts.Pitch(r, Nipa, new Vector3(c, high, m), 3.8f, 3.8f, 2.4f, true);
        r.Door(c, 1.4f, 2.2f, 0.4f);
        r.Block(SolidShape.Pyramid, Mangrove, new Vector3(c - foot, 0f, m - foot), new Vector3(c + foot, high + 1f, m + foot));
        r.Block(SolidShape.Cone, Nipa, new Vector3(c - 1.9f, high, m - 1.9f), new Vector3(c + 1.9f, high + 2.4f, m + 1.9f));
    }

    static void Bier(KitRecipe r, float cx, float cz, bool alongX)
    {
        float hx = alongX ? 1.2f : 0.5f, hz = alongX ? 0.5f : 1.2f, high = 1.2f;
        foreach (float sx in new[] { -1f, 1f })
            foreach (float sz in new[] { -1f, 1f }) KitParts.Post(r, Mangrove, new Vector3(cx + sx * (hx - 0.1f), 0f, cz + sz * (hz - 0.1f)), high, 0.12f);
        KitParts.Decking(r, Black, new Vector3(cx - hx, high, cz - hz), hx * 2f, hz * 2f, 0.06f, 0.25f, alongX);
        r.Begin(KitPart.Tub, Black);
        r.Add(SolidShape.Round, Black, new Vector3(cx, high + 0.3f, cz), new Vector3(0.6f, 2.2f, 0.5f), alongX ? Quaternion.Euler(0f, 0f, 90f) : Quaternion.Euler(90f, 0f, 0f));
        KitParts.Panel(r, Tannin, new Vector3(cx - (alongX ? 0.8f : 0.28f), high + 0.55f, cz - (alongX ? 0.28f : 0.8f)), new Vector3(cx + (alongX ? 0.8f : 0.28f), high + 0.6f, cz + (alongX ? 0.28f : 0.8f)));
    }

    static void BurialIsland(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, cx = w * 0.5f, cz = d * 0.55f, sx = w / 16f, sz = d / 16f;
        KitParts.Floor(r, Shell, new Vector3(0.6f, 0f, 0.6f), new Vector3(w - 0.6f, 0.08f, d - 0.6f));
        r.Begin(KitPart.Floor, Mud);
        r.Add(SolidShape.Dome, Mud, new Vector3(cx, 0.45f, cz), new Vector3(7f * sx, 0.9f, 7f * sz), Quaternion.identity);
        r.Begin(KitPart.Footing, Shell);
        r.Add(SolidShape.Cone, Shell, new Vector3(cx, 1.6f, cz), new Vector3(1.6f, 1.6f, 1.6f), Quaternion.identity);
        KitParts.Post(r, Mangrove, new Vector3(cx, 2.3f, cz), 1.6f, 0.12f);
        foreach (var (x, z, along) in new[] { (3f, 4.2f, true), (13f, 4.2f, true), (2f, 9f, false), (14f, 9f, false), (4.5f, 14f, true), (11.5f, 14f, true) })
        {
            Bier(r, x * sx, z * sz, along);
            float px = x * sx + (along ? 1.45f * (x < 8f ? -1f : 1f) : 0f), pz = z * sz + (along ? 0f : -1.45f);
            KitParts.Post(r, Mangrove, new Vector3(px, 0f, pz), 2.1f, 0.1f);
            foreach (float y in new[] { 0.6f, 1.2f, 1.8f })
                KitParts.Panel(r, Shell, new Vector3(px - 0.07f, y, pz - 0.07f), new Vector3(px + 0.07f, y + 0.06f, pz + 0.07f));
        }
        r.Place(KitBuildings.Furniture(Id, "mooring post"), cx - 1.2f, 0.35f, 0f, 0f);
        r.Door(cx + 0.2f, 1.6f, 2.2f, 0.3f, 0f);
        r.Block(SolidShape.Box, Shell, new Vector3(0.6f, 0f, 0.6f), new Vector3(w - 0.6f, 0.3f, d - 0.6f));
        r.Block(SolidShape.Dome, Mud, new Vector3(cx - 3.5f * sx, 0f, cz - 3.5f * sz), new Vector3(cx + 3.5f * sx, 2.4f, cz + 3.5f * sz));
    }

    static void Walkway(KitRecipe r)
    {
        KitParts.Bridge(r, Black, CityLooks.Rope, Mangrove, 0.2f, r.frontage - 0.2f, 0.3f, r.depth - 0.6f, DeckHeight, 0.4f, 0.06f);
        r.Block(SolidShape.Box, Black, new Vector3(0.2f, DeckHeight - 0.5f, 0.3f), new Vector3(r.frontage - 0.2f, DeckHeight, r.depth - 0.3f));
    }

    static void Workshop(KitRecipe r) => KitWorkshop.Make(r, new WorkshopOf { wall = Mud, corner = Mangrove, plinth = null, roof = Nipa, frame = Black, bench = Black, stock = Mangrove, trade = Tannin, kind = WorkshopRoof.Thatch, high = 2.7f, rise = 2.4f, tradeShape = SolidShape.Round, tradeSize = new Vector3(1f, 0.9f, 1f) });
}

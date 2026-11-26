using UnityEngine;

// The stilt city over the mangrove channels (C31; the mangrove's great settlement in Sites, "boats for streets; a market on the water"): red mangrove stilts and poles, black mangrove planks and decks, walls of wattle daubed with grey mud and limed with burnt shell, nipa thatch, cloth dyed with tannin bark and light from honey's wax; the stilt house with its ladder, the tide temple, the water market, the smokehouse, the chandler, the tannery, the canoe yard and the walkways between; and its furniture, root stools, sleeping platforms under tannin nets, low plank tables, hung baskets and crab pots, wax candles in shells, the mud hearth box on the deck, canoe stalls moored as the market's counters, a mooring post with a shell bell, a rain barrel, and its signs: a carved crab hung from a mangrove bracket over a board whose letters are set in white shell.
public static class StiltKit
{
    const string Id = "stilt";
    const string Mangrove = "stilt.mangrove", Black = "stilt.blackwood", Nipa = "stilt.nipa", Mud = "stilt.mud", Shell = "stilt.shell", Tannin = "stilt.tannin", Wax = "stilt.wax";
    const float Inset = 0.4f, DeckHeight = 2.2f;

    public static readonly KitCity City = new KitCity(Id, "mangrove", "stiltcity", "the stilt city", "letters set in white shell on a black mangrove board",
        new[]
        {
            new KitType("stilt house", BuildingRole.House, false, 6f, 12f, House, "a black mangrove deck on red mangrove stilts over the mud, mud-daubed walls limed with shell, a steep nipa roof, a ladder from the boat"),
            new KitType("tide temple", BuildingRole.Great, true, 18f, 18f, Temple, "the great building: a high nipa roof over a deck on the tallest stilts, its sides open to the channels, the tide marks cut on its posts"),
            new KitType("water market", BuildingRole.Market, true, 18f, 12f, Market, "a low deck over the water, nipa awnings, canoes moored along it as stalls"),
            new KitType("smokehouse", BuildingRole.Shop, true, 6f, 8f, Smokehouse, "mud walls round racks of crab and fish over a slow fire, smoke through the louvre"),
            new KitType("chandler", BuildingRole.Shop, true, 6f, 8f, Chandler, "where honey's wax is made into candles: a tannin awning, candles hung in the window"),
            new KitType("tannery", BuildingRole.Works, false, 8f, 10f, Tannery, "bark pits under a nipa roof on poles, cloth hung to dry red-brown"),
            new KitType("canoe yard", BuildingRole.Works, false, 8f, 16f, CanoeYard, "a long nipa roof on poles over the canoe trestles at the water"),
            new KitType("walkway", BuildingRole.Street, false, 12f, 2f, Walkway, "a plank walkway on rope between two houses' decks over a channel"),
        },
        new[]
        {
            new KitType("root stool", BuildingRole.Furniture, false, 0.5f, 0.5f, Stool, "a mangrove root's crotch cut as a stool; sit"),
            new KitType("sleeping platform", BuildingRole.Furniture, false, 2.2f, 1.6f, Bed, "a raised plank platform with a nipa mat under a tannin-dyed net; lie"),
            new KitType("plank table", BuildingRole.Furniture, false, 1.2f, 0.8f, Table, "a low black mangrove table, eaten at sitting on the deck"),
            new KitType("crab pot", BuildingRole.Furniture, false, 0.6f, 0.6f, CrabPot, "a lidded pot woven of nipa rib with its rope: the store and the trap"),
            new KitType("shell candle", BuildingRole.Furniture, false, 0.3f, 0.3f, Candle, "a wax candle stood in a shell on a mangrove peg"),
            new KitType("mud hearth", BuildingRole.Furniture, false, 1.2f, 1f, Hearth, "a plank box filled with mud on the deck, the fire on the mud"),
            new KitType("canoe stall", BuildingRole.Furniture, false, 4f, 1.2f, CanoeStall, "a dugout moored as a stall, its goods on a board across the gunwales"),
            new KitType("mooring post", BuildingRole.Furniture, false, 0.6f, 0.6f, MooringPost, "a mangrove post with a shell bell to call the ferry"),
            new KitType("rain barrel", BuildingRole.Furniture, false, 0.8f, 0.8f, Barrel, "a mangrove-staved barrel under the eaves; fresh water"),
            new KitType("deck bench", BuildingRole.Furniture, false, 1.8f, 0.5f, DeckBench, "a plank laid on two root stumps at a deck's edge; sit"),
            new KitType("sign", BuildingRole.Furniture, false, 1.4f, 0.5f, SignPiece, "a carved crab hung from a mangrove bracket over a shell-lettered board"),
        });

    static void Stilts(KitRecipe r, float x0, float z0, float w, float d, float deck, float every)
    {
        for (float x = x0; x <= x0 + w + 0.01f; x += w / Mathf.Max(1, Mathf.RoundToInt(w / every)))
            for (float z = z0; z <= z0 + d + 0.01f; z += d / Mathf.Max(1, Mathf.RoundToInt(d / every)))
                KitParts.Post(r, Mangrove, new Vector3(x, 0f, z), deck, 0.2f);
        KitParts.Decking(r, Black, new Vector3(x0 - 0.1f, deck, z0 - 0.1f), w + 0.2f, d + 0.2f, 0.08f, 0.3f, false);
    }

    static void Walls(KitRecipe r, float x0, float z0, float w, float d, float high, float door, float doorWide)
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
        float stair = 2.8f, w = r.frontage - Inset * 2f, x0 = Inset, z0 = Inset + stair, d = Mathf.Min(r.depth - z0 - Inset, v.extra == 1 ? 6.4f : 7.6f);
        float deck = v.tall == 1 ? DeckHeight + 0.6f : DeckHeight;
        float porch = v.extra == 1 ? 1.4f : 0f;
        Stilts(r, x0, z0, w, d, deck, 2.2f);
        r.floor = deck + 0.08f;
        float door = v.DoorAt(0.3f, w - 0.3f, 0.9f);
        KitParts.Stair(r, Black, null, new Vector3(x0 + door - 0.45f, 0f, Inset), 0.9f, stair - 0.1f, 0f, r.floor, true);
        Walls(r, x0, z0 + porch, w, d - porch, 2.3f, door, 0.9f);
        r.Door(x0 + door, 0.9f, 2f, z0 + porch);
        if (porch > 0f)
        {
            KitParts.Post(r, Mangrove, new Vector3(x0 + 0.1f, r.floor, z0 + 0.1f), 2.1f, 0.1f);
            KitParts.Post(r, Mangrove, new Vector3(x0 + w - 0.1f, r.floor, z0 + 0.1f), 2.1f, 0.1f);
        }
        float rise = d * (0.5f + 0.04f * v.age);
        KitParts.ShingleRoof(r, Nipa, Mud, new Vector3(x0 - 0.3f, r.floor + 2.2f, z0 - 0.3f), w + 0.6f, d + 0.6f, rise, false);
        r.Place(KitBuildings.Furniture(Id, "rain barrel"), x0 + (v.door == 2 ? 0.5f : w - 0.5f), Inset + 0.45f, 0f, 0f);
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
        var bench = KitBuildings.Furniture(Id, "deck bench");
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

    static void Smokehouse(KitRecipe r)
    {
        float x0 = Inset, z0 = Inset, w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f;
        KitParts.Floor(r, Shell, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.12f, z0 + d));
        r.floor = 0.12f;
        Walls(r, x0, z0, w, d, 2.4f, w * 0.5f, 1.2f);
        r.Door(x0 + w * 0.5f, 1.2f, 2f, z0);
        KitParts.Pitch(r, Nipa, new Vector3(x0 + w * 0.5f, 2.5f, z0 + d * 0.5f), w + 0.6f, d + 0.6f, w * 0.7f, false);
        KitParts.Tower(r, Black, Nipa, new Vector3(x0 + w * 0.5f, 2.5f + w * 0.55f, z0 + d * 0.5f), 0.9f, 0.9f, 1.1f, TowerHead.Slats, 0.8f);
        KitBuildings.Sign(r, Mangrove, Black, Tannin, new Vector3(x0 + 0.1f, 2.4f, 0.12f), 1f, SolidShape.Dome, new Vector3(0.45f, 0.18f, 0.35f));
        r.sign = "a carved crab, stained red";
        r.Inside = true;
        r.Place(KitBuildings.Furniture(Id, "mud hearth"), x0 + w * 0.5f, z0 + d * 0.6f, 0f);
        for (float x = x0 + 0.5f; x < x0 + w - 0.4f; x += 0.8f) KitParts.Beam(r, Mangrove, new Vector3(x, 2f, z0 + d * 0.35f), new Vector3(x, 2f, z0 + d - 0.3f), 0.05f);
        r.Place(KitBuildings.Furniture(Id, "crab pot"), x0 + 0.6f, z0 + d - 0.6f, 0f);
        r.Place(KitBuildings.Furniture(Id, "root stool"), x0 + w - 0.6f, z0 + d * 0.5f, 270f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Mud, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 2.5f, z0 + d));
        r.Block(SolidShape.Pyramid, Nipa, new Vector3(x0 - 0.3f, 2.5f, z0 - 0.3f), new Vector3(x0 + w + 0.3f, 2.5f + w * 0.7f, z0 + d + 0.3f));
    }

    static void Chandler(KitRecipe r)
    {
        float x0 = Inset, z0 = Inset + 1.4f, w = r.frontage - Inset * 2f, d = r.depth - z0 - Inset;
        KitParts.Floor(r, Shell, new Vector3(x0, 0f, Inset), new Vector3(x0 + w, 0.12f, z0 + d));
        r.floor = 0.12f;
        Walls(r, x0, z0, w, d, 2.5f, w * 0.5f, 1.6f);
        r.Door(x0 + w * 0.5f, 1.6f, 2f, z0);
        KitParts.Post(r, Mangrove, new Vector3(x0 + 0.1f, 0.12f, Inset + 0.1f), 2.2f, 0.1f);
        KitParts.Post(r, Mangrove, new Vector3(x0 + w - 0.1f, 0.12f, Inset + 0.1f), 2.2f, 0.1f);
        r.Begin(KitPart.Panel, Tannin);
        r.Add(SolidShape.Box, Tannin, new Vector3(x0 + w * 0.5f, 2.4f, Inset + 0.75f), new Vector3(w, 0.03f, 1.5f), Quaternion.Euler(12f, 0f, 0f));
        KitParts.Pitch(r, Nipa, new Vector3(x0 + w * 0.5f, 2.6f, z0 + d * 0.5f), w + 0.6f, d + 0.6f, w * 0.7f, false);
        KitBuildings.Sign(r, Mangrove, Black, Wax, new Vector3(x0 + 0.1f, 2.3f, 0.15f), 1f, SolidShape.Round, new Vector3(0.08f, 0.4f, 0.08f));
        r.sign = "a fat wax candle";
        r.Inside = true;
        r.Place(KitBuildings.Furniture(Id, "plank table"), x0 + w * 0.5f, z0 + d * 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "root stool"), x0 + w * 0.5f, z0 + d * 0.5f + 0.8f, 0f);
        r.Place(KitBuildings.Furniture(Id, "shell candle"), x0 + 0.5f, z0 + d - 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "crab pot"), x0 + w - 0.6f, z0 + d - 0.6f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Mud, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 2.6f, z0 + d));
        r.Block(SolidShape.Pyramid, Nipa, new Vector3(x0 - 0.3f, 2.6f, z0 - 0.3f), new Vector3(x0 + w + 0.3f, 2.6f + w * 0.7f, z0 + d + 0.3f));
    }

    static void Tannery(KitRecipe r)
    {
        float x0 = 0.5f, z0 = 0.5f, w = r.frontage - 1f, d = r.depth - 1f;
        foreach (float x in new[] { x0, x0 + w })
            for (float z = z0; z <= z0 + d + 0.01f; z += d / 2f) KitParts.Post(r, Mangrove, new Vector3(x, 0f, z), 2.8f, 0.16f);
        KitParts.ShingleRoof(r, Nipa, null, new Vector3(x0 - 0.2f, 2.8f, z0), w + 0.4f, d, 1.8f, true);
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 2; j++)
                KitParts.Tub(r, Black, new Vector3(x0 + 1.4f + i * (w - 2.8f) / 2f, 0f, z0 + 2.5f + j * (d - 5f)), 1.4f, 0.8f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(x0, 2.2f, z0 + d * 0.5f), new Vector3(x0 + w, 2.2f, z0 + d * 0.5f), 0.02f);
        KitParts.Panel(r, Tannin, new Vector3(x0 + 0.8f, 0.9f, z0 + d * 0.5f), new Vector3(x0 + w - 0.8f, 2.2f, z0 + d * 0.5f + 0.02f));
        r.Door(x0 + w * 0.5f, w - 1f, 2.6f, z0);
        r.Block(SolidShape.Prism, Nipa, new Vector3(x0, 2.8f, z0), new Vector3(x0 + w, 4.6f, z0 + d));
        r.Block(SolidShape.Box, Mangrove, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 2.8f, z0 + d));
    }

    static void CanoeYard(KitRecipe r)
    {
        float x0 = 0.5f, z0 = 0.5f, w = r.frontage - 1f, d = r.depth - 1f;
        foreach (float x in new[] { x0, x0 + w })
            for (float z = z0; z <= z0 + d + 0.01f; z += d / 4f) KitParts.Post(r, Mangrove, new Vector3(x, 0f, z), 3f, 0.18f);
        KitParts.ShingleRoof(r, Nipa, null, new Vector3(x0 - 0.2f, 3f, z0), w + 0.4f, d, 2.2f, true);
        for (float z = z0 + 2f; z < z0 + d - 1f; z += 3.5f)
        {
            KitParts.Beam(r, Mangrove, new Vector3(x0 + w * 0.5f - 0.8f, 0.8f, z), new Vector3(x0 + w * 0.5f + 0.8f, 0.8f, z), 0.12f);
            KitParts.Beam(r, Mangrove, new Vector3(x0 + w * 0.5f - 0.6f, 0f, z), new Vector3(x0 + w * 0.5f - 0.6f, 0.8f, z), 0.1f);
            KitParts.Beam(r, Mangrove, new Vector3(x0 + w * 0.5f + 0.6f, 0f, z), new Vector3(x0 + w * 0.5f + 0.6f, 0.8f, z), 0.1f);
            KitParts.Lashing(r, new Vector3(x0 + w * 0.5f - 0.6f, 0.8f, z), 0.12f);
        }
        r.Door(x0 + w * 0.5f, w - 1f, 2.8f, z0);
        r.Block(SolidShape.Prism, Nipa, new Vector3(x0, 3f, z0), new Vector3(x0 + w, 5.2f, z0 + d));
        r.Block(SolidShape.Box, Mangrove, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 3f, z0 + d));
    }

    static void Walkway(KitRecipe r)
    {
        KitParts.Bridge(r, Black, CityLooks.Rope, Mangrove, 0.2f, r.frontage - 0.2f, 0.3f, r.depth - 0.6f, DeckHeight, 0.4f, 0.06f);
        r.Block(SolidShape.Box, Black, new Vector3(0.2f, DeckHeight - 0.5f, 0.3f), new Vector3(r.frontage - 0.2f, DeckHeight, r.depth - 0.3f));
    }

    static void Stool(KitRecipe r)
    {
        KitParts.Beam(r, Mangrove, new Vector3(0.08f, 0f, 0.1f), new Vector3(0.25f, 0.38f, 0.25f), 0.07f);
        KitParts.Beam(r, Mangrove, new Vector3(0.42f, 0f, 0.1f), new Vector3(0.25f, 0.38f, 0.25f), 0.07f);
        KitParts.Beam(r, Mangrove, new Vector3(0.25f, 0f, 0.45f), new Vector3(0.25f, 0.38f, 0.25f), 0.07f);
        r.Begin(KitPart.Plank, Mangrove);
        r.Add(SolidShape.Round, Mangrove, new Vector3(0.25f, 0.41f, 0.25f), new Vector3(0.38f, 0.06f, 0.38f), Quaternion.identity);
        r.Rest(new Vector3(0.25f, 0.44f, 0.25f), 180f, false);
    }

    static void Bed(KitRecipe r)
    {
        KitBuildings.Legs(r, Mangrove, 0.15f, 0.15f, 2.05f, 1.45f, 0.4f, 0.1f);
        KitParts.Decking(r, Black, new Vector3(0.1f, 0.4f, 0.1f), 2f, 1.4f, 0.05f, 0.25f, false);
        KitBuildings.Slab(r, KitPart.Panel, Nipa, new Vector3(0.15f, 0.45f, 0.2f), new Vector3(2.05f, 0.5f, 1.3f));
        foreach (float x in new[] { 0.1f, 2.1f })
            foreach (float z in new[] { 0.1f, 1.5f })
                KitParts.Post(r, Mangrove, new Vector3(x, 0.4f, z), 1.5f, 0.04f);
        KitParts.Panel(r, Tannin, new Vector3(0.1f, 1.85f, 0.1f), new Vector3(2.1f, 1.9f, 1.5f));
        KitParts.Panel(r, Tannin, new Vector3(0.1f, 0.9f, 1.48f), new Vector3(2.1f, 1.85f, 1.5f));
        r.Rest(new Vector3(1.1f, 0.5f, 0.75f), 90f, true);
    }

    static void Table(KitRecipe r)
    {
        KitParts.Decking(r, Black, new Vector3(0f, 0.32f, 0f), 1.2f, 0.8f, 0.05f, 0.2f, true);
        KitBuildings.Legs(r, Mangrove, 0.12f, 0.12f, 1.08f, 0.68f, 0.32f, 0.07f);
    }

    static void CrabPot(KitRecipe r)
    {
        r.Begin(KitPart.Panel, Nipa);
        r.Add(SolidShape.Dome, Nipa, new Vector3(0.3f, 0.25f, 0.3f), new Vector3(0.55f, 0.5f, 0.55f), Quaternion.identity);
        KitParts.Lashing(r, new Vector3(0.3f, 0.3f, 0.3f), 0.5f);
    }

    static void Candle(KitRecipe r)
    {
        KitParts.Post(r, Mangrove, new Vector3(0.15f, 0f, 0.15f), 0.9f, 0.05f);
        r.Begin(KitPart.Tub, Shell);
        r.Add(SolidShape.Dome, Shell, new Vector3(0.15f, 0.95f, 0.15f), new Vector3(0.22f, 0.1f, 0.22f), Quaternion.Euler(180f, 0f, 0f));
        KitParts.Post(r, Wax, new Vector3(0.15f, 0.95f, 0.15f), 0.18f, 0.05f);
    }

    static void Hearth(KitRecipe r)
    {
        KitParts.Wall(r, Black, null, null, new Vector3(0f, 0f, 0f), true, 1.2f, 0.25f, 1f, 0f);
        KitBuildings.Slab(r, KitPart.Floor, Mud, new Vector3(0.05f, 0.25f, 0.05f), new Vector3(1.15f, 0.32f, 0.95f));
        KitParts.Footing(r, Shell, new Vector3(0.6f, 0.32f, 0.5f), 0.25f, 0.12f, 8, 6);
    }

    static void CanoeStall(KitRecipe r)
    {
        r.Begin(KitPart.Tub, Black);
        r.Add(SolidShape.Round, Black, new Vector3(2f, 0.3f, 0.6f), new Vector3(0.7f, 3.8f, 0.6f), Quaternion.Euler(0f, 0f, 90f), 56);
        KitParts.Plank(r, Black, new Vector3(1.2f, 0.62f, 0.2f), new Vector3(2.8f, 0.67f, 1f));
        KitParts.Post(r, Mangrove, new Vector3(0.25f, 0f, 0.6f), 1.2f, 0.1f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.25f, 0.9f, 0.6f), new Vector3(0.6f, 0.45f, 0.6f), 0.02f);
    }

    static void MooringPost(KitRecipe r)
    {
        KitParts.Post(r, Mangrove, new Vector3(0.3f, 0f, 0.3f), 1.6f, 0.2f);
        KitParts.Beam(r, Mangrove, new Vector3(0.3f, 1.5f, 0.3f), new Vector3(0.55f, 1.5f, 0.3f), 0.05f);
        r.Begin(KitPart.Tub, Shell);
        r.Add(SolidShape.Cone, Shell, new Vector3(0.5f, 1.3f, 0.3f), new Vector3(0.16f, 0.25f, 0.16f), Quaternion.Euler(180f, 0f, 0f));
    }

    static void Barrel(KitRecipe r) => KitParts.Tub(r, Mangrove, new Vector3(0.4f, 0f, 0.4f), 0.7f, 0.9f);

    static void DeckBench(KitRecipe r)
    {
        KitParts.Post(r, Mangrove, new Vector3(0.3f, 0f, 0.25f), 0.38f, 0.25f);
        KitParts.Post(r, Mangrove, new Vector3(1.5f, 0f, 0.25f), 0.38f, 0.25f);
        KitParts.Plank(r, Black, new Vector3(0f, 0.38f, 0.02f), new Vector3(1.8f, 0.44f, 0.48f));
        r.Rest(new Vector3(0.9f, 0.44f, 0.25f), 180f, false, 2);
    }

    static void SignPiece(KitRecipe r) => KitBuildings.Sign(r, Mangrove, Black, Tannin, new Vector3(0.1f, 1.2f, 0.15f), 1f, SolidShape.Dome, new Vector3(0.45f, 0.18f, 0.35f));
}

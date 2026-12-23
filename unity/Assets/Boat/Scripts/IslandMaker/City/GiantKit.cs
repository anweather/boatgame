using UnityEngine;

// The city on the sleeping giant's back (C31, each type its own recipe C36; the design's A.5): nothing may be cut into the giant, so everything is carried and lashed: frames of back-thicket poles, walls woven of weed, roofs of shed scales laid like shingles and curved like a shell, footings that are pads of barnacle-filled baskets, never stakes, every joint a lashing; its building types: the girth house hung from a girth rope, the flank hut leaning on the wet flank, the brow house down the brow, the barnacle market round the blowhole, the scale smith, the scale seller, the pearl seller, the rope maker, the fishmonger, the inn, the blowhole well-house, the scale-curing racks, the goat pen, the pontoon store, the sea-burial stair and the floating pontoon the ship is mended alongside (the city has no yard); and its furniture, hammocks, lashed chests nothing nails down, weed-cushioned stools, a hanging table, pearl-shell lamps, a fire basket on a scale tray, hung stalls, a girth's lashing post, a water skin, and its signs: a thing hung from a lashed pole over a board whose name is knotted in cord, the riders' knots.
public static class GiantKit
{
    const string Id = "giant";
    const string Scale = "giant.scale", Pearl = "giant.pearl", Weed = "giant.weed", Thicket = "giant.thicket", Barnacle = "giant.barnacle", Rope = CityLooks.Rope;
    const float Inset = 0.45f;

    public static readonly KitCity City = new KitCity(Id, "giant", "giantsback", "the city on the giant's back", "a name knotted in cord on a weed-woven board, the riders' knots",
        new[]
        {
            new KitType("girth house", BuildingRole.House, false, 4f, 7f, House, "a frame of thicket poles on barnacle pads, weed walls, a scale roof curved like a shell, lashed to the girth at four points"),
            new KitType("flank hut", BuildingRole.PoorHouse, false, 3.5f, 5f, FlankHut, "a lean-to on the wet flank: two tall poles at the girth and two short ones downhill, a roof of weed mat sloping to the hide, a few old scales patched on"),
            new KitType("brow house", BuildingRole.Great, true, 10f, 30f, BrowHouse, "the great building: a long lashed hall down the brow, its floor the giant's hide, hammocks in rows, the turning drum at its front and a window of scales over the eye"),
            new KitType("barnacle market", BuildingRole.Market, true, 14f, 10f, Market, "stalls hung from a girth round the blowhole well, packed up before the giant turns"),
            new KitType("scale smith", BuildingRole.Shop, true, 6f, 8f, ScaleSmith, "where shed scales are trimmed and drilled into armour for hulls: a hung bench, scales racked") { laid = false },
            new KitType("blowhole well-house", BuildingRole.Works, true, 10f, 10f, WellHouse, "a ring of lashed frames round the blowhole pool, a spout-guard of scales overhead"),
            new KitType("scale-curing racks", BuildingRole.Works, false, 3f, 12f, Racks, "scales hung to dry from lashed poles, flashing in the sun") { trade = "scale curer", smoky = true },
            new KitType("goat pen", BuildingRole.Works, false, 8f, 8f, Pen, "weed hurdles lashed to thicket stakes set in barnacle pads") { smoky = true },
            new KitType("floating pontoon", BuildingRole.Shipyard, false, 16f, 40f, FloatingPontoon, "the quay and the mending berth: two arms of log decking moored off the lee flank, joined at their head, moving with the giant; she lies between them under a lifting gantry, scale, rope, spars and weed for her seams stowed on the arms") { floating = true },
            new KitType("scale seller", BuildingRole.Shop, true, 4f, 7f, ScaleSeller, "a yard before a low shed: two A-frame racks of shed scales leant either side of the walk in, the shed's shell roof ridged across the plot over the counter at the back") { sign = "a scale", word = "scale shop" },
            new KitType("pearl seller", BuildingRole.Shop, true, 4f, 7f, PearlSeller, "a round booth of six poles under a dome of scale, strings of pearls hung in its mouth, a cargo net of shell behind") { sign = "a pearl", word = "pearl shop" },
            new KitType("rope maker", BuildingRole.Shop, true, 4f, 7f, RopeMaker, "a short rope walk, all of it lower than a rider: strands stretched between a twisting frame and its posts, a weed cover sloping over the coils at the back") { sign = "a knot", word = "rope shop" },
            new KitType("fishmonger", BuildingRole.Shop, true, 4f, 7f, Fishmonger, "a high weed awning on four tall poles, open all round, fish hung from its front beam over a hung counter") { sign = "a fish", word = "fish shop" },
            new KitType("inn", BuildingRole.Shop, true, 6f, 10f, Inn, "a lashed hall behind a porch under a weed lean-to, a shell roof ridged down its length; inside a row of hammocks slung across one side, a girth post at each to hold at the hour, and on the other a fire basket, a hanging table and a sling seat") { zone = CityZone.Waterfront, sign = "a cup", word = "inn" },
            new KitType("pontoon store", BuildingRole.Store, false, 10f, 16f, PontoonStore, "a long ridge tent of weed mat on thicket A-frames by the pontoon, its eaves near the hide, cargo nets heaped along both sides under a loft hung from the ridge, a lashing frame at its door") { floors = 2 },
            new KitType("sea-burial stair", BuildingRole.Sacred, false, 24f, 24f, BurialStair, "girth posts at its head, a pole stair lashed flat down the flank to a giving-off platform and the frame the dead are lowered from, lines of knotted cords either side, a knot for each one given to the sea"),
            new KitType("workshop", BuildingRole.Works, false, 4f, 7f, Workshop, "a woven weed workshop open to the girth on lashed thicket posts under a curved scale roof, a thicket bench at its front, rope coils racked inside and a pearl basket by the bench"),
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Bed, "hammock", 3f, 1f, Hammock, "a weed-cord hammock slung between two lashed poles on pads, so the back's roll passes under it; lie"),
            KitType.Piece(FurnitureKind.Store, "lashed chest", 1.5f, 1.4f, r => Padded(r, Chest, 0.9f, 0.8f), "a cargo net: bundles heaped on a barnacle pad under a net of weed cord lashed down to four pads, never nailed; it rides a turn"),
            KitType.Piece(FurnitureKind.Seat, "weed stool", 1.5f, 1.5f, r => Padded(r, Stool, 0.9f, 0.9f), "a sling seat: a board on two cords hung from a lashed tripod, swinging level whatever the back does; sit"),
            KitType.Piece(FurnitureKind.Table, "hanging table", 1.4f, 0.8f, Table, "a board of lashed poles hung on cords from a frame, level whatever the back does"),
            KitType.Piece(FurnitureKind.Lamp, "pearl lamp", 0.8f, 0.8f, Lamp, "oil in a barnacle-pearl shell hung in the middle of a lashed tripod, swinging free"),
            KitType.Piece(FurnitureKind.Hearth, "fire basket", 2f, 1.6f, r => Padded(r, FireBasket, 1.4f, 1f), "the hearth: a scale-lined fire basket hung from a pole between two lashed A-frames, over a scale tray on pads, never on the hide"),
            KitType.Piece(FurnitureKind.MarketStall, "hung stall", 2.2f, 1.2f, Stall, "a board hung from a pole between two lashed tripods, folded in a breath"),
            KitType.Piece("", "girth post", 0.8f, 0.8f, GirthPost, "a short pole on a pad where the girth rope is lashed down: the street's post to lean on",
                "along the girth rope that runs round the giant's back, at every street's end", "lean on it; take hold of it with both hands in the giant's hour"),
            KitType.Piece(FurnitureKind.Water, "water skin", 0.8f, 0.8f, WaterSkin, "a skin of the blowhole well's water hung from a tripod"),
            KitType.Piece(FurnitureKind.Sign, "sign", 1.2f, 0.7f, r => Padded(r, SignPiece, 0.8f, 0.5f), "a long knotted-cord banner hung from a short yard on a lashed pole, a barnacle pearl on its top"),
            KitType.Piece("", "lashing frame", 2.8f, 1.6f, r => Padded(r, LashingFrame, 2.4f, 1.2f), "a long low frame of poles on four pads with two rails: every loose thing is tied to it before the giant's hour",
                "by every house's door and along the market's edge", "lash a carried thing to a rail with two hands before the hour, and cast it off after"),
            KitType.Piece("", "turning drum", 1.6f, 0.8f, r => Padded(r, TurningDrum, 1.2f, 0.8f), "a drum of stretched scale-skin hung on cords between two poles on pads, its beater on a cord: beaten when the giant stirs",
                "on the brow house's front and at both ends of the girth rope", "beat it with a hand when the back begins to turn: the warning that carries across the whole back"),
        });

    static void Pad(KitRecipe r, Vector3 at) => KitParts.Footing(r, Barnacle, at, 0.18f, 0.24f, Mathf.RoundToInt(at.x * 13f + at.z * 7f), 5);

    static void Pole(KitRecipe r, Vector3 foot, float high)
    {
        Pad(r, foot);
        KitParts.Post(r, Thicket, foot + Vector3.up * 0.15f, high - 0.15f, 0.12f);
        KitParts.Lashing(r, foot + Vector3.up * (high - 0.1f), 0.12f);
    }

    static void House(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f - 0.2f, d = Mathf.Min(r.depth - Inset * 2f, v.tall == 1 ? 6.4f : 5.2f), high = v.tall == 1 ? 2.3f : 2f;
        float x0 = Inset + 0.1f, z0 = Inset;
        foreach (float x in new[] { x0, x0 + w })
            foreach (float z in new[] { z0, z0 + d })
                Pole(r, new Vector3(x, 0f, z), high);
        float door = v.DoorAt(0.2f, w - 0.2f, 0.9f);
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.06f, 0.2f, z0), new Vector3(x0 + door - 0.45f, high, z0 + 0.08f));
        KitParts.Panel(r, Weed, new Vector3(x0 + door + 0.45f, 0.2f, z0), new Vector3(x0 + w - 0.06f, high, z0 + 0.08f));
        KitParts.Panel(r, Weed, new Vector3(x0 + door - 0.45f, 1.85f, z0), new Vector3(x0 + door + 0.45f, high, z0 + 0.08f));
        KitBuildings.Slab(r, KitPart.Panel, CityLooks.Opening, new Vector3(x0 + door - 0.45f, 0.2f, z0 + 0.02f), new Vector3(x0 + door + 0.45f, 1.85f, z0 + 0.06f));
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.06f, 0.2f, z0 + d - 0.08f), new Vector3(x0 + w - 0.06f, high, z0 + d));
        KitParts.Panel(r, Weed, new Vector3(x0, 0.2f, z0 + 0.08f), new Vector3(x0 + 0.08f, high, z0 + d - 0.08f));
        KitParts.Panel(r, Weed, new Vector3(x0 + w - 0.08f, 0.2f, z0 + 0.08f), new Vector3(x0 + w, high, z0 + d - 0.08f));
        r.Door(x0 + door, 0.9f, 1.65f, z0, 0.2f);
        float rise = 1.2f + 0.15f * v.age;
        KitParts.ShingleRoof(r, Scale, Weed, new Vector3(x0 - 0.1f, high, z0 - 0.1f), w + 0.2f, d + 0.2f, rise, false, 1f, 3);
        KitParts.Beam(r, Rope, new Vector3(0.05f, high + rise + 0.1f, z0 + d * 0.5f), new Vector3(r.frontage - 0.05f, high + rise + 0.1f, z0 + d * 0.5f), 0.06f);
        foreach (float x in new[] { x0 + 0.3f, x0 + w - 0.3f })
            KitParts.Lashing(r, new Vector3(x, high + rise * 0.6f, z0 + d * 0.5f), 0.3f, false);
        if (v.extra == 1 && r.depth - z0 - d > 1.6f)
        {
            float z1 = z0 + d + 0.2f;
            Pole(r, new Vector3(x0 + 0.4f, 0f, z1 + 1.2f), 1.6f);
            Pole(r, new Vector3(x0 + w - 0.4f, 0f, z1 + 1.2f), 1.6f);
            KitParts.Panel(r, Weed, new Vector3(x0 + 0.3f, 1.5f, z1), new Vector3(x0 + w - 0.3f, 1.6f, z1 + 1.3f));
        }
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Dome, Scale, new Vector3(x0 - 0.1f, high - 0.2f, z0 - 0.1f), new Vector3(x0 + w + 0.1f, high + rise, z0 + d + 0.1f));
    }

    const float MastHigh = 13.6f, MastSpread = 2.4f, HoodWide = 3.2f, HoodRise = 1.6f, NestHigh = 1.1f;

    static void WatchMast(KitRecipe r, float x0, float w, float eaves, float mid)
    {
        float c = x0 + w * 0.5f, nest = MastHigh - 1.8f;
        foreach (float x in new[] { x0 + 0.1f, x0 + w - 0.1f })
            foreach (float z in new[] { -MastSpread, MastSpread })
                KitParts.Beam(r, Thicket, new Vector3(x, eaves - 0.2f, mid + z), new Vector3(c + (x < c ? -0.7f : 0.7f), MastHigh, mid + (z < 0f ? -0.7f : 0.7f)), 0.16f);
        KitParts.Lashing(r, new Vector3(c, nest - 0.2f, mid), 0.9f);
        KitBuildings.Slab(r, KitPart.Decking, Thicket, new Vector3(c - 1.1f, nest, mid - 1.1f), new Vector3(c + 1.1f, nest + 0.12f, mid + 1.1f));
        KitParts.Panel(r, Weed, new Vector3(c - 1.1f, nest + 0.12f, mid - 1.1f), new Vector3(c + 1.1f, nest + NestHigh, mid - 1f));
        KitParts.Panel(r, Weed, new Vector3(c - 1.1f, nest + 0.12f, mid + 1f), new Vector3(c + 1.1f, nest + NestHigh, mid + 1.1f));
        KitParts.Panel(r, Weed, new Vector3(c - 1.1f, nest + 0.12f, mid - 1f), new Vector3(c - 1f, nest + NestHigh, mid + 1f));
        KitParts.Panel(r, Weed, new Vector3(c + 1f, nest + 0.12f, mid - 1f), new Vector3(c + 1.1f, nest + NestHigh, mid + 1f));
        r.Begin(KitPart.Pitch, Scale);
        r.Add(SolidShape.Cone, Scale, new Vector3(c, MastHigh + HoodRise * 0.5f, mid), new Vector3(HoodWide, HoodRise, HoodWide), Quaternion.identity);
        r.Block(SolidShape.Box, Thicket, new Vector3(c - 1.1f, eaves + 2f, mid - 1.1f), new Vector3(c + 1.1f, MastHigh, mid + 1.1f));
        r.Block(SolidShape.Cone, Scale, new Vector3(c - HoodWide * 0.5f, MastHigh, mid - HoodWide * 0.5f), new Vector3(c + HoodWide * 0.5f, MastHigh + HoodRise, mid + HoodWide * 0.5f));
    }

    static void BrowHouse(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = 1.9f, d = r.depth - z0 - Inset, high = 2.8f, c = x0 + w * 0.5f;
        int bays = Mathf.Max(4, Mathf.RoundToInt(d / 3.5f));
        for (int i = 0; i <= bays; i++)
        {
            float z = z0 + d * i / bays;
            Pole(r, new Vector3(x0, 0f, z), high);
            Pole(r, new Vector3(x0 + w, 0f, z), high);
        }
        Pole(r, new Vector3(c - 1.1f, 0f, z0), high);
        Pole(r, new Vector3(c + 1.1f, 0f, z0), high);
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.1f, 0.25f, z0), new Vector3(c - 1.2f, high, z0 + 0.1f));
        KitParts.Panel(r, Weed, new Vector3(c + 1.2f, 0.25f, z0), new Vector3(x0 + w - 0.1f, high, z0 + 0.1f));
        KitParts.Panel(r, Weed, new Vector3(c - 1.2f, 2.4f, z0), new Vector3(c + 1.2f, high, z0 + 0.1f));
        KitParts.Panel(r, Weed, new Vector3(x0, 0.25f, z0 + 0.1f), new Vector3(x0 + 0.1f, high, z0 + d - 0.1f));
        KitParts.Panel(r, Weed, new Vector3(x0 + w - 0.1f, 0.25f, z0 + 0.1f), new Vector3(x0 + w, high, z0 + d - 0.1f));
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.1f, 0.25f, z0 + d - 0.1f), new Vector3(c - 1.6f, high, z0 + d));
        KitParts.Panel(r, Weed, new Vector3(c + 1.6f, 0.25f, z0 + d - 0.1f), new Vector3(x0 + w - 0.1f, high, z0 + d));
        KitParts.Panel(r, Weed, new Vector3(c - 1.6f, 0.25f, z0 + d - 0.1f), new Vector3(c + 1.6f, 0.7f, z0 + d));
        KitParts.Screen(r, Thicket, Scale, new Vector3(c - 1.6f, 0.7f, z0 + d - 0.12f), true, 3.2f, 2.1f, 4, 3, 0.12f);
        r.Door(c, 2f, 2.2f, z0, 0f);
        KitParts.ShingleRoof(r, Scale, Weed, new Vector3(x0 - 0.3f, high, z0 - 0.3f), w + 0.6f, d + 0.6f, 3f, true, 1f, 4);
        KitParts.Beam(r, Rope, new Vector3(c, high + 3.15f, z0 - 0.25f), new Vector3(c, high + 3.15f, z0 + d + 0.25f), 0.08f);
        WatchMast(r, x0, w, high, z0 + d * 0.5f);
        r.Place(KitBuildings.Furniture(Id, "turning drum"), c + 2.6f, 0.9f, 0f);
        r.Place(KitBuildings.Furniture(Id, "lashing frame"), c - 3f, 0.9f, 0f);
        r.Inside = true;
        var hammock = KitBuildings.Furniture(Id, "hammock");
        for (float z = z0 + 10f; z < z0 + d - 1.2f; z += 1.7f)
        {
            r.Place(hammock, x0 + 1.75f, z, 0f);
            r.Place(hammock, x0 + w - 1.75f, z, 180f);
        }
        r.Place(KitBuildings.Furniture(Id, "fire basket"), c, z0 + 6.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "hanging table"), x0 + 1.6f, z0 + 2.5f, 90f);
        r.Place(KitBuildings.Furniture(Id, "weed stool"), x0 + 2.8f, z0 + 2.5f, 270f);
        r.Place(KitBuildings.Furniture(Id, "hanging table"), x0 + w - 1.6f, z0 + 2.5f, 90f);
        r.Place(KitBuildings.Furniture(Id, "weed stool"), x0 + w - 2.8f, z0 + 2.5f, 90f);
        r.Place(KitBuildings.Furniture(Id, "lashed chest"), x0 + 1.2f, z0 + 6.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "pearl lamp"), x0 + w - 1f, z0 + 6.5f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Dome, Scale, new Vector3(x0 - 0.3f, high - 0.3f, z0 - 0.3f), new Vector3(x0 + w + 0.3f, high + 3f, z0 + d + 0.3f));
    }

    static void Market(KitRecipe r)
    {
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f, high = 3.2f;
        foreach (float z in new[] { z0 + 1.6f, z0 + d - 1.6f })
        {
            for (float x = x0; x <= x0 + w + 0.01f; x += w / 3f) Pole(r, new Vector3(x, 0f, z), high);
            KitParts.Beam(r, Rope, new Vector3(x0, high - 0.1f, z), new Vector3(x0 + w, high - 0.1f, z), 0.06f);
        }
        r.Door(x0 + w * 0.5f, 4f, 3f, z0, 0f);
        r.Inside = true;
        var stall = KitBuildings.Furniture(Id, "hung stall");
        for (float x = x0 + 2.4f; x < x0 + w - 2f; x += 3.4f)
        {
            r.Place(stall, x, z0 + 0.9f, 180f);
            r.Place(stall, x, z0 + d - 0.9f, 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "water skin"), x0 + w * 0.5f, z0 + d * 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "girth post"), x0 + 0.6f, z0 + d * 0.5f, 90f);
        r.Inside = false;
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 2.2f, z0 + d));
    }

    static void ScaleSmith(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 2.2f, x0 = Inset, z0 = Inset;
        foreach (float x in new[] { x0, x0 + w })
            foreach (float z in new[] { z0, z0 + d })
                Pole(r, new Vector3(x, 0f, z), high);
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.06f, 0.2f, z0 + d - 0.08f), new Vector3(x0 + w - 0.06f, high, z0 + d));
        KitParts.Panel(r, Weed, new Vector3(x0, 0.2f, z0 + 0.08f), new Vector3(x0 + 0.08f, high, z0 + d - 0.08f));
        KitParts.Panel(r, Weed, new Vector3(x0 + w - 0.08f, 0.2f, z0 + 0.08f), new Vector3(x0 + w, high, z0 + d - 0.08f));
        KitParts.ShingleRoof(r, Scale, null, new Vector3(x0 - 0.1f, high, z0 - 0.1f), w + 0.2f, d + 0.2f, 1.3f, false, 1f, 3);
        r.Door(x0 + w * 0.5f, w - 0.4f, 2f, z0, 0f);
        KitBuildings.Sign(r, Thicket, Weed, Scale, new Vector3(x0 + 0.15f, 2f, 0.1f), 1f, SolidShape.Dome, new Vector3(0.4f, 0.12f, 0.3f));
        r.sign = "a shed scale";
        r.Inside = true;
        r.Place(KitBuildings.Furniture(Id, "hanging table"), x0 + w * 0.5f, z0 + d * 0.55f, 0f);
        r.Place(KitBuildings.Furniture(Id, "weed stool"), x0 + w * 0.5f, z0 + d * 0.55f + 0.9f, 0f);
        r.Place(KitBuildings.Furniture(Id, "lashed chest"), x0 + 0.9f, z0 + d - 0.8f, 0f);
        r.Place(KitBuildings.Furniture(Id, "pearl lamp"), x0 + w - 0.6f, z0 + d - 0.6f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Dome, Scale, new Vector3(x0 - 0.1f, high - 0.2f, z0 - 0.1f), new Vector3(x0 + w + 0.1f, high + 1.3f, z0 + d + 0.1f));
    }

    static void WellHouse(KitRecipe r)
    {
        float c = r.frontage * 0.5f, cz = r.depth * 0.5f, reach = Mathf.Min(c, cz) - 0.6f;
        for (int i = 0; i < 8; i++)
        {
            float a = Mathf.PI * 2f * i / 8f + Mathf.PI / 8f;
            if (i == 5 || i == 6) continue;
            Pole(r, new Vector3(c + Mathf.Cos(a) * reach, 0f, cz + Mathf.Sin(a) * reach), 2.4f);
        }
        Pole(r, new Vector3(c - 1f, 0f, cz - reach), 2.4f);
        Pole(r, new Vector3(c + 1f, 0f, cz - reach), 2.4f);
        KitParts.Pitch(r, Weed, new Vector3(c, 2.4f, cz), reach * 2f + 0.6f, reach * 2f + 0.6f, 1.4f, true);
        KitParts.ShingleRoof(r, Scale, null, new Vector3(c - 1.2f, 3.6f, cz - 1.2f), 2.4f, 2.4f, 0.6f, true, 1f, 2);
        r.Door(c, 1.8f, 2.2f, cz - reach, 0f);
        r.Inside = true;
        KitParts.Footing(r, Barnacle, new Vector3(c, 0f, cz), 0.9f, 0.3f, 3, 10);
        r.Place(KitBuildings.Furniture(Id, "water skin"), c + reach - 0.9f, cz + 0.6f, 0f);
        r.Place(KitBuildings.Furniture(Id, "weed stool"), c - reach + 0.7f, cz + 0.4f, 90f);
        r.Inside = false;
        r.Block(SolidShape.Cone, Weed, new Vector3(c - reach, 0f, cz - reach), new Vector3(c + reach, 3.8f, cz + reach));
    }

    static void Slope(KitRecipe r, string look, float x0, float x1, float z0, float y0, float z1, float y1, float thick)
    {
        float run = z1 - z0, fall = y0 - y1;
        r.Begin(KitPart.Panel, look);
        r.Add(SolidShape.Box, look, new Vector3((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, thick, Mathf.Sqrt(run * run + fall * fall)), Quaternion.Euler(Mathf.Atan2(fall, run) * Mathf.Rad2Deg, 0f, 0f));
    }

    static void ScaleOn(KitRecipe r, Vector3 at, float tilt, float size = 0.35f)
    {
        r.Begin(KitPart.Panel, Scale);
        r.Add(SolidShape.Dome, Scale, at, new Vector3(size, 0.1f, size * 0.85f), Quaternion.Euler(tilt, 0f, 0f));
    }

    static void FlankHut(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - 0.7f, x0 = 0.35f, z0 = 0.4f, d = Mathf.Min(r.depth - 0.8f, v.tall == 1 ? 3.9f : 3.3f), high = 2.1f, low = 0.6f;
        Pole(r, new Vector3(x0, 0f, z0), high);
        Pole(r, new Vector3(x0 + w, 0f, z0), high);
        Pole(r, new Vector3(x0, 0f, z0 + d), low);
        Pole(r, new Vector3(x0 + w, 0f, z0 + d), low);
        float door = v.DoorAt(0.2f, w - 0.2f, 0.8f);
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.06f, 0.15f, z0), new Vector3(Mathf.Max(x0 + 0.1f, x0 + door - 0.42f), high - 0.1f, z0 + 0.07f));
        KitParts.Panel(r, Weed, new Vector3(Mathf.Min(x0 + w - 0.1f, x0 + door + 0.42f), 0.15f, z0), new Vector3(x0 + w - 0.06f, high - 0.1f, z0 + 0.07f));
        KitBuildings.Slab(r, KitPart.Panel, CityLooks.Opening, new Vector3(x0 + door - 0.4f, 0.15f, z0 + 0.01f), new Vector3(x0 + door + 0.4f, 1.75f, z0 + 0.06f));
        foreach (float x in new[] { x0, x0 + w - 0.07f })
        {
            KitParts.Panel(r, Weed, new Vector3(x, 0.15f, z0 + 0.1f), new Vector3(x + 0.07f, low, z0 + d - 0.05f));
            KitParts.Panel(r, Weed, new Vector3(x, low, z0 + 0.1f), new Vector3(x + 0.07f, (high + low) * 0.5f, z0 + d * 0.5f));
        }
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.06f, 0.15f, z0 + d - 0.07f), new Vector3(x0 + w - 0.06f, low, z0 + d));
        Slope(r, Weed, x0 - 0.15f, x0 + w + 0.15f, z0 - 0.3f, high + 0.08f, z0 + d + 0.35f, low - 0.12f, 0.1f);
        float slope = Mathf.Atan2(high - low, d) * Mathf.Rad2Deg;
        for (int i = 0; i < 2 + v.age; i++)
        {
            float t = 0.2f + 0.6f * Seeded.Unit(r.seed, i, 7), x = x0 + 0.3f + (w - 0.6f) * Seeded.Unit(r.seed, i, 8);
            ScaleOn(r, new Vector3(x, high + 0.18f - (high - low) * t, z0 + d * t), slope, 0.4f);
        }
        r.Door(x0 + door, 0.8f, 1.6f, z0, 0f);
        if (v.extra == 1 && r.depth - z0 - d > 1.2f)
        {
            Pole(r, new Vector3(x0 + 0.3f, 0f, z0 + d + 0.9f), 1.2f);
            KitParts.Beam(r, Rope, new Vector3(x0 + 0.3f, 1.1f, z0 + d + 0.9f), new Vector3(x0 + w, low - 0.1f, z0 + d), 0.03f);
        }
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z0), new Vector3(x0 + w, low, z0 + d));
        r.Block(SolidShape.Prism, Weed, new Vector3(x0, low, z0), new Vector3(x0 + w, high, z0 + d * 0.6f));
    }

    static void ScaleSeller(KitRecipe r)
    {
        float w = r.frontage - 0.8f, x0 = 0.4f, z1 = r.depth * 0.5f, d = r.depth - z1 - 0.45f, high = 1.8f, c = x0 + w * 0.5f;
        foreach (float x in new[] { x0, x0 + w })
            foreach (float z in new[] { z1, z1 + d })
                Pole(r, new Vector3(x, 0f, z), high);
        KitParts.Panel(r, Weed, new Vector3(x0, 0.2f, z1 + 0.1f), new Vector3(x0 + 0.08f, high, z1 + d - 0.1f));
        KitParts.Panel(r, Weed, new Vector3(x0 + w - 0.08f, 0.2f, z1 + 0.1f), new Vector3(x0 + w, high, z1 + d - 0.1f));
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.08f, 0.2f, z1 + d - 0.08f), new Vector3(x0 + w - 0.08f, high, z1 + d));
        KitParts.ShingleRoof(r, Scale, Weed, new Vector3(x0 - 0.15f, high, z1 - 0.25f), w + 0.3f, d + 0.4f, 1.2f, false, 1f, 3);
        foreach (float xr in new[] { 0.6f, r.frontage - 0.6f })
        {
            float za = 0.45f, zb = z1 - 0.4f;
            foreach (float z in new[] { za, zb })
            {
                KitParts.Beam(r, Thicket, new Vector3(xr - 0.3f, 0f, z), new Vector3(xr, 1.5f, z), 0.05f);
                KitParts.Beam(r, Thicket, new Vector3(xr + 0.3f, 0f, z), new Vector3(xr, 1.5f, z), 0.05f);
            }
            KitParts.Beam(r, Thicket, new Vector3(xr, 1.5f, za - 0.05f), new Vector3(xr, 1.5f, zb + 0.05f), 0.05f);
            r.Begin(KitPart.Panel, Scale);
            for (float z = za + 0.25f; z < zb - 0.1f; z += 0.42f)
                foreach (float side in new[] { -1f, 1f })
                    r.Add(SolidShape.Dome, Scale, new Vector3(xr + side * 0.17f, 0.85f, z), new Vector3(0.36f, 0.08f, 0.32f), Quaternion.Euler(0f, 0f, side * -68f));
        }
        r.Door(c, 1.2f, 1.7f, 0.45f, 0f);
        KitBuildings.Sign(r, Thicket, Weed, Scale, new Vector3(c - 0.6f, 2.2f, 0.2f), 1f, SolidShape.Dome, new Vector3(0.4f, 0.12f, 0.3f));
        KitParts.Post(r, Thicket, new Vector3(c - 0.6f, 1.75f, 0.2f), 0.5f, 0.06f);
        r.sign = "a scale";
        KitBuildings.Inner(r, Weed, null, x0, z1, w, d, 0.1f, high);
        r.Place(KitBuildings.Furniture(Id, "hanging table"), c, z1 + 0.9f, 0f);
        r.Place(KitBuildings.Furniture(Id, "lashed chest"), x0 + 0.85f, z1 + d - 0.8f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z1), new Vector3(x0 + w, high, z1 + d));
        r.Block(SolidShape.Prism, Scale, new Vector3(x0 - 0.15f, high, z1 - 0.25f), new Vector3(x0 + w + 0.15f, high + 1.2f, z1 + d + 0.15f));
        r.Block(SolidShape.Box, Scale, new Vector3(0.3f, 0f, 0.45f), new Vector3(r.frontage - 0.3f, 1.5f, z1 - 0.4f));
    }

    static void PearlSeller(KitRecipe r)
    {
        float c = r.frontage * 0.5f, reach = Mathf.Min(c - 0.4f, 1.6f), cz = 0.4f + reach, high = 1.9f;
        for (int i = 0; i < 6; i++)
        {
            float a = Mathf.PI * (0.5f + i / 3f) + Mathf.PI / 6f;
            var foot = new Vector3(c + Mathf.Cos(a) * reach, 0f, cz + Mathf.Sin(a) * reach);
            Pole(r, foot, high);
            if (i != 3 && i != 4) KitParts.Panel(r, Weed, foot + new Vector3(-0.05f, 0.2f, -0.05f), foot + new Vector3(0.05f, 0.9f, 0.05f));
        }
        r.Begin(KitPart.ShingleRoof, Scale);
        r.Add(SolidShape.Dome, Scale, new Vector3(c, high + 0.8f, cz), new Vector3(reach * 2f + 0.5f, 1.3f, reach * 2f + 0.5f), Quaternion.identity);
        r.Begin(KitPart.Tub, Pearl);
        r.Add(SolidShape.Round, Pearl, new Vector3(c, high + 1.35f, cz), new Vector3(0.3f, 0.3f, 0.3f), Quaternion.identity);
        foreach (float x in new[] { c - 0.75f, c - 0.45f, c + 0.45f, c + 0.75f })
        {
            KitParts.Beam(r, Rope, new Vector3(x, high - 0.05f, cz - reach * 0.85f), new Vector3(x, 1.4f, cz - reach * 0.85f), 0.015f);
            r.Begin(KitPart.Panel, Pearl);
            r.Add(SolidShape.Round, Pearl, new Vector3(x, 1.35f, cz - reach * 0.85f), new Vector3(0.09f, 0.09f, 0.09f), Quaternion.identity);
        }
        float back = cz + reach + 0.4f;
        Pole(r, new Vector3(c - 1.1f, 0f, back + 1.2f), 1.4f);
        Pole(r, new Vector3(c + 1.1f, 0f, back + 1.2f), 1.4f);
        KitParts.Beam(r, Thicket, new Vector3(c - 1.15f, 1.3f, back + 1.2f), new Vector3(c + 1.15f, 1.3f, back + 1.2f), 0.06f);
        r.Place(KitBuildings.Furniture(Id, "lashed chest"), c, back + 0.4f, 0f);
        r.Door(c, 1.2f, 1.7f, cz - reach * 0.87f, 0f);
        KitBuildings.Sign(r, Thicket, Weed, Pearl, new Vector3(c + reach * 0.5f, 1.85f, 0.15f), 1f, SolidShape.Round, new Vector3(0.25f, 0.25f, 0.25f));
        r.sign = "a pearl";
        r.Inside = true;
        KitParts.RoundFloor(r, Weed, new Vector3(c, 0f, cz), reach - 0.1f, 0.05f);
        r.Place(KitBuildings.Furniture(Id, "hanging table"), c, cz + reach * 0.4f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Round, Weed, new Vector3(c - reach, 0f, cz - reach), new Vector3(c + reach, high, cz + reach));
        r.Block(SolidShape.Dome, Scale, new Vector3(c - reach - 0.25f, high - 0.6f, cz - reach - 0.25f), new Vector3(c + reach + 0.25f, high + 0.7f, cz + reach + 0.25f));
    }

    static void RopeMaker(KitRecipe r)
    {
        float w = r.frontage - 0.8f, x0 = 0.4f, z0 = 0.4f, c = x0 + w * 0.5f, shed = Mathf.Max(1.8f, r.depth * 0.3f), zs = r.depth - 0.4f - shed;
        for (float z = z0; z < zs - 0.5f; z += 1.4f)
        {
            Pole(r, new Vector3(x0, 0f, z), 1.1f);
            Pole(r, new Vector3(x0 + w, 0f, z), 1.1f);
        }
        KitParts.Screen(r, Thicket, Thicket, new Vector3(x0 + 0.2f, 0.4f, zs - 0.1f), true, w - 0.4f, 0.9f, 4, 1, 0.1f);
        foreach (float x in new[] { x0 + 0.5f, x0 + 0.75f, x0 + w - 0.75f, x0 + w - 0.5f })
            KitParts.Beam(r, Rope, new Vector3(x, 0.85f, z0 + 0.15f), new Vector3(x, 0.85f, zs - 0.12f), 0.04f);
        KitParts.Beam(r, Thicket, new Vector3(x0, 1.0f, z0), new Vector3(x0 + w * 0.3f, 1.0f, z0), 0.08f);
        KitParts.Beam(r, Thicket, new Vector3(x0 + w * 0.7f, 1.0f, z0), new Vector3(x0 + w, 1.0f, z0), 0.08f);
        foreach (float x in new[] { x0, x0 + w })
        {
            Pole(r, new Vector3(x, 0f, zs), 1.3f);
            Pole(r, new Vector3(x, 0f, r.depth - 0.4f), 0.8f);
        }
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.08f, 0.2f, r.depth - 0.48f), new Vector3(x0 + w - 0.08f, 0.8f, r.depth - 0.4f));
        Slope(r, Weed, x0 - 0.1f, x0 + w + 0.1f, zs - 0.1f, 1.38f, r.depth - 0.4f, 0.86f, 0.08f);
        r.Begin(KitPart.Tub, Rope);
        r.Add(SolidShape.Round, Rope, new Vector3(x0 + w - 0.6f, 0.15f, r.depth - 1.1f), new Vector3(0.8f, 0.3f, 0.8f), Quaternion.identity);
        r.Add(SolidShape.Round, Rope, new Vector3(x0 + w - 0.6f, 0.4f, r.depth - 1.1f), new Vector3(0.6f, 0.2f, 0.6f), Quaternion.identity);
        r.Door(c, 1.2f, 1.6f, z0, 0f);
        KitBuildings.Sign(r, Thicket, Weed, Rope, new Vector3(x0 + 0.05f, 1.5f, 0.15f), 1f, SolidShape.Round, new Vector3(0.3f, 0.3f, 0.12f));
        KitParts.Post(r, Thicket, new Vector3(x0 + 0.05f, 0.6f, 0.15f), 0.95f, 0.08f);
        r.sign = "a knot";
        KitBuildings.Inner(r, Weed, null, x0, z0, w, r.depth - z0 - 0.4f, 0.1f, 1f);
        r.Place(KitBuildings.Furniture(Id, "weed stool"), x0 + 0.9f, r.depth - 1.25f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Rope, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 1.1f, zs));
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, zs), new Vector3(x0 + w, 1.4f, r.depth - 0.4f));
    }

    static void Fishmonger(KitRecipe r)
    {
        float w = r.frontage - 0.7f, x0 = 0.35f, z0 = 0.6f, d = Mathf.Min(r.depth - z0 - 0.9f, 4.6f), front = 2.9f, back = 2.4f, c = x0 + w * 0.5f;
        Pole(r, new Vector3(x0, 0f, z0), front);
        Pole(r, new Vector3(x0 + w, 0f, z0), front);
        Pole(r, new Vector3(x0, 0f, z0 + d), back);
        Pole(r, new Vector3(x0 + w, 0f, z0 + d), back);
        Slope(r, Weed, x0 - 0.2f, x0 + w + 0.2f, z0 - 0.4f, front + 0.12f, z0 + d + 0.3f, back - 0.02f, 0.08f);
        KitParts.Beam(r, Thicket, new Vector3(x0, 2.5f, z0 + 0.05f), new Vector3(x0 + w, 2.5f, z0 + 0.05f), 0.07f);
        for (float x = x0 + 0.35f; x < x0 + w - 0.2f; x += 0.45f)
        {
            if (Mathf.Abs(x - c) < 0.7f) continue;
            KitParts.Beam(r, Rope, new Vector3(x, 2.48f, z0 + 0.05f), new Vector3(x, 2.05f, z0 + 0.05f), 0.015f);
            r.Begin(KitPart.Panel, Scale);
            r.Add(SolidShape.Round, Scale, new Vector3(x, 1.75f, z0 + 0.05f), new Vector3(0.14f, 0.6f, 0.06f), Quaternion.identity);
        }
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.08f, 0.2f, z0 + d - 0.07f), new Vector3(x0 + w - 0.08f, 1.1f, z0 + d));
        r.Place(KitBuildings.Furniture(Id, "water skin"), x0 + w - 0.5f, z0 + d + 0.45f, 0f);
        r.Door(c, 1.2f, 1.9f, z0, 0f);
        KitBuildings.Sign(r, Thicket, Weed, Scale, new Vector3(x0 + 0.05f, 2.3f, 0.15f), 1f, SolidShape.Round, new Vector3(0.12f, 0.45f, 0.06f));
        r.sign = "a fish";
        KitBuildings.Inner(r, Weed, null, x0, z0, w, d, 0.1f, 1f);
        r.Place(KitBuildings.Furniture(Id, "hanging table"), x0 + 0.85f, z0 + 1.3f, 90f);
        r.Place(KitBuildings.Furniture(Id, "lashed chest"), c, z0 + d - 1f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Weed, new Vector3(x0 - 0.2f, back - 0.2f, z0 - 0.4f), new Vector3(x0 + w + 0.2f, front + 0.15f, z0 + d + 0.3f));
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z0 + d - 0.1f), new Vector3(x0 + w, 1.1f, z0 + d));
    }

    static void Inn(KitRecipe r)
    {
        float w = r.frontage - 0.8f, x0 = 0.4f, porch = Mathf.Min(2.4f, r.depth * 0.24f), z0 = 0.4f + porch, d = r.depth - z0 - 0.55f, high = 2.4f, c = x0 + w * 0.5f;
        for (int i = 0; i <= 3; i++)
        {
            float z = z0 + d * i / 3f;
            Pole(r, new Vector3(x0, 0f, z), high);
            Pole(r, new Vector3(x0 + w, 0f, z), high);
        }
        Pole(r, new Vector3(x0 + 0.2f, 0f, 0.5f), 1.9f);
        Pole(r, new Vector3(x0 + w - 0.2f, 0f, 0.5f), 1.9f);
        Slope(r, Weed, x0, x0 + w, 0.3f, 1.95f, z0 + 0.1f, high - 0.05f, 0.08f);
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.08f, 0.2f, z0), new Vector3(c - 0.6f, high, z0 + 0.08f));
        KitParts.Panel(r, Weed, new Vector3(c + 0.6f, 0.2f, z0), new Vector3(x0 + w - 0.08f, high, z0 + 0.08f));
        KitBuildings.Slab(r, KitPart.Panel, CityLooks.Opening, new Vector3(c - 0.6f, 0.2f, z0 + 0.01f), new Vector3(c + 0.6f, 1.95f, z0 + 0.07f));
        KitParts.Panel(r, Weed, new Vector3(c - 0.6f, 1.95f, z0), new Vector3(c + 0.6f, high, z0 + 0.08f));
        KitParts.Panel(r, Weed, new Vector3(x0, 0.2f, z0 + 0.08f), new Vector3(x0 + 0.08f, high, z0 + d - 0.08f));
        KitParts.Panel(r, Weed, new Vector3(x0 + w - 0.08f, 0.2f, z0 + 0.08f), new Vector3(x0 + w, high, z0 + d - 0.08f));
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.08f, 0.2f, z0 + d - 0.08f), new Vector3(x0 + w - 0.08f, high, z0 + d));
        KitParts.ShingleRoof(r, Scale, Weed, new Vector3(x0 - 0.15f, high, z0 - 0.1f), w + 0.3f, d + 0.2f, 2.2f, true, 1f, 3);
        r.Door(c, 1.2f, 1.75f, 0.4f, 0f);
        KitBuildings.Sign(r, Thicket, Weed, Scale, new Vector3(x0 + 0.25f, 1.85f, 0.25f), 1f, SolidShape.Dome, new Vector3(0.3f, 0.25f, 0.3f));
        r.sign = "a cup";
        KitBuildings.Inner(r, Weed, null, x0, z0, w, d, 0.1f, high);
        var hammock = KitBuildings.Furniture(Id, "hammock");
        var post = KitBuildings.Furniture(Id, "girth post");
        for (float z = z0 + 3.2f; z < z0 + d - 0.6f; z += 1.5f)
        {
            r.Place(hammock, x0 + 1.65f, z, 0f);
            r.Place(post, x0 + 3.55f, z, 270f);
        }
        r.Place(KitBuildings.Furniture(Id, "fire basket"), x0 + w - 1.2f, z0 + 1.4f, 90f);
        r.Place(KitBuildings.Furniture(Id, "hanging table"), c - 0.3f, z0 + 1.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "weed stool"), c - 0.3f, z0 + 2.2f, 180f);
        r.Place(KitBuildings.Furniture(Id, "pearl lamp"), x0 + w - 0.6f, z0 + 3.1f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Prism, Scale, new Vector3(x0 - 0.15f, high, z0 - 0.1f), new Vector3(x0 + w + 0.15f, high + 2.2f, z0 + d + 0.1f), 90f);
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 1.8f, 0.3f), new Vector3(x0 + w, high, z0));
    }

    static void PontoonStore(KitRecipe r)
    {
        float w = r.frontage - 1f, x0 = 0.5f, z0 = 2.2f, d = r.depth - z0 - 0.4f, eave = 0.5f, rise = 3.6f, c = x0 + w * 0.5f, top = eave + rise;
        int frames = Mathf.Max(3, Mathf.RoundToInt(d / 3f));
        for (int i = 0; i <= frames; i++)
        {
            float z = i == 0 ? z0 - 0.35f : z0 + d * i / frames;
            Pad(r, new Vector3(x0 + 0.3f, 0f, z));
            Pad(r, new Vector3(x0 + w - 0.3f, 0f, z));
            KitParts.Beam(r, Thicket, new Vector3(x0 + 0.3f, 0.12f, z), new Vector3(c, top, z), 0.12f);
            KitParts.Beam(r, Thicket, new Vector3(x0 + w - 0.3f, 0.12f, z), new Vector3(c, top, z), 0.12f);
            KitParts.Lashing(r, new Vector3(c, top - 0.1f, z), 0.14f, false);
        }
        KitParts.Beam(r, Thicket, new Vector3(c, top, z0 - 0.2f), new Vector3(c, top, z0 + d + 0.2f), 0.14f);
        KitParts.ShingleRoof(r, Weed, null, new Vector3(x0, eave, z0 - 0.15f), w, d + 0.3f, rise, true, 0f, 1);
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.6f, 0.15f, z0 + d - 0.08f), new Vector3(x0 + w - 0.6f, 2.4f, z0 + d));
        float loft = 2.3f;
        KitParts.Decking(r, Thicket, new Vector3(c - 1.6f, loft, z0 + 2.5f), 3.2f, d - 3.5f, 0.08f, 0.5f, true);
        for (float z = z0 + 3f; z < z0 + d - 1f; z += 3f)
        {
            KitParts.Beam(r, Rope, new Vector3(c - 1.4f, loft + 0.08f, z), new Vector3(c - 0.1f, top - 0.1f, z), 0.03f);
            KitParts.Beam(r, Rope, new Vector3(c + 1.4f, loft + 0.08f, z), new Vector3(c + 0.1f, top - 0.1f, z), 0.03f);
        }
        r.Begin(KitPart.Panel, Rope);
        for (float z = z0 + 3f; z < z0 + d - 1.5f; z += 2.5f)
            r.Add(SolidShape.Dome, Rope, new Vector3(c, loft + 0.38f, z), new Vector3(1.6f, 0.6f, 1.4f), Quaternion.identity);
        var chest = KitBuildings.Furniture(Id, "lashed chest");
        for (float z = z0 + 1.2f; z < z0 + d - 1f; z += 3.4f)
        {
            r.Place(chest, x0 + 1.6f, z, 90f);
            r.Place(chest, x0 + w - 1.6f, z, 90f);
        }
        r.Place(KitBuildings.Furniture(Id, "lashing frame"), x0 + 1.6f, 1f, 0f);
        r.Door(c, 2f, 2.4f, z0, 0f);
        r.Block(SolidShape.Prism, Weed, new Vector3(x0, 0f, z0), new Vector3(x0 + w, top, z0 + d), 90f);
    }

    static void BurialStair(KitRecipe r)
    {
        float c = r.frontage * 0.5f, z0 = 1.6f, zp = r.depth - 4.6f, half = 1.1f;
        var post = KitBuildings.Furniture(Id, "girth post");
        r.Place(post, c - 1.2f, 0.6f, 0f);
        r.Place(post, c + 1.2f, 0.6f, 0f);
        KitParts.Beam(r, Rope, new Vector3(c - 1.2f, 0.85f, 0.6f), new Vector3(c - half, 0.3f, z0), 0.04f);
        KitParts.Beam(r, Rope, new Vector3(c + 1.2f, 0.85f, 0.6f), new Vector3(c + half, 0.3f, z0), 0.04f);
        for (float z = z0; z < zp; z += 3f)
        {
            Pad(r, new Vector3(c - half, 0f, z));
            Pad(r, new Vector3(c + half, 0f, z));
        }
        KitParts.Beam(r, Thicket, new Vector3(c - half, 0.2f, z0), new Vector3(c - half, 0.2f, zp + 0.2f), 0.14f);
        KitParts.Beam(r, Thicket, new Vector3(c + half, 0.2f, z0), new Vector3(c + half, 0.2f, zp + 0.2f), 0.14f);
        for (float z = z0 + 0.4f; z < zp; z += 0.75f)
            KitParts.Beam(r, Thicket, new Vector3(c - half - 0.1f, 0.3f, z), new Vector3(c + half + 0.1f, 0.3f, z), 0.1f);
        for (float z = z0 + 0.4f; z < zp; z += 3f)
        {
            KitParts.Lashing(r, new Vector3(c - half, 0.3f, z), 0.16f, false);
            KitParts.Lashing(r, new Vector3(c + half, 0.3f, z), 0.16f, false);
        }
        float pw = Mathf.Min(3.4f, c - 1f);
        foreach (float x in new[] { c - pw, c - pw * 0.33f, c + pw * 0.33f, c + pw })
            foreach (float z in new[] { zp + 0.3f, r.depth - 0.6f })
                Pole(r, new Vector3(x, 0f, z), 0.55f);
        KitParts.Decking(r, Thicket, new Vector3(c - pw - 0.2f, 0.55f, zp + 0.1f), pw * 2f + 0.4f, r.depth - 0.4f - zp, 0.08f, 0.4f, false);
        foreach (float x in new[] { c - 1.6f, c + 1.6f })
            Pole(r, new Vector3(x, 0.63f, r.depth - 0.5f), 3.6f);
        KitParts.Beam(r, Thicket, new Vector3(c - 1.7f, 4.1f, r.depth - 0.5f), new Vector3(c + 1.7f, 4.1f, r.depth - 0.5f), 0.12f);
        KitParts.Beam(r, Rope, new Vector3(c, 4.05f, r.depth - 0.5f), new Vector3(c, 1.6f, r.depth - 0.5f), 0.03f);
        var lamp = KitBuildings.Furniture(Id, "pearl lamp");
        for (float z = z0 + 3f; z < zp; z += 6f)
        {
            r.Place(lamp, c - half - 0.9f, z, 0f);
            r.Place(lamp, c + half + 0.9f, z, 0f);
        }
        foreach (float side in new[] { -1f, 1f })
            foreach (float off in new[] { 4.5f, 7.5f })
            {
                float x = c + side * Mathf.Min(off, c - 0.6f), za = z0 + 1f, zb = zp - 1f;
                int n = 5;
                for (int i = 0; i <= n; i++) Pole(r, new Vector3(x, 0f, za + (zb - za) * i / n), 1.3f);
                KitParts.Beam(r, Rope, new Vector3(x, 1.2f, za), new Vector3(x, 1.2f, zb), 0.04f);
                for (int i = 0; i < n * 2; i++)
                {
                    float z = za + (zb - za) * (i + 0.5f) / (n * 2), hang = 0.35f + 0.3f * Seeded.Unit(r.seed, i, (int)(side * 3f + off));
                    KitParts.Beam(r, Rope, new Vector3(x, 1.18f, z), new Vector3(x, 1.18f - hang, z), 0.025f);
                    KitParts.Lashing(r, new Vector3(x, 1.18f - hang, z), 0.03f);
                }
            }
        r.Door(c, 1.4f, 1.9f, 0.6f, 0f);
        r.Block(SolidShape.Box, Thicket, new Vector3(c - half, 0f, z0), new Vector3(c + half, 0.4f, zp));
        r.Block(SolidShape.Box, Thicket, new Vector3(c - pw, 0f, zp), new Vector3(c + pw, 0.65f, r.depth - 0.4f));
        r.Block(SolidShape.Box, Thicket, new Vector3(c - 1.7f, 0.6f, r.depth - 0.6f), new Vector3(c + 1.7f, 4.2f, r.depth - 0.4f));
    }

    static void FloatingPontoon(KitRecipe r)
    {
        float f = r.frontage, d = r.depth, c = f * 0.5f, half = ShipBerth.Needs.x * 0.5f + 0.2f, head = 4.2f, deck = 0.58f;
        float inner = c - half - 0.2f, outer = c + half + 0.2f, room = head + 0.2f;
        var lo = new Vector3(c - half, 0f, room);
        var hi = new Vector3(c + half, ShipBerth.Needs.y + 0.3f, d - 0.3f);
        r.ShipOn(lo, hi);
        foreach (var (a, b) in new[] { (0.3f, inner), (outer, f - 0.3f) })
        {
            for (float x = a + 0.25f; x < b - 0.1f; x += 0.9f)
                KitParts.Beam(r, Thicket, new Vector3(x, 0.25f, room), new Vector3(x, 0.25f, d - 0.2f), 0.45f);
            KitParts.Decking(r, Thicket, new Vector3(a, 0.5f, room), b - a, d - 0.2f - room, 0.08f, 0.6f, true);
            for (float z = room + 2f; z < d - 4f; z += 6f)
            {
                float edge = a < c ? b - 0.12f : a + 0.12f, post = a < c ? a + 0.3f : b - 0.3f;
                r.Begin(KitPart.Tub, Barnacle);
                r.Add(SolidShape.Round, Barnacle, new Vector3(edge, 0.35f, z), new Vector3(0.22f, 0.4f, 0.22f), Quaternion.identity);
                KitParts.Post(r, Thicket, new Vector3(post, deck, z + 3f), 0.8f, 0.16f);
                KitParts.Lashing(r, new Vector3(post, deck + 0.6f, z + 3f), 0.16f);
            }
        }
        for (float z = 0.45f; z < head; z += 0.9f)
            KitParts.Beam(r, Thicket, new Vector3(0.3f, 0.25f, z), new Vector3(f - 0.3f, 0.25f, z), 0.45f);
        KitParts.Decking(r, Thicket, new Vector3(0.3f, 0.5f, 0.2f), f - 0.6f, head - 0.2f, 0.08f, 0.6f, false);
        float lx = (0.3f + inner) * 0.5f, rx = (outer + f - 0.3f) * 0.5f, mid = (room + d) * 0.5f;
        r.Begin(KitPart.Beam, Thicket);
        for (int i = 0; i < 4; i++)
            r.Add(SolidShape.Round, Thicket, new Vector3(lx - 0.45f + 0.3f * i, deck + 0.12f + (i % 2) * 0.18f, room + 6f), new Vector3(0.22f, 9f, 0.22f), Quaternion.Euler(90f, 0f, 0f));
        foreach (float z in new[] { room + 3f, room + 6f, room + 9f })
            KitParts.Lashing(r, new Vector3(lx, deck + 0.25f, z), 0.7f, false);
        r.Begin(KitPart.Tub, CityLooks.Rope);
        foreach (float z in new[] { room + 13f, room + 14.3f })
            r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(lx, deck + 0.15f, z), new Vector3(1.1f, 0.3f, 1.1f), Quaternion.identity);
        var chest = KitBuildings.Furniture(Id, "lashed chest");
        r.Place(chest, rx, room + 4f, 90f, deck);
        r.Place(chest, rx, room + 6f, 90f, deck);
        for (int i = 0; i < 5; i++)
            ScaleOn(r, new Vector3(rx, deck + 0.08f + i * 0.09f, room + 10f), 0f, 1.1f - i * 0.12f);
        foreach (float z in new[] { room + 12.5f, room + 15f })
            KitParts.Post(r, Thicket, new Vector3(rx - 0.8f, deck, z), 1.6f, 0.1f);
        KitParts.Beam(r, Thicket, new Vector3(rx - 0.8f, deck + 1.5f, room + 12.4f), new Vector3(rx - 0.8f, deck + 1.5f, room + 15.1f), 0.06f);
        for (float z = room + 12.9f; z < room + 14.8f; z += 0.45f)
            ScaleOn(r, new Vector3(rx - 0.8f, deck + 1.1f, z), 90f, 0.4f);
        r.Place(KitBuildings.Furniture(Id, "lashing frame"), lx, 2.2f, 0f, deck);
        float gantry = hi.y + 1f;
        foreach (float x in new[] { inner - 0.5f, outer + 0.5f })
        {
            KitParts.Post(r, Thicket, new Vector3(x, deck, mid), gantry - deck + 0.1f, 0.24f);
            KitParts.Lashing(r, new Vector3(x, gantry, mid), 0.24f);
        }
        KitParts.Beam(r, Thicket, new Vector3(inner - 0.6f, gantry, mid), new Vector3(outer + 0.6f, gantry, mid), 0.22f);
        KitParts.Beam(r, Rope, new Vector3(c, gantry - 0.12f, mid), new Vector3(c, hi.y + 0.15f, mid), 0.04f);
        r.Door(c, 2.4f, 2.2f, 0.2f, deck);
        r.Block(SolidShape.Box, Thicket, new Vector3(0.3f, 0f, 0.2f), new Vector3(f - 0.3f, deck, head));
        r.Block(SolidShape.Box, Thicket, new Vector3(0.3f, 0f, room), new Vector3(inner, deck, d - 0.2f));
        r.Block(SolidShape.Box, Thicket, new Vector3(outer, 0f, room), new Vector3(f - 0.3f, deck, d - 0.2f));
    }

    static void Racks(KitRecipe r)
    {
        float w = r.frontage, d = r.depth;
        for (float z = 0.4f; z < d; z += 2.4f)
        {
            Pole(r, new Vector3(0.4f, 0f, z), 2.2f);
            Pole(r, new Vector3(w - 0.4f, 0f, z), 2.2f);
            KitParts.Beam(r, Thicket, new Vector3(0.4f, 2.1f, z), new Vector3(w - 0.4f, 2.1f, z), 0.08f);
            for (float x = 0.9f; x < w - 0.7f; x += 0.5f)
            {
                r.Begin(KitPart.Panel, Scale);
                r.Add(SolidShape.Dome, Scale, new Vector3(x, 1.7f, z), new Vector3(0.35f, 0.1f, 0.3f), Quaternion.Euler(90f, 0f, 0f));
            }
        }
        r.Door(w * 0.5f, 1f, 1.5f, 0.4f);
        r.Block(SolidShape.Box, Scale, new Vector3(0.3f, 0f, 0.3f), new Vector3(w - 0.3f, 2.2f, d - 0.3f));
    }

    static void Pen(KitRecipe r)
    {
        float w = r.frontage - 0.8f, d = r.depth - 0.8f, x0 = 0.4f, z0 = 0.4f;
        foreach (var (a, b) in new[] { (new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0f, z0)), (new Vector3(x0, 0f, z0 + d), new Vector3(x0 + w, 0f, z0 + d)), (new Vector3(x0, 0f, z0), new Vector3(x0, 0f, z0 + d)), (new Vector3(x0 + w, 0f, z0), new Vector3(x0 + w, 0f, z0 + d)) })
        {
            Pole(r, a, 1.1f);
            var lo = Vector3.Min(a, b) + new Vector3(0f, 0.25f, 0f);
            var hi = Vector3.Max(a, b) + new Vector3(0.06f, 1.05f, 0.06f);
            if (a.z == z0 && b.z == z0)
            {
                KitParts.Panel(r, Weed, lo, new Vector3(x0 + w * 0.5f - 0.6f, hi.y, hi.z));
                KitParts.Panel(r, Weed, new Vector3(x0 + w * 0.5f + 0.6f, lo.y, lo.z), hi);
            }
            else KitParts.Panel(r, Weed, lo, hi);
        }
        r.Door(x0 + w * 0.5f, 1f, 1f, z0, 0f);
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 1.1f, z0 + d));
    }

    static void Padded(KitRecipe r, System.Action<KitRecipe> make, float frontage, float depth)
    {
        var inner = new KitRecipe(r.city, r.type, r.role, false, frontage, depth, r.seed);
        make(inner);
        r.Place(inner, r.frontage * 0.5f, r.depth * 0.5f, 0f, 0f);
        r.placed.Clear();
    }

    static void Hammock(KitRecipe r)
    {
        Pole(r, new Vector3(0.35f, 0f, 0.5f), 1.6f);
        Pole(r, new Vector3(2.65f, 0f, 0.5f), 1.6f);
        KitParts.Beam(r, Rope, new Vector3(0.35f, 1.4f, 0.5f), new Vector3(0.8f, 0.8f, 0.5f), 0.03f);
        KitParts.Beam(r, Rope, new Vector3(2.65f, 1.4f, 0.5f), new Vector3(2.2f, 0.8f, 0.5f), 0.03f);
        KitParts.Arch(r, Weed, null, 0.8f, 2.2f, 0.5f, 0.8f, 0.8f, 0f, -0.25f, 0.05f);
        r.Rest(new Vector3(1.5f, 0.6f, 0.5f), 90f, true);
    }

    static void Chest(KitRecipe r)
    {
        Pad(r, new Vector3(0.45f, 0f, 0.4f));
        r.Begin(KitPart.Panel, Weed);
        r.Add(SolidShape.Box, Weed, new Vector3(0.32f, 0.25f, 0.35f), new Vector3(0.35f, 0.25f, 0.4f), Quaternion.Euler(0f, 12f, 0f));
        r.Add(SolidShape.Round, Scale, new Vector3(0.6f, 0.24f, 0.45f), new Vector3(0.3f, 0.24f, 0.3f), Quaternion.identity);
        r.Begin(KitPart.Panel, Rope);
        r.Add(SolidShape.Dome, Rope, new Vector3(0.45f, 0.29f, 0.4f), new Vector3(0.72f, 0.42f, 0.62f), Quaternion.identity);
        foreach (var c in new[] { new Vector3(0.08f, 0f, 0.08f), new Vector3(0.82f, 0f, 0.08f), new Vector3(0.08f, 0f, 0.72f), new Vector3(0.82f, 0f, 0.72f) })
        {
            Pad(r, c);
            KitParts.Beam(r, Rope, c + Vector3.up * 0.15f, new Vector3(0.45f, 0.35f, 0.4f) + (c - new Vector3(0.45f, 0f, 0.4f)) * 0.5f, 0.02f);
        }
    }

    static void Stool(KitRecipe r)
    {
        foreach (var f in new[] { new Vector3(0.08f, 0f, 0.1f), new Vector3(0.82f, 0f, 0.1f), new Vector3(0.45f, 0f, 0.85f) })
        {
            Pad(r, f);
            KitParts.Beam(r, Thicket, f + Vector3.up * 0.12f, new Vector3(0.45f, 1.9f, 0.45f), 0.06f);
        }
        KitParts.Lashing(r, new Vector3(0.45f, 1.85f, 0.45f), 0.12f);
        KitParts.Beam(r, Rope, new Vector3(0.45f, 1.85f, 0.45f), new Vector3(0.25f, 0.46f, 0.42f), 0.02f);
        KitParts.Beam(r, Rope, new Vector3(0.45f, 1.85f, 0.45f), new Vector3(0.65f, 0.46f, 0.42f), 0.02f);
        KitParts.Plank(r, Thicket, new Vector3(0.2f, 0.42f, 0.28f), new Vector3(0.7f, 0.46f, 0.58f));
        r.Rest(new Vector3(0.45f, 0.46f, 0.42f), 180f, RestPose.Slung);
    }

    static void Table(KitRecipe r)
    {
        foreach (float x in new[] { 0.05f, 1.35f })
        {
            KitParts.Beam(r, Thicket, new Vector3(x, 0f, 0.05f), new Vector3(x, 1.5f, 0.4f), 0.05f);
            KitParts.Beam(r, Thicket, new Vector3(x, 0f, 0.75f), new Vector3(x, 1.5f, 0.4f), 0.05f);
        }
        KitParts.Beam(r, Thicket, new Vector3(0.05f, 1.5f, 0.4f), new Vector3(1.35f, 1.5f, 0.4f), 0.06f);
        KitParts.Screen(r, Thicket, Thicket, new Vector3(0.2f, 0.7f, 0.1f), true, 1f, 0.04f, 5, 1, 0.6f);
        KitParts.Beam(r, Rope, new Vector3(0.25f, 1.48f, 0.4f), new Vector3(0.25f, 0.74f, 0.4f), 0.02f);
        KitParts.Beam(r, Rope, new Vector3(1.15f, 1.48f, 0.4f), new Vector3(1.15f, 0.74f, 0.4f), 0.02f);
    }

    static void Lamp(KitRecipe r)
    {
        foreach (var f in new[] { new Vector3(0.08f, 0f, 0.1f), new Vector3(0.72f, 0f, 0.1f), new Vector3(0.4f, 0f, 0.72f) })
            KitParts.Beam(r, Thicket, f, new Vector3(0.4f, 1.6f, 0.32f), 0.04f);
        KitParts.Lashing(r, new Vector3(0.4f, 1.56f, 0.32f), 0.08f);
        KitParts.Beam(r, Rope, new Vector3(0.4f, 1.55f, 0.32f), new Vector3(0.4f, 1.05f, 0.32f), 0.015f);
        r.Begin(KitPart.Tub, Pearl);
        r.Add(SolidShape.Dome, Pearl, new Vector3(0.4f, 1f, 0.32f), new Vector3(0.18f, 0.1f, 0.18f), Quaternion.Euler(180f, 0f, 0f));
    }

    static void FireBasket(KitRecipe r)
    {
        foreach (float x in new[] { 0.1f, 1.3f })
        {
            Pad(r, new Vector3(x, 0f, 0.12f));
            Pad(r, new Vector3(x, 0f, 0.88f));
            KitParts.Beam(r, Thicket, new Vector3(x, 0.12f, 0.12f), new Vector3(x, 1.5f, 0.5f), 0.06f);
            KitParts.Beam(r, Thicket, new Vector3(x, 0.12f, 0.88f), new Vector3(x, 1.5f, 0.5f), 0.06f);
            KitParts.Lashing(r, new Vector3(x, 1.45f, 0.5f), 0.1f);
        }
        KitParts.Beam(r, Thicket, new Vector3(0.05f, 1.5f, 0.5f), new Vector3(1.35f, 1.5f, 0.5f), 0.06f);
        KitParts.Beam(r, Rope, new Vector3(0.7f, 1.48f, 0.5f), new Vector3(0.7f, 0.75f, 0.5f), 0.02f);
        r.Begin(KitPart.Tub, Scale);
        r.Add(SolidShape.Dome, Scale, new Vector3(0.7f, 0.6f, 0.5f), new Vector3(0.5f, 0.3f, 0.5f), Quaternion.Euler(180f, 0f, 0f));
        Pad(r, new Vector3(0.7f, 0f, 0.5f));
        r.Begin(KitPart.Plank, Scale);
        r.Add(SolidShape.Round, Scale, new Vector3(0.7f, 0.2f, 0.5f), new Vector3(0.8f, 0.04f, 0.7f), Quaternion.identity);
    }

    static void Stall(KitRecipe r)
    {
        foreach (float x in new[] { 0.1f, 2.1f })
        {
            KitParts.Beam(r, Thicket, new Vector3(x, 0f, 0.1f), new Vector3(x, 1.9f, 0.6f), 0.05f);
            KitParts.Beam(r, Thicket, new Vector3(x, 0f, 1.1f), new Vector3(x, 1.9f, 0.6f), 0.05f);
            KitParts.Lashing(r, new Vector3(x, 1.85f, 0.6f), 0.08f);
        }
        KitParts.Beam(r, Thicket, new Vector3(0.1f, 1.9f, 0.6f), new Vector3(2.1f, 1.9f, 0.6f), 0.06f);
        KitParts.Screen(r, Thicket, Weed, new Vector3(0.3f, 0.85f, 0.3f), true, 1.6f, 0.04f, 4, 1, 0.6f);
        KitParts.Beam(r, Rope, new Vector3(0.35f, 1.88f, 0.6f), new Vector3(0.35f, 0.89f, 0.6f), 0.02f);
        KitParts.Beam(r, Rope, new Vector3(1.85f, 1.88f, 0.6f), new Vector3(1.85f, 0.89f, 0.6f), 0.02f);
    }

    static void GirthPost(KitRecipe r)
    {
        Pole(r, new Vector3(0.4f, 0f, 0.4f), 0.9f);
        KitParts.Lashing(r, new Vector3(0.4f, 0.5f, 0.4f), 0.15f);
        r.Rest(new Vector3(0.4f, 0.9f, 0.52f), 180f, RestPose.Lean);
    }

    static void WaterSkin(KitRecipe r)
    {
        foreach (var f in new[] { new Vector3(0.1f, 0f, 0.1f), new Vector3(0.7f, 0f, 0.1f), new Vector3(0.4f, 0f, 0.7f) })
            KitParts.Beam(r, Thicket, f, new Vector3(0.4f, 1.6f, 0.35f), 0.05f);
        KitParts.Lashing(r, new Vector3(0.4f, 1.55f, 0.35f), 0.12f);
        r.Begin(KitPart.Tub, Weed);
        r.Add(SolidShape.Dome, Weed, new Vector3(0.4f, 0.95f, 0.35f), new Vector3(0.4f, 0.5f, 0.35f), Quaternion.Euler(180f, 0f, 0f));
    }

    static void SignPiece(KitRecipe r)
    {
        Pole(r, new Vector3(0.15f, 0f, 0.25f), 2.4f);
        KitParts.Beam(r, Thicket, new Vector3(0.1f, 2.2f, 0.25f), new Vector3(0.7f, 2.2f, 0.25f), 0.04f);
        KitParts.Panel(r, Weed, new Vector3(0.3f, 0.9f, 0.23f), new Vector3(0.65f, 2.18f, 0.27f));
        r.Begin(KitPart.Panel, Pearl);
        r.Add(SolidShape.Round, Pearl, new Vector3(0.15f, 2.5f, 0.25f), new Vector3(0.18f, 0.18f, 0.18f), Quaternion.identity);
    }

    static void LashingFrame(KitRecipe r)
    {
        foreach (float x in new[] { 0.15f, 2.25f })
            foreach (float z in new[] { 0.2f, 1f })
                Pole(r, new Vector3(x, 0f, z), 1f);
        foreach (float y in new[] { 0.45f, 0.95f })
        {
            KitParts.Beam(r, Thicket, new Vector3(0.1f, y, 0.2f), new Vector3(2.3f, y, 0.2f), 0.06f);
            KitParts.Beam(r, Thicket, new Vector3(0.1f, y, 1f), new Vector3(2.3f, y, 1f), 0.06f);
        }
        foreach (float x in new[] { 0.6f, 1.2f, 1.8f })
            KitParts.Lashing(r, new Vector3(x, 0.95f, 0.2f), 0.07f, false);
    }

    static void TurningDrum(KitRecipe r)
    {
        Pole(r, new Vector3(0.12f, 0f, 0.4f), 1.8f);
        Pole(r, new Vector3(1.08f, 0f, 0.4f), 1.8f);
        KitParts.Beam(r, Thicket, new Vector3(0.08f, 1.7f, 0.4f), new Vector3(1.12f, 1.7f, 0.4f), 0.05f);
        KitParts.Beam(r, Rope, new Vector3(0.4f, 1.68f, 0.4f), new Vector3(0.4f, 1.25f, 0.4f), 0.02f);
        KitParts.Beam(r, Rope, new Vector3(0.8f, 1.68f, 0.4f), new Vector3(0.8f, 1.25f, 0.4f), 0.02f);
        r.Begin(KitPart.Tub, Scale);
        r.Add(SolidShape.Round, Scale, new Vector3(0.6f, 0.95f, 0.4f), new Vector3(0.6f, 0.62f, 0.6f), Quaternion.Euler(90f, 0f, 0f), KitCost.Of(SolidShape.Round));
        KitParts.Beam(r, Rope, new Vector3(1.08f, 1.2f, 0.4f), new Vector3(1.08f, 0.7f, 0.55f), 0.015f);
        r.Begin(KitPart.Post, Pearl);
        r.Add(SolidShape.Round, Pearl, new Vector3(1.08f, 0.66f, 0.56f), new Vector3(0.1f, 0.1f, 0.1f), Quaternion.identity);
    }

    static void Workshop(KitRecipe r) => KitWorkshop.Make(r, new WorkshopOf { wall = Weed, corner = null, plinth = null, roof = Scale, frame = Thicket, bench = Thicket, stock = Rope, trade = Pearl, kind = WorkshopRoof.Dome, lashed = true, high = 2.6f, awning = 1.2f, rise = 1.3f, tradeShape = SolidShape.Round, tradeSize = new Vector3(0.6f, 0.5f, 0.6f) });
}

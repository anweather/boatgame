using UnityEngine;

// The city on the giant's back (C31; the design's A.5): houses of shed scale and woven weed lashed down to a living back. This file is its catalog: every kind of building and piece of furniture, each with its size, what it is for and what it tells, and the method that makes it, which stands in the GiantCity file named for it.
public static class GiantKit
{
    public const string Id = "giant";

    public static readonly KitCity City = GiantStreetKit.Filled(new KitCity(Id, "giant", "giantsback", "the city on the giant's back", "a name knotted in cord on a weed-woven board, the riders' knots",
        new[]
        {
            new KitType("girth house", BuildingRole.House, false, 4f, 7f, GiantCityHouses.House, "a frame of thicket poles on barnacle pads, weed walls, a scale roof curved like a shell, lashed to the girth at four points"),
            new KitType("flank hut", BuildingRole.PoorHouse, false, 3.5f, 5f, GiantCityHouses.FlankHut, "a lean-to on the wet flank: two tall poles at the girth and two short ones downhill, a roof of weed mat sloping to the hide, a few old scales patched on"),
            new KitType("brow house", BuildingRole.Great, true, 10f, 30f, GiantCityHouses.BrowHouse, "the great building: a long lashed hall down the brow, its floor the giant's hide, hammocks in rows, the turning drum at its front and a window of scales over the eye"),
            new KitType("barnacle market", BuildingRole.Market, true, 14f, 10f, GiantCityHouses.Market, "stalls hung from a girth round the blowhole well, packed up before the giant turns"),
            new KitType("scale smith", BuildingRole.Shop, true, 6f, 8f, GiantCityWorks.ScaleSmith, "where shed scales are trimmed and drilled into armour for hulls: a hung bench, scales racked") { laid = false },
            new KitType("blowhole well-house", BuildingRole.Works, true, 10f, 10f, GiantCityHouses.WellHouse, "a ring of lashed frames round the blowhole pool, a spout-guard of scales overhead"),
            new KitType("scale-curing racks", BuildingRole.Works, false, 3f, 12f, GiantCityWorks.Racks, "scales hung to dry from lashed poles, flashing in the sun") { trade = "scale curer", smoky = true },
            new KitType("goat pen", BuildingRole.Works, false, 8f, 8f, GiantCityWorks.Pen, "weed hurdles lashed to thicket stakes set in barnacle pads") { smoky = true },
            new KitType("floating pontoon", BuildingRole.Shipyard, false, 16f, 40f, GiantCityWorks.FloatingPontoon, "the quay and the mending berth: two arms of log decking moored off the lee flank, joined at their head, moving with the giant; she lies between them under a lifting gantry, scale, rope, spars and weed for her seams stowed on the arms") { floating = true },
            new KitType("scale seller", BuildingRole.Shop, true, 4f, 7f, GiantCityWorks.ScaleSeller, "a yard before a low shed: two A-frame racks of shed scales leant either side of the walk in, the shed's shell roof ridged across the plot over the counter at the back") { sign = "a scale", word = "scale shop" },
            new KitType("pearl seller", BuildingRole.Shop, true, 4f, 7f, GiantCityWorks.PearlSeller, "a round booth of six poles under a dome of scale, strings of pearls hung in its mouth, a cargo net of shell behind") { sign = "a pearl", word = "pearl shop" },
            new KitType("rope maker", BuildingRole.Shop, true, 4f, 7f, GiantCityWorks.RopeMaker, "a short rope walk, all of it lower than a rider: strands stretched between a twisting frame and its posts, a weed cover sloping over the coils at the back") { sign = "a knot", word = "rope shop" },
            new KitType("fishmonger", BuildingRole.Shop, true, 4f, 7f, GiantCityWorks.Fishmonger, "a high weed awning on four tall poles, open all round, fish hung from its front beam over a hung counter") { sign = "a fish", word = "fish shop" },
            new KitType("inn", BuildingRole.Shop, true, 6f, 10f, GiantCityHouses.Inn, "a lashed hall behind a porch under a weed lean-to, a shell roof ridged down its length; inside a row of hammocks slung across one side, a girth post at each to hold at the hour, and on the other a fire basket, a hanging table and a sling seat") { zone = CityZone.Waterfront, sign = "a cup", word = "inn" },
            new KitType("pontoon store", BuildingRole.Store, false, 10f, 16f, GiantCityWorks.PontoonStore, "a long ridge tent of weed mat on thicket A-frames by the pontoon, its eaves near the hide, cargo nets heaped along both sides under a loft hung from the ridge, a lashing frame at its door") { floors = 2 },
            new KitType("sea-burial stair", BuildingRole.Sacred, false, 24f, 24f, GiantCityHouses.BurialStair, "girth posts at its head, a pole stair lashed flat down the flank to a giving-off platform and the frame the dead are lowered from, lines of knotted cords either side, a knot for each one given to the sea"),
            new KitType("workshop", BuildingRole.Works, false, 4f, 7f, GiantCityWorks.Workshop, "a woven weed workshop open to the girth on lashed thicket posts under a curved scale roof, a thicket bench at its front, rope coils racked inside and a pearl basket by the bench"),
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Bed, "hammock", 3f, 1f, GiantCityPieces.Hammock, "a weed-cord hammock slung between two lashed poles on pads, so the back's roll passes under it; lie"),
            KitType.Piece(FurnitureKind.Store, "lashed chest", 1.5f, 1.4f, r => GiantCityPieces.Padded(r, GiantCityPieces.Chest, 0.9f, 0.8f), "a cargo net: bundles heaped on a barnacle pad under a net of weed cord lashed down to four pads, never nailed; it rides a turn"),
            KitType.Piece(FurnitureKind.Seat, "weed stool", 1.5f, 1.5f, r => GiantCityPieces.Padded(r, GiantCityPieces.Stool, 0.9f, 0.9f), "a sling seat: a board on two cords hung from a lashed tripod, swinging level whatever the back does; sit"),
            KitType.Piece(FurnitureKind.Table, "hanging table", 1.4f, 0.8f, GiantCityPieces.Table, "a board of lashed poles hung on cords from a frame, level whatever the back does"),
            KitType.Piece(FurnitureKind.Lamp, "pearl lamp", 0.8f, 0.8f, GiantCityPieces.Lamp, "oil in a barnacle-pearl shell hung in the middle of a lashed tripod, swinging free"),
            KitType.Piece(FurnitureKind.Hearth, "fire basket", 2f, 1.6f, r => GiantCityPieces.Padded(r, GiantCityPieces.FireBasket, 1.4f, 1f), "the hearth: a scale-lined fire basket hung from a pole between two lashed A-frames, over a scale tray on pads, never on the hide"),
            KitType.Piece(FurnitureKind.MarketStall, "hung stall", 2.2f, 1.2f, GiantCityPieces.Stall, "a board hung from a pole between two lashed tripods, folded in a breath"),
            KitType.Piece("", "girth post", 0.8f, 0.8f, GiantCityPieces.GirthPost, "a short pole on a pad where the girth rope is lashed down: the street's post to lean on",
                "along the girth rope that runs round the giant's back, at every street's end", "lean on it; take hold of it with both hands in the giant's hour"),
            KitType.Piece(FurnitureKind.Water, "water skin", 0.8f, 0.8f, GiantCityPieces.WaterSkin, "a skin of the blowhole well's water hung from a tripod"),
            KitType.Piece(FurnitureKind.Sign, "sign", 1.2f, 0.7f, r => GiantCityPieces.Padded(r, GiantCityPieces.SignPiece, 0.8f, 0.5f), "a long knotted-cord banner hung from a short yard on a lashed pole, a barnacle pearl on its top"),
            KitType.Piece("", "lashing frame", 2.8f, 1.6f, r => GiantCityPieces.Padded(r, GiantCityPieces.LashingFrame, 2.4f, 1.2f), "a long low frame of poles on four pads with two rails: every loose thing is tied to it before the giant's hour",
                "by every house's door and along the market's edge", "lash a carried thing to a rail with two hands before the hour, and cast it off after"),
            KitType.Piece("", "turning drum", 1.6f, 0.8f, r => GiantCityPieces.Padded(r, GiantCityPieces.TurningDrum, 1.2f, 0.8f), "a drum of stretched scale-skin hung on cords between two poles on pads, its beater on a cord: beaten when the giant stirs",
                "on the brow house's front and at both ends of the girth rope", "beat it with a hand when the back begins to turn: the warning that carries across the whole back"),
        })
    {
        earthwork = new("giant.barnacle", CityLooks.CliffWorn, CityLooks.Mossed, "giant.scale", "giant.barnacle", "giant.barnacle", CityLooks.Dulled, "giant.barnacle", CityLooks.CliffWorn, CityLooks.CliffBare, CityLooks.CliffDeep, "giant.scale", "giant.weed"),
        braced = true,
        dyes = new Color[] { new(0.46f, 0.49f, 0.51f), new(0.37f, 0.43f, 0.32f), new(0.47f, 0.29f, 0.32f) },
        dress = (r, street, house) => SevenCitiesDress.Giant.Of(r, street, house),
        streetWall = CityLooks.AshCourse,
        underFloor = "giant.thicket",
        waiting = new[] { "girth house", "flank hut", "brow house", "barnacle market", "scale smith", "blowhole well-house", "scale-curing racks", "goat pen", "floating pontoon", "scale seller", "pearl seller", "rope maker", "pontoon store", "sea-burial stair" },
    });
}

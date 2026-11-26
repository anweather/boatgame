using UnityEngine;

// The city on the sleeping giant's back (C31; the design's A.5): nothing may be cut into the giant, so everything is carried and lashed: frames of back-thicket poles, walls woven of weed, roofs of shed scales laid like shingles and curved like a shell, footings that are pads of barnacle-filled baskets, never stakes, every joint a lashing; the girth house hung from a girth rope, the brow house over the eye, the barnacle market round the blowhole, the well-house, the scale-smith, the pontoon quay, the curing racks and the goat pens; and its furniture, hammocks, lashed chests nothing nails down, weed-cushioned stools, a hanging table, pearl-shell lamps, a fire basket on a scale tray, hung stalls, a girth's lashing post, a water skin, and its signs: a thing hung from a lashed pole over a board whose name is knotted in cord, the riders' knots.
public static class GiantKit
{
    const string Id = "giant";
    const string Scale = "giant.scale", Pearl = "giant.pearl", Weed = "giant.weed", Thicket = "giant.thicket", Barnacle = "giant.barnacle", Rope = CityLooks.Rope;
    const float Inset = 0.45f;

    public static readonly KitCity City = new KitCity(Id, "giant", "giantsback", "the city on the giant's back", "a name knotted in cord on a weed-woven board, the riders' knots",
        new[]
        {
            new KitType("girth house", BuildingRole.House, false, 4f, 7f, House, "a frame of thicket poles on barnacle pads, weed walls, a scale roof curved like a shell, lashed to the girth at four points"),
            new KitType("brow house", BuildingRole.Great, true, 20f, 12f, BrowHouse, "the great building: a long lashed hall across the brow, its floor the giant's hide, a window of scales over the eye"),
            new KitType("barnacle market", BuildingRole.Market, true, 14f, 10f, Market, "stalls hung from a girth round the blowhole well, packed up before the giant turns"),
            new KitType("scale smith", BuildingRole.Shop, true, 6f, 8f, ScaleSmith, "where shed scales are trimmed and drilled into armour for hulls: a hung bench, scales racked"),
            new KitType("well-house", BuildingRole.Shop, true, 8f, 8f, WellHouse, "a ring of lashed frames round the blowhole pool, a spout-guard of scales overhead"),
            new KitType("pontoon quay", BuildingRole.Works, false, 6f, 16f, Pontoon, "decking on lashed logs moored along the lee flank, moving with the giant"),
            new KitType("curing racks", BuildingRole.Works, false, 4f, 8f, Racks, "scales hung to dry from lashed poles, flashing in the sun"),
            new KitType("goat pen", BuildingRole.Works, false, 6f, 6f, Pen, "weed hurdles lashed to thicket stakes set in barnacle pads"),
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

    static void BrowHouse(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 3f, x0 = Inset, z0 = Inset;
        for (float x = x0; x <= x0 + w + 0.01f; x += w / 6f)
        {
            if (Mathf.Abs(x - (x0 + w * 0.5f)) > 0.5f) Pole(r, new Vector3(x, 0f, z0), high);
            Pole(r, new Vector3(x, 0f, z0 + d), high);
        }
        float door = w * 0.5f;
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.1f, 0.25f, z0), new Vector3(x0 + door - 1f, high, z0 + 0.1f));
        KitParts.Panel(r, Weed, new Vector3(x0 + door + 1f, 0.25f, z0), new Vector3(x0 + w - 0.1f, high, z0 + 0.1f));
        KitParts.Panel(r, Weed, new Vector3(x0 + door - 1f, 2.4f, z0), new Vector3(x0 + door + 1f, high, z0 + 0.1f));
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.1f, 0.25f, z0 + d - 0.1f), new Vector3(x0 + w * 0.4f, high, z0 + d));
        KitParts.Panel(r, Weed, new Vector3(x0 + w * 0.6f, 0.25f, z0 + d - 0.1f), new Vector3(x0 + w - 0.1f, high, z0 + d));
        KitParts.Screen(r, Thicket, Scale, new Vector3(x0 + w * 0.4f, 0.6f, z0 + d - 0.12f), true, w * 0.2f, 2.2f, 4, 3, 0.12f);
        KitParts.Panel(r, Weed, new Vector3(x0, 0.25f, z0 + 0.1f), new Vector3(x0 + 0.1f, high, z0 + d - 0.1f));
        KitParts.Panel(r, Weed, new Vector3(x0 + w - 0.1f, 0.25f, z0 + 0.1f), new Vector3(x0 + w, high, z0 + d - 0.1f));
        r.Door(x0 + door, 2f, 2.2f, z0, 0f);
        KitParts.ShingleRoof(r, Scale, Weed, new Vector3(x0 - 0.2f, high, z0 - 0.2f), w + 0.4f, d + 0.4f, 2.6f, false, 1f, 4);
        KitParts.Beam(r, Rope, new Vector3(0.05f, high + 2.75f, z0 + d * 0.5f), new Vector3(r.frontage - 0.05f, high + 2.75f, z0 + d * 0.5f), 0.07f);
        r.Inside = true;
        var hammock = KitBuildings.Furniture(Id, "hammock");
        for (float x = x0 + 2f; x < x0 + w * 0.35f; x += 1.5f) r.Place(hammock, x, z0 + d - 1.8f, 90f);
        for (float x = x0 + w * 0.68f; x < x0 + w - 1.5f; x += 1.5f) r.Place(hammock, x, z0 + d - 1.8f, 90f);
        r.Place(KitBuildings.Furniture(Id, "fire basket"), x0 + w * 0.5f, z0 + d * 0.55f, 0f);
        r.Place(KitBuildings.Furniture(Id, "hanging table"), x0 + w * 0.3f, z0 + 2.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "weed stool"), x0 + w * 0.3f, z0 + 3.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "lashed chest"), x0 + w - 1.2f, z0 + 1.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "pearl lamp"), x0 + w * 0.7f, z0 + 2.2f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Dome, Scale, new Vector3(x0 - 0.2f, high - 0.3f, z0 - 0.2f), new Vector3(x0 + w + 0.2f, high + 2.6f, z0 + d + 0.2f));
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
        KitBuildings.Sign(r, Thicket, Weed, Weed, new Vector3(c + 1.1f, 2f, 0.3f), 1f, SolidShape.Dome, new Vector3(0.3f, 0.4f, 0.25f));
        r.sign = "a water skin";
        r.Inside = true;
        KitParts.Footing(r, Barnacle, new Vector3(c, 0f, cz), 0.9f, 0.3f, 3, 10);
        r.Place(KitBuildings.Furniture(Id, "water skin"), c + reach - 0.9f, cz + 0.6f, 0f);
        r.Place(KitBuildings.Furniture(Id, "weed stool"), c - reach + 0.7f, cz + 0.4f, 90f);
        r.Inside = false;
        r.Block(SolidShape.Cone, Weed, new Vector3(c - reach, 0f, cz - reach), new Vector3(c + reach, 3.8f, cz + reach));
    }

    static void Pontoon(KitRecipe r)
    {
        float w = r.frontage - 0.6f, d = r.depth - 0.4f;
        for (float x = 0.5f; x < w; x += 0.9f) KitParts.Beam(r, Thicket, new Vector3(0.3f + x, 0.25f, 0.2f), new Vector3(0.3f + x, 0.25f, 0.2f + d), 0.45f);
        KitParts.Decking(r, Thicket, new Vector3(0.3f, 0.5f, 0.2f), w, d, 0.08f, 0.3f, true);
        for (float z = 1f; z < d; z += 3f)
        {
            KitParts.Lashing(r, new Vector3(0.6f, 0.4f, 0.2f + z), 0.5f, false);
            KitParts.Post(r, Thicket, new Vector3(0.5f, 0.58f, 0.2f + z), 0.6f, 0.15f);
        }
        r.Door(0.3f + w * 0.5f, w - 0.6f, 2f, 0.2f, 0.58f);
        r.Block(SolidShape.Box, Thicket, new Vector3(0.3f, 0f, 0.2f), new Vector3(0.3f + w, 0.6f, 0.2f + d));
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
}

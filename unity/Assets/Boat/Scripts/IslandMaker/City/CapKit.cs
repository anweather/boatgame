using UnityEngine;

// The town in the mushroom caps (C31, C36; the fungus wood's great settlement in Sites, "rope bridges between the caps; glowing lanterns"): walls carved from giant cap flesh, light as cork, on footings of soft tuff, domed cap roofs overhanging like the caps themselves, shelf fungus for boards, balconies and shelves, puffball for cushions, glow moss and lantern caps for light, lilac sand for floors and cloth dyed purple, and every fire kept in tuff because the flesh burns; each of the theme's building types its own recipe: the cap house, the root hut tucked under a root, the queen cap hall, the spore market under a cap canopy, the root slip (the yard where the ship is built on a tuff slip among the low roots, her cradle of keel blocks and shores, shelf-fungus boards and cut flesh stacked beside her, sheer legs of two stems, the fire under a dome in a tuff hearth), the spore mill with its hopper tower, the dye house's walled yard of vats, the lantern works with lantern caps growing on its roof, the lantern seller, the dyer, the flour seller, the eel seller, the inn with its room up in the cap, the spore store under a tuff vault, the rot garden where the fallen caps are laid to rot inside a ring of new caps, the fish landing's jetty, the cap tower and the rope bridges; and its furniture, puffball pouffes, shelf benches grown on the wall, cap-flesh beds, mushroom tables of a stem and a cap, tuff niches, lantern caps and glow-moss jars, the tuff stove, stalls under a parasol cap, a glow-moss lamp post, a tuff basin (the rot garden's marker), and its signs: a thing hung from a shelf-fungus bracket over a board whose letters are painted in glow moss, so they shine at night.
public static class CapKit
{
    const string Id = "cap";
    const string Flesh = "cap.capflesh", Shelf = "cap.shelf", Puff = "cap.puffball", Glow = "cap.glowmoss", Tuff = "cap.tuff", Lilac = "cap.lilac", Dye = "cap.dye", Lantern = "cap.lantern";
    const float Inset = 0.4f;

    public static readonly KitCity City = new KitCity(Id, "fungus", "capcity", "the town in the caps", "letters painted in glow moss on a shelf-fungus board, shining at night",
        new[]
        {
            new KitType("cap house", BuildingRole.House, false, 6f, 6f, House, "round-cornered walls of carved cap flesh on a tuff footing under a domed cap roof that overhangs like a mushroom's, a shelf-fungus balcony") { floors = 2 },
            new KitType("root hut", BuildingRole.PoorHouse, false, 4f, 5f, RootHut, "a low hut of tuff rubble tucked under a root of a giant cap, its one shelf-fungus slab of a roof leaning on the root"),
            new KitType("queen cap hall", BuildingRole.Great, true, 20f, 20f, Hall, "the great building: a hall with a broad stem of tuff rising through its shelf roof to one vast domed cap over the town, glow moss up its walls") { floors = 3 },
            new KitType("spore market", BuildingRole.Market, true, 16f, 16f, Market, "stalls round a ring under a canopy of caps on stalks"),
            new KitType("spore mill", BuildingRole.Works, false, 8f, 10f, SporeMill, "a low flesh mill house with a tall tuff hopper tower behind it, gills drying on a rack down its side and the quern turning outside") { trade = "miller", noisy = true },
            new KitType("dye house", BuildingRole.Works, false, 8f, 10f, DyeHouse, "a yard walled in tuff with the dye vats open to the air, wet purple cloth hung high between stalks, the dye fire in a tuff shed and flue at the back") { trade = "dyer", smoky = true },
            new KitType("lantern works", BuildingRole.Works, false, 6f, 8f, LanternWorks, "a dark flesh house with lantern caps grown on its flat roof and glow-moss panes, trimmed caps hung on a rack by the door") { trade = "lantern maker" },
            new KitType("root slip", BuildingRole.Shipyard, false, CityThemes.YardWide, CityThemes.YardDeep, RootSlip, "the yard among the low roots: a tuff slip from the street down to the water, the ship on her keel blocks propped by shelf-fungus shores, boards of shelf fungus and cut flesh stacked under a cap dome at the street end with the fire in a tuff hearth, sheer legs of two stems over her, a root arching over the gate"),
            new KitType("lantern seller", BuildingRole.Shop, true, 6f, 6f, LanternSeller, "a low shop under a flat shelf roof with one tall stalk carrying a great glowing lantern cap over it, lantern caps and jars inside") { sign = "a glowing cap", word = "lantern shop" },
            new KitType("dyer", BuildingRole.Shop, true, 6f, 6f, Dyer, "the dye shop: dyed cloth drying on frames on its flat roof, a cloth awning over the door, bolts inside") { sign = "a cloth", word = "dye shop" },
            new KitType("flour seller", BuildingRole.Shop, true, 6f, 6f, FlourSeller, "a beehive of cap flesh with a tuff oven built out at its side and a tuff flue, the quern and sieve inside") { sign = "a loaf", word = "flour shop" },
            new KitType("eel seller", BuildingRole.Shop, true, 6f, 6f, EelSeller, "a low stall-fronted shop under a lean shelf-fungus roof, a tuff tank of live eels and smoked eels hung on a rail outside") { sign = "an eel", word = "fish shop" },
            new KitType("inn", BuildingRole.Shop, true, 8f, 8f, Inn, "a round-walled room about a tuff stem with the sleeping room up in a wide cap over it, a stair outside up to the cap") { floors = 2, zone = CityZone.Waterfront, sign = "a cup", word = "inn" },
            new KitType("spore store", BuildingRole.Store, false, 10f, 16f, SporeStore, "a long store of tuff under a tuff barrel vault, cool and dark so the spores keep, an arched door and a loft hatch with its hoist") { floors = 2 },
            new KitType("rot garden", BuildingRole.Sacred, false, 24f, 24f, RotGarden, "the sacred ground: fallen caps laid on beds of lilac sand to rot back into the wood inside a ring of young caps, an old cap at its heart, a ring of tuff stones round it and the tuff basin at its gate"),
            new KitType("fish landing", BuildingRole.Works, false, 6f, 12f, FishLanding, "a shelf-fungus jetty on tuff posts out into the water, eel traps and a gutting bench under a lean roof at its street end") { zone = CityZone.Waterfront, trade = "fisher", water = true, wades = true },
            new KitType("cap tower", BuildingRole.Works, false, 5f, 5f, CapTower, "a tall stem of tuff and flesh to a cap high in the canopy, where the bridges start") { laid = false },
            new KitType("rope bridge", BuildingRole.Street, false, 14f, 2f, RopeBridge, "a rope bridge of shelf-fungus boards between two caps"),
            new KitType("workshop", BuildingRole.Works, false, 6f, 6f, Workshop, "a cap-flesh workshop open to the lane under a low domed cap that overhangs its front, a shelf-fungus bench, puffball stock racked inside and a dye vat by the bench") { floors = 2 },
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Seat, "puffball pouffe", 0.6f, 0.6f, Pouffe, "a dried puffball, springy; sit"),
            KitType.Piece(FurnitureKind.Seat, "shelf bench", 1.6f, 0.6f, ShelfBench, "a shelf fungus grown out from a tuff block as a seat; sit"),
            KitType.Piece(FurnitureKind.Bed, "cap bed", 2f, 1.2f, Bed, "a pod: half a young cap hollowed into a bowl and laid on two tuff chocks, lined with puffball down under a dyed cover; lie"),
            KitType.Piece(FurnitureKind.Table, "mushroom table", 1f, 1f, Table, "a stem with its cap, cut flat"),
            KitType.Piece(FurnitureKind.Store, "tuff niche", 1f, 0.5f, Niche, "a tuff block hollowed into shelves, stone so the damp and the spores stay out: the store"),
            KitType.Piece(FurnitureKind.Lamp, "lantern cap", 0.6f, 0.6f, LanternCap, "three glowing lantern caps of different heights grown from one tuff base"),
            KitType.Piece(FurnitureKind.Hearth, "tuff stove", 1.2f, 1f, Stove, "a tuff bowl brazier on three stubs under a tuff hood and flue that keeps the sparks off the caps"),
            KitType.Piece(FurnitureKind.MarketStall, "parasol stall", 2f, 2.4f, Stall, "a counter of shelf fungus under a small cap on its stalk"),
            KitType.Piece("", "glow post", 0.5f, 0.5f, GlowPost, "a moss lamp that must be fed: a stalk carrying a shelf-fungus cage of glow moss, a feeding cup of spore mash on a peg below it",
                "along the rope bridges' heads and round the market, a lamp to a stair", "pour a handful of spore mash into its cup with a hand; an unfed lamp dims over three nights, the sign of a street gone empty"),
            KitType.Piece(FurnitureKind.Water, "tuff basin", 1f, 1f, Basin, "a tuff basin on its stem under a cap's drip edge, where the drip from the caps is caught"),
            KitType.Piece("", "quern", 0.8f, 0.8f, Quern, "two tuff stones on a stand for grinding spore flour",
                "in the bakehouse and in every cap house's lower room", "turn the top stone by its peg with one hand, feed it spores with the other"),
            KitType.Piece(FurnitureKind.Sign, "sign", 0.7f, 0.5f, SignPiece, "a little cap on its stalk with a round glow-lettered board ringing the stalk, a loaf hung under the cap's edge"),
            KitType.Piece("", "spore sieve", 1.2f, 1f, SporeSieve, "a dyed cloth stretched on a shelf-fungus frame on four legs over a tuff basin: a cap's gills are shaken over it and the spores sift through for flour",
                "in the bakehouse and under the great cap's gills in the market", "hold a cut gill over it in both hands and shake; scoop the flour from the basin with a hand"),
        });

    static KitRecipe Piece(string name) => KitBuildings.Furniture(Id, name);

    static void House(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f - 0.8f, d = Mathf.Min(r.depth - Inset * 2f - 0.8f, 6f), x0 = Inset + 0.4f, z0 = Inset + 0.4f, high = v.tall == 1 ? 4.6f : 2.8f;
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(x0 - 0.1f, 0f, z0 - 0.1f), new Vector3(x0 + w + 0.1f, 0.4f, z0 + d + 0.1f));
        r.floor = 0.4f;
        float door = v.DoorAt(0f, w, KitBuildings.DoorWide);
        var front = new System.Collections.Generic.List<KitOpening>(KitBuildings.Front(r, w, door, 2, 0.8f));
        if (v.tall == 1) front.Add(new KitOpening(w * 0.5f - 0.4f, 0.8f, 1f, 3f));
        KitBuildings.Shell(r, Flesh, null, null, x0, z0, w, d, high, 0.45f, 0f, front.ToArray());
        r.Door(x0 + door, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        float capHigh = 1.4f + 0.2f * v.age;
        KitParts.Tower(r, Flesh, Flesh, new Vector3(x0 + w * 0.5f, 0.4f + high, z0 + d * 0.5f), w + 1.4f, d + 1.4f, capHigh, TowerHead.Dome, capHigh);
        if (v.extra == 1) KitParts.Plank(r, Shelf, new Vector3(x0 + w * 0.25f, 0.4f + high - 1.2f, z0 - 0.7f), new Vector3(x0 + w * 0.75f, 0.4f + high - 1.1f, z0));
        KitBuildings.Slab(r, KitPart.Panel, Glow, new Vector3(x0 + door - 0.7f, 0.4f, z0 - 0.04f), new Vector3(x0 + door - 0.6f, 1.4f, z0));
        r.floor = 0f;
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 0.4f, z0 + d));
        r.Block(SolidShape.Dome, Flesh, new Vector3(x0 - 0.7f, high + 0.4f, z0 - 0.7f), new Vector3(x0 + w + 0.7f, high + 0.4f + capHigh, z0 + d + 0.7f));
    }

    static void RootHut(KitRecipe r)
    {
        float w = r.frontage - 0.8f, d = r.depth - 1.6f, x0 = 0.4f, z0 = 0.4f, high = 1.9f, door = w * 0.4f;
        KitBuildings.Shell(r, Tuff, null, null, x0, z0, w, d, high, 0.35f, 0f, new[] { new KitOpening(door - 0.5f, 1f, 1.8f) });
        r.Door(x0 + door, 1f, 1.8f, z0);
        r.Begin(KitPart.Plank, Shelf);
        r.Add(SolidShape.Box, Shelf, new Vector3(x0 + w * 0.5f, high + 0.3f, z0 + d * 0.5f), new Vector3(w + 0.3f, 0.12f, d + 0.3f), Quaternion.Euler(-9f, 0f, 0f));
        KitParts.Arch(r, Flesh, null, z0 + d * 0.3f, r.depth - 0.25f, x0 + w * 0.78f, 0.5f, 0f, 0f, high + 1.8f, 0.45f, false);
        KitBuildings.Slab(r, KitPart.Panel, Glow, new Vector3(x0 + door + 0.6f, 0.6f, z0 - 0.04f), new Vector3(x0 + door + 0.9f, 1f, z0));
        r.Block(SolidShape.Box, Tuff, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 0.5f, z0 + d));
        r.Block(SolidShape.Box, Flesh, new Vector3(x0 + w * 0.78f - 0.25f, 0f, z0 + d * 0.3f), new Vector3(x0 + w * 0.78f + 0.25f, high + 1.8f, r.depth - 0.25f));
    }

    const float StemHigh = 5f, StemShare = 0.5f;

    static void Hall(KitRecipe r)
    {
        float w = r.frontage - 3f, d = r.depth - 3f, x0 = 1.5f, z0 = 1.5f, high = 5f;
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.5f, z0 + d));
        r.floor = 0.5f;
        var side = new[] { new KitOpening(2f, 1.2f, 2.4f, 1.2f), new KitOpening(d - 4f, 1.2f, 2.4f, 1.2f) };
        KitBuildings.Shell(r, Flesh, Tuff, null, x0, z0, w, d, high, 0.6f, 0f, new[] { new KitOpening(w * 0.5f - 1.5f, 3f, 3.2f) }, null, side, side);
        r.Door(x0 + w * 0.5f, 3f, 3.2f, z0);
        float cap = 0.5f + high + StemHigh;
        KitBuildings.Slab(r, KitPart.FlatRoof, Shelf, new Vector3(x0 - 0.4f, 0.5f + high, z0 - 0.4f), new Vector3(x0 + w + 0.4f, 0.8f + high, z0 + d + 0.4f));
        KitParts.Tower(r, Tuff, null, new Vector3(x0 + w * 0.5f, 0.8f + high, z0 + d * 0.5f), w * StemShare, d * StemShare, StemHigh - 0.3f, TowerHead.None, 0f);
        KitParts.Tower(r, Flesh, Flesh, new Vector3(x0 + w * 0.5f, cap, z0 + d * 0.5f), r.frontage - 0.2f, r.depth - 0.2f, 5f, TowerHead.Dome, 5f);
        for (float x = x0 + 1f; x < x0 + w - 0.5f; x += 2.5f) KitBuildings.Slab(r, KitPart.Panel, Glow, new Vector3(x, 0.5f, z0 - 0.05f), new Vector3(x + 0.12f, 0.5f + high, z0));
        KitBuildings.Inner(r, Lilac, Glow, x0, z0, w, d, 0.6f, high);
        KitParts.Tower(r, Tuff, null, new Vector3(x0 + w * 0.5f, 0.5f, z0 + d * 0.6f), 1.4f, 1.4f, high, TowerHead.None, 0f);
        var pouffe = Piece("puffball pouffe");
        for (int i = 0; i < 8; i++)
        {
            float a = Mathf.PI * 2f * i / 8f;
            r.Place(pouffe, x0 + w * 0.5f + Mathf.Cos(a) * 3.2f, z0 + d * 0.6f + Mathf.Sin(a) * 3.2f, 0f);
        }
        r.Place(Piece("shelf bench"), x0 + 1.4f, z0 + d * 0.5f, 90f);
        r.Place(Piece("shelf bench"), x0 + w - 1.4f, z0 + d * 0.5f, 270f);
        r.Place(Piece("tuff stove"), x0 + w * 0.5f, z0 + d - 1.3f, 180f);
        r.Place(Piece("lantern cap"), x0 + 1.4f, z0 + d - 1.4f, 0f);
        r.Place(Piece("lantern cap"), x0 + w - 1.4f, z0 + d - 1.4f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 0.5f, z0 + d));
        r.Block(SolidShape.Box, Tuff, new Vector3(x0 + w * (1f - StemShare) * 0.5f, high + 0.5f, z0 + d * (1f - StemShare) * 0.5f), new Vector3(x0 + w * (1f + StemShare) * 0.5f, cap, z0 + d * (1f + StemShare) * 0.5f));
        r.Block(SolidShape.Dome, Flesh, new Vector3(0.1f, cap, 0.1f), new Vector3(r.frontage - 0.1f, cap + 5f, r.depth - 0.1f));
    }

    static void Market(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, cx = w * 0.5f, cz = d * 0.5f;
        KitParts.Floor(r, Lilac, new Vector3(0.5f, 0f, 0.5f), new Vector3(w - 0.5f, 0.05f, d - 0.5f));
        r.floor = 0.05f;
        for (int i = 0; i < 6; i++)
        {
            float a = Mathf.PI * 2f * i / 6f + 0.4f;
            var foot = new Vector3(cx + Mathf.Cos(a) * (w * 0.32f), 0.05f, cz + Mathf.Sin(a) * (d * 0.32f));
            KitParts.Tower(r, Flesh, Flesh, foot, 0.6f, 0.6f, 5.5f, TowerHead.Dome, 1.2f, 6f);
        }
        KitParts.Tower(r, Flesh, Flesh, new Vector3(cx, 5.4f, cz), w * 0.5f, d * 0.5f, 1.6f, TowerHead.Dome, 1.6f);
        KitParts.Post(r, Flesh, new Vector3(cx, 0.05f, cz), 5.4f, 0.7f);
        r.Door(cx, 4f, 4f, 0.5f);
        r.Inside = true;
        var stall = Piece("parasol stall");
        for (int i = 0; i < 6; i++)
        {
            float a = Mathf.PI * 2f * i / 6f + 0.4f + Mathf.PI / 6f;
            if (Mathf.Sin(a) < -0.85f) continue;
            r.Place(stall, cx + Mathf.Cos(a) * (w * 0.3f), cz + Mathf.Sin(a) * (d * 0.3f), 0f);
        }
        r.Place(Piece("tuff basin"), cx + 1.5f, cz, 0f);
        r.Place(Piece("glow post"), cx - 1.2f, cz, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Dome, Flesh, new Vector3(1.5f, 4.5f, 1.5f), new Vector3(w - 1.5f, 7f, d - 1.5f));
    }

    static void RootSlip(KitRecipe r)
    {
        var need = ShipBerth.Needs;
        float w = r.frontage, d = r.depth, cx = w * 0.5f, half = need.x * 0.5f, keel = 0.9f;
        float z0 = d - need.z - 1.5f, z1 = d - 1.5f, top = keel + need.y;
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(cx - 2.6f, 0f, 1.2f), new Vector3(cx + 2.6f, 0.2f, d - 0.05f));
        foreach (float s in new[] { -1.4f, 1.4f }) KitParts.Plank(r, Shelf, new Vector3(cx + s - 0.15f, 0.2f, 1.4f), new Vector3(cx + s + 0.15f, 0.32f, d - 0.1f));
        for (float z = z0 + 1f; z < z1 - 0.5f; z += 3f)
            KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(cx - 0.55f, 0.32f, z), new Vector3(cx + 0.55f, keel, z + 0.6f));
        for (int i = 0; i < 5; i++)
        {
            float z = z0 + 3f + i * (need.z - 6f) / 4f;
            foreach (float s in new[] { -1f, 1f })
                KitParts.Beam(r, Shelf, new Vector3(cx + s * (half + 2.3f), 0.1f, z), new Vector3(cx + s * (half + 0.35f), keel + 2.6f, z), 0.16f);
        }
        float legs = half + 1.3f, zl = z0 + 5f, legHigh = top + 2.6f;
        foreach (float s in new[] { -1f, 1f })
        {
            KitParts.Post(r, Flesh, new Vector3(cx + s * legs, 0f, zl), legHigh, 0.45f);
            KitParts.Lashing(r, new Vector3(cx + s * legs, legHigh - 0.4f, zl), 0.45f);
        }
        KitParts.Beam(r, Shelf, new Vector3(cx - legs, legHigh - 0.4f, zl), new Vector3(cx + legs, legHigh - 0.4f, zl), 0.25f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(cx, legHigh - 0.55f, zl), new Vector3(cx, top + 0.3f, zl), 0.04f);
        float shed = z0 - 0.4f, posts = 3.4f;
        foreach (float x in new[] { 0.5f, w - 0.5f })
            foreach (float z in new[] { 1.6f, shed - 0.4f })
                KitParts.Post(r, Flesh, new Vector3(x, 0f, z), posts, 0.35f);
        KitParts.Tower(r, Flesh, Flesh, new Vector3(cx, posts, (shed + 0.6f) * 0.5f), w - 0.4f, shed - 0.6f, 2.2f, TowerHead.Dome, 2.2f);
        float stack = cx - 3.2f;
        for (int k = 0; k < 4; k++)
            KitParts.Plank(r, Shelf, new Vector3(0.9f, 0.1f + k * 0.22f, 3.2f), new Vector3(stack, 0.28f + k * 0.22f, shed - 1.2f));
        KitBuildings.Slab(r, KitPart.Plank, Flesh, new Vector3(w - stack + 0.4f, 0f, shed - 3.6f), new Vector3(w - 0.9f, 1.1f, shed - 1.2f));
        KitParts.Tub(r, CityLooks.Rope, new Vector3(w - 1.6f, 0f, 2.6f), 0.9f, 0.5f);
        KitParts.Wall(r, Tuff, null, null, new Vector3(w - stack + 0.2f, 0f, 3.4f), true, stack - 1.1f, 2.2f, 0.35f, 0f);
        r.Place(Piece("tuff stove"), w - stack * 0.5f - 0.2f, 4.6f, 180f);
        KitParts.Arch(r, Flesh, Tuff, 0.6f, w - 0.6f, 0.45f, 0.5f, 0f, 1f, (w - 1.2f) * 0.35f, 0.5f);
        r.Door(cx, 3f, 3f, 0.2f);
        r.ShipOn(new Vector3(cx - half, keel, z0), new Vector3(cx + half, top, z1));
        r.Block(SolidShape.Box, Tuff, new Vector3(cx - 2.6f, 0f, 1.2f), new Vector3(cx + 2.6f, keel, d - 0.05f));
        r.Block(SolidShape.Dome, Flesh, new Vector3(0.2f, posts, 0.6f), new Vector3(w - 0.2f, posts + 2.2f, shed));
        r.Block(SolidShape.Box, Flesh, new Vector3(cx - legs - 0.2f, 0f, zl - 0.2f), new Vector3(cx + legs + 0.2f, legHigh, zl + 0.2f));
    }

    static void SporeMill(KitRecipe r)
    {
        float x0 = Inset, z0 = Inset, w = r.frontage - 2.4f, d = r.depth * 0.5f, high = 2.6f;
        KitBuildings.Shell(r, Flesh, Tuff, Tuff, x0, z0, w, d, high, 0.45f, 0.4f, KitBuildings.Front(r, w, w * 0.5f, 2, 0.9f));
        r.Door(x0 + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        KitParts.FlatRoof(r, Shelf, Shelf, new Vector3(x0 - 0.2f, high, z0 - 0.2f), w + 0.4f, d + 0.2f, 0.18f, 0.25f, 0.15f);
        float tz = z0 + d + (r.depth - z0 - d - Inset) * 0.5f, tw = Mathf.Min(r.frontage * 0.55f, (r.depth - z0 - d - Inset) / 1.2f);
        KitParts.Tower(r, Tuff, Flesh, new Vector3(r.frontage * 0.4f, 0f, tz), tw, tw, 7.6f, TowerHead.Cap, 1.8f, 1.15f);
        KitParts.Beam(r, Shelf, new Vector3(r.frontage * 0.4f, 5.4f, tz - tw * 0.5f), new Vector3(r.frontage * 0.4f, 5.4f, tz - tw * 0.5f - 1.2f), 0.14f, false);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(r.frontage * 0.4f, 5.3f, tz - tw * 0.5f - 1.1f), new Vector3(r.frontage * 0.4f, high + 0.6f, tz - tw * 0.5f - 1.1f), 0.03f);
        KitParts.Screen(r, Shelf, Dye, new Vector3(r.frontage - 1.9f, 0f, z0 + 0.6f), false, d - 0.8f, 2.2f, 3, 2, 0.12f);
        r.Place(Piece("quern"), r.frontage - 0.9f, z0 + 0.4f + 0.6f, 0f);
        r.Place(Piece("spore sieve"), r.frontage - 0.75f, z0 + d + 1f, 90f);
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 0.4f, z0 + d));
        r.Block(SolidShape.Box, Tuff, new Vector3(r.frontage * 0.4f - tw * 0.5f, 0f, tz - tw * 0.5f), new Vector3(r.frontage * 0.4f + tw * 0.5f, 5.8f, tz + tw * 0.5f));
        r.Block(SolidShape.Pyramid, Flesh, new Vector3(r.frontage * 0.4f - tw * 0.58f, 5.8f, tz - tw * 0.58f), new Vector3(r.frontage * 0.4f + tw * 0.58f, 7.6f, tz + tw * 0.58f));
    }

    static void DyeHouse(KitRecipe r)
    {
        float x0 = Inset, z0 = Inset, w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, yard = d * 0.58f, gate = 1.6f;
        KitParts.Wall(r, Tuff, null, null, new Vector3(x0, 0f, z0), true, w, 1.1f, 0.35f, 0f, new KitOpening(w * 0.5f - gate * 0.5f, gate, 1.1f));
        KitParts.Wall(r, Tuff, null, null, new Vector3(x0, 0f, z0 + 0.35f), false, yard - 0.35f, 1.1f, 0.35f, 0f);
        KitParts.Wall(r, Tuff, null, null, new Vector3(x0 + w - 0.35f, 0f, z0 + 0.35f), false, yard - 0.35f, 1.1f, 0.35f, 0f);
        r.Door(x0 + w * 0.5f, gate, 2.2f, z0);
        foreach (float fx in new[] { 0.22f, 0.78f })
        {
            KitParts.Tub(r, Tuff, new Vector3(x0 + w * fx, 0f, z0 + yard * 0.62f), 1.3f, 0.8f);
            KitParts.Tub(r, Dye, new Vector3(x0 + w * fx, 0.6f, z0 + yard * 0.62f), 1.05f, 0.22f);
        }
        float line = z0 + yard * 0.3f, pole = 4.2f;
        foreach (float px in new[] { x0 + 0.6f, x0 + w - 0.6f }) KitParts.Post(r, Shelf, new Vector3(px, 0f, line), pole, 0.16f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(x0 + 0.6f, pole - 0.15f, line), new Vector3(x0 + w - 0.6f, pole - 0.15f, line), 0.03f);
        KitParts.Panel(r, Dye, new Vector3(x0 + 0.9f, 2.4f, line - 0.02f), new Vector3(x0 + w * 0.5f - 0.2f, pole - 0.15f, line + 0.02f));
        KitParts.Panel(r, CityLooks.Cloth, new Vector3(x0 + w * 0.5f + 0.2f, 2.6f, line - 0.02f), new Vector3(x0 + w - 0.9f, pole - 0.15f, line + 0.02f));
        float back = z0 + yard, bd = d - yard;
        KitBuildings.Shell(r, Tuff, null, null, x0, back, w, bd, 2.4f, 0.4f, 0f, new[] { new KitOpening(w * 0.5f - 1.2f, 2.4f, 2f) });
        KitParts.Tower(r, Flesh, Flesh, new Vector3(x0 + w * 0.5f, 2.4f, back + bd * 0.5f), w + 0.4f, bd + 0.4f, 1.3f, TowerHead.Dome, 1.3f);
        KitParts.Tower(r, Tuff, null, new Vector3(x0 + w - 0.7f, 0f, back + bd - 0.7f), 0.8f, 0.8f, 5.6f, TowerHead.None, 0f);
        r.Block(SolidShape.Box, Tuff, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 1.1f, back));
        r.Block(SolidShape.Dome, Flesh, new Vector3(x0 - 0.2f, 0f, back - 0.2f), new Vector3(x0 + w + 0.2f, 3.7f, back + bd + 0.2f));
        r.Block(SolidShape.Box, Tuff, new Vector3(x0 + w - 1.1f, 0f, back + bd - 1.1f), new Vector3(x0 + w - 0.3f, 5.6f, back + bd - 0.3f));
    }

    static void LanternWorks(KitRecipe r)
    {
        float x0 = Inset, z0 = 1.4f, w = r.frontage - Inset * 2f, d = r.depth - z0 - Inset, high = 2.4f, door = w * 0.62f;
        var front = new[] { new KitOpening(door - 0.55f, 1.1f, 2.1f) };
        KitBuildings.Shell(r, Flesh, Tuff, Tuff, x0, z0, w, d, high, 0.45f, 0.3f, front);
        r.Door(x0 + door, 1.1f, 2.1f, z0);
        KitParts.Screen(r, Shelf, Glow, new Vector3(x0, 0.9f, z0), false, d * 0.7f, 1f, 3, 1, 0.1f);
        KitParts.Screen(r, Shelf, Glow, new Vector3(x0 + w - 0.1f, 0.9f, z0), false, d * 0.7f, 1f, 3, 1, 0.1f);
        KitParts.FlatRoof(r, Shelf, Shelf, new Vector3(x0, high, z0), w, d, 0.15f, 0f, 0f);
        float roof = high + 0.15f;
        var caps = new[] { (0.3f, 0.3f, 1.6f), (0.7f, 0.45f, 1.1f), (0.35f, 0.75f, 2f), (0.72f, 0.85f, 0.8f) };
        foreach (var (fx, fz, h) in caps)
            KitParts.Tower(r, Shelf, Lantern, new Vector3(x0 + w * fx, roof, z0 + d * fz), 0.18f, 0.18f, h, TowerHead.Dome, 0.5f, 6f);
        float rx0 = x0 + 0.2f, rx1 = x0 + door - 0.8f;
        foreach (float px in new[] { rx0, rx1 }) KitParts.Post(r, Shelf, new Vector3(px, 0f, 0.6f), 2.2f, 0.1f);
        KitParts.Beam(r, Shelf, new Vector3(rx0, 2.1f, 0.6f), new Vector3(rx1, 2.1f, 0.6f), 0.08f);
        for (int i = 0; i < 3; i++)
        {
            float x = rx0 + (rx1 - rx0) * (i + 0.5f) / 3f;
            KitParts.Beam(r, CityLooks.Rope, new Vector3(x, 2.06f, 0.6f), new Vector3(x, 1.7f, 0.6f), 0.015f);
            r.Begin(KitPart.Panel, Lantern);
            r.Add(SolidShape.Dome, Lantern, new Vector3(x, 1.62f, 0.6f), new Vector3(0.32f, 0.16f, 0.32f), Quaternion.identity);
        }
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, roof, z0 + d));
        r.Block(SolidShape.Box, Lantern, new Vector3(x0 + w * 0.2f, roof, z0 + d * 0.25f), new Vector3(x0 + w * 0.8f, roof + 1.6f, z0 + d * 0.9f));
    }

    static void LanternSeller(KitRecipe r)
    {
        float x0 = Inset, z0 = 0.8f, w = r.frontage - Inset * 2f, d = r.depth - z0 - Inset, high = 2.5f;
        KitBuildings.Shell(r, Flesh, null, Tuff, x0, z0, w, d, high, 0.4f, 0.3f, KitBuildings.Front(r, w, w * 0.5f, 2, 0.9f));
        r.Door(x0 + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        KitParts.FlatRoof(r, Shelf, Shelf, new Vector3(x0 - 0.15f, high, z0 - 0.15f), w + 0.3f, d + 0.3f, 0.15f, 0.2f, 0.12f);
        var stalk = new Vector3(x0 + w * 0.68f, high + 0.15f, z0 + d * 0.62f);
        KitParts.Tower(r, Flesh, Lantern, stalk, 0.35f, 0.35f, 3.6f, TowerHead.Dome, 1.1f, 6f);
        KitBuildings.Sign(r, Shelf, Shelf, Lantern, new Vector3(x0 + 0.2f, 2.4f, 0.35f), 1f, SolidShape.Dome, new Vector3(0.35f, 0.2f, 0.35f));
        r.sign = "a glowing cap";
        KitBuildings.Inner(r, Lilac, Glow, x0, z0, w, d, 0.4f, high);
        r.Place(Piece("lantern cap"), x0 + 0.8f, z0 + d - 0.8f, 0f);
        r.Place(Piece("lantern cap"), x0 + w - 0.8f, z0 + d - 0.8f, 0f);
        r.Place(Piece("tuff niche"), x0 + w * 0.5f, z0 + d - 0.65f, 180f);
        r.Place(Piece("shelf bench"), x0 + 0.7f, z0 + d * 0.45f, 90f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 0.35f, z0 + d));
        r.Block(SolidShape.Dome, Lantern, new Vector3(stalk.x - 1.05f, stalk.y + 2.5f, stalk.z - 1.05f), new Vector3(stalk.x + 1.05f, stalk.y + 3.6f, stalk.z + 1.05f));
    }

    static void Dyer(KitRecipe r)
    {
        float x0 = Inset, z0 = 0.9f, w = r.frontage - Inset * 2f, d = r.depth - z0 - Inset, high = 2.9f;
        KitBuildings.Shell(r, Flesh, Tuff, Tuff, x0, z0, w, d, high, 0.45f, 0.4f, KitBuildings.Front(r, w, w * 0.5f, 2, 0.9f));
        r.Door(x0 + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        KitParts.FlatRoof(r, Tuff, Tuff, new Vector3(x0, high, z0), w, d, 0.2f, 0f, 0f);
        float roof = high + 0.2f;
        foreach (float fz in new[] { 0.3f, 0.7f })
            KitParts.Screen(r, Shelf, Dye, new Vector3(x0 + 0.3f, roof, z0 + d * fz), true, w - 0.6f, 2.2f, 2, 1, 0.08f);
        foreach (float px in new[] { x0 + w * 0.5f - 1.05f, x0 + w * 0.5f + 1.05f }) KitParts.Post(r, Shelf, new Vector3(px, 0f, 0.15f), 2.25f, 0.08f);
        r.Begin(KitPart.Panel, CityLooks.Cloth);
        r.Add(SolidShape.Box, CityLooks.Cloth, new Vector3(x0 + w * 0.5f, 2.35f, 0.5f), new Vector3(2.2f, 0.03f, 0.8f), Quaternion.Euler(18f, 0f, 0f));
        KitBuildings.Sign(r, Shelf, Shelf, Dye, new Vector3(x0 + 0.1f, 2.6f, 0.35f), 1f, SolidShape.Box, new Vector3(0.4f, 0.6f, 0.03f));
        r.sign = "a cloth";
        KitBuildings.Inner(r, Lilac, null, x0, z0, w, d, 0.45f, 0f);
        r.Place(Piece("mushroom table"), x0 + w * 0.5f, z0 + d * 0.55f, 0f);
        r.Place(Piece("tuff niche"), x0 + 1f, z0 + d - 0.7f, 180f);
        r.Place(Piece("tuff niche"), x0 + w - 1f, z0 + d - 0.7f, 180f);
        r.Place(Piece("puffball pouffe"), x0 + 0.85f, z0 + d * 0.4f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, roof, z0 + d));
        r.Block(SolidShape.Box, Dye, new Vector3(x0 + 0.3f, roof, z0 + d * 0.3f), new Vector3(x0 + w - 0.3f, roof + 2.2f, z0 + d * 0.7f));
    }

    static void FlourSeller(KitRecipe r)
    {
        float x0 = Inset, z0 = 0.6f, w = r.frontage - 1.8f, d = r.depth - z0 - Inset, high = 2.2f;
        KitBuildings.Shell(r, Flesh, null, Tuff, x0, z0, w, d, high, 0.45f, 0.3f, new[] { new KitOpening(w * 0.5f - 0.55f, 1.1f, 2.1f) });
        r.Door(x0 + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        KitParts.Tower(r, Puff, Puff, new Vector3(x0 + w * 0.5f, high, z0 + d * 0.5f), w + 0.3f, d + 0.3f, 2.8f, TowerHead.Dome, 2.8f);
        float ox = x0 + w + 0.6f, oz = z0 + d * 0.55f;
        r.Begin(KitPart.Tub, Tuff);
        r.Add(SolidShape.Dome, Tuff, new Vector3(ox, 0.7f, oz), new Vector3(1.1f, 1.4f, 1.8f), Quaternion.identity);
        KitParts.Tower(r, Tuff, null, new Vector3(ox, 0f, oz + 0.7f), 0.5f, 0.5f, 4.6f, TowerHead.None, 0f);
        KitBuildings.Sign(r, Shelf, Shelf, Puff, new Vector3(x0 + 0.1f, 2.2f, 0.35f), 1f, SolidShape.Dome, new Vector3(0.45f, 0.25f, 0.3f));
        r.sign = "a loaf";
        KitBuildings.Inner(r, Lilac, null, x0, z0, w, d, 0.45f, 0f);
        r.Place(Piece("quern"), x0 + 0.95f, z0 + d - 0.95f, 0f);
        r.Place(Piece("spore sieve"), x0 + w - 1.05f, z0 + d - 0.95f, 180f);
        r.Place(Piece("mushroom table"), x0 + 1f, z0 + 1.4f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Dome, Puff, new Vector3(x0 - 0.15f, high, z0 - 0.15f), new Vector3(x0 + w + 0.15f, high + 2.8f, z0 + d + 0.15f));
        r.Block(SolidShape.Box, Tuff, new Vector3(ox - 0.55f, 0f, oz - 0.9f), new Vector3(ox + 0.55f, 4.6f, oz + 0.95f));
    }

    static void EelSeller(KitRecipe r)
    {
        float x0 = Inset, z0 = 1.5f, w = r.frontage - Inset * 2f, d = r.depth - z0 - Inset, high = 2.3f, door = 1.1f;
        var front = new[] { new KitOpening(door - 0.55f, 1.1f, 2.1f), new KitOpening(door + 0.9f, w - door - 1.5f, 1f, 0.9f) };
        KitBuildings.Shell(r, Flesh, null, Tuff, x0, z0, w, d, high, 0.4f, 0.3f, front);
        r.Door(x0 + door, 1.1f, 2.1f, z0);
        r.Begin(KitPart.Plank, Shelf);
        r.Add(SolidShape.Box, Shelf, new Vector3(x0 + w * 0.5f, high + 0.6f, z0 + d * 0.5f - 0.4f), new Vector3(w + 0.3f, 0.12f, d + 1f), Quaternion.Euler(12f, 0f, 0f));
        KitParts.Tub(r, Tuff, new Vector3(x0 + w * 0.62f, 0f, 0.75f), 1.1f, 0.6f);
        float rx0 = x0 + w * 0.62f - 1.1f, rx1 = x0 + w - 0.15f;
        foreach (float px in new[] { rx0, rx1 }) KitParts.Post(r, Shelf, new Vector3(px, 0f, 0.25f), 2.4f, 0.1f);
        KitParts.Beam(r, Shelf, new Vector3(rx0, 2.3f, 0.25f), new Vector3(rx1, 2.3f, 0.25f), 0.07f);
        for (int i = 0; i < 4; i++)
        {
            r.Begin(KitPart.Panel, Puff);
            r.Add(SolidShape.Round, Puff, new Vector3(rx0 + (rx1 - rx0) * (i + 0.5f) / 4f, 1.9f, 0.25f), new Vector3(0.06f, 0.75f, 0.06f), Quaternion.identity);
        }
        KitBuildings.Sign(r, Shelf, Shelf, Puff, new Vector3(x0 + w - 0.1f, 2.6f, 0.3f), -1f, SolidShape.Round, new Vector3(0.08f, 0.5f, 0.08f));
        r.sign = "an eel";
        KitBuildings.Inner(r, Lilac, null, x0, z0, w, d, 0.4f, 0f);
        r.Place(Piece("mushroom table"), x0 + w * 0.6f, z0 + 1.2f, 0f);
        r.Place(Piece("tuff niche"), x0 + w - 0.9f, z0 + d - 0.65f, 180f);
        r.Place(Piece("shelf bench"), x0 + 1.4f, z0 + d - 0.7f, 180f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 0.4f, z0 + d));
    }

    static void Inn(KitRecipe r)
    {
        float x0 = 1f, z0 = 0.8f, w = r.frontage - 2f, d = r.depth - 1.6f, high = 3f, cx = x0 + w * 0.5f, cz = z0 + d * 0.5f;
        var front = new[] { new KitOpening(w * 0.5f - 0.6f, 1.2f, 2.2f), new KitOpening(0.5f, 0.8f, 0.9f, 1f), new KitOpening(w - 1.3f, 0.8f, 0.9f, 1f) };
        KitBuildings.Shell(r, Flesh, Tuff, Tuff, x0, z0, w, d, high, 0.5f, 0.4f, front);
        r.Door(cx, 1.2f, 2.2f, z0);
        KitParts.Tower(r, Flesh, Flesh, new Vector3(cx, high, cz), r.frontage - 0.4f, r.depth - 0.2f, 3.6f, TowerHead.Dome, 3.6f);
        KitParts.Stair(r, Shelf, null, new Vector3(x0 + w + 0.05f, 0f, z0 + 1.2f), r.frontage - x0 - w - 0.15f, 3.6f, 0f, high, true);
        KitBuildings.Sign(r, Shelf, Shelf, Tuff, new Vector3(x0 + 0.1f, 2.6f, 0.35f), -1f, SolidShape.Round, new Vector3(0.2f, 0.25f, 0.2f));
        r.sign = "a cup";
        KitBuildings.Inner(r, Lilac, Glow, x0, z0, w, d, 0.5f, high);
        KitParts.Tower(r, Tuff, Flesh, new Vector3(cx, 0f, z0 + d * 0.62f), 0.8f, 0.8f, high + 6f, TowerHead.Dome, 1.2f, 3.5f);
        r.Place(Piece("mushroom table"), x0 + 1.3f, z0 + d * 0.62f, 0f);
        r.Place(Piece("puffball pouffe"), x0 + 1.3f, z0 + d * 0.62f - 0.9f, 0f);
        r.Place(Piece("tuff stove"), x0 + w - 1.2f, z0 + d - 1.1f, 180f);
        r.Place(Piece("shelf bench"), x0 + 1.5f, z0 + d - 0.85f, 180f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Dome, Flesh, new Vector3(0.2f, high, 0.1f), new Vector3(r.frontage - 0.2f, high + 3.6f, r.depth - 0.1f));
        r.Block(SolidShape.Dome, Flesh, new Vector3(cx - 1.4f, high + 4.8f, z0 + d * 0.62f - 1.4f), new Vector3(cx + 1.4f, high + 6f, z0 + d * 0.62f + 1.4f));
    }

    static void SporeStore(KitRecipe r)
    {
        float x0 = 0.5f, z0 = 0.6f, w = r.frontage - 1f, d = r.depth - 1.2f, high = 3.4f, rise = w * 0.36f, cx = x0 + w * 0.5f, door = 2.2f;
        KitBuildings.Shell(r, Tuff, Tuff, null, x0, z0, w, d, high, 0.6f, 0f, new[] { new KitOpening(w * 0.5f - door * 0.5f, door, 2.6f) });
        KitParts.Arch(r, Tuff, Tuff, cx - door * 0.5f - 0.3f, cx + door * 0.5f + 0.3f, z0 - 0.15f, 0.3f, 0f, 2.2f, door * 0.5f + 0.3f, 0.3f);
        r.Door(cx, door, 2.6f, z0);
        r.Begin(KitPart.Arch, Tuff);
        r.Add(SolidShape.Dome, Tuff, new Vector3(cx, high + rise * 0.5f, z0 + d * 0.5f), new Vector3(w, rise, d), Quaternion.identity);
        foreach (float fz in new[] { 0.25f, 0.5f, 0.75f })
            KitParts.Arch(r, Tuff, null, x0 - 0.05f, x0 + w + 0.05f, z0 + d * fz, 0.4f, high - 0.6f, 0f, rise + 0.6f, 0.35f);
        KitParts.Panel(r, Shelf, new Vector3(cx - 0.6f, high + 0.3f, z0 - 0.05f), new Vector3(cx + 0.6f, high + 1.4f, z0));
        KitParts.Beam(r, Shelf, new Vector3(cx, high + 1.8f, z0), new Vector3(cx, high + 1.8f, 0.1f), 0.14f, false);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(cx, high + 1.75f, 0.15f), new Vector3(cx, 3f, 0.15f), 0.03f);
        foreach (float fx in new[] { 0.12f, 0.2f })
            KitParts.Tub(r, Puff, new Vector3(x0 + w * fx, 0f, 0.3f), 0.55f, 0.7f);
        r.Block(SolidShape.Box, Tuff, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Dome, Tuff, new Vector3(x0, high, z0), new Vector3(x0 + w, high + rise, z0 + d));
    }

    static void RotGarden(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, cx = w * 0.5f, cz = d * 0.5f + 0.5f, reach = Mathf.Min(w, d) * 0.44f, ring = reach * 0.62f;
        KitParts.Footing(r, Tuff, new Vector3(cx, 0f, cz), reach, 0.7f, r.seed, 18);
        r.Place(Piece("tuff basin"), cx, 1.1f, 0f);
        r.Door(cx + 1.3f, 1.6f, 2.5f, 0.2f);
        for (int i = 0; i < 12; i++)
        {
            float a = Mathf.PI * 2f * (i + 0.5f) / 12f;
            float h = 1.1f + 0.35f * ((i * 5) % 4);
            KitParts.Tower(r, Flesh, Flesh, new Vector3(cx + Mathf.Cos(a) * ring, 0f, cz + Mathf.Sin(a) * ring), 0.22f, 0.22f, h, TowerHead.Dome, 0.45f, 4.5f);
        }
        for (int i = 0; i < 4; i++)
        {
            float a = Mathf.PI * 0.5f * i + Mathf.PI * 0.25f;
            var bed = new Vector3(cx + Mathf.Cos(a) * ring * 0.55f, 0f, cz + Mathf.Sin(a) * ring * 0.55f);
            KitParts.Floor(r, Lilac, bed - new Vector3(1.4f, 0f, 1.4f), bed + new Vector3(1.4f, 0.12f, 1.4f));
            r.Begin(KitPart.Tub, Flesh);
            r.Add(SolidShape.Dome, Flesh, bed + new Vector3(0f, 0.12f + 0.3f, 0f), new Vector3(2.2f, 0.6f, 1.6f), Quaternion.Euler(0f, 45f + 90f * i, 0f));
        }
        KitParts.Post(r, Flesh, new Vector3(cx, 0f, cz), 0.9f, 0.9f);
        r.Begin(KitPart.Tub, Flesh);
        r.Add(SolidShape.Dome, Flesh, new Vector3(cx + 1.2f, 0.75f, cz + 0.6f), new Vector3(4.2f, 1.5f, 3.6f), Quaternion.Euler(0f, 20f, 0f));
        var post = Piece("glow post");
        foreach (float a in new[] { 0.25f, 0.75f, 1.25f, 1.75f })
            r.Place(post, cx + Mathf.Cos(Mathf.PI * a) * reach * 0.82f, cz + Mathf.Sin(Mathf.PI * a) * reach * 0.82f, 0f);
        r.Block(SolidShape.Dome, Flesh, new Vector3(cx - 1f, 0f, cz - 1.2f), new Vector3(cx + 3.3f, 1.6f, cz + 2.4f));
        r.Block(SolidShape.Round, Flesh, new Vector3(cx - ring, 0f, cz - ring), new Vector3(cx + ring, 1.4f, cz + ring));
    }

    static void FishLanding(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, cx = w * 0.5f, deck = 0.6f, jw = Mathf.Min(3f, w - 1f), shelter = Mathf.Min(3.4f, d * 0.3f);
        for (float z = shelter + 0.4f; z < d - 0.2f; z += 2.2f)
            foreach (float s in new[] { -1f, 1f })
                KitParts.Post(r, Tuff, new Vector3(cx + s * (jw * 0.5f - 0.15f), 0f, z), deck + 0.4f, 0.26f);
        KitParts.Decking(r, Shelf, new Vector3(cx - jw * 0.5f, deck - 0.08f, shelter), jw, d - shelter - 0.05f, 0.08f, 0.4f, true);
        foreach (float x in new[] { 0.4f, w - 0.4f }) KitParts.Post(r, Flesh, new Vector3(x, 0f, shelter - 0.3f), 2.6f, 0.25f);
        r.Begin(KitPart.Plank, Shelf);
        r.Add(SolidShape.Box, Shelf, new Vector3(cx, 2.4f, shelter * 0.5f), new Vector3(w - 0.2f, 0.1f, shelter - 0.1f), Quaternion.Euler(-8f, 0f, 0f));
        KitParts.Plank(r, Shelf, new Vector3(0.3f, 0.8f, shelter - 0.9f), new Vector3(cx - 0.9f, 0.88f, shelter - 0.3f));
        KitBuildings.Legs(r, Tuff, 0.45f, shelter - 0.8f, cx - 1.05f, shelter - 0.4f, 0.8f, 0.14f, false);
        foreach (float fz in new[] { 0.3f, 0.65f })
            KitParts.Tub(r, CityLooks.Rope, new Vector3(w - 0.75f, 0f, shelter * fz + 0.2f), 0.7f, 0.6f);
        r.Door(cx, 1.6f, 2.2f, 0.2f);
        r.Block(SolidShape.Box, Shelf, new Vector3(cx - jw * 0.5f, 0f, shelter), new Vector3(cx + jw * 0.5f, deck, d));
        r.Block(SolidShape.Box, Shelf, new Vector3(0.2f, 0f, 0.1f), new Vector3(w - 0.2f, 2.6f, shelter));
    }

    static void CapTower(KitRecipe r)
    {
        float c = r.frontage * 0.5f;
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(c - 1.2f, 0f, c - 1.2f), new Vector3(c + 1.2f, 0.8f, c + 1.2f));
        KitParts.Tower(r, Flesh, Flesh, new Vector3(c, 0.8f, c), 1.6f, 1.6f, 12f, TowerHead.Dome, 1.6f, 2.8f);
        KitParts.Stair(r, Shelf, null, new Vector3(c + 0.8f, 0f, 0.2f), 0.8f, 3.6f, 0f, 2.4f, true);
        r.Door(c + 1.2f, 0.8f, 2f, 0.2f);
        r.Block(SolidShape.Box, Flesh, new Vector3(c - 0.8f, 0f, c - 0.8f), new Vector3(c + 0.8f, 11.2f, c + 0.8f));
        r.Block(SolidShape.Dome, Flesh, new Vector3(0.2f, 11.2f, 0.2f), new Vector3(r.frontage - 0.2f, 12.8f, r.depth - 0.2f));
    }

    static void RopeBridge(KitRecipe r)
    {
        KitParts.Bridge(r, Shelf, CityLooks.Rope, Flesh, 0.2f, r.frontage - 0.2f, 0.3f, r.depth - 0.6f, 6f, 0.8f, 0.05f);
        r.Block(SolidShape.Box, Shelf, new Vector3(0.2f, 5f, 0.3f), new Vector3(r.frontage - 0.2f, 6f, r.depth - 0.3f));
    }

    static void Pouffe(KitRecipe r)
    {
        r.Begin(KitPart.Floor, Puff);
        r.Add(SolidShape.Dome, Puff, new Vector3(0.3f, 0.21f, 0.3f), new Vector3(0.58f, 0.42f, 0.58f), Quaternion.identity);
        r.Rest(new Vector3(0.3f, 0.42f, 0.3f), 180f, false);
    }

    static void ShelfBench(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Tuff, new Vector3(0f, 0f, 0.3f), new Vector3(1.6f, 1f, 0.5f));
        r.Begin(KitPart.Plank, Shelf);
        r.Add(SolidShape.Dome, Shelf, new Vector3(0.8f, 0.42f, 0.3f), new Vector3(1.5f, 0.12f, 0.6f), Quaternion.identity);
        r.Rest(new Vector3(0.8f, 0.48f, 0.2f), 180f, false, 2);
    }

    static void Bed(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(0.3f, 0f, 0.3f), new Vector3(0.6f, 0.12f, 0.9f));
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(1.4f, 0f, 0.3f), new Vector3(1.7f, 0.12f, 0.9f));
        r.Begin(KitPart.Tub, Flesh);
        r.Add(SolidShape.Dome, Flesh, new Vector3(1f, 0.36f, 0.6f), new Vector3(2f, 0.5f, 1.2f), Quaternion.Euler(180f, 0f, 0f));
        r.Begin(KitPart.Floor, Puff);
        r.Add(SolidShape.Round, Puff, new Vector3(1f, 0.55f, 0.6f), new Vector3(1.7f, 0.08f, 0.95f), Quaternion.identity);
        KitParts.Panel(r, Dye, new Vector3(0.7f, 0.59f, 0.25f), new Vector3(1.6f, 0.62f, 0.95f));
        r.Rest(new Vector3(1f, 0.62f, 0.6f), 90f, true);
    }

    static void Table(KitRecipe r)
    {
        KitParts.Post(r, Flesh, new Vector3(0.5f, 0f, 0.5f), 0.66f, 0.25f);
        r.Begin(KitPart.Plank, Flesh);
        r.Add(SolidShape.Dome, Flesh, new Vector3(0.5f, 0.74f, 0.5f), new Vector3(1f, 0.16f, 1f), Quaternion.identity);
    }

    static void Niche(KitRecipe r)
    {
        KitParts.Wall(r, Tuff, null, null, new Vector3(0f, 0f, 0f), true, 1f, 1.6f, 0.5f, 0f, new KitOpening(0.15f, 0.7f, 0.45f, 0.2f), new KitOpening(0.15f, 0.7f, 0.45f, 0.9f));
        KitBuildings.Slab(r, KitPart.Tub, Lantern, new Vector3(0.3f, 0.9f, 0.1f), new Vector3(0.5f, 1.05f, 0.3f));
    }

    static void LanternCap(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(0.1f, 0f, 0.1f), new Vector3(0.5f, 0.12f, 0.5f));
        var stalks = new[] { (new Vector3(0.2f, 0.12f, 0.22f), 1.3f, 0.24f), (new Vector3(0.4f, 0.12f, 0.25f), 0.9f, 0.2f), (new Vector3(0.3f, 0.12f, 0.42f), 0.55f, 0.16f) };
        foreach (var (foot, high, cap) in stalks)
        {
            KitParts.Post(r, Shelf, foot, high, 0.04f);
            r.Begin(KitPart.Tub, Lantern);
            r.Add(SolidShape.Dome, Lantern, foot + new Vector3(0f, high + cap * 0.3f, 0f), new Vector3(cap, cap * 0.6f, cap), Quaternion.identity);
        }
    }

    static void Stove(KitRecipe r)
    {
        foreach (var p in new[] { new Vector3(0.3f, 0f, 0.3f), new Vector3(0.9f, 0f, 0.3f), new Vector3(0.6f, 0f, 0.75f) })
            KitParts.Post(r, Tuff, p, 0.35f, 0.12f);
        r.Begin(KitPart.Tub, Tuff);
        r.Add(SolidShape.Dome, Tuff, new Vector3(0.6f, 0.5f, 0.45f), new Vector3(0.8f, 0.3f, 0.8f), Quaternion.Euler(180f, 0f, 0f));
        KitParts.Post(r, Tuff, new Vector3(0.6f, 0f, 0.9f), 2.6f, 0.14f);
        r.Begin(KitPart.Tower, Tuff);
        r.Add(SolidShape.Cone, Tuff, new Vector3(0.6f, 1.75f, 0.5f), new Vector3(1f, 0.5f, 0.9f), Quaternion.identity);
    }

    static void Stall(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(0.2f, 0f, 0.3f), new Vector3(0.5f, 0.8f, 0.9f));
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(1.5f, 0f, 0.3f), new Vector3(1.8f, 0.8f, 0.9f));
        KitParts.Plank(r, Shelf, new Vector3(0.1f, 0.8f, 0.2f), new Vector3(1.9f, 0.86f, 1f));
        KitParts.Tower(r, Flesh, Flesh, new Vector3(1f, 0f, 1.4f), 0.14f, 0.14f, 2.6f, TowerHead.Dome, 0.5f, 13f);
    }

    static void GlowPost(KitRecipe r)
    {
        KitParts.Post(r, Flesh, new Vector3(0.25f, 0f, 0.25f), 2.2f, 0.12f);
        KitParts.Screen(r, Shelf, Glow, new Vector3(0.1f, 2.05f, 0.1f), true, 0.3f, 0.35f, 2, 1, 0.3f);
        r.Begin(KitPart.Pitch, Shelf);
        r.Add(SolidShape.Dome, Shelf, new Vector3(0.25f, 2.46f, 0.25f), new Vector3(0.44f, 0.12f, 0.44f), Quaternion.identity);
        KitParts.Beam(r, Shelf, new Vector3(0.25f, 1.1f, 0.25f), new Vector3(0.45f, 1.1f, 0.25f), 0.03f);
        KitParts.Tub(r, Puff, new Vector3(0.42f, 1.12f, 0.25f), 0.12f, 0.08f);
    }

    static void Basin(KitRecipe r)
    {
        KitParts.Post(r, Tuff, new Vector3(0.5f, 0f, 0.5f), 0.5f, 0.22f);
        r.Begin(KitPart.Tub, Tuff);
        r.Add(SolidShape.Dome, Tuff, new Vector3(0.5f, 0.68f, 0.5f), new Vector3(0.9f, 0.36f, 0.9f), Quaternion.Euler(180f, 0f, 0f));
    }

    static void Quern(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(0.1f, 0f, 0.1f), new Vector3(0.7f, 0.5f, 0.7f));
        KitParts.Tub(r, Tuff, new Vector3(0.4f, 0.5f, 0.4f), 0.55f, 0.15f);
        KitParts.Post(r, Shelf, new Vector3(0.6f, 0.65f, 0.4f), 0.3f, 0.04f);
    }

    static void SignPiece(KitRecipe r)
    {
        KitParts.Post(r, Flesh, new Vector3(0.35f, 0f, 0.25f), 1.8f, 0.1f);
        r.Begin(KitPart.Pitch, Flesh);
        r.Add(SolidShape.Dome, Flesh, new Vector3(0.35f, 1.95f, 0.25f), new Vector3(0.66f, 0.3f, 0.46f), Quaternion.identity);
        r.Begin(KitPart.Plank, Shelf);
        r.Add(SolidShape.Round, Shelf, new Vector3(0.35f, 1.2f, 0.25f), new Vector3(0.5f, 0.3f, 0.36f), Quaternion.identity);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.62f, 1.82f, 0.25f), new Vector3(0.62f, 1.6f, 0.25f), 0.015f);
        r.Begin(KitPart.Panel, Puff);
        r.Add(SolidShape.Dome, Puff, new Vector3(0.62f, 1.52f, 0.25f), new Vector3(0.14f, 0.12f, 0.12f), Quaternion.identity);
    }

    static void SporeSieve(KitRecipe r)
    {
        KitBuildings.Legs(r, Shelf, 0.1f, 0.1f, 1.1f, 0.9f, 0.9f, 0.06f);
        KitParts.Screen(r, Shelf, Dye, new Vector3(0.05f, 0.88f, 0.05f), true, 1.1f, 0.06f, 1, 1, 0.9f);
        KitParts.Tub(r, Tuff, new Vector3(0.6f, 0f, 0.5f), 0.7f, 0.3f);
    }

    static void Workshop(KitRecipe r) => KitWorkshop.Make(r, new WorkshopOf { wall = Flesh, corner = Tuff, plinth = null, roof = Flesh, frame = Shelf, bench = Shelf, stock = Puff, trade = Dye, kind = WorkshopRoof.Dome, high = 2.7f, awning = 1.3f, rise = 1.8f, tradeShape = SolidShape.Round, tradeSize = new Vector3(1f, 0.8f, 1f) });
}

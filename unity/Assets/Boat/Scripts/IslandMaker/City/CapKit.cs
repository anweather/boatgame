using UnityEngine;

// The town in the mushroom caps (C31, C36; the fungus wood's great settlement in Sites, "rope bridges between the caps; glowing lanterns"): walls carved from giant cap flesh, light as cork, on footings of soft tuff, domed cap roofs overhanging like the caps themselves, shelf fungus for boards, balconies and shelves, puffball for cushions, glow moss and lantern caps for light, lilac sand for floors and cloth dyed purple, and every fire kept in tuff because the flesh burns; each of the theme's building types its own recipe: the cap house, the root hut tucked under a root, the queen cap hall, the spore market under a cap canopy, the root slip (the yard where the ship is built on a tuff slip among the low roots, her cradle of keel blocks and shores, shelf-fungus boards and cut flesh stacked beside her, sheer legs of two stems, the fire under a dome in a tuff hearth), the spore mill with its hopper tower, the dye house's walled yard of vats, the lantern works with lantern caps growing on its roof, the lantern seller, the dyer, the flour seller, the eel seller, the inn with its room up in the cap, the spore store under a tuff vault, the rot garden where the fallen caps are laid to rot inside a ring of new caps, the fish landing's jetty, the cap tower and the rope bridges; and its furniture, puffball pouffes, shelf benches grown on the wall, cap-flesh beds, mushroom tables of a stem and a cap, tuff niches, lantern caps and glow-moss jars, the tuff stove, stalls under a parasol cap, a glow-moss lamp post, a tuff basin (the rot garden's marker), and its signs: a thing hung from a shelf-fungus bracket over a board whose letters are painted in glow moss, so they shine at night. The shops are in CapShops, the works and stores in CapWorkBuildings, the furniture in CapFurniture.
public static class CapKit
{
    const string Id = "cap";
    internal const string Flesh = "cap.capflesh", Skin = "cap.capskin", YoungSkin = "cap.youngskin", OldSkin = "cap.oldskin", Shelf = "cap.shelf", Puff = "cap.puffball", Glow = "cap.glowmoss", Tuff = "cap.tuff", Lilac = "cap.lilac", Dye = "cap.dye", Lantern = "cap.lantern";
    const float Inset = 0.4f;

    public static readonly KitCity City = CapStreetKit.Filled(new KitCity(Id, "fungus", "capcity", "the town in the caps", "letters painted in glow moss on a shelf-fungus board, shining at night",
        new[]
        {
            new KitType("cap house", BuildingRole.House, false, 6f, 6f, House, "round-cornered walls of carved cap flesh on a tuff footing under a domed cap roof that overhangs like a mushroom's, a shelf-fungus balcony") { floors = 2 },
            new KitType("root hut", BuildingRole.PoorHouse, false, 4f, 5f, RootHut, "a low hut of tuff rubble tucked under a root of a giant cap, its one shelf-fungus slab of a roof leaning on the root"),
            new KitType("queen cap hall", BuildingRole.Great, true, 20f, 20f, Hall, "the great building: a hall with a broad stem of tuff rising through its shelf roof to one vast domed cap over the town, glow moss up its walls") { floors = 3 },
            new KitType("spore market", BuildingRole.Market, true, 16f, 16f, Market, "stalls round a ring under a canopy of caps on stalks"),
            new KitType("spore mill", BuildingRole.Works, false, 8f, 10f, CapWorkBuildings.SporeMill, "a low flesh mill house with a tall tuff hopper tower behind it, gills drying on a rack down its side and the quern turning outside") { trade = "miller", noisy = true },
            new KitType("dye house", BuildingRole.Works, false, 8f, 10f, CapWorkBuildings.DyeHouse, "a yard walled in tuff with the dye vats open to the air, wet purple cloth hung high between stalks, the dye fire in a tuff shed and flue at the back") { trade = "dyer", smoky = true },
            new KitType("lantern works", BuildingRole.Works, false, 6f, 8f, CapWorkBuildings.LanternWorks, "a dark flesh house with lantern caps grown on its flat roof and glow-moss panes, trimmed caps hung on a rack by the door") { trade = "lantern maker" },
            new KitType("root slip", BuildingRole.Shipyard, false, CityThemes.YardWide, CityThemes.YardDeep, CapWorkBuildings.RootSlip, "the yard among the low roots: a tuff slip from the street down to the water, the ship on her keel blocks propped by shelf-fungus shores, boards of shelf fungus and cut flesh stacked under a cap dome at the street end with the fire in a tuff hearth, sheer legs of two stems over her, a root arching over the gate"),
            new KitType("lantern seller", BuildingRole.Shop, true, 6f, 6f, CapShops.LanternSeller, "a low shop under a flat shelf roof with one tall stalk carrying a great glowing lantern cap over it, lantern caps and jars inside") { sign = "a glowing cap", word = "lantern shop" },
            new KitType("dyer", BuildingRole.Shop, true, 6f, 6f, CapShops.Dyer, "the dye shop: dyed cloth drying on frames on its flat roof, a cloth awning over the door, bolts inside") { sign = "a cloth", word = "dye shop" },
            new KitType("flour seller", BuildingRole.Shop, true, 6f, 6f, CapShops.FlourSeller, "a beehive of cap flesh with a tuff oven built out at its side and a tuff flue, the quern and sieve inside") { sign = "a loaf", word = "flour shop" },
            new KitType("eel seller", BuildingRole.Shop, true, 6f, 6f, CapShops.EelSeller, "a low stall-fronted shop under a lean shelf-fungus roof, a tuff tank of live eels and smoked eels hung on a rail outside") { sign = "an eel", word = "fish shop" },
            new KitType("inn", BuildingRole.Shop, true, 8f, 8f, CapShops.Inn, "a round-walled room about a tuff stem with the sleeping room up in a wide cap over it, a stair outside up to the cap") { floors = 2, zone = CityZone.Waterfront, sign = "a cup", word = "inn" },
            new KitType("spore store", BuildingRole.Store, false, 10f, 16f, CapWorkBuildings.SporeStore, "a long store of tuff under a tuff barrel vault, cool and dark so the spores keep, an arched door and a loft hatch with its hoist") { floors = 2 },
            new KitType("rot garden", BuildingRole.Sacred, false, 24f, 24f, RotGarden, "the sacred ground: fallen caps laid on beds of lilac sand to rot back into the wood inside a ring of young caps, an old cap at its heart, a ring of tuff stones round it and the tuff basin at its gate"),
            new KitType("fish landing", BuildingRole.Works, false, 6f, 12f, CapWorkBuildings.FishLanding, "a shelf-fungus jetty on tuff posts out into the water, eel traps and a gutting bench under a lean roof at its street end") { zone = CityZone.Waterfront, trade = "fisher", water = true, wades = true },
            new KitType("cap tower", BuildingRole.Works, false, 5f, 5f, CapTower, "a tall stem of tuff and flesh to a cap high in the canopy, where the bridges start") { laid = false },
            new KitType("rope bridge", BuildingRole.Street, false, 14f, 2f, RopeBridge, "a rope bridge of shelf-fungus boards between two caps"),
            new KitType("workshop", BuildingRole.Works, false, 6f, 6f, Workshop, "a cap-flesh workshop open to the lane under a low domed cap that overhangs its front, a shelf-fungus bench, puffball stock racked inside and a dye vat by the bench") { floors = 2 },
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Seat, "puffball pouffe", 0.6f, 0.6f, CapFurniture.Pouffe, "a dried puffball, springy; sit"),
            KitType.Piece(FurnitureKind.Seat, "shelf bench", 1.6f, 0.6f, CapFurniture.ShelfBench, "a shelf fungus grown out from a tuff block as a seat; sit"),
            KitType.Piece(FurnitureKind.Bed, "cap bed", 2f, 1.2f, CapFurniture.Bed, "a pod: half a young cap hollowed into a bowl and laid on two tuff chocks, lined with puffball down under a dyed cover; lie"),
            KitType.Piece(FurnitureKind.Table, "mushroom table", 1f, 1f, CapFurniture.Table, "a stem with its cap, cut flat"),
            KitType.Piece(FurnitureKind.Store, "tuff niche", 1f, 0.5f, CapFurniture.Niche, "a tuff block hollowed into shelves, stone so the damp and the spores stay out: the store"),
            KitType.Piece(FurnitureKind.Lamp, "lantern cap", 0.6f, 0.6f, CapFurniture.LanternCap, "three glowing lantern caps of different heights grown from one tuff base"),
            KitType.Piece(FurnitureKind.Hearth, "tuff stove", 1.2f, 1f, CapFurniture.Stove, "a tuff bowl brazier on three stubs under a tuff hood and flue that keeps the sparks off the caps"),
            KitType.Piece(FurnitureKind.MarketStall, "parasol stall", 2f, 2.4f, CapFurniture.Stall, "a counter of shelf fungus under a small cap on its stalk"),
            KitType.Piece("", "glow post", 0.5f, 0.5f, CapFurniture.GlowPost, "a moss lamp that must be fed: a stalk carrying a shelf-fungus cage of glow moss, a feeding cup of spore mash on a peg below it",
                "along the rope bridges' heads and round the market, a lamp to a stair", "pour a handful of spore mash into its cup with a hand; an unfed lamp dims over three nights, the sign of a street gone empty"),
            KitType.Piece(FurnitureKind.Water, "tuff basin", 1f, 1f, CapFurniture.Basin, "a tuff basin on its stem under a cap's drip edge, where the drip from the caps is caught"),
            KitType.Piece("", "quern", 0.8f, 0.8f, CapFurniture.Quern, "two tuff stones on a stand for grinding spore flour",
                "in the bakehouse and in every cap house's lower room", "turn the top stone by its peg with one hand, feed it spores with the other"),
            KitType.Piece(FurnitureKind.Sign, "sign", 0.7f, 0.5f, CapFurniture.SignPiece, "a little cap on its stalk with a round glow-lettered board ringing the stalk, a loaf hung under the cap's edge"),
            KitType.Piece("", "spore sieve", 1.2f, 1f, CapFurniture.SporeSieve, "a dyed cloth stretched on a shelf-fungus frame on four legs over a tuff basin: a cap's gills are shaken over it and the spores sift through for flour",
                "in the bakehouse and under the great cap's gills in the market", "hold a cut gill over it in both hands and shake; scoop the flour from the basin with a hand"),
        })
    {
        earthwork = new("cap.tuff", CityLooks.CliffWorn, CityLooks.Mossed, null, CityLooks.CliffBare, "cap.tuff", CityLooks.CliffDeep, "cap.tuff", CityLooks.CliffWorn, CityLooks.CliffBare, CityLooks.CliffDeep, "cap.lilac", CityLooks.Moss),
        braced = true,
        dyes = new Color[] { new(0.5f, 0.45f, 0.5f), new(0.4f, 0.45f, 0.31f), new(0.56f, 0.36f, 0.26f) },
        dress = (r, street, house) => SevenCitiesDress.Caps.Of(r, street, house),
        streetWall = CityLooks.TuffCourse,
        grown = (type, wide, deep, seed) => CapCityKit.Of(type, wide, deep, seed) ?? CapCityShops.Of(type, wide, deep, seed),
        above = new AboveKit { stem = CapCityKit.Stem, bridge = CapCityKit.Bridge, room = CapCityKit.Room, great = CapCityKit.Queen },
        burning = new() { [CapGrowth.Lantern] = new(1f, 0.52f, 0.17f), [CapGrowth.Moss] = new(0.02f, 0.14f, 0.06f) },
        grownPieces = new() { ["lamp post"] = "lantern stalk" },
        underFloor = Tuff,
        waiting = new[] { "cap house", "root hut", "queen cap hall", "spore market", "spore mill", "dye house", "lantern works", "root slip", "lantern seller", "dyer", "flour seller", "eel seller", "spore store", "rot garden", "cap tower" },
    });

    internal static string SkinOf(KitRecipe r) => r.variant.age switch { 0 => YoungSkin, KitVariant.Ages - 1 => OldSkin, _ => Skin };

    internal static KitRecipe Piece(string name) => KitBuildings.Furniture(Id, name);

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
        KitParts.Tower(r, Flesh, SkinOf(r), new Vector3(x0 + w * 0.5f, 0.4f + high, z0 + d * 0.5f), w + 1.4f, d + 1.4f, capHigh, TowerHead.Dome, capHigh);
        if (v.extra == 1) KitParts.Plank(r, Shelf, new Vector3(x0 + w * 0.25f, 0.4f + high - 1.2f, z0 - 0.7f), new Vector3(x0 + w * 0.75f, 0.4f + high - 1.1f, z0));
        KitBuildings.Slab(r, KitPart.Panel, Glow, new Vector3(x0 + door - 0.7f, 0.4f, z0 - 0.04f), new Vector3(x0 + door - 0.6f, 1.4f, z0));
        r.floor = 0f;
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 0.4f, z0 + d));
        r.Block(SolidShape.Dome, SkinOf(r), new Vector3(x0 - 0.7f, high + 0.4f, z0 - 0.7f), new Vector3(x0 + w + 0.7f, high + 0.4f + capHigh, z0 + d + 0.7f));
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
        KitParts.Tower(r, Flesh, SkinOf(r), new Vector3(x0 + w * 0.5f, cap, z0 + d * 0.5f), r.frontage - 0.2f, r.depth - 0.2f, 5f, TowerHead.Dome, 5f);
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
        r.Block(SolidShape.Dome, SkinOf(r), new Vector3(0.1f, cap, 0.1f), new Vector3(r.frontage - 0.1f, cap + 5f, r.depth - 0.1f));
    }

    static void Market(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, cx = w * 0.5f, cz = d * 0.5f;
        TroddenRound(r, Lilac, cx, cz, cx - MarketEdge, cz - MarketEdge);
        r.floor = 0.05f;
        for (int i = 0; i < 6; i++)
        {
            float a = Mathf.PI * 2f * i / 6f + 0.4f;
            var foot = new Vector3(cx + Mathf.Cos(a) * (w * 0.32f), 0.05f, cz + Mathf.Sin(a) * (d * 0.32f));
            KitParts.Tower(r, Flesh, SkinOf(r), foot, 0.6f, 0.6f, 5.5f, TowerHead.Dome, 1.2f, 6f);
        }
        KitParts.Tower(r, Flesh, SkinOf(r), new Vector3(cx, 5.4f, cz), w * 0.5f, d * 0.5f, 1.6f, TowerHead.Dome, 1.6f);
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
        r.Block(SolidShape.Dome, SkinOf(r), new Vector3(1.5f, 4.5f, 1.5f), new Vector3(w - 1.5f, 7f, d - 1.5f));
    }

    const float MarketEdge = 0.6f, Falls = 21f;

    static void TroddenRound(KitRecipe r, string look, float cx, float cz, float wide, float deep)
    {
        r.Begin(KitPart.Floor, look);
        r.Add(SolidShape.Round, look, new Vector3(cx, 0.025f, cz), new Vector3(wide * 2f, 0.05f, deep * 2f), Quaternion.identity);
    }

    internal static void WornBank(KitRecipe r, string look)
    {
        const int around = 40;
        const float long_ = 6.5f;
        float cx = r.frontage * 0.5f, cz = r.depth * 0.5f, wide = cx - MarketEdge, deep = cz - MarketEdge;
        r.Begin(KitPart.Floor, look);
        for (int i = 0; i < around; i++)
        {
            float a = Mathf.PI * 2f * (i + 0.5f) / around;
            Vector3 at = new(cx + Mathf.Cos(a) * wide, 0.05f, cz + Mathf.Sin(a) * deep), out_ = new Vector3(Mathf.Cos(a) * deep, 0f, Mathf.Sin(a) * wide).normalized;
            var turn = Quaternion.LookRotation(out_) * Quaternion.Euler(Falls, 0f, 0f);
            r.Add(SolidShape.Box, look, at - out_ * 0.12f + turn * new Vector3(0f, -0.4f, long_ * 0.5f), new Vector3((Mathf.Max(wide, deep) + long_) * 2f * Mathf.PI / around, 0.8f, long_), turn);
        }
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
            KitParts.Tower(r, Flesh, YoungSkin, new Vector3(cx + Mathf.Cos(a) * ring, 0f, cz + Mathf.Sin(a) * ring), 0.22f, 0.22f, h, TowerHead.Dome, 0.45f, 4.5f);
        }
        for (int i = 0; i < 4; i++)
        {
            float a = Mathf.PI * 0.5f * i + Mathf.PI * 0.25f;
            var bed = new Vector3(cx + Mathf.Cos(a) * ring * 0.55f, 0f, cz + Mathf.Sin(a) * ring * 0.55f);
            KitParts.Floor(r, Lilac, bed - new Vector3(1.4f, 0f, 1.4f), bed + new Vector3(1.4f, 0.12f, 1.4f));
            r.Begin(KitPart.Tub, Flesh);
            r.Add(SolidShape.Dome, OldSkin, bed + new Vector3(0f, 0.12f + 0.3f, 0f), new Vector3(2.2f, 0.6f, 1.6f), Quaternion.Euler(0f, 45f + 90f * i, 0f));
        }
        KitParts.Post(r, Flesh, new Vector3(cx, 0f, cz), 0.9f, 0.9f);
        r.Begin(KitPart.Tub, Flesh);
        r.Add(SolidShape.Dome, OldSkin, new Vector3(cx + 1.2f, 0.75f, cz + 0.6f), new Vector3(4.2f, 1.5f, 3.6f), Quaternion.Euler(0f, 20f, 0f));
        var post = Piece("glow post");
        foreach (float a in new[] { 0.25f, 0.75f, 1.25f, 1.75f })
            r.Place(post, cx + Mathf.Cos(Mathf.PI * a) * reach * 0.82f, cz + Mathf.Sin(Mathf.PI * a) * reach * 0.82f, 0f);
        r.Block(SolidShape.Dome, OldSkin, new Vector3(cx - 1f, 0f, cz - 1.2f), new Vector3(cx + 3.3f, 1.6f, cz + 2.4f));
        r.Block(SolidShape.Round, Flesh, new Vector3(cx - ring, 0f, cz - ring), new Vector3(cx + ring, 1.4f, cz + ring));
    }

    static void CapTower(KitRecipe r)
    {
        float c = r.frontage * 0.5f;
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(c - 1.2f, 0f, c - 1.2f), new Vector3(c + 1.2f, 0.8f, c + 1.2f));
        KitParts.Tower(r, Flesh, SkinOf(r), new Vector3(c, 0.8f, c), 1.6f, 1.6f, 12f, TowerHead.Dome, 1.6f, 2.8f);
        KitParts.Stair(r, Shelf, null, new Vector3(c + 0.8f, 0f, 0.2f), 0.8f, 3.6f, 0f, 2.4f, true);
        r.Door(c + 1.2f, 0.8f, 2f, 0.2f);
        r.Block(SolidShape.Box, Flesh, new Vector3(c - 0.8f, 0f, c - 0.8f), new Vector3(c + 0.8f, 11.2f, c + 0.8f));
        r.Block(SolidShape.Dome, SkinOf(r), new Vector3(0.2f, 11.2f, 0.2f), new Vector3(r.frontage - 0.2f, 12.8f, r.depth - 0.2f));
    }

    static void RopeBridge(KitRecipe r)
    {
        KitParts.Bridge(r, Shelf, CityLooks.Rope, Flesh, 0.2f, r.frontage - 0.2f, 0.3f, r.depth - 0.6f, 6f, 0.8f, 0.05f);
        r.Block(SolidShape.Box, Shelf, new Vector3(0.2f, 5f, 0.3f), new Vector3(r.frontage - 0.2f, 6f, r.depth - 0.3f));
    }

    static void Workshop(KitRecipe r) => KitWorkshop.Make(r, new WorkshopOf { wall = Flesh, corner = Tuff, plinth = null, roof = SkinOf(r), frame = Shelf, bench = Shelf, stock = Puff, trade = Dye, kind = WorkshopRoof.Dome, high = 2.7f, awning = 1.3f, rise = 1.8f, tradeShape = SolidShape.Round, tradeSize = new Vector3(1f, 0.8f, 1f) });
}

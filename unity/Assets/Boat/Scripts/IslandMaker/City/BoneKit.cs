using UnityEngine;

// The bone city on the whalefall (C31; the design's A.4), built without wood: rib arches frame every roof, vertebrae are its footings and stools, baleen its screens and shutters, dried kelp its thatch laid to the ground, beach rye its mats, grey shingle its floors; the rib house, the rib hall under paired ribs, the market in a rib bay, the try-works, the baleen screen-house, the oil store under a jaw, the kelp racks and the vertebra stair; and its furniture, vertebra stools, jawbone benches, rye beds in rib cradles, shoulder-blade tables, baleen chests, oil lamps in vertebra cups, the try-pot hearth, kelp-awned stalls, a jaw over a lane, a bone bollard, and its signs: a carved bone whale hung from a rib bracket over a board whose letters are scratched into bone and rubbed with soot.
public static class BoneKit
{
    const string Id = "bone";
    const string Rib = "bone.rib", Vertebra = "bone.vertebra", Sand = "bone.bonesand", Shingle = "bone.shingle", Baleen = "bone.baleen", Kelp = "bone.kelp", Rye = "bone.rye";
    const float Inset = 0.3f;

    public static readonly KitCity City = new KitCity(Id, "whalefall", "city", "the bone city", "letters scratched into a bone board and rubbed with soot, as the whalers scratch their bone",
        new[]
        {
            new KitType("rib house", BuildingRole.House, false, 5f, 9f, House, "rib arches on vertebra feet, kelp thatch laid over them to the ground, baleen ends"),
            new KitType("rib hall", BuildingRole.Great, true, 20f, 56f, Hall, "the great building: paired ribs 18 m high, open sided, a spine of vertebrae along the top, lit from inside at night"),
            new KitType("rib bay market", BuildingRole.Market, true, 16f, 12f, Market, "the widest bay between two rib lanes: ribs across it, kelp awnings over the stalls"),
            new KitType("try-works", BuildingRole.Shop, true, 10f, 8f, TryWorks, "fire pits under a bone frame, the try-pots smoking black"),
            new KitType("baleen house", BuildingRole.Shop, true, 6f, 10f, BaleenHouse, "walls of standing baleen plates on a vertebra plinth, the light in strips; the bone-carvers' shop"),
            new KitType("oil store", BuildingRole.Works, false, 6f, 8f, OilStore, "a half-sunk vault of vertebra walls roofed with a jaw bone"),
            new KitType("kelp racks", BuildingRole.Works, false, 4f, 12f, Racks, "long bone trestles hung with kelp, everywhere"),
            new KitType("vertebra stair", BuildingRole.Street, false, 3f, 10f, Stair, "steps of single vertebrae up the skull hill"),
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Seat, "vertebra stool", 0.8f, 0.6f, Stool, "a vertebra chair: the round bone sawn flat for the seat, its two wings for arms and its spine left standing behind for a back; sit"),
            KitType.Piece(FurnitureKind.Seat, "jawbone bench", 2.4f, 0.6f, JawBench, "a rib saddle: one long rib bowed low between two vertebrae, sat astride by two, one behind the other; sit"),
            KitType.Piece(FurnitureKind.Bed, "rib cradle bed", 2.1f, 1.1f, Bed, "a cradle of two short ribs and baleen slats, a beach-rye mattress; lie"),
            KitType.Piece(FurnitureKind.Table, "shoulder-blade table", 1.4f, 1f, Table, "a whale's shoulder blade laid on two rib arches crossed under it"),
            KitType.Piece(FurnitureKind.Store, "baleen chest", 0.9f, 0.6f, Chest, "a box of baleen plates on bone runners"),
            KitType.Piece(FurnitureKind.Lamp, "oil lamp", 0.9f, 0.3f, Lamp, "a rib hoop lamp: a small rib arch with whale oil burning in a vertebra's cup hung from its crown"),
            KitType.Piece(FurnitureKind.Hearth, "try-pot hearth", 1.4f, 1.4f, TryPot, "a ring of grey shingle under a vertebra pot, a rib laid across for the ladle: the hearth"),
            KitType.Piece(FurnitureKind.MarketStall, "kelp stall", 2.2f, 1.4f, Stall, "a counter of bone on vertebrae under a kelp awning on two ribs"),
            KitType.Piece("", "jaw gate", 3f, 0.6f, JawGate, "a whale's jaw stood as an arch over a lane's mouth",
                "over the mouth of the lane from the beach to the rib hall and at the market's way in", "walk under it; touch its bone with a hand for the whalers' luck before a hunt"),
            KitType.Piece(FurnitureKind.Tie, "bone bollard", 0.4f, 0.4f, Bollard, "a vertebra on a rib post where a boat is tied"),
            KitType.Piece(FurnitureKind.Sign, "sign", 1.3f, 0.3f, SignPiece, "a scratched bone board hung in a little jaw arch on two cords, a carved bone whale on the arch's crown"),
            KitType.Piece("", "ambergris censer", 1f, 1f, Censer, "a vertebra bowl hung on a cord from a tripod of ribs, burning ambergris against the try-works' stink",
                "before the rib hall's hearth and at the market's mouth downwind of the try-works", "drop a lump of ambergris in the bowl with one hand; swing it on its cord with the other to send the smoke about"),
            KitType.Piece("", "harpoon rack", 1.8f, 0.6f, HarpoonRack, "four harpoons standing in a rack: a rib bar on two vertebrae, their bone points up",
                "by the try-works and on the beach where the boats come in", "take a harpoon in a hand to hunt or to fight with, a thing thrown; put it back in the rack"),
        });

    static void House(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f, d = Mathf.Min(r.depth - Inset * 2f, v.tall == 1 ? 8.4f : 6.8f), rise = v.tall == 1 ? 3.6f : 3f;
        int ribs = v.tall == 1 ? 3 : 2;
        for (int i = 0; i < ribs; i++)
        {
            float z = Inset + 0.6f + (d - 1.2f) * i / (ribs - 1);
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(Inset, 0f, z - 0.3f), new Vector3(Inset + 0.6f, 0.4f, z + 0.3f));
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(Inset + w - 0.6f, 0f, z - 0.3f), new Vector3(Inset + w, 0.4f, z + 0.3f));
            KitParts.Arch(r, Rib, null, Inset + 0.3f, Inset + w - 0.3f, z, 0.3f, 0.4f, 0f, rise - 0.4f, 0.28f);
        }
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(Inset + 0.05f, 0f, Inset), w - 0.1f, d, rise + 0.2f, true, 1f, 4);
        float door = v.DoorAt(0.4f, w - 0.4f, 0.9f);
        KitParts.Screen(r, null, Baleen, new Vector3(Inset + 0.6f, 0f, Inset + 0.05f), true, door - 0.45f - 0.6f, 2f, 6, 1, 0.08f);
        KitParts.Screen(r, null, Baleen, new Vector3(Inset + door + 0.45f, 0f, Inset + 0.05f), true, w - 0.6f - door - 0.45f, 2f, 6, 1, 0.08f);
        KitParts.Screen(r, null, Baleen, new Vector3(Inset + 0.6f, 0f, Inset + d - 0.15f), true, w - 1.2f, 2f, 10, 1, 0.08f);
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(Inset + door - 0.45f, 0f, Inset + 0.08f), new Vector3(Inset + door + 0.45f, 1.9f, Inset + 0.12f));
        r.Door(Inset + door, 0.9f, 1.9f, Inset);
        if (v.extra == 1 && r.depth - Inset - d > 2.5f)
        {
            float z0 = Inset + d + 0.4f;
            KitParts.Arch(r, Rib, null, Inset + 0.4f, Inset + w - 0.4f, z0, 0.15f, 0f, 0f, 1.4f, 0.12f);
            KitParts.Arch(r, Rib, null, Inset + 0.4f, Inset + w - 0.4f, z0 + 1.6f, 0.15f, 0f, 0f, 1.4f, 0.12f);
            KitParts.Panel(r, Kelp, new Vector3(Inset + 0.5f, 1.2f, z0), new Vector3(Inset + w - 0.5f, 1.3f, z0 + 1.6f));
        }
        r.Block(SolidShape.Prism, Kelp, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, rise + 0.2f, Inset + d));
    }

    static void Hall(KitRecipe r)
    {
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f, rise = 17f;
        KitParts.Floor(r, Shingle, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.1f, z0 + d));
        r.floor = 0.1f;
        for (float z = z0 + 1f; z < z0 + d; z += 5f)
        {
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x0, 0f, z - 0.6f), new Vector3(x0 + 1.2f, 1f, z + 0.6f));
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x0 + w - 1.2f, 0f, z - 0.6f), new Vector3(x0 + w, 1f, z + 0.6f));
            KitParts.Arch(r, Rib, null, x0 + 0.6f, x0 + w - 0.6f, z, 0.6f, 1f, 0f, rise, 0.6f);
        }
        for (float z = z0 + 1f; z < z0 + d - 1f; z += 1.25f)
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x0 + w * 0.5f - 0.5f, rise + 1.3f, z - 0.5f), new Vector3(x0 + w * 0.5f + 0.5f, rise + 2.1f, z + 0.5f));
        KitParts.Screen(r, null, Baleen, new Vector3(x0 + 2f, 0.1f, z0 + d - 0.3f), true, w - 4f, 6f, 16, 1, 0.1f);
        r.Door(x0 + w * 0.5f, w - 4f, 8f, z0);
        r.Inside = true;
        var bench = KitBuildings.Furniture(Id, "jawbone bench");
        for (float z = z0 + 8f; z < z0 + d - 8f; z += 3f)
        {
            r.Place(bench, x0 + w * 0.5f - 3.5f, z, 0f);
            r.Place(bench, x0 + w * 0.5f + 3.5f, z, 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "try-pot hearth"), x0 + w * 0.5f, z0 + d - 4f, 0f);
        var lamp = KitBuildings.Furniture(Id, "oil lamp");
        for (float z = z0 + 6f; z < z0 + d - 3f; z += 5f)
        {
            r.Place(lamp, x0 + 2f, z, 0f);
            r.Place(lamp, x0 + w - 2f, z, 0f);
        }
        r.Inside = false;
        r.Block(SolidShape.Prism, Rib, new Vector3(x0, 0f, z0), new Vector3(x0 + w, rise + 1f, z0 + d));
    }

    static void Market(KitRecipe r)
    {
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f;
        KitParts.Floor(r, Shingle, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.08f, z0 + d));
        r.floor = 0.08f;
        r.Door(x0 + w * 0.5f, 4f, 3f, z0);
        foreach (float z in new[] { z0 + 2.2f, z0 + d - 2.2f })
        {
            for (float x = x0 + 1f; x + 3f < x0 + w - 0.2f; x += 4f) KitParts.Arch(r, Rib, null, x, x + 3f, z, 0.2f, 0f, 0f, 3.2f, 0.18f, true);
            KitParts.Panel(r, Kelp, new Vector3(x0 + 0.6f, 2.9f, z - 1.6f), new Vector3(x0 + w - 0.6f, 3f, z + 1.6f));
        }
        r.Inside = true;
        var stall = KitBuildings.Furniture(Id, "kelp stall");
        for (float x = x0 + 2.5f; x < x0 + w - 2f; x += 4f)
        {
            r.Place(stall, x, z0 + 2.2f, 180f);
            r.Place(stall, x, z0 + d - 2.2f, 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "bone bollard"), x0 + w - 0.5f, z0 + d * 0.5f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Kelp, new Vector3(x0, 2.6f, z0), new Vector3(x0 + w, 3.2f, z0 + d));
        r.Block(SolidShape.Box, Shingle, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.08f, z0 + d));
    }

    static void TryWorks(KitRecipe r)
    {
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f;
        KitParts.Floor(r, Shingle, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.08f, z0 + d));
        r.floor = 0.08f;
        for (float z = z0 + 0.4f; z < z0 + d; z += (d - 0.8f) / 2f)
            KitParts.Arch(r, Rib, null, x0 + 0.3f, x0 + w - 0.3f, z, 0.3f, 0f, 0f, 4.2f, 0.3f);
        KitParts.Screen(r, null, Kelp, new Vector3(x0 + 0.3f, 4.2f, z0 + 0.4f), true, w - 0.6f, 0.1f, 4, 1, d - 0.8f);
        KitParts.Tower(r, Vertebra, null, new Vector3(x0 + w * 0.5f, 0.08f, z0 + d - 1f), 1f, 1f, 5.5f, TowerHead.None, 0f);
        r.Door(x0 + w * 0.5f, w - 1.6f, 3.5f, z0);
        KitBuildings.Sign(r, Rib, Rib, Vertebra, new Vector3(x0 + 0.1f, 2.6f, 0.15f), 1f, SolidShape.Round, new Vector3(0.4f, 0.35f, 0.4f));
        r.sign = "a little vertebra pot";
        r.Inside = true;
        var pot = KitBuildings.Furniture(Id, "try-pot hearth");
        r.Place(pot, x0 + w * 0.3f, z0 + d * 0.5f, 0f);
        r.Place(pot, x0 + w * 0.7f, z0 + d * 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "vertebra stool"), x0 + w * 0.5f, z0 + d * 0.5f + 1.3f, 0f);
        r.Place(KitBuildings.Furniture(Id, "baleen chest"), x0 + 1f, z0 + d - 1f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Prism, Rib, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 4.4f, z0 + d), 90f);
    }

    static void BaleenHouse(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 2.4f;
        KitParts.Wall(r, Vertebra, null, null, new Vector3(Inset, 0f, Inset), true, w, 0.4f, 0.4f, 0f, new KitOpening(w * 0.5f - 0.6f, 1.2f, 2.1f));
        KitParts.Wall(r, Vertebra, null, null, new Vector3(Inset, 0f, Inset + d - 0.4f), true, w, 0.4f, 0.4f, 0f);
        KitParts.Wall(r, Vertebra, null, null, new Vector3(Inset, 0f, Inset + 0.4f), false, d - 0.8f, 0.4f, 0.4f, 0f);
        KitParts.Wall(r, Vertebra, null, null, new Vector3(Inset + w - 0.4f, 0f, Inset + 0.4f), false, d - 0.8f, 0.4f, 0.4f, 0f);
        KitParts.Screen(r, null, Baleen, new Vector3(Inset, 0.4f, Inset + 0.1f), true, w * 0.5f - 0.6f, high, 8, 1, 0.12f);
        KitParts.Screen(r, null, Baleen, new Vector3(Inset + w * 0.5f + 0.6f, 0.4f, Inset + 0.1f), true, w * 0.5f - 0.6f, high, 8, 1, 0.12f);
        KitParts.Screen(r, null, Baleen, new Vector3(Inset + 0.1f, 0.4f, Inset + 0.4f), false, d - 0.8f, high, 14, 1, 0.12f);
        KitParts.Screen(r, null, Baleen, new Vector3(Inset + w - 0.3f, 0.4f, Inset + 0.4f), false, d - 0.8f, high, 14, 1, 0.12f);
        KitParts.Screen(r, null, Baleen, new Vector3(Inset, 0.4f, Inset + d - 0.25f), true, w, high, 16, 1, 0.12f);
        for (float z = Inset + 0.3f; z < Inset + d; z += (d - 0.6f) / 3f)
            KitParts.Arch(r, Rib, null, Inset + 0.2f, Inset + w - 0.2f, z, 0.2f, high + 0.4f, 0f, 1.6f, 0.2f);
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(Inset, high + 0.4f, Inset), w, d, 1.8f, true, 1f, 3);
        r.Door(Inset + w * 0.5f, 1.2f, 2.1f, Inset);
        KitBuildings.Sign(r, Rib, Rib, Rib, new Vector3(Inset + 0.1f, 2.6f, 0.15f), 1f, SolidShape.Prism, new Vector3(0.7f, 0.25f, 0.06f));
        r.sign = "a carved bone whale";
        KitBuildings.Inner(r, Sand, null, Inset, Inset, w, d, 0.4f, 0f);
        r.Place(KitBuildings.Furniture(Id, "shoulder-blade table"), Inset + w * 0.5f, Inset + d * 0.55f, 0f);
        r.Place(KitBuildings.Furniture(Id, "vertebra stool"), Inset + w * 0.5f, Inset + d * 0.55f + 1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "baleen chest"), Inset + 1f, Inset + d - 1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "oil lamp"), Inset + w - 0.8f, Inset + d - 0.8f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Baleen, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high + 0.4f, Inset + d));
        r.Block(SolidShape.Prism, Kelp, new Vector3(Inset, high + 0.4f, Inset), new Vector3(Inset + w, high + 2.2f, Inset + d));
    }

    static void OilStore(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f;
        KitBuildings.Shell(r, Vertebra, null, null, Inset, Inset, w, d, 1.2f, 0.5f, 0f, new[] { new KitOpening(w * 0.5f - 0.5f, 1f, 1.2f) });
        KitParts.Arch(r, Rib, null, Inset + 0.25f, Inset + w - 0.25f, Inset + d * 0.5f, d - 0.6f, 1.2f, 0f, 1.4f, 0.4f);
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(Inset, 1.2f, Inset), w, d, 1.7f, true, 1f, 3);
        r.Door(Inset + w * 0.5f, 1f, 1.2f, Inset);
        r.Block(SolidShape.Box, Vertebra, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, 1.2f, Inset + d));
        r.Block(SolidShape.Prism, Kelp, new Vector3(Inset, 1.2f, Inset), new Vector3(Inset + w, 2.9f, Inset + d));
    }

    static void Racks(KitRecipe r)
    {
        float w = r.frontage, d = r.depth;
        for (float z = 0.4f; z < d - 0.2f; z += 2.8f)
            KitParts.Arch(r, Rib, null, 0.5f, w - 0.5f, z, 0.15f, 0f, 0f, 2.2f, 0.15f);
        KitParts.Beam(r, Rib, new Vector3(w * 0.5f, 2.15f, 0.3f), new Vector3(w * 0.5f, 2.15f, d - 0.3f), 0.1f);
        for (float x = 0.9f; x < w - 0.8f; x += 0.7f) KitParts.Panel(r, Kelp, new Vector3(x, 0.8f, 0.5f), new Vector3(x + 0.04f, 2f, d - 0.5f));
        r.Door(w * 0.5f, 1f, 1.2f, 0.4f);
        r.Block(SolidShape.Prism, Kelp, new Vector3(0.4f, 0f, 0.3f), new Vector3(w - 0.4f, 2.3f, d - 0.3f));
    }

    static void Stair(KitRecipe r)
    {
        int steps = Mathf.FloorToInt(r.depth / 0.55f);
        for (int k = 0; k < steps; k++)
            KitBuildings.Slab(r, KitPart.Stair, Vertebra, new Vector3(0.3f + (k % 2) * 0.2f, 0f, k * 0.55f), new Vector3(r.frontage - 0.5f + (k % 2) * 0.2f, (k + 1) * 0.3f, k * 0.55f + 0.55f));
        r.Block(SolidShape.Prism, Vertebra, new Vector3(0.3f, 0f, 0f), new Vector3(r.frontage - 0.3f, steps * 0.3f, r.depth), 90f);
    }

    static void Stool(KitRecipe r)
    {
        r.Begin(KitPart.Footing, Vertebra);
        r.Add(SolidShape.Round, Vertebra, new Vector3(0.4f, 0.21f, 0.25f), new Vector3(0.45f, 0.42f, 0.45f), Quaternion.identity);
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(0.02f, 0.3f, 0.18f), new Vector3(0.18f, 0.58f, 0.32f));
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(0.62f, 0.3f, 0.18f), new Vector3(0.78f, 0.58f, 0.32f));
        r.Begin(KitPart.Post, Vertebra);
        r.Add(SolidShape.Pyramid, Vertebra, new Vector3(0.4f, 0.85f, 0.44f), new Vector3(0.16f, 0.9f, 0.1f), Quaternion.Euler(-8f, 0f, 0f));
        r.Rest(new Vector3(0.4f, 0.42f, 0.22f), 180f, false);
    }

    static void JawBench(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(0.05f, 0f, 0.1f), new Vector3(0.4f, 0.3f, 0.5f));
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(2f, 0f, 0.1f), new Vector3(2.35f, 0.3f, 0.5f));
        KitParts.Arch(r, Rib, null, 0.2f, 2.2f, 0.3f, 0.16f, 0.3f, 0f, 0.22f, 0.16f);
        r.Rest(new Vector3(0.85f, 0.6f, 0.3f), 90f, RestPose.Astride);
        r.Rest(new Vector3(1.55f, 0.6f, 0.3f), 90f, RestPose.Astride);
    }

    static void Bed(KitRecipe r)
    {
        KitParts.Arch(r, Rib, null, 0.1f, 1.0f, 0.15f, 0.12f, 0.4f, 0f, -0.35f, 0.1f, false);
        KitParts.Arch(r, Rib, null, 0.1f, 1.0f, 1.95f, 0.12f, 0.4f, 0f, -0.35f, 0.1f, false);
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(0.1f, 0f, 0.1f), new Vector3(0.4f, 0.12f, 1f));
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(1.7f, 0f, 0.1f), new Vector3(2f, 0.12f, 1f));
        KitParts.Screen(r, null, Baleen, new Vector3(0.1f, 0.12f, 0.1f), true, 1.9f, 0.04f, 8, 1, 0.9f);
        KitBuildings.Slab(r, KitPart.Floor, Rye, new Vector3(0.15f, 0.2f, 0.15f), new Vector3(1.95f, 0.4f, 0.95f));
        r.Rest(new Vector3(1.05f, 0.4f, 0.55f), 90f, true);
    }

    static void Table(KitRecipe r)
    {
        KitParts.Arch(r, Rib, null, 0.15f, 1.25f, 0.5f, 0.1f, 0f, 0f, 0.62f, 0.09f);
        KitParts.Arch(r, Rib, null, 0.1f, 0.9f, 0.7f, 0.1f, 0f, 0f, 0.62f, 0.09f, false);
        r.Begin(KitPart.Plank, Rib);
        r.Add(SolidShape.Pyramid, Rib, new Vector3(0.7f, 0.72f, 0.5f), new Vector3(1.4f, 0.12f, 1f), Quaternion.identity);
    }

    static void Chest(KitRecipe r)
    {
        KitParts.Beam(r, Rib, new Vector3(0f, 0.05f, 0.1f), new Vector3(0.9f, 0.05f, 0.1f), 0.08f);
        KitParts.Beam(r, Rib, new Vector3(0f, 0.05f, 0.5f), new Vector3(0.9f, 0.05f, 0.5f), 0.08f);
        KitParts.Screen(r, null, Baleen, new Vector3(0.05f, 0.1f, 0.05f), true, 0.8f, 0.5f, 5, 1, 0.5f);
    }

    static void Lamp(KitRecipe r)
    {
        KitParts.Arch(r, Rib, Vertebra, 0.1f, 0.8f, 0.15f, 0.08f, 0f, 0.15f, 1.3f, 0.07f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.45f, 1.42f, 0.15f), new Vector3(0.45f, 1f, 0.15f), 0.015f);
        r.Begin(KitPart.Tub, Vertebra);
        r.Add(SolidShape.Dome, Vertebra, new Vector3(0.45f, 0.95f, 0.15f), new Vector3(0.22f, 0.1f, 0.22f), Quaternion.Euler(180f, 0f, 0f));
    }

    static void TryPot(KitRecipe r)
    {
        KitParts.Footing(r, Shingle, new Vector3(0.7f, 0f, 0.7f), 0.55f, 0.25f, 4, 9);
        KitParts.Tub(r, Vertebra, new Vector3(0.7f, 0.3f, 0.7f), 0.9f, 0.55f);
        KitParts.Beam(r, Rib, new Vector3(0.05f, 0.9f, 0.7f), new Vector3(1.35f, 0.9f, 0.7f), 0.06f);
    }

    static void Stall(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(0.2f, 0f, 0.2f), new Vector3(0.6f, 0.8f, 0.7f));
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(1.6f, 0f, 0.2f), new Vector3(2f, 0.8f, 0.7f));
        KitBuildings.Slab(r, KitPart.Plank, Rib, new Vector3(0.1f, 0.8f, 0.15f), new Vector3(2.1f, 0.88f, 0.8f));
        KitParts.Arch(r, Rib, null, 0.1f, 2.1f, 1.2f, 0.1f, 0f, 0f, 2.1f, 0.1f);
        KitParts.Panel(r, Kelp, new Vector3(0f, 2.05f, 0.1f), new Vector3(2.2f, 2.12f, 1.35f));
    }

    static void JawGate(KitRecipe r) => KitParts.Arch(r, Rib, null, 0.3f, 2.7f, 0.3f, 0.3f, 0f, 0f, 3.2f, 0.25f);

    static void Bollard(KitRecipe r)
    {
        KitParts.Post(r, Rib, new Vector3(0.2f, 0f, 0.2f), 0.8f, 0.16f);
        r.Begin(KitPart.Footing, Vertebra);
        r.Add(SolidShape.Round, Vertebra, new Vector3(0.2f, 0.92f, 0.2f), new Vector3(0.36f, 0.25f, 0.36f), Quaternion.identity);
    }

    static void SignPiece(KitRecipe r)
    {
        KitParts.Arch(r, Rib, Vertebra, 0.1f, 1.2f, 0.15f, 0.1f, 0f, 0.2f, 1.6f, 0.09f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.45f, 1.7f, 0.15f), new Vector3(0.45f, 1.3f, 0.15f), 0.015f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.85f, 1.7f, 0.15f), new Vector3(0.85f, 1.3f, 0.15f), 0.015f);
        KitParts.Plank(r, Rib, new Vector3(0.3f, 1f, 0.12f), new Vector3(1f, 1.3f, 0.18f));
        r.Begin(KitPart.Panel, Rib);
        r.Add(SolidShape.Prism, Rib, new Vector3(0.65f, 1.96f, 0.15f), new Vector3(0.6f, 0.2f, 0.06f), Quaternion.identity);
    }

    static void Censer(KitRecipe r)
    {
        foreach (var f in new[] { new Vector3(0.1f, 0f, 0.15f), new Vector3(0.9f, 0f, 0.15f), new Vector3(0.5f, 0f, 0.9f) })
            KitParts.Beam(r, Rib, f, new Vector3(0.5f, 1.9f, 0.4f), 0.07f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.5f, 1.85f, 0.4f), new Vector3(0.5f, 1.05f, 0.4f), 0.015f);
        r.Begin(KitPart.Tub, Vertebra);
        r.Add(SolidShape.Dome, Vertebra, new Vector3(0.5f, 0.95f, 0.4f), new Vector3(0.32f, 0.2f, 0.32f), Quaternion.Euler(180f, 0f, 0f));
        KitParts.Screen(r, null, Baleen, new Vector3(0.36f, 1.05f, 0.4f), true, 0.28f, 0.12f, 3, 1, 0.02f);
    }

    static void HarpoonRack(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(0f, 0f, 0.1f), new Vector3(0.35f, 0.45f, 0.5f));
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(1.45f, 0f, 0.1f), new Vector3(1.8f, 0.45f, 0.5f));
        KitParts.Beam(r, Rib, new Vector3(0.15f, 1.1f, 0.3f), new Vector3(1.65f, 1.1f, 0.3f), 0.08f);
        KitParts.Post(r, Rib, new Vector3(0.17f, 0.45f, 0.3f), 0.7f, 0.08f);
        KitParts.Post(r, Rib, new Vector3(1.63f, 0.45f, 0.3f), 0.7f, 0.08f);
        foreach (float x in new[] { 0.5f, 0.77f, 1.03f, 1.3f })
        {
            KitParts.Beam(r, Rib, new Vector3(x, 0f, 0.5f), new Vector3(x, 2.3f, 0.3f), 0.035f);
            r.Begin(KitPart.Post, Rib);
            r.Add(SolidShape.Pyramid, Rib, new Vector3(x, 2.4f, 0.29f), new Vector3(0.07f, 0.22f, 0.03f), Quaternion.identity);
        }
    }
}

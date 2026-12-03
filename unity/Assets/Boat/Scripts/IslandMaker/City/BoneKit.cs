using UnityEngine;

// The bone city on the whalefall (C31, C36; the design's A.4), built without wood: rib arches frame every roof, vertebrae are its footings and stools, baleen its screens and shutters, dried kelp its thatch laid to the ground, beach rye its mats, grey shingle its floors; each building type its own shape: the rib house, the kelp hut of ribs leaning together, the rib hall under paired ribs, the market in a rib bay, the spine slip where the ship is built under tall rib frames on a way of vertebrae, the try-works, the baleen screen-house, the oil store under a jaw, the kelp drying racks, the bone carver's awninged yard, the oil seller's vault with its pots, the baleen maker's tall vertebra house with its ridge along the street, the fishmonger's open awning, the inn of four arches round its hearth, the two-floored bone store with its hoist, the bone garden of rib graves round a skull behind its jaw gate, the fish landing on vertebra piers and the vertebra stair; and its furniture, vertebra stools, jawbone benches, rye beds in rib cradles, shoulder-blade tables, baleen chests, oil lamps in vertebra cups, the try-pot hearth, kelp-awned stalls, a jaw over a lane, a bone bollard, and its signs: a carved bone whale hung from a rib bracket over a board whose letters are scratched into bone and rubbed with soot.
public static class BoneKit
{
    const string Id = "bone";
    const string Rib = "bone.rib", Vertebra = "bone.vertebra", Sand = "bone.bonesand", Shingle = "bone.shingle", Baleen = "bone.baleen", Kelp = "bone.kelp", Rye = "bone.rye", SplitFish = "bone.fish", Soot = "bone.soot";
    const float Inset = 0.3f;

    public static readonly KitCity City = BoneFace.Filled(new KitCity(Id, "whalefall", "city", "the bone city", "letters scratched into a bone board and rubbed with soot, as the whalers scratch their bone",
        new[]
        {
            new KitType("rib house", BuildingRole.House, false, 5f, 9f, House, "rib arches on vertebra feet, kelp thatch laid over them to the ground, baleen ends"),
            new KitType("kelp hut", BuildingRole.PoorHouse, false, 4f, 6f, KelpHut, "a round hut of short ribs leaning together on a ring of vertebrae, kelp heaped over them to a point, a low rib porch at its door"),
            new KitType("rib hall", BuildingRole.Great, true, 20f, 60f, Hall, "the great building: paired ribs 18 m high, open sided, a spine of vertebrae along the top, lit from inside at night"),
            new KitType("rib bay market", BuildingRole.Market, true, 16f, 12f, Market, "the widest bay between two rib lanes: ribs across it, kelp awnings over the stalls"),
            new KitType("spine slip", BuildingRole.Shipyard, false, CityThemes.YardWide, CityThemes.YardDeep, Slip, "the yard where the ship is built: a way of vertebrae from the street down to the water, keel blocks and rib shores under her, tall rib frames over her, rib sheer legs at its head, ribs, bought planks, baleen and vertebrae stacked beside her"),
            new KitType("try-works", BuildingRole.Works, true, 10f, 12f, TryWorks, "fire pits under a bone frame, the try-pots smoking black, a vertebra chimney and a harpoon rack") { zone = CityZone.Waterfront, trade = "whaler", smoky = true, noisy = true, water = true },
            new KitType("baleen screen-house", BuildingRole.Works, true, 8f, 12f, ScreenHouse, "walls of standing baleen plates on a vertebra plinth, the light in strips; where the baleen is split and stood into screens") { trade = "baleen maker" },
            new KitType("oil store", BuildingRole.Works, false, 8f, 10f, OilStore, "a half-sunk vault of vertebra walls roofed with a jaw bone") { trade = "whaler" },
            new KitType("kelp drying racks", BuildingRole.Works, false, 4f, 20f, Racks, "long bone trestles hung with kelp, everywhere") { zone = CityZone.Waterfront, water = true },
            new KitType("bone carver", BuildingRole.Shop, true, 5f, 9f, BoneCarver, "a yard under a kelp awning on four rib posts before a low humped workroom, the carver's bench in the open") { sign = "a carved rib", word = "bone shop" },
            new KitType("oil seller", BuildingRole.Shop, true, 5f, 9f, OilSeller, "a cool narrow vault of coursed vertebrae under a flat roof of shoulder blades, its oil pots in a lean-to at its side") { sign = "a lamp", word = "oil shop" },
            new KitType("baleen maker", BuildingRole.Shop, true, 5f, 9f, BaleenMaker, "a tall house of coursed vertebrae, slit windows down its sides, rib arches across it under a steep kelp roof whose ridge runs along the street, baleen gables at its ends; combs and screens made inside") { sign = "a comb", word = "baleen shop" },
            new KitType("fishmonger", BuildingRole.Shop, true, 5f, 9f, Fishmonger, "no walls: a flat kelp awning on six rib posts over a shingle floor, a bone counter at the front, a drying frame and brine pots behind, a baleen screen at the back") { sign = "a fish", word = "fish shop" },
            new KitType("inn", BuildingRole.Shop, true, 10f, 14f, Inn, "a long low house of four arches over baleen walls on a vertebra plinth, a try-pot hearth in the middle under a smoke stack, jawbone benches and rye beds, a rib porch at its door") { zone = CityZone.Waterfront, sign = "a tankard", word = "inn" },
            new KitType("bone store", BuildingRole.Store, false, 10f, 16f, BoneStore, "two floors of coursed vertebra walls under a kelp roof with baleen gables, a loading door above the door and a rib hoist out over the street") { floors = 2 },
            new KitType("bone garden", BuildingRole.Sacred, false, 24f, 24f, BoneGarden, "the keepers' ground behind its jaw gate: a ring of vertebrae, rows of rib graves over shingle cairns either side of a raked path, a whale's skull at its heart"),
            new KitType("fish landing", BuildingRole.Works, false, 6f, 12f, FishLanding, "a deck of rib slats on vertebra piers walked out over the beach, a gutting table, bollards and a drying frame at its end") { zone = CityZone.Waterfront, trade = "fisher", water = true, wades = true },
            new KitType("vertebra stair", BuildingRole.Street, false, 3f, 10f, Stair, "steps of single vertebrae up the skull hill"),
            new KitType("workshop", BuildingRole.Works, false, 5f, 9f, Workshop, "a workshop walled with rib slabs on vertebra feet, open to the street under a kelp lean-to falling to the back, a baleen bench at its front, baleen stock racked inside and a vertebra block to work on"),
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
                "over the mouth of the lane from the beach to the rib hall, at the market's way in and as the bone garden's gate","walk under it; touch its bone with a hand for the whalers' luck before a hunt"),
            KitType.Piece(FurnitureKind.Tie, "bone bollard", 0.4f, 0.4f, Bollard, "a vertebra on a rib post where a boat is tied"),
            KitType.Piece(FurnitureKind.Sign, "sign", 1.3f, 0.3f, SignPiece, "a scratched bone board hung in a little jaw arch on two cords, a carved bone whale on the arch's crown"),
            KitType.Piece("", "ambergris censer", 1f, 1f, Censer, "a vertebra bowl hung on a cord from a tripod of ribs, burning ambergris against the try-works' stink",
                "before the rib hall's hearth and at the market's mouth downwind of the try-works", "drop a lump of ambergris in the bowl with one hand; swing it on its cord with the other to send the smoke about"),
            KitType.Piece("", "harpoon rack", 1.8f, 0.6f, HarpoonRack, "four harpoons standing in a rack: a rib bar on two vertebrae, their bone points up",
                "by the try-works and on the beach where the boats come in", "take a harpoon in a hand to hunt or to fight with, a thing thrown; put it back in the rack"),
        }));

    static void House(KitRecipe r)
    {
        var v = r.variant;
        int blueprint = v.tall * 2 + v.extra;
        if (!HouseFits(blueprint, r.frontage, r.depth)) blueprint = LowEndOn;
        float full = r.frontage - Inset * 2f, grown = Seeded.Unit(r.seed, HouseGrowth), other = Seeded.Unit(r.seed, HouseGrowth + 10);
        switch (blueprint)
        {
            case Loft:
            {
                float w = full * Mathf.Lerp(0.92f, 1f, grown), side = Inset + (full - w) * 0.5f, d = Mathf.Min(r.depth - Inset * 2f, 8.4f);
                float rise = Mathf.Lerp(LoftLowest, LoftHighest, other), mid = side + w * 0.5f;
                float door = v.door == 2 ? side + w - 1.25f : side + 1.25f;
                ArchHouse(r, side, w, d, rise, 3, door, 2 + v.age % 3, v.age >= 2, false);
                LoftDoor(r, mid, Inset + EndArchIn + 0.2f, rise);
                LoftFloor(r, side, w, d, rise);
                break;
            }
            case SideOn:
                SideOnHouse(r, grown, other);
                break;
            case Double:
            {
                float half = (full + 0.6f) * 0.5f, d = Mathf.Min(r.depth - Inset * 2f, Mathf.Lerp(6.6f, 7.8f, grown));
                float riseA = Mathf.Lerp(3f, 3.4f, other), riseB = Mathf.Lerp(3.4f, 3f, grown);
                float doorA = Inset + half * (v.door == 2 ? 0.62f : 0.38f), doorB = Inset + half - 0.6f + half * (v.door == 0 ? 0.38f : 0.62f);
                ArchHouse(r, Inset, half, d, riseA, 2, doorA, 2 + v.age % 2, v.age == 3, false);
                ArchHouse(r, Inset + half - 0.6f, half, d, riseB, 2, doorB, 2 + (v.age + 1) % 2, false, false);
                break;
            }
            default:
            {
                bool backRoom = Seeded.Unit(r.seed, BackRoomFrom) < BackRoomShare && r.depth - Inset * 2f >= BackRoomMain + BackRoomDeep;
                float w = full * Mathf.Lerp(LowNarrowest, LowWidest, grown), side = Inset + (full - w) * 0.5f;
                float d = Mathf.Min(Mathf.Min(r.depth - Inset * 2f - (backRoom ? BackRoomDeep : 0f), 6.8f), Mathf.Lerp(LowShortest, 6.8f, other));
                ArchHouse(r, side, w, d, 3f, 2, side + v.DoorAt(0.4f, w - 0.4f, 0.9f), 2 + v.age % 3, v.age >= 2, backRoom);
                break;
            }
        }
    }

    public const int LowEndOn = 0, Loft = 1, SideOn = 2, Double = 3;

    public static bool HouseFits(int blueprint, float frontage, float depth) => blueprint switch
    {
        Loft => depth - Inset * 2f >= 8.4f,
        SideOn => frontage - Inset * 2f >= SideOnShortest && depth - Inset * 2f >= 4f,
        Double => frontage - Inset * 2f >= DoubleNarrowest && depth - Inset * 2f >= 6.6f,
        _ => true,
    };

    static void ArchHouse(KitRecipe r, float side, float w, float d, float rise, int ribs, float door, int courses, bool renewed, bool backRoom)
    {
        float front = Inset + EndArchIn, back = Inset + d - EndArchIn, spring = 0.4f, crown = rise - 0.4f, member = 0.28f;
        float x0 = side + 0.3f, x1 = side + w - 0.3f;
        for (int i = 0; i < ribs; i++)
        {
            float z = front + (back - front) * i / (ribs - 1);
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(side, 0f, z - 0.3f), new Vector3(side + 0.6f, spring, z + 0.3f));
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(side + w - 0.6f, 0f, z - 0.3f), new Vector3(side + w, spring, z + 0.3f));
            bool end = i == 0 || i == ribs - 1;
            KitParts.Arch(r, Rib, null, x0 + (end ? 0f : UnderKelp), x1 - (end ? 0f : UnderKelp), z, 0.3f, spring, 0f, crown - (end ? 0f : UnderKelp), member);
        }
        float roofFrom = front + 0.05f, roofDeep = back - front - 0.1f;
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(side + 0.05f, 0f, roofFrom), w - 0.1f, roofDeep, rise + 0.2f, true, 1f, 6);
        KelpCourses(r, side + 0.05f, w - 0.1f, roofFrom, roofDeep, rise + 0.2f, courses, renewed);
        SidesLit(r, new Vector3(side + 0.05f, 0f, roofFrom), w - 0.1f, roofDeep, rise + 0.2f, 6, true);
        float inner = (x1 - x0) * 0.5f - member * 0.5f;
        EndPlates(r, side + w * 0.5f, inner, front + 0.2f, spring, crown, door, -1f, (w - 0.1f) * 0.5f, rise + 0.2f);
        EndPlates(r, side + w * 0.5f, inner, back - 0.2f, spring, crown, float.NaN, 1f, (w - 0.1f) * 0.5f, rise + 0.2f);
        float roomFront = front + 0.2f + MatBehind + 0.02f + BoneDoors.Folded + KitRecipe.Body, roomBack = back - 0.2f - MatBehind - 0.04f - KitRecipe.Body;
        float roomHalf = UnderTheArches(w, rise, x1 - x0, spring, crown, member, ribs > 2);
        float mid = side + w * 0.5f;
        InnerFloor(r, x0 + 0.1f, front + 0.25f, x1 - 0.1f, back - 0.25f);
        if (!float.IsNaN(door))
        {
            Entry(r, door, front + 0.2f, 0.9f, 1.9f, roomFront);
            r.Door(door, 0.9f, 1.9f, Inset);
            RoomsUnder(r, mid, roomFront, roomBack, roomHalf, ribs > 2 ? UnderTheArches(w, rise, x1 - x0, spring, crown, member, false) : roomHalf, (front + back) * 0.5f, member);
        }
        if (backRoom)
        {
            float z0 = Inset + d + 0.1f, z1 = Inset + d + BackRoomDeep - 0.15f, bw = w * BackRoomWide, bx = side + (w - bw) * 0.5f;
            KitParts.Arch(r, Rib, null, bx, bx + bw, z0 + 0.1f, 0.15f, 0f, 0f, BackRoomHigh, 0.12f);
            KitParts.Arch(r, Rib, null, bx, bx + bw, z1, 0.15f, 0f, 0f, BackRoomHigh, 0.12f);
            KitParts.ShingleRoof(r, Kelp, null, new Vector3(bx - 0.05f, 0f, z0), bw + 0.1f, z1 - z0, BackRoomHigh + 0.1f, true, 1f, 4);
            EndPlates(r, bx + bw * 0.5f, bw * 0.5f - 0.1f, z1 - 0.12f, 0f, BackRoomHigh - 0.05f, float.NaN, 1f);
        }
        r.Block(SolidShape.Prism, Kelp, new Vector3(side, 0f, Inset), new Vector3(side + w, rise + 0.2f, Inset + d + (backRoom ? BackRoomDeep : 0f)));
    }

    static void LoftDoor(KitRecipe r, float mid, float z, float rise)
    {
        float sill = rise * LoftSill, top = sill + 1f;
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(mid - 0.4f, sill, z - 0.1f), new Vector3(mid + 0.4f, top, z - 0.06f));
        r.Window(new Vector3(mid - 0.4f, sill, z - 0.1f - KitParts.WindowProud), new Vector3(mid + 0.4f, top, z - 0.1f));
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(mid - 0.6f, sill - 0.15f, z - 0.25f), new Vector3(mid + 0.6f, sill, z - 0.06f));
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(mid - 0.6f, top, z - 0.2f), new Vector3(mid + 0.6f, top + 0.12f, z - 0.06f));
        for (int s = -1; s <= 1; s += 2)
            KitBuildings.Slab(r, KitPart.Post, Rib, new Vector3(mid + s * 0.46f - 0.05f, sill, z - 0.2f), new Vector3(mid + s * 0.46f + 0.05f, top, z - 0.06f));
        float foot = Mathf.Max(z - 1.1f, LadderFootIn);
        for (int s = -1; s <= 1; s += 2)
            KitParts.Beam(r, Rib, new Vector3(mid + s * 0.28f, 0f, foot), new Vector3(mid + s * 0.28f, sill, z - 0.2f), 0.08f);
        for (float y = 0.35f; y < sill - 0.1f; y += 0.35f)
        {
            float at = Mathf.Lerp(foot, z - 0.2f, y / sill);
            KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(mid - 0.28f, y, at - 0.03f), new Vector3(mid + 0.28f, y + 0.05f, at + 0.03f));
        }
    }

    static void LoftFloor(KitRecipe r, float side, float w, float d, float rise)
    {
        float sill = rise * LoftSill - 0.02f, roofHalf = (w - 0.1f) * 0.5f, roof = rise + 0.2f;
        float reach = roofHalf * (1f - 2f / Mathf.PI * Mathf.Asin(Mathf.Min(1f, (sill + 0.1f) / roof))) - 0.05f, mid = side + w * 0.5f;
        float z0 = Inset + EndArchIn + 0.3f, z1 = Inset + d - EndArchIn - 0.3f;
        r.Within = true;
        r.Begin(KitPart.Floor, Rib);
        r.Bones = BoneForm.Plain;
        for (float x = mid - reach + LoftSlat * 0.5f; x < mid + reach - LoftSlat * 0.5f; x += LoftSlat + LoftSlatGap)
            r.Box(Rib, new Vector3(x - LoftSlat * 0.5f, sill - 0.06f, z0), new Vector3(x + LoftSlat * 0.5f, sill, z1));
        r.Box(Rib, new Vector3(mid - reach, sill - 0.16f, z0 + 0.4f), new Vector3(mid + reach, sill - 0.06f, z0 + 0.52f));
        r.Box(Rib, new Vector3(mid - reach, sill - 0.16f, z1 - 0.52f), new Vector3(mid + reach, sill - 0.06f, z1 - 0.4f));
        r.Bones = BoneForm.Fitted;
        r.Within = false;
    }

    const float LoftSlat = 0.14f, LoftSlatGap = 0.05f;

    static void SideOnHouse(KitRecipe r, float grown, float other)
    {
        var v = r.variant;
        float full = r.frontage - Inset * 2f, len = Mathf.Max(SideOnShortest, full * Mathf.Lerp(0.78f, 1f, grown)), x0 = Inset + (full - len) * (v.door == 0 ? 0f : v.door == 2 ? 1f : 0.5f);
        float deep = Mathf.Min(r.depth - Inset * 2f, Mathf.Lerp(4.2f, 4.6f, other)), rise = Mathf.Lerp(2.9f, 3.2f, other), z0 = Inset;
        float spring = 0.4f, crown = rise - 0.4f, member = 0.28f;
        int ribs = len > 7.5f ? 4 : 3;
        for (int i = 0; i < ribs; i++)
        {
            float x = x0 + EndArchIn + (len - EndArchIn * 2f) * i / (ribs - 1);
            bool end = i == 0 || i == ribs - 1;
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x - 0.3f, 0f, z0), new Vector3(x + 0.3f, spring, z0 + 0.6f));
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x - 0.3f, 0f, z0 + deep - 0.6f), new Vector3(x + 0.3f, spring, z0 + deep));
            KitParts.Arch(r, Rib, null, z0 + 0.3f + (end ? 0f : UnderKelp), z0 + deep - 0.3f - (end ? 0f : UnderKelp), x, 0.3f, spring, 0f, crown - (end ? 0f : UnderKelp), member, false);
        }
        float zMid = z0 + deep * 0.5f, inner = (deep - 0.6f) * 0.5f - member * 0.5f;
        float doorAt = x0 + len * Mathf.Lerp(0.28f, 0.72f, Seeded.Unit(r.seed, SideDoorFrom));
        float second = Seeded.Unit(r.seed, SideSecondFrom);
        float otherAt = doorAt < x0 + len * 0.5f ? Mathf.Max(x0 + len * 0.8f, doorAt + SecondDoorApart) : Mathf.Min(x0 + len * 0.2f, doorAt - SecondDoorApart);
        doorAt = ClearOfArches(doorAt, x0, len, ribs);
        otherAt = ClearOfArches(otherAt, x0, len, ribs);
        bool two = second < 0.4f && Mathf.Abs(otherAt - doorAt) >= SecondDoorApart;
        GappedRoof(r, new Vector3(x0 + EndArchIn, 0f, z0 + 0.05f), len - EndArchIn * 2f, deep - 0.1f, rise + 0.2f, 6, GapBelow, two ? new[] { doorAt, otherAt } : new[] { doorAt });
        SidesLit(r, new Vector3(x0 + EndArchIn, 0f, z0 + 0.05f), deep - 0.1f, len - EndArchIn * 2f, rise + 0.2f, 6, false, two ? new[] { doorAt, otherAt } : new[] { doorAt });
        SidePlates(r, x0 + EndArchIn + 0.2f, zMid, inner, spring, crown, 1f, (deep - 0.1f) * 0.5f, rise + 0.2f);
        SidePlates(r, x0 + len - EndArchIn - 0.2f, zMid, inner, spring, crown, -1f, (deep - 0.1f) * 0.5f, rise + 0.2f);
        float roomX0 = x0 + EndArchIn + 0.2f + PlateThick + KitRecipe.Body + 0.05f, roomX1 = x0 + len - EndArchIn - 0.2f - PlateThick - KitRecipe.Body - 0.05f;
        float roomHalf = UnderTheArches(deep, rise, deep - 0.6f, spring, crown, member, ribs > 2);
        InnerFloor(r, x0 + EndArchIn + 0.25f, z0 + 0.3f, x0 + len - EndArchIn - 0.25f, z0 + deep - 0.3f);
        float roomFront = Mathf.Max(zMid - roomHalf, z0 + 0.1f + HoodDeep + KitRecipe.Body + 0.05f);
        r.Room(new Vector3(roomX0, FloorTop, roomFront), new Vector3(roomX1, FloorTop + KitRecipe.HeadRoom, zMid + roomHalf));
        LiftedEave(r, doorAt, z0, roomFront);
        r.Door(doorAt, 0.9f, 1.9f, Inset);
        if (two)
        {
            LiftedEave(r, otherAt, z0, roomFront);
            r.Door(otherAt, 0.9f, 1.9f, Inset);
        }
        else if (second < 0.8f) SmokeGap(r, otherAt, zMid, rise);
        r.Block(SolidShape.Box, Kelp, new Vector3(x0, 0f, z0), new Vector3(x0 + len, rise + 0.2f, z0 + deep));
    }

    static float ClearOfArches(float at, float x0, float len, int ribs)
    {
        for (int i = 0; i < ribs; i++)
        {
            float x = x0 + EndArchIn + (len - EndArchIn * 2f) * i / (ribs - 1);
            if (Mathf.Abs(at - x) < DoorFromArch) at = x + (at >= x ? DoorFromArch : -DoorFromArch);
        }
        return Mathf.Clamp(at, x0 + EndArchIn + DoorFromArch, x0 + len - EndArchIn - DoorFromArch);
    }

    const float DoorFromArch = 1.15f;

    static void LiftedEave(KitRecipe r, float x, float z0, float roomFront)
    {
        KitParts.Arch(r, Rib, Vertebra, x - GapHalf, x + GapHalf, z0 + 0.15f, 0.2f, 0f, 0.3f, HoodHigh + 0.15f, 0.16f);
        r.Begin(KitPart.Panel, Kelp);
        for (int s = -1; s <= 1; s += 2)
            r.Box(Kelp, new Vector3(x + s * GapHalf - 0.05f, 0f, z0 + 0.1f), new Vector3(x + s * GapHalf + 0.05f, HoodHigh, z0 + 0.1f + HoodDeep));
        r.Begin(KitPart.ShingleRoof, Kelp);
        r.Add(SolidShape.Box, Kelp, new Vector3(x, HoodHigh + 0.05f + HoodDeep * 0.07f, z0 + 0.1f + HoodDeep * 0.5f), new Vector3(GapHalf * 2f + 0.2f, 0.1f, HoodDeep + 0.15f), Quaternion.Euler(-8f, 0f, 0f));
        Entry(r, x, z0 + 0.35f, 0.9f, 1.9f, roomFront);
    }

    const float HoodHigh = 2.15f, HoodDeep = 1.2f, GapBelow = 2.2f;

    static void GappedRoof(KitRecipe r, Vector3 lo, float run, float deep, float rise, int bends, float below, float[] gaps)
    {
        r.Begin(KitPart.ShingleRoof, Kelp);
        float half = deep * 0.5f;
        for (int side = -1; side <= 1; side += 2)
            for (int b = 0; b < bends; b++)
            {
                float t0 = (float)b / bends, t1 = (b + 1f) / bends;
                float x0 = half - half * t0, x1 = half - half * t1;
                float y0 = rise * Mathf.Sin(t0 * Mathf.PI * 0.5f), y1 = rise * Mathf.Sin(t1 * Mathf.PI * 0.5f);
                float dx = x1 - x0, dy = y1 - y0, len0 = Mathf.Sqrt(dx * dx + dy * dy), len = len0 + KitParts.RoofThick * 2f;
                float angle = Mathf.Atan2(dy, -dx) * Mathf.Rad2Deg, up = len0 > 1e-5f ? KitParts.RoofThick / len0 : 0f;
                float mz = half + side * ((x0 + x1) * 0.5f + dx * up), my = (y0 + y1) * 0.5f + dy * up + KitParts.RoofThick * 0.5f;
                var turn = Quaternion.Euler(side < 0 ? -angle : angle, 0f, 0f);
                var spans = new System.Collections.Generic.List<(float, float)> { (0f, run) };
                if (side < 0 && y0 < below)
                    foreach (float g in gaps)
                    {
                        float a = g - lo.x - GapHalf, c = g - lo.x + GapHalf;
                        var next = new System.Collections.Generic.List<(float, float)>();
                        foreach (var (p, q) in spans)
                        {
                            if (a > p) next.Add((p, Mathf.Min(q, a)));
                            if (c < q) next.Add((Mathf.Max(p, c), q));
                        }
                        spans = next;
                    }
                foreach (var (p, q) in spans)
                {
                    if (q - p < 0.05f) continue;
                    int tris = Mathf.Max(1, Mathf.CeilToInt(len / KitParts.ShingleCourse)) * Mathf.Max(1, Mathf.CeilToInt((q - p) / KitParts.ShingleTab)) * 2 + 4;
                    r.Add(SolidShape.Box, Kelp, lo + new Vector3((p + q) * 0.5f, my, mz), new Vector3(q - p, KitParts.RoofThick, len), turn, tris, KitParts.ShingleCourse);
                }
            }
    }

    const float GapHalf = 0.6f;

    static void SidesLit(KitRecipe r, Vector3 lo, float span, float run, float rise, int bends, bool ridgeAlongZ, float[] gaps = null)
    {
        float half = span * 0.5f;
        for (int side = -1; side <= 1; side += 2)
            for (int b = 0; b < bends; b++)
            {
                float t0 = (float)b / bends, t1 = (b + 1f) / bends;
                float x0 = half - half * t0, x1 = half - half * t1;
                float y0 = rise * Mathf.Sin(t0 * Mathf.PI * 0.5f), y1 = rise * Mathf.Sin(t1 * Mathf.PI * 0.5f);
                if (y1 <= SidesLow || y0 >= SidesTop) continue;
                float u0 = Mathf.InverseLerp(y0, y1, Mathf.Max(y0, SidesLow)), u1 = Mathf.InverseLerp(y0, y1, Mathf.Min(y1, SidesTop));
                float xa = Mathf.Lerp(x0, x1, u0), xb = Mathf.Lerp(x0, x1, u1), ya = Mathf.Lerp(y0, y1, u0), yb = Mathf.Lerp(y0, y1, u1);
                float dx = xb - xa, dy = yb - ya, len = Mathf.Sqrt(dx * dx + dy * dy);
                if (len < SidesLeast) continue;
                float across = half + side * (xa + xb) * 0.5f + side * dy / len * SidesOut, y = (ya + yb) * 0.5f - dx / len * SidesOut;
                float angle = Mathf.Atan2(dy, -dx) * Mathf.Rad2Deg;
                var spans = new System.Collections.Generic.List<(float, float)> { (SidesEndIn, run - SidesEndIn) };
                if (side < 0 && gaps != null)
                    foreach (float g in gaps)
                    {
                        float a = g - lo.x - GapHalf - SidesClear, c = g - lo.x + GapHalf + SidesClear;
                        var next = new System.Collections.Generic.List<(float, float)>();
                        foreach (var (p, q) in spans)
                        {
                            if (a > p) next.Add((p, Mathf.Min(q, a)));
                            if (c < q) next.Add((Mathf.Max(p, c), q));
                        }
                        spans = next;
                    }
                foreach (var (p, q) in spans)
                {
                    if (q - p < SidesLeast) continue;
                    if (ridgeAlongZ) r.Glow(SolidShape.Box, CityLooks.Glow, lo + new Vector3(across, y, (p + q) * 0.5f), new Vector3(len, SidesThick, q - p), Quaternion.Euler(0f, 0f, side < 0 ? angle : -angle));
                    else r.Glow(SolidShape.Box, CityLooks.Glow, lo + new Vector3((p + q) * 0.5f, y, across), new Vector3(q - p, SidesThick, len), Quaternion.Euler(side < 0 ? -angle : angle, 0f, 0f));
                }
            }
    }

    public const float SidesLow = 0.45f, SidesTop = 2f, SidesOut = KitParts.RoofThick + 0.03f, SidesThick = 0.02f, SidesEndIn = 0.15f, SidesClear = 0.15f, SidesLeast = 0.2f;

    static void SmokeGap(KitRecipe r, float x, float z, float rise)
    {
        float top = rise + 0.2f;
        for (int s = -1; s <= 1; s += 2)
            KitParts.Beam(r, Rib, new Vector3(x + s * 0.45f, top - 0.2f, z), new Vector3(x + s * 0.45f, top + 0.2f, z), 0.08f);
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(x - 0.45f, top - 0.05f, z - 0.55f), new Vector3(x + 0.45f, top + 0.18f, z + 0.55f));
        r.Begin(KitPart.ShingleRoof, Kelp);
        r.Add(SolidShape.Prism, Kelp, new Vector3(x, top + 0.3f, z), new Vector3(1.3f, 0.3f, 1.5f), Quaternion.identity);
    }

    static void SidePlates(KitRecipe r, float x, float mid, float half, float spring, float crown, float inward = float.NaN, float roofHalf = 1f, float roofRise = 0f)
    {
        r.Begin(KitPart.Screen, Baleen);
        int n = Mathf.FloorToInt((half * 2f + PlateGap) / (PlateWide + PlateGap));
        float from = mid - (n * (PlateWide + PlateGap) - PlateGap) * 0.5f;
        for (int i = 0; i < n; i++)
        {
            float a = from + i * (PlateWide + PlateGap), b = a + PlateWide;
            float top = Mathf.Min(ArchHigh(mid, half, spring, crown, a), ArchHigh(mid, half, spring, crown, b)) - (i % 2 == 1 ? PlateRagged : 0f);
            if (top > 0.3f) r.Box(Baleen, new Vector3(x - PlateThick, 0f, a), new Vector3(x + PlateThick, top, b));
        }
        if (float.IsNaN(inward)) return;
        r.Begin(KitPart.Panel, Rye);
        float matX = x + inward * (PlateThick + 0.005f);
        for (int i = 0; i < GableMatStrips; i++)
        {
            float a = mid - half * 0.92f + half * 1.84f * i / GableMatStrips, b = a + half * 1.84f / GableMatStrips;
            float top = Mathf.Max(Mathf.Min(ArchHigh(mid, half, spring, crown, a), ArchHigh(mid, half, spring, crown, b)) - 0.12f, roofRise * Mathf.Sin(Mathf.Clamp01(1f - Mathf.Abs((a + b) * 0.5f - mid) / roofHalf) * Mathf.PI * 0.5f) - 0.06f);
            if (top > SideMatFrom + 0.1f) r.Box(Rye, new Vector3(Mathf.Min(matX, matX + inward * 0.03f), SideMatFrom, a), new Vector3(Mathf.Max(matX, matX + inward * 0.03f), top, b));
        }
    }

    const int HouseGrowth = 81, BackRoomFrom = 89, SideDoorFrom = 91, SideSecondFrom = 92;
    const float LoftLowest = 4.5f, LoftHighest = 5.1f, LoftSill = 0.52f, SideOnShortest = 6.6f, DoubleNarrowest = 6.6f, BackRoomShare = 0.4f, SecondDoorApart = 2.2f, LadderFootIn = 0.1f;
    const float LowNarrowest = 0.78f, LowWidest = 0.95f, LowShortest = 5.4f;
    const float BackRoomMain = 6.2f, BackRoomDeep = 2.2f, BackRoomWide = 0.75f, BackRoomHigh = 1.5f, UnderKelp = 0.45f;
    const float LightGap = 0.2f, CourseKick = 14f;
    const float EndArchIn = 0.15f, PlateWide = 0.28f, PlateGap = 0.1f, PlateThick = 0.06f, PlateRagged = 0.12f, MatBehind = 0.22f, RailHigh = 1.05f, DoorJamb = 0.12f, Lintel = 0.15f;

    static float ArchHigh(float mid, float half, float spring, float crown, float x)
    {
        float t = (x - mid) / half;
        return t * t >= 1f ? spring : spring + crown * Mathf.Sqrt(1f - t * t);
    }

    static void EndPlates(KitRecipe r, float mid, float half, float z, float spring, float crown, float door, float outward = -1f, float roofHalf = 0f, float roofRise = 0f)
    {
        r.Begin(KitPart.Screen, Baleen);
        int n = Mathf.FloorToInt((half * 2f + PlateGap) / (PlateWide + PlateGap));
        float from = mid - (n * (PlateWide + PlateGap) - PlateGap) * 0.5f;
        float doorHalf = 0.45f + DoorJamb + 0.02f, over = 1.9f + Lintel;
        for (int i = 0; i < n; i++)
        {
            float a = from + i * (PlateWide + PlateGap), b = a + PlateWide;
            float top = Mathf.Min(ArchHigh(mid, half, spring, crown, a), ArchHigh(mid, half, spring, crown, b));
            if (top <= 0.3f) continue;
            bool atDoor = !float.IsNaN(door) && b > door - doorHalf && a < door + doorHalf;
            if (i % 2 == 1) top -= PlateRagged;
            if (!atDoor) r.Box(Baleen, new Vector3(a, 0f, z - PlateThick), new Vector3(b, top, z + PlateThick));
            else if (top > over + 0.2f) r.Box(Baleen, new Vector3(Mathf.Max(a, door - doorHalf), over, z - PlateThick), new Vector3(Mathf.Min(b, door + doorHalf), top, z + PlateThick));
        }
        float matLo = z - outward * MatBehind - 0.02f, railLo = z + outward * (PlateThick + 0.035f) - 0.035f;
        r.Begin(KitPart.Panel, Rye);
        for (int i = 0; i < GableMatStrips; i++)
        {
            float a = mid - half * 0.92f + half * 1.84f * i / GableMatStrips, b = a + half * 1.84f / GableMatStrips;
            float top = Mathf.Min(ArchHigh(mid, half, spring, crown, a), ArchHigh(mid, half, spring, crown, b)) - 0.12f;
            if (roofRise > 0f) top = Mathf.Max(top, roofRise * Mathf.Sin(Mathf.Clamp01(1f - Mathf.Abs((a + b) * 0.5f - mid) / roofHalf) * Mathf.PI * 0.5f) - 0.06f);
            if (top <= 0.5f) continue;
            bool atDoor = !float.IsNaN(door) && b > door - doorHalf && a < door + doorHalf;
            if (!atDoor) r.Box(Rye, new Vector3(a, 0.2f, matLo), new Vector3(b, top, matLo + 0.04f));
            else
            {
                if (a < door - doorHalf) r.Box(Rye, new Vector3(a, 0.2f, matLo), new Vector3(door - doorHalf, top, matLo + 0.04f));
                if (b > door + doorHalf) r.Box(Rye, new Vector3(door + doorHalf, 0.2f, matLo), new Vector3(b, top, matLo + 0.04f));
                if (top > over + 0.05f) r.Box(Rye, new Vector3(Mathf.Max(a, door - doorHalf), over, matLo), new Vector3(Mathf.Min(b, door + doorHalf), top, matLo + 0.04f));
            }
        }
        if (roofRise > 0f) StripsLit(r, mid, half, z - outward * StripsIn, spring, crown, float.IsNaN(door) ? float.NaN : door, doorHalf);
        float railHalf = half * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((RailHigh - spring) / crown, 2f)));
        r.Begin(KitPart.Beam, Rib);
        if (float.IsNaN(door)) r.Box(Rib, new Vector3(mid - railHalf, RailHigh, railLo), new Vector3(mid + railHalf, RailHigh + 0.09f, railLo + 0.07f));
        else
        {
            r.Box(Rib, new Vector3(mid - railHalf, RailHigh, railLo), new Vector3(door - doorHalf, RailHigh + 0.09f, railLo + 0.07f));
            r.Box(Rib, new Vector3(door + doorHalf, RailHigh, railLo), new Vector3(mid + railHalf, RailHigh + 0.09f, railLo + 0.07f));
        }
    }

    static void StripsLit(KitRecipe r, float mid, float half, float z, float spring, float crown, float door, float doorHalf)
    {
        float from = mid - half * StripsAcross, to = mid + half * StripsAcross;
        int n = Mathf.Max(1, Mathf.CeilToInt((to - from) / StripsPane));
        float each = (to - from) / n;
        for (int i = 0; i < n; i++)
        {
            float a = from + i * each, b = a + each;
            if (!float.IsNaN(door))
            {
                if (b > door - doorHalf && a < door + doorHalf)
                {
                    if (a < door - doorHalf) b = door - doorHalf;
                    else if (b > door + doorHalf) a = door + doorHalf;
                    else continue;
                }
            }
            float top = Mathf.Min(StripsTop, Mathf.Min(ArchHigh(mid, half, spring, crown, a), ArchHigh(mid, half, spring, crown, b)) - StripsUnderArch);
            if (top - StripsLow < StripsLeast || b - a < StripsLeast) continue;
            r.Window(new Vector3(a, StripsLow, z - StripsThick * 0.5f), new Vector3(b, top, z + StripsThick * 0.5f));
        }
    }

    const float StripsIn = 0.12f, StripsAcross = 0.86f, StripsPane = 0.6f, StripsLow = 0.45f, StripsTop = 2f, StripsUnderArch = 0.15f, StripsThick = 0.02f, StripsLeast = 0.2f;

    public const float UnderArchLeast = 0.3f, FloorTop = 0.02f, SillHigh = 0.07f, FootHalf = 0.3f;

    static float UnderTheArches(float w, float rise, float span, float spring, float crown, float member, bool middleArch, float underKelp = UnderKelp)
    {
        float want = KitRecipe.HeadRoom + 0.05f, roofHalf = (w - 0.1f) * 0.5f, roof = rise + 0.2f;
        float under = roofHalf * (1f - 2f / Mathf.PI * Mathf.Asin(Mathf.Min(1f, want / roof))) - KitRecipe.Body - 0.05f;
        if (middleArch)
        {
            float ha = span * 0.5f - underKelp, c = crown - underKelp, t = Mathf.Clamp01((want + member * 0.5f - spring) / c);
            under = Mathf.Min(under, ha * Mathf.Sqrt(1f - t * t) - member * 0.5f - KitRecipe.Body - 0.05f);
        }
        return Mathf.Max(0f, under);
    }

    static void RoomsUnder(KitRecipe r, float mid, float z0, float z1, float underArch, float wide, float archZ, float member, bool walled = true)
    {
        float high = FloorTop + KitRecipe.HeadRoom, a = archZ - FootHalf - KitRecipe.Body - 0.05f, b = archZ + FootHalf + KitRecipe.Body + 0.05f;
        if (underArch < UnderArchLeast && a - z0 >= 0.6f)
        {
            r.Room(new Vector3(mid - wide, FloorTop, z0), new Vector3(mid + wide, high, a), walled);
            return;
        }
        if (wide <= underArch + 0.05f || a - z0 < 0.6f || z1 - b < 0.6f)
        {
            r.Room(new Vector3(mid - underArch, FloorTop, z0), new Vector3(mid + underArch, high, z1), walled);
            return;
        }
        r.Room(new Vector3(mid - wide, FloorTop, z0), new Vector3(mid + wide, high, a), walled);
        r.Room(new Vector3(mid - underArch, FloorTop, a), new Vector3(mid + underArch, high, b), walled);
        r.Room(new Vector3(mid - wide, FloorTop, b), new Vector3(mid + wide, high, z1), walled);
    }

    static void InnerFloor(KitRecipe r, float x0, float z0, float x1, float z1)
    {
        r.Within = true;
        KitParts.Floor(r, Shingle, new Vector3(x0, 0f, z0), new Vector3(x1, FloorTop, z1));
        r.Within = false;
    }

    static void Entry(KitRecipe r, float door, float z, float wide, float high, float roomFront, float jambs = DoorJamb)
    {
        float half = wide * 0.5f;
        KitParts.Post(r, Rib, new Vector3(door - half - jambs * 0.5f, 0f, z), high + Lintel, jambs);
        KitParts.Post(r, Rib, new Vector3(door + half + jambs * 0.5f, 0f, z), high + Lintel, jambs);
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(door - half - jambs - 0.1f, high, z - 0.08f), new Vector3(door + half + jambs + 0.1f, high + Lintel, z + 0.08f));
        r.Begin(KitPart.Footing, Vertebra);
        r.Bones = BoneForm.AlongX;
        r.Box(Vertebra, new Vector3(door - half, 0f, z - 0.14f), new Vector3(door + half, SillHigh, z + 0.14f));
        r.Bones = BoneForm.Fitted;
        BoneDoors.InAFrame(r, door, z, wide, high, jambs);
        r.Threshold(new Vector3(door - half + KitRecipe.AtTheDoor, FloorTop, z - ThresholdOut), new Vector3(door + half - KitRecipe.AtTheDoor, FloorTop + high, roomFront + 0.05f), z - 0.14f);
    }

    const float ThresholdOut = 0.9f;

    static void EnterBy(KitRecipe r, float door, float face, float wide, float high, float roomFront, float lintel = Lintel)
    {
        float half = wide * 0.5f;
        r.near.RemoveAll(q =>
        {
            if (q.look != CityLooks.Opening) return false;
            q.Bounds(out var lo, out var hi);
            return hi.x > door - half - 0.05f && lo.x < door + half + 0.05f && hi.z > face - 0.6f && lo.z < face + 1.2f && lo.y < high;
        });
        BoneDoors.InAWall(r, door, face, wide, high, roomFront);
        r.Threshold(new Vector3(door - half + KitRecipe.AtTheDoor, FloorTop, face - ThresholdOut), new Vector3(door + half - KitRecipe.AtTheDoor, FloorTop + Mathf.Max(high, KitRecipe.HeadRoom), roomFront + 0.05f), face);
    }

    static void WalledRoom(KitRecipe r, float x0, float z0, float x1, float z1, float wall)
    {
        InnerFloor(r, x0 + wall, z0 + wall, x1 - wall, z1 - wall);
        float b = KitRecipe.Body + 0.05f;
        r.Room(new Vector3(x0 + wall + b, FloorTop, z0 + wall + b), new Vector3(x1 - wall - b, FloorTop + KitRecipe.HeadRoom, z1 - wall - b));
    }

    static void Doorway(KitRecipe r, float door, float z, float wide, float high)
    {
        float half = wide * 0.5f;
        KitParts.Post(r, Rib, new Vector3(door - half - DoorJamb * 0.5f, 0f, z), high + Lintel, DoorJamb);
        KitParts.Post(r, Rib, new Vector3(door + half + DoorJamb * 0.5f, 0f, z), high + Lintel, DoorJamb);
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(door - half - DoorJamb - 0.1f, high, z - 0.08f), new Vector3(door + half + DoorJamb + 0.1f, high + Lintel, z + 0.08f));
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(door - half, 0f, z + 0.6f), new Vector3(door + half, high, z + 0.65f));
    }

    static void KelpCourses(KitRecipe r, float x, float wide, float z, float deep, float rise, int courses, bool renewed, float y0 = 0f)
    {
        r.Begin(KitPart.ShingleRoof, Kelp);
        float half = wide * 0.5f;
        for (int side = -1; side <= 1; side += 2)
            for (int k = 0; k <= courses; k++)
            {
                float t = (courses - 0.5f) / (courses + 0.5f) * (k + 0.5f) / (courses + 0.5f);
                float along = half * (1f - t), y = rise * Mathf.Sin(t * Mathf.PI * 0.5f);
                float slope = Mathf.Atan2(rise * Mathf.PI * 0.5f * Mathf.Cos(t * Mathf.PI * 0.5f), half) * Mathf.Rad2Deg;
                var at = new Vector3(x + half + side * along, y0 + y + KitParts.RoofThick + 0.03f, z + deep * 0.5f);
                float kick = slope + CourseKick;
                r.Add(SolidShape.Box, Kelp, at, new Vector3(0.45f, 0.1f, deep + 0.1f), Quaternion.Euler(0f, 0f, side < 0 ? kick : -kick));
            }
        if (!renewed) return;
        for (int side = -1; side <= 1; side += 2)
            r.Box(Kelp, new Vector3(side < 0 ? x - 0.06f : x + wide - 0.1f, 0f, z), new Vector3(side < 0 ? x + 0.1f : x + wide + 0.06f, 0.4f, z + deep));
    }

    static void Hall(KitRecipe r)
    {
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f, rise = 17f;
        float pair = Mathf.Lerp(0.7f, 1f, Seeded.Unit(r.seed, HallGrowth));
        KitParts.Floor(r, Shingle, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.1f, z0 + d));
        r.floor = 0.1f;
        float last = z0 + 1f;
        for (float z = z0 + 1f; z < z0 + d; z += 5f)
        {
            last = z;
            r.Begin(KitPart.Footing, Vertebra);
            foreach (float x in new[] { x0 + 0.65f, x0 + w - 0.65f })
                r.Add(SolidShape.Round, Vertebra, new Vector3(x, 0.5f, z), new Vector3(1.3f, 1f, pair + 1f), Quaternion.Euler(0f, z * 23f, 0f));
            foreach (float s in new[] { -0.5f, 0.5f })
                KitParts.Arch(r, Rib, null, x0 + 0.6f, x0 + w - 0.6f, z + s * pair, HallRibDeep, 1f, 0f, rise, HallRib);
        }
        r.Begin(KitPart.Footing, Vertebra);
        r.Bones = BoneForm.AlongY;
        int k = 0;
        for (float z = z0 + 1f; z < last + 0.1f; z += 1.25f, k++)
        {
            float size = 0.9f + 0.25f * Seeded.Unit(r.seed, HallGrowth + 1 + k);
            r.Add(SolidShape.Round, Vertebra, new Vector3(x0 + w * 0.5f, rise + 1.2f + size * 0.35f, z), new Vector3(size, size * 0.7f, 0.95f), Quaternion.Euler(0f, 0f, k % 2 == 0 ? 0f : 90f));
        }
        r.Bones = BoneForm.Fitted;
        float half = w * 0.5f - 1.1f, back = last + pair * 0.5f + 0.35f;
        GablePlates(r, x0 + w * 0.5f, half, back, 1f, rise - 0.6f, true, HallMatBehind);
        r.Door(x0 + w * 0.5f, w - 4f, 8f, z0);
        float hb = KitRecipe.Body + 0.05f;
        r.Room(new Vector3(x0 + HallFeet + hb, r.floor, z0 + 0.4f + hb), new Vector3(x0 + w - HallFeet - hb, r.floor + KitRecipe.HeadRoom, back - 0.4f - hb), false);
        r.Threshold(new Vector3(x0 + w * 0.5f - 1.5f, r.floor, z0 - ThresholdOut), new Vector3(x0 + w * 0.5f + 1.5f, r.floor + KitRecipe.HeadRoom, z0 + 0.45f + hb), z0);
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

    const int HallGrowth = 99;
    public const float HallRib = 0.9f, HallRibDeep = 0.75f;
    const float HallMatBehind = 0.3f, HallFeet = 2.1f;


    static void Market(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f;
        float bay = Mathf.Lerp(2.2f, 3f, Seeded.Unit(r.seed, MarketGrowth)), rise = Mathf.Lerp(2.7f, 3.1f, Seeded.Unit(r.seed, MarketGrowth + 1));
        float gapAt = Seeded.Unit(r.seed, MarketGrowth + 2), shortBy = Mathf.Lerp(0f, 4f, Seeded.Unit(r.seed, MarketGrowth + 3));
        bool shortLeft = Seeded.Unit(r.seed, MarketGrowth + 4) < 0.5f;
        KitParts.Floor(r, Shingle, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.08f, z0 + d));
        r.floor = 0.08f;
        r.Door(x0 + w * 0.5f, 4f, 3f, z0);
        float rowDeep = MarketRowDeep;
        var stall = KitBuildings.Furniture(Id, "kelp stall");
        for (int row = 0; row < 2; row++)
        {
            float zLo = row == 0 ? z0 + 0.6f : z0 + d - 0.6f - rowDeep, zHi = zLo + rowDeep;
            float from = x0 + 0.6f, to = x0 + w - 0.6f;
            if (row == 0) { if (shortLeft) from += shortBy; else to -= shortBy; }
            float gapMid = Mathf.Lerp(from + 3f, to - 3f, gapAt), gapHalf = row == 1 ? MarketAisle * 0.5f : 0f;
            foreach (var (a, b) in new[] { (from, gapMid - gapHalf), (gapMid + gapHalf, to) })
            {
                if (b - a < bay) continue;
                MarketRow(r, a, b, zLo, zHi, bay, rise, v.age, row == 0);
                for (float x = a + 1.4f; x < b - 1f; x += 3.2f) r.Place(stall, x, (zLo + zHi) * 0.5f, row == 0 ? 180f : 0f);
            }
        }
        float aisle0 = z0 + 0.6f + rowDeep + MarketHang + KitRecipe.Body, aisle1 = z0 + d - 0.6f - rowDeep - MarketHang - KitRecipe.Body;
        r.Room(new Vector3(x0 + 0.6f, r.floor, aisle0), new Vector3(x0 + w - 0.6f, r.floor + KitRecipe.HeadRoom, aisle1), false);
        float endX = shortLeft ? x0 + w - 0.6f : x0 + 0.6f;
        r.Threshold(new Vector3(endX - 1.2f, r.floor, aisle0), new Vector3(endX + 1.2f, r.floor + KitRecipe.HeadRoom, aisle1));
        r.Inside = true;
        r.Place(KitBuildings.Furniture(Id, "bone bollard"), shortLeft ? x0 + 0.8f : x0 + w - 0.8f, z0 + d * 0.5f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Kelp, new Vector3(x0, 1.8f, z0), new Vector3(x0 + w, rise + 0.4f, z0 + d));
        r.Block(SolidShape.Box, Shingle, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.08f, z0 + d));
    }

    static void MarketRow(KitRecipe r, float from, float to, float zLo, float zHi, float bay, float rise, int age, bool front)
    {
        int arches = Mathf.Max(2, Mathf.RoundToInt((to - from) / bay) + 1);
        float step = (to - from) / (arches - 1), foot = 0.3f;
        for (int i = 0; i < arches; i++)
        {
            float x = from + step * i;
            r.Bones = BoneForm.AlongY;
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x - 0.25f, 0f, zLo - 0.25f), new Vector3(x + 0.25f, foot, zLo + 0.25f));
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x - 0.25f, 0f, zHi - 0.25f), new Vector3(x + 0.25f, foot, zHi + 0.25f));
            r.Bones = BoneForm.Fitted;
            KitParts.Arch(r, Rib, null, zLo, zHi, x, 0.16f, foot, 0f, rise - foot, 0.16f, false, MarketArchSegments);
        }
        float eave = MarketEave, t = (eave - foot) / (rise - foot), half = (zHi - zLo) * 0.5f * Mathf.Cos(Mathf.Asin(Mathf.Clamp01(t))) + 0.12f;
        float mid = (zLo + zHi) * 0.5f, hump = rise - eave + 0.1f;
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(from - 0.3f, eave, mid - half), to - from + 0.6f, half * 2f, hump, false, 1f, 3);
        r.Begin(KitPart.ShingleRoof, Kelp);
        int courses = 1 + age % 3;
        for (int k = 0; k < courses; k++)
            foreach (float side in new[] { -1f, 1f })
            {
                float u = (k + 0.6f) / (courses + 0.6f), y = eave + hump * Mathf.Sin(u * Mathf.PI * 0.5f) + KitParts.RoofThick + 0.04f;
                r.Add(SolidShape.Box, Kelp, new Vector3((from + to) * 0.5f, y, mid + side * half * (1f - u)), new Vector3(to - from + 0.7f, 0.1f, 0.3f), Quaternion.Euler(side * -Mathf.Lerp(60f, 10f, u), 0f, 0f));
            }
        r.Begin(KitPart.Panel, Kelp);
        foreach (float side in new[] { -1f, 1f })
            for (float x = from - 0.25f; x < to + 0.3f; x += 0.42f)
            {
                float hang = (Mathf.RoundToInt((x - from) / 0.42f) % 3) switch { 0 => 0.55f, 1 => 0.35f, _ => 0.45f };
                r.Add(SolidShape.Box, Kelp, new Vector3(x, eave + 0.02f - hang * 0.5f, mid + side * (half + 0.03f)), new Vector3(0.34f, hang, 0.03f), Quaternion.identity);
            }
    }

    const int MarketGrowth = 130, MarketArchSegments = 3;
    const float MarketRowDeep = 3.4f, MarketAisle = 2.4f, MarketEave = 2f, MarketHang = 0.32f;

    static void TryWorks(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, WorksGrowth), other = Seeded.Unit(r.seed, WorksGrowth + 1);
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f, rise = Mathf.Lerp(3.3f, 3.7f, grown), mid = x0 + w * 0.5f;
        KitParts.Floor(r, Shingle, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.08f, z0 + d));
        r.floor = 0.08f;
        float front = z0 + 0.4f, back = z0 + d - 0.4f;
        for (int i = 0; i < 3; i++)
        {
            float z = front + (back - front) * i / 2f;
            bool end = i != 1;
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x0, 0f, z - 0.35f), new Vector3(x0 + 0.7f, 0.45f, z + 0.35f));
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x0 + w - 0.7f, 0f, z - 0.35f), new Vector3(x0 + w, 0.45f, z + 0.35f));
            KitParts.Arch(r, Rib, null, x0 + 0.35f + (end ? 0f : UnderKelp * 2f), x0 + w - 0.35f - (end ? 0f : UnderKelp * 2f), z, 0.32f, 0.45f, 0f, rise - 0.45f - (end ? 0f : UnderKelp * 2f), end ? 0.32f : 0.24f);
        }
        float roofFrom = front + 0.2f, roofDeep = back - front - 0.4f;
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(x0 + 0.1f, 0f, roofFrom), w - 0.2f, roofDeep, rise + 0.15f, true, 1f, 6);
        KelpCourses(r, x0 + 0.1f, w - 0.2f, roofFrom, roofDeep, rise + 0.15f, 2 + v.age % 2, false);
        float stackX = mid + (other < 0.5f ? -1f : 1f) * w * 0.18f, stackZ = z0 + d - 0.05f, high = Mathf.Lerp(5.2f, 5.8f, other);
        r.Begin(KitPart.Footing, Vertebra);
        r.Bones = BoneForm.AlongY;
        int drums = Mathf.RoundToInt(high / WorksDrum);
        float lean = (Seeded.Unit(r.seed, WorksGrowth + 2) - 0.5f) * 0.04f;
        for (int k = 0; k < drums; k++)
        {
            float size = (1.05f - 0.3f * k / drums) * (0.94f + 0.12f * Seeded.Unit(r.seed, WorksGrowth + 10 + k)), y = 0.08f + WorksDrum * (k + 0.5f);
            r.Add(SolidShape.Round, k >= drums - 2 ? Soot : Vertebra, new Vector3(stackX + lean * y, y, stackZ), new Vector3(size, WorksDrum + 0.04f, size), Quaternion.Euler(0f, k * 31f, 0f));
        }
        float topY = 0.08f + WorksDrum * drums, lipX = stackX + lean * topY;
        r.Add(SolidShape.Round, Soot, new Vector3(lipX, topY + 0.09f, stackZ), new Vector3(0.95f, 0.18f, 0.95f), Quaternion.identity);
        r.Bones = BoneForm.Fitted;
        r.Begin(KitPart.Footing, CityLooks.Opening);
        r.Add(SolidShape.Round, CityLooks.Opening, new Vector3(lipX, topY + 0.17f, stackZ), new Vector3(0.5f, 0.04f, 0.5f), Quaternion.identity);
        r.Door(mid, w - 1.6f, 3.5f, z0);
        float tb = KitRecipe.Body + 0.05f, tFront = front + 0.16f + tb, tBack = z0 + d - 1.3f - tb;
        float tWide = UnderTheArches(w - 0.1f, rise - 0.05f, w - 0.7f, 0.45f, rise - 0.45f, 0.32f, false), tUnder = UnderTheArches(w - 0.1f, rise - 0.05f, w - 0.7f, 0.45f, rise - 0.45f, 0.24f, true, UnderKelp * 2f);
        RoomsUnder(r, mid, tFront, tBack, tUnder, tWide, (front + back) * 0.5f, 0.24f, false);
        r.Threshold(new Vector3(mid - 0.8f, FloorTop, z0 - ThresholdOut), new Vector3(mid + 0.8f, FloorTop + KitRecipe.HeadRoom, tFront + 0.05f), z0);
        r.Place(KitBuildings.Furniture(Id, "harpoon rack"), other < 0.5f ? x0 + w - 1.4f : x0 + 1.4f, z0 + d - 0.8f, 180f);
        r.Inside = true;
        var pot = KitBuildings.Furniture(Id, "try-pot hearth");
        r.Place(pot, x0 + w * 0.3f, z0 + d * 0.5f, 0f);
        r.Place(pot, x0 + w * 0.7f, z0 + d * 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "vertebra stool"), x0 + w * 0.5f, z0 + d * 0.5f + 1.3f, 0f);
        r.Place(KitBuildings.Furniture(Id, "baleen chest"), x0 + 1f, z0 + d - 1f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Prism, Rib, new Vector3(x0, 0f, z0), new Vector3(x0 + w, rise + 0.2f, z0 + d), 90f);
    }

    const int WorksGrowth = 103;
    const float WorksDrum = 0.5f;


    static void ScreenHouse(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, ScreenGrowth), other = Seeded.Unit(r.seed, ScreenGrowth + 1);
        bool stackLeft = Seeded.Unit(r.seed, ScreenGrowth + 2) < 0.5f;
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 2.4f, plinth = 0.4f, eave = high + plinth, rise = Mathf.Lerp(1.5f, 1.9f, grown);
        float door = Inset + w * Mathf.Lerp(0.35f, 0.65f, other), x1 = Inset + w;
        KitParts.Wall(r, Vertebra, null, null, new Vector3(Inset, 0f, Inset), true, w, plinth, 0.4f, 0f, new KitOpening(door - Inset - 0.6f, 1.2f, 2.1f));
        KitParts.Wall(r, Vertebra, null, null, new Vector3(Inset, 0f, Inset + d - 0.4f), true, w, plinth, 0.4f, 0f);
        KitParts.Wall(r, Vertebra, null, null, new Vector3(Inset, 0f, Inset + 0.4f), false, d - 0.8f, plinth, 0.4f, 0f);
        KitParts.Wall(r, Vertebra, null, null, new Vector3(x1 - 0.4f, 0f, Inset + 0.4f), false, d - 0.8f, plinth, 0.4f, 0f);
        float roofX = Inset - 0.1f, roofW = w + 0.2f, roofRise = rise + 0.2f, sideMat = eave + RoofUnder(roofX, roofW, roofRise, RoofBends, Inset + 0.15f + MatBehind) + 0.04f;
        PlateWall(r, new Vector3(Inset, 0f, Inset + 0.15f), true, w, plinth, high, -1f, door - 0.6f - DoorJamb, door + 0.6f + DoorJamb, LightGap, eave + 0.1f);
        PlateWall(r, new Vector3(Inset, 0f, Inset + d - 0.15f), true, w, plinth, high, 1f, 0f, 0f, LightGap, eave + 0.1f);
        PlateWall(r, new Vector3(Inset + 0.15f, 0f, Inset + 0.4f), false, d - 0.8f, plinth, high, -1f, 0f, 0f, LightGap, sideMat);
        PlateWall(r, new Vector3(x1 - 0.15f, 0f, Inset + 0.4f), false, d - 0.8f, plinth, high, 1f, 0f, 0f, LightGap, sideMat);
        float front = Inset + 0.3f, back = Inset + d - 0.3f, mid = Inset + w * 0.5f;
        for (int i = 0; i < 4; i++)
        {
            float z = front + (back - front) * i / 3f;
            bool end = i == 0 || i == 3;
            KitParts.Arch(r, Rib, null, Inset + 0.2f + (end ? 0f : UnderKelp), x1 - 0.2f - (end ? 0f : UnderKelp), z, 0.22f, eave, 0f, rise - (end ? 0f : UnderKelp * 0.5f), 0.22f);
        }
        float roofFrom = front + 0.15f, roofDeep = back - front - 0.3f;
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(roofX, eave, roofFrom), roofW, roofDeep, roofRise, true, 1f, RoofBends);
        KelpCourses(r, Inset - 0.1f, w + 0.2f, roofFrom, roofDeep, rise + 0.2f, 2 + v.age % 2, false, eave);
        GablePlates(r, mid, w * 0.5f - 0.35f, front + 0.15f, eave, rise - 0.15f, true, MatBehind, LightGap);
        GablePlates(r, mid, w * 0.5f - 0.35f, back - 0.15f, eave, rise - 0.15f, true, -MatBehind, LightGap);
        RoofGable(r, roofX, roofW, roofRise, RoofBends, eave, front + 0.15f + MatBehind + 0.04f, Inset + FillIn, x1 - FillIn);
        RoofGable(r, roofX, roofW, roofRise, RoofBends, eave, back - 0.15f - MatBehind - 0.04f, Inset + FillIn, x1 - FillIn);
        KitParts.Post(r, Rib, new Vector3(door - 0.6f - DoorJamb * 0.5f, 0f, Inset + 0.15f), 2.1f + Lintel, DoorJamb);
        KitParts.Post(r, Rib, new Vector3(door + 0.6f + DoorJamb * 0.5f, 0f, Inset + 0.15f), 2.1f + Lintel, DoorJamb);
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(door - 0.85f, 2.1f, Inset + 0.07f), new Vector3(door + 0.85f, 2.1f + Lintel, Inset + 0.23f));
        float sx = stackLeft ? Inset - 0.05f : x1 + 0.05f, out1 = stackLeft ? -1f : 1f;
        int raw = 5 + Mathf.FloorToInt(grown * 3.999f);
        r.Begin(KitPart.Panel, Baleen);
        for (int k = 0; k < raw; k++)
        {
            float z = Inset + 1.2f + k * 0.34f;
            r.Add(SolidShape.Pyramid, Baleen, new Vector3(sx + out1 * 0.08f, 1.1f, z), new Vector3(0.05f, 2.2f - 0.2f * (k % 3), 0.3f), Quaternion.Euler(0f, 0f, out1 * -4f));
        }
        r.Door(door, 1.2f, 2.1f, Inset);
        WalledRoom(r, Inset, Inset, x1, Inset + d, ScreenWall);
        EnterBy(r, door, Inset, 1.2f, 2.1f, Inset + ScreenWall + KitRecipe.Body + 0.05f);
        KitBuildings.Inner(r, Sand, null, Inset, Inset, w, d, 0.4f, 0f);
        r.Place(KitBuildings.Furniture(Id, "shoulder-blade table"), mid, Inset + d * 0.55f, 0f);
        r.Place(KitBuildings.Furniture(Id, "vertebra stool"), mid, Inset + d * 0.55f + 1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "baleen chest"), Inset + 1f, Inset + d - 1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "oil lamp"), x1 - 0.8f, Inset + d - 0.8f, 0f);
        for (float z = Inset + 1.5f; z < Inset + d * 0.45f; z += 1.2f)
            KitParts.Screen(r, null, Baleen, new Vector3(Inset + 0.5f, r.floor, z), true, 0.9f, 1.8f, 4, 1, 0.08f);
        r.Inside = false;
        r.Block(SolidShape.Box, Baleen, new Vector3(Inset, 0f, Inset), new Vector3(x1, eave, Inset + d));
        r.Block(SolidShape.Prism, Kelp, new Vector3(Inset, eave, Inset), new Vector3(x1, eave + rise + 0.2f, Inset + d));
    }

    const int ScreenGrowth = 101;
    const float ScreenWall = 0.65f;


    static void OilStore(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, VaultGrowth), other = Seeded.Unit(r.seed, VaultGrowth + 1);
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, wall = 1.2f, rise = Mathf.Lerp(1.3f, 1.6f, grown), x1 = Inset + w, z1 = Inset + d;
        float door = w * Mathf.Lerp(0.35f, 0.65f, other), dx = Inset + door;
        r.Bones = BoneForm.Plain;
        KitBuildings.Shell(r, Vertebra, null, null, Inset, Inset, w, d, wall, 0.5f, 0f, new[] { new KitOpening(door - 0.5f, 1f, 1.2f) });
        r.Bones = BoneForm.Fitted;
        r.Begin(KitPart.Wall, Vertebra);
        r.Bones = BoneForm.AlongY;
        int n = 0;
        for (int row = 0; row < 2; row++)
        {
            float y = 0.3f + row * 0.6f, step = VaultDrum;
            foreach (var (a, b, z, alongX) in new[] { (Inset, x1, Inset + VaultIn, true), (Inset, x1, z1 - VaultIn, true), (Inset + step, z1 - step * 0.5f, Inset + VaultIn, false), (Inset + step, z1 - step * 0.5f, x1 - VaultIn, false) })
                for (float t = a + (row % 2) * step * 0.5f + step * 0.5f; t < b - step * 0.3f; t += step, n++)
                {
                    if (alongX && z < Inset + 1f && t > dx - 0.75f && t < dx + 0.75f) continue;
                    float size = step * (0.9f + 0.25f * Seeded.Unit(r.seed, VaultGrowth + 10 + n));
                    var at = alongX ? new Vector3(t, y, z) : new Vector3(z, y, t);
                    r.Add(SolidShape.Round, Vertebra, at, new Vector3(size, 0.58f, size), Quaternion.Euler(0f, n * 37f, 0f));
                }
        }
        r.Bones = BoneForm.Fitted;
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(Inset - 0.05f, wall, Inset + 0.1f), w + 0.1f, d - 0.2f, rise, true, 1f, 6);
        KelpCourses(r, Inset - 0.05f, w + 0.1f, Inset + 0.1f, d - 0.2f, rise, 2 + v.age % 2, false, wall);
        GablePlates(r, Inset + w * 0.5f, w * 0.5f - 0.1f, Inset + 0.15f, wall, rise - 0.1f, true, MatBehind);
        GablePlates(r, Inset + w * 0.5f, w * 0.5f - 0.1f, z1 - 0.15f, wall, rise - 0.1f, true, -MatBehind);
        float top = wall + rise + 0.12f, mid = Inset + w * 0.5f, tipZ = z1 - 0.3f, spread = Mathf.Min(1.4f, w * 0.2f);
        foreach (float s in new[] { -1f, 1f })
        {
            var a = new Vector3(mid + s * spread, wall + rise * 0.55f, Inset + 0.05f);
            float half = w * 0.5f + 0.05f, on = rise * Mathf.Sin((1f - spread * 0.55f / half) * Mathf.PI * 0.5f);
            var m = new Vector3(mid + s * spread * 0.55f, wall + on + 0.22f, Inset + d * 0.45f);
            var b = new Vector3(mid + s * 0.12f, top + 0.05f, tipZ);
            KitParts.Beam(r, Rib, a, m, 0.38f);
            KitParts.Beam(r, Rib, m, b, 0.32f);
        }
        KitParts.Post(r, Rib, new Vector3(dx - 0.58f, 0f, Inset - 0.05f), 1.3f, 0.14f);
        KitParts.Post(r, Rib, new Vector3(dx + 0.58f, 0f, Inset - 0.05f), 1.3f, 0.14f);
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(dx - 0.75f, 1.2f, Inset - 0.13f), new Vector3(dx + 0.75f, 1.35f, Inset + 0.03f));
        int pots = 1 + Mathf.FloorToInt(grown * 2.999f);
        for (int k = 0; k < pots; k++)
            KitParts.Tub(r, Vertebra, new Vector3(dx + (door < w * 0.5f ? 1.3f : -1.3f) * (1f + k * 0.55f), 0f, Inset + 0.05f), 0.5f, 0.6f);
        r.Door(dx, 1f, 1.2f, Inset);
        BoneDoors.Store(r, dx, Inset, 1f, 1.2f);
        r.Block(SolidShape.Box, Vertebra, new Vector3(Inset, 0f, Inset), new Vector3(x1, wall, z1));
        r.Block(SolidShape.Prism, Kelp, new Vector3(Inset, wall, Inset), new Vector3(x1, wall + rise, z1));
        r.Shut("a store: half sunk to keep the oil cool, its door 1.2 m high and kept shut");
    }

    const int VaultGrowth = 102;
    const float VaultDrum = 0.78f, VaultIn = 0.15f;


    static void Racks(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, cx = w * 0.5f, high = 2.2f, rail = 1.75f;
        for (float z = 0.4f; z < d - 0.2f; z += 2.8f)
            KitParts.Arch(r, Rib, Vertebra, 0.5f, w - 0.5f, z, 0.15f, 0f, 0.25f, high - 0.25f, 0.15f);
        KitParts.Beam(r, Rib, new Vector3(cx, high + 0.02f, 0.3f), new Vector3(cx, high + 0.02f, d - 0.3f), 0.1f);
        float half = (w - 1f) * 0.5f, railOff = half * Mathf.Sqrt(1f - Mathf.Pow((rail - 0.25f) / (high - 0.25f), 2f));
        foreach (float s in new[] { -1f, 1f })
            KitParts.Beam(r, Rib, new Vector3(cx + s * railOff, rail, 0.3f), new Vector3(cx + s * railOff, rail, d - 0.3f), 0.06f);
        r.Begin(KitPart.Panel, Kelp);
        int n = 0;
        foreach (float s in new[] { -1f, 1f })
            for (float z = 0.6f; z < d - 0.5f; z += RackFrond, n++)
            {
                float u = Seeded.Unit(r.seed, RackGrowth + n);
                if (u < 0.15f) continue;
                float hang = Mathf.Lerp(0.8f, 1.5f, u);
                r.Add(SolidShape.Box, Kelp, new Vector3(cx + s * (railOff + 0.04f), rail - hang * 0.5f, z), new Vector3(0.03f, hang, 0.3f), Quaternion.Euler(s * (u - 0.5f) * 10f, 0f, 0f));
            }
        for (float z = 0.6f; z < d - 0.5f; z += RackFrond * 1.5f, n++)
        {
            float u = Seeded.Unit(r.seed, RackGrowth + n);
            if (u < 0.3f) continue;
            r.Add(SolidShape.Box, Kelp, new Vector3(cx, high - 0.4f * u, z), new Vector3(0.03f, 0.8f * u + 0.2f, 0.32f), Quaternion.identity);
        }
        r.Door(cx, 1f, 1.2f, 0.4f);
        r.Block(SolidShape.Prism, Kelp, new Vector3(0.4f, 0f, 0.3f), new Vector3(w - 0.4f, 2.3f, d - 0.3f));
        r.Shut("trestles in the open, walked between, with no room under them");
    }

    public static readonly KitType[] Fronts =
    {
        KitType.Piece("fence", "rib fence", 4f, 0.4f, RibFence, "short ribs stood in a row along a yard's edge, leaning a little, a rib rail lashed along them; one now and then taken"),
        KitType.Piece("wall", "yard wall", 4f, 0.6f, YardWall, "whole vertebrae laid in two or three courses with their round ends out, one now and then gone from the top"),
        KitType.Piece("line", "drying line", 3.6f, 0.4f, DryingLine, "two rib posts and a rib rail with the catch hung split on it to dry, silver-grey"),
        KitType.Piece("heap", "midden", 2.6f, 1.8f, Midden, "a low heap of grey shingle and spent bone behind the houses, a rib or two lying on it"),
        KitType.Piece("kerb", "quay kerb", 4f, 0.45f, QuayKerb, "a single course of whole vertebrae laid end to end along a quay's or a fill's edge by the water, one now and then gone"),
        KitType.Piece("plant", "rye tuft", 0.6f, 0.6f, RyeTuft, "beach rye, the island's own grass (Natures: whalefall), a tuft of thin straw blades knee to waist high, planted by a door"),
        KitType.Piece("plant", "rye pot", 0.6f, 0.6f, RyePot, "beach rye growing from the hollow of a vertebra stood on end, by a door"),
        KitType.Piece("plant", "sea kale", 0.9f, 0.9f, SeaKale, "sea kale, the island's own greens (Natures: whalefall), a low clump of broad leaves knee high, grown in rows in a farmstead's garden patch beside the beach rye"),
        KitType.Piece("rack", "kelp rack", 5.6f, 1.6f, KelpRack, "a short trestle of rib arches with a rib ridge and rails, hung with kelp: kelp racks hang everywhere"),
    };

    const int FrontGrowth = 140;

    static void RibFence(KitRecipe r)
    {
        float high = Mathf.Lerp(1f, 1.4f, Seeded.Unit(r.seed, FrontGrowth)), z = r.depth * 0.5f;
        r.Begin(KitPart.Post, Rib);
        int n = Mathf.Max(2, Mathf.RoundToInt(r.frontage / FencePostsApart));
        for (int i = 0; i <= n; i++)
        {
            float u = Seeded.Unit(r.seed, FrontGrowth + 1 + i);
            if (i > 0 && i < n && u < 0.1f) continue;
            float x = Mathf.Lerp(0.1f, r.frontage - 0.1f, i / (float)n), h = high * Mathf.Lerp(0.85f, 1.1f, u);
            r.Add(SolidShape.Box, Rib, new Vector3(x, h * 0.5f, z), new Vector3(0.09f, h, 0.09f), Quaternion.Euler((u - 0.5f) * 8f, 0f, (u - 0.5f) * 10f));
        }
        KitParts.Beam(r, Rib, new Vector3(0.05f, high * 0.72f, z - 0.07f), new Vector3(r.frontage - 0.05f, high * 0.72f, z - 0.07f), 0.06f);
    }

    public const float WallBody = 0.65f, WallGap = 0.06f, WallSpineShare = 0.4f, FencePostsApart = 1.3f;

    static void YardWall(KitRecipe r)
    {
        r.Begin(KitPart.Wall, Vertebra);
        int k = 0, courses = 2 + (Seeded.Unit(r.seed, FrontGrowth + 19) < 0.5f ? 1 : 0);
        float y = 0f, mid = r.depth * 0.5f;
        var spines = new System.Collections.Generic.List<Vector3>();
        for (int course = 0; course < courses; course++)
        {
            float x = 0.02f + (course % 2) * 0.16f, tallest = 0f;
            while (x < r.frontage - 0.2f)
            {
                float u = Seeded.Unit(r.seed, FrontGrowth + 20 + k++), dia = Mathf.Lerp(0.24f, 0.36f, u);
                if (course == courses - 1 && u < 0.12f) { x += dia + 0.03f; continue; }
                float body = dia * WallBody * Mathf.Lerp(0.85f, 1.15f, Seeded.Unit(r.seed, FrontGrowth + 400 + k));
                r.Bones = BoneForm.AlongZ;
                r.Add(SolidShape.Box, Vertebra, new Vector3(x + dia * 0.5f, y + dia * 0.5f, mid), new Vector3(dia, dia, body), Quaternion.Euler(0f, (u - 0.5f) * 16f, (u - 0.5f) * 20f));
                if (course == courses - 1 && Seeded.Unit(r.seed, FrontGrowth + 500 + k) < WallSpineShare) spines.Add(new Vector3(x + dia * 0.5f, y + dia, dia));
                x += dia + WallGap;
                tallest = Mathf.Max(tallest, dia);
            }
            y += tallest * 0.9f;
        }
        r.Bones = BoneForm.Plain;
        foreach (var sp in spines)
            r.Add(SolidShape.Pyramid, Vertebra, new Vector3(sp.x, sp.y + sp.z * 0.2f - 0.02f, mid), new Vector3(sp.z * 0.22f, sp.z * 0.45f, r.depth * 0.5f), Quaternion.Euler(0f, 0f, (sp.x * 37f % 1f - 0.5f) * 30f));
        r.Bones = BoneForm.Fitted;
    }

    static void SeaKale(KitRecipe r)
    {
        r.Begin(KitPart.Panel, Kelp);
        int n = 5 + Mathf.FloorToInt(Seeded.Unit(r.seed, FrontGrowth + 160) * 4f);
        float high = Mathf.Lerp(0.35f, 0.55f, Seeded.Unit(r.seed, FrontGrowth + 161));
        var foot = new Vector3(r.frontage * 0.5f, 0f, r.depth * 0.5f);
        for (int i = 0; i < n; i++)
        {
            float a = (i + Seeded.Unit(r.seed, FrontGrowth + 170 + i) * 0.6f) * 360f / n, lean = Mathf.Lerp(35f, 60f, Seeded.Unit(r.seed, FrontGrowth + 190 + i));
            float leaf = Mathf.Lerp(0.28f, 0.42f, Seeded.Unit(r.seed, FrontGrowth + 210 + i));
            var turn = Quaternion.Euler(0f, a, 0f) * Quaternion.Euler(lean, 0f, 0f);
            r.Add(SolidShape.Box, Kelp, foot + turn * new Vector3(0f, leaf * 0.5f, 0f), new Vector3(leaf * 0.7f, leaf, 0.02f), turn);
        }
        r.Add(SolidShape.Box, Kelp, foot + new Vector3(0f, high * 0.5f, 0f), new Vector3(0.12f, high, 0.12f), Quaternion.identity);
    }

    static void RyeTuft(KitRecipe r) => RyeBlades(r, 0f, Mathf.Lerp(0.4f, 0.9f, Seeded.Unit(r.seed, FrontGrowth + 90)));

    static void RyeBlades(KitRecipe r, float y, float high)
    {
        r.Begin(KitPart.Panel, Rye);
        int n = 6 + Mathf.FloorToInt(Seeded.Unit(r.seed, FrontGrowth + 91) * 5f);
        for (int i = 0; i < n; i++)
        {
            float a = Seeded.Unit(r.seed, FrontGrowth + 100 + i) * 360f, lean = Seeded.Unit(r.seed, FrontGrowth + 120 + i), h = high * Mathf.Lerp(0.6f, 1f, Seeded.Unit(r.seed, FrontGrowth + 140 + i));
            var turn = Quaternion.Euler(0f, a, 0f) * Quaternion.Euler(10f + lean * 22f, 0f, 0f);
            var foot = new Vector3(r.frontage * 0.5f, y, r.depth * 0.5f) + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0f, lean * 0.12f);
            r.Add(SolidShape.Pyramid, Rye, foot + turn * new Vector3(0f, h * 0.5f, 0f), new Vector3(0.05f, h, 0.03f), turn);
        }
    }

    static void RyePot(KitRecipe r)
    {
        r.Begin(KitPart.Tub, Vertebra);
        r.Bones = BoneForm.AlongY;
        r.Add(SolidShape.Box, Vertebra, new Vector3(r.frontage * 0.5f, 0.2f, r.depth * 0.5f), new Vector3(0.45f, 0.4f, 0.45f), Quaternion.identity);
        r.Bones = BoneForm.Fitted;
        RyeBlades(r, 0.38f, Mathf.Lerp(0.35f, 0.6f, Seeded.Unit(r.seed, FrontGrowth + 92)));
    }

    static void QuayKerb(KitRecipe r)
    {
        r.Begin(KitPart.Wall, Vertebra);
        r.Bones = BoneForm.AlongX;
        float x = 0.05f;
        int k = 0;
        while (x < r.frontage - 0.25f)
        {
            float u = Seeded.Unit(r.seed, FrontGrowth + 80 + k++), len = Mathf.Lerp(0.4f, 0.6f, u), dia = Mathf.Lerp(0.3f, 0.4f, u);
            len = Mathf.Min(len, r.frontage - x);
            if (u >= 0.06f) r.Add(SolidShape.Box, Vertebra, new Vector3(x + len * 0.5f, dia * 0.5f, r.depth * 0.5f), new Vector3(len, dia, Mathf.Min(r.depth, dia)), Quaternion.Euler(0f, (u - 0.5f) * 12f, 0f));
            x += len + 0.05f;
        }
        r.Bones = BoneForm.Fitted;
    }

    static void DryingLine(KitRecipe r)
    {
        float z = r.depth * 0.5f, high = 1.85f;
        r.Begin(KitPart.Post, Rib);
        foreach (float x in new[] { 0.15f, r.frontage - 0.15f })
            r.Add(SolidShape.Box, Rib, new Vector3(x, high * 0.5f + 0.05f, z), new Vector3(0.1f, high + 0.1f, 0.1f), Quaternion.identity);
        KitParts.Beam(r, Rib, new Vector3(0.1f, high, z), new Vector3(r.frontage - 0.1f, high, z), 0.06f);
        int fish = Mathf.FloorToInt((r.frontage - 0.6f) / LandingFishApart * Mathf.Lerp(0.5f, 1f, Seeded.Unit(r.seed, FrontGrowth + 60)));
        HungCatch(r, 0.3f, r.frontage - 0.3f, high, z, fish);
    }

    static void Midden(KitRecipe r)
    {
        float u = Seeded.Unit(r.seed, FrontGrowth + 70), high = Mathf.Lerp(0.5f, 0.85f, u);
        r.Begin(KitPart.Footing, Shingle);
        r.Add(SolidShape.Dome, Shingle, new Vector3(r.frontage * 0.5f, high * 0.5f, r.depth * 0.5f), new Vector3(r.frontage - 0.2f, high, r.depth - 0.2f), Quaternion.Euler(0f, u * 40f, 0f));
        r.Begin(KitPart.Beam, Rib);
        r.Add(SolidShape.Box, Rib, new Vector3(r.frontage * 0.45f, high * 0.8f, r.depth * 0.5f), new Vector3(r.frontage * 0.7f, 0.1f, 0.1f), Quaternion.Euler(0f, 25f + u * 60f, 12f));
        r.Begin(KitPart.Footing, Vertebra);
        r.Add(SolidShape.Box, Vertebra, new Vector3(r.frontage * 0.7f, high * 0.55f, r.depth * 0.35f), new Vector3(0.35f, 0.3f, 0.35f), Quaternion.Euler(70f, u * 90f, 0f));
    }

    static void KelpRack(KitRecipe r)
    {
        float d = r.depth, high = 2.1f, rail = 1.7f, cz = d * 0.5f;
        for (float x = 0.3f; x < r.frontage; x += 2.6f)
            KitParts.Arch(r, Rib, Vertebra, 0.2f, d - 0.2f, x, 0.15f, 0f, 0.25f, high - 0.25f, 0.14f, alongX: false);
        KitParts.Beam(r, Rib, new Vector3(0.2f, high + 0.02f, cz), new Vector3(r.frontage - 0.2f, high + 0.02f, cz), 0.1f);
        float half = (d - 0.4f) * 0.5f, railOff = half * Mathf.Sqrt(1f - Mathf.Pow((rail - 0.25f) / (high - 0.25f), 2f));
        foreach (float s in new[] { -1f, 1f })
            KitParts.Beam(r, Rib, new Vector3(0.2f, rail, cz + s * railOff), new Vector3(r.frontage - 0.2f, rail, cz + s * railOff), 0.06f);
        r.Begin(KitPart.Panel, Kelp);
        int n = 0;
        foreach (float s in new[] { -1f, 1f })
            for (float x = 0.4f; x < r.frontage - 0.3f; x += RackFrond, n++)
            {
                float u = Seeded.Unit(r.seed, RackGrowth + n);
                if (u < 0.15f) continue;
                float hang = Mathf.Lerp(0.7f, 1.3f, u);
                r.Add(SolidShape.Box, Kelp, new Vector3(x, rail - hang * 0.5f, cz + s * (railOff + 0.04f)), new Vector3(0.3f, hang, 0.03f), Quaternion.Euler(0f, 0f, s * (u - 0.5f) * 10f));
            }
    }

    const int RackGrowth = 104;
    const float RackFrond = 0.42f;


    static void KelpHut(KitRecipe r)
    {
        var v = r.variant;
        bool pair = v.extra == 1 && HutFits(PairOfHuts, r.frontage, r.depth);
        float grown = Seeded.Unit(r.seed, HutGrowth), high = v.tall == 1 ? 2.8f : 2.4f;
        float deepest = (r.depth - 1.6f) * 0.5f - 0.2f;
        if (!pair)
        {
            float most = Mathf.Min(r.frontage * 0.5f - Inset - 0.1f, deepest), reach = most * Mathf.Lerp(HutSmallest, 1f, grown);
            float cx = r.frontage * 0.5f + (v.door - 1) * (r.frontage * 0.5f - Inset - 0.1f - reach), cz = r.depth - Inset - most - 0.1f;
            float faceAt = HutBody(r, cx, cz, reach, high, 1 + v.age % 3, r.seed);
            float pz = Mathf.Max(Inset + 0.15f, faceAt - PorchDeep);
            HutPorch(r, cx - PorchHalf, cx + PorchHalf, pz, faceAt, PorchMat);
            if (v.extra == 1)
            {
                r.Begin(KitPart.Panel, Rye);
                r.Box(Rye, new Vector3(cx - 0.62f, 0.5f, pz - 0.02f), new Vector3(cx - 0.3f, 1.6f, pz + 0.02f));
            }
            r.Door(cx, 0.9f, HutDoorHigh, Inset);
            r.Block(SolidShape.Cone, Kelp, new Vector3(cx - reach, 0f, cz - reach), new Vector3(cx + reach, high + HutApexOver, cz + reach));
            return;
        }
        float room = r.frontage - Inset * 2f - PairApart, mostPair = Mathf.Min(room * 0.25f - 0.1f, deepest);
        float reachA = mostPair * Mathf.Lerp(PairSmallest, 1f, grown), reachB = mostPair * Mathf.Lerp(PairSmallest, 1f, Seeded.Unit(r.seed, HutGrowth + 1));
        float highB = high + (Seeded.Unit(r.seed, HutGrowth + 2) < 0.5f ? -0.2f : 0.2f);
        float cxA = Inset + 0.1f + reachA, cxB = r.frontage - Inset - 0.1f - reachB;
        float back = r.depth - Inset - 0.1f, czA = back - mostPair, czB = back - mostPair - (mostPair - reachB) * Seeded.Unit(r.seed, HutGrowth + 3);
        float faceA = HutBody(r, cxA, czA, reachA, high, 1 + v.age % 3, r.seed), faceB = HutBody(r, cxB, czB, reachB, highB, 1 + (v.age + 1) % 3, r.seed + 1);
        float face = Mathf.Min(faceA, faceB), porchZ = Mathf.Max(Inset + 0.15f, face - PorchDeep);
        HutPorch(r, cxA - PorchHalf, cxA + PorchHalf, porchZ, face, 0f);
        HutPorch(r, cxB - PorchHalf, cxB + PorchHalf, porchZ, face, 0f);
        KitParts.Panel(r, Kelp, new Vector3(cxA - 0.85f, PorchHigh + 0.02f, porchZ - 0.1f), new Vector3(cxB + 0.85f, PorchHigh + 0.12f, face));
        MatFringe(r, cxA - 0.85f, cxB + 0.85f, porchZ - 0.1f, PorchHigh + 0.02f, r.seed);
        foreach (var (cx, f) in new[] { (cxA, faceA), (cxB, faceB) })
            if (f > face + 0.05f) KitParts.Panel(r, Kelp, new Vector3(cx - 0.55f, PorchHigh + 0.02f, face), new Vector3(cx + 0.55f, PorchHigh + 0.14f, f));
        if (v.door != 1)
        {
            r.Begin(KitPart.Panel, Rye);
            float x = v.door == 0 ? cxA + 0.9f : cxB - 0.9f;
            r.Box(Rye, new Vector3(x - 0.16f, 0.5f, porchZ - 0.02f), new Vector3(x + 0.16f, 1.6f, porchZ + 0.02f));
        }
        r.Door(cxA, 0.9f, HutDoorHigh, Inset);
        r.Door(cxB, 0.9f, HutDoorHigh, Inset);
        r.Block(SolidShape.Cone, Kelp, new Vector3(cxA - reachA, 0f, Mathf.Min(czA - reachA, czB - reachB)), new Vector3(cxB + reachB, Mathf.Max(high, highB) + HutApexOver, back));
    }

    public const int SingleHut = 0, PairOfHuts = 1;

    public static bool HutFits(int blueprint, float frontage, float depth) =>
        blueprint % 2 == SingleHut || frontage - Inset * 2f >= PairNarrowest;

    static float HutBody(KitRecipe r, float cx, float cz, float reach, float high, int layers, int seed)
    {
        float apex = high + HutApexOver;
        r.Begin(KitPart.Footing, Vertebra);
        for (int i = 0; i < HutStones; i++)
        {
            float a = -Mathf.PI * 0.5f + Mathf.PI * 2f * (i + 0.5f) / HutStones, ring = reach - 0.2f;
            if (Mathf.Min(i + 0.5f, HutStones - i - 0.5f) * Mathf.PI * 2f * ring / HutStones < HutGapHalf + 0.1f) continue;
            float size = 0.34f + 0.08f * Seeded.Unit(seed, HutGrowth + 10 + i);
            r.Add(SolidShape.Round, Vertebra, new Vector3(cx + Mathf.Cos(a) * ring, size * 0.4f, cz + Mathf.Sin(a) * ring), new Vector3(size, size * 0.8f, size), Quaternion.Euler(0f, a * Mathf.Rad2Deg, 0f));
        }
        var top = new Vector3(cx, apex - HutRibsUnder, cz);
        for (int i = 0; i < HutRibs; i++)
        {
            float a = Mathf.PI * 2f * i / HutRibs;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var foot = new Vector3(cx, 0.2f, cz) + way * (reach - HutLining - 0.05f);
            var bend = new Vector3(cx, HutShoulder, cz) + way * (HeapReach(reach, apex, HutShoulder) - HutLining);
            HutRib(r, foot, bend, 0.14f, HutRibWaist);
            HutRib(r, bend, top + (top - bend).normalized * RibTipsOver, 0.12f, RibTipShare);
        }
        float faceAt = cz - reach + DoorInFromFoot;
        float pointFrom = HutShoulder + HutPointAbove;
        HeapRing(r, cx, cz, reach, apex, 0f, HutDoorHigh + Lintel, 0f, HutBands);
        HeapRing(r, cx, cz, reach, apex, HutDoorHigh + Lintel, pointFrom, 0f, 1);
        for (int k = 0; k < layers; k++)
        {
            float from = HutShoulder * (HeapLayerFrom + HeapLayerApart * k);
            HeapRing(r, cx, cz, reach, apex, from, from + HutCourseHigh, HutCourseOut, 1);
        }
        r.Begin(KitPart.Panel, Kelp);
        float wide = HeapReach(reach, apex, pointFrom) * 2f + 0.1f;
        r.Add(SolidShape.Cone, Kelp, new Vector3(cx, (pointFrom + apex) * 0.5f, cz), new Vector3(wide, apex - pointFrom, wide), Quaternion.identity);
        float hole = Mathf.Min(HoleDeep, apex - pointFrom), holeWide = wide * hole / (apex - pointFrom) + HoleOut * 2f;
        r.Glow(SolidShape.Cone, CityLooks.SmokeHole, new Vector3(cx, apex - hole * 0.5f + HoleOut, cz), new Vector3(holeWide, hole, holeWide), Quaternion.identity);
        float head = HeapReach(reach, apex, KitRecipe.HeadRoom + 0.05f) - HutLining - 0.08f;
        float across = Mathf.Max(0.3f, Mathf.Min(head, reach - HutStonesIn) / Mathf.Sqrt(2f) - KitRecipe.Body);
        InnerFloor(r, cx - reach * 0.7f, cz - reach * 0.7f, cx + reach * 0.7f, cz + reach * 0.7f);
        r.Room(new Vector3(cx - across, FloorTop, cz - across), new Vector3(cx + across, FloorTop + KitRecipe.HeadRoom, cz + across));
        Entry(r, cx, faceAt + 0.12f, 0.9f, HutDoorHigh, cz - across);
        return faceAt;
    }

    static void HutRib(KitRecipe r, Vector3 from, Vector3 to, float thick, float tip)
    {
        r.Begin(KitPart.Beam, Rib);
        var d = to - from;
        r.Add(SolidShape.Round, Rib, (from + to) * 0.5f, new Vector3(thick, d.magnitude, thick), Quaternion.FromToRotation(Vector3.up, d.normalized), 0, tip);
    }

    static float HeapReach(float reach, float apex, float y)
    {
        float foot = reach * HutFootIn, shoulder = Mathf.Min(foot, HutShoulderReach);
        if (y <= HutShoulder)
        {
            float t = Mathf.Max(0f, y) / HutShoulder;
            return foot - (foot - shoulder) * t * t;
        }
        float u = Mathf.Clamp01((y - HutShoulder) / Mathf.Max(0.1f, apex - HutShoulder));
        return shoulder * (1f - u) * (1f + HutBelly * u);
    }

    static void HeapRing(KitRecipe r, float cx, float cz, float reach, float apex, float from, float to, float out_, int bands)
    {
        r.Begin(KitPart.Panel, Kelp);
        for (int b = 0; b < bands; b++)
        {
            float y0 = from + (to - from) * b / bands, y1 = from + (to - from) * (b + 1) / bands;
            float r0 = HeapReach(reach, apex, y0) - HeapThick + out_, r1 = HeapReach(reach, apex, y1) - HeapThick + out_, rm = (r0 + r1) * 0.5f;
            float slope = Mathf.Atan2(r0 - r1, y1 - y0) * Mathf.Rad2Deg, len = Mathf.Sqrt((r0 - r1) * (r0 - r1) + (y1 - y0) * (y1 - y0)) + 0.08f;
            float arc = Mathf.PI * 2f * rm / HutSectors;
            for (int i = 0; i < HutSectors; i++)
            {
                float fromDoor = Mathf.Min(i, HutSectors - 1 - i) * arc;
                if (y0 < HutDoorHigh + Lintel && fromDoor < HutGapHalf) continue;
                float a = -Mathf.PI * 0.5f + Mathf.PI * 2f * (i + 0.5f) / HutSectors;
                var at = new Vector3(cx + Mathf.Cos(a) * rm, (y0 + y1) * 0.5f, cz + Mathf.Sin(a) * rm);
                var turn = Quaternion.Euler(0f, 90f - a * Mathf.Rad2Deg, 0f) * Quaternion.Euler(-slope, 0f, 0f);
                r.Add(SolidShape.Box, Kelp, at, new Vector3(arc * HeapOverlap, len, HeapThick * 2f), turn);
            }
        }
    }

    const int HutSectors = 12, HutBands = 2, HutStones = 9;
    const float HutStonesIn = 0.34f;
    public const float HoleDeep = 0.35f, HoleOut = 0.03f;
    const float PorchHigh = 2.05f, PorchHalf = 0.75f;
    const float HeapThick = 0.06f, HeapOverlap = 1.08f, HutShoulder = 1.95f, HutShoulderReach = 1.27f, HutBelly = 0.3f, HutPointAbove = 0.45f, HutApexOver = 0.9f, HutRibsUnder = 0.3f, HutCourseHigh = 0.45f, HutFootIn = 0.93f, HutCourseOut = 0.05f, HutRibWaist = 0.85f, RibTipShare = 0.6f, HutLining = 0.17f, HutGapHalf = 0.5f;

    static void HutPorch(KitRecipe r, float x0, float x1, float z0, float z1, float mat)
    {
        float mid = (x0 + x1) * 0.5f;
        KitParts.Arch(r, Rib, Vertebra, x0, x1, z0, 0.15f, 0f, 0.3f, PorchHigh - 0.3f, 0.12f);
        KitParts.Arch(r, Rib, Vertebra, x0, x1, z1, 0.15f, 0f, 0.3f, PorchHigh - 0.3f, 0.12f);
        if (mat <= 0f) return;
        r.Begin(KitPart.Panel, Kelp);
        float crown = PorchHigh + PorchHump, drop = crown - PorchMatFoot, half = mat + 0.02f, len = Mathf.Sqrt(half * half + drop * drop) + 0.06f;
        float tilt = Mathf.Atan2(drop, half) * Mathf.Rad2Deg;
        for (int side = -1; side <= 1; side += 2)
            r.Add(SolidShape.Box, Kelp, new Vector3(mid + side * half * 0.5f, (crown + PorchMatFoot) * 0.5f, (z0 - 0.1f + z1) * 0.5f), new Vector3(len, 0.1f, z1 - z0 + 0.1f), Quaternion.Euler(0f, 0f, -side * tilt));
    }

    const float PorchHump = 0.22f, PorchMatFoot = 1.6f;

    static void MatFringe(KitRecipe r, float x0, float x1, float z, float under, int seed)
    {
        r.Begin(KitPart.Panel, Kelp);
        int n = Mathf.Max(2, Mathf.RoundToInt((x1 - x0) / FringeWide));
        float each = (x1 - x0) / n;
        for (int i = 0; i < n; i++)
        {
            float hang = FringeShortest + (FringeLongest - FringeShortest) * Seeded.Unit(seed, HutGrowth + 40 + i);
            r.Box(Kelp, new Vector3(x0 + i * each, under - hang, z - 0.03f), new Vector3(x0 + (i + 1) * each - 0.03f, under + 0.04f, z + 0.03f));
        }
    }

    const float FringeWide = 0.35f, FringeShortest = 0.08f, FringeLongest = 0.22f;

    public static readonly string[] HouseCandidates = { "low end-on", "tall end-on", "side-on", "loft", "double", "lean-to", "pair end to end", "half dug" };
    public static readonly string[] HutCandidates = { "single", "pair sharing a porch", "store heap behind", "half dug" };

    public static readonly string[] HouseCandidateLines =
    {
        "the guide: a low house of two arches with its roof laid to the ground and screens at the ends",
        "the guide: three arches for a taller one (3.6 m against 3 m)",
        "needs a new line: where a plot is wide and shallow the house lies along its street, its door in the long side under the kelp lifted on a short rib",
        "needs a new line: a house of a household that keeps its stores dry stands taller over a loft floor of rib slats, with a ladder to a door in its gable",
        "needs a new line: two households build their two rows of ribs side by side and share the middle row, one roof humped twice",
        "needs a new line: a lean-to of half ribs against one side of the house, kelp laid down to the ground over them, for nets and oil",
        "needs a new line: a long house is built as two short ones in a row, the gap between them roofed with a kelp mat on two short ribs",
        "against the guide's 'nothing is dug in': a house half sunk in the bone sand, only its upper ribs standing, steps of vertebrae down to its door",
    };

    public static readonly string[] HutCandidateLines =
    {
        "the guide: a round hut, six short ribs leaning together on a ring of vertebrae, kelp heaped over them to a point, a low porch of two little rib arches",
        "needs a new line: two huts side by side share one porch between their doors",
        "needs a new line: a smaller heap of kelp over ribs joined to the back of the hut keeps the household's stores",
        "against the guide's 'nothing is dug in': a hut half dug into the sand, only its point and its porch standing",
    };

    public static string[] Candidates(string type) => type == "kelp hut" ? HutCandidates : HouseCandidates;

    public static string CandidateLine(string type, int k) => type == "kelp hut" ? HutCandidateLines[k] : HouseCandidateLines[k];

    public static KitRecipe Candidate(string type, int k, int seed)
    {
        bool hut = type == "kelp hut";
        float frontage = hut ? (k == 1 ? 8f : 4f) : (k == 4 ? 7.6f : k == 2 ? 9f : 5f), depth = hut ? 6f : (k == 2 ? 5f : 9f);
        var r = new KitRecipe(Id, type + ": " + (hut ? HutCandidates[k] : HouseCandidates[k]), hut ? BuildingRole.PoorHouse : BuildingRole.House, false, frontage, depth, seed, new KitVariant(0));
        if (hut) HutCandidate(r, k);
        else HouseCandidate(r, k);
        return r;
    }

    static void Hump(KitRecipe r, float x0, float z0, float w, float d, float rise, int ribs, float door, float sunk = 0f, float under = UnderKelp, bool entered = false)
    {
        float front = z0 + EndArchIn, back = z0 + d - EndArchIn, spring = 0.4f - sunk, crown = rise - 0.4f, member = 0.28f;
        float ax0 = x0 + 0.3f, ax1 = x0 + w - 0.3f;
        for (int i = 0; i < ribs; i++)
        {
            float z = front + (back - front) * i / (ribs - 1);
            bool end = i == 0 || i == ribs - 1;
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x0, -sunk, z - 0.3f), new Vector3(x0 + 0.6f, spring, z + 0.3f));
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x0 + w - 0.6f, -sunk, z - 0.3f), new Vector3(x0 + w, spring, z + 0.3f));
            KitParts.Arch(r, Rib, null, ax0 + (end ? 0f : under), ax1 - (end ? 0f : under), z, 0.3f, spring, 0f, crown - (end ? 0f : under), member);
        }
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(x0 + 0.05f, -sunk, front + 0.05f), w - 0.1f, back - front - 0.1f, rise + 0.2f, true, 1f, 6);
        float inner = (ax1 - ax0) * 0.5f - member * 0.5f;
        if (sunk <= 0f)
        {
            EndPlates(r, x0 + w * 0.5f, inner, front + 0.2f, spring, crown, door, -1f, entered ? (w - 0.1f) * 0.5f : 0f, entered ? rise + 0.2f : 0f);
            if (!float.IsNaN(door) && !entered) Doorway(r, door, front + 0.2f, 0.9f, 1.9f);
            if (!float.IsNaN(door) && entered)
            {
                float roomFront = front + 0.2f + MatBehind + 0.02f + BoneDoors.Folded + KitRecipe.Body, roomBack = back - 0.2f - MatBehind - 0.04f - KitRecipe.Body, mid = x0 + w * 0.5f;
                InnerFloor(r, ax0 + 0.1f, front + 0.25f, ax1 - 0.1f, back - 0.25f);
                Entry(r, door, front + 0.2f, 0.9f, 1.9f, roomFront);
                float under0 = UnderTheArches(w, rise, ax1 - ax0, spring, crown, member, ribs > 2, under), wide = UnderTheArches(w, rise, ax1 - ax0, spring, crown, member, false);
                RoomsUnder(r, mid, roomFront, roomBack, under0, ribs > 2 ? wide : under0, (front + back) * 0.5f, member);
            }
        }
        else EndPlates(r, x0 + w * 0.5f, inner, front + 0.2f, spring, crown, float.NaN);
        EndPlates(r, x0 + w * 0.5f, inner, back - 0.2f, spring, crown, float.NaN, 1f, entered ? (w - 0.1f) * 0.5f : 0f, entered ? rise + 0.2f : 0f);
    }

    static void HouseCandidate(KitRecipe r, int k)
    {
        float w = r.frontage - Inset * 2f, mid = r.frontage * 0.5f;
        switch (k)
        {
            case 0:
                Hump(r, Inset + 0.25f, Inset, w - 0.5f, 6.2f, 3f, 2, mid);
                break;
            case 1:
                Hump(r, Inset, Inset, w, 8.4f, 3.6f, 3, mid);
                break;
            case 2:
            {
                float len = r.frontage - Inset * 2f, deep = r.depth - Inset * 2f, rise = 3f;
                for (int i = 0; i < 3; i++)
                {
                    float x = Inset + EndArchIn + (len - EndArchIn * 2f) * i / 2f;
                    KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x - 0.3f, 0f, Inset), new Vector3(x + 0.3f, 0.4f, Inset + 0.6f));
                    KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x - 0.3f, 0f, Inset + deep - 0.6f), new Vector3(x + 0.3f, 0.4f, Inset + deep));
                    KitParts.Arch(r, Rib, null, Inset + 0.3f, Inset + deep - 0.3f, x, 0.3f, 0.4f, 0f, rise - 0.4f - (i == 1 ? UnderKelp : 0f), 0.28f, false);
                }
                KitParts.ShingleRoof(r, Kelp, null, new Vector3(Inset + EndArchIn, 0f, Inset + 0.05f), len - EndArchIn * 2f, deep - 0.1f, rise + 0.2f, false, 1f, 6);
                KitParts.Screen(r, null, Baleen, new Vector3(Inset + 0.25f, 0f, Inset + 0.6f), false, deep - 1.2f, 2.2f, 8, 1, 0.08f);
                KitParts.Screen(r, null, Baleen, new Vector3(Inset + len - 0.35f, 0f, Inset + 0.6f), false, deep - 1.2f, 2.2f, 8, 1, 0.08f);
                KitParts.Arch(r, Rib, Vertebra, mid - 0.75f, mid + 0.75f, Inset + 0.15f, 0.2f, 0f, 0.3f, 1.9f, 0.16f);
                KitParts.ShingleRoof(r, Kelp, null, new Vector3(mid - 0.85f, 0f, Inset + 0.1f), 1.7f, 1.6f, 2.4f, true, 1f, 4);
                Doorway(r, mid, Inset + 0.35f, 0.9f, 1.9f);
                break;
            }
            case 3:
            {
                Hump(r, Inset, Inset, w, 8.4f, 4.8f, 3, mid);
                float z = Inset + EndArchIn + 0.2f;
                KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(mid - 0.4f, 2.6f, z - 0.1f), new Vector3(mid + 0.4f, 3.6f, z - 0.06f));
                KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(mid - 0.6f, 2.45f, z - 0.2f), new Vector3(mid + 0.6f, 2.6f, z - 0.06f));
                KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(mid - 0.6f, 3.6f, z - 0.2f), new Vector3(mid + 0.6f, 3.72f, z - 0.06f));
                for (int s = -1; s <= 1; s += 2)
                    KitParts.Beam(r, Rib, new Vector3(mid + s * 0.3f, 0f, z - 1.1f), new Vector3(mid + s * 0.3f, 2.6f, z - 0.15f), 0.08f);
                for (float y = 0.4f; y < 2.5f; y += 0.4f)
                {
                    float t = y / 2.6f;
                    KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(mid - 0.3f, y, Mathf.Lerp(z - 1.1f, z - 0.15f, t) - 0.03f), new Vector3(mid + 0.3f, y + 0.05f, Mathf.Lerp(z - 1.1f, z - 0.15f, t) + 0.03f));
                }
                break;
            }
            case 4:
            {
                float half = (w + 0.6f) * 0.5f;
                Hump(r, Inset, Inset, half, 7.6f, 3.2f, 2, Inset + half * 0.5f);
                Hump(r, Inset + half - 0.6f, Inset, half, 7.6f, 3.2f, 2, Inset + half * 1.5f - 0.6f);
                break;
            }
            case 5:
            {
                float body = w - 1.6f;
                Hump(r, Inset, Inset, body, 6.8f, 3f, 2, Inset + body * 0.5f);
                float x0 = Inset + body - 0.4f, x1 = Inset + w;
                for (float z = Inset + 0.6f; z < Inset + 6.5f; z += 2.8f)
                {
                    KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x1 - 0.4f, 0f, z - 0.2f), new Vector3(x1, 0.3f, z + 0.2f));
                    KitParts.Beam(r, Rib, new Vector3(x1 - 0.2f, 0.3f, z), new Vector3(x0, 2.3f, z), 0.12f);
                }
                float run = x1 - x0, fall = 2.3f, len = Mathf.Sqrt(run * run + fall * fall), angle = Mathf.Atan2(fall, run) * Mathf.Rad2Deg;
                r.Begin(KitPart.ShingleRoof, Kelp);
                r.Add(SolidShape.Box, Kelp, new Vector3((x0 + x1) * 0.5f, fall * 0.5f + 0.1f, Inset + 3.5f), new Vector3(len, 0.1f, 6.6f), Quaternion.Euler(0f, 0f, -angle));
                KitParts.Screen(r, null, Baleen, new Vector3(x0 + 0.2f, 0f, Inset + 0.4f), true, run - 0.5f, 1.2f, 4, 1, 0.08f);
                break;
            }
            case 6:
            {
                Hump(r, Inset + 0.2f, Inset, w - 0.4f, 3.8f, 2.9f, 2, mid);
                Hump(r, Inset + 0.2f, Inset + 4.8f, w - 0.4f, 3.6f, 2.9f, 2, float.NaN);
                KitParts.Arch(r, Rib, Vertebra, Inset + 0.9f, Inset + w - 0.9f, Inset + 4.3f, 0.15f, 0f, 0.3f, 1.8f, 0.12f);
                KitParts.Panel(r, Kelp, new Vector3(Inset + 0.7f, 2.05f, Inset + 3.6f), new Vector3(Inset + w - 0.7f, 2.2f, Inset + 5f));
                break;
            }
            default:
            {
                Hump(r, Inset, Inset + 0.8f, w, 6.8f, 3f, 2, mid, 1f);
                for (int s = 0; s < 3; s++)
                    KitBuildings.Slab(r, KitPart.Stair, Vertebra, new Vector3(mid - 0.5f, -0.3f * s, Inset + 0.1f + 0.35f * s), new Vector3(mid + 0.5f, -0.3f * s + 0.05f, Inset + 0.45f + 0.35f * s));
                KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(mid - 0.45f, 0f, Inset + 1.02f), new Vector3(mid + 0.45f, 0.9f, Inset + 1.06f));
                KitParts.Arch(r, Rib, null, mid - 0.6f, mid + 0.6f, Inset + 1f, 0.15f, 0f, 0f, 1.1f, 0.12f);
                break;
            }
        }
        r.Door(mid, 0.9f, 1.9f, Inset);
        r.Block(SolidShape.Prism, Kelp, new Vector3(Inset, 0f, Inset), new Vector3(r.frontage - Inset, 3f, r.depth - Inset));
    }

    static void HutCandidate(KitRecipe r, int k)
    {
        if (k == 1)
        {
            HutAt(r, 2f, 3.8f, 1.7f, 2.4f, 0f, false);
            HutAt(r, r.frontage - 2f, 3.8f, 1.7f, 2.4f, 0f, false);
            float mid = r.frontage * 0.5f;
            KitParts.Arch(r, Rib, Vertebra, mid - 1.6f, mid + 1.6f, Inset + 0.3f, 0.15f, 0f, 0.3f, 1.4f, 0.12f);
            KitParts.Arch(r, Rib, Vertebra, mid - 1.6f, mid + 1.6f, Inset + 1.8f, 0.15f, 0f, 0.3f, 1.4f, 0.12f);
            KitParts.Panel(r, Kelp, new Vector3(mid - 1.8f, 1.62f, Inset + 0.2f), new Vector3(mid + 1.8f, 1.8f, Inset + 2f));
        }
        else if (k == 2)
        {
            HutAt(r, r.frontage * 0.5f, 3.2f, 1.6f, 2.4f, 0f, true);
            HutAt(r, r.frontage * 0.5f, 4.9f, 1f, 1.5f, 0f, false);
        }
        else HutAt(r, r.frontage * 0.5f, k == 3 ? 3.6f : 3.6f, 1.7f, k == 3 ? 2.8f : 2.4f, k == 3 ? 1.1f : 0f, true);
        r.Door(r.frontage * 0.5f, 0.9f, 1.6f, Inset);
        r.Block(SolidShape.Cone, Kelp, new Vector3(Inset, 0f, Inset), new Vector3(r.frontage - Inset, 2.7f, r.depth - Inset));
    }

    static void HutAt(KitRecipe r, float cx, float cz, float reach, float high, float sunk, bool porch)
    {
        float heap = high + 0.3f;
        var top = new Vector3(cx, high - sunk, cz);
        KitParts.Footing(r, Vertebra, new Vector3(cx, -sunk, cz), reach - 0.25f, 0.45f, r.seed, 8);
        for (int i = 0; i < HutRibs; i++)
        {
            float a = Mathf.PI * 2f * (i + 0.5f) / HutRibs;
            var foot = new Vector3(cx + Mathf.Cos(a) * (reach - 0.3f), 0.2f - sunk, cz + Mathf.Sin(a) * (reach - 0.3f));
            KitParts.Beam(r, Rib, foot, top + (top - foot).normalized * RibTipsOver, 0.14f);
        }
        r.Begin(KitPart.Panel, Kelp);
        r.Add(SolidShape.Cone, Kelp, new Vector3(cx, heap * 0.5f - sunk, cz), new Vector3(reach * 2f, heap, reach * 2f), Quaternion.identity);
        float from = heap * HeapLayerFrom, apex = heap - HeapLayerUnder, wide = (reach * (1f - from / heap) + HeapLayerOut) * 2f;
        r.Add(SolidShape.Cone, Kelp, new Vector3(cx, (from + apex) * 0.5f - sunk, cz), new Vector3(wide, apex - from, wide), Quaternion.identity);
        if (!porch) return;
        float faceAt = cz - reach + DoorInFromFoot, pz = Mathf.Max(Inset + 0.15f, faceAt - PorchDeep), pd = faceAt - pz;
        KitParts.Arch(r, Rib, Vertebra, cx - 0.6f, cx + 0.6f, pz, 0.15f, 0f, 0.3f, 1.4f, 0.12f);
        KitParts.Arch(r, Rib, Vertebra, cx - 0.6f, cx + 0.6f, pz + pd, 0.15f, 0f, 0.3f, 1.4f, 0.12f);
        KitParts.Panel(r, Kelp, new Vector3(cx - PorchMat, 1.62f, pz - 0.1f), new Vector3(cx + PorchMat, 1.8f, pz + pd));
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(cx - 0.45f, 0f, faceAt - 0.02f), new Vector3(cx + 0.45f, HutDoorHigh, faceAt + 0.02f));
    }

    const int HutGrowth = 82, HutRibs = 6;
    const float PairApart = 0.4f, PairNarrowest = 6.6f, HutSmallest = 1f, PairSmallest = 0.9f, RibTipsOver = 0.45f, HeapLayerOut = 0.1f, HeapLayerFrom = 0.12f, HeapLayerApart = 0.24f, HeapLayerUnder = 0.08f, HutDoorHigh = 1.9f, PorchDeep = 1.3f, PorchMat = 0.85f, DoorInFromFoot = 0.05f;

    static void Slip(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, cx = w * 0.5f;
        var needs = KitRecipe.ShipNeeds;
        float half = needs.x * 0.5f + 0.05f, keel = 0.7f;
        float length = Mathf.Max(needs.z + 0.1f, d * 0.7f), z1 = d - 0.8f, z0 = z1 - length;
        r.ShipOn(new Vector3(cx - half, keel, z0), new Vector3(cx + half, keel + needs.y + 0.05f, z1));
        r.Bones = BoneForm.AlongX;
        for (float z = 0.4f; z + 0.9f < d - 0.05f; z += 1.25f)
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(cx - 0.9f, 0f, z), new Vector3(cx + 0.9f, 0.25f, z + 0.9f));
        for (float z = z0 + 1f; z < z1 - 0.5f; z += 2.4f)
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(cx - 0.45f, 0.25f, z - 0.35f), new Vector3(cx + 0.45f, keel, z + 0.35f));
        r.Bones = BoneForm.Fitted;
        for (float z = z0 + 3f; z < z1 - 2f; z += 4f)
            foreach (float s in new[] { -1f, 1f })
            {
                var foot = new Vector3(cx + s * (half + 1.3f), 0f, z);
                r.Bones = BoneForm.AlongY;
                KitBuildings.Slab(r, KitPart.Footing, Vertebra, foot - new Vector3(0.3f, 0f, 0.3f), foot + new Vector3(0.3f, 0.3f, 0.3f));
                r.Bones = BoneForm.Fitted;
                KitParts.Beam(r, Rib, foot + Vector3.up * 0.3f, new Vector3(cx + s * (half + 0.35f), 3.4f, z), 0.18f);
            }
        float rise = 10.5f;
        for (float z = 3f; z < d - 0.6f; z += 5f)
            KitParts.Arch(r, Rib, Vertebra, 0.6f, w - 0.6f, z, 0.4f, 0f, 0.8f, rise, 0.45f);
        KitParts.Beam(r, Rib, new Vector3(cx, 0.8f + rise + 0.2f, 3f), new Vector3(cx, 0.8f + rise + 0.2f, d - 2f), 0.3f);
        float zs = Mathf.Min(z0 - 2.5f, 5f);
        var apex = new Vector3(cx, 9f, zs + 0.8f);
        KitParts.Beam(r, Rib, new Vector3(cx - 3.2f, 0f, zs), apex, 0.25f);
        KitParts.Beam(r, Rib, new Vector3(cx + 3.2f, 0f, zs), apex, 0.25f);
        KitParts.Lashing(r, apex, 0.25f);
        KitParts.Beam(r, CityLooks.Rope, apex, apex - Vector3.up * 5.5f, 0.03f);
        float sx0 = 1.1f, sx1 = cx - half - 1.8f, zr0 = z0 + 1f, zr1 = Mathf.Min(z0 + 13f, z1 - 1f);
        r.Bones = BoneForm.Plain;
        foreach (float z in new[] { zr0, (zr0 + zr1) * 0.5f, zr1 })
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(sx0, 0f, z - 0.25f), new Vector3(sx1, 0.3f, z + 0.25f));
        r.Bones = BoneForm.Fitted;
        for (int k = 0; k < 2; k++)
            for (float x = sx0 + 0.15f; x < sx1 - 0.1f; x += 0.4f)
                KitParts.Beam(r, Rib, new Vector3(x, 0.45f + k * 0.32f, zr0 - 0.6f), new Vector3(x, 0.45f + k * 0.32f, zr1 + 0.6f), 0.3f);
        float px0 = cx + half + 1.8f, px1 = w - 1.1f;
        for (int k = 0; k < 4; k++)
        {
            float y = 0.3f + k * 0.2f;
            KitParts.Plank(r, CityLooks.FreshPlank, new Vector3(px0, y, zr0), new Vector3(px1, y + 0.12f, zr1));
            if (k < 3) KitParts.Plank(r, Rib, new Vector3(px0, y + 0.12f, zr0 + 1f), new Vector3(px1, y + 0.2f, zr0 + 1.2f));
        }
        r.Bones = BoneForm.Plain;
        foreach (float z in new[] { zr0 + 0.5f, zr1 - 0.5f })
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(px0, 0f, z - 0.3f), new Vector3(px1, 0.3f, z + 0.3f));
        r.Bones = BoneForm.Fitted;
        StoodPlates(r, px0, px1, 1.2f, 2f, r.seed);
        StoodPlates(r, px0 + 0.15f, px1 - 0.15f, 1.9f, 1.8f, r.seed + 1);
        KitParts.Footing(r, Vertebra, new Vector3((sx0 + sx1) * 0.5f, 0f, 1.8f), 0.7f, 0.55f, r.seed, 7);
        r.Door(cx, 3f, 3f, 0f);
        r.Block(SolidShape.Prism, Rib, new Vector3(0.4f, 0f, 2.8f), new Vector3(w - 0.4f, 0.8f + rise + 0.4f, d - 0.6f));
        r.Block(SolidShape.Box, Vertebra, new Vector3(sx0, 0f, zr0), new Vector3(w - 1.1f, 1f, zr1));
        r.Shut("the yard in the open where the ship is built, with no roof but its frames");
    }

    const int StoodPlateGrowth = 113;
    const float StoodPlateGap = 0.16f, StoodPlateShortest = 0.7f;

    static void StoodPlates(KitRecipe r, float x0, float x1, float z, float high, int seed)
    {
        KitBuildings.Slab(r, KitPart.Footing, Rib, new Vector3(x0, 0f, z - 0.12f), new Vector3(x1, 0.14f, z + 0.12f));
        r.Begin(KitPart.Screen, Baleen);
        int n = Mathf.FloorToInt((x1 - x0 + StoodPlateGap) / (PlateWide + StoodPlateGap));
        float from = (x0 + x1 - (n * (PlateWide + StoodPlateGap) - StoodPlateGap)) * 0.5f;
        for (int i = 0; i < n; i++)
        {
            float u = Seeded.Unit(seed, StoodPlateGrowth, i);
            if (u < 0.12f) continue;
            float a = from + i * (PlateWide + StoodPlateGap), top = high * Mathf.Lerp(StoodPlateShortest, 1f, u);
            float lean = (Seeded.Unit(seed, StoodPlateGrowth + 1, i) - 0.5f) * 8f;
            r.Add(SolidShape.Box, Baleen, new Vector3(a + PlateWide * 0.5f, 0.14f + top * 0.5f, z), new Vector3(PlateWide, top, PlateThick * 2f), Quaternion.Euler(lean * 0.4f, 0f, lean));
        }
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(x0, high * 0.55f, z - 0.16f), new Vector3(x1, high * 0.55f + 0.08f, z - 0.08f));
    }

    static void BoneCarver(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, CarverGrowth), other = Seeded.Unit(r.seed, CarverGrowth + 1);
        bool leanLeft = Seeded.Unit(r.seed, CarverGrowth + 2) < 0.5f;
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, x0 = Inset, z0 = Inset;
        float yard = Mathf.Min(Mathf.Lerp(3f, 3.6f, grown), d * 0.42f), zb = z0 + yard, awning = 2.3f, rise = Mathf.Lerp(CarverLowest, CarverHighest, other);
        float hw = w - 0.5f, hx = x0 + 0.25f, mid = x0 + w * 0.5f;
        foreach (float x in new[] { x0 + 0.1f, x0 + w - 0.1f })
            foreach (float z in new[] { z0 + 0.25f, zb - 0.2f })
                KitParts.Post(r, Rib, new Vector3(x, 0f, z), awning, 0.16f);
        KelpAwning(r, x0, x0 + w, z0 + 0.1f, zb - 0.1f, awning);
        r.Begin(KitPart.Footing, Vertebra);
        foreach (var (a, b) in new[] { (x0 + 0.3f, mid - 0.8f), (mid + 0.8f, x0 + w - 0.3f) })
            for (float x = a + 0.2f; x < b; x += 0.45f)
                r.Add(SolidShape.Round, Vertebra, new Vector3(x, 0.17f, z0 + 0.2f), new Vector3(0.42f, 0.34f, 0.4f), Quaternion.Euler(0f, x * 40f, 0f));
        Hump(r, hx, zb, hw, z0 + d - zb, rise, 3, mid, 0f, CarverUnderKelp, true);
        float cb = KitRecipe.Body + 0.05f;
        InnerFloor(r, x0 + 0.3f, z0 + 0.45f, x0 + w - 0.3f, zb - 0.1f);
        r.Room(new Vector3(x0 + 0.4f + cb, FloorTop, z0 + 0.45f + cb), new Vector3(x0 + w - 0.4f - cb, FloorTop + KitRecipe.HeadRoom, zb - 0.3f - cb), false);
        r.Threshold(new Vector3(mid - 0.55f, FloorTop, z0 - ThresholdOut), new Vector3(mid + 0.55f, FloorTop + KitRecipe.HeadRoom, z0 + 0.5f + cb), z0);
        KelpCourses(r, hx + 0.05f, hw - 0.1f, zb + EndArchIn + 0.05f, z0 + d - zb - EndArchIn * 2f - 0.1f, rise + 0.2f, 2 + v.age % 2, v.age == 3);
        float leanX = leanLeft ? hx - 0.05f : hx + hw + 0.05f, out1 = leanLeft ? -1f : 1f;
        int leaning = 3 + Mathf.FloorToInt(other * 2.999f);
        for (int k = 0; k < leaning; k++)
        {
            float z = zb + 0.9f + k * 0.42f;
            KitParts.Beam(r, Rib, new Vector3(leanX + out1 * 0.4f, 0f, z), new Vector3(leanX + out1 * 0.05f, 1.9f + 0.15f * (k % 2), z + 0.15f), 0.09f);
        }
        KitBuildings.Sign(r, Rib, Rib, Rib, new Vector3(x0 + 0.1f, 2.2f, 0.15f), 1f, SolidShape.Prism, new Vector3(0.12f, 0.6f, 0.06f));
        r.sign = "a carved rib";
        r.Door(mid, 1.4f, 2.2f, z0);
        KitBuildings.Inner(r, Sand, null, x0, z0, w, d, 0.1f, 0f);
        float benchX = mid + (leanLeft ? 0.6f : -0.6f);
        r.Place(KitBuildings.Furniture(Id, "shoulder-blade table"), benchX, z0 + yard * 0.55f, 0f);
        r.Place(KitBuildings.Furniture(Id, "vertebra stool"), benchX, z0 + yard * 0.55f + 0.9f, 0f);
        KitParts.Beam(r, Rib, new Vector3(benchX - 0.5f, 0.86f, z0 + yard * 0.55f - 0.1f), new Vector3(benchX + 0.45f, 0.9f, z0 + yard * 0.55f + 0.15f), 0.08f);
        r.Place(KitBuildings.Furniture(Id, "baleen chest"), mid, z0 + d - 0.75f, 0f);
        r.Place(KitBuildings.Furniture(Id, "oil lamp"), x0 + w - 0.9f, zb - 0.4f, 270f);
        r.Inside = false;
        r.Block(SolidShape.Box, Kelp, new Vector3(x0, awning - 0.1f, z0), new Vector3(x0 + w, awning + 0.3f, zb));
        r.Block(SolidShape.Prism, Kelp, new Vector3(x0, 0f, zb), new Vector3(x0 + w, rise + 0.2f, z0 + d));
    }

    const int CarverGrowth = 97;
    const float CarverLowest = 2.8f, CarverHighest = 3.1f, CarverUnderKelp = 0.2f;


    static void OilSeller(KitRecipe r)
    {
        var v = r.variant;
        bool leftBay = Seeded.Unit(r.seed, SellerGrowth) < 0.5f;
        float grown = Seeded.Unit(r.seed, SellerGrowth + 1), pots = Seeded.Unit(r.seed, SellerGrowth + 2);
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, bay = 1.1f, ws = w - bay, high = 2.6f, thick = 0.5f;
        float x0 = leftBay ? Inset + bay : Inset, z0 = Inset, bx = leftBay ? Inset : x0 + ws, out1 = leftBay ? -1f : 1f;
        float door = ws * Mathf.Lerp(0.4f, 0.6f, grown);
        var opening = new KitOpening(door - 0.55f, 1.1f, 2.1f);
        var slit = new KitOpening(d * 0.5f - 0.4f, 0.8f, 0.6f, 1.4f);
        r.Bones = BoneForm.Plain;
        KitBuildings.Shell(r, Vertebra, null, null, x0, z0, ws, d, high, thick, 0f, new[] { opening }, null, leftBay ? null : new[] { slit }, leftBay ? new[] { slit } : null);
        r.Bones = BoneForm.Fitted;
        DrumFace(r, new Vector3(x0, 0f, z0), true, ws, high, -1f, r.seed, new Vector4(opening.at, opening.at + opening.wide, 0f, 2.1f));
        CoursedFace(r, new Vector3(x0, 0f, z0 + d), true, ws, high, 1f, r.seed + 1, StoreBlock);
        CoursedFace(r, new Vector3(leftBay ? x0 + ws : x0, 0f, z0), false, d, high, leftBay ? 1f : -1f, r.seed + 2, StoreBlock, new Vector4(thick + slit.at, thick + slit.at + slit.wide, slit.sill, slit.sill + slit.high));
        float dx = x0 + door;
        KitParts.Post(r, Rib, new Vector3(dx - 0.62f, 0f, z0 - 0.05f), 2.1f, 0.14f);
        KitParts.Post(r, Rib, new Vector3(dx + 0.62f, 0f, z0 - 0.05f), 2.1f, 0.14f);
        r.Begin(KitPart.Beam, Rib);
        r.Add(SolidShape.Pyramid, Rib, new Vector3(dx, 2.22f, z0 - 0.05f), new Vector3(1.6f, 0.26f, 0.2f), Quaternion.identity);
        r.Begin(KitPart.Plank, Rib);
        int across = 2, along = Mathf.Max(3, Mathf.RoundToInt(d / 1.5f));
        for (int i = 0; i < across; i++)
            for (int j = 0; j < along; j++)
            {
                float cx = x0 + ws * (i + 0.5f) / across, cz = z0 + d * (j + 0.5f) / along;
                r.Add(SolidShape.Pyramid, Rib, new Vector3(cx, high + 0.07f + (i + j) % 2 * 0.04f, cz), new Vector3(ws / across + 0.2f, 0.12f, d / along + 0.25f), Quaternion.Euler(0f, (i + j) % 2 == 0 ? 0f : 180f, 0f));
            }
        r.Begin(KitPart.Footing, Vertebra);
        r.Bones = BoneForm.AlongY;
        int p = 0;
        for (float x = x0 + 0.25f; x < x0 + ws - 0.1f; x += SellerParapet)
            foreach (float z in new[] { z0 + 0.2f, z0 + d - 0.2f })
                ParapetDrum(r, new Vector3(x, high, z), r.seed + p++);
        for (float z = z0 + 0.2f + SellerParapet; z < z0 + d - 0.3f; z += SellerParapet)
            foreach (float x in new[] { x0 + 0.2f, x0 + ws - 0.2f })
                ParapetDrum(r, new Vector3(x, high, z), r.seed + p++);
        r.Bones = BoneForm.Fitted;
        BoneWalled(r, x0, z0, ws, d, high, r.seed, x0 + door, 0.75f);
        float postX = bx + (leftBay ? 0.15f : bay - 0.15f), wallX = leftBay ? x0 : x0 + ws;
        foreach (float z in new[] { z0 + 0.25f, z0 + d - 0.25f })
            KitParts.Beam(r, Rib, new Vector3(postX + out1 * 0.1f, 0f, z), new Vector3(postX, 1.75f, z), 0.13f);
        int strips = Mathf.CeilToInt(d / 0.6f);
        r.Begin(KitPart.ShingleRoof, Kelp);
        float fall = 2.3f - 1.7f, slope = Mathf.Atan2(fall, bay) * Mathf.Rad2Deg, len = Mathf.Sqrt(bay * bay + fall * fall) + 0.25f;
        for (int k = 0; k < strips; k++)
        {
            float z = z0 + (k + 0.5f) * d / strips;
            r.Add(SolidShape.Box, Kelp, new Vector3((wallX + postX) * 0.5f + out1 * 0.1f, 2f + 0.03f * (k % 2), z), new Vector3(len, 0.07f, d / strips + 0.12f), Quaternion.Euler(0f, 0f, -out1 * slope));
        }
        r.Begin(KitPart.Panel, Kelp);
        for (float z = z0 + 0.1f; z < z0 + d - 0.1f; z += 0.26f)
        {
            float hang = (Mathf.RoundToInt((z - z0) / 0.26f) % 3) switch { 0 => 0.4f, 1 => 0.26f, _ => 0.33f };
            r.Add(SolidShape.Box, Kelp, new Vector3(postX + out1 * 0.22f, 1.72f - hang * 0.5f, z), new Vector3(0.02f, hang, 0.12f), Quaternion.identity);
        }
        int potCount = Mathf.FloorToInt((d - 0.8f) / 0.85f * Mathf.Lerp(0.6f, 1f, pots));
        for (int k = 0; k < potCount; k++)
            KitParts.Tub(r, Vertebra, new Vector3(bx + bay * 0.5f, 0f, z0 + 0.8f + k * 0.85f), 0.7f, 0.75f + 0.1f * ((k + v.age) % 2));
        r.Door(dx, 1.1f, 2.1f, z0);
        WalledRoom(r, x0, z0, x0 + ws, z0 + d, thick + 0.05f);
        EnterBy(r, dx, z0, 1.1f, 2.1f, z0 + thick + 0.05f + KitRecipe.Body + 0.05f, 0.26f);
        KitBuildings.Sign(r, Rib, Rib, Vertebra, new Vector3(door < ws * 0.5f ? x0 + ws - 1.3f : x0 + 0.1f, 2.3f, 0.15f), 1f, SolidShape.Dome, new Vector3(0.3f, 0.25f, 0.3f));
        r.sign = "a lamp";
        KitBuildings.Inner(r, Shingle, Vertebra, x0, z0, ws, d, thick, high);
        r.Place(KitBuildings.Furniture(Id, "shoulder-blade table"), x0 + ws * 0.5f, z0 + 2.4f, 0f);
        r.Place(KitBuildings.Furniture(Id, "vertebra stool"), x0 + ws * 0.5f, z0 + 3.3f, 0f);
        r.Place(KitBuildings.Furniture(Id, "oil lamp"), x0 + ws * 0.5f, z0 + d - thick - 0.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "baleen chest"), x0 + thick + 0.5f, z0 + d - thick - 0.9f, 90f);
        KitParts.Tub(r, Vertebra, new Vector3(x0 + ws - thick - 0.4f, r.floor, z0 + d - thick - 0.5f), 0.6f, 0.7f);
        KitParts.Tub(r, Vertebra, new Vector3(x0 + ws - thick - 0.4f, r.floor, z0 + d - thick - 1.2f), 0.6f, 0.7f);
        r.Inside = false;
        r.Block(SolidShape.Box, Vertebra, new Vector3(x0, 0f, z0), new Vector3(x0 + ws, high + 0.45f, z0 + d));
        r.Block(SolidShape.Box, Kelp, new Vector3(bx, 0f, z0), new Vector3(bx + bay, 2.3f, z0 + d));
    }

    static void DrumFace(KitRecipe r, Vector3 lo, bool alongX, float length, float high, float outward, int seed, params Vector4[] gaps) => DrumFace(r, lo, alongX, length, high, outward, seed, 1f, gaps);

    static void DrumFace(KitRecipe r, Vector3 lo, bool alongX, float length, float high, float outward, int seed, float scale, params Vector4[] gaps)
    {
        r.Begin(KitPart.Wall, Vertebra);
        float course = CourseHigh * scale, apart = DrumApart * scale;
        Dark(r, lo, alongX, outward, gaps);
        r.Begin(KitPart.Wall, Vertebra);
        r.Bones = BoneForm.AlongY;
        int rows = Mathf.RoundToInt(high / course), k = 0;
        var turn = alongX ? Quaternion.Euler(90f, 0f, 0f) : Quaternion.Euler(0f, 0f, 90f);
        for (int j = 0; j < rows; j++)
        {
            float y = (j + 0.5f) * high / rows, shift = j % 2 == 0 ? 0.25f : 0.5f;
            for (float a = shift * apart; a < length - 0.2f * scale; a += apart, k++)
            {
                float half = 0.2f * scale;
                if (System.Array.Exists(gaps, g => a + half > g.x && a - half < g.y && y + half > g.z && y - half < g.w)) continue;
                float size = Mathf.Lerp(0.34f, 0.46f, Seeded.Unit(seed, DrumFrom + k)) * scale, off = outward * 0.05f;
                var at = alongX ? new Vector3(lo.x + a, y, lo.z + off) : new Vector3(lo.x + off, y, lo.z + a);
                r.Add(SolidShape.Round, Vertebra, at, new Vector3(size, 0.14f, size), turn);
            }
        }
        r.Bones = BoneForm.Fitted;
    }

    static void ParapetDrum(KitRecipe r, Vector3 at, int seed)
    {
        float u = Seeded.Unit(seed, ParapetFrom);
        if (u < 0.12f) return;
        float size = Mathf.Lerp(0.34f, 0.5f, u);
        r.Add(SolidShape.Round, Vertebra, at + Vector3.up * (size * 0.38f + 0.12f), new Vector3(size, size * 0.75f, size), Quaternion.identity);
    }

    static void BoneWalled(KitRecipe r, float x0, float z0, float w, float d, float high, int seed, float door = float.NaN, float doorHalf = 0f)
    {
        r.Begin(KitPart.Footing, Vertebra);
        r.Bones = BoneForm.AlongY;
        int k = 0;
        foreach (var (cx, cz) in new[] { (x0 + QuoinIn, z0 + QuoinIn), (x0 + w - QuoinIn, z0 + QuoinIn) })
            for (float y = 0f; y < high - 0.2f; y += CourseHigh, k++)
            {
                float size = Mathf.Lerp(0.5f, 0.74f, Seeded.Unit(seed, QuoinFrom + k));
                r.Add(SolidShape.Round, Vertebra, new Vector3(cx, y + CourseHigh * 0.5f, cz), new Vector3(size, CourseHigh - 0.04f, size), Quaternion.identity);
            }
        r.Bones = BoneForm.Fitted;
        float ribY = Mathf.Lerp(0.9f, high - 0.6f, Seeded.Unit(seed, QuoinFrom + 99));
        if (float.IsNaN(door)) KitParts.Beam(r, Rib, new Vector3(x0 + 0.5f, ribY, z0 - 0.04f), new Vector3(x0 + w - 0.5f, ribY + 0.12f, z0 - 0.04f), 0.13f);
        else
        {
            if (door - doorHalf - x0 > 1f) KitParts.Beam(r, Rib, new Vector3(x0 + 0.5f, ribY, z0 - 0.04f), new Vector3(door - doorHalf, ribY + 0.05f, z0 - 0.04f), 0.13f);
            if (x0 + w - door - doorHalf > 1f) KitParts.Beam(r, Rib, new Vector3(door + doorHalf, ribY + 0.07f, z0 - 0.04f), new Vector3(x0 + w - 0.5f, ribY + 0.12f, z0 - 0.04f), 0.13f);
        }
        KitParts.Beam(r, Rib, new Vector3(x0 - 0.04f, ribY + 0.3f, z0 + 0.6f), new Vector3(x0 - 0.04f, ribY + 0.15f, z0 + d - 0.6f), 0.13f);
        r.Begin(KitPart.Footing, Shingle);
        foreach (var (a, b, alongX, sgn) in new[] { (new Vector3(x0 + w * 0.5f, 0f, z0), w, true, -1f), (new Vector3(x0 + w * 0.5f, 0f, z0 + d), w, true, 1f), (new Vector3(x0, 0f, z0 + d * 0.5f), d, false, -1f), (new Vector3(x0 + w, 0f, z0 + d * 0.5f), d, false, 1f) })
        {
            var at = a + (alongX ? new Vector3(0f, 0.1f, sgn * 0.08f) : new Vector3(sgn * 0.08f, 0.1f, 0f));
            var size = alongX ? new Vector3(b - 0.1f, 0.12f, 0.36f) : new Vector3(0.36f, 0.12f, b - 0.1f);
            var turn = alongX ? Quaternion.Euler(sgn * -28f, 0f, 0f) : Quaternion.Euler(0f, 0f, sgn * 28f);
            if (!alongX || sgn > 0f || float.IsNaN(door))
            {
                r.Add(SolidShape.Box, Shingle, at, size, turn);
                continue;
            }
            float l0 = x0 + 0.05f, l1 = door - doorHalf, r0 = door + doorHalf, r1 = x0 + w - 0.05f;
            if (l1 - l0 > 0.2f) r.Add(SolidShape.Box, Shingle, new Vector3((l0 + l1) * 0.5f, at.y, at.z), new Vector3(l1 - l0, size.y, size.z), turn);
            if (r1 - r0 > 0.2f) r.Add(SolidShape.Box, Shingle, new Vector3((r0 + r1) * 0.5f, at.y, at.z), new Vector3(r1 - r0, size.y, size.z), turn);
        }
    }

    static void CoursedFace(KitRecipe r, Vector3 lo, bool alongX, float length, float high, float outward, int seed, params Vector4[] gaps) => CoursedFace(r, lo, alongX, length, high, outward, seed, CourseLong, gaps);

    static void CoursedFace(KitRecipe r, Vector3 lo, bool alongX, float length, float high, float outward, int seed, float block, params Vector4[] gaps)
    {
        r.Begin(KitPart.Wall, Vertebra);
        r.Bones = BoneForm.Plain;
        int rows = Mathf.RoundToInt(high / CourseHigh);
        for (int j = 0; j < rows; j++)
        {
            float y0 = j * CourseHigh, y1 = y0 + CourseHigh - CourseJoint;
            float shift = j % 2 == 0 ? 0f : block * 0.5f, runFrom = -1f, runTo = -1f;
            for (float a = -shift; a < length; a += block)
            {
                float s = Mathf.Max(a, 0.02f), e = Mathf.Min(a + block - CourseJoint, length - 0.02f);
                if (e - s < 0.1f) continue;
                if (System.Array.Exists(gaps, g => e > g.x && s < g.y && y1 > g.z && y0 < g.w))
                {
                    Bed(r, lo, alongX, outward, y0, runFrom, runTo);
                    runFrom = -1f;
                    continue;
                }
                float proud = CourseProud * (0.6f + 0.8f * Seeded.Unit(seed, j * 97 + Mathf.RoundToInt(a * 10f)));
                float deep = proud + CourseBed, off = outward * (proud - deep * 0.5f), m = (s + e) * 0.5f;
                var at = alongX ? new Vector3(lo.x + m, (y0 + y1) * 0.5f, lo.z + off) : new Vector3(lo.x + off, (y0 + y1) * 0.5f, lo.z + m);
                var size = alongX ? new Vector3(e - s, y1 - y0, deep) : new Vector3(deep, y1 - y0, e - s);
                r.Add(SolidShape.Box, Vertebra, at, size, Quaternion.identity);
                if (runFrom < 0f) runFrom = Mathf.Max(s - CourseJoint, 0f);
                runTo = Mathf.Min(e + CourseJoint, length);
            }
            Bed(r, lo, alongX, outward, y0, runFrom, runTo);
        }
        Dark(r, lo, alongX, outward, gaps);
        r.Bones = BoneForm.Fitted;
    }

    static void Dark(KitRecipe r, Vector3 lo, bool alongX, float outward, Vector4[] gaps)
    {
        r.Begin(KitPart.Wall, CityLooks.Opening);
        foreach (var g in gaps)
        {
            if (g.z < 0.05f) continue;
            float mid = (g.x + g.y) * 0.5f, back = -outward * OpeningIn;
            var at = alongX ? new Vector3(lo.x + mid, (g.z + g.w) * 0.5f, lo.z + back) : new Vector3(lo.x + back, (g.z + g.w) * 0.5f, lo.z + mid);
            var size = alongX ? new Vector3(g.y - g.x, g.w - g.z, 0.02f) : new Vector3(0.02f, g.w - g.z, g.y - g.x);
            r.Add(SolidShape.Box, CityLooks.Opening, at, size, Quaternion.identity);
        }
    }

    static void Bed(KitRecipe r, Vector3 lo, bool alongX, float outward, float y0, float from, float to)
    {
        if (from < 0f || to - from < 0.05f) return;
        float back = -outward * CourseBed * 0.5f, mid = (from + to) * 0.5f;
        var at = alongX ? new Vector3(lo.x + mid, y0 + CourseHigh * 0.5f, lo.z + back) : new Vector3(lo.x + back, y0 + CourseHigh * 0.5f, lo.z + mid);
        var size = alongX ? new Vector3(to - from, CourseHigh, CourseBed) : new Vector3(CourseBed, CourseHigh, to - from);
        r.Add(SolidShape.Box, Shingle, at, size, Quaternion.identity);
    }

    const int SellerGrowth = 96;
    const float OpeningIn = 0.04f;
    const int ParapetFrom = 120, QuoinFrom = 121, DrumFrom = 122;
    const float DrumApart = 0.47f;
    const float QuoinIn = 0.18f, SellerParapet = 0.68f, CourseHigh = 0.43f, CourseLong = 0.62f, CourseJoint = 0.09f, CourseProud = 0.1f, CourseBed = 0.2f;


    static void BaleenMaker(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, MakerGrowth), other = Seeded.Unit(r.seed, MakerGrowth + 1);
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, x0 = Inset, z0 = Inset, eave = 2.6f, thick = 0.4f, rise = Mathf.Lerp(3.2f, 3.6f, grown);
        float door = w * Mathf.Lerp(0.38f, 0.62f, other);
        float slitApart = Mathf.Lerp(1.6f, 2.2f, grown);
        var side = new System.Collections.Generic.List<KitOpening>();
        for (float z = 1f; z < d - thick * 2f - 1f; z += slitApart) side.Add(new KitOpening(z, 0.5f, 0.7f, 1.3f));
        var opening = new KitOpening(door - 0.55f, 1.1f, 2.1f);
        r.Bones = BoneForm.Plain;
        KitBuildings.Shell(r, Vertebra, null, null, x0, z0, w, d, eave, thick, 0f, new[] { opening }, null, side.ToArray(), side.ToArray());
        r.Bones = BoneForm.Fitted;
        var slits = side.ConvertAll(o => new Vector4(thick + o.at, thick + o.at + o.wide, o.sill, o.sill + o.high)).ToArray();
        DrumFace(r, new Vector3(x0, 0f, z0), true, w, eave, -1f, r.seed, new Vector4(opening.at, opening.at + opening.wide, 0f, 2.1f));
        CoursedFace(r, new Vector3(x0, 0f, z0 + d), true, w, eave, 1f, r.seed + 1, StoreBlock);
        CoursedFace(r, new Vector3(x0, 0f, z0), false, d, eave, -1f, r.seed + 2, StoreBlock, slits);
        CoursedFace(r, new Vector3(x0 + w, 0f, z0), false, d, eave, 1f, r.seed + 3, StoreBlock, slits);
        BoneWalled(r, x0, z0, w, d, eave, r.seed, x0 + door, 0.75f);
        float half = d * 0.5f - 0.2f, zm = z0 + d * 0.5f;
        for (int i = 0; i < 3; i++)
        {
            float x = x0 + 0.3f + (w - 0.6f) * i / 2f;
            bool end = i != 1;
            KitParts.Arch(r, Rib, null, z0 + 0.2f + (end ? 0f : UnderKelp), z0 + d - 0.2f - (end ? 0f : UnderKelp), x, 0.24f, eave, 0f, rise - (end ? 0f : UnderKelp), 0.24f, false);
        }
        float rx0 = x0 + 0.45f, rw = w - 0.9f;
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(rx0, eave, z0 - 0.1f), rw, d + 0.2f, rise + 0.25f, false, 1f, 6);
        r.Begin(KitPart.ShingleRoof, Kelp);
        r.Box(Kelp, new Vector3(rx0, eave + rise + 0.25f - RidgeUnder, zm - RidgeHalf), new Vector3(rx0 + rw, eave + rise + 0.25f + KitParts.RoofThick + 0.04f, zm + RidgeHalf));
        int courses = 3 + v.age % 2;
        for (int s = -1; s <= 1; s += 2)
            for (int k = 0; k < courses; k++)
            {
                float t = (k + 0.5f) / (courses + 0.5f), hz = (d * 0.5f + 0.1f) * (1f - t), y = (rise + 0.25f) * Mathf.Sin(t * Mathf.PI * 0.5f);
                float slope = Mathf.Atan2((rise + 0.25f) * Mathf.PI * 0.5f * Mathf.Cos(t * Mathf.PI * 0.5f), d * 0.5f + 0.1f) * Mathf.Rad2Deg;
                r.Add(SolidShape.Box, Kelp, new Vector3(rx0 + rw * 0.5f, eave + y + KitParts.RoofThick + 0.04f, zm + s * hz), new Vector3(rw + 0.1f, 0.1f, 0.35f), Quaternion.Euler(s < 0 ? -slope : slope, 0f, 0f));
            }
        GablePlates(r, zm, half - 0.15f, x0 + 0.42f, eave, rise - 0.25f, false, MatBehind);
        GablePlates(r, zm, half - 0.15f, x0 + w - 0.42f, eave, rise - 0.25f, false, -MatBehind);
        RoofGable(r, z0 - 0.1f, d + 0.2f, rise + 0.25f, 6, eave, x0 + 0.42f + MatBehind + 0.04f, z0 + FillIn, z0 + d - FillIn, true);
        RoofGable(r, z0 - 0.1f, d + 0.2f, rise + 0.25f, 6, eave, x0 + w - 0.42f - MatBehind - 0.04f, z0 + FillIn, z0 + d - FillIn, true);
        float dx = x0 + door;
        KitParts.Post(r, Rib, new Vector3(dx - 0.62f, 0f, z0 - 0.05f), 2.1f + Lintel, DoorJamb);
        KitParts.Post(r, Rib, new Vector3(dx + 0.62f, 0f, z0 - 0.05f), 2.1f + Lintel, DoorJamb);
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(dx - 0.8f, 2.1f, z0 - 0.13f), new Vector3(dx + 0.8f, 2.1f + Lintel, z0 + 0.03f));
        float rackX = door < w * 0.5f ? x0 + w - 1.6f : x0 + 0.3f;
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(rackX, 0f, z0 - 0.02f), new Vector3(rackX + 1.3f, 0.2f, z0 + 0.0f));
        r.Begin(KitPart.Panel, Baleen);
        for (int k = 0; k < 4; k++)
            r.Add(SolidShape.Box, Baleen, new Vector3(rackX + 0.2f + k * 0.3f, 0.95f, z0 - 0.12f), new Vector3(0.24f, 1.6f - 0.15f * (k % 2), 0.04f), Quaternion.Euler(-10f, 0f, 0f));
        r.Door(dx, 1.1f, 2.1f, z0);
        WalledRoom(r, x0, z0, x0 + w, z0 + d, thick + 0.05f);
        EnterBy(r, dx, z0, 1.1f, 2.1f, z0 + thick + 0.05f + KitRecipe.Body + 0.05f);
        KitBuildings.Sign(r, Rib, Rib, Baleen, new Vector3(x0 + 0.1f, 2.1f, 0.15f), 1f, SolidShape.Box, new Vector3(0.5f, 0.2f, 0.04f));
        r.sign = "a comb";
        KitBuildings.Inner(r, Sand, null, x0, z0, w, d, thick, 0f);
        r.Place(KitBuildings.Furniture(Id, "shoulder-blade table"), x0 + w * 0.5f, z0 + d * 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "vertebra stool"), x0 + w * 0.5f, z0 + d * 0.5f + 0.95f, 0f);
        r.Place(KitBuildings.Furniture(Id, "baleen chest"), x0 + w - 0.9f, z0 + d - 0.8f, 0f);
        r.Place(KitBuildings.Furniture(Id, "oil lamp"), x0 + 0.9f, z0 + d - 0.6f, 0f);
        KitParts.Screen(r, null, Baleen, new Vector3(x0 + 0.5f, r.floor, z0 + d * 0.25f), false, 1.4f, 1.6f, 5, 1, 0.08f);
        r.Inside = false;
        r.Block(SolidShape.Box, Vertebra, new Vector3(x0, 0f, z0), new Vector3(x0 + w, eave, z0 + d));
        r.Block(SolidShape.Prism, Kelp, new Vector3(x0, eave, z0), new Vector3(x0 + w, eave + rise, z0 + d), 90f);
    }

    const int MakerGrowth = 98, GableMatStrips = 7;
    const float RidgeHalf = 0.3f, RidgeUnder = 0.25f, SideMatFrom = 1.95f;
    const float GableRail = 0.4f, GableRailWide = 0.68f;


    static void Fishmonger(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, MongerGrowth), hung = Seeded.Unit(r.seed, MongerGrowth + 1);
        bool doorRight = Seeded.Unit(r.seed, MongerGrowth + 2) < 0.5f;
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, x0 = Inset, z0 = Inset, high = 2.6f;
        float roofed = d * Mathf.Lerp(0.6f, 0.68f, grown), zr = z0 + roofed;
        KitParts.Floor(r, Shingle, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.06f, z0 + d));
        r.floor = 0.06f;
        foreach (float z in new[] { z0 + 0.15f, z0 + roofed * 0.5f, zr - 0.15f })
            KitParts.Arch(r, Rib, Vertebra, x0 + 0.1f, x0 + w - 0.1f, z, 0.16f, 0f, 0.3f, high - 0.2f, 0.16f);
        KelpAwning(r, x0, x0 + w, z0, zr, high);
        float door = doorRight ? x0 + w - 1.1f : x0 + 1.1f, c0 = doorRight ? x0 + 0.2f : door + 0.7f, c1 = doorRight ? door - 0.7f : x0 + w - 0.2f;
        r.Begin(KitPart.Footing, Vertebra);
        foreach (float x in new[] { c0 + 0.3f, (c0 + c1) * 0.5f, c1 - 0.3f })
        {
            r.Add(SolidShape.Round, Vertebra, new Vector3(x, 0.25f, z0 + 0.65f), new Vector3(0.5f, 0.42f, 0.5f), Quaternion.identity);
            r.Add(SolidShape.Round, Vertebra, new Vector3(x, 0.62f, z0 + 0.65f), new Vector3(0.44f, 0.38f, 0.44f), Quaternion.Euler(0f, 40f, 0f));
        }
        KitBuildings.Slab(r, KitPart.Plank, Rib, new Vector3(c0, 0.82f, z0 + 0.3f), new Vector3(c1, 0.95f, z0 + 1f));
        float f0 = zr + 0.6f, f1 = z0 + d - 0.7f;
        foreach (float z in new[] { f0, f1 })
            KitParts.Arch(r, Rib, Vertebra, x0 + 0.3f, x0 + w - 0.3f, z, 0.15f, 0f, 0.3f, 2.1f, 0.15f);
        int fish = Mathf.FloorToInt((w - 1.4f) / LandingFishApart * Mathf.Lerp(0.55f, 1f, hung));
        foreach (float z in new[] { f0, f1 })
            HungCatch(r, x0 + 0.7f, x0 + w - 0.7f, 1.85f, z, fish);
        PlateWall(r, new Vector3(x0 + 0.2f, 0f, z0 + d - 0.3f), true, w - 0.4f, 0f, 2.1f, -1f, 0f, 0f);
        r.Door(door, 1.2f, 2.2f, z0);
        float mb = KitRecipe.Body + 0.05f, archHalf = (w - 0.2f) * 0.5f, t = Mathf.Clamp01((KitRecipe.HeadRoom + 0.1f - 0.3f) / (high - 0.2f));
        float under = archHalf * Mathf.Sqrt(1f - t * t) - 0.08f - mb, mmid = x0 + w * 0.5f;
        r.Room(new Vector3(mmid - under, r.floor, z0 + 1f + mb), new Vector3(mmid + under, r.floor + KitRecipe.HeadRoom, zr - 0.08f - mb), false);
        r.Threshold(new Vector3(door - 0.3f, r.floor, z0 - ThresholdOut), new Vector3(door + 0.3f, r.floor + KitRecipe.HeadRoom, z0 + 1.05f + mb), z0);
        KitBuildings.Sign(r, Rib, Rib, Rib, new Vector3(doorRight ? x0 + 0.1f : x0 + w - 1.4f, 2.4f, 0.15f), 1f, SolidShape.Prism, new Vector3(0.6f, 0.25f, 0.06f));
        r.sign = "a fish";
        KitBuildings.Inner(r, Shingle, null, x0, z0, w, d, 0.1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "vertebra stool"), (c0 + c1) * 0.5f, z0 + 1.6f, 0f);
        r.Place(KitBuildings.Furniture(Id, "baleen chest"), doorRight ? x0 + 0.8f : x0 + w - 0.8f, zr - 0.7f, 0f);
        float potX = doorRight ? x0 + 0.6f : x0 + w - 0.6f;
        for (int k = 0; k < 2 + v.age % 2; k++)
            KitParts.Tub(r, Vertebra, new Vector3(potX, r.floor, z0 + 2.2f + k * 0.9f), 0.6f, 0.6f);
        r.Inside = false;
        r.Block(SolidShape.Box, Kelp, new Vector3(x0 - 0.2f, high - 0.2f, z0 - 0.2f), new Vector3(x0 + w + 0.2f, high + 0.3f, zr + 0.2f));
    }

    static void KelpAwning(KitRecipe r, float xLo, float xHi, float zLo, float zHi, float high)
    {
        float span = zHi - zLo + 0.3f, wide = xHi - xLo;
        int courses = Mathf.CeilToInt(span / MongerCourse);
        float step = span / courses;
        r.Begin(KitPart.ShingleRoof, Kelp);
        for (int k = 0; k < courses; k++)
            r.Add(SolidShape.Box, Kelp, new Vector3(xLo + wide * 0.5f, high + 0.08f + 0.03f * k, zLo - 0.1f + (k + 0.5f) * step), new Vector3(wide + 0.4f, 0.07f, step + 0.25f), Quaternion.Euler(7f, 0f, 0f));
        r.Begin(KitPart.Panel, Kelp);
        for (float x = xLo - 0.1f; x < xHi + 0.1f; x += 0.26f)
        {
            float hang = (Mathf.RoundToInt((x - xLo) / 0.26f) % 3) switch { 0 => 0.42f, 1 => 0.28f, _ => 0.34f };
            r.Add(SolidShape.Box, Kelp, new Vector3(x + 0.06f, high + 0.05f - hang * 0.5f, zLo - 0.07f), new Vector3(0.12f, hang, 0.02f), Quaternion.identity);
        }
    }

    public const float FishApart = 0.19f, FishTail = 0.08f, FishBody = 0.26f, FishHead = 0.09f, FishWide = 0.15f;

    static void HungCatch(KitRecipe r, float x0, float x1, float y, float z, int fish)
    {
        KitParts.Beam(r, Rib, new Vector3(x0, y, z), new Vector3(x1, y, z), 0.06f);
        r.Begin(KitPart.Panel, SplitFish);
        int n = Mathf.RoundToInt(fish * LandingFishApart / FishApart);
        for (int i = 0; i < n; i++)
        {
            float x = x0 + 0.12f + i * FishApart;
            if (x > x1 - 0.1f) break;
            float u = Seeded.Unit(r.seed, FrontGrowth + 600 + i), size = Mathf.Lerp(0.8f, 1.15f, u), top = y - 0.05f;
            var sway = Quaternion.Euler(0f, (u - 0.5f) * 30f, (u - 0.5f) * 8f);
            float tail = FishTail * size, body = FishBody * size, head = FishHead * size, wide = FishWide * size;
            foreach (float lobe in new[] { -1f, 1f })
                r.Add(SolidShape.Box, SplitFish, new Vector3(x + lobe * wide * 0.2f, top - tail * 0.45f, z), new Vector3(wide * 0.22f, tail * 1.1f, 0.02f), sway * Quaternion.Euler(0f, 0f, -lobe * 28f));
            r.Add(SolidShape.Pyramid, SplitFish, new Vector3(x, top - tail - body * 0.5f + 0.01f, z), new Vector3(wide, body, 0.03f), sway);
            r.Add(SolidShape.Box, SplitFish, new Vector3(x, top - tail - body - head * 0.5f + 0.02f, z), new Vector3(wide * 0.85f, head, 0.035f), sway);
        }
    }

    const int MongerGrowth = 95;
    const float MongerCourse = 0.75f;


    static void Inn(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, InnGrowth), other = Seeded.Unit(r.seed, InnGrowth + 1), moved = Seeded.Unit(r.seed, InnGrowth + 2);
        float narrow = Seeded.Unit(r.seed, InnGrowth + 3), shorter = Seeded.Unit(r.seed, InnGrowth + 4);
        bool right = Seeded.Unit(r.seed, InnGrowth + 5) < 0.5f;
        bool hump = Seeded.Unit(r.seed, InnGrowth + 6) < InnHumpShare;
        float full = r.frontage - Inset * 2f, w = hump ? full * InnBesideHump : full * Mathf.Lerp(InnNarrowest, 1f, narrow), x0 = Inset + (right ? full - w : 0f), porch = 1.4f, z0 = Inset + porch;
        float d = (r.depth - Inset - z0) * Mathf.Lerp(InnShortest, 1f, shorter), plinth = 0.5f, wall = 1.6f, eave = plinth + wall, rise = Mathf.Lerp(3f, 3.4f, grown);
        if (hump)
        {
            float hw = full - w - 0.2f, hx = right ? Inset : Inset + w + 0.2f;
            Hump(r, hx, z0 + 0.8f, hw, Mathf.Min(InnHumpDeep, d - 1f), InnHumpHigh, 2, float.NaN);
            KelpCourses(r, hx + 0.05f, hw - 0.1f, z0 + 0.8f + EndArchIn + 0.05f, Mathf.Min(InnHumpDeep, d - 1f) - EndArchIn * 2f - 0.1f, InnHumpHigh + 0.2f, 2, v.age == 3);
        }
        else if (full - w > InnScreenRoom)
        {
            float sx = right ? Inset + 0.15f : Inset + full - 0.15f;
            PlateWall(r, new Vector3(sx, 0f, z0), false, Mathf.Min(InnScreenLong, d), 0f, 1.7f, right ? -1f : 1f, 0f, 0f);
        }
        float door = w * 0.5f + (Mathf.FloorToInt(other * 2.999f) - 1) * InnDoorOff, doorHalf = 0.7f, mid = x0 + w * 0.5f;
        KitParts.Wall(r, Vertebra, null, null, new Vector3(x0, 0f, z0), true, w, plinth, 0.45f, 0f, new KitOpening(door - doorHalf, doorHalf * 2f, 2.1f));
        KitParts.Wall(r, Vertebra, null, null, new Vector3(x0, 0f, z0 + d - 0.45f), true, w, plinth, 0.45f, 0f);
        KitParts.Wall(r, Vertebra, null, null, new Vector3(x0, 0f, z0 + 0.45f), false, d - 0.9f, plinth, 0.45f, 0f);
        KitParts.Wall(r, Vertebra, null, null, new Vector3(x0 + w - 0.45f, 0f, z0 + 0.45f), false, d - 0.9f, plinth, 0.45f, 0f);
        float roofX = x0 - 0.1f, roofW = w + 0.2f, roofRise = rise + 0.3f, sideMat = eave + RoofUnder(roofX, roofW, roofRise, RoofBends, x0 + 0.15f + MatBehind) + 0.04f;
        PlateWall(r, new Vector3(x0, 0f, z0 + 0.15f), true, w, plinth, wall, -1f, x0 + door - doorHalf - DoorJamb, x0 + door + doorHalf + DoorJamb, LightGap, eave + 0.1f);
        PlateWall(r, new Vector3(x0, 0f, z0 + d - 0.15f), true, w, plinth, wall, 1f, 0f, 0f, LightGap, eave + 0.1f);
        PlateWall(r, new Vector3(x0 + 0.15f, 0f, z0 + 0.45f), false, d - 0.9f, plinth, wall, -1f, 0f, 0f, LightGap, sideMat);
        PlateWall(r, new Vector3(x0 + w - 0.15f, 0f, z0 + 0.45f), false, d - 0.9f, plinth, wall, 1f, 0f, 0f, LightGap, sideMat);
        float half = w * 0.5f - 0.35f, front = z0 + 0.3f, back = z0 + d - 0.3f;
        for (int i = 0; i < 4; i++)
        {
            float z = front + (back - front) * i / 3f;
            bool end = i == 0 || i == 3;
            KitParts.Arch(r, Rib, null, x0 + 0.2f + (end ? 0f : UnderKelp), x0 + w - 0.2f - (end ? 0f : UnderKelp), z, 0.3f, eave, 0f, rise - (end ? 0f : UnderKelp), 0.3f);
        }
        float roofFrom = front + 0.2f, roofDeep = back - front - 0.4f;
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(roofX, eave, roofFrom), roofW, roofDeep, roofRise, true, 1f, RoofBends);
        KelpCourses(r, x0 - 0.1f, w + 0.2f, roofFrom, roofDeep, rise + 0.3f, 2 + v.age % 3, false, eave);
        GablePlates(r, mid, half, front + 0.2f, eave, rise - 0.2f, true, MatBehind, LightGap);
        GablePlates(r, mid, half, back - 0.2f, eave, rise - 0.2f, true, -MatBehind, LightGap);
        RoofGable(r, roofX, roofW, roofRise, RoofBends, eave, front + 0.2f + MatBehind + 0.04f, x0 + FillIn, x0 + w - FillIn);
        RoofGable(r, roofX, roofW, roofRise, RoofBends, eave, back - 0.2f - MatBehind - 0.04f, x0 + FillIn, x0 + w - FillIn);
        float cz = z0 + d * 0.5f + (moved - 0.5f) * InnHearthMoves, top = eave + rise + 0.3f;
        r.Begin(KitPart.Footing, Vertebra);
        for (int k = 0; k < InnStack; k++)
            r.Add(SolidShape.Round, Vertebra, new Vector3(mid, top - 0.5f + k * 0.4f, cz), new Vector3(0.95f - k * 0.05f, 0.42f, 0.95f - k * 0.06f), Quaternion.Euler(0f, k * 35f, 0f));
        float px = x0 + door, ph = Mathf.Lerp(1f, 1.3f, other);
        KitParts.Arch(r, Rib, Vertebra, px - ph, px + ph, Inset + 0.2f, 0.22f, 0f, 0.4f, 2.2f, 0.2f);
        KitParts.Arch(r, Rib, Vertebra, px - ph, px + ph, z0 - 0.1f, 0.22f, 0f, 0.4f, 2.2f, 0.2f);
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(px - ph - 0.2f, 1.6f, Inset), ph * 2f + 0.4f, z0 - Inset + 0.05f, 1.15f, true, 1f, 4);
        KitParts.Post(r, Rib, new Vector3(px - doorHalf - DoorJamb * 0.5f, 0f, z0 + 0.15f), 2.1f + Lintel, DoorJamb);
        KitParts.Post(r, Rib, new Vector3(px + doorHalf + DoorJamb * 0.5f, 0f, z0 + 0.15f), 2.1f + Lintel, DoorJamb);
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(px - doorHalf - DoorJamb - 0.1f, 2.1f, z0 + 0.07f), new Vector3(px + doorHalf + DoorJamb + 0.1f, 2.1f + Lintel, z0 + 0.23f));
        r.Door(px, doorHalf * 2f, 2.1f, Inset);
        WalledRoom(r, x0, z0, x0 + w, z0 + d, InnWall);
        EnterBy(r, px, z0, doorHalf * 2f, 2.1f, z0 + InnWall + KitRecipe.Body + 0.05f);
        float signX = door < w * 0.5f ? x0 + w - 1.4f : x0 + 0.3f;
        KitBuildings.Sign(r, Rib, Rib, Vertebra, new Vector3(signX, 2.4f, 0.15f), 1f, SolidShape.Round, new Vector3(0.22f, 0.3f, 0.22f));
        r.sign = "a tankard";
        KitBuildings.Inner(r, Shingle, null, x0, Inset, w, z0 + d - Inset, 0.45f, 0f);
        r.Place(KitBuildings.Furniture(Id, "try-pot hearth"), mid, cz, 0f);
        var bench = KitBuildings.Furniture(Id, "jawbone bench");
        r.Place(bench, mid, cz - 1.7f, 0f);
        r.Place(bench, mid, cz + 1.7f, 0f);
        r.Place(KitBuildings.Furniture(Id, "shoulder-blade table"), x0 + 1.6f, z0 + 2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "vertebra stool"), x0 + 1.6f, z0 + 3f, 0f);
        var bed = KitBuildings.Furniture(Id, "rib cradle bed");
        r.Place(bed, x0 + 1.7f, z0 + d - 1.2f, 0f);
        r.Place(bed, x0 + w - 1.7f, z0 + d - 1.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "oil lamp"), x0 + w - 1.2f, z0 + 1.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "baleen chest"), mid, z0 + d - 0.9f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Baleen, new Vector3(x0, 0f, z0), new Vector3(x0 + w, eave, z0 + d));
        r.Block(SolidShape.Prism, Kelp, new Vector3(x0, eave, z0), new Vector3(x0 + w, eave + rise + 0.3f, z0 + d));
    }

    const float InnWall = 0.5f;

    static void PlateWall(KitRecipe r, Vector3 lo, bool alongX, float length, float y0, float high, float outward, float gapFrom, float gapTo, float plateGap = PlateGap, float matTo = float.NaN)
    {
        Vector3 P(float along, float y, float off) => alongX ? new Vector3(lo.x + along, y, lo.z + off) : new Vector3(lo.x + off, y, lo.z + along);
        Vector3 S(float along, float y, float off) => alongX ? new Vector3(along, y, off) : new Vector3(off, y, along);
        float gapLo = gapFrom - (alongX ? lo.x : lo.z), gapHi = gapTo - (alongX ? lo.x : lo.z);
        r.Begin(KitPart.Screen, Baleen);
        int n = Mathf.FloorToInt((length + plateGap) / (PlateWide + plateGap));
        float from = (length - (n * (PlateWide + plateGap) - plateGap)) * 0.5f;
        for (int i = 0; i < n; i++)
        {
            float a = from + i * (PlateWide + plateGap), b = a + PlateWide;
            if (gapHi > gapLo && b > gapLo && a < gapHi) continue;
            float top = y0 + high - (i % 2 == 1 ? PlateRagged : 0f) - (plateGap > PlateGap && i % 3 == 2 ? PlateRagged * 2f : 0f);
            r.Add(SolidShape.Box, Baleen, P((a + b) * 0.5f, (y0 + top) * 0.5f, 0f), S(PlateWide, top - y0, PlateThick * 2f), Quaternion.identity);
        }
        float mat = -outward * MatBehind, rail = outward * (PlateThick + 0.035f);
        r.Begin(KitPart.Panel, Rye);
        float matLo = float.IsNaN(matTo) ? y0 + high * 0.055f : y0 - 0.02f, matHi = float.IsNaN(matTo) ? y0 + high * 0.905f : matTo;
        foreach (var (a, b) in Spans(length, gapLo, gapHi))
            r.Add(SolidShape.Box, Rye, P((a + b) * 0.5f, (matLo + matHi) * 0.5f, mat), S(b - a, matHi - matLo, 0.04f), Quaternion.identity);
        r.Begin(KitPart.Beam, Rib);
        foreach (var (a, b) in Spans(length, gapLo, gapHi))
            r.Add(SolidShape.Box, Rib, P((a + b) * 0.5f, y0 + RailHigh, rail), S(b - a, 0.09f, 0.07f), Quaternion.identity);
    }

    static float RoofUnder(float x0, float wide, float rise, int bends, float x)
    {
        float half = wide * 0.5f, t = Mathf.Clamp01(1f - Mathf.Abs(x - x0 - half) / half) * bends;
        int b = Mathf.Min(bends - 1, Mathf.FloorToInt(t));
        float y0 = rise * Mathf.Sin((float)b / bends * Mathf.PI * 0.5f), y1 = rise * Mathf.Sin((b + 1f) / bends * Mathf.PI * 0.5f);
        return Mathf.Lerp(y0, y1, t - b);
    }

    static void RoofGable(KitRecipe r, float x0, float wide, float rise, int bends, float eave, float z, float from, float to, bool acrossZ = false)
    {
        r.Begin(KitPart.Panel, Rye);
        float half = wide * 0.5f, mid = x0 + half;
        Vector3 P(float along, float y, float plane) => acrossZ ? new Vector3(plane, y, along) : new Vector3(along, y, plane);
        for (int side = -1; side <= 1; side += 2)
            for (int b = 0; b < bends; b++)
            {
                float xa = mid + side * half * (1f - (float)b / bends), xb = mid + side * half * (1f - (b + 1f) / bends);
                float lo = Mathf.Max(Mathf.Min(xa, xb) - FillOverlap, from), hi = Mathf.Min(Mathf.Max(xa, xb) + FillOverlap, to);
                if (hi - lo < 0.02f) continue;
                float ya = eave + RoofUnder(x0, wide, rise, bends, lo), yb = eave + RoofUnder(x0, wide, rise, bends, hi);
                r.Box(Rye, Vector3.Min(P(lo, eave - GableFillUnder, z - 0.02f), P(hi, Mathf.Min(ya, yb), z + 0.02f)), Vector3.Max(P(lo, eave - GableFillUnder, z - 0.02f), P(hi, Mathf.Min(ya, yb), z + 0.02f)));
                float dx = hi - lo, dy = yb - ya, len = Mathf.Sqrt(dx * dx + dy * dy), deep = Mathf.Abs(dy) + 0.06f;
                var down = new Vector3(dy, -dx, 0f) / Mathf.Max(len, 1e-4f) * (deep * 0.5f);
                if (down.y > 0f) down = -down;
                var centre = P((lo + hi) * 0.5f + down.x, (ya + yb) * 0.5f + down.y, z);
                if (acrossZ) r.Add(SolidShape.Box, Rye, centre, new Vector3(0.04f, deep, len + 0.02f), Quaternion.Euler(-Mathf.Atan2(dy, dx) * Mathf.Rad2Deg, 0f, 0f));
                else r.Add(SolidShape.Box, Rye, centre, new Vector3(len + 0.02f, deep, 0.04f), Quaternion.Euler(0f, 0f, Mathf.Atan2(dy, dx) * Mathf.Rad2Deg));
            }
    }

    const float GableFillUnder = 0.02f, FillIn = 0.3f, FillOverlap = 0.06f;
    const int RoofBends = 6;

    static (float, float)[] Spans(float length, float gapLo, float gapHi) =>
        gapHi > gapLo ? new[] { (0.05f, gapLo), (gapHi, length - 0.05f) } : new[] { (0.05f, length - 0.05f) };

    static void GablePlates(KitRecipe r, float mid, float half, float z, float spring, float crown, bool alongX = true, float matBehind = 0f, float plateGap = PlateGap)
    {
        if (matBehind != 0f) GableMat(r, mid, half, z + matBehind, spring, crown, alongX);
        r.Begin(KitPart.Screen, Baleen);
        int n = Mathf.FloorToInt((half * 2f + plateGap) / (PlateWide + plateGap));
        float from = mid - (n * (PlateWide + plateGap) - PlateGap) * 0.5f;
        for (int i = 0; i < n; i++)
        {
            float a = from + i * (PlateWide + plateGap), b = a + PlateWide;
            float top = Mathf.Min(ArchHigh(mid, half, spring, crown, a), ArchHigh(mid, half, spring, crown, b)) - (i % 2 == 1 ? PlateRagged : 0f);
            if (top <= spring + 0.2f) continue;
            if (alongX) r.Box(Baleen, new Vector3(a, spring, z - PlateThick), new Vector3(b, top, z + PlateThick));
            else r.Box(Baleen, new Vector3(z - PlateThick, spring, a), new Vector3(z + PlateThick, top, b));
        }
        if (matBehind == 0f) return;
        r.Begin(KitPart.Beam, Rib);
        float railY = spring + crown * GableRail, railHalf = half * GableRailWide, railZ = z - Mathf.Sign(matBehind) * (PlateThick + 0.05f);
        if (alongX) r.Box(Rib, new Vector3(mid - railHalf, railY, railZ - 0.04f), new Vector3(mid + railHalf, railY + 0.1f, railZ + 0.04f));
        else r.Box(Rib, new Vector3(railZ - 0.04f, railY, mid - railHalf), new Vector3(railZ + 0.04f, railY + 0.1f, mid + railHalf));
    }

    static void GableMat(KitRecipe r, float mid, float half, float z, float spring, float crown, bool alongX)
    {
        r.Begin(KitPart.Panel, Rye);
        for (int i = 0; i < GableMatStrips; i++)
        {
            float a = mid - half * 0.9f + half * 1.8f * i / GableMatStrips, b = a + half * 1.8f / GableMatStrips;
            float top = Mathf.Min(ArchHigh(mid, half, spring, crown, a), ArchHigh(mid, half, spring, crown, b)) - 0.1f;
            if (top <= spring + 0.2f) continue;
            if (alongX) r.Box(Rye, new Vector3(a, spring, z - 0.02f), new Vector3(b, top, z + 0.02f));
            else r.Box(Rye, new Vector3(z - 0.02f, spring, a), new Vector3(z + 0.02f, top, b));
        }
    }

    const int InnGrowth = 94, InnStack = 6;
    const float InnHumpShare = 0.45f, InnBesideHump = 0.68f, InnHumpDeep = 5f, InnHumpHigh = 2.4f, InnNarrowest = 0.84f, InnShortest = 0.8f, InnScreenRoom = 0.7f, InnScreenLong = 4.5f;
    const float InnDoorOff = 1.6f, InnHearthMoves = 2f;


    static void BoneStore(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, StoreGrowth), other = Seeded.Unit(r.seed, StoreGrowth + 1);
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, x0 = Inset, z0 = Inset, high = 5.2f, thick = 0.6f, rise = Mathf.Min(Mathf.Lerp(2.9f, 3.4f, grown), w * 0.35f);
        float door = w * 0.5f, apart = Mathf.Lerp(2.6f, 3.4f, other);
        var front = new[] { new KitOpening(door - 1.1f, 2.2f, 2.6f), new KitOpening(door - 0.8f, 1.6f, 1.5f, 3.2f), new KitOpening(1.2f, 0.4f, 0.8f, 1.4f), new KitOpening(w - 1.6f, 0.4f, 0.8f, 1.4f) };
        var sides = new System.Collections.Generic.List<KitOpening>();
        for (float z = 2f; z < d - 2f; z += apart) sides.Add(new KitOpening(z, 0.4f, 0.8f, 3.6f));
        r.Bones = BoneForm.Plain;
        KitBuildings.Shell(r, Vertebra, null, null, x0, z0, w, d, high, thick, 0f, front, null, sides.ToArray(), sides.ToArray());
        r.Bones = BoneForm.Fitted;
        var frontGaps = System.Array.ConvertAll(front, o => new Vector4(o.at, o.at + o.wide, o.sill, o.sill + o.high));
        var sideGaps = sides.ConvertAll(o => new Vector4(thick + o.at, thick + o.at + o.wide, o.sill, o.sill + o.high)).ToArray();
        DrumFace(r, new Vector3(x0, 0f, z0), true, w, high, -1f, r.seed, StoreDrum, frontGaps);
        CoursedFace(r, new Vector3(x0, 0f, z0 + d), true, w, high, 1f, r.seed + 1, StoreBlock);
        CoursedFace(r, new Vector3(x0, 0f, z0), false, d, high, -1f, r.seed + 2, StoreBlock, sideGaps);
        CoursedFace(r, new Vector3(x0 + w, 0f, z0), false, d, high, 1f, r.seed + 3, StoreBlock, sideGaps);
        BoneWalled(r, x0, z0, w, d, high, r.seed);
        KitParts.Beam(r, Rib, new Vector3(x0 + 0.2f, 2.9f, z0 - 0.12f), new Vector3(x0 + w - 0.2f, 2.9f, z0 - 0.12f), 0.24f, false);
        float dx = x0 + door;
        KitParts.Post(r, Rib, new Vector3(dx - 1.18f, 0f, z0 - 0.1f), 2.6f + Lintel, 0.16f);
        KitParts.Post(r, Rib, new Vector3(dx + 1.18f, 0f, z0 - 0.1f), 2.6f + Lintel, 0.16f);
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(dx - 1.4f, 2.6f, z0 - 0.2f), new Vector3(dx + 1.4f, 2.6f + Lintel, z0 + 0.02f));
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(dx - 0.95f, 3.05f, z0 - 0.3f), new Vector3(dx + 0.95f, 3.2f, z0 + 0.02f));
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(dx - 0.95f, 4.7f, z0 - 0.15f), new Vector3(dx + 0.95f, 4.82f, z0 + 0.02f));
        float front0 = z0 + 0.3f, back0 = z0 + d - 0.3f, half = w * 0.5f - 0.3f;
        for (int i = 0; i < 4; i++)
        {
            float z = front0 + (back0 - front0) * i / 3f;
            bool end = i == 0 || i == 3;
            KitParts.Arch(r, Rib, null, x0 + 0.3f + (end ? 0f : UnderKelp), x0 + w - 0.3f - (end ? 0f : UnderKelp), z, 0.3f, high, 0f, rise - 0.2f - (end ? 0f : UnderKelp), 0.3f);
        }
        float roofFrom = front0 + 0.2f, roofDeep = back0 - front0 - 0.4f;
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(x0 - 0.2f, high, roofFrom), w + 0.4f, roofDeep, rise, true, 1f, 6);
        KelpCourses(r, x0 - 0.2f, w + 0.4f, roofFrom, roofDeep, rise, 2 + v.age % 3, false, high);
        GablePlates(r, x0 + w * 0.5f, half - 0.15f, front0 + 0.2f, high, rise - 0.45f, true, MatBehind);
        GablePlates(r, x0 + w * 0.5f, half - 0.15f, back0 - 0.2f, high, rise - 0.45f, true, -MatBehind);
        float hy = high + rise * 0.45f;
        var hook = new Vector3(dx, hy, 0.15f);
        KitParts.Beam(r, Rib, new Vector3(dx, hy, front0 + 2.2f), hook, 0.3f, false);
        KitParts.Beam(r, Rib, new Vector3(dx, high - 0.6f, z0 - 0.05f), new Vector3(dx, hy - 0.05f, 0.5f), 0.18f);
        KitParts.Beam(r, CityLooks.Rope, hook, hook - Vector3.up * 2.6f, 0.04f);
        r.Begin(KitPart.Panel, Baleen);
        r.Add(SolidShape.Box, Baleen, hook - Vector3.up * 3f, new Vector3(0.7f, 0.8f, 0.12f), Quaternion.identity);
        r.Door(dx, 2.2f, 2.6f, z0);
        BoneDoors.Store(r, dx, z0, 2.2f, 2.6f);
        r.Block(SolidShape.Box, Vertebra, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Prism, Kelp, new Vector3(x0 - 0.2f, high, z0), new Vector3(x0 + w + 0.2f, high + rise, z0 + d));
        r.Shut("a store: its doors kept shut on the bones and baleen inside");
    }

    const int StoreGrowth = 100;
    const float StoreBlock = 3.1f, StoreDrum = 1.6f;


    static void BoneGarden(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, cx = w * 0.5f, edge = 0.5f, gate = 1.6f;
        float turn = (Seeded.Unit(r.seed, GardenGrowth) - 0.5f) * 16f, tall = Mathf.Lerp(4.8f, 5.8f, Seeded.Unit(r.seed, GardenGrowth + 1));
        r.Place(KitBuildings.Furniture(Id, "jaw gate"), cx, 0.35f, 0f, 0f);
        r.Door(cx, 2f, 3f, 0.35f, 0f);
        r.Begin(KitPart.Footing, Vertebra);
        r.Bones = BoneForm.AlongY;
        int n = 0;
        void Ring(float x, float z)
        {
            float size = GardenRing * (0.85f + 0.3f * Seeded.Unit(r.seed, GardenGrowth + 10 + n));
            r.Add(SolidShape.Round, Vertebra, new Vector3(x, size * 0.3f, z), new Vector3(size, size * 0.6f, size), Quaternion.identity);
            if (Seeded.Unit(r.seed, GardenGrowth + 300 + n) < GardenStacked)
            {
                float upper = size * (0.7f + 0.2f * Seeded.Unit(r.seed, GardenGrowth + 400 + n));
                r.Add(SolidShape.Round, Vertebra, new Vector3(x, size * 0.6f + upper * 0.3f, z), new Vector3(upper, upper * 0.6f, upper), Quaternion.Euler(0f, n * 41f, 0f));
            }
            n++;
        }
        for (float x = edge; x < w - edge + 0.01f; x += GardenStep)
        {
            if (x + 0.4f < cx - gate || x - 0.4f > cx + gate) Ring(x, 0.55f);
            Ring(x, d - 0.55f);
        }
        for (float z = edge + GardenStep; z < d - edge - 0.3f; z += GardenStep)
        {
            Ring(0.55f, z);
            Ring(w - 0.55f, z);
        }
        r.Bones = BoneForm.Fitted;
        float skullZ = d * 0.68f, sw = Mathf.Min(6f, w * 0.26f), sd = sw * 0.75f;
        KitParts.Floor(r, Shingle, new Vector3(cx - 1f, 0f, 0.7f), new Vector3(cx + 1f, 0.04f, skullZ - sd * 0.5f));
        KitParts.RoundFloor(r, Shingle, new Vector3(cx, 0f, skullZ), sw * 0.85f, 0.04f);
        var q = Quaternion.Euler(0f, turn, 0f);
        r.Begin(KitPart.Footing, Vertebra);
        r.Add(SolidShape.Dome, Vertebra, new Vector3(cx, 0.9f, skullZ + sd * 0.1f), new Vector3(sw, 1.8f, sd * 0.8f), q);
        r.Add(SolidShape.Pyramid, Vertebra, new Vector3(cx, 0.35f, skullZ) + q * new Vector3(0f, 0f, -sd * 0.7f), new Vector3(sw * 0.45f, sd * 0.9f, 0.7f), q * Quaternion.Euler(-90f, 0f, 0f));
        foreach (float s in new[] { -1f, 1f })
            KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(cx + s * sw * 0.32f - 0.25f, 0.55f, skullZ - sd * 0.32f), new Vector3(cx + s * sw * 0.32f + 0.25f, 0.95f, skullZ - sd * 0.28f));
        foreach (float s in new[] { -1f, 1f })
        {
            var foot = new Vector3(cx + s * (sw * 0.5f + 1.2f), 0f, skullZ);
            var bend = foot + new Vector3(-s * 0.15f, tall * 0.62f, 0f);
            var tip = foot + new Vector3(-s * (1f + sw * 0.2f), tall * 0.92f, 0f);
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, foot - new Vector3(0.35f, 0f, 0.35f), foot + new Vector3(0.35f, 0.4f, 0.35f));
            KitParts.Beam(r, Rib, foot + Vector3.up * 0.3f, bend, 0.38f);
            KitParts.Beam(r, Rib, bend, tip, 0.3f);
        }
        float gx0 = 1.6f, gx1 = cx - 2f, gz0 = 2.6f, gz1 = d - 2f;
        int cols = Mathf.Max(2, Mathf.FloorToInt((gx1 - gx0) / 2.2f)), rows = Mathf.Max(2, Mathf.FloorToInt((gz1 - gz0) / 3.2f));
        int g = 0;
        for (int i = 0; i < cols; i++)
            for (int j = 0; j < rows; j++)
                foreach (float s in new[] { -1f, 1f })
                {
                    float gx = gx0 + (gx1 - gx0) * (i + 0.5f) / cols, gz = gz0 + (gz1 - gz0) * (j + 0.5f) / rows;
                    float x = s < 0 ? gx : w - gx;
                    if (Mathf.Abs(gz - skullZ) < sd * 0.5f + 1.2f && Mathf.Abs(x - cx) < sw * 0.5f + 3.2f) continue;
                    float age = Seeded.Unit(r.seed, GardenGrowth + 500 + g);
                    KitParts.Footing(r, Shingle, new Vector3(x, 0f, gz), 0.35f, 0.3f, r.seed + g++, 5);
                    KitParts.Arch(r, Rib, null, x - 0.55f, x + 0.55f, gz - 0.7f, 0.12f, 0f, 0f, Mathf.Lerp(1.1f, 1.9f, age), 0.11f, true, GraveSegments);
                }
        r.Block(SolidShape.Box, Shingle, new Vector3(0.1f, 0f, 0.1f), new Vector3(w - 0.1f, 0.45f, d - 0.1f));
        r.Block(SolidShape.Dome, Vertebra, new Vector3(cx - sw * 0.5f, 0f, skullZ - sd * 0.5f), new Vector3(cx + sw * 0.5f, 1.8f, skullZ + sd * 0.5f));
        r.Shut("the keepers' ground in the open, walked into under its jaw gate, with no roof");
    }

    const int GardenGrowth = 105;
    const float GardenRing = 0.8f, GardenStep = 1.15f, GardenStacked = 0.55f;
    const int GraveSegments = 3;


    static void FishLanding(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, LandingGrowth), hung = Seeded.Unit(r.seed, LandingGrowth + 1);
        int stairSide = Mathf.FloorToInt(Seeded.Unit(r.seed, LandingGrowth + 2) * 2.999f);
        bool shade = Seeded.Unit(r.seed, LandingGrowth + 3) < 0.75f, twoFrames = Seeded.Unit(r.seed, LandingGrowth + 4) < 0.5f;
        float w = r.frontage, d = r.depth, cx = w * 0.5f, deck = 0.9f, dw = Mathf.Min(Mathf.Lerp(2.8f, 3.6f, grown), w - 1.2f), dx0 = cx - dw * 0.5f, start = 1.4f;
        float stairAt = cx + (stairSide - 1) * (dw * 0.5f - LandingStair * 0.5f);
        KitParts.Stair(r, Vertebra, null, new Vector3(stairAt - LandingStair * 0.5f, 0f, 0.4f), LandingStair, start - 0.4f, 0f, deck, true);
        r.Begin(KitPart.Footing, Vertebra);
        r.Bones = BoneForm.AlongY;
        for (float z = start + 0.3f; z < d - 0.2f; z += 2.2f)
            foreach (float x in new[] { dx0 + 0.3f, dx0 + dw - 0.3f })
            {
                r.Add(SolidShape.Round, Vertebra, new Vector3(x, 0.21f, z), new Vector3(0.66f, 0.42f, 0.66f), Quaternion.identity);
                r.Add(SolidShape.Round, Vertebra, new Vector3(x, 0.6f, z), new Vector3(0.56f, 0.38f, 0.56f), Quaternion.Euler(0f, 40f, 0f));
            }
        r.Bones = BoneForm.Fitted;
        KitParts.Beam(r, Rib, new Vector3(dx0 + 0.3f, deck - 0.06f, start), new Vector3(dx0 + 0.3f, deck - 0.06f, d - 0.2f), 0.12f, false);
        KitParts.Beam(r, Rib, new Vector3(dx0 + dw - 0.3f, deck - 0.06f, start), new Vector3(dx0 + dw - 0.3f, deck - 0.06f, d - 0.2f), 0.12f, false);
        r.Bones = BoneForm.Plain;
        KitParts.Decking(r, Rib, new Vector3(dx0, deck, start), dw, d - 0.2f - start, 0.08f, 0.35f, true);
        r.Bones = BoneForm.Fitted;
        float top = deck + 0.08f, table = start + 2.5f;
        r.Place(KitBuildings.Furniture(Id, "shoulder-blade table"), cx, table, 90f, top);
        if (shade)
        {
            foreach (float z in new[] { table - 1f, table + 1f })
                KitParts.Arch(r, Rib, Vertebra, dx0 + 0.15f, dx0 + dw - 0.15f, z, 0.14f, top, 0.25f, 2.3f, 0.13f);
            KitParts.ShingleRoof(r, Kelp, null, new Vector3(dx0 - 0.1f, top + 1.75f, table - 1.25f), dw + 0.2f, 2.5f, 0.85f, true, 1f, 4);
        }
        var bollard = KitBuildings.Furniture(Id, "bone bollard");
        foreach (float z in new[] { d * 0.55f, d - 0.6f })
        {
            r.Place(bollard, dx0 + 0.3f, z, 0f, top);
            r.Place(bollard, dx0 + dw - 0.3f, z, 0f, top);
        }
        int frames = twoFrames ? 2 : 1;
        float f0 = d - 1.4f - (frames - 1) * 1.1f;
        for (int k = 0; k < frames; k++)
            KitParts.Arch(r, Rib, null, dx0 + 0.1f, dx0 + dw - 0.1f, f0 + k * 1.1f, 0.15f, top, 0f, 2.9f, 0.17f);
        int fish = Mathf.FloorToInt((dw - 1f) / LandingFishApart * Mathf.Lerp(0.5f, 1f, hung));
        for (int k = 0; k < frames; k++)
            foreach (float y in new[] { top + 2.3f, top + 1.6f })
                HungCatch(r, dx0 + 0.45f, dx0 + dw - 0.45f, y, f0 + k * 1.1f, fish);
        KitParts.Tub(r, Vertebra, new Vector3(dx0 + dw - 0.6f, top, start + 1.1f), 0.6f, 0.55f);
        if (v.age >= 2) KitParts.Tub(r, Vertebra, new Vector3(dx0 + 0.6f, top, start + 1.1f), 0.5f, 0.45f);
        r.Door(stairAt, LandingStair, 2.2f, 0.2f, 0f);
        r.Block(SolidShape.Box, Rib, new Vector3(dx0, 0f, start), new Vector3(dx0 + dw, deck + 0.1f, d - 0.2f));
        r.Shut("a deck in the open, walked onto up its steps, with no roof");
    }

    const int LandingGrowth = 93;
    const float LandingStair = 1.6f, LandingFishApart = 0.28f;

    public const float StairTread = 0.55f, StairRiser = 0.3f, StairDisc = 0.62f, StairFan = 0.5f, StairCore = 0.45f, StairWide = 3f, LandingHigh = 0.42f;
    const int StairGrowth = 150;

    public static int StairSteps(float depth) => Mathf.FloorToInt(depth / StairTread);

    public static float FlightDepth(int steps) => steps * StairTread + 0.02f;

    static void Stair(KitRecipe r) => FlightOf(r, true, true);

    public static KitRecipe Flight(int steps, int seed, bool head, bool foot, int rail = 0)
    {
        var r = new KitRecipe(Id, "vertebra stair", BuildingRole.Street, false, StairWide, FlightDepth(steps), seed);
        FlightOf(r, head, foot);
        if (rail != 0)
        {
            float x = rail < 0 ? RailIn : r.frontage - RailIn;
            var feet = new System.Collections.Generic.List<Vector3>();
            for (int k = 0; k < steps - 1; k += RailPostsEvery) feet.Add(new Vector3(x, k * StairRiser, (k + 0.5f) * StairTread));
            feet.Add(new Vector3(x, (steps - 1) * StairRiser, (steps - 0.5f) * StairTread));
            RibRail(r, feet);
        }
        return r;
    }

    public static KitRecipe Landing(float wide, float deep, int seed, bool rail = false)
    {
        var r = LandingOf(wide, deep, seed);
        if (rail)
        {
            var feet = new System.Collections.Generic.List<Vector3>();
            int n = Mathf.Max(1, Mathf.RoundToInt((deep - RailIn * 2f) / 1.3f));
            for (int i = 0; i <= n; i++) feet.Add(new Vector3(RailIn, LandingHigh - StairRiser, Mathf.Lerp(RailIn, deep - RailIn, i / (float)n)));
            RibRail(r, feet);
        }
        return r;
    }

    public const float RailIn = 0.18f, StairRailHigh = 0.95f;
    const int RailPostsEvery = 4;

    static void RibRail(KitRecipe r, System.Collections.Generic.List<Vector3> feet)
    {
        for (int i = 0; i < feet.Count; i++)
        {
            float u = Seeded.Unit(r.seed, StairGrowth + 60 + i), high = StairRailHigh + StairRiser + (u - 0.5f) * 0.1f;
            KitParts.Post(r, Rib, feet[i], high, 0.12f);
            r.Begin(KitPart.Footing, Vertebra);
            r.Add(SolidShape.Round, Vertebra, feet[i] + Vector3.up * (high + 0.06f), new Vector3(0.24f, 0.16f, 0.24f), Quaternion.identity);
        }
        for (int i = 1; i < feet.Count; i++)
            KitParts.Beam(r, Rib, feet[i - 1] + Vector3.up * (StairRailHigh + StairRiser * 0.5f), feet[i] + Vector3.up * (StairRailHigh + StairRiser * 0.5f), 0.08f);
    }

    static KitRecipe LandingOf(float wide, float deep, int seed)
    {
        var r = new KitRecipe(Id, "stair landing", BuildingRole.Street, false, wide, deep, seed);
        r.Bones = BoneForm.AlongY;
        r.Begin(KitPart.Stair, Vertebra);
        int across = Mathf.Max(1, Mathf.RoundToInt((wide - 0.2f) / 1.2f)), along = Mathf.Max(1, Mathf.RoundToInt((deep - 0.2f) / 1.2f));
        float w = (wide - 0.2f) / across, d = (deep - 0.2f) / along;
        for (int i = 0; i < across; i++)
            for (int j = 0; j < along; j++)
            {
                float u = Seeded.Unit(seed, StairGrowth + 200 + i * 17 + j);
                r.Add(SolidShape.Box, Vertebra, new Vector3(0.1f + (i + 0.5f) * w, LandingHigh * 0.5f, 0.1f + (j + 0.5f) * d), new Vector3(w * Mathf.Lerp(0.94f, 1.02f, u), LandingHigh, d * Mathf.Lerp(0.94f, 1.02f, u)), Quaternion.Euler(0f, (u - 0.5f) * 10f, 0f));
            }
        r.Bones = BoneForm.Fitted;
        r.Shut("a landing of a stair");
        return r;
    }

    static void FlightOf(KitRecipe r, bool head, bool foot)
    {
        int steps = StairSteps(r.depth);
        LaidTreads(r, steps);
        if (head) StairHead(r, steps);
        if (foot) StairFoot(r);
        r.Block(SolidShape.Prism, Vertebra, new Vector3(0.3f, 0f, 0f), new Vector3(r.frontage - 0.3f, steps * StairRiser, r.depth), 90f);
        r.Shut("a street of steps");
    }

    static void LaidTreads(KitRecipe r, int steps)
    {
        float mid = r.frontage * 0.5f, half = r.frontage * 0.5f - 0.3f;
        for (int k = 0; k < steps; k++)
        {
            float top = (k + 1) * StairRiser, z0 = k * StairTread;
            if (k > 0) KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(mid - StairCore, 0f, z0), new Vector3(mid + StairCore, top - StairRiser * 0.5f, z0 + StairTread));
            r.Bones = BoneForm.AlongY;
            r.Begin(KitPart.Stair, Vertebra);
            for (int side = 0; side < 2; side++)
            {
                float u = Seeded.Unit(r.seed, StairGrowth + k * 2 + side);
                float wide = half * Mathf.Lerp(0.92f, 1.04f, u), x = mid + (side == 0 ? -1f : 1f) * (wide * 0.5f - 0.02f);
                float deep = StairDisc * Mathf.Lerp(0.95f, 1.08f, u), z = Mathf.Max(z0 + StairTread * 0.5f + (u - 0.5f) * 0.06f, deep * 0.5f + 0.12f);
                z = Mathf.Min(z, r.depth - deep * 0.5f - 0.12f);
                r.Add(SolidShape.Box, Vertebra, new Vector3(x, top - StairRiser * 0.5f, z), new Vector3(wide, StairRiser, deep), Quaternion.Euler(0f, (u - 0.5f) * 8f, 0f));
            }
            r.Bones = BoneForm.Fitted;
        }
    }

    static void StairHead(KitRecipe r, int steps)
    {
        float top = steps * StairRiser, head = steps * StairTread;
        KitParts.Arch(r, Rib, Vertebra, 0.55f, r.frontage - 0.55f, Mathf.Max(head - 0.3f, 0.3f), 0.26f, top, 0.35f, 2.6f, 0.22f);
    }

    static void StairFoot(KitRecipe r)
    {
        r.Bones = BoneForm.AlongY;
        r.Begin(KitPart.Stair, Vertebra);
        for (int i = 0; i < 2; i++)
        {
            float s = i == 0 ? -1f : 1f, x = r.frontage * 0.5f + s * (r.frontage * 0.5f - 0.45f);
            r.Add(SolidShape.Box, Vertebra, new Vector3(x, 0.07f, StairFan * 0.5f + 0.12f), new Vector3(0.6f, 0.14f, StairFan), Quaternion.Euler(0f, -s * 20f, 0f));
        }
        r.Bones = BoneForm.Fitted;
        foreach (float x in new[] { 0.2f, r.frontage - 0.2f })
        {
            KitParts.Post(r, Rib, new Vector3(x, 0f, StairFan + 0.15f), 0.8f, 0.16f);
            r.Begin(KitPart.Footing, Vertebra);
            r.Add(SolidShape.Round, Vertebra, new Vector3(x, 0.92f, StairFan + 0.15f), new Vector3(0.36f, 0.25f, 0.36f), Quaternion.identity);
        }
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
        r.Bones = BoneForm.AlongY;
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(0.2f, 0f, 0.2f), new Vector3(0.6f, 0.8f, 0.7f));
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(1.6f, 0f, 0.2f), new Vector3(2f, 0.8f, 0.7f));
        r.Bones = BoneForm.Plain;
        KitBuildings.Slab(r, KitPart.Plank, Rib, new Vector3(0.1f, 0.8f, 0.15f), new Vector3(2.1f, 0.88f, 0.8f));
        r.Bones = BoneForm.Fitted;
        KitParts.Arch(r, Rib, null, 0.1f, 2.1f, 1.2f, 0.1f, 0f, 0f, 2.1f, 0.1f, true, 3);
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

    static void Workshop(KitRecipe r)
    {
        var v = r.variant;
        bool long3 = v.tall == 1, awning = v.extra == 1;
        float full = r.frontage - Inset * 2f, grown = Seeded.Unit(r.seed, WorkshopGrowth);
        float w = full * Mathf.Lerp(0.85f, 1f, grown), side = Inset + (full - w) * 0.5f, rise = 2.8f + 0.3f * grown;
        float z0 = Inset + (awning ? WorkAwningDeep : 0.6f), d = Mathf.Min(r.depth - Inset - z0, long3 ? 6.6f : 5f);
        float front = z0 + EndArchIn, back = z0 + d - EndArchIn, spring = 0.4f, crown = rise - 0.4f, member = 0.28f;
        float x0 = side + 0.3f, x1 = side + w - 0.3f, mid = side + w * 0.5f;
        int ribs = long3 ? 3 : 2;
        for (int i = 0; i < ribs; i++)
        {
            float z = front + (back - front) * i / (ribs - 1);
            bool end = i == 0 || i == ribs - 1;
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(side, 0f, z - 0.3f), new Vector3(side + 0.6f, spring, z + 0.3f));
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(side + w - 0.6f, 0f, z - 0.3f), new Vector3(side + w, spring, z + 0.3f));
            KitParts.Arch(r, Rib, null, x0 + (end ? 0f : UnderKelp), x1 - (end ? 0f : UnderKelp), z, 0.3f, spring, 0f, crown - (end ? 0f : UnderKelp), member);
        }
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(side + 0.05f, 0f, front + 0.05f), w - 0.1f, back - front - 0.1f, rise + 0.2f, true, 1f, 6);
        KelpCourses(r, side + 0.05f, w - 0.1f, front + 0.05f, back - front - 0.1f, rise + 0.2f, 2 + v.age % 2, v.age == 3);
        EndPlates(r, mid, (x1 - x0) * 0.5f - member * 0.5f, back - 0.2f, spring, crown, float.NaN, 1f, (w - 0.1f) * 0.5f, rise + 0.2f);
        float benchX = v.door == 2 ? side + w - 1.35f : side + 0.15f;
        float workZ = awning ? Inset + 0.5f : front - 0.1f;
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(benchX, 0f, workZ), new Vector3(benchX + 0.25f, 0.7f, workZ + 0.5f));
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(benchX + 0.95f, 0f, workZ), new Vector3(benchX + 1.2f, 0.7f, workZ + 0.5f));
        KitBuildings.Slab(r, KitPart.Panel, Baleen, new Vector3(benchX - 0.05f, 0.7f, workZ - 0.05f), new Vector3(benchX + 1.25f, 0.78f, workZ + 0.55f));
        float blockX = v.door == 2 ? side + 0.75f : side + w - 0.75f;
        r.Begin(KitPart.Footing, Vertebra);
        r.Add(SolidShape.Round, Vertebra, new Vector3(blockX, 0.3f, workZ + 0.3f), new Vector3(0.9f, 0.6f, 0.9f), Quaternion.identity);
        for (int k = 0; k < 4; k++)
        {
            float x = x0 + 0.5f + k * 0.35f;
            r.Begin(KitPart.Panel, Baleen);
            r.Add(SolidShape.Box, Baleen, new Vector3(x, 0.9f, back - 0.9f), new Vector3(0.28f, 1.8f, 0.05f), Quaternion.Euler(-12f, 0f, 0f));
        }
        if (awning)
        {
            float az0 = Inset + 0.1f, az1 = front + 0.2f;
            for (int s = -1; s <= 1; s += 2)
            {
                float px = mid + s * (w * 0.5f - 0.35f);
                KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(px - 0.2f, 0f, az0 - 0.2f), new Vector3(px + 0.2f, 0.25f, az0 + 0.2f));
                KitParts.Beam(r, Rib, new Vector3(px, 0.25f, az0), new Vector3(px, 2.1f, az0), 0.12f);
            }
            KitParts.Beam(r, Rib, new Vector3(mid - w * 0.5f + 0.35f, 2.1f, az0), new Vector3(mid + w * 0.5f - 0.35f, 2.1f, az0), 0.12f);
            float run = az1 - az0, fall = 2.45f - 2.15f, len = Mathf.Sqrt(run * run + fall * fall);
            r.Begin(KitPart.ShingleRoof, Kelp);
            r.Add(SolidShape.Box, Kelp, new Vector3(mid, (2.15f + 2.45f) * 0.5f, (az0 + az1) * 0.5f), new Vector3(w - 0.4f, 0.08f, len), Quaternion.Euler(Mathf.Atan2(fall, run) * Mathf.Rad2Deg * -1f, 0f, 0f));
        }
        r.Door(mid, WorkDoor, crown * 0.7f, z0);
        float wb = KitRecipe.Body + 0.05f, roomFront = (awning ? front + 0.25f : workZ + 0.8f) + wb, roomBack = back - WorkStockDeep - wb;
        InnerFloor(r, x0 + 0.1f, front + 0.1f, x1 - 0.1f, back - 0.25f);
        float under = UnderTheArches(w, rise, x1 - x0, spring, crown, member, long3), wide = UnderTheArches(w, rise, x1 - x0, spring, crown, member, false);
        RoomsUnder(r, mid, roomFront, roomBack, under, long3 ? wide : under, (front + back) * 0.5f, member);
        r.Threshold(new Vector3(mid - WorkWay, FloorTop, front - ThresholdOut), new Vector3(mid + WorkWay, FloorTop + KitRecipe.HeadRoom, roomFront + 0.05f), front);
        r.Block(SolidShape.Prism, Kelp, new Vector3(side, 0f, z0), new Vector3(side + w, rise + 0.2f, z0 + d));
    }

    const int WorkshopGrowth = 88;
    const float WorkAwningDeep = 1.8f, WorkDoor = 1.2f, WorkWay = 0.35f, WorkStockDeep = 1.15f;
}

using UnityEngine;

// The bone city on the whalefall (C31, C36; the design's A.4), built without wood: rib arches frame every roof, vertebrae are its footings and stools, baleen its screens and shutters, dried kelp its thatch laid to the ground, beach rye its mats, grey shingle its floors. This file is its catalog: every kind of building, piece of furniture and thing before a house, each with its size, what it is for and what it tells, and the method that makes it, which stands in the BoneCity file named for it.
public static class BoneKit
{
    public const string Id = "bone";

    public static readonly KitCity City = BoneFace.Filled(new KitCity(Id, "whalefall", "city", "the bone city", "letters scratched into a bone board and rubbed with soot, as the whalers scratch their bone",
        new[]
        {
            new KitType("rib house", BuildingRole.House, false, 5f, 9f, BoneCityHouses.House, "rib arches on vertebra feet, kelp thatch laid over them to the ground, baleen ends"),
            new KitType("kelp hut", BuildingRole.PoorHouse, false, 4f, 6f, BoneCityHuts.KelpHut, "a round hut of short ribs leaning together on a ring of vertebrae, kelp heaped over them to a point, a low rib porch at its door"),
            new KitType("rib hall", BuildingRole.Great, true, 20f, 60f, BoneCityGreat.Hall, "the great building: paired ribs 18 m high, open sided, a spine of vertebrae along the top, lit from inside at night"),
            new KitType("rib bay market", BuildingRole.Market, true, 16f, 12f, BoneCityGreat.Market, "the widest bay between two rib lanes: ribs across it, kelp awnings over the stalls"),
            new KitType("spine slip", BuildingRole.Shipyard, false, CityThemes.YardWide, CityThemes.YardDeep, BoneCitySlip.Slip, "the yard where the ship is built: a way of vertebrae from the street down to the water, keel blocks and rib shores under her, tall rib frames over her, rib sheer legs at its head, ribs, bought planks, baleen and vertebrae stacked beside her"),
            new KitType("try-works", BuildingRole.Works, true, 10f, 12f, BoneCityWorks.TryWorks, "fire pits under a bone frame, the try-pots smoking black, a vertebra chimney and a harpoon rack") { zone = CityZone.Waterfront, trade = "whaler", smoky = true, noisy = true, water = true },
            new KitType("baleen screen-house", BuildingRole.Works, true, 8f, 12f, BoneCityWorks.ScreenHouse, "walls of standing baleen plates on a vertebra plinth, the light in strips; where the baleen is split and stood into screens") { trade = "baleen maker" },
            new KitType("oil store", BuildingRole.Works, false, 8f, 10f, BoneCityWorks.OilStore, "a half-sunk vault of vertebra walls roofed with a jaw bone") { trade = "whaler" },
            new KitType("kelp drying racks", BuildingRole.Works, false, 4f, 20f, BoneCityWorks.Racks, "long bone trestles hung with kelp, everywhere") { zone = CityZone.Waterfront, water = true },
            new KitType("bone carver", BuildingRole.Shop, true, 5f, 9f, BoneCityShops.BoneCarver, "a yard under a kelp awning on four rib posts before a low humped workroom, the carver's bench in the open") { sign = "a carved rib", word = "bone shop" },
            new KitType("oil seller", BuildingRole.Shop, true, 5f, 9f, BoneCityShops.OilSeller, "a cool narrow vault of coursed vertebrae under a flat roof of shoulder blades, its oil pots in a lean-to at its side") { sign = "a lamp", word = "oil shop" },
            new KitType("baleen maker", BuildingRole.Shop, true, 5f, 9f, BoneCityShops.BaleenMaker, "a tall house of coursed vertebrae, slit windows down its sides, rib arches across it under a steep kelp roof whose ridge runs along the street, baleen gables at its ends; combs and screens made inside") { sign = "a comb", word = "baleen shop" },
            new KitType("fishmonger", BuildingRole.Shop, true, 5f, 9f, BoneCityShops.Fishmonger, "no walls: a flat kelp awning on six rib posts over a shingle floor, a bone counter at the front, a drying frame and brine pots behind, a baleen screen at the back") { sign = "a fish", word = "fish shop" },
            new KitType("inn", BuildingRole.Shop, true, 10f, 14f, BoneCityShops.Inn, "a long low house of four arches over baleen walls on a vertebra plinth, a try-pot hearth in the middle under a smoke stack, jawbone benches and rye beds, a rib porch at its door") { zone = CityZone.Waterfront, sign = "a tankard", word = "inn" },
            new KitType("bone store", BuildingRole.Store, false, 10f, 16f, BoneCityWorks.BoneStore, "two floors of coursed vertebra walls under a kelp roof with baleen gables, a loading door above the door and a rib hoist out over the street") { floors = 2 },
            new KitType("bone garden", BuildingRole.Sacred, false, 24f, 24f, BoneCityGreat.BoneGarden, "the keepers' ground behind its jaw gate: a ring of vertebrae, rows of rib graves over shingle cairns either side of a raked path, a whale's skull at its heart"),
            new KitType("fish landing", BuildingRole.Works, false, 6f, 12f, BoneCityWorks.FishLanding, "a deck of rib slats on vertebra piers walked out over the beach, a gutting table, bollards and a drying frame at its end") { zone = CityZone.Waterfront, trade = "fisher", water = true, wades = true },
            new KitType("vertebra stair", BuildingRole.Street, false, 3f, 10f, BoneCityStairs.Stair, "steps of single vertebrae up the skull hill"),
            new KitType("workshop", BuildingRole.Works, false, 5f, 9f, BoneCityWorks.Workshop, "a workshop walled with rib slabs on vertebra feet, open to the street under a kelp lean-to falling to the back, a baleen bench at its front, baleen stock racked inside and a vertebra block to work on"),
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Seat, "vertebra stool", 0.8f, 0.6f, BoneCityPieces.Stool, "a vertebra chair: the round bone sawn flat for the seat, its two wings for arms and its spine left standing behind for a back; sit"),
            KitType.Piece(FurnitureKind.Seat, "jawbone bench", 2.4f, 0.6f, BoneCityPieces.JawBench, "a rib saddle: one long rib bowed low between two vertebrae, sat astride by two, one behind the other; sit"),
            KitType.Piece(FurnitureKind.Bed, "rib cradle bed", 2.1f, 1.1f, BoneCityPieces.Bed, "a cradle of two short ribs and baleen slats, a beach-rye mattress; lie"),
            KitType.Piece(FurnitureKind.Table, "shoulder-blade table", 1.4f, 1f, BoneCityPieces.Table, "a whale's shoulder blade laid on two rib arches crossed under it"),
            KitType.Piece(FurnitureKind.Store, "baleen chest", 0.9f, 0.6f, BoneCityPieces.Chest, "a box of baleen plates on bone runners"),
            KitType.Piece(FurnitureKind.Lamp, "oil lamp", 0.9f, 0.3f, BoneCityPieces.Lamp, "a rib hoop lamp: a small rib arch with whale oil burning in a vertebra's cup hung from its crown"),
            KitType.Piece(FurnitureKind.Hearth, "try-pot hearth", 1.4f, 1.4f, BoneCityPieces.TryPot, "a ring of grey shingle under a vertebra pot, a rib laid across for the ladle: the hearth"),
            KitType.Piece(FurnitureKind.MarketStall, "kelp stall", 2.2f, 1.4f, BoneCityPieces.Stall, "a counter of bone on vertebrae under a kelp awning on two ribs"),
            KitType.Piece("", "jaw gate", 3f, 0.6f, BoneCityPieces.JawGate, "a whale's jaw stood as an arch over a lane's mouth",
                "over the mouth of the lane from the beach to the rib hall, at the market's way in and as the bone garden's gate","walk under it; touch its bone with a hand for the whalers' luck before a hunt"),
            KitType.Piece(FurnitureKind.Tie, "bone bollard", 0.4f, 0.4f, BoneCityPieces.Bollard, "a vertebra on a rib post where a boat is tied"),
            KitType.Piece(FurnitureKind.Sign, "sign", 1.3f, 0.3f, BoneCityPieces.SignPiece, "a scratched bone board hung in a little jaw arch on two cords, a carved bone whale on the arch's crown"),
            KitType.Piece("", "ambergris censer", 1f, 1f, BoneCityPieces.Censer, "a vertebra bowl hung on a cord from a tripod of ribs, burning ambergris against the try-works' stink",
                "before the rib hall's hearth and at the market's mouth downwind of the try-works", "drop a lump of ambergris in the bowl with one hand; swing it on its cord with the other to send the smoke about"),
            KitType.Piece("", "harpoon rack", 1.8f, 0.6f, BoneCityPieces.HarpoonRack, "four harpoons standing in a rack: a rib bar on two vertebrae, their bone points up",
                "by the try-works and on the beach where the boats come in", "take a harpoon in a hand to hunt or to fight with, a thing thrown; put it back in the rack"),
        }));

    public static readonly KitType[] Fronts =
    {
        KitType.Piece("fence", "rib fence", 4f, 0.4f, BoneCityFronts.RibFence, "short ribs stood in a row along a yard's edge, leaning a little, a rib rail lashed along them; one now and then taken"),
        KitType.Piece("wall", "yard wall", 4f, 0.6f, BoneCityFronts.YardWall, "whole vertebrae laid in two or three courses with their round ends out, one now and then gone from the top"),
        KitType.Piece("line", "drying line", 3.6f, 0.4f, BoneCityFronts.DryingLine, "two rib posts and a rib rail with the catch hung split on it to dry, silver-grey"),
        KitType.Piece("heap", "midden", 2.6f, 1.8f, BoneCityFronts.Midden, "a low heap of grey shingle and spent bone behind the houses, a rib or two lying on it"),
        KitType.Piece("kerb", "quay kerb", 4f, 0.45f, BoneCityFronts.QuayKerb, "a single course of whole vertebrae laid end to end along a quay's or a fill's edge by the water, one now and then gone"),
        KitType.Piece("plant", "rye tuft", 0.6f, 0.6f, BoneCityFronts.RyeTuft, "beach rye, the island's own grass (Natures: whalefall), a tuft of thin straw blades knee to waist high, planted by a door"),
        KitType.Piece("plant", "rye pot", 0.6f, 0.6f, BoneCityFronts.RyePot, "beach rye growing from the hollow of a vertebra stood on end, by a door"),
        KitType.Piece("plant", "sea kale", 0.9f, 0.9f, BoneCityFronts.SeaKale, "sea kale, the island's own greens (Natures: whalefall), a low clump of broad leaves knee high, grown in rows in a farmstead's garden patch beside the beach rye"),
        KitType.Piece("rack", "kelp rack", 5.6f, 1.6f, BoneCityFronts.KelpRack, "a short trestle of rib arches with a rib ridge and rails, hung with kelp: kelp racks hang everywhere"),
    };

    public const float StairWide = BoneCityStairs.StairWide, StairTread = BoneCityStairs.StairTread, StairRiser = BoneCityStairs.StairRiser, LandingHigh = BoneCityStairs.LandingHigh;

    public static KitRecipe Flight(int steps, int seed, bool head, bool foot, int rail = 0) => BoneCityStairs.Flight(steps, seed, head, foot, rail);

    public static KitRecipe Landing(float wide, float deep, int seed, bool rail = false) => BoneCityStairs.Landing(wide, deep, seed, rail);

    public static bool HouseFits(int blueprint, float frontage, float depth) => BoneCityHouses.HouseFits(blueprint, frontage, depth);

    public static bool HutFits(int blueprint, float frontage, float depth) => BoneCityHuts.HutFits(blueprint, frontage, depth);

    public static string[] Candidates(string type) => BoneCityCandidates.Candidates(type);

    public static string CandidateLine(string type, int k) => BoneCityCandidates.CandidateLine(type, k);

    public static KitRecipe Candidate(string type, int k, int seed) => BoneCityCandidates.Candidate(type, k, seed);
}

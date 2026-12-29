// The bone kit's face filled (C103; the study docs/design/studies/city-kind/, round 2): what the bone city's kit says to the plan, the look, the scene and the people through IKit, its numbers as they were when each was checked by the city's name: the rib hall and the spine slip a plan must lay, its street furniture by the plan's kinds (furniture.md), the jaw gate and the ambergris censer at the market's way in and the harpoon rack where the boats come in, vertebra under foot and bone sand, shingle and rib on its streets cobbled, its play things, its wall of its own pieces (BoneWall), the pieces that stand solid in its rooms (BoneFurniture), the oil lamp by its doors and its leaves' stuff (BoneDoors), its rooms furnished (BoneRooms), its people in kelp with vertebra skin (C111: their clothes kelp, and kelp at 0.7 for the deeper, as CityPeople drew them), its kelp sides glowing from SidesLow to SidesTop,, its plain well-head, trough and inn fire (C116: the only kit that keeps them), and its country settlements' pieces by role (C110: the fish landing, the yard wall, beach rye and sea kale, the rib fence, the midden, the kelp rack, the drying line, the harpoon rack, the baleen chest and the dugout canoe; its field wall, BoneFieldWall).
public static class BoneFace
{
    public static KitCity Filled(KitCity c)
    {
        c.must = new[] { BuildingRole.Great, BuildingRole.Shipyard };
        c.plain = KitCity.PlainKinds;
        c.streetPieces = new System.Collections.Generic.Dictionary<string, string>
        {
            ["stall"] = "kelp stall",
            ["lamp post"] = "oil lamp",
            ["bench"] = "jawbone bench",
            ["censer"] = "ambergris censer",
            ["bollard"] = "bone bollard",
            ["inn table"] = "shoulder-blade table",
            ["inn bench"] = "jawbone bench",
            ["inn lamp"] = "oil lamp",
        };
        c.placeThings = new[]
        {
            new KitPlaceThing("jaw gate", KitPlace.MarketWay, onlyWithoutWallGates: true),
            new KitPlaceThing("ambergris censer", KitPlace.BesideMarketWay),
            new KitPlaceThing("harpoon rack", KitPlace.QuayLanding),
        };
        c.grained = true;
        c.footing = "bone.vertebra";
        c.paving = new PavingSubstance(SubstanceKind.BladeBone, PavingLaying.Flags);
        c.floors = KitFloors.FlaggedMain;
        c.stepsLaid = true;
        c.greatRib = "bone.rib";
        c.earthwork = new EarthworkLooks("bone.vertebra", "bone.shingle", CityLooks.Mossed, null, "bone.shingle", "bone.vertebra", CityLooks.Dulled, "bone.shingle", CityLooks.CliffWorn, CityLooks.CliffBare, CityLooks.CliffDeep, "bone.vertebra", "bone.rye");
        c.ground = new KitGround("bone.bonesand", "bone.bonesand", "bone.vertebra", "bone.shingle", "bone.shingle", "bone.rib", "bone.vertebra", "bone.vertebra", cobbled: true);
        c.play = BonePlay.Things;
        c.wallOfPieces = true;
        c.solidIndoors = new[]
        {
            BoneFurniture.Hearth, BoneFurniture.Bed, BoneFurniture.BedForTwo, BoneFurniture.Platform, BoneFurniture.Table, BoneFurnitureParts.Chest, BoneFurnitureParts.Shelf,
            BoneFurnitureParts.NetFrame, BoneFurnitureParts.BandLoom, BoneFurniture.TreenailBlock, BoneFurniture.Quern, BoneFurniture.CarvingBlock,
            BoneFurnitureParts.CarverBench, BoneFurniture.OilJars, BoneFurnitureParts.CombBench, BoneFurnitureParts.PlateRack, BoneFurnitureParts.WorkBlock,
            BoneFurniture.LongTable, BoneFurnitureParts.InnBench, BoneFurnitureParts.Cask, BoneFurniture.SplittingHorse, BoneFurnitureParts.PlateStack,
        };
        c.doorLamp = "oil lamp";
        c.people = new KitPeople("bone.vertebra", new[] { new KitCloth("bone.kelp"), new KitCloth("bone.kelp", 0.7f) }, "bone.baleen", "bone.vertebra");
        c.glow = new KitGlow(BoneCityHouses.SidesLow, BoneCityHouses.SidesTop);
        c.rooms = new KitRooms(BoneRooms.Furnished, BoneRooms.Home, BoneRooms.Furnish);
        c.doorStuff = BoneDoors.WordOf;
        c.stair = KitStair.Laid((f, seed) => BoneCityStairs.Flight(f.steps, seed, f.head, f.foot, f.rail), (l, seed) => BoneCityStairs.Landing(l.wide, l.deep, seed, l.rail));
        c.settlementPieces = new System.Collections.Generic.Dictionary<SettlementRole, string>
        {
            [SettlementRole.Landing] = "fish landing",
            [SettlementRole.YardWall] = "yard wall",
            [SettlementRole.Crop] = "rye tuft",
            [SettlementRole.Greens] = "sea kale",
            [SettlementRole.Fence] = "rib fence",
            [SettlementRole.Midden] = "midden",
            [SettlementRole.Rack] = "kelp rack",
            [SettlementRole.Line] = "drying line",
            [SettlementRole.Tools] = "harpoon rack",
            [SettlementRole.Chest] = "baleen chest",
            [SettlementRole.Boat] = BoneHamlet.DugoutKind.name,
        };
        c.fieldWall = BoneFieldWall.Make;
        return c;
    }
}

// The catalog of city kinds (round 1 of docs/design/studies/city-kind/): the nine records are the nine city themes, and every part's id is found where that part lives today; only the plan and the ground are shared; since C104 (round 3) a theme's buildings are its kit's laid needs, in the kit's order and with every number the plan reads, each kit meets its plan's demands (its Must roles laid by its plan, and every role, the inn and the workshop the plan lays found in its kit), and the plan's rules are its shape's data; since C109 a part a kit does not have is the magenta-and-black checker's placeholder (magenta figures, a block of the part's size), never another kit's.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityKindsTests
{
    [Test]
    public void TheNineKindsAreTheNineCityThemesInOrder()
    {
        Assert.AreEqual(CityThemes.All.Select(t => t.id).ToArray(), CityKinds.All.Select(k => k.id).ToArray());
        foreach (var k in CityKinds.All) Assert.AreSame(k, CityKinds.Find(k.id));
    }

    [Test]
    public void EachKindGivesACrewsShipAKeepsakeOfItsOwn()
    {
        foreach (var k in CityKinds.All) Assert.IsNotEmpty(k.keepsake, k.id);
        Assert.AreEqual(CityKinds.All.Length, CityKinds.All.Select(k => k.keepsake).Distinct().Count());
    }

    [Test]
    public void EveryPartsIdIsFoundWhereThatPartLivesToday()
    {
        foreach (var k in CityKinds.All)
        {
            var theme = CityKinds.Theme(k);
            Assert.IsNotNull(theme, k.id);
            Assert.AreEqual(theme.name, k.name, k.id);
            Assert.AreEqual(theme.home, k.home, k.id);
            Assert.AreEqual(theme.layout, CityKinds.Plan(k), k.id + " plan");
            Assert.IsNotNull(CityKinds.Kit(k), k.id + " kit");
            Assert.AreEqual(theme.kit, k.kit, k.id + " kit");
            Assert.AreEqual(CityKinds.GroundOf(theme), k.ground, k.id + " ground");
            Assert.IsNotNull(CityKinds.Hinterland(k), k.id + " hinterland");
            Assert.AreSame(HinterlandShares.SharesOf(theme.id), CityKinds.Hinterland(k), k.id + " hinterland");
            Assert.IsNotNull(CityKinds.People(k), k.id + " people");
            Assert.AreSame(CityDays.Of(theme.id), CityKinds.People(k), k.id + " people");
            Assert.IsNotNull(CityKinds.Night(k), k.id + " night");
            var night = CityKinds.NightOf(k);
            Assert.AreSame(CityKinds.Night(k), night.look, k.id + " night's look");
            Assert.AreEqual((CityKinds.People(k).lit.from, CityKinds.People(k).lit.to), (night.litFrom, night.litUntil), k.id + " night's hours are its people's day's");
            var voice = CityKinds.Voice(k);
            Assert.IsNotNull(voice, k.id + " voice");
            Assert.AreEqual(k.id, voice.plan, k.id + " voice");
            Assert.AreSame(CityVoice.Of(theme.id), voice, k.id + " voice");
        }
    }

    [Test]
    public void OnlyThePlanAndTheGroundAreSharedButTheOneNightEveryCityHasSoFar()
    {
        foreach (var part in CityKind.Parts)
        {
            var ids = CityKinds.All.Select(k => k.Of(part)).ToArray();
            if (part == CityKindPart.Night) Assert.AreEqual(1, ids.Distinct().Count(), "night");
            else if (!CityKind.Shareable(part)) Assert.AreEqual(ids.Length, ids.Distinct().Count(), part.ToString());
        }
        Assert.Less(CityKinds.All.Select(k => k.ground).Distinct().Count(), CityKinds.All.Length);
    }

    [Test]
    public void EveryThemesBuildingsAreItsKitsLaidNeedsInTheKitsOrder()
    {
        foreach (var k in CityKinds.All)
        {
            var theme = CityKinds.Theme(k);
            var laid = CityKinds.Kit(k).Needs.Where(n => n.laid).ToArray();
            Assert.AreEqual(laid.Select(n => n.name).ToArray(), theme.buildings.Select(b => b.name).ToArray(), k.id);
            for (int i = 0; i < laid.Length; i++)
            {
                var n = laid[i];
                var b = theme.buildings[i];
                Assert.AreEqual((n.role, n.frontage, n.depth, n.floors, n.zone, n.sign, n.word, n.trade, n.berth), (b.role, b.width, b.depth, b.floors, b.zone, b.sign, b.word, b.trade, b.berth), $"{k.id} {n.name}");
                Assert.AreEqual((n.smoky, n.noisy, n.water, n.wades, n.floating), (b.smoky, b.noisy, b.water, b.wades, b.floating), $"{k.id} {n.name}");
                Assert.AreEqual((n.name, k.kit, false), (b.kit, b.kitCity, b.merged), $"{k.id} {n.name}");
            }
            Assert.IsFalse(CityKinds.Kit(k).Needs.Any(n => n.laid && (n.role == BuildingRole.Market || n.role == BuildingRole.Street || n.role == BuildingRole.Furniture)), k.id);
        }
    }

    [Test]
    public void EveryKitMeetsItsPlansMustAndNeeds()
    {
        foreach (var k in CityKinds.All)
        {
            IKit kit = CityKinds.Kit(k);
            var rules = CityPlanRules.Of(CityKinds.Plan(k).Value);
            var theme = CityKinds.Theme(k);
            var laid = kit.Needs.Where(n => n.laid).ToArray();
            foreach (var role in kit.Must)
            {
                CollectionAssert.Contains(rules.lays, role, $"{k.id}: its kit must have a {role} laid, and its plan lays none");
                Assert.IsTrue(laid.Any(n => n.role == role), $"{k.id}: its kit must have a {role} laid and has none to lay");
            }
            foreach (var role in rules.lays) Assert.IsTrue(laid.Any(n => n.role == role), $"{k.id}: its plan lays a {role} and its kit has none");
            Assert.IsTrue(laid.Any(n => n.role == BuildingRole.Shop && n.name == "inn"), $"{k.id}: an inn");
            Assert.IsTrue(laid.Any(n => n.role == BuildingRole.Works && n.name == CityThemes.Workshop), $"{k.id}: a workshop");
            var house = laid.First(n => n.role == BuildingRole.House);
            var workshop = laid.First(n => n.name == CityThemes.Workshop);
            Assert.AreEqual((house.frontage, house.depth, house.floors), (workshop.frontage, workshop.depth, workshop.floors), $"{k.id}: a workshop is its house's size");
            Assert.AreEqual(1, laid.Count(n => n.role == BuildingRole.Shipyard), $"{k.id}: one yard");
            Assert.AreEqual(1, laid.Count(n => n.role == BuildingRole.Great), $"{k.id}: one great building");
            foreach (var n in laid) Assert.IsTrue(n.frontage > 0f && n.depth > 0f && n.floors >= 1, $"{k.id} {n.name}");
            Assert.AreEqual(laid.Length, laid.Select(n => n.name).Distinct().Count(), $"{k.id}: a name once");
            if (rules.wall == CityWallStyles.Bone) Assert.IsTrue(kit.WallOfPieces, $"{k.id}: a wall of rib pieces needs a kit that builds it");
            if (rules.terrace > 0f) Assert.IsTrue(laid.Any(n => n.role == BuildingRole.House), $"{k.id}: a terraced plan needs a house");
        }
    }

    [Test]
    public void ThePlansRulesAreTheirShapesDataOneAShapeTheStreetsEightSixAndThreeMetresButChalksLanesAndSquares()
    {
        var shapes = (CityLayout[])System.Enum.GetValues(typeof(CityLayout));
        Assert.AreEqual(shapes.Length, CityPlanRules.All.Length);
        foreach (var s in shapes)
        {
            var r = CityPlanRules.Of(s);
            bool chalk = s == CityLayout.StreetAndPlots;
            Assert.AreEqual(s, r.layout);
            Assert.AreEqual((8f, 6f, chalk ? 2.4f : 3f), (2f * r.HalfOf(RoadRank.Major), 2f * r.HalfOf(RoadRank.Minor), 2f * r.HalfOf(RoadRank.Lane)), s.ToString());
            Assert.AreEqual(chalk ? (3, RoadRank.Minor, 3f, 3) : (0, RoadRank.Minor, 0f, 0), (r.squareArms, r.squareRank, r.squareArm, r.tallFloors), s.ToString());
            Assert.AreEqual(chalk ? (16f, true, true, 2) : (0f, false, false, 1), (r.tallDepth, r.tallMiddleOnly, r.edgeTrades, r.mostHouseholds), s.ToString());
            Assert.AreEqual(chalk ? (2f, 0.5f, 2f, 0.5f) : (0f, 0f, 0f, 0f), (r.buildingLine, r.doorStep, r.squareRise, r.squareStep), s.ToString());
        }
        var bone = CityPlanRules.Of(CityLayout.SpineAndRibs);
        Assert.AreEqual((3f, true, true, false), (bone.terrace, bone.wellShrine, bone.gateYards, bone.innFire));
        Assert.AreSame(CityWallStyles.Bone, bone.wall);
        Assert.AreSame(CityWallStyles.Chalk, CityPlanRules.Of(CityLayout.StreetAndPlots).wall);
        Assert.AreEqual(new[] { 10f, 4.5f, 0f, 3f, 0f, 0f, 0f, 6f, 0f }, shapes.Select(s => CityPlanRules.Of(s).terrace).ToArray());
        Assert.AreEqual(new[] { "chalk", "stilt", "cliff" }, CityKinds.All.Where(k => CityPlanRules.Of(CityKinds.Plan(k).Value).innFire).Select(k => k.id).ToArray());
        var town = CityPlanRules.ForTown(bone);
        Assert.AreEqual((3f, false, false, false, true), (town.terrace, town.wellShrine, town.gateYards, town.innFire, town.wall == null), "a town after a city keeps none of its places or wall");
    }

    [Test]
    public void SevenCitiesBuildShipsTheGridMendsAndRefitsAndTheHulksMendBuyAndSalvage()
    {
        var builders = new[] { "chalk", "cone", "bone", "giant", "stilt", "caps", "cliff" };
        foreach (var c in builders)
            CollectionAssert.AreEquivalent(new[] { YardWork.Order, YardWork.Mend, YardWork.Refit }, CityKinds.Yard(CityKinds.Find(c)).works, c);
        CollectionAssert.AreEquivalent(new[] { YardWork.Mend, YardWork.Refit }, CityKinds.Yard(CityKinds.Find("grid")).works);
        CollectionAssert.AreEquivalent(new[] { YardWork.Mend, YardWork.Buy, YardWork.Salvage }, CityKinds.Yard(CityKinds.Find("hulks")).works);
        Assert.AreEqual(7, CityKinds.All.Count(k => CityKinds.Yard(k).Offers(YardWork.Order)));
        Assert.IsTrue(CityKinds.All.All(k => CityKinds.Yard(k).Offers(YardWork.Mend)), "every great city's yard mends");
        Assert.IsNull(CityKinds.Find("a village"));
    }

    [Test]
    public void EveryKindHasItsYardAndEveryYardThatOrdersOrMendsIsInItsPlan()
    {
        foreach (var k in CityKinds.All)
        {
            var t = CityKinds.Theme(k);
            var offer = CityKinds.Yard(k);
            Assert.AreEqual(k.id, offer.city, k.id);
            Assert.IsTrue(t.shipyard && t.Of(BuildingRole.Shipyard) != null, $"{k.id}: a yard in its plan");
            Assert.AreEqual(offer.Offers(YardWork.Order), t.buildsShips, $"{k.id}: the plan and the rules agree where ships are built");
        }
        Assert.AreEqual(CityThemes.Pontoon, CityThemes.Find("giant").Of(BuildingRole.Shipyard).name, "the giant's yard is its floating pontoon");
    }

    [Test]
    public void EveryKitIsReachedThroughItsFaceItsNeedsItsTypesAndItsMustRolesInItsPlan()
    {
        foreach (var k in CityKinds.All)
        {
            IKit face = CityKinds.Kit(k);
            var kit = CityKinds.Kit(k);
            var theme = CityKinds.Theme(k);
            Assert.AreEqual(k.kit, face.Id, k.id);
            Assert.AreEqual(kit.types.Select(t => (t.name, t.role, t.frontage, t.depth)).ToArray(), face.Needs.Select(n => (n.name, n.role, n.frontage, n.depth)).ToArray(), k.id);
            foreach (var role in face.Must) Assert.IsNotNull(theme.Of(role), $"{k.id}: {role}");
            foreach (var piece in face.Play) Assert.IsNotNull(KitBuildings.PlayThing(k.kit, piece), $"{k.id}: {piece}");
        }
        IKit bone = CityKinds.Kit(CityKinds.Find("bone"));
        CollectionAssert.AreEqual(new[] { BuildingRole.Great, BuildingRole.Shipyard }, bone.Must);
        Assert.AreEqual("kelp stall", bone.StreetPiece("stall"));
        Assert.IsNull(bone.StreetPiece("well-head"));
        Assert.AreEqual("bone.vertebra", bone.Footing);
        Assert.IsTrue(bone.Ground.cobbled);
        Assert.IsTrue(bone.WallOfPieces);
        Assert.AreEqual(4, bone.Play.Count);
        Assert.AreEqual(3, bone.PlaceThings.Count);
        Assert.AreEqual(new[] { ("bone.kelp", 1f), ("bone.kelp", 0.7f) }, bone.People.clothes.Select(c => (c.look, c.shade)).ToArray());
        Assert.Less(bone.Glow.low, bone.Glow.top);
        IKit chalk = CityKinds.Kit(CityKinds.Find("chalk"));
        Assert.IsNull(chalk.Ground);
        Assert.AreEqual("wool stall", chalk.StreetPiece("stall"));
        Assert.AreEqual(0, chalk.Play.Count);
        Assert.AreEqual(0, chalk.PlaceThings.Count);
        Assert.IsFalse(chalk.WallOfPieces);
        Assert.AreSame(bone.People, KitBuildings.Own("bone", c => c.people));
        Assert.AreSame(chalk.People, KitBuildings.People("chalk"), "chalk's people in its own wool, never in bone's");
        Assert.IsNull(KitBuildings.Own("cone", c => c.people), "a kit with no people's looks of its own has none");
        Assert.AreSame(KitBuildings.MissingPeople, KitBuildings.People("cone"), "and draws its people as magenta figures, never in bone's");
    }

    [Test]
    public void ACityWithoutItsOwnClothesIsDressedInTheChecker()
    {
        foreach (var k in CityKinds.All)
        {
            var kit = CityKinds.Kit(k);
            var people = KitBuildings.People(k.kit);
            Assert.IsNotEmpty(people.clothes, k.id);
            if (kit.people != null) continue;
            Assert.AreSame(KitBuildings.MissingPeople, people, k.id);
            foreach (var cloth in people.clothes) Assert.AreEqual((CityLooks.Missing, 1f), (cloth.look, cloth.shade), $"{k.id}: its people in the checker, never another kit's clothes");
        }
        var bone = KitBuildings.People("bone");
        Assert.AreEqual(new[] { ("bone.kelp", 1f), ("bone.kelp", 0.7f) }, bone.clothes.Select(c => (c.look, c.shade)).ToArray(), "bone's clothes, its numbers as CityPeople drew them");
        Assert.IsTrue(KitBuildings.All.Where(c => c.people != null).All(c => c.people.clothes.All(x => x.look.StartsWith(c.id + "."))), "a kit's clothes are its own looks");
    }

    [Test]
    public void AKitsMissingPartIsTheMagentaCheckerNeverAnotherKits()
    {
        var parts = new (string name, System.Func<KitCity, object> part)[]
        {
            ("people", c => c.people), ("glow", c => c.glow), ("rooms", c => c.rooms), ("door stuff", c => c.doorStuff), ("ground", c => c.ground),
        };
        foreach (var k in CityKinds.All)
        {
            var kit = CityKinds.Kit(k);
            foreach (var (name, part) in parts) Assert.AreSame(part(kit), KitBuildings.Own(k.kit, part), $"{k.id}: {name}");
            Assert.AreSame(kit.people ?? KitBuildings.MissingPeople, KitBuildings.People(k.kit), $"{k.id}: people");
            foreach (var other in KitBuildings.All)
                if (other != kit && other.people != null) Assert.AreNotSame(other.people, KitBuildings.People(k.kit), $"{k.id}: {other.id}'s people");
            var lamp = KitBuildings.DoorLamp(k.kit);
            Assert.AreEqual(kit.id, lamp.city, k.id);
            if (kit.doorLamp == null) AllMissing(lamp, k.id + "'s door lamp");
            else Assert.AreEqual(kit.doorLamp, lamp.type, k.id);
        }
        Assert.IsNull(KitBuildings.Own<KitPeople>(null, c => c.people));
        Assert.IsNull(KitBuildings.People(null));
        Assert.IsNull(KitBuildings.DoorLamp(null));
        Assert.IsNull(KitBuildings.Missing(null, "stall"));
        var bone = CityKinds.Kit(CityKinds.Find("bone"));
        Assert.IsNotNull(bone.people);
        Assert.IsNotNull(bone.glow);
        Assert.IsNotNull(bone.rooms);
        Assert.AreSame(bone.people, KitBuildings.People("bone"));
        Assert.AreEqual("oil lamp", KitBuildings.DoorLamp("bone").type);
        Assert.IsNotNull(KitBuildings.DoorStuff(KitBuildings.Make("bone", "rib house", 7f, 12f, 1)));
        var flintHouse = KitBuildings.Make("chalk", "flint house", 7f, 12f, 1);
        Assert.IsNull(KitBuildings.DoorStuff(flintHouse), "chalk has no doors of its own: no door's sound, not baleen's");
        Assert.IsNull(KitBuildings.Own("chalk", c => c.rooms), "no chalk room furnished from bone's rooms");
        Assert.IsNull(KitBuildings.Own("chalk", c => c.glow), "no chalk wall glowing as bone's do");
        var people = KitBuildings.People("cone");
        Assert.AreSame(KitBuildings.MissingPeople, people, "the cone's people are magenta figures, never in bone's kelp");
        foreach (var look in new[] { people.skin, people.dark, people.pale }.Concat(people.clothes.Select(c => c.look))) Assert.AreEqual(CityLooks.Missing, look);
        var chalkPeople = KitBuildings.People("chalk");
        foreach (var look in new[] { chalkPeople.skin, chalkPeople.dark, chalkPeople.pale }.Concat(chalkPeople.clothes.Select(c => c.look))) StringAssert.StartsWith("chalk.", look, "chalk's people in chalk's own looks");
        NoneMissing(KitBuildings.DoorLamp("chalk"), "chalk cresset", "chalk's door lamp its own cresset, not bone's oil lamp");
        var coneLamp = KitBuildings.DoorLamp("cone");
        AllMissing(coneLamp, "the cone's door lamp, not bone's oil lamp");
        Assert.AreEqual(KitBuildings.DoorLampKind, coneLamp.type);
        var stall = KitBuildings.Missing("chalk", "stall");
        AllMissing(stall, "a missing market stall");
        var size = KitBuildings.MissingSize("stall");
        Assert.AreEqual((size.x, size.z), (stall.frontage, stall.depth));
        var mesh = new KitMesh();
        mesh.Add(stall, Vector3.zero, Quaternion.identity);
        Assert.AreEqual(new[] { CityLooks.Missing }, mesh.skins.Select(x => x.look).ToArray(), "the stall drawn in the checker alone");
        var hi = mesh.skins[0].vertices.Aggregate(Vector3.Max);
        Assert.AreEqual(size.y, hi.y, 1e-4f, "the block as high as a stall");
        Assert.AreEqual(new Color(1f, 0f, 1f), KitMesh.ColourOf(CityLooks.Missing), "magenta from afar");
    }

    [Test]
    public void ACountrySettlementAsksItsOwnKitByRoleAndGetsTheCheckerForAMissingRole()
    {
        var bone = KitBuildings.City("bone");
        var chalk = KitBuildings.City("chalk");
        foreach (SettlementRole role in System.Enum.GetValues(typeof(SettlementRole)))
        {
            Assert.IsNotNull(bone.SettlementPiece(role), $"bone's {role}");
            var b = KitBuildings.Settlement("bone", role, 2f, 1f, 7);
            Assert.AreEqual(("bone", bone.SettlementPiece(role)), (b.city, b.type), $"bone's {role} is its own piece");
            var c = KitBuildings.Settlement("chalk", role, 2f, 1f, 7);
            Assert.IsNotNull(chalk.SettlementPiece(role), $"chalk's {role} is a piece of its own");
            NoneMissing(c, chalk.SettlementPiece(role), $"chalk's {role}, not bone's and not the checker");
            var cone = KitBuildings.Settlement("cone", role, 2f, 1f, 7);
            AllMissing(cone, $"the cone's {role}, not bone's");
            Assert.AreEqual(("cone", 2f, 1f), (cone.city, cone.frontage, cone.depth), $"the cone's {role}: a block of the part's size");
        }
        Assert.AreEqual(6f, KitBuildings.Settlement("chalk", SettlementRole.YardWall, 6f, 0.6f, 7).frontage, "chalk's yard wall laid to the length the farmstead asks");
        Assert.IsNull(KitBuildings.Settlement(null, SettlementRole.Fence, 2f, 1f, 7));
        var farm = BoneFarmstead.Plan(BoneFarmstead.Court, 5);
        Assert.AreEqual("yard wall", BoneFarmstead.Piece("bone", farm.Find(p => p.piece == FarmPiece.Wall), 5).type);
        Assert.AreEqual("rib house", BoneFarmstead.Piece("bone", farm.Find(p => p.piece == FarmPiece.House), 5).type);
        foreach (var p in farm)
        {
            var r = BoneFarmstead.Piece("chalk", p, 5);
            Assert.AreEqual("chalk", r.city, $"a chalk farmstead's {p.piece}");
            if (p.piece == FarmPiece.House) Assert.AreEqual("flint house", r.type);
            else if (p.piece == FarmPiece.Store) Assert.AreEqual("lean-to cottage", r.type);
            else NoneMissing(r, r.type, $"a chalk farmstead's {p.piece}");
        }
        foreach (var p in BoneHamlet.Plan(BoneHamlet.Row, 5))
        {
            var r = BoneHamlet.Piece("chalk", p, 5);
            Assert.AreEqual("chalk", r.city, $"a chalk hamlet's {p.piece}");
            if (p.piece == HamletPiece.Hut) Assert.AreEqual("lean-to cottage", r.type);
            else if (p.piece == HamletPiece.Landing) NoneMissing(r, "fish landing", "a chalk hamlet's landing, chalk's own and not the checker");
            else NoneMissing(r, r.type, $"a chalk hamlet's {p.piece}");
        }
        Assert.AreEqual("dugout canoe", BoneHamlet.Piece("bone", BoneHamlet.Plan(BoneHamlet.Row, 5).Find(p => p.piece == HamletPiece.Dugout), 5).type);
        var village = BoneVillage.Plan(BoneVillage.BothSides, 5, Vector2.up);
        var play = village.parts.Find(p => p.piece == VillagePiece.Play);
        Assert.AreEqual(("bone", play.thing), (BoneVillage.Piece("bone", play, 5).city, BoneVillage.Piece("bone", play, 5).type));
        foreach (var p in village.parts)
        {
            var r = BoneVillage.Piece("chalk", p, 5);
            Assert.AreEqual("chalk", r.city, $"a chalk village's {p.piece}");
            if (p.piece == VillagePiece.House) Assert.AreEqual("flint house", r.type);
            else if (p.piece == VillagePiece.Hut) Assert.AreEqual("lean-to cottage", r.type);
            else NoneMissing(r, r.type, $"a chalk village's {p.piece}");
        }
        var rise = new[] { 0f, 0.2f, 0.5f };
        Assert.AreEqual(BoneFieldWall.Name, KitBuildings.FieldWall("bone", rise, 3).type);
        var wall = KitBuildings.FieldWall("chalk", rise, 3);
        NoneMissing(wall, BoneFieldWall.Name, "chalk's field wall its own flint, not bone's shingle and vertebrae");
        Assert.IsTrue(wall.Looks.All(l => l.StartsWith("chalk.")), "chalk's field wall in chalk's looks");
        Assert.AreEqual(rise.Length * KitBuildings.FieldWallStep, wall.frontage, 1e-4f);
        var coneWall = KitBuildings.FieldWall("cone", rise, 3);
        AllMissing(coneWall, "the cone's field wall, not bone's shingle and vertebrae");
        Assert.AreEqual(rise.Length * KitBuildings.FieldWallStep, coneWall.frontage, 1e-4f);
        Assert.IsTrue(HinterlandShares.SharesOf("chalk").settlements, "chalk lays its farmsteads, villages and hamlets");
    }

    [Test]
    public void ChalksHamletLandsOnChalksOwnFishLanding()
    {
        var hamlet = BoneHamlet.Plan(BoneHamlet.Row, 5);
        var landing = hamlet.Find(p => p.piece == HamletPiece.Landing);
        NoneMissing(BoneHamlet.Piece("chalk", landing, 5), "fish landing", "chalk's hamlet's landing");
        var bone = BoneHamlet.Piece("bone", landing, 5);
        Assert.AreEqual(("bone", "fish landing"), (bone.city, bone.type), "bone's hamlet keeps its own fish landing");
        var type = System.Array.Find(CityThemes.Find("chalk").buildings, b => b.kit == KitBuildings.Face("chalk").SettlementPiece(SettlementRole.Landing));
        Assert.IsNotNull(type, "the hamlet finds chalk's fish landing among its theme's building types, so it is laid as the city's plots are");
        Assert.IsTrue(type.wades, "laid out over the beach into wading water");
    }

    [Test]
    public void InnFiresWellHeadsAndTroughsAreBonesPlainShapesChalksOwnPiecesAndAMissingOnesBlockIsTheirSize()
    {
        Assert.AreEqual(9, KitBuildings.All.Length, "the kits this test walks");
        NoneMissing(KitBuildings.Furniture("chalk", KitBuildings.Face("chalk").StreetPiece("well-head")), "well-head", "chalk's street and market wells are its own well-head");
        StringAssert.Contains("sarsen", KitBuildings.City("chalk").Piece("well-head").tells, "the sarsen well-head");
        foreach (var kind in KitCity.PlainKinds)
        {
            Assert.IsTrue(KitBuildings.DrawsPlain(KitBuildings.City("bone"), kind), $"bone's {kind} keeps its plain shape in its footing");
            Assert.IsNull(KitBuildings.Face("bone").StreetPiece(kind), $"bone's {kind} is its plain shape, not a piece");
            foreach (var kit in KitBuildings.All)
            {
                if (kit.id == "bone") continue;
                Assert.IsFalse(KitBuildings.DrawsPlain(kit, kind), $"{kit.id}'s {kind} is never a plain shape");
                if (kit.id == "chalk")
                {
                    NoneMissing(KitBuildings.Furniture("chalk", KitBuildings.Face("chalk").StreetPiece(kind)), KitBuildings.Face("chalk").StreetPiece(kind), $"chalk's {kind} is its own piece");
                    continue;
                }
                var r = KitBuildings.Missing(kit.id, kind);
                AllMissing(r, $"{kit.id}'s {kind}");
                var size = KitBuildings.MissingSize(kind);
                Assert.AreEqual((kit.id, size.x, size.z), (r.city, r.frontage, r.depth), $"{kit.id}'s {kind}: a block of the part's size");
                Assert.AreNotEqual(Vector3.one, size, $"the {kind}'s block is its plain shape's size");
            }
        }
        Assert.IsFalse(KitBuildings.DrawsPlain(KitBuildings.City("bone"), "stall"), "a stall is never a plain shape");
        Assert.IsTrue(KitBuildings.DrawsPlain(null, "well-head"), "with no kit, the plain shapes as before");
    }

    [Test]
    public void ChalksQuartersDressingIsItsOwnPiecesNoneTheChecker()
    {
        var chalk = KitBuildings.Face("chalk");
        var kinds = CityPlanRules.Of(CityLayout.StreetAndPlots).quarters.SelectMany(q => q.dressing).Distinct().ToList();
        Assert.GreaterOrEqual(kinds.Count, 8, "the quarters' dressing this test walks");
        foreach (var kind in kinds)
        {
            var piece = chalk.StreetPiece(kind);
            Assert.IsNotNull(piece, $"chalk's {kind} is a piece of its own");
            NoneMissing(KitBuildings.Furniture("chalk", piece), piece, $"chalk's {kind}");
        }
    }

    [Test]
    public void EveryPieceTonosLaysIsChalksOwnNoneTheChecker()
    {
        var chalk = KitBuildings.Face("chalk");
        var rules = CityPlanRules.Of(CityLayout.StreetAndPlots);
        var street = new[] { FurnitureKind.MarketStall, "lamp post", "bench", "bollard", "trough", "well-head", CitySquares.Stone, "inn table", "inn bench", "inn fire", "inn lamp" };
        var edges = rules.quarters.Where(q => q.Edged).Select(q => q.edge).Append(rules.edgeStep).Distinct().ToList();
        CollectionAssert.AreEquivalent(new[] { "flint yard wall", "quickset hedge", "chalk step" }, edges, "C126's edges between Tonos's quarters");
        foreach (var kind in street.Concat(edges))
        {
            var piece = chalk.StreetPiece(kind);
            Assert.IsNotNull(piece, $"chalk's {kind} is a piece of its own");
            NoneMissing(KitBuildings.Furniture("chalk", piece), piece, $"chalk's {kind}");
        }
        foreach (var (kind, size) in new[] { ("flint yard wall", new Vector3(2f, 1.6f, 0.5f)), ("quickset hedge", new Vector3(2f, 1.5f, 0.9f)), ("chalk step", new Vector3(2f, 0.4f, 0.6f)) })
        {
            var r = KitBuildings.Furniture("chalk", chalk.StreetPiece(kind));
            var mesh = new KitMesh();
            mesh.Add(r, Vector3.zero, Quaternion.identity);
            var lo = mesh.skins.SelectMany(k => k.vertices).Aggregate(Vector3.Min);
            var hi = mesh.skins.SelectMany(k => k.vertices).Aggregate(Vector3.Max);
            Assert.AreEqual((size.x, size.z), (r.frontage, r.depth), $"{kind}: C126's piece");
            Assert.AreEqual(size.y, hi.y, 0.1f, $"{kind}: as high as C126's piece");
            Assert.AreEqual(0f, lo.y, 0.01f, $"{kind}: stands on the ground");
        }
        foreach (SettlementRole role in System.Enum.GetValues(typeof(SettlementRole)))
            NoneMissing(KitBuildings.Settlement("chalk", role, 2f, 1f, 7), chalk.SettlementPiece(role), $"chalk's {role}");
        NoneMissing(KitBuildings.Play("chalk", "sand ring", 3.6f, 3.6f), "oak seesaw", "a chalk village green's play thing");
        NoneMissing(KitBuildings.DoorLamp("chalk"), "chalk cresset", "chalk's door lamp");
        Assert.IsTrue(KitBuildings.FieldWall("chalk", new[] { 0f, 0.3f }, 1).near.All(x => x.look != CityLooks.Missing), "chalk's field wall");
        var people = KitBuildings.People("chalk");
        Assert.AreNotSame(KitBuildings.MissingPeople, people, "chalk's people");
        Assert.IsTrue(new[] { people.skin, people.dark, people.pale }.Concat(people.clothes.Select(c => c.look)).All(l => l.StartsWith("chalk.")), "chalk's people in chalk's own looks");
    }

    [TestCase("stilt", "raft stall", "inn fire")]
    [TestCase("cone", "inn lamp")]
    [TestCase("hulks", "ladder", "mooring pile", "inn lamp")]
    [TestCase("rookery", "rope lift", "inn fire")]
    [TestCase("salt", "inn lamp")]
    [TestCase("cap", "lantern", "inn lamp")]
    [TestCase("giant", "inn lamp")]
    public void NothingACityLaysInItsStreetsIsTheChecker(string id, params string[] itsOwn)
    {
        var kit = KitBuildings.City(id);
        foreach (var kind in new[] { "lamp post", "bench", "bollard", "stall", "trough", "well-head", "inn table", "inn bench" }.Concat(itsOwn))
        {
            var piece = kit.StreetPiece(kind);
            Assert.IsNotNull(piece, $"{id}'s {kind} is a piece of its own");
            var shapes = new HashSet<string>();
            for (int seed = 0; seed < KitVariant.Ages; seed++)
            {
                var r = KitBuildings.Furniture(id, piece, seed);
                Assert.IsNotNull(r, $"{id}'s {piece}");
                Assert.IsNotEmpty(r.near, $"{id}'s {piece}");
                foreach (var s in r.near)
                {
                    Assert.AreNotEqual(CityLooks.Missing, s.look, $"{id}'s {piece}");
                    Assert.IsFalse(s.look.StartsWith("bone."), $"{id}'s {piece} borrows no look of the bone city's");
                    s.Bounds(out var lo, out var hi);
                    Assert.IsTrue(lo.x > -0.05f && lo.y > -0.05f && lo.z > -0.05f && hi.x < r.frontage + 0.05f && hi.z < r.depth + 0.05f, $"{id}'s {piece} {seed}: a {s.look} part outside its place, {lo} to {hi} in {r.frontage} by {r.depth}");
                }
                shapes.Add(string.Join(";", r.near.Select(s => $"{s.look}{s.at}{s.size}")));
            }
            Assert.AreEqual(kit.Piece(piece).varied ? KitVariant.Ages : 1, shapes.Count, $"{id}'s {piece}: its variations");
        }
    }

    [Test]
    public void ALampsFlameBurnsAtItsOwnLampAndATablesLampStandsOnItsTop()
    {
        foreach (var kit in KitBuildings.All.Where(c => c.id != "bone" && c.id != "chalk"))
        {
            foreach (var kind in new[] { "lamp post", "inn table", kit.StreetPiece("inn fire") != null ? "inn fire" : "inn lamp" })
                Assert.IsNotNull(KitBuildings.FlameOf(kit, kit.StreetPiece(kind)), $"{kit.id}'s {kind} says where its flame burns");
            foreach (var (piece, at) in kit.flames)
                for (int seed = 0; seed < KitVariant.Ages; seed++)
                {
                    float near = float.MaxValue;
                    foreach (var s in KitBuildings.Furniture(kit.id, piece, seed).near)
                    {
                        s.Bounds(out var lo, out var hi);
                        near = Mathf.Min(near, (Vector3.Max(lo, Vector3.Min(hi, at)) - at).magnitude);
                    }
                    Assert.Less(near, 0.15f, $"{kit.id}'s {piece}: its flame hangs in the air");
                }
        }
        Assert.IsNull(KitBuildings.FlameOf(KitBuildings.City("bone"), "oil lamp"), "bone's lamps burn where they did");
        Assert.IsNull(KitBuildings.FlameOf(KitBuildings.City("chalk"), "cresset post"), "chalk's too");
    }

    static void NoneMissing(KitRecipe r, string type, string what)
    {
        Assert.IsNotNull(r, what);
        Assert.AreEqual(("chalk", type), (r.city, r.type), what);
        Assert.IsNotEmpty(r.near, what);
        foreach (var s in r.near) Assert.AreNotEqual(CityLooks.Missing, s.look, what);
    }

    static void AllMissing(KitRecipe r, string what)
    {
        Assert.IsNotNull(r, what);
        Assert.IsNotEmpty(r.near, what);
        foreach (var s in r.near) Assert.AreEqual(CityLooks.Missing, s.look, what);
    }
}

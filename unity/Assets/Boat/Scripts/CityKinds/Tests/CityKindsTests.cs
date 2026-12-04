// The catalog of city kinds (round 1 of docs/design/studies/city-kind/): the nine records are the nine city themes, and every part's id is found where that part lives today; only the plan and the ground are shared; since C104 (round 3) a theme's buildings are its kit's laid needs, in the kit's order and with every number the plan reads, each kit meets its plan's demands (its Must roles laid by its plan, and every role, the inn and the workshop the plan lays found in its kit), and the plan's rules are its shape's data.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class CityKindsTests
{
    [Test]
    public void TheNineKindsAreTheNineCityThemesInOrder()
    {
        Assert.AreEqual(CityThemes.All.Select(t => t.id).ToArray(), CityKinds.All.Select(k => k.id).ToArray());
        foreach (var k in CityKinds.All) Assert.AreSame(k, CityKinds.Find(k.id));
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
            Assert.AreSame(Hinterland.SharesOf(theme.id), CityKinds.Hinterland(k), k.id + " hinterland");
            Assert.IsNotNull(CityKinds.People(k), k.id + " people");
            Assert.AreSame(CityDays.Of(theme.id), CityKinds.People(k), k.id + " people");
            Assert.IsTrue(CityKinds.Night(k), k.id + " night");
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
            if (rules.wall == CityWalls.Bone) Assert.IsTrue(kit.WallOfPieces, $"{k.id}: a wall of rib pieces needs a kit that builds it");
            if (rules.terrace > 0f) Assert.IsTrue(laid.Any(n => n.role == BuildingRole.House), $"{k.id}: a terraced plan needs a house");
        }
    }

    [Test]
    public void ThePlansRulesAreTheirShapesDataOneAShapeTheStreetsEightSixAndThreeMetres()
    {
        var shapes = (CityLayout[])System.Enum.GetValues(typeof(CityLayout));
        Assert.AreEqual(shapes.Length, CityPlanRules.All.Length);
        foreach (var s in shapes)
        {
            var r = CityPlanRules.Of(s);
            Assert.AreEqual(s, r.layout);
            Assert.AreEqual((8f, 6f, 3f), (2f * r.HalfOf(RoadRank.Major), 2f * r.HalfOf(RoadRank.Minor), 2f * r.HalfOf(RoadRank.Lane)), s.ToString());
        }
        var bone = CityPlanRules.Of(CityLayout.SpineAndRibs);
        Assert.AreEqual((3f, true, true, false), (bone.terrace, bone.wellShrine, bone.gateYards, bone.innFire));
        Assert.AreSame(CityWalls.Bone, bone.wall);
        Assert.AreSame(CityWalls.Chalk, CityPlanRules.Of(CityLayout.StreetAndPlots).wall);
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
        Assert.AreEqual("bone.kelp", bone.People.cloth);
        Assert.Less(bone.Glow.low, bone.Glow.top);
        IKit chalk = CityKinds.Kit(CityKinds.Find("chalk"));
        Assert.IsNull(chalk.Ground);
        Assert.IsNull(chalk.StreetPiece("stall"));
        Assert.AreEqual(0, chalk.Play.Count);
        Assert.AreEqual(0, chalk.PlaceThings.Count);
        Assert.IsFalse(chalk.WallOfPieces);
        Assert.AreSame(bone.People, KitBuildings.Own("bone", c => c.people));
        Assert.IsNull(KitBuildings.Own("chalk", c => c.people), "a kit with no people's looks of its own draws no people, never in bone's");
    }

    [Test]
    public void AKitsPartIsItsOwnOrNothingNeverAnotherKits()
    {
        var parts = new (string name, System.Func<KitCity, object> part)[]
        {
            ("people", c => c.people), ("glow", c => c.glow), ("rooms", c => c.rooms), ("door stuff", c => c.doorStuff), ("ground", c => c.ground),
        };
        foreach (var k in CityKinds.All)
        {
            var kit = CityKinds.Kit(k);
            foreach (var (name, part) in parts) Assert.AreSame(part(kit), KitBuildings.Own(k.kit, part), $"{k.id}: {name}");
            var lamp = KitBuildings.DoorLamp(k.kit);
            if (kit.doorLamp == null) Assert.IsNull(lamp, k.id);
            else Assert.AreEqual((kit.id, kit.doorLamp), (lamp.city, lamp.type), k.id);
        }
        Assert.IsNull(KitBuildings.Own<KitPeople>(null, c => c.people));
        var bone = CityKinds.Kit(CityKinds.Find("bone"));
        Assert.IsNotNull(bone.people);
        Assert.IsNotNull(bone.glow);
        Assert.IsNotNull(bone.rooms);
        Assert.AreEqual("oil lamp", KitBuildings.DoorLamp("bone").type);
        Assert.IsNotNull(KitBuildings.DoorStuff(KitBuildings.Make("bone", "rib house", 7f, 12f, 1)));
        var flintHouse = KitBuildings.Make("chalk", "flint house", 7f, 12f, 1);
        Assert.IsNull(KitBuildings.DoorStuff(flintHouse), "chalk has no doors of its own: no door's sound, not baleen's");
        Assert.IsNull(KitBuildings.DoorLamp("chalk"), "no lamp by a chalk door, not bone's oil lamp");
        Assert.IsNull(KitBuildings.Own("chalk", c => c.rooms), "no chalk room furnished from bone's rooms");
        Assert.IsNull(KitBuildings.Own("chalk", c => c.glow), "no chalk wall glowing as bone's do");
        Assert.IsNull(KitBuildings.Own("chalk", c => c.people), "no chalk person in bone's kelp");
    }
}

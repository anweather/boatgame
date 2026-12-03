// The catalog of city kinds (round 1 of docs/design/studies/city-kind/): the nine records are the nine city themes, and every part's id is found where that part lives today; only the plan and the ground are shared, and the kit's types and the theme's buildings are one list in name and size.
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
    public void EveryBuildingOfAThemeIsATypeOfItsKitOfTheSameSize()
    {
        var apart = new List<string>();
        foreach (var k in CityKinds.All)
        {
            var theme = CityKinds.Theme(k);
            foreach (var b in theme.buildings)
            {
                if (b.kit == null) { apart.Add($"{k.id}: {b.name} has no recipe"); continue; }
                var kit = KitBuildings.City(b.kitCity ?? theme.kit);
                var type = kit.Type(b.kit);
                if (type == null) { if (kit.Piece(b.kit) == null) apart.Add($"{k.id}: {b.name} as {b.kit} not in the kit"); continue; }
                if (b.kit == b.name && (System.Math.Abs(type.frontage - b.width) > 0.01f || System.Math.Abs(type.depth - b.depth) > 0.01f)) apart.Add($"{k.id}: {b.name} {b.width} x {b.depth}, its kit's {type.frontage} x {type.depth}");
            }
        }
        TestContext.Out?.WriteLine(string.Join("\n", apart));
        Assert.IsEmpty(apart);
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
        Assert.AreSame(bone.People, KitBuildings.Own("chalk", c => c.people), "a kit with no people's looks of its own borrows the one that has them, as every city did before");
    }
}

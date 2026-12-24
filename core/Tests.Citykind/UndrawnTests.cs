// What stands for a piece no city has drawn yet (the user's friends, 2026-12-24), both ways: with the mark on (the Editor, the core's tests, -undrawn) the magenta-and-black block of the part's size, in a player's build nothing at all, so that nothing solid is left either; its people in chalk's looks, its street stairs still walked, in the city's footing. Every way a city asks for a piece it lacks ends at the makers asked here.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class UndrawnTests
{
    static readonly float[] Rise = { 0f, 0.2f };

    static IEnumerable<string> Kinds => CityThemes.All.SelectMany(t => CityPlanRules.Of(t.layout).quarters).SelectMany(q => q.dressing)
        .Concat(new[] { FurnitureKind.MarketStall, "lamp post", "bench", "bollard", "trough", "well-head", CitySquares.Stone, "inn table", "inn bench", "inn fire", "inn lamp", KitBuildings.DoorLampKind }).Distinct();

    static bool AllMarks(KitRecipe r) => r != null && r.near.Count > 0 && r.near.All(s => s.look == CityLooks.Missing);

    [Test]
    public void TheMarkIsOnButInAPlayersBuildThatDoesNotAskForIt()
    {
        Assert.IsTrue(Undrawn.MarkedIn(false, new string[0]), "the Editor and the core's tests");
        Assert.IsFalse(Undrawn.MarkedIn(true, new[] { "Boat.exe", "-new-game" }), "a friend's game");
        Assert.IsTrue(Undrawn.MarkedIn(true, new[] { "Boat.exe", Undrawn.Flag }), "a player's build asked to show them");
        Assert.IsTrue(Undrawn.Marked, "this test run");
        Assert.IsTrue(CommandLine.Switches.Any(s => s.name == Undrawn.Flag), "in the switches' table");
    }

    [Test]
    public void APieceNotDrawnIsTheCheckerWithTheMarkAndNotThereAtAllWithout()
    {
        foreach (var kit in KitBuildings.All)
        {
            foreach (var kind in Kinds)
            {
                Assert.IsTrue(AllMarks(KitBuildings.Missing(kit.id, kind, KitBuildings.MissingSize(kind), true)), $"{kit.id}'s {kind}");
                Assert.IsNull(KitBuildings.Missing(kit.id, kind, KitBuildings.MissingSize(kind), false), $"{kit.id}'s {kind}: neither drawn nor solid");
            }
            Assert.IsTrue(AllMarks(KitBuildings.MissingRun(kit.id, Rise, 1f, 1f, 1f, true)), $"{kit.id}'s field wall");
            Assert.IsNull(KitBuildings.MissingRun(kit.id, Rise, 1f, 1f, 1f, false), $"{kit.id}'s field wall: neither drawn nor solid");
        }
    }

    [Test]
    public void EveryAskForAPieceAKitLacksEndsAtTheMark()
    {
        foreach (var kit in KitBuildings.All)
        {
            foreach (SettlementRole role in System.Enum.GetValues(typeof(SettlementRole)))
                Assert.AreEqual(kit.SettlementPiece(role) == null, AllMarks(KitBuildings.Settlement(kit.id, role, 2f, 1f, 7)), $"{kit.id}'s {role}");
            Assert.AreEqual(kit.fieldWall == null, AllMarks(KitBuildings.FieldWall(kit.id, Rise, 3)), $"{kit.id}'s field wall");
            Assert.AreEqual(kit.doorLamp == null, AllMarks(KitBuildings.DoorLamp(kit.id)), $"{kit.id}'s door lamp");
        }
    }

    [Test]
    public void NobodyInAPlayersGameIsMagentaOrInBonesClothes()
    {
        Assert.AreSame(KitBuildings.MissingPeople, KitBuildings.PeopleFor(true));
        var people = KitBuildings.PeopleFor(false);
        Assert.AreSame(KitBuildings.People("chalk"), people);
        Assert.IsNotEmpty(people.clothes);
        foreach (var look in people.clothes.Select(c => c.look).Concat(new[] { people.skin, people.dark, people.pale })) StringAssert.StartsWith("chalk.", look);
    }

    [Test]
    public void AStreetsStairIsWalkedEitherWayAndCutAsItWas()
    {
        Assert.AreSame(KitStair.Missing, KitStair.For(CityLooks.Stone, true));
        var stair = KitStair.For(CityLooks.Stone, false);
        Assert.AreNotSame(KitStair.Missing, stair);
        Assert.AreEqual(KitStair.Missing.cut, stair.cut, "the plan lays the same city with the mark and without");
    }
}

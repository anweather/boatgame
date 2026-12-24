using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// A voice along the ship's deck (#1663): off by default and then the fall in play to the letter; on, the bow is heard at the wheel on a fair day and lost in a great storm, nothing heard in a storm changes, and below decks, in a cabin or off the boat it is as it was; and the voices in play ask it.
public class DeckVoiceTests
{
    const float Fair = -29.3f, Storm = -19.5f;
    static readonly Vector3 Bow = new(0f, ShipPlan.ForeDeck, 12.2f), Cabin = new(0f, ShipPlan.MainDeck, 10.6f);

    static float At(bool on, Vector3 a, Vector3 b) =>
        DeckVoice.HeardDb(DeckVoice.Reach(on, true, DeckVoice.InTheOpen(a) && DeckVoice.InTheOpen(b)), (a - b).magnitude);

    [Test]
    public void ItIsOffUnlessAskedFor() => Assert.IsFalse(DeckVoice.On);

    [Test]
    public void TheBowReachesTheWheelOnAFairDayAndNotInAGreatStorm()
    {
        Assert.Less(At(false, Bow, ShipPlan.Helm), Fair, "as it is");
        Assert.Greater(At(true, Bow, ShipPlan.Helm), Fair + 3f);
        Assert.Less(At(true, Bow, ShipPlan.Helm), Storm - 3f);
    }

    [Test]
    public void ACallFromTheNestIsHeardAtTheWheelInAGaleAndLostInAGreatStorm()
    {
        const float gale = -23.3f;
        var nest = new Vector3(0f, ShipPlan.NestFloor, ShipPlan.MainMast.z + ShipPlan.NestLean);
        float far = (nest - ShipPlan.Helm).magnitude, called = DeckVoice.HeardDb(DeckVoice.AlongADeck, far, DeckVoice.NearOf(DeckVoice.AlongADeck, nest, ShipPlan.Helm, true));
        TestContext.Out?.WriteLine($"{far:0.0} m: {called:0.0} dB, {DeckVoice.HeardDb(DeckVoice.AlongADeck, far):0.0} as along a deck");
        Assert.Less(DeckVoice.HeardDb(DeckVoice.AlongADeck, far), gale, "an ordinary voice is lost");
        Assert.Greater(called, gale + 1f);
        Assert.Less(called, Storm);
        Assert.AreEqual(DeckVoice.Cupped, DeckVoice.NearOf(DeckVoice.AlongADeck, ShipPlan.Helm, nest, true), "and the answer");
        Assert.AreEqual(DeckVoice.Near, DeckVoice.NearOf(DeckVoice.Far, nest, Cabin, true), "not in a cabin, nor with the switch off");
        Assert.AreEqual(DeckVoice.Near, DeckVoice.NearOf(DeckVoice.AlongADeck, nest, nest, true), "two aloft talk as anywhere");
        Assert.AreEqual(DeckVoice.Near, DeckVoice.NearOf(DeckVoice.AlongADeck, Bow, ShipPlan.Helm, true));
    }

    [Test]
    public void AStormDrownsWhatItDrowned()
    {
        for (float d = 0.5f; d <= DeckVoice.Far * DeckVoice.FadesFrom; d += 0.5f)
            Assert.AreEqual(DeckVoice.HeardDb(DeckVoice.Far, d), DeckVoice.HeardDb(DeckVoice.AlongADeck, d), 1e-4f, $"{d} m");
        for (float d = DeckVoice.Far * DeckVoice.FadesFrom; d < 40f; d += 0.5f) Assert.Less(DeckVoice.HeardDb(DeckVoice.AlongADeck, d), Storm, $"{d} m");
    }

    [Test]
    public void BelowDecksInACabinOrOffTheBoatNothingChanges()
    {
        Assert.IsTrue(DeckVoice.InTheOpen(ShipPlan.Helm));
        Assert.IsTrue(DeckVoice.InTheOpen(Bow));
        Assert.IsTrue(DeckVoice.InTheOpen(new Vector3(0f, ShipPlan.NestFloor, ShipPlan.MainMast.z)));
        Assert.IsFalse(DeckVoice.InTheOpen(Cabin));
        foreach (var place in ShipPlan.RowingPlaces) Assert.IsFalse(DeckVoice.InTheOpen(place));
        Assert.AreEqual(At(false, Cabin, ShipPlan.Helm), At(true, Cabin, ShipPlan.Helm));
        Assert.AreEqual(DeckVoice.Far, DeckVoice.Reach(true, false, true));
    }

    [Test]
    public void OnlyTwoInTheOpenOnTheOneBoatHearEachOtherAlongIt()
    {
        object ship = new(), other = new();
        var helm = ShipPlan.Helm;
        Assert.AreEqual(DeckVoice.AlongADeck, DeckVoice.Between(true, ship, Bow, ship, helm, true));
        Assert.AreEqual(DeckVoice.Far, DeckVoice.Between(false, ship, Bow, ship, helm, true), "off");
        Assert.AreEqual(DeckVoice.Far, DeckVoice.Between(true, ship, Bow, other, helm, true), "on two boats");
        Assert.AreEqual(DeckVoice.Far, DeckVoice.Between(true, ship, Bow, null, helm, true), "one ashore or in the water");
        Assert.AreEqual(DeckVoice.Far, DeckVoice.Between(true, null, Bow, null, helm, true), "both ashore");
        Assert.AreEqual(DeckVoice.Far, DeckVoice.Between(true, ship, Cabin, ship, helm, true), "one in the cabin");
        Assert.AreEqual(DeckVoice.AlongADeck, DeckVoice.Between(true, ship, Cabin, ship, helm, false), "a raft has no rooms");
    }

    [Test]
    public void TheVoicesInPlayAskIt()
    {
        string play = File.ReadAllText(Path.Combine(Here(), "../../unity/Assets/Boat/Scripts/Net/NetVoice.cs"));
        Assert.AreEqual(1, Regex.Matches(play, @"DeckVoice\.Between\(DeckVoice\.On,").Count);
        Assert.AreEqual(2, Regex.Matches(play, @"Configure\([^;]*body\.Horn, reach, full\);").Count);
    }

    [Test]
    public void ItsFallIsTheOneInPlay()
    {
        string play = File.ReadAllText(Path.Combine(Here(), "../../unity/Assets/Boat/Scripts/Net/NetVoice.cs"));
        float Of(string name) => float.Parse(Regex.Match(play, name + @" = ([0-9.]+)f").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        Assert.AreEqual(Of(@"\bNear"), DeckVoice.Near);
        Assert.AreEqual(Of(@"\bFar"), DeckVoice.Far);
        Assert.AreEqual(Of(@"\bSteep"), DeckVoice.Steep);
        Assert.AreEqual(Of(@"\bLoudDb"), DeckVoice.LoudDb);
    }

    static string Here([CallerFilePath] string file = "") => Path.GetDirectoryName(file);
}

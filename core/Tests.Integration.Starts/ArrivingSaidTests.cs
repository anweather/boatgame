// The dark screen of a saved game put back never stands without a word: the city's name, or that one's island is being made, or aboard the islands; one line of it at a time, but an honest one at the foot when it takes too long; and it lifts whole.
using NUnit.Framework;

public class ArrivingSaidTests
{
    [Test, Category("Smoke")]
    public void TheDarkAlwaysHasAWord()
    {
        Assert.AreEqual("Your island is being made", ArrivingSaid.At(false));
        Assert.AreEqual("The islands are being made.", ArrivingSaid.At(true));
        foreach (bool aboard in new[] { false, true })
        {
            Assert.AreEqual("Whitehaven", ArrivingSaid.At(aboard, "Whitehaven"));
            Assert.AreNotEqual("", ArrivingSaid.At(aboard, ""), "a city nobody can name");
        }
    }

    [Test]
    public void TheFootSpeaksOnlyWhereItSaysMore()
    {
        var hold = new StartHold();
        Assert.AreEqual(StartHold.Making, ArrivingSaid.IslandsMade);
        Assert.IsFalse(ArrivingSaid.FootSays(hold.Line));
        hold.Step(StartHold.LongFrom + 1f, false, false, false, false);
        Assert.IsTrue(ArrivingSaid.FootSays(hold.Line), "it takes more than two minutes");
    }

    [Test]
    public void ItLiftsWholeAndTheSoundWithIt()
    {
        Assert.AreEqual((1f, 0f), (ArrivingSaid.Dark(0f), ArrivingSaid.Dark(ArrivingSaid.Lifts)));
        Assert.AreEqual((1f, ArrivingSaid.Quiet), (ArrivingSaid.Loud(0f), ArrivingSaid.Loud(1f)));
    }
}

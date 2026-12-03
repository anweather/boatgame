using NUnit.Framework;

// The boats' fair-weather pace (the curator's ruling, H11): the asks read the boats' own numbers, and the slower of two boats is the one that ties the chart's cord.
public class BoatPaceTests
{
    [Test]
    public void TheAsksPaceIsTheBoatsOwn()
    {
        foreach (AskBoat b in System.Enum.GetValues(typeof(AskBoat)))
            Assert.AreEqual(BoatPace.MetresASecond(b), AskPace.Default.MetresASecond(b), b.ToString());
    }

    [Test]
    public void TheSlowestBoatTiesTheCord()
    {
        Assert.AreEqual(AskBoat.Raft, BoatPace.Slower(AskBoat.Ship, AskBoat.Raft));
        Assert.AreEqual(AskBoat.Canoe, BoatPace.Slower(AskBoat.Canoe, AskBoat.Ship));
        var chart = new Chart(1);
        chart.Fleet(BoatPace.Slower(AskBoat.Canoe, AskBoat.Ship));
        Assert.AreEqual(BoatPace.Canoe * (float)chart.settings.pace.DaySeconds, chart.DaySail, 1f, "a canoe's day");
    }
}

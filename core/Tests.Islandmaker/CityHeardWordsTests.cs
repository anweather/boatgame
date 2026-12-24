// What is said of the three cities' signs (CityHeardWords): two short sentences at most, nobody names a city or sends the crew there, no kilometre, and where the water runs from by the sun.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityHeardWordsTests
{
    static readonly HeardAs[] things = (HeardAs[])Enum.GetValues(typeof(HeardAs));

    [Test]
    public void TwoShortSentencesAndNeverAMessage()
    {
        foreach (var line in things.SelectMany(CityHeardWords.Of))
        {
            Assert.LessOrEqual(line.Length, 96, line);
            Assert.LessOrEqual(line.Count(c => c is '.' or '?' or '!'), 2, line);
            foreach (string told in new[] { "city", "town", "mountain", "cave", "under the sea", "clouds", "you should", "sail to", "go there", "km" })
                StringAssert.DoesNotContain(told, line.ToLowerInvariant());
        }
    }

    [Test]
    public void WhoeverLivesWhereASignIsHasThreeOpinionsAndNobodyIsThereAtTheCityOrOnTheWay()
    {
        foreach (var t in things)
            Assert.That(CityHeardWords.Of(t).Length, t is HeardAs.FirstLight or HeardAs.StandingSmoke or HeardAs.StillSquare or HeardAs.StrayKite or HeardAs.WarmRaft or HeardAs.SwimmingLine or HeardAs.FallenKite ? Is.EqualTo(0) : Is.GreaterThanOrEqualTo(3), $"{t}");
    }

    [Test]
    public void WhereTheWaterComesFromIsToldByTheSun()
    {
        var sign = new HeardSign { thing = HeardAs.EyelessFish, runsFrom = 180f };
        Assert.AreEqual("The water there comes from where the sun stands at noon. Salt like that takes the eyes.", CityHeardWords.Say(sign, 2, true));
        Assert.AreEqual(CityHeardWords.Say(sign, 0, true), CityHeardWords.Say(sign, 3, true));
        Assert.IsNull(CityHeardWords.Say(new HeardSign { thing = HeardAs.StillSquare }, 1, true));
    }

    [Test]
    public void NobodySaysWhereTheWaterComesFromBeforeTheShipFloats([Values(HeardAs.EyelessFish, HeardAs.StrangeKnot)] HeardAs thing)
    {
        for (int day = 0; day < 12; day++) StringAssert.DoesNotContain("comes from", CityHeardWords.Say(new HeardSign { thing = thing }, day, false));
    }
}

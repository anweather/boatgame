// The carved tallies and their shuffle (D40): 52 tallies, four suits of thirteen; the same seed, moment and cut give the same order on every machine and a different cut or moment another; the order is a shuffle of the whole deck; over 100,000 shuffles each tally's place is even to within 2%; the deal goes round from the top.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class CardsTests
{
    const int Shuffles = 100000;

    [Test]
    public void ATallyIsItsSuitAndRank()
    {
        Assert.AreEqual(52, Cards.DeckSize);
        Assert.AreEqual(0, Cards.Of(Suit.Fish, 1));
        Assert.AreEqual(51, Cards.Of(Suit.Star, 13));
        for (int t = 0; t < Cards.DeckSize; t++) Assert.AreEqual(t, Cards.Of(Cards.SuitOf(t), Cards.RankOf(t)));
        Assert.AreEqual("10 Shell", Cards.Name(Cards.Of(Suit.Shell, 10)));
    }

    [Test]
    public void TheSameSeedMomentAndCutGiveTheSameOrderAndADifferentCutAnother()
    {
        var a = Cards.Shuffled(41, 5123.4567, 17);
        var b = Cards.Shuffled(41, 5123.4567, 17);
        CollectionAssert.AreEqual(a, b);
        CollectionAssert.AreEquivalent(Enumerable.Range(0, Cards.DeckSize), a);
        CollectionAssert.AreNotEqual(a, Cards.Shuffled(41, 5123.4567, 18), "another cut");
        CollectionAssert.AreNotEqual(a, Cards.Shuffled(41, 5123.4587, 17), "two thousandths of a second later");
        CollectionAssert.AreNotEqual(a, Cards.Shuffled(42, 5123.4567, 17), "another world");
        CollectionAssert.AreEqual(a, Cards.Shuffled(41, 5123.4567004, 17), "the same moment to the thousandth");
    }

    [Test]
    public void EveryCutGivesItsOwnOrder()
    {
        var seen = new HashSet<string>();
        for (int cut = 1; cut < Cards.DeckSize; cut++) Assert.IsTrue(seen.Add(string.Join(",", Cards.Shuffled(7, 900.0, cut))), $"cut {cut}");
        var cuts = new HashSet<string>();
        for (int ms = 0; ms < 1000; ms++) Assert.IsTrue(cuts.Add(string.Join(",", Cards.Shuffled(7, 900.0 + ms / 1000.0, 3))), $"moment {ms}");
    }

    [Test]
    public void EachTallysPlaceIsEvenToWithinTwoPercent()
    {
        var at = new int[Cards.DeckSize, Cards.DeckSize];
        var placeSum = new long[Cards.DeckSize];
        for (int s = 0; s < Shuffles; s++)
        {
            var order = Cards.Shuffled(3 + s % 5, 1000.0 + s * 0.731, 1 + s % 51);
            for (int place = 0; place < Cards.DeckSize; place++)
            {
                at[order[place], place]++;
                placeSum[order[place]] += place;
            }
        }
        const int Quarters = 4, QuarterPlaces = Cards.DeckSize / Quarters;
        double evenQuarter = Shuffles / (double)Quarters, evenPlace = Shuffles / (double)Cards.DeckSize, middle = (Cards.DeckSize - 1) / 2.0;
        double worstQuarter = 0, worstMean = 0, worstPlace = 0, chi = 0;
        for (int t = 0; t < Cards.DeckSize; t++)
        {
            for (int q = 0; q < Quarters; q++)
            {
                int n = 0;
                for (int place = q * QuarterPlaces; place < (q + 1) * QuarterPlaces; place++) n += at[t, place];
                worstQuarter = System.Math.Max(worstQuarter, System.Math.Abs(n - evenQuarter) / evenQuarter);
            }
            for (int place = 0; place < Cards.DeckSize; place++)
            {
                double off = at[t, place] - evenPlace;
                chi += off * off / evenPlace;
                worstPlace = System.Math.Max(worstPlace, System.Math.Abs(off) / evenPlace);
            }
            worstMean = System.Math.Max(worstMean, System.Math.Abs(placeSum[t] / (double)Shuffles - middle) / middle);
        }
        int freedom = (Cards.DeckSize - 1) * (Cards.DeckSize - 1);
        TestContext.Out?.WriteLine($"100,000 shuffles: worst quarter {worstQuarter:P2}, worst mean place {worstMean:P2}, worst single place {worstPlace:P2}, chi-square {chi:F0} on {freedom}");
        Assert.Less(worstQuarter, 0.02, "each tally's share of each quarter of the deck");
        Assert.Less(worstMean, 0.02, "each tally's mean place");
        Assert.Less(worstPlace, 0.12, "each tally's share of each single place, about 4.5 standard errors");
        Assert.Less(chi, freedom + 5 * System.Math.Sqrt(2.0 * freedom), "the whole table");
    }

    [Test]
    public void TheDealGoesRoundFromTheTop()
    {
        var deck = new Deck(Cards.Fresh());
        var hands = new[] { new List<int>(), new List<int>(), new List<int>() };
        deck.Deal(hands, 1, 2);
        CollectionAssert.AreEqual(new[] { 2, 5 }, hands[0]);
        CollectionAssert.AreEqual(new[] { 0, 3 }, hands[1]);
        CollectionAssert.AreEqual(new[] { 1, 4 }, hands[2]);
        Assert.AreEqual(Cards.DeckSize - 6, deck.Left);
    }
}

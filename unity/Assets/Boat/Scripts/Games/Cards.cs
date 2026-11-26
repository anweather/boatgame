using System.Collections.Generic;

// The carved tallies (D40): a deck of 52 slats of bone and wood, four suits by a carved sign and its dye (fish, shell, bird, star) and thirteen ranks by notches cut along the edge in fives, as a tally is kept; a tally is a number 0 to 51. The shuffle is a pure sum of the world's seed, the shared clock's moment the shuffler's hands let go and the cut those hands gave (Seeded), so every machine gets the same order and no one can know it before the cut is made; the deal takes tallies off the top.
public enum Suit { Fish, Shell, Bird, Star }

public static class Cards
{
    public const int Suits = 4, Ranks = 13, DeckSize = Suits * Ranks, LowRank = 1, HighRank = Ranks;
    public const int Hidden = -2, NoTally = -1;
    public const int MomentStepsASecond = 1000;

    public static int Of(Suit suit, int rank) => (int)suit * Ranks + rank - LowRank;

    public static Suit SuitOf(int tally) => (Suit)(tally / Ranks);

    public static int RankOf(int tally) => tally % Ranks + LowRank;

    public static string Name(int tally) => RankOf(tally) + " " + SuitOf(tally);

    public static int Moment(double sharedSeconds) => unchecked((int)(long)System.Math.Floor(sharedSeconds * MomentStepsASecond));

    public static int[] Shuffled(int seed, double sharedSeconds, int cut)
    {
        int moment = Moment(sharedSeconds);
        var order = new int[DeckSize];
        for (int i = 0; i < DeckSize; i++) order[i] = i;
        for (int i = DeckSize - 1; i > 0; i--)
        {
            int j = (int)(Seeded.Unit(seed, moment, cut, i) * (i + 1));
            if (j > i) j = i;
            (order[i], order[j]) = (order[j], order[i]);
        }
        return order;
    }

    public static int[] Fresh()
    {
        var order = new int[DeckSize];
        for (int i = 0; i < DeckSize; i++) order[i] = i;
        return order;
    }

    public static int[] OfSuit(Suit suit)
    {
        var tallies = new int[Ranks];
        for (int r = 0; r < Ranks; r++) tallies[r] = Of(suit, r + LowRank);
        return tallies;
    }
}

public sealed class Deck
{
    readonly int[] order;
    int top;

    public Deck(int[] order)
    {
        this.order = (int[])order.Clone();
    }

    public int Left => order.Length - top;

    public int Draw() => top < order.Length ? order[top++] : Cards.NoTally;

    public void Deal(List<int>[] hands, int first, int each)
    {
        for (int k = 0; k < each; k++)
            for (int i = 0; i < hands.Length; i++) hands[(first + i) % hands.Length].Add(Draw());
    }
}

// The village gives (#1655): they want the ship as well, for one day they will all sail in her. When no piece of her has been paid for in a long while, an evening comes when a cloth lies on the village's board with small coins in it, some from everybody, out of the village's own chest and never more than it can spare beside what it has promised. It lies there until a hand takes it. Once in a game, twice at most, and never a second before the first is taken and a piece paid for since. Whoever the village has given to the wright trusts, once they have taken it (Vouches, Shipyard.vouched). A sum of the world's clock and the yard's book (D2): no roll, nothing taken away, and nothing said of how long it was.
public sealed class VillageGift
{
    public const int BeforeTheKeel = 45, BetweenPieces = 12, Most = 2, FromEach = 5, LeastCoins = 24;
    public const float FromHour = 18f, ToHour = 22f;

    public readonly Hoard cloth = new(HoardKind.Chest);
    public int beforeTheKeel = BeforeTheKeel, betweenPieces = BetweenPieces, most = Most, fromEach = FromEach;
    public int given, whySaid;
    public double lastAt;

    public bool Lies => cloth.coins > 0;

    public bool Vouches => given > 1 || given == 1 && !Lies;

    public bool WhyUnsaid => whySaid < given;

    public static bool Evening(float hour) => hour >= FromHour && hour < ToHour;

    public bool Wanted(Shipyard yard, double now)
    {
        if (Lies || given >= most || yard == null || yard.launched > 0 || yard.Left == 0 || !yard.Offers(YardWork.Order)) return false;
        int pieces = yard.paidAt.Count;
        double since = pieces > 0 ? yard.paidAt[pieces - 1] : 0.0;
        if (given > 0 && since <= lastAt) return false;
        return now - since >= (pieces == 0 ? beforeTheKeel : betweenPieces) * GameDay.Seconds;
    }

    public int Lay(Settlement village, int spare, double now)
    {
        int coins = System.Math.Min(village.people * fromEach, spare);
        if (coins < LeastCoins || !village.chest.MoveCoins(cloth, coins, "the village's gift")) return 0;
        given++;
        lastAt = now;
        return coins;
    }

    public int Take(Hoard purse)
    {
        int coins = cloth.coins;
        return coins > 0 && cloth.MoveCoins(purse, coins, "the village's gift") ? coins : 0;
    }
}

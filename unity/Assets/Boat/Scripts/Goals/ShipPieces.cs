// The ship in five pieces (#1655): her keel, her ribs, her planks, her deck and masts, her sails and name, each paid for in order at the yard, each with its coins, its goods, its days on the slip and the standing it wants, and what the crew sees of it when it comes back. The whole price is the ShipPrice's own, shared over the pieces by their weights, so the five together always cost exactly what she does.
public sealed class ShipPiece
{
    public string name, seen;
    public int coins, timber, resin, sails, standing;
    public double seconds;
}

public sealed class PieceShare
{
    public readonly string name, seen;
    public readonly int coins, timber, resin, sails, days;

    public PieceShare(string name, string seen, int coins, int timber, int resin, int sails, int days = 1)
    {
        this.name = name;
        this.seen = seen;
        this.coins = coins;
        this.timber = timber;
        this.resin = resin;
        this.sails = sails;
        this.days = days;
    }
}

public static class ShipPieces
{
    public const int Count = 5;

    public static readonly PieceShare[] Five =
    {
        new("her keel", "a keel lies on the slip", 100, 3, 0, 0),
        new("her ribs", "her ribs stand along the keel", 120, 3, 0, 0),
        new("her planks", "her planks are closed and tarred", 140, 2, 6, 0),
        new("her deck and masts", "her deck is laid and her masts lie beside her", 120, 2, 0, 0),
        new("her sails and name", "her masts are up, her sails are bent on and her name is on her stern", 120, 0, 0, 3),
    };

    public static ShipPiece[] Of(ShipPrice price)
    {
        var shares = price.shares;
        var pieces = new ShipPiece[shares.Length];
        for (int k = 0; k < pieces.Length; k++)
            pieces[k] = new ShipPiece
            {
                name = shares[k].name,
                seen = shares[k].seen,
                coins = Part(price.coins, shares, k, s => s.coins),
                timber = Part(price.timber, shares, k, s => s.timber),
                resin = Part(price.resin, shares, k, s => s.resin),
                sails = Part(price.sails, shares, k, s => s.sails),
                standing = (price.standing * (k + 1) + pieces.Length - 1) / pieces.Length,
                seconds = price.buildMinutes * 60.0 * shares[k].days / Sum(shares, shares.Length, s => s.days),
            };
        return pieces;
    }

    static int Part(int whole, PieceShare[] shares, int k, System.Func<PieceShare, int> of)
    {
        long all = System.Math.Max(1, Sum(shares, shares.Length, of));
        return (int)(whole * (long)Sum(shares, k + 1, of) / all - whole * (long)Sum(shares, k, of) / all);
    }

    static int Sum(PieceShare[] shares, int count, System.Func<PieceShare, int> of)
    {
        int sum = 0;
        for (int k = 0; k < count; k++) sum += of(shares[k]);
        return sum;
    }
}

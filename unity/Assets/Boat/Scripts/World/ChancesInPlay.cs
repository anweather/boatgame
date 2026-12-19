// The game's chance moments in play (D23, B289, B293, B292): the one ChanceBook of a game, begun from the world's seed by the first thing that needs it; the keeper (the host, or a lone player) begins and settles the moments and sends its book to the others whenever it changes and every ResendEvery seconds (so one who joins late hears it), each other player follows the keeper's (ChanceBook.Join, then Heard) and never begins one; the book's budget is kept with the game (SaveGame.chance), and one loaded before the book is begun is kept for it. Plain C#, built in the core: the game hands it the clock, whether this machine keeps the world, whether others are here, and how to send.
public static class ChancesInPlay
{
    public const double ResendEvery = 5.0;

    static ChanceBook book;
    static ChanceShared sent;
    static double sentAt = double.NegativeInfinity;
    static bool following;
    static ChanceShared? loaded;

    public static ChanceBook Book => book;

    public static FreakWaves Freaks { get; private set; } = new();

    public static ChanceBook Of(int seed, double now)
    {
        if (book == null || book.Seed != seed)
        {
            book = new ChanceBook(seed);
            following = false;
            if (loaded is { } l) book.Load(l, now);
            loaded = null;
        }
        return book;
    }

    public static void Forget()
    {
        book = null;
        Freaks = new FreakWaves();
        loaded = null;
        following = false;
        sent = default;
        sentAt = double.NegativeInfinity;
    }

    public static void Share(double now, bool keeper, bool others, System.Action<ChanceShared> send)
    {
        if (book == null) return;
        if (!keeper)
        {
            if (following) return;
            following = true;
            book.Join(book.Shared, now);
            return;
        }
        if (following)
        {
            following = false;
            book.Leave();
        }
        if (!others) return;
        if (book.Shared.Equals(sent) && now - sentAt < ResendEvery) return;
        sent = book.Shared;
        sentAt = now;
        send(sent);
    }

    public static void Heard(ChanceShared host, double now, bool keeper)
    {
        if (book == null || keeper) return;
        if (!following)
        {
            following = true;
            book.Join(host, now);
        }
        else if (!host.waiting.Waiting && book.IsWaiting) book.Load(host, now);
        else book.Heard(host, now);
    }

    public static ChanceShared Saved => book != null ? book.Shared : default;

    public static void Load(ChanceShared saved, double now)
    {
        if (book != null) book.Load(saved, now);
        else loaded = saved;
    }
}

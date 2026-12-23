using System.Linq;
using NUnit.Framework;

// The crew's one book (CrewBook, #1655, #1656): what is paid at the yard and what the Debug page's hand puts in are one count, the one the slip is drawn from; it is saved and told to a friend with the coins, the asks and what the raft has earned, and the raft's prices in it are the ones the evenings are counted by.
public class CrewBookTests
{
    const string Ann = "ann";

    static readonly ShipCity City = new(4711, new[] { "grain", "wool" }, new[] { "cod" });

    static CrewBook Opened()
    {
        var book = new CrewBook();
        book.Found(1, City, "chalk");
        book.Begun(1, HomeBoardTests.SeaOf(1));
        return book;
    }

    static string Shape(CrewAsks a) => $"{string.Join(",", a.yard.paidAt)} {a.yard.launched} raft {a.raft.Mask()} jobs {a.jobs}";

    [Test]
    public void TheYardAndTheDebugPageWriteOneBook()
    {
        var book = Opened();
        var asks = book.Asks;
        asks.Advance(HomeBoardTests.At(0));
        asks.Home.chest.MoveCoins(asks.Purse(Ann), 200);
        asks.journal.Stands(City.place, 1);
        long coins = asks.Coins;
        Assert.Greater(asks.PayTheYard(Ann, 100.0), 0);
        Assert.AreEqual(1, book.PiecesPaid, "paid for at the yard");
        Assert.IsTrue(book.PayAPieceByHand(200.0));
        Assert.AreEqual((2, 2), (book.PiecesPaid, asks.yard.paidAt.Count));
        Assert.AreEqual("her planks", asks.yard.Next.name, "the yard goes on from what the hand put in");
        while (book.PayAPieceByHand(300.0)) { }
        Assert.AreEqual(asks.yard.pieces.Length, book.PiecesPaid, "and never a sixth piece");
        Assert.AreEqual(coins, asks.Coins, "the hand moves no coin");
    }

    [Test]
    public void ASaveAndAFriendReadTheSameBook()
    {
        var book = Opened();
        var asks = book.Asks;
        asks.jobs = 2;
        book.PayAPieceByHand(120.5);
        book.PayAPieceByHand(130.25);
        asks.raft.Fit(RaftEarned.Rack);
        asks.raft.HandOver(RaftEarned.Shelter);
        var friend = Opened();
        Assert.AreEqual(AsksSaved.Read.Read, friend.Read(AsksSaved.Write(asks), 1, asks.sea, out var theirs));
        friend.Asks = theirs;
        Assert.AreEqual(Shape(asks), Shape(theirs));
        Assert.AreEqual(RaftHeld.InHand, theirs.raft.steps[RaftEarned.Shelter]);
        Assert.AreEqual(asks.yard.DoneAt(1), friend.Yard.DoneAt(1), "she rises by the same clock");
        Assert.AreEqual(AsksSaved.Write(asks), AsksSaved.Write(theirs));
    }

    [Test]
    public void ASaveOfTheTradeFromBeforeTheYardKeepsItsCoinsAndHasAnEmptySlip()
    {
        var old = new CrewAsks(1, HomeBoardTests.SeaOf(1));
        old.Advance(HomeBoardTests.At(0));
        old.Home.chest.MoveCoins(old.Purse(Ann), 21);
        old.raft.Fit(RaftEarned.Mat);
        string text = AsksSaved.Write(old).Replace($"asks {AsksSaved.Version}\n", "asks 3\n");
        Assert.AreEqual(AsksSaved.Read.Read, Opened().Read(text, 1, old.sea, out var asks));
        Assert.AreEqual((21, true, 0), (asks.Purse(Ann).coins, asks.raft.Has(RaftEarned.Mat), asks.yard.paidAt.Count));
    }

    [Test]
    public void NothingIsPaidOrOpenedBeforeTheWorldsYardIsFound()
    {
        var book = new CrewBook();
        Assert.IsFalse(book.Knows(1));
        Assert.AreEqual((0, false), (book.PiecesPaid, book.PayAPieceByHand(1.0)));
        book.Found(1, null, "chalk");
        Assert.IsTrue(book.Knows(1));
        Assert.IsFalse(book.Knows(2), "another world's yard is another's");
        Assert.AreEqual("", book.YardTheme);
        book.Begun(1, HomeBoardTests.SeaOf(1));
        Assert.IsFalse(book.PayAPieceByHand(1.0), "no city that builds ships, no yard");
        book.Forget();
        Assert.IsFalse(book.Knows(1));
        Assert.IsNull(book.Asks);
    }

    [Test]
    public void TheRaftsThingsCostAtTheStallWhatTheEveningsAreCountedBy()
    {
        Assert.AreEqual((RaftThings.Rack.coins, RaftThings.Shelter.coins, RaftThings.Shelter.flax, RaftThings.AfterStanding), (RaftEarned.RackPrice, RaftEarned.ShelterPrice, RaftEarned.ShelterFlax, RaftEarned.SoldAfterJobs));
    }
}

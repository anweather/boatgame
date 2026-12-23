using System.Linq;
using NUnit.Framework;

// The crew's one book (CrewBook, #1655, #1656): what is paid at the yard, bought at the stall or put in by the Debug page's hand is one count, the one the drawing asks; saved and told to a friend it reads the same; a text for a world not opened yet, or one this world cannot read, is kept as it came.
public class CrewBookTests
{
    const string Ann = "ann";

    static readonly ShipCity City = new(4711, new[] { "grain", "wool" }, new[] { "cod" });

    static CrewBook Opened(int seed = 1, ShipCity city = null)
    {
        var book = new CrewBook();
        book.Open(seed, HomeBoardTests.SeaOf(seed), city ?? City);
        return book;
    }

    static string Shape(CrewBook b) => $"{b.PiecesPaid} {string.Join(",", b.Yard.paidAt)} [{string.Join(",", b.Asks.raft.steps)}]";

    [Test]
    public void TheYardTheStallAndTheDebugPageWriteOneBook()
    {
        var book = Opened();
        var asks = book.Asks;
        asks.Advance(HomeBoardTests.At(0));
        asks.Home.chest.MoveCoins(asks.Purse(Ann), 300);
        asks.journal.Stands(City.place, 1);
        Assert.Greater(asks.PayTheYard(Ann, 100.0), 0);
        Assert.AreEqual(1, book.PiecesPaid, "paid for at the yard");
        Assert.IsTrue(book.PayAPieceByHand(200.0));
        Assert.AreEqual((2, 2), (book.PiecesPaid, asks.yard.paidAt.Count));
        Assert.AreEqual("her planks", asks.yard.Next.name, "the yard goes on from what the hand put in");
        Assert.IsFalse(book.Has(RaftThings.Rack));
        asks.journal.Stands(HomeSea.Home, RaftThings.AfterStanding);
        Assert.IsTrue(asks.stall.Buy(asks.stall.ForSale().Single(o => o.good == RaftThings.Rack.name), Ann));
        Assert.IsFalse(book.Has(RaftThings.Rack), "a thing in the hand until it is let go on her deck");
        Assert.IsTrue(asks.raft.Fit(RaftEarned.StepOf(RaftThings.Rack.name)));
        Assert.IsTrue(book.Has(RaftThings.Rack), "bought at the stall");
        Assert.IsTrue(book.GiveByHand(RaftThings.Shelter));
        Assert.IsTrue(asks.raft.Has(RaftThings.Shelter));
        Assert.IsFalse(asks.stall.ForSale().Exists(o => o.good == RaftThings.Shelter.name), "it is not sold twice");
        while (book.PayAPieceByHand(300.0)) { }
        Assert.AreEqual(asks.yard.pieces.Length, book.PiecesPaid, "and never a sixth piece");
    }

    [Test]
    public void ASaveAndAFriendReadTheSameBook()
    {
        var book = Opened();
        book.PayAPieceByHand(120.5);
        book.PayAPieceByHand(130.25);
        book.GiveByHand(RaftThings.Rack);
        var friend = Opened();
        Assert.AreEqual(AsksSaved.Read.Read, friend.Take(book.Text, 1));
        Assert.AreEqual(Shape(book), Shape(friend));
        Assert.AreEqual(book.Yard.DoneAt(1), friend.Yard.DoneAt(1), "she rises by the same clock");
        Assert.AreEqual(book.Text, friend.Text);
        var older = Opened();
        older.PayAPieceByHand(1.0);
        Assert.AreEqual(AsksSaved.Read.Empty, older.Take("", 1));
        Assert.AreEqual((0, false), (older.PiecesPaid, older.Has(RaftThings.Rack)), "a save from before the book is an empty one");
    }

    [Test]
    public void ATextComesBeforeItsWorldAndIsReadWhenTheWorldOpens()
    {
        var book = Opened(2);
        book.PayAPieceByHand(5.0);
        string text = book.Text;
        var late = new CrewBook();
        Assert.AreEqual((0, false, false), (late.PiecesPaid, late.Has(RaftThings.Rack), late.PayAPieceByHand(1.0)), "nothing is drawn or paid from a closed book");
        late.Take(text, 2);
        Assert.AreEqual(text, late.Text, "with no switch on, the save's text goes through unread");
        Assert.AreEqual(AsksSaved.Read.Read, late.Open(2, HomeBoardTests.SeaOf(2), City));
        Assert.AreEqual(1, late.PiecesPaid);
        late.Take(Opened(1).Text, 1);
        Assert.IsFalse(late.IsOpen, "another world's book waits for that world");
        late.Open(1, HomeBoardTests.SeaOf(1), City);
        Assert.AreEqual(0, late.PiecesPaid);
    }

    [Test]
    public void ABookThisWorldCannotReadIsGivenBackAsItCame()
    {
        var book = Opened();
        book.PayAPieceByHand(5.0);
        string text = book.Text;
        var noCity = new CrewBook();
        noCity.Open(1, HomeBoardTests.SeaOf(1), null);
        Assert.AreEqual(AsksSaved.Read.WillNotRead, noCity.Take(text, 1));
        Assert.AreEqual(0, noCity.PiecesPaid);
        Assert.AreEqual(text, noCity.Text, "nothing the crew paid for is lost by a game started without the cities");
    }

    [Test]
    public void TheVillagesTradeAndTheYardKeepOneBook()
    {
        var book = Opened();
        book.Asks.Advance(HomeBoardTests.At(0));
        book.Asks.Home.chest.MoveCoins(book.Asks.Purse(Ann), 400);
        book.Asks.journal.Stands(City.place, 1);
        Assert.IsTrue(book.Asks.stall.Buy(book.Asks.stall.ForSale().Single(o => o.good == HomeStall.Sail), Ann));
        int left = book.Asks.Purse(Ann).coins;
        int paid = book.Asks.PayTheYard(Ann, 9.0);
        Assert.AreEqual(left - paid, book.Asks.Purse(Ann).coins, "the purse the stall takes from is the purse the yard takes from");
        var friend = Opened();
        friend.Take(book.TextFor(true), 1);
        Assert.AreEqual((1, 0, book.Asks.Purse(Ann).coins), (friend.PiecesPaid, friend.Asks.stall.sails, friend.Asks.Purse(Ann).coins));
    }

    [Test]
    public void ABookOfEitherLinesThirdVersionStillOpens()
    {
        var story = Opened();
        story.Take("asks 3\nday 4\nraft 'cargo%20rack\nyard 4711 0\npiece 120.5\n", 1);
        Assert.AreEqual((1, true, false), (story.PiecesPaid, story.Has(RaftThings.Rack), story.Has(RaftThings.Shelter)), "the story's named what the raft had");
        var trade = Opened();
        trade.Take("asks 3\nday 2\npurse 'ann 21\njobs 1 2 0\nraft 1 1\nraft 2 2\n", 1);
        Assert.AreEqual((0, false, true, 21, 1), (trade.PiecesPaid, trade.Has(RaftThings.Rack), trade.Has(RaftThings.Shelter), trade.Asks.Purse(Ann).coins, trade.Asks.jobs), "the trade's numbered it, in the hand or aboard");
    }
}

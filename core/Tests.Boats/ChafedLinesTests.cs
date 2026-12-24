using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The crew's sheets chafing in play (B512, D23): each sail's sheet its own line and place, its strength its sail's share; hauled hard it frays, strains and parts, each told once; a boat left or a line renewed while it strains is eased so its moment passes; knotted it sets again, renewed at the village it is whole; kept and shared as records a follower's lines match the keeper's.
public class ChafedLinesTests
{
    const int Seed = 1;

    static List<ChafedLines.Hauled> Hauled(string boat, int mast, float strength, float load) =>
        new() { new ChafedLines.Hauled { boat = boat, mast = mast, strength = strength, pull = load * strength } };

    static readonly List<ChafedLines.Hauled> Nothing = new();

    static List<ChafedLines.Told> HoldUntil(ChafedLines lines, ChanceBook book, List<ChafedLines.Hauled> hauled, ref double now, System.Func<bool> done, double most = 14400.0, float dt = 0.5f)
    {
        var all = new List<ChafedLines.Told>();
        for (double t = 0; t < most && !done(); t += dt)
        {
            now += dt;
            all.AddRange(lines.Step(book, hauled, now, dt));
        }
        return all;
    }

    [Test]
    public void EachSheetIsItsOwnLineItsPlaceFromItsBoatAndMast()
    {
        Assert.AreNotEqual(ChafedLines.PlaceOf("Ship", 0), ChafedLines.PlaceOf("Ship", 1));
        Assert.AreNotEqual(ChafedLines.PlaceOf("Ship", 0), ChafedLines.PlaceOf("Raft", 0));
        Assert.AreEqual(ChafedLines.PlaceOf("Ship", 2), ChafedLines.PlaceOf("Ship", 2), "every machine finds the same place");
        Assert.AreNotEqual(FreakWaves.PlaceOf("Ship"), ChafedLines.PlaceOf("Ship", 0));
        Assert.AreEqual(LineChafe.StrengthOf(BoatDesign.Raft), ChafedLines.StrengthOf(BoatDesign.Raft, 1), 1e-3f, "the raft's one sheet as before");
        var ship = BoatDesign.Ship;
        Assert.AreEqual(LineChafe.StrengthOf(ship.sailArea / 3f), ChafedLines.StrengthOf(ship, 3), 1e-2f, "each of the ship's three a third");
    }

    [Test]
    public void HauledHardItFraysStrainsAndPartsEachToldOnce()
    {
        var lines = new ChafedLines();
        var book = new ChanceBook(Seed);
        float strength = ChafedLines.StrengthOf(BoatDesign.Raft, 1);
        var hard = Hauled("Raft", 0, strength, 0.75f);
        double now = 0.0;
        var told = HoldUntil(lines, book, hard, ref now, () => lines.Parted("Raft", 0));
        Assert.IsTrue(lines.Parted("Raft", 0), "frayed and hauled hard in a fresh breeze, in the end it parts");
        Assert.AreEqual(1, told.FindAll(t => t.news == ChafedLines.News.Frayed).Count, "frayed told once");
        Assert.AreEqual(1, told.FindAll(t => t.news == ChafedLines.News.Parted).Count, "parted told once");
        int straining = told.FindAll(t => t.news == ChafedLines.News.Straining).Count, held = told.FindAll(t => t.news == ChafedLines.News.Held).Count;
        Assert.AreEqual(straining, held + 1, "each strain ends held but the last, which parts");
        Assert.AreEqual(ChafedLines.News.Frayed, told[0].news, "the fraying is seen first");
        Assert.GreaterOrEqual(told.FindIndex(t => t.news == ChafedLines.News.Straining), 1);
        Assert.IsFalse(lines.Frayed("Raft", 0), "parted it is no longer shown frayed");
        TestContext.Out?.WriteLine($"the raft's sheet hauled at three quarters: frayed, {straining} strains, parted at {now / 60.0:0.0} minutes");
    }

    [Test]
    public void ABoatLeftWhileItsSheetStrainsIsEasedAndItsMomentPasses()
    {
        var lines = new ChafedLines();
        var book = new ChanceBook(Seed);
        float strength = ChafedLines.StrengthOf(BoatDesign.Raft, 1);
        double now = 0.0;
        HoldUntil(lines, book, Hauled("Raft", 0, strength, 0.75f), ref now, () => lines.Straining(book, "Raft", 0));
        Assert.IsTrue(lines.Straining(book, "Raft", 0));
        now += 1.0;
        var told = lines.Step(book, Nothing, now, 1f);
        Assert.IsFalse(book.IsWaiting, "nobody hauls it now: its moment passes");
        Assert.AreEqual(ChafedLines.News.Held, told[0].news);
        Assert.IsFalse(lines.Parted("Raft", 0));
    }

    [Test]
    public void KnottedItSetsAgainAndRenewedAtTheVillageItIsWhole()
    {
        var lines = new ChafedLines();
        var book = new ChanceBook(Seed);
        float strength = ChafedLines.StrengthOf(BoatDesign.Raft, 1);
        double now = 0.0;
        Assert.IsFalse(lines.Knot("Raft", 0), "no line yet, nothing to knot");
        HoldUntil(lines, book, Hauled("Raft", 0, strength, 0.75f), ref now, () => lines.Parted("Raft", 0));
        Assert.IsTrue(lines.Knot("Raft", 0));
        Assert.IsFalse(lines.Parted("Raft", 0));
        Assert.AreEqual(1, lines.Find("Raft", 0).Knots);
        Assert.IsTrue(lines.Worn("Raft"));
        Assert.IsFalse(lines.Knot("Raft", 0), "a knotted line needs no second knot");
        HoldUntil(lines, book, Hauled("Raft", 0, strength, 0.75f), ref now, () => lines.Straining(book, "Raft", 0));
        Assert.IsTrue(lines.Straining(book, "Raft", 0), "worn through again it strains");
        Assert.AreEqual(1, lines.Renew(book, "Raft", now));
        Assert.IsFalse(book.IsWaiting, "renewed while it strained, its moment passes");
        Assert.IsFalse(lines.Worn("Raft"));
        Assert.AreEqual(0, lines.Find("Raft", 0).Knots);
        for (int i = 0; i < 400; i++)
        {
            now += 1.0;
            lines.Step(book, Hauled("Raft", 0, strength, 0.75f), now, 1f);
            Assert.IsFalse(lines.Parted("Raft", 0) || lines.Frayed("Raft", 0), "a new line holds for its fraying time");
        }
    }

    [Test]
    public void ItIsRenewedTiedUpAtTheVillageOnly()
    {
        var hearth = new Vector3(100f, 2f, 50f);
        Assert.IsTrue(ChafedLines.RenewsAt(new Vector3(140f, 0f, 60f), hearth, true));
        Assert.IsFalse(ChafedLines.RenewsAt(new Vector3(140f, 0f, 60f), hearth, false), "not tied: under way past the village");
        Assert.IsFalse(ChafedLines.RenewsAt(new Vector3(100f + ChafedLines.RenewWithin + 1f, 0f, 50f), hearth, true), "tied elsewhere");
    }

    static ChafeSaved Parted(string boat) => new() { boat = boat, mast = 0, chafe = 1f, parted = true };

    [Test]
    public void ALoadTellsTheSheetsItMadeWholeSoAFollowersAreWholeToo()
    {
        var keeper = new ChafedLines();
        var follower = new ChafedLines();
        foreach (var s in keeper.Load(new List<ChafeSaved> { Parted("Raft"), Parted("Ship") })) follower.Shown(s);
        Assert.IsTrue(follower.Parted("Raft", 0) && follower.Parted("Ship", 0));
        var told = keeper.Load(new List<ChafeSaved> { Parted("Ship") });
        foreach (var s in told) follower.Shown(s);
        Assert.IsFalse(keeper.Parted("Raft", 0));
        Assert.IsFalse(follower.Parted("Raft", 0), "the load made the raft's sheet whole: whole on the friend's screen too (#1576)");
        Assert.IsTrue(follower.Parted("Ship", 0), "the ship's is parted in the save");
        Assert.AreEqual(2, told.Count, "each sheet told once");
        Assert.AreEqual(1, keeper.Saved().Count, "the whole one is not saved as worn");
        foreach (var s in keeper.Load(null)) follower.Shown(s);
        Assert.IsFalse(follower.Parted("Ship", 0), "an older save has every sheet whole");
    }

    [Test]
    public void AFriendWhoJoinsLeavesTheSheetsWornPlayingAloneBehind()
    {
        var friend = new ChafedLines();
        friend.Keeps(true);
        friend.Load(new List<ChafeSaved> { Parted("Raft") });
        friend.Keeps(true);
        Assert.IsTrue(friend.Parted("Raft", 0), "alone, its own");
        friend.Keeps(false);
        Assert.IsFalse(friend.Parted("Raft", 0), "joined, the host's game's: whole there");
        friend.Shown(Parted("Ship"));
        friend.Keeps(false);
        Assert.IsTrue(friend.Parted("Ship", 0), "what the host tells is kept");
        friend.Keeps(true);
        Assert.IsTrue(friend.Parted("Ship", 0), "and kept when the friend plays on alone");
    }

    [Test]
    public void AFollowersLinesAreTheKeepersFromItsRecords()
    {
        var keeper = new ChafedLines();
        var book = new ChanceBook(Seed);
        float strength = ChafedLines.StrengthOf(BoatDesign.Ship, 3);
        double now = 0.0;
        var hauled = new List<ChafedLines.Hauled>
        {
            new() { boat = "Ship", mast = 0, strength = strength, pull = 0.75f * strength },
            new() { boat = "Ship", mast = 1, strength = strength, pull = 0.4f * strength },
            new() { boat = "Ship", mast = 2, strength = strength, pull = 0.1f * strength },
        };
        HoldUntil(keeper, book, hauled, ref now, () => keeper.Parted("Ship", 0));
        Assert.IsTrue(keeper.Parted("Ship", 0));
        var follower = new ChafedLines();
        for (int m = 0; m < 3; m++) follower.Shown(keeper.SavedOf("Ship", m));
        for (int m = 0; m < 3; m++)
        {
            Assert.AreEqual(keeper.Parted("Ship", m), follower.Parted("Ship", m), $"mast {m}");
            Assert.AreEqual(keeper.Frayed("Ship", m), follower.Frayed("Ship", m), $"mast {m}");
            Assert.AreEqual(keeper.Find("Ship", m).Chafe, follower.Find("Ship", m).Chafe, $"mast {m}");
        }
        Assert.AreEqual(0f, keeper.Find("Ship", 2).Chafe, "eased under ChafesFrom it never wears");
        var saved = keeper.Saved();
        Assert.AreEqual(2, saved.Count, "only the worn are kept");
        var loaded = new ChafedLines();
        loaded.Load(saved);
        Assert.AreEqual(saved, loaded.Saved());
        loaded.Load(null);
        Assert.AreEqual(0, loaded.Count);
    }

    static (double frayed, double parted) Chafe(bool runByAFriend, double minutes)
    {
        var lines = new ChafedLines();
        var book = new ChanceBook(Seed);
        var sail = new Sail(BoatDesign.Raft);
        var told = new HaulsTold();
        float strength = ChafedLines.StrengthOf(BoatDesign.Raft, 1), sent = 0f;
        double frayed = double.NaN, parted = double.NaN;
        const float dt = 1f / 60f;
        for (int i = 0; i < minutes * 3600.0; i++)
        {
            float t = i * dt, pull = strength * (0.72f + 0.12f * Mathf.Sin(t * 0.8f));
            if (told.Due(new Vector3(sent, 0f, 0f), new Vector3(pull, 0f, 0f), t)) sent = pull;
            sail.HeardHaul = sent;
            var hauled = new List<ChafedLines.Hauled> { new() { boat = "Raft", mast = 0, strength = strength, pull = runByAFriend ? sail.Haul(true) : pull } };
            foreach (var news in lines.Step(book, hauled, t, dt))
            {
                if (news.news == ChafedLines.News.Frayed && double.IsNaN(frayed)) frayed = t / 60.0;
                if (news.news == ChafedLines.News.Parted && double.IsNaN(parted)) parted = t / 60.0;
            }
        }
        return (frayed, parted);
    }

    [Test]
    public void AFriendsSheetFarFromTheHostFraysAsSoonAsTheHostsOwn()
    {
        var (host, _) = Chafe(false, 30.0);
        var (friend, _) = Chafe(true, 30.0);
        TestContext.Out?.WriteLine($"hauled hard in a fresh breeze: frayed after {host:0.00} minutes on the host's boat, {friend:0.00} on a friend's");
        Assert.IsFalse(double.IsNaN(host));
        Assert.AreEqual(host, friend, 0.1);
    }

    [Test]
    public void AHaulIsToldAtMostTwiceASecondAndNotWhenItHasHardlyMoved()
    {
        var told = new HaulsTold();
        Assert.IsTrue(told.Due(Vector3.zero, new Vector3(0f, 200f, 0f), 0f), "any mast's");
        Assert.IsFalse(told.Due(Vector3.zero, new Vector3(0f, 900f, 0f), 0.3f));
        Assert.IsTrue(told.Due(Vector3.zero, new Vector3(0f, 900f, 0f), 0.5f));
        Assert.IsFalse(told.Due(new Vector3(0f, 900f, 0f), new Vector3(0f, 903f, 0f), 5f));
    }
}

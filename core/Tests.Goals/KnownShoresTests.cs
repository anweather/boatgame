// What the crew has been told and what it has met (KnownShores), as text: a friend who takes it has the same book to the letter, a thing laid for a shore never sailed to is free again when another shore is told in its place, a met one stays, and a broken or newer text leaves an empty book.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KnownShoresTests
{
    static ShoreTold Of(long from, long to, string sign = "a still cloud") => new() { from = from, to = to, at = new Vector2(10.5f, -3f), toward = new Vector2(-4000.25f, 9000f), biome = "palms", sign = sign, lived = true };

    static KnownShores Book()
    {
        var b = new KnownShores();
        b.Lays(b.Hears(Of(-77, 5)), 4, new Vector2(-1500f, 2500.5f), 211.3f);
        b.Hears(Of(8, 9, "the land"));
        b.Comes(b.Thing(4), ThingMet.Used);
        b.Thing(4).boat = "Raft (own) 2";
        b.Overheard = 12;
        return b;
    }

    [Test]
    public void AFriendHasTheSameToTheLetter()
    {
        var friends = new KnownShores();
        Assert.AreEqual(KnownShores.ReadAs.Read, friends.Take(Book().Text()));
        Assert.AreEqual(Book().Text(), friends.Text());
        var t = friends.From(-77);
        Assert.AreEqual((5L, 4, true, "a still cloud", "palms"), (t.to, t.thing, t.lived, t.sign, t.biome));
        Assert.AreEqual((ThingMet.Used, "Raft (own) 2"), (friends.Thing(4).stage, friends.Thing(4).boat));
        Assert.AreEqual("the land", friends.Numbered(2).sign);
        Assert.AreEqual(12, friends.Overheard);
    }

    [Test]
    public void ANewShoreFromTheSamePlaceTakesTheOldOnesAndFreesWhatWasNeverMet()
    {
        var b = new KnownShores();
        b.Lays(b.Hears(Of(1, 2)), 3, Vector2.zero, 0f);
        Assert.IsTrue(b.Given().Contains(HalfWay.Things[3]));
        b.Hears(Of(1, 6));
        Assert.IsEmpty(b.Given());
        Assert.AreEqual(1, b.Told.Count());
        b.Lays(b.From(1), 3, Vector2.zero, 0f);
        b.Comes(b.Thing(3), ThingMet.Met);
        b.Hears(Of(1, 7));
        Assert.IsTrue(b.Given().Contains(HalfWay.Things[3]), "met, so it is not met again");
    }

    [Test]
    public void ACanoeAFriendTowsComesAlongThoughTheHostSeesNothingOfIt()
    {
        var m = new ThingMet { thing = 3, stage = ThingMet.Used, at = new Vector2(100f, 200f), boat = "Raft" };
        Assert.IsFalse(KnownShores.TowedOutOfSight(m, new Vector2(110f, 210f)), "on its line, where who sees it lays it");
        Assert.IsTrue(KnownShores.TowedOutOfSight(m, new Vector2(3000f, 200f)), "left at the place where the host last saw it");
        m.boat = "";
        Assert.IsFalse(KnownShores.TowedOutOfSight(m, new Vector2(3000f, 200f)), "let go it lies where it was let go");
        (m.boat, m.stage) = ("Raft", ThingMet.Done);
        Assert.IsFalse(KnownShores.TowedOutOfSight(m, new Vector2(3000f, 200f)), "brought home it stays there");
    }

    [Test]
    public void AQuestionToAShoreIsOpenUntilSomebodyHasStoodThereAndIsAnsweredOnce()
    {
        var b = Book();
        StringAssert.StartsWith("shores 1", b.Text(), "without a question the text is what it was");
        b.Asks(b.Numbered(2), "downs 1");
        b.Asks(b.Numbered(2), "downs 2");
        Assert.AreEqual("downs 1", b.AskedOf(2).wonder);
        b.Been(new long[] { 5 });
        Assert.IsNull(b.ToAnswer(), "nobody has been there");
        b.Been(new long[] { 5, 9 });
        var friends = new KnownShores();
        Assert.AreEqual(KnownShores.ReadAs.Read, friends.Take(b.Text()));
        Assert.AreEqual(b.Text(), friends.Text());
        Assert.AreEqual((2, 9L, "downs 1"), (friends.ToAnswer().number, friends.ToAnswer().to, friends.ToAnswer().wonder));
        friends.Answers(2);
        friends.Been(new long[] { 9 });
        Assert.IsNull(friends.ToAnswer());
    }

    [Test]
    public void ASecondShoreFromTheSamePlaceIsKeptBesideTheFirst()
    {
        var b = new KnownShores();
        b.Hears(Of(1, 2));
        b.Hears(Of(KnownShores.OtherOf(1), 3));
        Assert.AreEqual((2L, 3L), (b.From(1).to, b.Other(1).to));
        var friends = new KnownShores();
        friends.Take(b.Text());
        Assert.AreEqual(3L, friends.Other(1).to);
    }

    [Test]
    public void AThingOnlyComesOn()
    {
        var b = Book();
        Assert.IsFalse(b.Comes(b.Thing(4), ThingMet.Met));
        Assert.IsTrue(b.Comes(b.Thing(4), ThingMet.Done));
    }

    [Test]
    public void ABrokenOrANewerTextLeavesAnEmptyBook()
    {
        var b = Book();
        Assert.AreEqual(KnownShores.ReadAs.Newer, b.Take("shores 99\n"));
        Assert.AreEqual(KnownShores.ReadAs.WillNotRead, b.Take("shores 1\ntold 1 2\n"));
        Assert.AreEqual(KnownShores.ReadAs.WillNotRead, b.Take("shores 1\nthing 19 0 1 2 3 4 5 \n"));
        Assert.IsEmpty(b.Told);
        Assert.AreEqual(KnownShores.ReadAs.Empty, b.Take(""));
    }
}

using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// The old song kept in pieces (docs/design/studies/ship-to-the-door.md): off unless its switch is given; whichever way round a crew sails, four cities of the five give the whole song and three never do; the way east is in no line had near home; a singer's line is learned at the village's fire and not before; the fire is silent for exactly the lines that are lacking; each city names the nearest that still has a wanted line, and following the names ends with the whole song; what a crew knows is read back from its text.
public class SongPiecesTests
{
    const int Yard = 11, Second = 12, Third = 13, Fourth = 14, Fifth = 15;
    static readonly (int place, float metresFromHome)[] Five = { (Third, 80000f), (Yard, 21000f), (Fifth, 111000f), (Second, 52000f), (Fourth, 95000f) };
    static readonly Dictionary<int, float> East = new() { { Yard, 21f }, { Second, -52f }, { Third, 80f }, { Fourth, -95f }, { Fifth, 111f } };

    static SongHeard Crew() => new(SongPieces.Of(Five));

    static float Between(int a, int b) => System.Math.Abs(East[a] - East[b]);

    static IEnumerable<int[]> Orders(int[] places) => places.Length == 0 ? new[] { new int[0] } : places.SelectMany(p => Orders(places.Where(x => x != p).ToArray()).Select(rest => new[] { p }.Concat(rest).ToArray()));

    [Test]
    public void OffUnlessTheSwitchIsGiven()
    {
        Assert.IsFalse(SongPieces.InPlay);
        Assert.IsTrue(CommandLine.Switches.Any(s => s.name == SongPieces.Flag));
    }

    [Test]
    public void InEveryOrderFourCitiesGiveItAllAndThreeNever()
    {
        foreach (var order in Orders(Five.Select(c => c.place).ToArray()))
        {
            var crew = Crew();
            for (int k = 0; k < order.Length; k++)
            {
                crew.Heard(order[k]);
                crew.CameHome();
                if (k < 3) Assert.IsFalse(crew.Whole, $"{k + 1} cities of {string.Join(" ", order)}");
            }
            Assert.IsTrue(crew.Whole);
        }
        foreach (int left in new[] { Fourth, Fifth })
        {
            var crew = Crew();
            foreach (var c in Five.Where(c => c.place != left)) crew.Heard(c.place);
            crew.CameHome();
            Assert.IsTrue(crew.Whole, "one of the two farthest may be left out");
        }
    }

    [Test]
    public void TheYardsCityHasTheSailsLineAndOnlyTheTwoFarthestTheWay()
    {
        var keepers = SongPieces.Of(Five);
        Assert.AreEqual(new[] { Yard, Second, Third, Fourth, Fifth }, keepers.Select(k => k.place).ToArray());
        Assert.AreEqual(SongPieces.SailLine, keepers[0].line);
        Assert.IsFalse(keepers[0].comesHome);
        Assert.IsTrue(keepers.Skip(1).All(k => k.comesHome));
        Assert.AreEqual(new[] { Fourth, Fifth }, keepers.Where(k => k.line == SongPieces.MorningLine).Select(k => k.place).ToArray());
        var crew = Crew();
        foreach (int place in new[] { Yard, Second, Third }) crew.Heard(place);
        crew.CameHome();
        Assert.IsFalse(crew.SaysWhereToSail);
        crew.Heard(Fourth);
        crew.CameHome();
        Assert.IsTrue(crew.SaysWhereToSail);
    }

    [Test]
    public void ASingersLineIsLearnedAtTheFireAndNotBefore()
    {
        var crew = Crew();
        Assert.AreEqual(SongPieces.SailLine, crew.Heard(Yard).Value.line);
        Assert.IsTrue(crew.Knows(SongPieces.SailLine), "the yard's own line is sung there and then");
        Assert.AreEqual(SongPieces.EveningLine, crew.Heard(Second).Value.line);
        Assert.IsNull(crew.Heard(Second), "one singer comes, once");
        Assert.IsFalse(crew.Knows(SongPieces.EveningLine));
        Assert.AreEqual(Second, crew.Aboard[SongPieces.EveningLine]);
        Assert.AreEqual(new[] { SongPieces.EveningLine }, crew.CameHome().ToArray());
        Assert.IsTrue(crew.Knows(SongPieces.EveningLine));
        Assert.AreEqual(0, crew.CameHome().Count);
        crew.Heard(Fourth);
        Assert.IsNull(crew.Heard(Fifth), "whoever has the first line aboard needs no second singer of it");
    }

    [Test]
    public void TheFireIsSilentForTheLinesThatAreLacking()
    {
        var crew = Crew();
        Assert.IsTrue(crew.Sung().All(l => l == null));
        crew.Heard(Yard);
        crew.Heard(Third);
        crew.CameHome();
        Assert.AreEqual(new[] { null, SongPieces.Words[1], SongPieces.Words[2], null }, crew.Sung());
    }

    [Test]
    public void FollowingTheNamesEndsWithTheWholeSongInFourCities()
    {
        var crew = Crew();
        crew.Heard(Yard);
        int at = Yard, called = 1;
        for (int next = crew.Next(at, Between); next >= 0; next = crew.Next(at, Between))
        {
            crew.Heard(next);
            at = next;
            called++;
        }
        crew.CameHome();
        Assert.IsTrue(crew.Whole);
        Assert.AreEqual(4, called);
    }

    [Test]
    public void WhatACrewKnowsIsReadBack()
    {
        var crew = Crew();
        Assert.AreEqual("", crew.Text());
        crew.Heard(Yard);
        crew.Heard(Second);
        var read = SongHeard.Read(crew.Text(), SongPieces.Of(Five));
        Assert.AreEqual(crew.Text(), read.Text());
        Assert.IsTrue(read.Knows(SongPieces.SailLine));
        Assert.AreEqual(Second, read.Aboard[SongPieces.EveningLine]);
        Assert.AreEqual(0, SongHeard.Read(null, SongPieces.Of(Five)).Known);
        Assert.AreEqual(0, SongHeard.Read("9 x 7@2", SongPieces.Of(Five)).Known);
    }

    [Test]
    public void AWorldWithFewerCitiesStillGivesEachItsOwnLine()
    {
        var keepers = SongPieces.Of(Five.Take(3));
        Assert.AreEqual(3, keepers.Select(k => k.line).Distinct().Count());
        Assert.AreEqual(-1, new SongHeard(new List<SongKeeper>()).Next(Yard, Between));
    }
}

using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// Lightning on the mast in play (B511): the keeper steps every crewed boat's mast on the one book once a second; a strike splits that boat's tallest whole mast, never without her glow first, and a joiner following the keeper's book finds the same boat glowing by her name; none away from a storm with lightning; a moment waiting for a boat no longer crewed passes; a following book begins none.
public class MastLightningsTests
{
    const int Seed = 1;

    static Sail[] SailsOf(BoatDesign d)
    {
        var sails = new Sail[Mathf.Max(1, d.masts)];
        for (int m = 0; m < sails.Length; m++) sails[m] = new Sail(d);
        return sails;
    }

    static readonly string[] Names = { "Raft", "Ship" };

    static List<MastLightnings.Rigged> Crewed(float flash, Sail[] raft, Sail[] ship) => new()
    {
        new MastLightnings.Rigged(Names[0], BoatDesign.Raft, raft, flash),
        new MastLightnings.Rigged(Names[1], BoatDesign.Ship, ship, flash),
    };

    [Test]
    public void AStrikeSplitsTheGlowingBoatsTallestMastAndAJoinerSawTheSameBoatGlow()
    {
        var keeper = new ChanceBook(Seed);
        var joiner = new ChanceBook(Seed);
        var masts = new MastLightnings();
        var seen = new MastLightnings();
        var raft = SailsOf(BoatDesign.Raft);
        var ship = SailsOf(BoatDesign.Ship);
        var boats = Crewed(1f, raft, ship);
        int strikes = 0, glowSeconds = 0, joinerAgreed = 0;
        int lastGlowing = -1;
        bool joined = false;
        for (double now = 1000.0; now < 1000.0 + 6 * 3600.0 && strikes < 3; now += 1.0)
        {
            var hit = masts.Step(keeper, now, boats);
            if (!joined)
            {
                joiner.Join(keeper.Shared, now);
                joined = true;
            }
            else if (!keeper.IsWaiting && joiner.IsWaiting) joiner.Load(keeper.Shared, now);
            else joiner.Heard(keeper.Shared, now);
            int glowing = MastLightnings.Glowing(keeper, Names);
            if (glowing >= 0)
            {
                glowSeconds++;
                Assert.Greater(masts.Bright(keeper, now, boats[glowing]), 0f, "a waiting moment glows");
                if (MastLightnings.Glowing(joiner, Names) == glowing) joinerAgreed++;
                Assert.AreEqual(0f, seen.Bright(joiner, now, boats[1 - glowing]), "the other boat does not glow");
            }
            if (hit.Struck)
            {
                strikes++;
                Assert.AreEqual(lastGlowing, hit.boat, "struck only the boat that glowed the second before");
                var sails = hit.boat == 0 ? raft : ship;
                Assert.IsTrue(sails[hit.mast].Split, "her struck mast is split");
                for (int m = 0; m < sails.Length; m++)
                    if (m != hit.mast && !sails[m].Split) Assert.LessOrEqual(MastLightning.Top(boats[hit.boat].design, m), MastLightning.Top(boats[hit.boat].design, hit.mast) + 1e-4f, "the tallest whole one");
            }
            lastGlowing = glowing;
        }
        TestContext.Out?.WriteLine($"two boats at a charge's flash of 1: {strikes} strikes, {glowSeconds} s of glow, the joiner's book naming the same boat {joinerAgreed} s of them");
        Assert.Greater(strikes, 0);
        Assert.Greater(glowSeconds, 0);
        Assert.AreEqual(glowSeconds, joinerAgreed, "every second of glow the joiner finds the same boat by her name");
    }

    [Test]
    public void NoneAwayFromAStormWithLightning()
    {
        var book = new ChanceBook(Seed);
        var masts = new MastLightnings();
        var boats = Crewed(0f, SailsOf(BoatDesign.Raft), SailsOf(BoatDesign.Ship));
        for (double now = 1000.0; now < 1000.0 + 3600.0; now += 1.0)
        {
            Assert.IsFalse(masts.Step(book, now, boats).Struck);
            Assert.AreEqual(-1, MastLightnings.Glowing(book, Names));
        }
        Assert.AreEqual(0, book.Begun);
    }

    [Test]
    public void AMomentForABoatNoLongerCrewedPasses()
    {
        var book = new ChanceBook(Seed);
        var masts = new MastLightnings();
        var ship = SailsOf(BoatDesign.Ship);
        var boats = new List<MastLightnings.Rigged> { new("Ship", BoatDesign.Ship, ship, 1f) };
        double now = 1000.0;
        while (!book.IsWaiting && now < 1000.0 + 3600.0)
        {
            now += 1.0;
            masts.Step(book, now, boats);
        }
        Assert.IsTrue(book.IsWaiting, "the ship's mast began to glow");
        Assert.AreEqual(MastLightnings.PlaceOf("Ship"), book.Waiting.place, "placed by her name");
        masts.Step(book, now + 1.0, new List<MastLightnings.Rigged>());
        Assert.IsFalse(book.IsWaiting, "she is no longer crewed: it passes");
        Assert.AreEqual(ChanceEnd.Passed, book.Last.end);
        Assert.IsFalse(ship[0].Split);
    }

    [Test]
    public void AFollowingBookBeginsNone()
    {
        var host = new ChanceBook(Seed);
        var book = new ChanceBook(Seed);
        book.Join(host.Shared, 0.0);
        var masts = new MastLightnings();
        var boats = Crewed(1f, SailsOf(BoatDesign.Raft), SailsOf(BoatDesign.Ship));
        for (double now = 1000.0; now < 1000.0 + 3600.0; now += 1.0) Assert.IsFalse(masts.Step(book, now, boats).Struck);
        Assert.IsFalse(book.IsWaiting);
    }

    [Test]
    public void TheTallestWholeMastIsTheOneThatGlows()
    {
        var ship = SailsOf(BoatDesign.Ship);
        Assert.AreEqual(0, MastLightnings.TallestWhole(BoatDesign.Ship, ship), "the main mast");
        ship[0].SplitMast();
        int next = MastLightnings.TallestWhole(BoatDesign.Ship, ship);
        Assert.AreNotEqual(0, next);
        foreach (var s in ship) s.SplitMast();
        Assert.AreEqual(-1, MastLightnings.TallestWhole(BoatDesign.Ship, ship), "no whole mast, none glows");
    }
}

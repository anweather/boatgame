// What home tells of with -three-hours (ShoresHeard), on worlds 1 to 5: the village over the water alone at first, then two shores at a time, each another way over the sea, with a question to each; a shore told of stays told until it has been walked, and without the switch home knows one shore as it always did.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ShoresHeardTests
{
    static ShoresHeard Asked(KnownIsles isles, KnownShores book, HashSet<long> walked, bool two)
    {
        var home = isles.isles[0];
        return new ShoresHeard { isles = isles, isle = home.key, seed = isles.seed, walked = walked, known = book.From(home.key), second = two ? book.Other(home.key) : null, given = book.Given(), asked = book.Asked.ToList(), boat = AskBoat.Raft, reachKm = 25f, hour = 10f, whales = false, anotherLand = two, two = two };
    }

    [Test]
    public void AfterTheVillageHomeTellsOfTwoShoresTwoWaysEachWithAQuestion([NUnit.Framework.Range(1, 5)] int seed)
    {
        var isles = new KnownIsles(seed, PaceSettings.Default) { villageFirst = true };
        var home = isles.isles[0];
        var walked = new HashSet<long> { home.key, isles.isles[1].key };
        var book = new KnownShores();
        ShoresHeard.Into(book, Asked(isles, book, walked, true).Next());
        if (IslandPlan.NearIsle(seed) is { } near)
        {
            Assert.AreEqual(Chart.KeyOf(near.centre), book.From(home.key).to);
            Assert.IsNull(book.Other(home.key), "one way first");
            Assert.IsEmpty(book.Asked, "nobody wonders about the village their own kin live in");
            walked.Add(book.From(home.key).to);
        }
        var lands = new List<string>();
        int otherLand = 0, rounds = 0, questions = 0;
        for (int k = 0; k < 5; k++)
        {
            var before = book.From(home.key);
            book.NoLongerTellsOf(home.key, walked);
            var stays = book.Other(home.key);
            ShoresHeard.Into(book, Asked(isles, book, walked, true).Next());
            ShoreTold one = book.From(home.key), other = book.Other(home.key);
            if (!walked.Contains(before.to)) Assert.AreSame(before, one);
            if (stays != null && !walked.Contains(stays.to) && stays.to != one.to && stays != other) Assert.IsTrue(isles.LandsOf(walked).Contains(stays.biome) && !isles.LandsOf(walked).Contains(other.biome), "only for a land nobody has seen");
            Assert.IsFalse(walked.Contains(one.to) || other != null && walked.Contains(other.to), "never of a shore they know");
            if (other != null)
            {
                rounds++;
                Assert.AreNotEqual(one.to, other.to);
                if (one.biome != other.biome) otherLand++;
                TestContext.Out?.WriteLine($"{KnownHere.Words("home", one)} | {KnownHere.Words("home", other)} | {WhyThere.Of(book.AskedOf(other.number)?.wonder)?.question}");
            }
            var goes = k % 2 == 0 && other != null ? other : one;
            lands.Add(goes.biome);
            walked.Add(goes.to);
            book.Been(walked);
            if (book.AskedOf(goes.number) != null) questions++;
            Assert.AreEqual(book.AskedOf(goes.number)?.number, book.ToAnswer()?.number);
            book.Answers(goes.number);
        }
        Assert.GreaterOrEqual(questions, 3, "a question to most of them");
        Assert.GreaterOrEqual(rounds, 3);
        Assert.GreaterOrEqual(otherLand, 1);
        TestContext.Out?.WriteLine($"world {seed}: {string.Join(", ", lands)}");
    }

    [Test]
    public void WithoutTheSwitchItIsTheOneShoreItAlwaysWas([NUnit.Framework.Range(1, 3)] int seed)
    {
        var isles = new KnownIsles(seed, PaceSettings.Default) { villageFirst = false };
        var home = isles.isles[0];
        var walked = new HashSet<long> { home.key, isles.isles[1].key };
        var book = new KnownShores();
        for (int k = 0; k < 4; k++)
        {
            var asWas = isles.Next(home, walked, AskBoat.Raft, 25f, 10f, TalkSettings.Default);
            var heard = Asked(isles, book, walked, false).Next();
            Assert.AreEqual(1, heard.Count);
            ShoresHeard.Into(book, heard);
            Assert.AreEqual(asWas.to, book.From(home.key).to);
            walked.Add(asWas.to);
        }
        Assert.IsEmpty(book.Asked);
        Assert.AreEqual(1, book.Told.Count());
        StringAssert.StartsWith("shores 1", book.Text());
    }
}

// The shores of a world as the game tells of them (KnownIsles, KnownShores) on worlds 1 to 6: from home round and on, each told, walked and the next told, no shore is told twice nor the wreck's cay ever; each thing half way lies in open water by the straight way, none twice; two machines that work it out apart have the same words and the same thing in the same place; and one who is only sent the text has them too.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KnownIslesTests
{
    static readonly TalkSettings S = TalkSettings.Default;

    static List<(string words, string thing, Vector2 at, ShoreTold told)> Round(int seed, KnownShores book, int shores)
    {
        var isles = new KnownIsles(seed, PaceSettings.Default);
        var walked = new HashSet<long> { isles.isles[0].key, isles.isles[1].key };
        var from = isles.isles[0];
        var all = new List<(string, string, Vector2, ShoreTold)>();
        for (int k = 0; k < shores; k++)
        {
            var told = isles.Next(from, walked, AskBoat.Raft, SomebodyReaches, 9f + k * 1.7f, S);
            if (told == null) break;
            var (thing, at, turn) = isles.Way(told, book.Given(), true);
            book.Hears(told);
            if (thing != null) book.Comes(book.Lays(told, System.Array.IndexOf(HalfWay.Things, thing), at, turn), ThingMet.Met);
            all.Add((KnownHere.Words("home", told), thing, at, told));
            walked.Add(told.to);
            from = isles.Of(told.to);
        }
        return all;
    }

    const float SomebodyReaches = 25f;

    [Test]
    public void AShoreIsToldFromEachAndSomethingLiesHalfWay([NUnit.Framework.Range(1, 6)] int seed)
    {
        var book = new KnownShores();
        var isles = new KnownIsles(seed, PaceSettings.Default);
        var round = Round(seed, book, 9);
        foreach (var (words, thing, at, told) in round)
        {
            TestContext.Out?.WriteLine($"{words} Half way: {thing ?? "the sea"}, {World.Distance(told.at, told.toward) / 1000f:0.0} km");
            Assert.IsFalse(isles.Of(told.to).stormy);
            if (thing == null || thing == HalfWay.Whale) continue;
            Assert.IsTrue(isles.isles.All(i => KnownIsles.FromShore(i, at) >= HalfWay.Clear), "in an island's waters");
            float whole = World.Distance(told.at, told.toward), way = World.Distance(told.at, at) + World.Distance(at, told.toward);
            Assert.Less(way - whole, 30f, "off the straight way");
        }
        Assert.GreaterOrEqual(round.Count, 5);
        CollectionAssert.AllItemsAreUnique(round.Select(r => r.told.to));
        CollectionAssert.AllItemsAreUnique(round.Where(r => r.thing != null).Select(r => r.thing));
        Assert.GreaterOrEqual(round.Count(r => r.thing != null), 3);
        CollectionAssert.DoesNotContain(round.Select(r => r.told.to), isles.isles[1].key);
    }

    [Test]
    public void AKindOfLandNotWalkedOnIsToldOfFirstWhileItLiesLittleFarther([NUnit.Framework.Range(1, 6)] int seed)
    {
        var isles = new KnownIsles(seed, PaceSettings.Default);
        var home = isles.isles[0];
        var walked = new HashSet<long> { home.key, isles.isles[1].key };
        int turned = 0;
        for (int k = 0; k < 8; k++)
        {
            float Km(ShoreTold t) => Mathf.Max(0f, World.Distance(home.centre, isles.Of(t.to).centre) - isles.Of(t.to).half) / 1000f;
            var stoodOn = walked.Select(key => isles.Of(key).biome).ToHashSet();
            var nearest = isles.Next(home, walked, AskBoat.Raft, SomebodyReaches, 10f, S);
            var told = isles.Next(home, walked, AskBoat.Raft, SomebodyReaches, 10f, S, true);
            if (nearest == null) break;
            Assert.LessOrEqual(Km(told), Km(nearest) + ShoreSigns.AnotherLandWithin + 0.001f);
            if (told.to != nearest.to)
            {
                turned++;
                Assert.IsTrue(stoodOn.Contains(nearest.biome) && !stoodOn.Contains(told.biome));
            }
            walked.Add(told.to);
        }
        TestContext.Out?.WriteLine($"world {seed}: another land {turned} times");
    }

    [Test]
    public void TwoMachinesHaveTheSameWordsAndTheSameThingInTheSamePlace()
    {
        KnownShores a = new(), b = new(), later = new();
        var one = Round(3, a, 6);
        var two = Round(3, b, 6);
        CollectionAssert.AreEqual(one.Select(r => (r.words, r.thing, r.at)), two.Select(r => (r.words, r.thing, r.at)));
        Assert.AreEqual(a.Text(), b.Text());
        Assert.AreEqual(KnownShores.ReadAs.Read, later.Take(a.Text()));
        foreach (var (words, thing, at, told) in one)
        {
            Assert.AreEqual(words, KnownHere.Words("home", later.From(told.from)));
            if (thing != null) Assert.Less((later.Thing(System.Array.IndexOf(HalfWay.Things, thing)).at - at).magnitude, 0.02f);
        }
    }

    [Test]
    public void ACloudIsPromisedOnlyOverALandThatHasOne([NUnit.Framework.Range(1, 5)] int seed)
    {
        int promised = 0;
        foreach (var i in new KnownIsles(seed, PaceSettings.Default).isles)
        {
            if (i.placed == null || !i.signs.Any(s => ShoreSigns.Of(s)?.look == ShoreLook.Cloud)) continue;
            promised++;
            Assert.IsTrue(LandCloud.Of(new IslandSeen(MadeIslands.Outline(i.placed)), 0.75f, 1400f).Any, $"{i.biome} at {i.centre}");
        }
        Assert.Greater(promised, 0);
    }
}

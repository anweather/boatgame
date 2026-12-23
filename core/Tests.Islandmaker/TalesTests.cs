// What somebody always knows (Tales): the nearest shore not walked within the boat's reach, never one in the stormy seas, told in two short sentences by the sun and the shore's own sign, with no name, number of kilometres or mark; the same whatever order the shores come in; and the next one when that is walked.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TalesTests
{
    static readonly TalkSettings S = TalkSettings.Default;

    static TalePlace At(int place, float eastKm, float northKm) => new() { place = place, sign = "a roar of birds", metresAway = new Vector2(eastKm, northKm) * 1000f, kmByBoat = new Vector2(eastKm, northKm).magnitude };

    static Tale Next(params TalePlace[] places) => Tales.Next(places, AskBoat.Raft, 25f, S);

    [Test]
    public void TheNearestNotWalkedIsTold() => Assert.AreEqual(2, Next(At(1, 9f, 0f), At(2, -4f, 0f), At(3, 0f, 6f)).of.place);

    [Test]
    public void WhenItIsWalkedTheNextIsKnown()
    {
        var places = new[] { At(1, 9f, 0f), At(2, -4f, 0f), At(3, 0f, 6f) };
        var told = new List<int>();
        for (var tale = Next(places); tale != null; tale = Next(places))
        {
            told.Add(tale.of.place);
            tale.of.walked = true;
        }
        CollectionAssert.AreEqual(new[] { 2, 3, 1 }, told);
    }

    [Test]
    public void NobodySendsACrewIntoTheStormySeasOrPastItsReach()
    {
        var stormy = At(1, 3f, 0f);
        stormy.stormy = true;
        Assert.IsNull(Next(stormy, At(2, 26f, 0f)));
    }

    [Test]
    public void TheWayRoundCountsNotTheWayTheBirdsFly()
    {
        var round = At(1, 3f, 0f);
        round.kmByBoat = 12f;
        Assert.AreEqual(2, Next(round, At(2, 0f, 5f)).of.place);
    }

    [Test]
    public void ItIsTheSameInAnyOrder()
    {
        var places = new[] { At(5, 4f, 0f), At(2, -4f, 0f), At(3, 0f, 4f) };
        Assert.AreEqual(2, Next(places).of.place);
        Assert.AreEqual(2, Next(places.Reverse().ToArray()).of.place);
    }

    [Test]
    public void TheWordsGiveTheSunTheDaysInTheirOwnBoatAndTheSign()
    {
        Assert.AreEqual("Into the sunset, a day's sail. You know it by a roar of birds.", Tales.Words(At(1, -2f, 0f), AskBoat.Raft, S));
        Assert.AreEqual("Away from the noon sun, four days' sail. You know it by a roar of birds.", Tales.Words(At(1, 0f, 25f), AskBoat.Ship, S));
    }

    [Test]
    public void EveryIslandsSignMakesTwoShortSentencesWithoutADigit()
    {
        foreach (var biome in Biomes.All)
            foreach (var sign in biome.signs)
            {
                var at = At(1, 20f, 14f);
                at.sign = sign;
                var words = Tales.Words(at, AskBoat.Raft, S);
                Assert.AreEqual(2, words.Count(c => c == '.'), words);
                Assert.IsFalse(words.Any(char.IsDigit), words);
                Assert.LessOrEqual(words.Length, 120, words);
            }
    }
}

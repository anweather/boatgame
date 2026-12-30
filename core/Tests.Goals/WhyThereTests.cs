// What home wonders about an island (WhyThere, #1568): every question and answer is short and in home's own words, two sentences at most, with none of what home never says and nothing of where the story goes; each is known again by its name; an island is asked about by what it shows and by the land it is, a land stood on before by what is new to say of that, one not asked of yet first, and in the end by nothing; and the nine kinds of land a raft meets round home have the most to be asked.
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

public class WhyThereTests
{
    static readonly string[] Lands = { "palms", "downs", "jungle", "thorn", "mangrove", "pines", "moor", "ice", "cone", "organ", "bamboo", "fungus", "salt", "whalefall", "glass", "rust", "dryreef", "geode", "giant", "ashgarden", "glowmoss", "birdmount" };
    static readonly string[] RoundHome = { "palms", "downs", "jungle", "thorn", "mangrove", "pines", "cone", "birdmount" };
    static readonly string[] NeverSaid = { "late", "drowned", "luck", "river", "cave", "tunnel", "town", "city", "quest", "map", "island chain", "treasure", "secret" };
    const int Longest = 100;

    static IReadOnlyList<ShoreSign> Of(string land, params string[] signs) => ShoreSigns.Given(land, signs, false);

    static int Sentences(string said) => Regex.Matches(said, @"[.?!]+(\s|$)").Count;

    static IEnumerable<Wonder> Everything() => WhyThere.All.Concat(Lands.Select(l => WhyThere.For(Of(l), false, WhyThere.All.Select(w => w.id).ToList()).Single()));

    [Test]
    public void EveryQuestionAndAnswerIsShortAndSaysNothingItShouldNot()
    {
        foreach (var w in Everything())
            foreach (string said in new[] { w.question, w.answer })
            {
                Assert.LessOrEqual(Sentences(said), 2, said);
                Assert.LessOrEqual(said.Length, w.id.StartsWith("afar") ? Longest + 40 : Longest, said);
                Assert.IsFalse(said.Contains('{'), said);
                foreach (string never in NeverSaid) Assert.IsFalse(Regex.IsMatch(said, $@"\b{never}\b", RegexOptions.IgnoreCase), $"\"{never}\": {said}");
            }
        CollectionAssert.AllItemsAreUnique(WhyThere.All.Select(w => w.question));
        CollectionAssert.AllItemsAreUnique(WhyThere.All.Select(w => w.answer));
    }

    [Test]
    public void EachIsKnownAgainByItsName()
    {
        foreach (var w in Everything()) Assert.AreEqual((w.question, w.answer, w.look), (WhyThere.Of(w.id).question, WhyThere.Of(w.id).answer, WhyThere.Of(w.id).look));
        Assert.IsNull(WhyThere.Of(null));
        Assert.IsNull(WhyThere.Of("a name of an older game"));
    }

    [Test]
    public void ALandStoodOnBeforeIsAskedWhatIsNewOfItAndOneNotStoodOnNever()
    {
        foreach (string land in RoundHome)
        {
            var again = WhyThere.For(Of(land), true, new List<string>());
            Assert.IsNotEmpty(again, land);
            Assert.IsTrue(again.All(w => w.again && w.land == ShoreSigns.LandOf(land).seen), land);
            Assert.IsFalse(WhyThere.For(Of(land), false, new List<string>()).Exists(w => w.again), land);
        }
        foreach (string land in RoundHome.Where(l => l != "palms")) Assert.GreaterOrEqual(WhyThere.For(Of(land), false, new List<string>()).Count, 3, land);
    }

    [Test]
    public void WhatHasNotBeenAskedOfComesFirstAndInTheEndNothingIsAsked()
    {
        var signs = Of("downs", "a still cloud");
        var asked = new List<string> { "cloud 1" };
        Assert.IsTrue(WhyThere.For(signs, false, asked).All(w => w.look == ShoreLook.Land), "the cloud has been asked of, the land has not");
        asked.Add("downs 1");
        Assert.IsTrue(WhyThere.For(signs, false, asked).Exists(w => w.id == "cloud 2"));
        while (WhyThere.For(signs, false, asked) is { Count: > 0 } left) asked.Add(left[0].id);
        CollectionAssert.AllItemsAreUnique(asked);
        Assert.AreEqual(6, asked.Count);
        while (WhyThere.For(signs, true, asked) is { Count: > 0 } left) asked.Add(left[0].id);
        Assert.AreEqual(8, asked.Count);
    }

    [Test]
    public void ALandNobodyHasAWordForIsAskedOfAsItLooks()
    {
        var one = WhyThere.For(Of("nowhere"), false, new List<string>()).Single();
        Assert.AreEqual(one.question, WhyThere.Of(one.id).question);
    }
}

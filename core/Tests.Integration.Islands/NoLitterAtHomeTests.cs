using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What the home village asks at every frame with nothing made for it: each answer is the one the old way gave with a list, a text or a sort of its own, and asked again it makes no litter.
public class NoLitterAtHomeTests
{
    static long Made(Action ask, int times)
    {
        for (int k = 0; k < 200; k++) ask();
        long was = GC.GetAllocatedBytesForCurrentThread();
        for (int k = 0; k < times; k++) ask();
        return GC.GetAllocatedBytesForCurrentThread() - was;
    }

    static List<int> Sorted(SongStory story) => story.HomeOn.OrderBy(h => h.Value).ThenBy(h => h.Key).Select(h => h.Key).ToList();

    static string Settled(SongStory story, int day, int other) => day + " " + string.Join(" ", Sorted(story)) + " " + other;

    [Test]
    public void WhoCameHomeIsInTheSameOrderAndSettledAgainAtTheSameMoments([Values(1, 5, 12)] int seed)
    {
        var cities = SongCities.Of(seed);
        var story = new SongStory(SongPieces.Of(cities.Select(c => (c.place, c.FromHome))));
        var kept = new CameHome();
        string was = null;
        for (int step = 0; step < 400; step++)
        {
            int day = step / 40;
            if (step % 23 == 7) story.BundleAboard(cities[(step * 7) % cities.Count].place);
            CollectionAssert.AreEqual(story.Heard.Aboard.Values, story.Heard.PlacesAboard, $"aboard at {step}");
            if (step % 57 == 30) story.LandsAtHome(day);
            CollectionAssert.AreEqual(Sorted(story), kept.Of(story), $"step {step}");
            CollectionAssert.AreEqual(Sorted(story), SingersAlive.InOrder(story));
            int other = step % 90 > 60 ? 3 : -1;
            string now = Settled(story, day, other);
            Assert.That(kept.Same(day, other), Is.EqualTo(now == was), $"step {step}");
            if (now != was) kept.Keep(day, other);
            was = now;
        }
        Assert.That(story.HomeOn.Count, Is.GreaterThan(1));
        Assert.That(Made(() => { kept.Of(story); kept.Same(9, -1); }, 1000), Is.LessThan(400));
    }

    [Test]
    public void ALineLastsAsLongAsItsWords()
    {
        foreach (string words in new[] { "", " ", "Come.", "Good. Now pull when I pull.", "  two  spaces ", "a b c", " x" })
            Assert.That(WordsLaid.Lasts(words, 2f), Is.EqualTo(2f + words.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length * WordsLaid.AWord + WordsLaid.AndASecond), $"'{words}'");
        Assert.That(Made(() => WordsLaid.Lasts("Good. Now pull when I pull.", 2f), 1000), Is.LessThan(400));
    }

    [Test]
    public void TheRopesOfAStormAreTheSameInAKeptList()
    {
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(1));
        var kept = new List<HomeStormGrips.Grip>();
        int most = 0;
        for (float since = -HomeStorm.Begins; since < 900f; since += 3.7f)
        {
            var state = new HomeStorm(since, 400f);
            HomeStormGrips.Of(plan, state, kept);
            CollectionAssert.AreEqual(HomeStormGrips.Of(plan, state), kept);
            most = Mathf.Max(most, kept.Count);
        }
        Assert.That(most, Is.GreaterThan(0));
    }
}

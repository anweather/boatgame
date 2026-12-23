// What somebody always knows (Tales, TaleWords, ShoreSigns): the nearest shore not walked within the boat's reach, never one in the stormy seas; the sign one that shows at the hour it is told and on the way, never a night's light at noon nor evening's birds at dawn; and each people's own words for the way in hands and the sign, short, with no number of kilometres.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TalesTests
{
    static readonly TalkSettings S = TalkSettings.Default;

    static TalePlace At(long place, float eastKm, float northKm) => new() { place = place, biome = "palms", signs = new[] { "a still cloud", "noddies at dusk" }, metresAway = new Vector2(eastKm, northKm) * 1000f, kmByBoat = new Vector2(eastKm, northKm).magnitude };

    static Tale Next(params TalePlace[] places) => Tales.Next(places, AskBoat.Raft, 25f, 12f, S);

    [Test]
    public void TheNearestNotWalkedIsTold() => Assert.AreEqual(2, Next(At(1, 9f, 0f), At(2, -4f, 0f), At(3, 0f, 6f)).of.place);

    [Test]
    public void WhenItIsWalkedTheNextIsKnown()
    {
        var places = new[] { At(1, 9f, 0f), At(2, -4f, 0f), At(3, 0f, 6f) };
        var told = new List<long>();
        for (var tale = Next(places); tale != null; tale = Next(places))
        {
            told.Add(tale.of.place);
            tale.of.walked = true;
        }
        CollectionAssert.AreEqual(new long[] { 2, 3, 1 }, told);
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
    public void TheWordsAreTheBriefs()
    {
        var cloud = ShoreSigns.Of("a still cloud");
        Assert.AreEqual("Two hands left of where the sun goes down. You will see a cloud that does not move.", TaleWords.Say("home", 250f, cloud, false));
        Assert.AreEqual("When it is light, straight at where the sun comes up. You will see a cloud that does not move.", TaleWords.Say("home", 90f, cloud, true));
    }

    [Test]
    public void AHandIsAFistAtArmsLengthFromTheNearestPlaceOfTheSun()
    {
        Assert.AreEqual("four hands right of where the sun goes down", TaleWords.Toward(310f));
        Assert.AreEqual("four hands left of where your shadow points at noon", TaleWords.Toward(320f));
        Assert.AreEqual("one hand right of where the sun stands at noon", TaleWords.Toward(190f));
        for (int b = 0; b < 720; b++)
        {
            string way = TaleWords.Toward(b);
            Assert.AreEqual(TaleWords.Toward(b - 360f), way);
        }
    }

    [Test]
    public void NoNightsLightIsPromisedAtNoonAndNoEveningsBirdsAtDawn()
    {
        foreach (var biome in Biomes.All)
            for (float hour = 0f; hour < 24f; hour += 0.5f)
                foreach (float km in new[] { 2f, 5f, 9f, 25f })
                    foreach (var boat in new[] { AskBoat.Raft, AskBoat.Ship })
                    {
                        float hours = Tales.HoursAKm(boat, S);
                        var sign = ShoreSigns.Promised(biome.id, biome.signs, false, hour, km, hours, out bool waits);
                        Assert.IsTrue(sign.Shows(hour) || sign.Shows(12f), $"{biome.id} at {hour}: {sign.sign}");
                        Assert.IsTrue(waits || ShoreSigns.ShowsOnTheWay(sign, hour, km, hours), $"{biome.id} at {hour}, {km} km: {sign.sign}");
                        Assert.AreNotEqual(ShoreLook.Smoke, sign.look, "nobody lives there");
                    }
        var moss = Biomes.All.First(b => b.id == "glowmoss");
        Assert.AreEqual(ShoreLook.Land, ShoreSigns.Promised("glowmoss", moss.signs, false, 12f, 12f, 8f, out _).look);
        Assert.AreEqual(ShoreLook.Glow, ShoreSigns.Promised("glowmoss", moss.signs, false, 22f, 12f, 8f, out _).look);
        var birds = Biomes.All.First(b => b.id == "birdmount");
        Assert.AreNotEqual(ShoreLook.Birds, ShoreSigns.Promised("birdmount", birds.signs, false, 6f, 12f, 8f, out _).look);
        Assert.AreEqual(ShoreLook.Birds, ShoreSigns.Promised("birdmount", birds.signs, false, 17.5f, 12f, 8f, out _).look);
    }

    [Test]
    public void EveryIslandHasALookOfItsOwnAndNoSmellIsPromised()
    {
        Assert.AreEqual(Biomes.All.Count(), Biomes.All.Select(b => ShoreSigns.LandOf(b.id).seen).Distinct().Count());
        Assert.IsNull(ShoreSigns.Of("a smell of pine offshore"));
        foreach (var s in ShoreSigns.All) Assert.IsTrue(s.sign == ShoreSigns.Lived || Biomes.All.Any(b => b.signs.Contains(s.sign)), s.sign);
    }

    [Test]
    public void EveryPeopleHasItsOwnWayOfSayingItAndNoneOfItsForbiddenWords()
    {
        var voices = CityVoices.All.Select(v => v.id).Append("home").Append("near").ToList();
        var signs = ShoreSigns.All.Concat(Biomes.All.Select(b => ShoreSigns.LandOf(b.id))).ToList();
        Assert.AreEqual(voices.Count, voices.Select(v => TaleWords.Say(v, 250f, signs[0], false)).Distinct().Count());
        foreach (var v in voices)
            foreach (var sign in signs)
                foreach (bool waits in new[] { false, true })
                {
                    string words = TaleWords.Say(v, 143f, sign, waits);
                    Assert.IsFalse(words.Any(char.IsDigit), words);
                    Assert.IsFalse(words.Contains("{"), words);
                    Assert.LessOrEqual(words.Length, 200, words);
                    Assert.LessOrEqual(TalkWords.Sentences(words), 2, words);
                    foreach (var never in CityVoice.Of(v)?.neverSaid ?? new string[0])
                        if (never.All(c => char.IsLetter(c) || c == ' ') && never.Split(' ').Length <= 2) StringAssert.DoesNotMatch($"(?i)\\b{never}\\b", words, v);
                }
    }
}

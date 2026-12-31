// Every world starts whole (#1784): what a game makes as it starts is made for world after world with every new part on, some twenty worlds always and two hundred with the long tests; each world that fails is named with why. The long tests that ask all two hundred raise each world once and ask it everything, each its own answers of it (#625).
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;

[NonParallelizable, Property("Alone", "makes worlds on every core at once")]
public class EveryWorldStartsTests
{
    public const int Worlds = 200, Day = 3;

    static readonly ParallelOptions fewerThanTheSharedWorldKeeps = new() { MaxDegreeOfParallelism = Math.Min(Environment.ProcessorCount, IslandWorld.SeedsKept / 2) };

    static readonly int[] few = { 1, 4, 5, 8, 10, 13, 15, 18, 21, 26, 30, 33, 34, 35, 38, 62, 71, 120, 167, 200 };

    static ConcurrentDictionary<int, List<string>>[] Asked(IEnumerable<int> worlds, params Func<StartedWorld, IEnumerable<string>>[] questions)
    {
        var bad = questions.Select(_ => new ConcurrentDictionary<int, List<string>>()).ToArray();
        Parallel.ForEach(worlds, fewerThanTheSharedWorldKeeps, seed =>
        {
            var world = new Lazy<StartedWorld>(() => new StartedWorld(seed));
            for (int q = 0; q < questions.Length; q++)
            {
                List<string> found;
                try
                {
                    found = questions[q](world.Value).ToList();
                }
                catch (Exception e)
                {
                    found = new List<string> { "threw " + e };
                }
                if (found.Count > 0) bad[q][seed] = found;
            }
        });
        return bad;
    }

    static void NoneIsBad(ConcurrentDictionary<int, List<string>> bad)
    {
        string said = string.Join("\n", bad.OrderBy(b => b.Key).Select(b => $"world {b.Key}: {string.Join("; ", b.Value)}"));
        Assert.IsEmpty(bad, $"{bad.Count} worlds do not start whole\n{said}");
    }

    static void EachIsWhole(IEnumerable<int> worlds, Func<StartedWorld, IEnumerable<string>> faults) => NoneIsBad(Asked(worlds, faults)[0]);

    static readonly Lazy<ConcurrentDictionary<int, List<string>>[]> ofEvery = new(() => Asked(Every, Village, Standing, LaidFaults.Of));

    static IEnumerable<int> Every => Environment.GetEnvironmentVariable("WORLDS") is { } some ? some.Split('-') is { Length: 2 } ends ? Enumerable.Range(int.Parse(ends[0]), int.Parse(ends[1]) - int.Parse(ends[0]) + 1) : some.Split(',').Select(int.Parse) : Enumerable.Range(1, Worlds);

    static bool Picked => Environment.GetEnvironmentVariable("WORLDS") != null;

    static IEnumerable<int> First(int worlds) => Picked ? Every : Every.Take(worlds);

    static IEnumerable<string> Village(StartedWorld w) => VillageFaults.InNumbers(w.FairDay);

    [Test]
    public void TheHomeVillageHasItsPeopleAndItsAnimals() => EachIsWhole(few, Village);

    [Test, Category("Long")]
    public void TheHomeVillageHasItsPeopleAndItsAnimalsInTwoHundredWorlds() => NoneIsBad(ofEvery.Value[0]);

    static readonly Dictionary<int, (string fault, string why)> known = new()
    {
        [89] = ("is in the sea", "the shore path runs beside the dock, 30 m long there, and is nearer a fisher's place on it than the dock's own way: they wade to it"),
        [126] = ("the goat behind the old couple's", "she cuts the corner of the old couple's terrace, where its wall is thinner than a square of the ground she reads"),
    };

    static IEnumerable<string> Standing(StartedWorld w) => VillageFaults.WhereTheyStand(w.FairDay).Where(f => !known.TryGetValue(w.seed, out var k) || !f.Contains(k.fault));

    [Test]
    public void NobodyOfTheHomeVillageStandsInTheSeaOrAWall() => EachIsWhole(few.Take(10), Standing);

    [Test, Category("Long")]
    public void NobodyOfTheHomeVillageStandsInTheSeaOrAWallInTwoHundredWorlds() => NoneIsBad(ofEvery.Value[1]);

    [Test]
    public void TheRestOfAStartIsLaid() => EachIsWhole(few.Take(6), LaidFaults.Of);

    [Test, Category("Long")]
    public void TheRestOfAStartIsLaidInTwoHundredWorlds() => NoneIsBad(ofEvery.Value[2]);

    static string PrintOf(StartedWorld w)
    {
        var alive = w.FairDay;
        var beasts = new VillageBeasts(alive);
        var all = new System.Text.StringBuilder();
        void Stay(float from, float to, UnityEngine.Vector3 at) => all.Append(FormattableString.Invariant($"{from:R} {to:R} {at.x:R} {at.y:R} {at.z:R};"));
        foreach (var p in alive.life.people)
            foreach (var s in p.stays) Stay(s.from, s.to, s.Walks ? s.path[^1] : s.post.at);
        foreach (var b in beasts.all)
            foreach (var s in b.day.stays) Stay(s.from, s.to, s.Last);
        foreach (var n in Coconuts.Lying(w.home, w.seed)) Stay(0f, 0f, n);
        return all.ToString();
    }

    static IEnumerable<string> Friends(StartedWorld w)
    {
        if (PrintOf(w) != PrintOf(w.Friend())) yield return "a friend who joins has other people, animals or coconuts";
    }

    [Test]
    public void AFriendWhoJoinsHasTheSame() => EachIsWhole(few.Take(3), Friends);

    [Test, Category("Long")]
    public void AFriendWhoJoinsHasTheSameInFiftyWorlds() => EachIsWhole(First(50), Friends);

    static IEnumerable<string> UnderItsOwnSky(StartedWorld w)
    {
        for (int day = 0; day < 3; day++)
        {
            var alive = w.Alive(day);
            foreach (string f in VillageFaults.InNumbers(alive)) yield return $"day {day}: {f}";
            w.Weathered(alive, day);
        }
    }

    [Test, Category("Long")]
    public void TheFirstThreeDaysUnderEachWorldsOwnSkyAreLaid() => EachIsWhole(First(2), seed => UnderItsOwnSky(new StartedWorld(seed)));

    static void EachIsWhole(IEnumerable<int> worlds, Func<int, IEnumerable<string>> faults)
    {
        var bad = worlds.Select(w => (w, said: string.Join("; ", faults(w)))).Where(b => b.said.Length > 0).ToList();
        Assert.IsEmpty(bad, string.Join("\n", bad.Select(b => $"world {b.w}: {b.said}")));
    }

    [Test, Category("Long")]
    public void AnIslandOfEachKindHasItsPeopleAndItsAnimals() => EachIsWhole(First(2), PlacesFaults.Islands);

    [Test, Category("Long")]
    public void EachGreatCityHasItsPeople() => EachIsWhole(First(2), PlacesFaults.Cities);

    [Test]
    public void WhatCannotBeMadeIsLeftOutAloneAndSaidOnce()
    {
        MadeApart.ForgetSaid();
        var apart = new MadeApart();
        var made = new List<string>();
        Assert.IsTrue(apart.Try("the dog", () => made.Add("the dog")));
        Assert.IsFalse(apart.Try("the hens", () => made.Add(new List<string>()[0])));
        Assert.IsTrue(apart.Try("the people", () => made.Add("the people")));
        CollectionAssert.AreEqual(new[] { "the dog", "the people" }, made);
        var line = apart.ToSay("the home village", 13).Single();
        StringAssert.Contains("world 13", line);
        StringAssert.Contains("the hens", line);
        StringAssert.Contains(nameof(ArgumentOutOfRangeException), line);
        Assert.IsEmpty(apart.ToSay("the home village", 13), "said a second time");
        Assert.AreEqual(1, apart.ToSay("the home village", 14).Count, "another world's");
        MadeApart.ForgetSaid();
    }
}

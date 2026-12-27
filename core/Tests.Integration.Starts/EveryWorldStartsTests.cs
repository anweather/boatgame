// Every world starts whole (#1784): what a game makes as it starts is made for world after world with every new part on, some twenty worlds always and two hundred with the long tests; each world that fails is named with why.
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

    static readonly int[] few = { 1, 4, 5, 8, 10, 13, 15, 18, 21, 26, 30, 33, 34, 35, 38, 62, 71, 120, 167, 200 };

    static void EachIsWhole(IEnumerable<int> worlds, Func<StartedWorld, IEnumerable<string>> faults)
    {
        var bad = new ConcurrentDictionary<int, List<string>>();
        Parallel.ForEach(worlds, seed =>
        {
            List<string> found;
            try
            {
                found = faults(new StartedWorld(seed)).ToList();
            }
            catch (Exception e)
            {
                found = new List<string> { "threw " + e };
            }
            if (found.Count > 0) bad[seed] = found;
        });
        string said = string.Join("\n", bad.OrderBy(b => b.Key).Select(b => $"world {b.Key}: {string.Join("; ", b.Value)}"));
        Assert.IsEmpty(bad, $"{bad.Count} worlds do not start whole\n{said}");
    }

    static IEnumerable<int> Every => Environment.GetEnvironmentVariable("WORLDS") is { } some ? some.Split('-') is { Length: 2 } ends ? Enumerable.Range(int.Parse(ends[0]), int.Parse(ends[1]) - int.Parse(ends[0]) + 1) : some.Split(',').Select(int.Parse) : Enumerable.Range(1, Worlds);

    static IEnumerable<string> Village(StartedWorld w) => VillageFaults.InNumbers(w.Alive(Day, DaySky.Fair()));

    [Test]
    public void TheHomeVillageHasItsPeopleAndItsAnimals() => EachIsWhole(few, Village);

    [Test, Category("Long")]
    public void TheHomeVillageHasItsPeopleAndItsAnimalsInTwoHundredWorlds() => EachIsWhole(Every, Village);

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

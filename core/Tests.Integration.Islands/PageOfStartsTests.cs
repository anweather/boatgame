// The page for the PC on the cities made land first (docs/work/land-first-in-the-world.md, #1794) held to what the game lays: every start on it is a line with switches the game knows, its city is made land first in that world, one stands dry on the quay or has deep water all the way in, and every place it sends one to lies as many metres off, at the hour and the height it says.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

[TestFixture, NonParallelizable]
public sealed class PageOfStartsTests
{
    const string Page = "docs/work/land-first-in-the-world.md";

    static string[] Lines()
    {
        for (var up = new DirectoryInfo(AppContext.BaseDirectory); up != null; up = up.Parent)
            if (File.Exists(Path.Combine(up.FullName, Page))) return File.ReadAllLines(Path.Combine(up.FullName, Page));
        throw new FileNotFoundException(Page);
    }

    static IEnumerable<(string letter, string line, string kind, int world)> Starts() =>
        Lines().Select(l => Regex.Match(l, @"^([A-I]2?) +(Boat\.exe .*(?:-city-at|-sail-in) (\w+):(\d+).*)$")).Where(m => m.Success).Select(m => (m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value, int.Parse(m.Groups[4].Value)));

    static IEnumerable<string> Letters() => Starts().Where(s => s.letter.Length == 1).Select(s => s.letter);

    static LandFirstStands Of(string letter)
    {
        var (_, _, kind, world) = Starts().Single(s => s.letter == letter);
        return new LandFirstStands(kind, world);
    }

    [SetUp]
    public void HandedIn() => LandFirstStands.HandIn();

    [TearDown]
    public void TakenBack() => LandFirst.By = null;

    [Test]
    public void EveryStartIsALineOfSwitchesTheGameKnowsAndBothWaysInGoToOneCity()
    {
        var all = Starts().ToList();
        Assert.AreEqual(18, all.Count);
        Assert.AreEqual(9, all.Select(s => s.kind).Distinct().Count());
        foreach (var s in all)
        {
            foreach (Match flag in Regex.Matches(s.line, @"(?<= )-[a-z][a-z-]*")) Assert.IsTrue(CommandLine.Switches.Any(k => k.name == flag.Value), s.letter + " " + flag.Value);
            Assert.That(s.line, Does.Contain(LandFirst.Flag + " "));
            Assert.AreEqual((s.kind, s.world), all.Where(o => o.letter == s.letter[..1]).Select(o => (o.kind, o.world)).Single());
        }
    }

    [TestCaseSource(nameof(Letters))]
    public void AStartStandsWhereThePageSaysAndItsPlacesLieAsItSays(string letter)
    {
        var s = Of(letter);
        Assert.IsTrue(s.first, "made land first");
        Assert.That(s.deck, Is.InRange(0.6f, 2f), "a quay to stand on");
        if (s.plan.ships == null) Assert.That(s.ground(s.quay), Is.LessThan(s.deck), "the ground lies over the quay's middle");
        Assert.IsTrue(s.raftHasWater, "deep water all the way in for the raft");
        Assert.That(s.raftOff, Is.EqualTo(510f).Within(1f));
        var places = s.Places().ToLookup(p => p.name, p => s.Told(p.at));
        int told = 0;
        foreach (string row in Lines().Where(l => l.StartsWith("| " + letter + " |") || l.StartsWith("| " + letter + ",")))
            foreach (Match m in Regex.Matches(row, @"\*\*([^*]+)\*\*, (\d+) m at (\d+) o'clock(?:, (\d+) m up)?"))
            {
                told++;
                string name = m.Groups[1].Value;
                int metres = int.Parse(m.Groups[2].Value), hour = int.Parse(m.Groups[3].Value);
                bool As((float metres, int hour, float up) p) => Mathf.Abs(p.metres - metres) < 3f && p.hour == hour && (!m.Groups[4].Success || Mathf.Abs(p.up - int.Parse(m.Groups[4].Value)) < 2f);
                Assert.IsTrue(places[name].Any(As), $"{name} is not {m.Value}: {string.Join("; ", places[name])}");
            }
        Assert.That(told, Is.GreaterThanOrEqualTo(3), "places on the page");
    }
}

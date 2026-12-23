// The walk to the home island's five places (#1555): WalkerReach's quickest way on foot is as long as the ground makes it and goes round what a body cannot climb; and (long) on seeds 1 to 20 each of the five is reached from the dock, the walk 2 to 12 minutes at the sailor's pace on land by Footing.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class HomePlacesWalkTests
{
    const float LandSpeed = 3.2f;

    [Test]
    public void OnTheFlatTheQuickestWayIsStraight()
    {
        var w = WalkerReach.Quickest(p => 1f, 40f, new Vector2(-30f, 0f), 3f);
        Assert.That(w.seconds[w.CellOf(new Vector2(30f, 0f))], Is.EqualTo(20f).Within(0.01f));
        var way = w.WayTo(new Vector2(30f, 0f));
        Assert.That(way[0], Is.EqualTo(new Vector2(-30f, 0f)));
        Assert.That(way[^1], Is.EqualTo(new Vector2(30f, 0f)));
        Assert.That(way.Count, Is.EqualTo(61));
    }

    [Test]
    public void AWallIsWalkedRoundAndAnIslandIsNotReached()
    {
        float Height(Vector2 p) => (p - new Vector2(0f, 30f)).magnitude < 3f ? 9f : Mathf.Abs(p.x) < 2f && p.y < 10f ? 9f : 1f;
        var w = WalkerReach.Quickest(Height, 40f, new Vector2(-20f, 0f), 3f);
        var way = w.WayTo(new Vector2(20f, 0f));
        Assert.That(way.Max(p => p.y), Is.GreaterThanOrEqualTo(10f));
        Assert.That(way.All(p => Height(p) < 2f));
        Assert.That(w.seconds[w.CellOf(new Vector2(20f, 0f))], Is.GreaterThan(40f / 3f));
        Assert.That(w.WayTo(new Vector2(0f, 30f)), Is.Empty);
    }

    [Test]
    public void ThePaceIsTheSailorsOnLand()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        string Sailor(DirectoryInfo at) => Path.Combine(at.FullName, "unity", "Assets", "Boat", "Scripts", "Play", "Sailor.cs");
        while (d != null && !File.Exists(Sailor(d))) d = d.Parent;
        string text = File.ReadAllText(Sailor(d));
        float Of(string name) => float.Parse(Regex.Match(text, name + @" = ([\d.]+)f").Groups[1].Value, CultureInfo.InvariantCulture);
        Assert.That(Of("landSpeed"), Is.EqualTo(LandSpeed));
        Assert.That(Of("standHeight"), Is.EqualTo(HomePlaces.EyeHigh), "the eyes the notched stone is cut for");
    }

    [TestCaseSource(nameof(Seeds)), Category("Long")]
    public void EachIsAWalkOfTwoToTwelveMinutesFromTheDock(int seed)
    {
        var plan = IslandPlan.MakeGrownHome(seed, true);
        var w = WalkerReach.Quickest(l => plan.Height(plan.centre + l), plan.half, plan.dockFrom - plan.centre, LandSpeed);
        var told = new List<string>();
        foreach (var p in plan.Places.all)
        {
            var way = w.WayTo(p.local);
            Assert.That(way, Is.Not.Empty, $"seed {seed}: no way to the {p.kind}");
            float minutes = Footing.Seconds(plan, way.ConvertAll(q => q + plan.centre), LandSpeed) / 60f;
            told.Add($"{p.kind} {minutes:0.0}");
            Assert.That(minutes, Is.InRange(2f, 12f), $"seed {seed}: the walk to the {p.kind}");
        }
        TestContext.Out?.WriteLine($"WALK seed {seed}, minutes: {string.Join(", ", told)}");
    }

    static IEnumerable<int> Seeds() => Enumerable.Range(1, 20);
}

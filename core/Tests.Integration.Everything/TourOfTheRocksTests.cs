// The stops of the PC's tour of the shaders' forms at the rocks at sea (tools/measure/play/tour/rocks-at-sea.txt; start file 8's switches, world 1): the raft is laid within sight of a rock with white water, an arch or a fisher's lamp, and no nearer than its foot, with everything on, so that what the tour records there is drawn there.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class TourOfTheRocksTests
{
    const float Seen = 70f, Clear = 22f, NearHome = 600f;

    static readonly LaidThing[] Wanted = { LaidThing.Rock, LaidThing.Arch, LaidThing.Fisher };

    [Test]
    public void EveryStopHasARockAnArchOrAFisherBesideIt()
    {
        IslandWorld.Use(EverythingOn.Tell(new IslandWorld { OldLand = true }));
        var isles = new KnownIsles(1, PaceSettings.Default);
        var laid = SeaLaid.Of(isles, isles.Lanes(), WindBelts.For(1, PaceSettings.Default), _ => float.PositiveInfinity);
        var dock = IslandPlan.Home(1).DockHead;
        var there = laid.all.Where(l => laid.Stands(l) && Wanted.Contains(l.what)).OrderBy(l => World.Distance(l.at, dock)).ToList();
        foreach (var l in there.GroupBy(l => l.what).SelectMany(g => g.Take(8))) TestContext.Out.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0} {1:0} {2:0}, {3:0} m from the dock, large {4:0.0}", l.what, l.at.x, l.at.y, World.Distance(l.at, dock), l.large));
        var stops = new List<Vector2>();
        foreach (var line in File.ReadAllLines(Path.Combine(EverythingOn.Root(), "tools/measure/play/tour/rocks-at-sea.txt")))
            if (line.Split(' ') is { Length: 4 } w && w[0] == "raft") stops.Add(new Vector2(float.Parse(w[1], CultureInfo.InvariantCulture), float.Parse(w[2], CultureInfo.InvariantCulture)));
        stops.RemoveAll(at => World.Distance(at, dock) < NearHome);
        Assert.That(stops, Has.Count.GreaterThanOrEqualTo(3));
        foreach (var at in stops) Assert.That(there.Min(l => World.Distance(l.at, at)), Is.InRange(Clear, Seen), at.ToString());
        Assert.That(stops.Select(at => there.OrderBy(l => World.Distance(l.at, at)).First().what).Distinct().Count(), Is.EqualTo(Wanted.Length));
    }
}

// No place of the play build holds a player (brief 601): every kind of place its start files show, laid as the game lays it with the whole game's words, asked by HeldPlaces (its tool: core/Experiments/NoPlaceHolds). What still holds is told in left.txt, a row a place with how many and the largest in square metres; a place with no row may hold nobody, so a new one is added to the cases here and must pass. Slow: a minute or so each.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NUnit.Framework;

[NonParallelizable, Category("Long")]
public class NoPlaceHoldsTests
{
    static readonly Dictionary<string, (int many, float largest, int shores)> left = File.ReadAllLines(Path.Combine(PlayedStart.Root(), "core/Tests.Integration.Holds/left.txt"))
        .Where(l => l.Length > 0 && l[0] != '#').Select(l => l.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        .ToDictionary(w => w[0], w => (int.Parse(w[1]), float.Parse(w[2], CultureInfo.InvariantCulture), int.Parse(w[3])));

    static IEnumerable<string> Places() => File.ReadAllLines(Path.Combine(PlayedStart.Root(), "core/Tests.Integration.Holds/places.txt")).Where(l => l.Length > 0 && l[0] != '#').Select(l => l.Split(' ')[0]);

    [TestCaseSource(nameof(Places))]
    public void NobodyIsHeld(string place)
    {
        var w = HeldAsked.Of(place);
        TestContext.Out?.WriteLine(HeldAsked.Said(w));
        left.TryGetValue(place, out var may);
        Assert.That(w.held.Count, Is.LessThanOrEqualTo(may.many), "places that hold a player");
        Assert.That(w.held.Select(h => h.area).DefaultIfEmpty(0f).Max(), Is.LessThanOrEqualTo(may.largest + 0.5f), "the largest");
        Assert.That(w.through.Count, Is.Zero, "one falls through the ground");
        Assert.That(w.whole.NoWayUp().Count, Is.LessThanOrEqualTo(may.shores), $"shores more than {HeldPlaces.FarFromOut:0} m from a way out of the water");
    }
}

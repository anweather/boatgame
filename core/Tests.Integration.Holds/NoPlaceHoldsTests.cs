// No place of the play build holds a player (briefs 601 and 619): every kind of place its start files show, laid as the game lays it with the whole game's words, asked by HeldPlaces (its tool: core/Experiments/NoPlaceHolds). What still holds is told in left.txt, a row a place with how many and the largest in square metres; a place with no row may hold nobody, so a new one is added to places.txt and must pass. The first world is asked by itself, in under ten minutes; the others, and what only they have, by a second class. While one place is walked the next is laid.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;

public abstract class PlacesHeld
{
    static readonly Dictionary<string, (int many, float largest, int shores)> left = File.ReadAllLines(Path.Combine(PlayedStart.Root(), "core/Tests.Integration.Holds/left.txt"))
        .Where(l => l.Length > 0 && l[0] != '#').Select(l => l.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        .ToDictionary(w => w[0], w => (int.Parse(w[1]), float.Parse(w[2], CultureInfo.InvariantCulture), int.Parse(w[3])));

    protected static List<string> Places(bool first) => File.ReadAllLines(Path.Combine(PlayedStart.Root(), "core/Tests.Integration.Holds/places.txt")).Where(l => l.Length > 0 && l[0] != '#').Select(l => l.Split(' ')[0]).Where(p => p.StartsWith("1/") == first).ToList();

    static (string place, Task<HeldPlaces.Asked> laid) next;

    static HeldPlaces.Asked Laid(string place, List<string> all)
    {
        var laid = (next.place == place ? next.laid : Task.Run(() => HeldAsked.Laid(place))).Result;
        int k = all.IndexOf(place) + 1;
        next = k < all.Count ? (all[k], Task.Run(() => HeldAsked.Laid(all[k]))) : default;
        return laid;
    }

    protected static void Holds(string place, List<string> all)
    {
        var w = new HeldWide(Laid(place, all), HeldAsked.Fine);
        TestContext.Out?.WriteLine(HeldAsked.Said(w));
        left.TryGetValue(place, out var may);
        Assert.That(w.held.Count, Is.LessThanOrEqualTo(may.many), "places that hold a player");
        Assert.That(w.held.Select(h => h.area).DefaultIfEmpty(0f).Max(), Is.LessThanOrEqualTo(may.largest + 0.5f), "the largest");
        Assert.That(w.through.Count, Is.Zero, "one falls through the ground");
        Assert.That(w.whole.NoWayUp().Count, Is.LessThanOrEqualTo(may.shores), $"shores more than {HeldPlaces.FarFromOut:0} m from a way out of the water");
    }
}

[NonParallelizable, Category("Long")]
public class NoPlaceHoldsTests : PlacesHeld
{
    static List<string> First() => Places(true);

    [TestCaseSource(nameof(First))]
    public void NobodyIsHeld(string place) => Holds(place, First());
}

[NonParallelizable, Category("Long")]
public class NoPlaceHoldsInOtherWorldsTests : PlacesHeld
{
    static List<string> Others() => Places(false);

    [TestCaseSource(nameof(Others))]
    public void NobodyIsHeld(string place) => Holds(place, Others());
}

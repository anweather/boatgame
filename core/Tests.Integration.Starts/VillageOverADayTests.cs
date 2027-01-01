// The home village of three hundred worlds over a whole day (#1784, brief 574): every fault VillageOverADay finds, counted by kind: none of a kind that was mended may come back, of the few left no more than are known; and the same day in one made island of each kind and in the great cities, told as a table.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;

[NonParallelizable, Property("Alone", "makes worlds on every core at once")]
public class VillageOverADayTests
{
    const int Worlds = 300, Day = 3;

    [OneTimeSetUp]
    public void TheIslandsAreReadFromTheDisk() => IslandsKeptInTheCore.Use();

    static IEnumerable<int> Asked => Environment.GetEnvironmentVariable("WORLDS") is { } some ? some.Split('-') is { Length: 2 } ends ? Enumerable.Range(int.Parse(ends[0]), int.Parse(ends[1]) - int.Parse(ends[0]) + 1) : some.Split(',').Select(int.Parse) : Enumerable.Range(1, Worlds);

    static readonly Dictionary<string, int> known = new()
    {
        ["a way over a terrace wall with no steps"] = 1,
    };

    static readonly int[] onceWrong = { 1, 6, 9, 10, 11, 36, 37, 56, 89, 115, 123, 171, 200, 234, 295 };

    [Test]
    public void TheWorldsThatWereWrongInEachWayStandWell() =>
        Assert.IsEmpty(onceWrong.AsParallel().SelectMany(w => VillageOverADay.Of(new StartedWorld(w), Day).faults.Select(f => $"world {w}: {f}")).ToList());

    [Test, Category("Long")]
    public void ThreeHundredWorldsOverADay()
    {
        var prints = Environment.GetEnvironmentVariable("PRINTS") != null ? new ConcurrentDictionary<int, string>() : null;
        var all = new ConcurrentBag<(int world, DayFault fault)>();
        Parallel.ForEach(Asked, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, seed =>
        {
            var (faults, print) = VillageOverADay.Of(new StartedWorld(seed), Day, prints != null);
            foreach (var f in faults) all.Add((seed, f));
            if (prints != null) prints[seed] = print;
        });
        if (prints != null) System.IO.File.WriteAllLines(Environment.GetEnvironmentVariable("PRINTS"), prints.OrderBy(p => p.Key).Select(p => $"{p.Key}\t{p.Value}"));
        var more = new List<string>();
        foreach (var kind in all.GroupBy(f => f.fault.kind).OrderByDescending(k => k.Select(f => f.world).Distinct().Count()))
        {
            var worlds = kind.Select(f => f.world).Distinct().OrderBy(w => w).ToList();
            TestContext.Out.WriteLine($"## {kind.Key}: {worlds.Count} worlds, {kind.Count()} times");
            foreach (var f in kind.OrderBy(f => f.world)) TestContext.Out.WriteLine($"{f.world}\t{f.fault}");
            if (worlds.Count > known.GetValueOrDefault(kind.Key)) more.Add($"{kind.Key} in {worlds.Count} worlds, {known.GetValueOrDefault(kind.Key)} known");
        }
        Assert.IsEmpty(more);
    }

    [Test]
    public void WhereSomebodyWentOverABankOrThroughAHouseTheyGoRound() =>
        Assert.IsEmpty(new[] { (2, 536936368L), (18, 537591888L), (20, 538509328L) }.AsParallel().SelectMany(p => PlacesOverADay.Islands(p.Item1, 1, p.Item2).faults.Select(f => $"world {p.Item1}: {f}")).ToList());

    [Test, Category("Long")]
    public void TheMadeIslandsPlacesOverADay()
    {
        int looked = 0;
        var all = new ConcurrentBag<(int world, DayFault fault)>();
        Parallel.ForEach(Environment.GetEnvironmentVariable("WORLDS") != null ? Asked : Enumerable.Range(1, IslandWorlds), new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, seed =>
        {
            var (faults, places) = PlacesOverADay.Islands(seed, 1);
            System.Threading.Interlocked.Add(ref looked, places);
            foreach (var f in faults) all.Add((seed, f));
        });
        TestContext.Out.WriteLine($"## {looked} places looked at; {IslandsKept.Read} islands read from the disk, {IslandsKept.Made} made, {IslandsKept.Refused} refused");
        var more = new List<string>();
        foreach (var kind in all.GroupBy(f => f.fault.kind).OrderByDescending(k => k.Count()))
        {
            if (kind.Count() > knownOnIslands.GetValueOrDefault(kind.Key)) more.Add($"{kind.Key}: {kind.Count()} times, {knownOnIslands.GetValueOrDefault(kind.Key)} known");
            TestContext.Out.WriteLine($"## {kind.Key}: {kind.Count()} times in {kind.Select(f => (f.world, f.fault.who.Split(':')[0])).Distinct().Count()} places");
            foreach (var f in kind.OrderBy(f => f.world)) TestContext.Out.WriteLine($"{f.world}\t{f.fault}");
        }
        Assert.IsEmpty(more);
    }

    static readonly int[] onceThroughTheSea = { 66, 73, 201, 213, 250, 252 };

    [Test]
    public void TheGleanersOfTheNearVillageComeAndGoByTheirRaftInAnyRain() =>
        Assert.IsEmpty(onceThroughTheSea.AsParallel().SelectMany(n => OtherVillagesOverADay.Near(n).Select(f => $"day {n}: {f}")).ToList());

    [Test, Category("Long")]
    public void TheNearVillageOnThreeHundredDays() => OthersOverADay(OtherVillagesOverADay.Near, 0);

    [Test, Category("Long")]
    public void TheNewVillageOfThreeHundredCrews() => OthersOverADay(OtherVillagesOverADay.New, SailsHeldIntoAWallKnown);

    static void OthersOverADay(Func<int, List<DayFault>> looked, int heldIntoAWall)
    {
        var all = new ConcurrentBag<(int world, DayFault fault)>();
        Parallel.ForEach(Asked, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, number =>
        {
            foreach (var f in looked(number)) all.Add((number, f));
        });
        foreach (var kind in all.GroupBy(f => f.fault.kind).OrderByDescending(k => k.Count()))
        {
            TestContext.Out.WriteLine($"## {kind.Key}: {kind.Count()} times in {kind.Select(f => f.world).Distinct().Count()} of them");
            foreach (var f in kind.OrderBy(f => f.world).Take(40)) TestContext.Out.WriteLine($"{f.world}\t{f.fault}");
        }
        Assert.LessOrEqual(all.Count(f => f.fault.kind == "a thing held into a wall"), heldIntoAWall);
        Assert.IsEmpty(all.Select(f => f.fault.kind).Where(kind => kind != "a thing held into a wall").Distinct());
    }

    const int SailsHeldIntoAWallKnown = 5;

    const int IslandWorlds = 40;

    static readonly Dictionary<string, int> knownOnIslands = new() { ["a way off the ground"] = 2, ["a way over a bank's face"] = 7, ["a way through a house"] = 3 };

    [Test, Category("Long")]
    public void TheNineCitiesPeopleOverADay()
    {
        var kinds = new HashSet<string>();
        int off = 0;
        for (int world = 1; world <= KindsWithin && kinds.Count < CityThemes.All.Length; world++) off += Told(world, kinds);
        Assert.AreEqual(CityThemes.All.Length, kinds.Count);
        Assert.LessOrEqual(off, OffTheirBoardsKnown);
    }

    const int KindsWithin = 12, OffTheirBoardsKnown = 1;

    static int Told(int world, HashSet<string> kinds)
    {
        int off = 0;
        foreach (var c in PlacesOverADay.Cities(world, kinds))
        {
            off += c.walls + c.sea;
            TestContext.Out.WriteLine($"## {c.city}: {c.people} people, seen {c.seen} times; {c.walls} in a wall, {c.sea} in the water, of these {c.stood} standing still");
            foreach (string s in c.some) TestContext.Out.WriteLine($"{world}\t{s}");
        }
        return off;
    }
}

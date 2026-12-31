// The play build's whole game, every switch of its start file on in one world (brief 559): no two places ask for one square of sea, no two rows of the Debug page or switches share a number or a name, worn hills stay off the castles', the valley's and the great cities' ground, every start file opens a place with water under the ship, and each start file names switches the game knows and keeps a save of its own.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class EverythingTests
{
    static readonly int[] Worlds = { 1, 12, 26 };

    static string Scripts => Path.Combine(EverythingOn.Root(), "unity/Assets/Boat/Scripts");

    [Test]
    public void TheTourOfTheShadersFormsMeetsEveryPeoplesCity()
    {
        var world = EverythingOn.Tell(new IslandWorld());
        var placed = IslandLayout.All(1, world.HandMade(1));
        var sites = WorldSites.Make(1, placed);
        var stood = placed.Where(p => sites.GrantOf(p) == SiteGrant.City).Select(p => sites.ThemeOf(p.key).id);
        var alone = Regex.Matches(Regex.Match(File.ReadAllText(Path.Combine(EverythingOn.Root(), "tools/lib/firstmet.mjs")), @"sceneCities = \[([^\]]*)\]").Value, @"'(\w+):").Select(m => m.Groups[1].Value);
        Assert.That(stood.Concat(alone), Is.EquivalentTo(CityThemes.All.Select(t => t.id)), "the first world's by the way round it (CitiesTried), the others in scenes of their own (tools/lib/forms-tour.mjs)");
    }

    [Test]
    public void TheCastlesStandClearOfEachOtherAndOfEveryOtherIsland()
    {
        var bad = new List<string>();
        foreach (int seed in Worlds)
        {
            var world = EverythingOn.Tell(new IslandWorld());
            var kept = world.HandMade(seed);
            var placed = IslandLayout.All(seed, kept);
            var stood = world.Beside<CastleHanded>().Of(seed);
            var isle = world.Beside<CastleIslesHanded>().Of(seed);
            if (stood == null || isle == null)
            {
                bad.Add($"world {seed}: {(stood == null ? "no castle town" : "no castle island")}");
                continue;
            }
            var sites = WorldSites.Make(seed, placed);
            Assert.That(placed.Count(p => sites.GrantOf(p) == SiteGrant.City), Is.GreaterThan(3), $"world {seed}");
            Vector2 town = stood.centre, island = isle.place.centre;
            TestContext.Out.WriteLine($"world {seed}: the castle town {World.Distance(town, World.HomeCentre) / 1000f:0.0} km from home, the castle island {World.Distance(island, World.HomeCentre) / 1000f:0.0} km, {World.Distance(town, island) / 1000f:0.0} km between them");
            if (World.Distance(town, island) < CastlePlace.Apart) bad.Add($"world {seed}: the castles are {World.Distance(town, island):0} m apart");
            foreach (var (at, reach, name) in new[] { (town, CastleIsleLand.Half, "the castle town"), (island, CastleIslesHanded.Reach, "the castle island") })
            {
                foreach (var p in placed)
                    if (World.Distance(at, p.centre) < reach + p.recipe.LandReach + 200f) bad.Add($"world {seed}: {name} is {World.Distance(at, p.centre):0} m from island {p.key}");
                foreach (var k in kept)
                    if (World.Distance(at, new Vector2(k.x, k.y)) < reach + k.z) bad.Add($"world {seed}: {name} stands on what is laid by hand at {k}");
            }
        }
        Assert.That(bad, Is.Empty, string.Join("\n", bad));
    }

    [Test]
    public void NoRockOnTheWayLiesInAPlaceNobodyTellsOf([Values(1, 2, 3)] int seed)
    {
        IslandWorld.Use(EverythingOn.Tell(new IslandWorld { OldLand = true }));
        var isles = new KnownIsles(seed, PaceSettings.Default);
        var untold = isles.Untold;
        Assert.That(untold, Has.Count.GreaterThanOrEqualTo(3));
        var laid = SeaLaid.Of(isles, isles.Lanes(), WindBelts.For(seed, PaceSettings.Default), _ => float.PositiveInfinity);
        Assert.That(laid.all, Has.Count.GreaterThan(300));
        foreach (var l in laid.all)
            foreach (var u in untold)
                Assert.That(World.Distance(l.at, new Vector2(u.x, u.y)) - u.z, Is.GreaterThan(SeaOnTheWay.Clear - 400f), $"{l.what} at {l.at}, by the place at {u}");
    }

    [Test]
    public void NoTwoRowsOfTheDebugPageHaveOneNumber()
    {
        var rows = new Dictionary<int, string>();
        var twice = new List<string>();
        foreach (string file in Directory.GetFiles(Scripts, "*.cs", SearchOption.AllDirectories))
        {
            string text = File.ReadAllText(file);
            foreach (Match m in Regex.Matches(text, @"(?:MenuRows\.Place|PlaceRow<\w+>)\((\w+), "))
            {
                if (!Regex.IsMatch(m.Groups[1].Value, "^[A-Z]")) continue;
                var number = Regex.Match(text, $@"\b{m.Groups[1].Value} = (\d+)");
                Assert.That(number.Success, Is.True, $"{Path.GetFileName(file)}: {m.Groups[1].Value} is no number of its own");
                int row = int.Parse(number.Groups[1].Value);
                string said = $"{Path.GetFileName(file)} {m.Groups[1].Value}";
                if (rows.TryGetValue(row, out string other)) twice.Add($"{row}: {other} and {said}");
                rows[row] = said;
            }
        }
        Assert.That(rows.Count, Is.GreaterThan(30));
        Assert.That(twice, Is.Empty, string.Join("\n", twice));
    }

    [Test]
    public void EveryWordOfAStartFileIsASwitchOfTheGameAndEachKeepsASaveOfItsOwn()
    {
        var saves = new List<string>();
        foreach (string file in EverythingOn.Files)
        {
            foreach (string w in EverythingOn.WordsOf(file))
                if (w[0] == '-') Assert.That(CommandLine.Switches.Any(s => s.name == w), Is.True, $"{file}: {w}");
            var text = File.ReadAllText(Path.Combine(EverythingOn.Root(), "docs/work/reviews/fourth-play-build/folder", file));
            saves.Add(Regex.Match(text, "-save-folder \"%~dp0(save [^\"]+)\"").Groups[1].Value);
            Assert.That(EverythingOn.WordsOf(file), Does.Not.Contain("-dirt-stays"), file);
        }
        Assert.That(saves, Has.Count.GreaterThanOrEqualTo(4).And.All.Not.Empty);
        Assert.That(saves, Is.Unique);
        Assert.That(CommandLine.Switches.Select(s => s.name), Is.Unique);
    }

    [Test]
    public void WhoeverStartsAgainLikeTheirFriendFindsTheIslandsTheyHaveMadeBefore()
    {
        static string[] Game(IEnumerable<string> words) => AllNew.Started(CitySwitches.Given(words.Prepend("Boat.exe").ToArray()), true);
        var host = Game(EverythingOn.WordsOf(EverythingOn.Whole));
        var made = WorkKept.Shaping(host);
        Assert.That(made, Has.Count.GreaterThan(40));
        int again = 0;
        foreach (string file in EverythingOn.Files)
        {
            var mine = Game(EverythingOn.WordsOf(file));
            if (SameWorld.Refusal(SameWorld.Started(host, true), SameWorld.Of(mine)) is not { } refused || EverythingOn.WordsOf(file).Contains(AllNew.Without)) continue;
            var like = Game(SameWorld.StartedLike(mine, SameWorld.Told(refused).hosts, "BCD678", false));
            Assert.That(WorkKept.Shaping(like), Is.EqualTo(made), $"{file}: every island is made anew at each joining");
            again++;
        }
        Assert.That(again, Is.GreaterThanOrEqualTo(4));
    }

    [Test]
    public void WhateverASaveHandsOnToBeReadIsDroppedInAFriendsWorld()
    {
        string load = File.ReadAllText(Path.Combine(Scripts, "Menu/PauseMenuLoad.cs")), menu = File.ReadAllText(Path.Combine(Scripts, "Menu/PauseMenu.cs"));
        string dropped = Regex.Match(menu, @"void InAFriendsWorld\(\)\s*\{.*?\n    \}", RegexOptions.Singleline).Value;
        Assert.That(dropped, Does.Contain("KeptText.NothingToLoad();"));
        var handed = Regex.Matches(load, @"([\w.]+\.[lL]oaded) = save\.").Select(m => m.Groups[1].Value).Where(n => !n.StartsWith("KeptText.")).ToList();
        Assert.That(handed, Has.Count.GreaterThanOrEqualTo(7));
        Assert.That(handed.Where(n => !dropped.Contains(n + " = ")), Is.Empty, "one's own is laid over the host's world, or over one's own once the host has gone");
    }

    [Test]
    public void TheMapTheGrassReadsIsLaidAgainWhenGroundIsWornBare()
    {
        string grass = File.ReadAllText(Path.Combine(Scripts, "Look/GrassShells.cs"));
        foreach (string changes in new[] { "void Kept(KeptGround kept, float ragged)", "void Shaded(", "void Upload()" })
        {
            string body = Regex.Match(grass, Regex.Escape(changes) + @".*?\n    \}", RegexOptions.Singleline).Value;
            Assert.That(body, Does.Contain("map.Changed();"), changes);
        }
    }

    static readonly string[] HomeAlone = { "-first-hour", "-three-hours", "-last-boat", "-somebody-comes", "-our-shelf" };

    [Test]
    public void EveryStartFileHasTheSameLandAsTheWholeGame()
    {
        var whole = EverythingOn.WordsOf(EverythingOn.Whole);
        foreach (string file in EverythingOn.Files)
            Assert.That(whole.Except(HomeAlone).Where(w => !EverythingOn.WordsOf(file).Contains(w)), Is.Empty, file);
    }

    [Test]
    public void WornHillsAreOnlyTheOrdinaryIslands()
    {
        Assert.That(IslandWorld.Current.OldLand, Is.True);
        foreach (int seed in Worlds.Take(3))
        {
            var kept = IslandWorld.Current.HandMade(seed);
            var placed = IslandLayout.All(seed, kept);
            var sites = WorldSites.Make(seed, placed);
            int worn = placed.Count(p => p.recipe.Years > 0);
            Assert.That(worn, Is.GreaterThan(60), $"world {seed}");
            Assert.That(placed.Where(p => p.recipe.Years > 0 && sites.GrantOf(p) is SiteGrant.City or SiteGrant.Wild), Is.Empty, $"world {seed}");
        }
        Assert.That(IslandWorld.Current.Beside<CastleHanded>().Of(1).Ground.shape.recipe.Years, Is.Zero);
        Assert.That(IslandWorld.Current.Beside<CastleIslesHanded>().Of(1).Ground.shape.recipe.Years, Is.Zero);
    }

    [Test]
    public void TheShipFloatsInTheBayBeforeTheCastleTown()
    {
        var plan = IslandWorld.Current.Beside<CastleHanded>().Of(1).Plan;
        var from = new Vector2(CastleDocks.Front + 300f, -38f);
        for (float off = 0f; off < 270f; off += 5f)
            Assert.That(plan.ground.High(from + Vector2.left * off), Is.LessThan(off < 200f ? -2.5f : -1f), $"{off} m in from where the ship is laid");
        foreach (var w in new[] { Vector2.up, Vector2.down, Vector2.right }) Assert.That(plan.ground.High(from + w * 25f), Is.LessThan(-3f));
    }

    [Test]
    public void TheShipFloatsBeforeTheValleysRiverMouth()
    {
        string folder = Path.Combine(EverythingOn.Root(), "unity/Assets/StreamingAssets/ValleyIsle");
        if (!Directory.Exists(folder)) Assert.Ignore("the valley isle's file is not in this clone");
        var world = new IslandWorld();
        ValleyIsleDress.HandIn(world, folder, true, true);
        var valley = world.Valley(1);
        var lies = OffAShore.Of(valley.Height, valley.centre + ValleyRiver.Mouth, 90f);
        Assert.That(lies, Is.Not.Null);
        TestContext.Out.WriteLine($"laid {(lies.Value.at - valley.centre - ValleyRiver.Mouth).magnitude:0} m off the mouth, {valley.Height(lies.Value.at):0.0} m, looking {lies.Value.bearing:0}");
        Assert.That((lies.Value.at - valley.centre - ValleyRiver.Mouth).magnitude, Is.LessThan(400f));
    }

    static List<IslandPlan> Nearest(int many)
    {
        IslandWorld.Use(EverythingOn.Tell(new IslandWorld { OldLand = true }));
        var source = MadeIslands.Use();
        (source.rivered, source.brooked) = (true, true);
        var all = source.PlacedIn(1);
        all.Sort((a, b) => World.Distance(a.centre, World.HomeCentre).CompareTo(World.Distance(b.centre, World.HomeCentre)));
        var into = new List<IslandPlan>();
        foreach (var p in all.Take(many))
        {
            source.Only = p.key;
            source.In(1, p.i, p.j, into);
        }
        return into;
    }

    [Test]
    public void TheIslandsNearestHomeStandWithWornHillsRiversAndBrooksTogether()
    {
        var made = Nearest(6);
        Assert.That(made.Count, Is.EqualTo(6));
        Assert.That(made.Any(p => RiverGround.In(p.made) != null), Is.True, "no river near home");
        foreach (var p in made)
        {
            int n = p.GridPoints(out float step);
            for (int k = 0; k < n; k++) Assert.That(p.made.Shape(new Vector2(k * step - p.half, 0f), out _, out _, out _), Is.InRange(-400f, 2000f));
        }
    }
}

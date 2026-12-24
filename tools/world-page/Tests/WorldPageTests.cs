// The world page's own C# held to the game's: its world is the one the game's own source of islands lays, its outlines wrap with the world, its thinned grounds and its cliffs measure what they are given, and a passage's piece-by-piece telling ends when the game's sum says she is there.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class WorldPageTests
{
    static readonly Lazy<WorldHeld> One = new(() => new WorldHeld(1));

    static PassageTold Passages(Dictionary<int, PassageTold.Ground> grounds)
    {
        const string table = "a boat|1|1 1.5 2 3 4 4.5 5 4\na boat|2|3 3.5 4 5 6 7 8 8\na boat|3|3 4 5 6 7 9 10 10\n";
        var speed = PassageTold.MadeGood(table, "a boat");
        return new PassageTold(One.Value, grounds, new[] { speed, speed });
    }

    [Test]
    public void TheWorldIsTheOneTheGameLays()
    {
        var held = One.Value;
        var before = IslandWorld.Current.Source;
        try
        {
            var game = MadeIslands.Use();
            var placed = game.PlacedIn(1).OrderBy(p => p.key).ToList();
            Assert.That(held.placed.OrderBy(p => p.key).Select(p => (p.key, p.centre, p.recipe.seed, p.recipe.radius)), Is.EqualTo(placed.Select(p => (p.key, p.centre, p.recipe.seed, p.recipe.radius))));
            foreach (var p in placed) Assert.That(held.sites.GrantOf(held.byKey[p.key]), Is.EqualTo(game.GrantOf(1, p)));
        }
        finally
        {
            IslandWorld.Current.Source = before;
        }
    }

    [Test]
    public void TheCalmLaneToTheNearestCityIsLaid()
    {
        var held = One.Value;
        Assert.That(Storms.LaneOf(held.seed, held.pace).Any, Is.True);
    }

    [Test]
    public void OutlinesComeRoundTheWorld()
    {
        var held = One.Value;
        var source = new OutlinedIslands(1, held.placed);
        var p = held.placed[0];
        List<IslandPlan> here = new(), round = new();
        source.In(1, p.i, p.j, here);
        source.In(1, p.i + World.SquaresAround, p.j, round);
        Assert.That(here.Count, Is.GreaterThan(0));
        Assert.That(round.Select(q => q.centre.x - World.Around), Is.EqualTo(here.Select(q => q.centre.x)).Within(0.1f));
    }

    [Test]
    public void AThinnedGroundIsReadAsItWasWritten()
    {
        var ground = NearIsleHanded.Ground();
        var thin = ThinGround.Read(ThinGround.Of(ground, IslandPlan.NearIsleHalf).Written());
        for (float x = -200f; x <= 200f; x += 40f)
            Assert.That(thin.Shape(new Vector2(x, 20f), out _, out _, out _), Is.EqualTo(ground.Shape(new Vector2(x, 20f), out _, out _, out _)).Within(1.5f));
    }

    [Test]
    public void ACliffIsAsTallAsItStandsAndAGentleHillIsNone()
    {
        string Told(Func<Vector2, float> height)
        {
            var o = new Said().Open();
            IsleTold.Cliffs(o, new IslePicture(200f, 100, height, (_, _, _) => Color.white), Vector2.zero);
            return o.Close().ToString();
        }
        Assert.That(Told(p => 30f - p.magnitude * 0.3f), Is.EqualTo("{\"cliffs\":[]}"));
        string wall = Told(p => p.x > 0f ? 40f : -5f);
        Assert.That(wall, Does.Contain("\"tall\":40"));
        string stairs = Told(p => p.x > 60f ? 60f : p.x > 0f ? 30f : -5f);
        Assert.That(stairs, Does.Contain("\"tall\":30").And.Not.Contain("\"tall\":60"));
    }

    [Test]
    public void APassageEndsWhenTheGamesSumSaysSo()
    {
        var grounds = new Dictionary<int, PassageTold.Ground>();
        var passages = Passages(grounds);
        var points = new[] { new Vector2(-25000f, -45000f), new Vector2(-15000f, -41000f) };
        foreach (int key in passages.Wants(points))
        {
            var made = IsleTold.Of(One.Value, key, 0, 60).picture;
            grounds[key] = new PassageTold.Ground { centre = One.Value.byKey[key].centre, reach = made.reach, n = made.n, heights = made.heights };
        }
        Assert.That(passages.Wants(points), Is.Empty);
        using var told = System.Text.Json.JsonDocument.Parse(passages.Told(points, 0, 0.0));
        var root = told.RootElement;
        double plain = root.GetProperty("plain").GetDouble();
        Assert.That(root.GetProperty("km").GetDouble(), Is.GreaterThan(10.5).And.LessThan(14.0));
        Assert.That(root.GetProperty("hurried").GetDouble(), Is.LessThanOrEqualTo(plain));
        Assert.That((root.GetProperty("arrives").GetDouble() - root.GetProperty("leaves").GetDouble()) / 60.0, Is.EqualTo(plain).Within(0.2));
        foreach (var e in root.GetProperty("met").EnumerateArray()) Assert.That(e.GetProperty("minute").GetDouble(), Is.InRange(0.0, plain + 0.1));
    }

    [Test]
    public void APassageGoesTheShortWayOverTheSeam()
    {
        var wants = Passages(new Dictionary<int, PassageTold.Ground>()).Wants(new[] { new Vector2(World.East - 2000f, 0f), new Vector2(World.West + 2000f, 0f) });
        foreach (int key in wants)
            if (One.Value.byKey.TryGetValue(key, out var p)) Assert.That(Mathf.Abs(World.Toward(World.West, p.centre.x)), Is.LessThan(12000f));
    }
}

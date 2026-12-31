// People's ways in a city of ledges (StreetGraph, brief 606): two streets that lie over each other on the map join only where one can step across, a door is reached by the street on its own ledge, and a town that says no heights joins as it always did.
using NUnit.Framework;
using UnityEngine;

public class LedgeWalksTests
{
    static TalkTown Town(bool heights)
    {
        var t = new TalkTown { name = "Ledge", waysMeetWithin = 4.2f };
        void Street(string name, float z, float y)
        {
            var s = new TalkStreet { name = name, word = "the gallery" };
            for (int k = 0; k <= 5; k++)
            {
                s.points.Add(new Vector2(k * 10f, z));
                if (heights) s.heights.Add(y);
            }
            t.streets.Add(s);
        }
        Street("Low", 0f, 10f);
        Street("High", 3f, 24f);
        if (!heights) return t;
        var stair = new TalkStreet { name = "Stair", word = "the stair" };
        stair.points.AddRange(new[] { new Vector2(50f, 0f), new Vector2(70f, 1.5f), new Vector2(50f, 3f) });
        stair.heights.AddRange(new[] { 10f, 17f, 24f });
        t.streets.Add(stair);
        t.floors.Add((new Vector2(0f, 1.4f), 24f));
        return t;
    }

    [Test]
    public void AWalkBetweenTwoLedgesGoesByTheStair()
    {
        var walk = new TownRoutes(Town(true), TalkSettings.Default).Walk(new Vector2(10f, 0f), new Vector2(10f, 3f), true);
        Assert.That(TownRoutes.Along(walk)[walk.Count - 1], Is.GreaterThan(100f));
        Assert.That(walk.Exists(p => p.x > 65f), "over the stair");
    }

    [Test]
    public void ADoorBelongsToTheStreetOnItsOwnLedge()
    {
        var graph = new StreetGraph(Town(true), TalkSettings.Default);
        Assert.That(graph.streetOf[graph.Nearest(new Vector2(0f, 1.4f))].name, Is.EqualTo("High"));
    }

    [Test]
    public void AShortHopToAnotherLedgeIsNotWalkedStraight()
    {
        var routes = new TownRoutes(Town(true), TalkSettings.Default) { straightMetres = 25f };
        Assert.That(TownRoutes.Along(routes.Walk(new Vector2(10f, 0f), new Vector2(10f, 3f), true)), Has.Length.GreaterThan(4));
        Assert.That(routes.Walk(new Vector2(10f, 0f), new Vector2(20f, 0f), true), Has.Count.EqualTo(2));
    }

    [Test]
    public void WhoWorksFarFromTheirPlaceSetsOutFromWhereTheyStand()
    {
        var walk = new TownRoutes(Town(true), TalkSettings.Default).Walk(new Vector2(0f, 0f), new Vector2(10f, 0f), true, new Vector2(50f, 0f), new Vector2(10f, 0f));
        Assert.That(walk.TrueForAll(p => p.x < 20f));
    }

    [Test]
    public void WithNoHeightsTheTwoJoinAsBefore()
    {
        var walk = new TownRoutes(Town(false), TalkSettings.Default).Walk(new Vector2(10f, 0f), new Vector2(10f, 3f), true);
        Assert.That(TownRoutes.Along(walk)[walk.Count - 1], Is.LessThan(12f));
    }
}

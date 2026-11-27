// Where the ship can lie (D34): every great city, in the squares and in the seascapes, has a quay the ship comes alongside from the open sea; an anchorage has the ship's depth and room to swing; a harbour and its channel leave the beach shallow; and every island the census makes has somewhere the ship can anchor.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class ShipAccessTests
{
    [Test]
    public void EveryGreatCityHasAQuay()
    {
        var squares = WorldSites.Make(1, (i, j) => IslandPlan.For(1, i, j) != null);
        foreach (var c in squares.cities)
        {
            var shape = IslandMaker.For(1, c.x, c.y);
            IslandMaker.Settle(shape, SiteGrant.City);
            var best = ShipAccess.Best(shape);
            Assert.IsNotNull(best, shape.recipe.Line());
            Assert.IsTrue(best.quay, shape.recipe.Line());
            Assert.IsTrue(IslandCheck.Fit(shape), shape.recipe.Line());
        }
        var placed = IslandLayout.All(1);
        var seascapes = WorldSites.Make(1, placed);
        foreach (var key in seascapes.cityKeys)
        {
            var shape = IslandMaker.Fitted(placed.First(p => p.key == key).recipe, out _);
            IslandMaker.Settle(shape, SiteGrant.City);
            Assert.IsTrue(ShipAccess.Best(shape).quay, shape.recipe.Line());
        }
    }

    [Test]
    public void AnAnchorageHasDepthAndRoomToSwing()
    {
        for (int k = 0; k < 20; k++)
        {
            var shape = IslandMaker.For(1, k - 10, k % 7 - 3);
            foreach (var a in ShipAccess.All(shape))
            {
                Assert.LessOrEqual(shape.Height(a.at), -ShipAccess.Deep);
                for (int n = 0; n < 8; n++)
                    Assert.LessOrEqual(shape.Height(a.at + IslandShape.Compass(n * 45f) * ShipAccess.Swing), -ShipAccess.Deep);
            }
        }
    }

    [Test]
    public void AHarbourAndItsChannelLeaveTheBeachShallow()
    {
        var harbour = new Earthwork { kind = EarthworkKind.Harbour, at = Vector2.zero, radius = 100f, depth = IslandMaker.HarbourDepth };
        var channel = new Earthwork { kind = EarthworkKind.Channel, at = Vector2.zero, to = new Vector2(0f, 500f), radius = ShipAccess.Swing, depth = IslandMaker.HarbourDepth };
        Assert.AreEqual(-0.3f, harbour.Apply(Vector2.zero, -0.3f), 1e-5f);
        Assert.AreEqual(-0.4f, channel.Apply(new Vector2(0f, 10f), -0.4f), 1e-5f);
        Assert.LessOrEqual(channel.Apply(new Vector2(0f, 200f), -0.4f), -IslandMaker.HarbourDepth + 1e-3f, "the channel cuts the reef");
        Assert.AreEqual(-0.4f, channel.Apply(new Vector2(120f, 200f), -0.4f), 1e-5f);
    }

    [Test]
    public void EveryIslandHasSomewhereTheShipCanLie()
    {
        int checkedIslands = 0;
        for (int j = -3; j <= 3; j++)
            for (int i = -5; i <= 5; i++)
            {
                if ((i == 0 && j == 0) || IslandPlan.For(1, i, j) == null) continue;
                Assert.IsNotNull(ShipAccess.Best(IslandMaker.For(1, i, j)), $"({i},{j})");
                checkedIslands++;
            }
        Assert.Greater(checkedIslands, 30);
    }
}

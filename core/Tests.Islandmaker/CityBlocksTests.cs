// A city's buildings as plain shapes (C39, P02): each walled block's collider, laid as CityHouses lays it, stands where its walls are drawn, so one cannot walk into a house and the third person view is stopped by its walls.
using NUnit.Framework;
using UnityEngine;

public class CityBlocksTests
{
    static CityBlocks Laid(Vector2 front, float width, float depth)
    {
        var plot = new CityPlot { type = new BuildingType("house", BuildingRole.House, width, depth), at = new Vector2(10f, -4f), front = front, width = width, depth = depth };
        var blocks = new CityBlocks();
        blocks.Add(plot, _ => 2f, 0f);
        return blocks;
    }

    [Test]
    public void AWalledBlocksColliderCoversItsDrawnWallsWhicheverWayItFaces()
    {
        foreach (var front in new[] { new Vector2(0f, 1f), new Vector2(1f, 0f), new Vector2(0.6f, 0.8f), new Vector2(-0.28f, -0.96f) })
            Covers(Laid(front, 8f, 14f));
    }

    static void Covers(CityBlocks blocks)
    {
        Assert.AreEqual(1, blocks.blocks.Count);
        var b = blocks.blocks[0];
        var turn = Quaternion.Euler(0f, b.yaw, 0f);
        foreach (var v in blocks.walls.vertices)
        {
            var local = Quaternion.Inverse(turn) * (v - b.centre);
            Assert.LessOrEqual(Mathf.Abs(local.x), b.size.x * 0.5f + 1e-3f, $"a wall's corner {v} past the collider's side");
            Assert.LessOrEqual(Mathf.Abs(local.y), b.size.y * 0.5f + 1e-3f, $"a wall's corner {v} past the collider's top or foot");
            Assert.LessOrEqual(Mathf.Abs(local.z), b.size.z * 0.5f + 1e-3f, $"a wall's corner {v} past the collider's front or back");
        }
    }

    static CityBlocks WithAMarket(Vector2 front)
    {
        var blocks = new CityBlocks
        {
            marketAt = new Vector2(5f, 3f),
            marketFront = front,
            marketWide = 25f,
            marketDeep = 12f,
        };
        return blocks;
    }

    [Test]
    public void AWalkUpAStreetThroughTheMarketHallGoesRoundItAndNeverThroughIt()
    {
        foreach (var front in new[] { new Vector2(0f, 1f), new Vector2(0.6f, 0.8f), new Vector2(-1f, 0f) })
        {
            var blocks = WithAMarket(front);
            var side = new Vector2(front.y, -front.x);
            foreach (var along in new[] { front, side, (front + side).normalized })
            {
                var street = new System.Collections.Generic.List<Vector2>();
                for (float t = -40f; t <= 40f; t += 2f) street.Add(blocks.marketAt + along * t + side * 1.5f);
                var way = blocks.RoundTheMarket(street);
                Assert.AreEqual(street[0], way[0]);
                Assert.AreEqual(street[street.Count - 1], way[way.Count - 1]);
                for (int i = 1; i < way.Count; i++)
                    for (float u = 0f; u <= 1f; u += 0.05f)
                    {
                        var at = Vector2.Lerp(way[i - 1], way[i], u);
                        Assert.IsFalse(blocks.InMarket(at), $"the way at {at} passes through the market hall (facing {front}, the street along {along})");
                    }
            }
        }
    }
}

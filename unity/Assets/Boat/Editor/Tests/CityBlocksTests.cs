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
}

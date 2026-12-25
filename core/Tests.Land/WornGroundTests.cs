// What has been walked on in a square of the ground (WornGround): a way is found wherever its near map says anything, and nowhere past that; the village's ground wherever its map holds any mark; and with neither there is nothing.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class WornGroundTests
{
    [Test]
    public void AWayIsFoundAsFarAsItsMapSpeaksOfIt()
    {
        var way = new WornPath();
        way.line.AddRange(new[] { new Vector2(0f, 0f), new Vector2(20f, 0f) });
        way.halfWide.AddRange(new[] { 0.5f, 0.5f });
        var path = PathNear.Of(new List<WornPath> { way }, Vector2.zero);
        var worn = new WornGround(path, null);
        for (float z = -8f; z <= 8f; z += 0.1f)
            if (path.At(new Vector2(10f, z)) < PathNear.Range) Assert.IsTrue(worn.Any(new Vector2(10f, z), new Vector2(10f, z)), $"{z} m aside");
        Assert.IsTrue(worn.Any(new Vector2(-50f, -50f), new Vector2(50f, 50f)));
        Assert.IsFalse(worn.Any(new Vector2(9f, 5f), new Vector2(11f, 7f)));
        Assert.IsFalse(worn.Any(new Vector2(90f, 0f), new Vector2(91f, 1f)));
    }

    [Test]
    public void TheVillagesOwnGroundIsFoundWhereItsMapIsMarked()
    {
        var village = new VillageGroundMap { corner = new Vector2(-10f, -10f), texel = 1f, width = 20, height = 20, rgba = new byte[20 * 20 * 4] };
        village.rgba[(12 * 20 + 15) * 4 + 3] = 2;
        var worn = new WornGround(null, village);
        Assert.IsTrue(worn.Any(new Vector2(5.2f, 2.2f), new Vector2(5.4f, 2.4f)));
        Assert.IsTrue(worn.Any(new Vector2(4.2f, 1.2f), new Vector2(4.4f, 1.4f)), "read between two cells");
        Assert.IsFalse(worn.Any(new Vector2(-5f, -5f), new Vector2(-3f, -3f)));
        Assert.IsFalse(new WornGround(null, null).Any(Vector2.zero, Vector2.one));
    }
}

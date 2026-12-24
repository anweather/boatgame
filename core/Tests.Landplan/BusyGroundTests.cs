// Where on a big island its low plants stand whole (BusyGround), on made-up ground: beside a way, round a landing and along the shore, not in the empty middle.
using NUnit.Framework;
using UnityEngine;

public class BusyGroundTests
{
    static BusyGround Island()
    {
        var planted = new PlantedIsland { biome = "downs", seed = 3 };
        planted.Add(new Vector2(-400f, 300f), new Vector2(400f, 300f), 1f);
        planted.rounds.Add(new PlantedIsland.Round { at = new Vector2(0f, -300f), reach = 20f });
        return new BusyGround(planted, p => p.magnitude < 800f ? 5f : -3f, 1000f);
    }

    [Test]
    public void BesideAWayALandingAndTheShoreItIsPlantedWhole()
    {
        var busy = Island();
        foreach (var p in new[] { new Vector2(120f, 330f), new Vector2(-390f, 270f), new Vector2(50f, -300f), new Vector2(740f, 0f), new Vector2(-520f, -520f) }) Assert.IsTrue(busy.At(p), p.ToString());
    }

    [Test]
    public void TheEmptyMiddleIsNot()
    {
        var busy = Island();
        foreach (var p in new[] { Vector2.zero, new Vector2(0f, 200f), new Vector2(500f, -100f), new Vector2(0f, -400f) }) Assert.IsFalse(busy.At(p), p.ToString());
    }
}

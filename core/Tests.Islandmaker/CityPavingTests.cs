// A level street's raised side is a low wall (C93, the user: "low bone walls"): where a street laid level stands over the ground beside it, that side is drawn as the city's wall (CityPaving.Surface.Wall), never as a kerb's face, and its metres are counted.
using NUnit.Framework;
using UnityEngine;

public class CityPavingTests
{
    [Test]
    public void ALevelStreetsSideOverFallingGroundIsDrawnAsAWallAndCounted()
    {
        var way = new Way { halfWidth = 4f };
        for (int i = 0; i <= 20; i++) way.points.Add(new Vector3(i * 2f, 2f, 0f));
        var street = new CityStreet { name = "a raised street", rank = RoadRank.Major, way = way, level = true };
        var paving = new CityPaving();
        paving.Street(street, p => p.y < 0f ? 0f : 2f);
        Assert.Greater(paving.Of(CityPaving.Surface.Wall).triangles.Count, 0, "the raised side drawn as a wall");
        Assert.AreEqual(40f, paving.walled, 2f, "the metres of the side standing 2 m over its ground");
        foreach (var v in paving.Of(CityPaving.Surface.Kerb).vertices) Assert.Greater(v.y, 1.9f, "a kerb lies on the street, never down its side");
    }
}

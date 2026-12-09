// Every test ground behind the one face (C143's overnight biomes): its heights and its water finite or no water over the whole drawn square and the apron out to the haze, so the scene draws every one.
using NUnit.Framework;
using UnityEngine;

public class BiomeGroundsTests
{
    [Test]
    public void EveryGroundsHeightIsFiniteOverTheSquareAndOutToTheHaze([Values("valley", "forest", "tundra", "mountain", "coastal", "field", "fjord")] string key)
    {
        var g = TestGrounds.Of(key);
        var lines = TestGround.Lines(16f, 1600f, 1.05f, g.Size);
        foreach (float x in lines)
            foreach (float z in lines)
            {
                float h = g.Height(x, z);
                Assert.IsFalse(float.IsNaN(h) || float.IsInfinity(h), $"{key} at ({x}, {z}): {h}");
                Assert.IsFalse(float.IsNaN(g.WaterAt(x, z)), $"{key}'s water at ({x}, {z})");
            }
    }
}

using NUnit.Framework;
using UnityEngine;

// How far off the surf is heard and where it is placed (B67, the user's ruling on B272): its reach by the swell, the water counted as breaking on a reef's crest and in its lagoon, and the nearest such water found round the ears.
public class SurfHeardTests
{
    [Test]
    public void HeardFrom200MetresInACalmTo700InAMetresSwell()
    {
        Assert.AreEqual(200f, SurfHeard.Reach(0f), 0.01f);
        Assert.AreEqual(450f, SurfHeard.Reach(0.5f), 0.01f);
        Assert.AreEqual(700f, SurfHeard.Reach(1f), 0.01f);
        Assert.AreEqual(700f, SurfHeard.Reach(3f), 0.01f);
        for (float swell = 0f; swell <= 2f; swell += 0.1f)
            Assert.GreaterOrEqual(SurfHeard.Far(swell) * 0.6f, SurfHeard.Reach(swell) - 0.01f, "the fading starts past the reach");
    }

    [Test, Category("Smoke")]
    public void AReefsCrestBreaksInACalmAndItsLagoonNever()
    {
        Assert.Greater(SurfHeard.BreaksUnder(0.23f, 0.2f), 0.4f, "a crest 0.4 m under in a calm");
        Assert.Greater(SurfHeard.BreaksUnder(1.43f, 0.2f), 0.4f, "a crest 0.4 m under in a swell");
        Assert.Less(SurfHeard.BreaksUnder(1.43f, 0.2f), 3f, "the lagoon 3 m deep, sheltered, in a swell");
        Assert.Less(SurfHeard.BreaksUnder(0.23f, 1f), 3f, "open water 3 m deep in a calm");
        Assert.Greater(SurfHeard.BreaksUnder(1.43f, 1f), 3f, "open water 3 m deep in a swell");
    }

    [Test]
    public void TheNearestBreakingWaterIsFoundOnItsBearing()
    {
        var centre = new Vector2(40f, 300f);
        bool Ring(Vector2 p) => (p - centre).magnitude < 120f;
        foreach (var ear in new[] { new Vector2(40f, 750f), new Vector2(-400f, 100f), new Vector2(300f, 330f) })
        {
            Assert.IsTrue(SurfHeard.Nearest(ear, 700f, Ring, out var found), "found from " + ear);
            float wanted = (ear - centre).magnitude - 120f;
            Assert.AreEqual(wanted, (found - ear).magnitude, wanted * 0.01f + SurfHeard.Step / 8f, "its distance from " + ear);
            Assert.Less(Vector2.Angle(found - ear, centre - ear), 1.5f * 360f / SurfHeard.Bearings, "its bearing from " + ear);
        }
        Assert.IsFalse(SurfHeard.Nearest(new Vector2(40f, 1200f), 700f, Ring, out _), "none within the reach");
        Assert.IsTrue(SurfHeard.Nearest(centre, 700f, Ring, out var under), "in the surf");
        Assert.AreEqual(centre, under);
    }
}

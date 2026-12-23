// The current through a gap between two islands runs the way the nearer stream runs (GLOSSARY, #1638): on seeds 1 to 20, in a trade belt and a return belt, at gaps from a belt's middle out to near its edges (beyond the stream's own reach too), the islands laid either way round and named in either order, no channel runs against the stream down the middle of its belt.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SeaCurrentsTests
{
    static readonly float[] AcrossTheBelt = { 0.05f, 0.15f, 0.3f, 0.5f, 0.7f, 0.85f, 0.95f };
    static readonly Vector2[] FromOneToTheOther = { new Vector2(0f, 1f), new Vector2(0.6f, 0.8f), new Vector2(-0.6f, 0.8f) };

    [Test]
    public void NoGapBetweenIslandsRunsAgainstTheStreamOfItsBelt()
    {
        var against = new List<string>();
        int gaps = 0, beyondTheStream = 0;
        for (int seed = 1; seed <= 20; seed++)
        {
            var belts = new WindBelts(seed);
            for (int band = 0; band < 2; band++)
                foreach (float share in AcrossTheBelt)
                    foreach (var way in FromOneToTheOther)
                        foreach (float order in new[] { 1f, -1f })
                        {
                            var gap = new Vector2(0f, belts.offset + belts.Edge(0f) + belts.width * (band + share));
                            var middle = new Vector2(0f, belts.offset + belts.Edge(0f) + belts.width * (band + 0.5f));
                            var off = way * (order * 1000f);
                            var currents = new SeaCurrents(belts, new[] { (gap - off, 500f), (gap + off, 500f) });
                            Assert.AreEqual(1, currents.channels.Count);
                            var stream = currents.Stream(middle);
                            Assert.AreEqual(SeaCurrents.StreamSpeed, stream.magnitude, 0.01f, "the stream runs whole down the belt's middle");
                            gaps++;
                            if (currents.StreamShare(gap) <= 0f) beyondTheStream++;
                            if (Vector2.Dot(currents.channels[0].way, stream) <= 0f)
                                against.Add($"seed {seed} belt {band} at {share:0.00} of its width, {way} by {order}");
                        }
        }
        TestContext.Out?.WriteLine($"{gaps} gaps, {beyondTheStream} beyond the stream's reach, {against.Count} against it");
        Assert.Greater(beyondTheStream, gaps / 3, "many gaps lie where the stream itself no longer runs");
        Assert.IsEmpty(against, $"{against.Count} of {gaps} run against their stream");
    }
}

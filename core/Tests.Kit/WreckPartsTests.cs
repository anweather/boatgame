// The wreck's pieces (C176, WreckParts): a broken plank keeps its length with its splinters of a few lengths at one end, and the frame's lashing turns sit round its beam and its log.
using NUnit.Framework;
using UnityEngine;

public class WreckPartsTests
{
    [Test]
    public void ABrokenPlankEndsInSplintersOfAFewLengthsWithinItsLength()
    {
        for (int plank = 0; plank < 5; plank++)
        {
            var parts = WreckParts.BrokenPlank(2f, 0.28f, 0.05f, plank);
            Assert.That(parts.Count, Is.EqualTo(1 + WreckParts.Splinters));
            float least = float.MaxValue, most = float.MinValue;
            for (int i = 1; i < parts.Count; i++)
            {
                least = Mathf.Min(least, parts[i].size.z);
                most = Mathf.Max(most, parts[i].size.z);
                Assert.That(parts[i].at.z + parts[i].size.z * 0.5f, Is.LessThanOrEqualTo(1.01f));
            }
            Assert.That(most - least, Is.GreaterThan(0.03f), "plank " + plank);
        }
    }

    [Test]
    public void TheFramesLashingTurnsSitRoundItsBeamAndItsLog()
    {
        var at = new Vector3(1f, 0.22f, 1.2f);
        foreach (var p in WreckParts.CrossLashing(at, 0.13f, new Vector3(1f, 0f, 1.2f), 0.4f))
        {
            Assert.That(Mathf.Abs(p.at.x - at.x), Is.LessThan(0.1f));
            Assert.That(Mathf.Abs(p.at.z - at.z), Is.LessThan(0.3f));
        }
    }
}

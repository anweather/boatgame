// Grass beside a village's stones (GrassByStones, #1709): none grows under a stone, a tuft may stand against its outer side, and a stone's length off the map is what it was.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GrassByStonesTests
{
    static KeptGround Bare(byte everywhere)
    {
        var bare = new KeptGround(Vector2.one * -10f, Vector2.one * 10f, 0.5f);
        for (int k = 0; k < bare.cells.Length; k++) bare.cells[k] = everywhere;
        return bare;
    }

    static List<GrassByStones.Stone> Row()
    {
        var row = new List<GrassByStones.Stone>();
        for (int k = 0; k < 40; k++) row.Add(new GrassByStones.Stone(new Vector2(-8f + 0.42f * k, 0.03f * (k % 3)), 0.13f + 0.0025f * k, Vector2.up));
        return row;
    }

    [Test]
    public void NoGrassGrowsUnderAStone()
    {
        var laid = GrassByStones.Laid(Bare(0), Row());
        foreach (var s in Row())
            for (int k = 0; k < 12; k++)
                Assert.Greater(laid.Sampled(s.at + new Vector2(Mathf.Cos(k), Mathf.Sin(k)) * (s.round * 0.7f)), 0.85f);
    }

    [Test]
    public void SomeStonesHaveATuftAgainstTheSideAwayFromTheWay()
    {
        var laid = GrassByStones.Laid(Bare(255), Row());
        int tufts = 0;
        foreach (var s in Row())
        {
            if (GrassByStones.Tuft(s) is not { } tuft) continue;
            tufts++;
            Assert.Greater(tuft.y, s.at.y);
            Assert.Less(laid.Sampled(s.at + (tuft - s.at) * 1.5f), 0.99f);
        }
        Assert.That(tufts, Is.InRange(12, 32));
    }

    [Test]
    public void AwayFromTheStonesTheMapIsAsItWas()
    {
        var bare = Bare(0);
        for (int k = 0; k < bare.cells.Length; k++) bare.cells[k] = (byte)(k * 37 % 256);
        var laid = GrassByStones.Laid(bare, Row());
        for (float x = -9f; x < 9f; x += 0.37f)
            foreach (float z in new[] { -7.1f, -1.3f, 1.9f, 6.4f })
                Assert.AreEqual(bare.Sampled(new Vector2(x, z)), laid.Sampled(new Vector2(x, z)), 0.13f);
        Assert.AreSame(bare, GrassByStones.Laid(bare, new List<GrassByStones.Stone>()));
    }
}

// The murmur of a bird mountain (BirdsMurmur): there all day and thin by night, gone within a few seconds of the hush, nothing while the shadow is over it, back slowly after.
using NUnit.Framework;
using UnityEngine;

public class BirdsMurmurTests
{
    static readonly ColonyHush Hush = new() { silent = 100.0, flat = 108.0, rises = 140.0 };

    [Test]
    public void TheHushTakesItAndTheBirdsBringItBack()
    {
        Assert.AreEqual(1f, BirdsMurmur.Voices(null, 0.0));
        Assert.AreEqual(1f, BirdsMurmur.Voices(Hush, 99.0));
        Assert.Less(BirdsMurmur.Voices(Hush, 103.3), 0.001f);
        Assert.AreEqual(0f, BirdsMurmur.Voices(Hush, 139.0));
        float was = 0f;
        for (double t = 140.0; t < 170.0; t += 1.0)
        {
            float now = BirdsMurmur.Voices(Hush, t);
            Assert.GreaterOrEqual(now, was);
            was = now;
        }
        Assert.AreEqual(1f, was, 1e-4f);
    }

    [Test]
    public void ByNightItIsThin()
    {
        Assert.AreEqual(BirdsMurmur.Loud, BirdsMurmur.Now(12f, null, 0.0, 0f), 1e-4f);
        Assert.Less(BirdsMurmur.Now(0f, null, 0.0, 0f), 0.2f * BirdsMurmur.Loud);
        Assert.Less(BirdsMurmur.Now(12f, null, 0.0, 1f), 0.5f * BirdsMurmur.Loud);
    }

    [Test]
    public void ItComesFromTheHill()
    {
        var roost = new Vector3(100f, 40f, 0f);
        var ear = new Vector3(800f, 2f, 0f);
        var from = BirdsMurmur.From(roost, ear);
        Assert.Less((from - roost).magnitude, 61f);
        Assert.Less((from - ear).magnitude, (roost - ear).magnitude);
    }
}

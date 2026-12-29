// The trees' trunks are solid (L15): a walker stepping at a trunk from every side stops at its round and its own room, short of the trunk's middle; one over the trunk's top, or under its foot, goes on; a dropped island's trunks are gone; and a crowd of trunks is pushed out of all at once.
using NUnit.Framework;
using UnityEngine;

public class SolidTrunksTests
{
    [SetUp]
    public void Fresh()
    {
        SolidTrunks.Clear();
        SolidTrunks.On = true;
    }

    static Vector3 Walk(Vector3 from, Vector3 way, float metres)
    {
        var at = from;
        for (float gone = 0f; gone < metres; gone += 0.05f) at = SolidTrunks.Out(at + way * 0.05f);
        return at;
    }

    [Test]
    public void AWalkerAtATrunkFromEverySideStopsShortOfItsMiddle()
    {
        var owner = new object();
        var foot = new Vector3(10f, 2f, -6f);
        SolidTrunks.Add(owner, 0, foot, foot + Vector3.up * 2.4f, 0.5f, "Timber");
        for (int i = 0; i < 16; i++)
        {
            float a = i * Mathf.PI / 8f;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var end = Walk(foot - way * 6f, way, 12f);
            var flat = new Vector2(end.x - foot.x, end.z - foot.z);
            Assert.GreaterOrEqual(flat.magnitude, 0.5f + SolidTrunks.Room - 1e-3f, "side " + i);
            Assert.Less(Vector2.Dot(flat, new Vector2(way.x, way.z)), 0.1f, "side " + i + ": never past it");
        }
    }

    [Test]
    public void PalmsTheStormFelledAreSolidAgainWhenAnEveningBeforeItIsOpened()
    {
        object island = new(), dropped = new();
        var foot = new Vector3(10f, 2f, -6f);
        SolidTrunks.Add(island, 0, foot, foot + Vector3.up * 2.4f, 0.5f, "Palm");
        SolidTrunks.Add(dropped, 0, foot + Vector3.right * 20f, foot + new Vector3(20f, 2.4f, 0f), 0.5f, "Palm");
        int stood = SolidTrunks.Count;
        SolidTrunks.Fell("Palm", _ => true);
        Assert.AreEqual(0, SolidTrunks.Count);
        Assert.AreEqual(foot, SolidTrunks.Out(foot));
        Assert.AreEqual(stood, SolidTrunks.StandAgain("Palm"));
        Assert.AreEqual(0, SolidTrunks.StandAgain("Palm"), "once and not twice");
        Assert.Greater((SolidTrunks.Out(foot + Vector3.right * 0.1f) - foot).magnitude, 0.5f);
        SolidTrunks.Drop(island, 0);
        SolidTrunks.Drop(dropped, 0);
        Assert.AreEqual(0, SolidTrunks.Count, "and they go with their island");
    }

    [Test]
    public void OverItsTopOrUnderItsFootAWalkerGoesOn()
    {
        var owner = new object();
        var foot = new Vector3(0f, 0f, 0f);
        SolidTrunks.Add(owner, 0, foot, foot + Vector3.up * 2.4f, 0.4f, "Palm");
        var over = Walk(new Vector3(-5f, 3f, 0f), Vector3.right, 10f);
        Assert.Greater(over.x, 4.9f);
        var under = Walk(new Vector3(-5f, -3f, 0f), Vector3.right, 10f);
        Assert.Greater(under.x, 4.9f);
        var off = Walk(new Vector3(-5f, 0f, 0f), Vector3.right, 10f);
        Assert.Less(off.x, 0f);
    }

    [Test]
    public void ADroppedIslandsTrunksAreGone()
    {
        var island = new object();
        SolidTrunks.Add(island, 1, Vector3.zero, Vector3.up * 2f, 0.3f, "Palm");
        SolidTrunks.Add(island, 2, new Vector3(3f, 0f, 0f), new Vector3(3f, 2f, 0f), 0.2f, "Screwpine");
        int both = SolidTrunks.Near(Vector3.zero, 5f);
        Assert.AreEqual(SolidTrunks.Count, both);
        SolidTrunks.Drop(island, 1);
        Assert.Greater(SolidTrunks.Near(Vector3.zero, 5f), 0);
        Assert.Less(SolidTrunks.Near(Vector3.zero, 5f), both);
        SolidTrunks.Drop(island, 2);
        Assert.AreEqual(0, SolidTrunks.Count);
        Assert.AreEqual(5f, Walk(new Vector3(-5f, 0f, 0f), Vector3.right, 10f).x, 0.06f);
    }

    [Test]
    public void ACrowdOfTrunksPushesAWalkerOutOfAll()
    {
        var owner = new object();
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.PI / 3f;
            var at = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 1.1f;
            SolidTrunks.Add(owner, 0, at, at + Vector3.up * 2.4f, 0.35f, "Spruce");
        }
        var end = Walk(new Vector3(-6f, 0f, 0.2f), Vector3.right, 12f);
        foreach (var r in SolidTrunks.Within(end, 3f))
            Assert.GreaterOrEqual(new Vector2(end.x - r.at.x, end.z - r.at.y).magnitude, r.radius + SolidTrunks.Room - 0.02f);
    }
}

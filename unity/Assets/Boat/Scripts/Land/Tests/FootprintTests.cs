using NUnit.Framework;
using UnityEngine;

// Footprints and wet sand (B94): a walker lays a print a stride apart, left and right in turn and either side of its way; none while it is lifted or after a jump across the beach; the sea takes a print and it is gone after the wash; prints age out after their life; the oldest go first past the most kept; wet sand dries back over its time; and the shader's sand is found on a low gentle beach, not on the grass above it or on a cliff.
public class FootprintTests
{
    static int Walk(FootprintTrail trail, Vector3 from, Vector3 way, float metres, System.Action<Vector3, Vector3, bool> each, float speed = 1.4f)
    {
        int n = 0;
        float dt = 1f / 60f;
        for (float d = 0f; d <= metres; d += speed * dt)
            if (trail.Step(from + way * d, dt, out var at, out var forward, out bool left))
            {
                n++;
                each?.Invoke(at, forward, left);
            }
        return n;
    }

    [Test]
    public void AWalkerLaysAPrintAStrideApartLeftAndRightInTurn()
    {
        var trail = new FootprintTrail();
        var prints = new System.Collections.Generic.List<(Vector3 at, bool left)>();
        int n = Walk(trail, new Vector3(5f, 0.6f, 3f), Vector3.forward, 10f, (at, forward, left) =>
        {
            Assert.AreEqual(1f, Vector3.Dot(forward, Vector3.forward), 1e-4f);
            prints.Add((at, left));
        });
        Assert.That(n, Is.InRange(13, 14), "about 10 m / 0.7 m");
        for (int i = 1; i < prints.Count; i++)
        {
            Assert.AreNotEqual(prints[i - 1].left, prints[i].left, "left and right in turn");
            Assert.AreEqual(FootprintTrail.Stride, prints[i].at.z - prints[i - 1].at.z, 0.02f);
            Assert.AreEqual(prints[i].left ? 5f - FootprintTrail.Apart : 5f + FootprintTrail.Apart, prints[i].at.x, 1e-4f, "each foot to its own side of the way");
        }
    }

    [Test]
    public void RunningStridesAreLonger()
    {
        int walked = Walk(new FootprintTrail(), Vector3.zero, Vector3.right, 20f, null, 1.4f);
        int ran = Walk(new FootprintTrail(), Vector3.zero, Vector3.right, 20f, null, 5f);
        Assert.Less(ran, walked);
        Assert.GreaterOrEqual(ran, Mathf.FloorToInt(20f / FootprintTrail.LongestStride) - 1);
    }

    [Test]
    public void NoPrintsWhileLiftedNorAcrossAJump()
    {
        var trail = new FootprintTrail();
        Assert.IsFalse(trail.Step(Vector3.zero, 0.02f, out _, out _, out _), "the first step only starts the trail");
        trail.Lift();
        Assert.IsFalse(trail.Step(Vector3.forward * 0.9f, 0.02f, out _, out _, out _), "set down again: starts again");
        Assert.IsFalse(trail.Step(Vector3.forward * 30f, 0.02f, out _, out _, out _), "carried 30 m in a frame: no line of prints across");
        Assert.IsTrue(trail.Step(Vector3.forward * 30.8f, 0.02f, out var at, out _, out _));
        Assert.AreEqual(30.7f, at.z, 0.02f);
    }

    static Footprint Print(float made, int walker = Footprints.Mine) => new() { at = Vector3.zero, forward = Vector3.forward, up = Vector3.up, made = made, walker = walker, sand = 1f };

    [Test]
    public void TheSeaTakesAPrintAndItIsGoneAfterTheWash()
    {
        var book = new FootprintBook { life = 300f, fades = 30f, washes = 1.2f };
        book.Add(Print(0f));
        book.Add(Print(0f, 3));
        Assert.AreEqual(1f, book.Shown(book.prints[0], 10f));
        book.Take(0, 10f);
        Assert.AreEqual(0.5f, book.Shown(book.prints[0], 10.6f), 1e-4f, "smoothed over the wash");
        Assert.AreEqual(0, book.Count(Footprints.Mine));
        Assert.AreEqual(1, book.Count(Footprints.Mine, true));
        Assert.AreEqual(0, book.Forget(11f));
        Assert.AreEqual(1, book.Forget(11.3f));
        Assert.AreEqual(1, book.prints.Count);
        Assert.AreEqual(3, book.prints[0].walker);
    }

    [Test]
    public void PrintsAgeOutAfterTheirLife()
    {
        var book = new FootprintBook { life = 300f, fades = 30f };
        book.Add(Print(0f));
        Assert.AreEqual(1f, book.Shown(book.prints[0], 299f));
        Assert.IsFalse(book.Changing(299f));
        Assert.AreEqual(0.5f, book.Shown(book.prints[0], 315f), 1e-4f);
        Assert.IsTrue(book.Changing(315f));
        Assert.AreEqual(0, book.Forget(329f));
        Assert.AreEqual(1, book.Forget(330f));
    }

    [Test]
    public void TheOldestGoFirstPastTheMostKept()
    {
        var book = new FootprintBook { most = 5 };
        for (int i = 0; i < 8; i++) book.Add(Print(i));
        Assert.AreEqual(5, book.prints.Count);
        Assert.AreEqual(3f, book.prints[0].made);
    }

    [Test]
    public void WetSandDriesBackOverItsTime()
    {
        Assert.AreEqual(1f, WetSand.Wetness(0f, 75f));
        Assert.That(WetSand.Wetness(15f, 75f), Is.InRange(0.6f, 0.8f));
        Assert.That(WetSand.Wetness(45f, 75f), Is.InRange(0.15f, 0.3f));
        Assert.AreEqual(0f, WetSand.Wetness(75f, 75f));
        Assert.AreEqual(0f, WetSand.Wetness(-1f, 75f), "unknown: not wet");
    }

    [Test]
    public void SandIsOnTheLowGentleBeachNotTheGrassOrACliff()
    {
        int sand = 0, grass = 0, cliff = 0, n = 0;
        for (int i = 0; i < 40; i++)
            for (int j = 0; j < 40; j++)
            {
                var q = new Vector2(i * 3.7f - 70f, j * 4.3f - 80f);
                n++;
                if (LandLook.SandAt(q, 0.5f, 0.98f) > 0.9f) sand++;
                if (LandLook.SandAt(q, 6f, 0.98f) < 0.1f) grass++;
                if (LandLook.SandAt(q, 5f, 0.3f) < 0.1f) cliff++;
            }
        Assert.AreEqual(n, sand, "half a metre up a flat beach is sand everywhere");
        Assert.AreEqual(n, grass, "6 m up gentle ground is grass everywhere");
        Assert.AreEqual(n, cliff, "steep ground 5 m up is rock everywhere");
    }
}

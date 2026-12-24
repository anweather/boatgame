// The plain shapes found in a mesh for its shade by lamplight (ShadeShapes, #1739): a jar is one round, a chest of boards one box, a table a top and its legs, a mast one long limb; floors, walls, mats and what is too small are left out.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ShadeShapesTests
{
    readonly List<Vector3> v = new();
    readonly List<int> t = new();

    [SetUp]
    public void Empty()
    {
        v.Clear();
        t.Clear();
    }

    void Box(Vector3 middle, Vector3 size, float turn = 0f)
    {
        int first = v.Count;
        var by = Quaternion.Euler(0f, turn, 0f);
        for (int i = 0; i < 8; i++) v.Add(middle + by * new Vector3(((i & 1) - 0.5f) * size.x, ((i >> 1 & 1) - 0.5f) * size.y, ((i >> 2) - 0.5f) * size.z));
        foreach (int i in new[] { 0, 1, 3, 0, 3, 2, 4, 5, 7, 4, 7, 6, 0, 1, 5, 0, 5, 4, 2, 3, 7, 2, 7, 6, 0, 2, 6, 0, 6, 4, 1, 3, 7, 1, 7, 5 }) t.Add(first + i);
    }

    void Turned(Vector3 foot, float round, float high)
    {
        int first = v.Count;
        const int sides = 12;
        for (int i = 0; i < sides; i++)
            for (int up = 0; up < 2; up++) v.Add(foot + new Vector3(Mathf.Cos(i * Mathf.PI / 6f) * round, up * high, Mathf.Sin(i * Mathf.PI / 6f) * round));
        for (int i = 0; i < sides; i++)
        {
            int a = first + 2 * i, b = first + 2 * ((i + 1) % sides);
            foreach (int k in new[] { a, b, b + 1, a, b + 1, a + 1 }) t.Add(k);
        }
    }

    List<ShadeShape> Found => ShadeShapes.Of(new[] { ((IReadOnlyList<Vector3>)v, (IReadOnlyList<int>)t) }, null);

    [Test]
    public void AJarIsOneRound()
    {
        Turned(new Vector3(5f, 1f, 5f), 0.2f, 0.6f);
        var s = Found.Single();
        Assert.That(s.Box, Is.False);
        Assert.That(s.a.w, Is.InRange(0.15f, 0.2f), "a little within the jar");
        Assert.That(s.a.y, Is.EqualTo(1f).Within(0.01f), "from its foot");
    }

    [Test]
    public void AChestOfBoardsIsOneBoxAsItIsTurned()
    {
        var at = new Vector3(2f, 0.25f, 1f);
        var by = Quaternion.Euler(0f, 30f, 0f);
        for (int i = -1; i <= 1; i += 2)
        {
            Box(at + by * new Vector3(i * 0.38f, 0f, 0f), new Vector3(0.04f, 0.5f, 0.44f), 30f);
            Box(at + by * new Vector3(0f, 0f, i * 0.2f), new Vector3(0.8f, 0.5f, 0.04f), 30f);
            Box(at + Vector3.up * i * 0.23f, new Vector3(0.8f, 0.05f, 0.44f), 30f);
        }
        var s = Found.Single();
        Assert.That(s.Box, Is.True);
        Assert.That(new[] { s.a.w, s.b.w, s.c.w }.OrderByDescending(x => x).First(), Is.EqualTo(0.36f).Within(0.03f));
        Assert.That(s.Lowest, Is.EqualTo(0.025f).Within(0.02f));
    }

    [Test]
    public void ATableIsItsTopAndItsLegs()
    {
        for (int i = 0; i < 4; i++) Box(new Vector3(-0.3f + 0.2f * i, 0.72f, 0f), new Vector3(0.2f, 0.05f, 1.6f));
        foreach (float x in new[] { -0.35f, 0.35f })
            foreach (float z in new[] { -0.7f, 0.7f }) Box(new Vector3(x, 0.345f, z), new Vector3(0.06f, 0.69f, 0.06f));
        var found = Found;
        Assert.That(found.Count(s => s.Box), Is.EqualTo(1), "one top of four boards");
        Assert.That(found.Count(s => !s.Box), Is.EqualTo(4));
    }

    [Test]
    public void AMastIsOneLongLimb()
    {
        Turned(Vector3.zero, 0.3f, 18f);
        Assert.That(Found.Single().Round, Is.EqualTo(9f).Within(0.3f));
    }

    [Test]
    public void FloorsWallsAndMatsThrowNone()
    {
        for (int i = 0; i < 16; i++) Box(new Vector3(-1.5f + 0.2f * i, 0f, 0f), new Vector3(0.19f, 0.06f, 2.2f));
        Box(new Vector3(0f, 1.2f, 3f), new Vector3(1f, 2f, 0.1f));
        Box(new Vector3(0f, 0.05f, 0f), new Vector3(1f, 0.02f, 0.7f));
        Box(new Vector3(0.5f, 0.1f, 0f), new Vector3(0.08f, 0.06f, 0.08f));
        Assert.That(Found, Is.Empty);
    }

    [Test]
    public void OnlyWhatStandsNearALampIsLookedAt()
    {
        Turned(new Vector3(1f, 0f, 0f), 0.2f, 0.6f);
        Turned(new Vector3(60f, 0f, 0f), 0.2f, 0.6f);
        Assert.That(ShadeShapes.Of(new[] { ((IReadOnlyList<Vector3>)v, (IReadOnlyList<int>)t) }, new[] { new Vector3(0f, 2f, 0f) }).Single().Middle.x, Is.EqualTo(1f).Within(0.01f));
    }
}

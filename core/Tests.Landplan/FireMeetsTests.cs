// What a light that stands still meets first (614): the near side of a box and never its back or what stands behind it, the back of an open leaf too, what is thinner than a dot, what crosses from one side of the light to the next in both, and nothing past its reach; and which of its six sides a picture can read: only those before the eye when it stands in the light, all of them when the light is in the picture, and never one left out that a dot in the picture lies toward.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FireMeetsTests
{
    static readonly int[] Sides = { 0, 1, 3, 0, 3, 2, 4, 6, 7, 4, 7, 5, 0, 4, 5, 0, 5, 1, 2, 3, 7, 2, 7, 6, 0, 2, 6, 0, 6, 4, 1, 5, 7, 1, 7, 3 };

    static ShadeCells.Skin Box(Vector3 middle, Vector3 size)
    {
        var at = Enumerable.Range(0, 8).Select(k => middle + Vector3.Scale(size, new Vector3((k & 4) == 0 ? -0.5f : 0.5f, (k & 2) == 0 ? -0.5f : 0.5f, (k & 1) == 0 ? -0.5f : 0.5f))).ToList();
        var tris = new List<int>();
        for (int t = 0; t < Sides.Length; t += 3)
        {
            Vector3 a = at[Sides[t]], b = at[Sides[t + 1]], c = at[Sides[t + 2]];
            bool outward = Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) / 3f - middle) > 0f;
            tris.AddRange(outward ? new[] { Sides[t], Sides[t + 1], Sides[t + 2] } : new[] { Sides[t], Sides[t + 2], Sides[t + 1] });
        }
        return new ShadeCells.Skin(at, tris, false);
    }

    static List<FireMeets.Piece> First(float reach, params ShadeCells.Skin[] skins) => FireMeets.First(ShadeCells.Whole(new ShadeCells(skins).cells), Vector3.zero, reach);

    static int Triangles(IEnumerable<FireMeets.Piece> pieces) => pieces.Sum(p => p.tris.Length / 3);

    [Test]
    public void OfABoxOnlyTheSideTowardTheFire()
    {
        var pieces = First(18f, Box(new Vector3(5f, 0f, 0f), Vector3.one));
        Assert.AreEqual(2, Triangles(pieces));
        Assert.IsTrue(pieces.All(p => p.side == 0));
        Assert.IsTrue(pieces.SelectMany(p => p.at).All(q => Mathf.Abs(q.x - 4.5f) < 1e-4f));
    }

    [Test]
    public void WhatStandsBehindAWallIsNotMetAndWhatStandsBesideItIs()
    {
        var wall = Box(new Vector3(4f, 0f, 0f), new Vector3(0.2f, 3f, 3f));
        Assert.AreEqual(2, Triangles(First(18f, wall, Box(new Vector3(8f, 0f, 0f), Vector3.one))));
        Assert.Greater(Triangles(First(18f, wall, Box(new Vector3(8f, 0f, 5f), Vector3.one))), 2);
    }

    [Test]
    public void ALeafIsMetFromBothSidesAndSoIsATwigThinnerThanADot()
    {
        foreach (float turn in new[] { 1f, -1f })
        {
            var leaf = new ShadeCells.Skin(new[] { new Vector3(0f, -0.1f, 6f), new Vector3(0.1f * turn, 0.1f, 6f), new Vector3(-0.1f * turn, 0.1f, 6f) }, new[] { 0, 1, 2 }, false);
            Assert.AreEqual(1, Triangles(First(18f, leaf)));
        }
        Assert.GreaterOrEqual(Triangles(First(18f, Box(new Vector3(10f, 0.013f, 0.007f), new Vector3(0.002f, 0.002f, 0.5f)))), 2);
    }

    [Test]
    public void WhatCrossesFromOneSideToTheNextIsInBothAndPastTheReachNothingIs()
    {
        var pieces = First(18f, Box(new Vector3(5f, 0f, 5f), new Vector3(3f, 1f, 3f)));
        CollectionAssert.AreEquivalent(new[] { 0, 4 }, pieces.Select(p => p.side).Distinct());
        Assert.AreEqual(0, First(18f, Box(new Vector3(25f, 0f, 0f), Vector3.one)).Count);
    }

    [Test]
    public void EveryDotOfThePictureFindsTheSideItLiesToward()
    {
        var by = new System.Random(614);
        float In(float from, float to) => from + (float)by.NextDouble() * (to - from);
        int left = 0;
        for (int n = 0; n < 400; n++)
        {
            var eye = new Vector3(In(-25f, 25f), In(-1f, 6f), In(-25f, 25f));
            var way = Quaternion.Euler(In(-40f, 40f), In(0f, 360f), 0f);
            Vector3 Ray(float x, float y) => way * new Vector3(x * 1.03f, y * 0.58f, 1f);
            int seen = SidesInPicture.Seen(Vector3.zero, 18f, eye, Ray(-1f, -1f), Ray(1f, -1f), Ray(1f, 1f), Ray(-1f, 1f));
            for (int side = 0; side < FireMeets.Sides; side++) left += 1 - (seen >> side & 1);
            for (int d = 0; d < 200; d++)
            {
                var p = eye + Ray(In(-1f, 1f), In(-1f, 1f)) * In(0.1f, 40f);
                if (p.magnitude > 18f) continue;
                int side = Enumerable.Range(0, FireMeets.Sides).OrderByDescending(s => Vector3.Dot(FireMeets.Ahead[s], p)).First();
                Assert.AreEqual(1, seen >> side & 1, $"side {side} from {eye}");
            }
        }
        Assert.Greater(left, 400, "some sides are left out");
    }

    [Test]
    public void StandingInTheFiresLightWithItBehindOneReadsTheSidesAhead()
    {
        int seen = SidesInPicture.Seen(Vector3.zero, 18f, new Vector3(4f, 0f, 0f), new Vector3(1f, -0.4f, -0.6f), new Vector3(1f, -0.4f, 0.6f), new Vector3(1f, 0.4f, 0.6f), new Vector3(1f, 0.4f, -0.6f));
        Assert.AreEqual(1, seen);
        Assert.AreEqual(SidesInPicture.All, SidesInPicture.Seen(Vector3.zero, 18f, new Vector3(-9f, 0f, 0f), new Vector3(1f, -0.4f, -0.6f), new Vector3(1f, -0.4f, 0.6f), new Vector3(1f, 0.4f, 0.6f), new Vector3(1f, 0.4f, -0.6f)));
    }
}

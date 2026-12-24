// The rocks and path stones in squares, fewer of them from farther off (#1647): the nearest shape of all the squares holds every triangle once, each farther one only what is still wide enough, a stone always whole; and a square holds its shape a little past the line it changed at.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class LandLevelsTests
{
    static void Stone(List<Vector3> at, List<int> tris, Vector3 middle, float wide)
    {
        var top = middle + Vector3.up * wide;
        for (int k = 0; k < 4; k++)
        {
            float a = Mathf.PI * 0.5f * k, b = Mathf.PI * 0.5f * (k + 1);
            foreach (var p in new[] { top, middle + new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)) * wide * 0.5f, middle + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * wide * 0.5f })
            {
                tris.Add(at.Count);
                at.Add(p);
            }
        }
    }

    [Test]
    public void EveryStoneIsWholeInOneSquareAndTheSmallGoFirst()
    {
        var at = new List<Vector3>();
        var tris = new List<int>();
        var widths = new List<float>();
        for (int k = 0; k < 120; k++)
        {
            widths.Add(0.1f + 1.4f * Seeded.Unit(k, 1));
            Stone(at, tris, new Vector3(10f * (k % 12) - 55f, 0f, 10f * (k / 12) - 47f), widths[k]);
        }
        var from = new[] { 100f, 300f };
        var least = new[] { 0.5f, 1f };
        var squares = LandLevels.BySize(at, tris, 32f, from, least);
        Assert.Greater(squares.Count, 4);
        for (int l = 0; l < 3; l++)
        {
            float kept = l == 0 ? 0f : least[l - 1];
            Assert.AreEqual(4 * widths.Count(w => w >= kept), squares.Sum(s => s.Triangles(l)), "whole stones only, each once");
        }
        foreach (var s in squares)
            foreach (int v in s.levels[0].corners)
                Assert.IsTrue(at[v].x >= s.lo.x && at[v].x <= s.hi.x && at[v].y <= s.hi.y && at[v].z >= s.lo.z && at[v].z <= s.hi.z);
    }

    [Test]
    public void AShapeIsHeldPastItsLine()
    {
        var one = new LandLevels(new[] { 100f, 300f });
        Assert.AreEqual(0, one.At(99f, 0));
        Assert.AreEqual(1, one.At(101f, 0));
        Assert.AreEqual(1, one.At(95f, 1), "still the farther shape a step back over the line");
        Assert.AreEqual(0, one.At(89f, 1));
        Assert.AreEqual(2, one.At(5000f, 0));
    }
}

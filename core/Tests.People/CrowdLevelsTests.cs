using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// Who of a crowd is drawn as what, asked at every frame by lists that are kept (CrowdLevels): the same answer as a fresh sort of all of them, whoever walks past whom, and nothing made once the crowd is known.
public class CrowdLevelsTests
{
    static List<CrowdLevel> Fresh(IReadOnlyList<float> metres, bool low)
    {
        var order = Enumerable.Range(0, metres.Count).OrderBy(i => metres[i]).ThenBy(i => i).ToArray();
        var levels = new CrowdLevel[metres.Count];
        for (int k = 0; k < order.Length; k++)
        {
            float m = metres[order[k]];
            levels[order[k]] = m > CrowdCost.Shown ? CrowdLevel.None : m <= (low ? CrowdCost.LowNear : CrowdCost.Near) && k < (low ? CrowdCost.LowMostWhole : CrowdCost.MostWhole) ? CrowdLevel.Whole : m <= CrowdCost.Baked || k < CrowdCost.MostFarOff ? CrowdLevel.Baked : CrowdLevel.Plain;
        }
        return levels.ToList();
    }

    static void At(List<float> metres, int many, int frame)
    {
        metres.Clear();
        for (int i = 0; i < many; i++) metres.Add(i % 17 == 3 ? float.PositiveInfinity : i % 11 == 5 ? 9f : 80f + 90f * MathF.Sin(i * 1.7f + frame * 0.013f * (1 + i % 5)));
    }

    [Test]
    public void AKeptCrowdIsDrawnAsAFreshlySortedOne([Values(0, 1, 24, 180)] int many, [Values] bool low)
    {
        var kept = new CrowdLevels();
        var metres = new List<float>();
        for (int frame = 0; frame < 600; frame++)
        {
            At(metres, frame % 200 == 199 ? many / 2 : many, frame);
            CollectionAssert.AreEqual(Fresh(metres, low), kept.Of(metres, low), $"frame {frame}");
        }
    }

    [Test]
    public void AKnownCrowdMakesNothing()
    {
        var kept = new CrowdLevels();
        var metres = new List<float>();
        for (int frame = 0; frame < 50; frame++)
        {
            At(metres, 24, frame);
            kept.Of(metres);
        }
        long was = GC.GetAllocatedBytesForCurrentThread();
        for (int frame = 50; frame < 650; frame++)
        {
            At(metres, 24, frame);
            kept.Of(metres);
        }
        Assert.That(GC.GetAllocatedBytesForCurrentThread() - was, Is.LessThan(600));
    }
}

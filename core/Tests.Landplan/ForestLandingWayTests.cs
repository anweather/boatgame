// The way by sea to the forest island's landing (the tall land's Approach): from whichever side a boat comes it is led round the island in deep water, never back on itself, and in by the cove's mouth to the landing.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class ForestLandingWayTests
{
    [Test]
    public void FromEverySideTheWayRoundsTheIslandInDeepWaterToTheLanding()
    {
        var island = IslandPlan.Forest(1);
        var t = island.tall;
        for (float a = 0f; a < 360f; a += 20f)
        {
            var from = island.centre + new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad)) * (island.half + 300f);
            var way = t.Approach(from);
            Assert.AreEqual(t.landingWater, way[way.Count - 1], "ends at the landing");
            Assert.AreEqual(t.Mouth, way[way.Count - 2], "comes in by the cove's mouth");
            var marks = new List<Vector2> { from };
            marks.AddRange(way);
            float sailed = 0f;
            for (int i = 0; i + 2 < marks.Count; i++)
            {
                float run = (marks[i + 1] - marks[i]).magnitude;
                sailed += run;
                for (float d = 0f; d <= run; d += 10f)
                    Assert.Less(t.Shape(Vector2.Lerp(marks[i], marks[i + 1], d / run), out _, out _, out _), -5f, $"from {a} degrees: aground {d:0} m along leg {i}");
            }
            Assert.Less(sailed, (from - t.Mouth).magnitude * 2f + 400f, $"from {a} degrees: led the long way round");
        }
    }
}

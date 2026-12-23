// The player on foot and the people of a village (SolidFolk): from any side and at any pace no step ends in anybody, a step past somebody slides round them, one away is left as it was, and with nobody there it is the same to the bit.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class SolidFolkTests
{
    [TearDown]
    public void Left() => SolidFolk.Forget();

    [Test]
    public void NoWalkEndsInAnybodyAndMostGetPast([Values(1.4f, 3f, 6f)] float pace)
    {
        int past = 0, all = 0;
        for (int k = 0; k < 200; k++)
        {
            SolidFolk.Forget();
            var body = new Vector3(0f, 1f, 0f);
            SolidFolk.Stand(this, new List<Vector3> { body });
            float aim = Mathf.Lerp(-0.6f, 0.6f, k / 199f);
            var at = new Vector3(aim, 1f, -3f);
            var step = new Vector3(0f, 0f, pace / 30f);
            for (int n = 0; n < 6f / pace * 30f * 1.5f; n++)
            {
                at += SolidFolk.Step(at, step);
                Assert.GreaterOrEqual(new Vector2(at.x, at.z).magnitude, SolidFolk.Round - 0.02f, $"aimed {aim:0.00} beside them");
            }
            all++;
            if (at.z > 0.5f) past++;
        }
        Assert.AreEqual(all, past, "they slide round and go on");
    }

    [Test]
    public void AStepAwayOrWithNobodyThereIsLeftAsItWas()
    {
        var step = new Vector3(0.05f, 0.01f, 0.02f);
        Assert.AreEqual(step, SolidFolk.Step(Vector3.zero, step));
        SolidFolk.Stand(this, new List<Vector3> { new(-0.2f, 0f, 0f), new(8f, 0f, 0f), new(0.3f, 4f, 0f) });
        Assert.AreEqual(step, SolidFolk.Step(Vector3.zero, step), "away from one too near, one far, one on another floor");
    }
}

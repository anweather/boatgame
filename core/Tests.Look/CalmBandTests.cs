using System;
using NUnit.Framework;
using UnityEngine;

// A square of plants that lies still between two of its lines is left as it is (CalmBand): the levels it keeps are the ones it would have been given, on a walk past every line and back, whatever its lines are.
public class CalmBandTests
{
    [TestCase(110f, 24f, 90f, 60f), TestCase(900f, 180f, 600f, 60f), TestCase(300f, 90f, 90f, 33f), TestCase(50f, 180f, 220f, 60f)]
    public void LeftAloneItIsDrawnAsItWouldHaveBeen(float far, float wholeTo, float lowTo, float shadeTo)
    {
        const float Step = 1f / 60f;
        float shown = 0f, whole = 0f, distant = 0f, a = 0f, b = 0f, c = 0f;
        bool shades = false;
        var calm = default(CalmBand);
        int left = 0, all = 0;
        for (float t = 0f; t < 400f; t += Step, all++)
        {
            float away = Mathf.Abs(1000f - t * 5f);
            (a, b, c) = (TreeLevels.Within(a, away, far, Step), TreeLevels.Within(b, away, wholeTo, Step), TreeLevels.Beyond(c, away, lowTo, Step));
            if (calm.Holds(away)) left++;
            else
            {
                (shown, whole, distant) = (TreeLevels.Within(shown, away, far, Step), TreeLevels.Within(whole, away, wholeTo, Step), TreeLevels.Beyond(distant, away, lowTo, Step));
                shades = away < shadeTo;
                calm = CalmBand.Of(away, (shown, far), (whole, wholeTo), (distant, lowTo), shadeTo);
            }
            Assert.AreEqual((a, b, c, away < shadeTo), (shown, whole, distant, shades), $"{away} m");
        }
        Assert.Greater(left, all * 0.97, "most of the time nothing is worked out");
    }

    [Test]
    public void AStandStillInTheMidstOfAChangeIsNotCalm()
    {
        Assert.IsFalse(CalmBand.Of(200f, (1f, 110f), (0f, 24f), (1f, 90f), 60f).Holds(200f), "its share has not gone yet");
        Assert.IsTrue(CalmBand.Of(200f, (0f, 110f), (0f, 24f), (1f, 90f), 60f).Holds(200f));
    }

    [Test]
    public void ANewSquareIsNeverCalm()
    {
        Assert.IsFalse(default(CalmBand).Holds(0f));
        Assert.IsFalse(default(CalmBand).Holds(100f));
    }
}

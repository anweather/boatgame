using NUnit.Framework;
using UnityEngine;

// Which squares of plants are drawn is settled anew only when it must be (SquaresTaken): a view that rocks a little has them made again once a second at most, no square in the picture is ever missing, and what is left behind is let go within a second.
public sealed class SquaresTakenTests
{
    const float Half = 0.8f;
    const int Squares = 720;

    static Vector3 Way(float turn) => new Vector3(Mathf.Sin(turn), 0f, Mathf.Cos(turn));

    static (int anew, int most) Seen(System.Func<float, float> turns, float seconds)
    {
        const float Step = 1f / 100f;
        var rule = new SquaresTaken();
        var drawn = new bool[Squares];
        int anew = 0, most = 0;
        for (float t = 0f; t < seconds; t += Step)
        {
            float turn = turns(t);
            Vector3 ahead = Way(turn), left = Way(turn - Half + Mathf.PI / 2f), right = Way(turn + Half - Mathf.PI / 2f);
            Vector3 wideLeft = SquaresTaken.Wider(left, ahead), wideRight = SquaresTaken.Wider(right, ahead);
            bool In(Vector3 p) => Vector3.Dot(left, p) >= 0f && Vector3.Dot(right, p) >= 0f;
            bool Near(Vector3 p) => Vector3.Dot(wideLeft, p) >= 0f && Vector3.Dot(wideRight, p) >= 0f;
            rule.Begin();
            for (int k = 0; k < Squares; k++) rule.Look(drawn[k], In(Way(k * 2f * Mathf.PI / Squares)), Near(Way(k * 2f * Mathf.PI / Squares)));
            if (rule.Anew(Step))
            {
                anew++;
                for (int k = 0; k < Squares; k++) drawn[k] = Near(Way(k * 2f * Mathf.PI / Squares));
            }
            int all = 0;
            for (int k = 0; k < Squares; k++)
            {
                if (In(Way(k * 2f * Mathf.PI / Squares))) Assert.IsTrue(drawn[k], $"at {t} s");
                if (drawn[k]) all++;
            }
            most = Mathf.Max(most, all);
        }
        return (anew, most);
    }

    [Test]
    public void ABoatThatRocksMakesThemOnceASecondAtMost() => Assert.LessOrEqual(Seen(t => 0.04f * Mathf.Sin(t * 2f), 20f).anew, 20, "of two thousand pictures");

    [Test]
    public void AHeadThatTurnsMakesThemAFewTimesASecond()
    {
        var (anew, most) = Seen(t => t, 10f);
        Assert.Less(anew, 150, "of a thousand pictures");
        Assert.Less(most, Squares * (2f * Half + 0.5f) / (2f * Mathf.PI));
    }

    [Test]
    public void WhatIsLeftBehindIsLetGo()
    {
        var rule = new SquaresTaken();
        int waited = 0;
        for (; waited < 200; waited++)
        {
            rule.Begin();
            rule.Look(true, false, false);
            if (rule.Anew(0.01f)) break;
        }
        Assert.That(waited * 0.01f, Is.EqualTo(SquaresTaken.LetsGoAfter).Within(0.03f));
    }
}

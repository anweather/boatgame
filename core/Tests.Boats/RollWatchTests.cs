// The roll gauge's minute (RollWatch, B338; #1409): a boat heeled 25 degrees for a minute and then 4 degrees for a minute and a second reads 4 as the most of her last minute, at the game's 0.02 s step whose seconds do not end on a step, so the gauge's minute is sixty seconds and its warnings are not a second old for every minute.
using NUnit.Framework;
using UnityEngine;

public class RollWatchTests
{
    [Test]
    public void TheLastMinuteIsSixtySecondsAtAStepThatDoesNotDivideASecond()
    {
        var watch = new RollWatch();
        var bilge = new Bilge(BoatDesign.Ship, BoatFireTests.WaterOf(BoatDesign.Ship));
        var body = new CoreBody();
        const float dt = 0.02f;
        void Heel(float degrees, float seconds)
        {
            body.rotation = Quaternion.Euler(0f, 0f, degrees);
            for (int s = 0; s < Mathf.RoundToInt(seconds / dt); s++) watch.Step(body, bilge, dt);
        }
        Heel(25f, 60f);
        Heel(4f, 61f);
        Assert.AreEqual(4f, watch.RollMost, 0.01f, "the most of the last minute");
        Assert.AreEqual(25f, watch.RollMostBefore, 0.01f, "the minute before still holds the heel");
    }
}

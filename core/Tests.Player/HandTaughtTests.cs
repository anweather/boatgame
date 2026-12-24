// When the ring stops showing that a mouse button is a hand (HandTaught).
using NUnit.Framework;
using UnityEngine;

public class HandTaughtTests
{
    [Test]
    public void APressLetGoAtOnceTeachesNothingAndAFewStepsDo()
    {
        var hand = new HandTaught();
        for (int press = 0; press < 5; press++)
        {
            hand.Step(true, new Vector3(press * 10f, 0f, 0f));
            hand.Step(false, new Vector3(press * 10f, 0f, 0f));
        }
        Assert.IsFalse(hand.Knows, "walking empty-handed between two presses counted");
        for (float x = 0f; x < HandTaught.CarriedFar - 0.3f; x += 0.2f) hand.Step(true, new Vector3(x, 0f, 0f));
        Assert.IsFalse(hand.Knows);
        for (float x = 2f; x < 4.1f; x += 0.2f) hand.Step(true, new Vector3(x, 0f, 0f));
        Assert.IsTrue(hand.Knows);
        hand.Step(false, Vector3.zero);
        Assert.IsTrue(hand.Knows);
    }
}

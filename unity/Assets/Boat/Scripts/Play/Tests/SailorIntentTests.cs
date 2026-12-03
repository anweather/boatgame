// The player's intent as data (B170, SailorIntent, ScriptedIntent, MenuGate): a test's hold, look and keys laid over the devices' as Sailor.Update did before (the take first, then the hands and the look), a jump and the rest key taken once, and the menu stilling the hands and feet.
using NUnit.Framework;
using UnityEngine;

public class SailorIntentTests
{
    static SailorIntent Devices() => new SailorIntent { move = new Vector2(0.3f, 0.4f), look = new Vector2(2f, -1f), left = false, right = true, runHeld = false };

    [Test]
    public void NothingScriptedLeavesTheDevicesAlone()
    {
        var s = new ScriptedIntent();
        var i = s.Hands(s.Take(Devices()), false);
        Assert.AreEqual(Devices().move, i.move);
        Assert.AreEqual(Devices().look, i.look);
        Assert.IsTrue(i.right);
        Assert.IsFalse(i.left);
        Assert.IsFalse(i.take.HasValue);
        Assert.IsFalse(i.lookAtSet);
    }

    [Test]
    public void TakingHoldPushesTheMoveKeysAndClearsALookLeftOver()
    {
        var s = new ScriptedIntent();
        s.LookAt(() => Vector3.one, false);
        s.TakeHold(Grip.Tiller, new Vector2(1f, 0f));
        Assert.AreEqual(0, s.hold);
        Assert.IsNull(s.look);
        var i = s.Hands(s.Take(Devices()), true);
        Assert.AreEqual(Grip.Tiller, i.take);
        Assert.IsTrue(i.left);
        Assert.AreEqual(new Vector2(1f, 0f), i.move);
        Assert.AreEqual(Devices().look, i.look);
    }

    [Test]
    public void LookingWithOpenHandsStillsEverythingElse()
    {
        var s = new ScriptedIntent();
        s.LookAt(() => new Vector3(1f, 2f, 3f), false);
        var i = s.Hands(s.Take(Devices()), false);
        Assert.IsFalse(i.left);
        Assert.IsFalse(i.right);
        Assert.AreEqual(Vector2.zero, i.look);
        Assert.AreEqual(Vector2.zero, i.move);
        Assert.IsTrue(i.lookAtSet);
        Assert.AreEqual(new Vector3(1f, 2f, 3f), i.lookAt);
    }

    [Test]
    public void LookAndHoldClosesTheRightHandOnlyOnceTheLeftHolds()
    {
        var s = new ScriptedIntent();
        s.LookAt(() => Vector3.zero, true);
        Assert.IsFalse(s.Hands(s.Take(Devices()), false).right);
        Assert.IsTrue(s.Hands(s.Take(Devices()), true).right);
        Assert.IsTrue(s.Hands(s.Take(Devices()), true).left);
    }

    [Test]
    public void TheHandsAsAsked()
    {
        var s = new ScriptedIntent();
        foreach (var (l, r) in new[] { (true, true), (true, false), (false, true), (false, false) })
        {
            s.HandsClosed(l, r);
            var i = s.Hands(s.Take(Devices()), false);
            Assert.AreEqual(l, i.left, $"{l} {r}");
            Assert.AreEqual(r, i.right, $"{l} {r}");
        }
    }

    [Test]
    public void HaulingPushesForwardWithBothHands()
    {
        var s = new ScriptedIntent();
        s.Haul(true);
        var i = s.Hands(s.Take(Devices()), false);
        Assert.IsTrue(i.left && i.right);
        Assert.AreEqual(new Vector2(0f, 1f), i.move);
        s.Haul(false);
        i = s.Hands(s.Take(Devices()), false);
        Assert.IsTrue(i.left);
        Assert.IsFalse(i.right);
        Assert.AreEqual(Vector2.zero, i.move);
    }

    [Test]
    public void AJumpAndTheRestKeyAreTakenOnce()
    {
        var s = new ScriptedIntent { jump = true, rest = true, run = true };
        var first = s.Take(Devices());
        var second = s.Take(Devices());
        Assert.IsTrue(first.jump && first.rest && first.runHeld);
        Assert.IsFalse(second.jump || second.rest);
        Assert.IsTrue(second.runHeld);
    }

    [Test]
    public void TheMenuStillsHandsAndFeet()
    {
        var i = Devices();
        i.jump = i.rest = i.left = true;
        i.jumpHeld = i.restHeld = true;
        i.runHeld = true;
        var gated = MenuGate.Gate(i, true);
        Assert.AreEqual(Vector2.zero, gated.move);
        Assert.AreEqual(Vector2.zero, gated.look);
        Assert.IsFalse(gated.left || gated.right || gated.jump || gated.rest || gated.jumpHeld || gated.restHeld);
        Assert.IsTrue(gated.runHeld);
        Assert.AreEqual(i.move, MenuGate.Gate(i, false).move);
    }
}

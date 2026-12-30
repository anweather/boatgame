using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A crewmate's hand on a knocked-down sailor (D24, B296): the reach along the look meets the lying body or not, the nearest of several taken, only a free empty hand of a helper who is up helps, the help heard only while it keeps arriving; and the knock's own rules: a longer knock, a second knock while down, down in the water beside a boat or alone, the lightning's charge gated with it.
public class HelpUpTests
{
    const float Reach = 2f;
    const float Dt = 1f / 60f;

    static readonly HelpUp.Lying OnDeck = HelpUp.Body(new Vector3(0f, 0.4f, 1.5f), 90f);

    [Test]
    public void TheBodyLiesItsLengthAlongItsWay()
    {
        Assert.AreEqual(HelpUp.BodyLong, Vector3.Distance(OnDeck.head, OnDeck.feet), 1e-4f);
        Assert.AreEqual(OnDeck.head.x + HelpUp.BodyLong, OnDeck.feet.x, 1e-4f, "lying with its way to the east, the feet lie east of the head");
        Assert.AreEqual(OnDeck.head.y, OnDeck.feet.y, 1e-4f);
    }

    [Test]
    public void AReachAlongTheLookMeetsTheLyingBodyOrNot()
    {
        var eyes = new Vector3(0.8f, 1.6f, 0f);
        Assert.IsTrue(HelpUp.Reaches(eyes, OnDeck.head + Vector3.right * 0.8f - eyes, Reach, OnDeck), "looking down at its middle, within reach");
        Assert.IsFalse(HelpUp.Reaches(eyes, Vector3.forward, Reach, OnDeck), "looking out over it");
        Assert.IsFalse(HelpUp.Reaches(eyes, Vector3.back, Reach, OnDeck), "looking away");
        var far = new Vector3(0.8f, 1.6f, -3f);
        Assert.IsFalse(HelpUp.Reaches(far, OnDeck.head + Vector3.right * 0.8f - far, Reach, OnDeck), "looking at it from beyond the arm's reach");
        Assert.IsTrue(HelpUp.Reaches(far, OnDeck.head + Vector3.right * 0.8f - far, 5f, OnDeck), "the same look with a longer reach");
    }

    [Test]
    public void OfSeveralDownTheNearestAlongTheLookIsTaken()
    {
        var eyes = new Vector3(0f, 1.6f, 0f);
        var look = new Vector3(0f, -0.6f, 1f);
        var downed = new List<HelpUp.Lying>
        {
            HelpUp.Body(new Vector3(-0.8f, 0.3f, 1.8f), 90f),
            HelpUp.Body(new Vector3(-0.8f, 0.6f, 1.0f), 90f),
            HelpUp.Body(new Vector3(5f, 0.3f, 5f), 0f),
        };
        Assert.AreEqual(1, HelpUp.Pick(eyes, look, Reach, downed), "the nearer of the two the look crosses");
        downed.RemoveAt(1);
        Assert.AreEqual(0, HelpUp.Pick(eyes, look, Reach, downed));
        Assert.AreEqual(-1, HelpUp.Pick(eyes, Vector3.up, Reach, downed), "looking at the sky, no one");
        Assert.AreEqual(-1, HelpUp.Pick(eyes, look, Reach, new List<HelpUp.Lying>()));
    }

    [Test]
    public void OnlyAFreeEmptyHandOfAHelperWhoIsUpHelps()
    {
        Assert.IsTrue(HelpUp.HandFree(true, true, false));
        Assert.IsFalse(HelpUp.HandFree(false, true, false), "the hand not closed");
        Assert.IsFalse(HelpUp.HandFree(true, false, false), "the hand holds something");
        Assert.IsFalse(HelpUp.HandFree(true, true, true), "the helper is down too");
    }

    [Test]
    public void AHelperOnItsFeetAshoreHelpsAsOneOnADeckDoes()
    {
        Assert.IsTrue(HelpUp.HelperStands(false, false, false), "standing on the beach, the dock or the village's ground");
        Assert.IsFalse(HelpUp.HelperStands(true, false, false), "swimming: a hand in the water pulls aboard, never helps up");
        Assert.IsFalse(HelpUp.HelperStands(false, true, false), "in the air");
        Assert.IsFalse(HelpUp.HelperStands(false, false, true), "both hands in the sand");
    }

    [Test]
    public void TheHelpIsHeardOnlyWhileItKeepsArriving()
    {
        var heard = new HelpHeard();
        Assert.IsFalse(heard.On(10.0), "never heard");
        heard.Heard(10.0);
        Assert.IsTrue(heard.On(10.0));
        Assert.IsTrue(heard.On(10.0 + HelpUp.HeardFor));
        Assert.IsFalse(heard.On(10.0 + HelpUp.HeardFor + 0.01), "the hand let go, or its messages lost");
        heard.Heard(9.0);
        Assert.IsFalse(heard.On(10.5), "a late message from before counts for nothing");
        heard.Forget();
        Assert.IsFalse(heard.On(10.0));
    }

    [Test]
    public void TheHelpHeardOverTheNetworkHelpsUpInAbout2S()
    {
        var k = new KnockedDown();
        var heard = new HelpHeard();
        k.Knock();
        double now = 100.0;
        KnockEnd how = KnockEnd.Down;
        float upAt = 0f;
        for (int frame = 0; frame < 60 * 40 && how == KnockEnd.Down; frame++)
        {
            now += Dt;
            upAt += Dt;
            if (upAt >= 3f && frame % 6 == 0) heard.Heard(now);
            how = k.Step(Dt, heard.On(now), false);
        }
        Assert.AreEqual(KnockEnd.HelpedUp, how, "a hand heard ten times a second holds");
        Assert.AreEqual(3f + KnockedDown.HelpTakes, upAt, 0.15f);
    }

    [Test]
    public void ALongerKnockAndASecondKnockWhileDown()
    {
        var k = new KnockedDown();
        Assert.IsTrue(k.Knock(45f));
        Assert.AreEqual(KnockEnd.Down, k.Step(40f, false, false));
        Assert.IsFalse(k.Knock(30f), "down already: nothing more to let go");
        Assert.AreEqual(70f, k.ComesTo, 1e-4f, "the second knock lengthens it");
        Assert.AreEqual(KnockEnd.Down, k.Step(29f, false, false));
        Assert.AreEqual(KnockEnd.CameTo, k.Step(1f, false, false));
        Assert.IsTrue(k.Knock(), "up again, a plain knock");
        Assert.AreEqual(KnockedDown.ComesToAfter, k.ComesTo);
        Assert.AreEqual(KnockEnd.HelpedUp, k.Step(KnockedDown.HelpTakes, true, false), "a long knock is helped up as any");
    }

    [Test]
    public void DownInTheWaterBesideABoatTheyFloatAndComeTo()
    {
        var k = new KnockedDown();
        k.Knock();
        Assert.AreEqual(KnockEnd.Down, k.Step(3f, true, true, true), "beside a boat: limp in the water, no washing up");
        Assert.AreEqual(0f, k.Helped, "a hand in the water pulls aboard; it does not help up");
        Assert.AreEqual(KnockEnd.Down, k.Step(2f, false, false, true), "pulled aboard, still down");
        Assert.AreEqual(KnockEnd.HelpedUp, k.Step(KnockedDown.HelpTakes, true, false, true), "on deck, a hand helps up");

        var adrift = new KnockedDown();
        adrift.Knock();
        Assert.AreEqual(KnockEnd.Down, adrift.Step(KnockedDown.ComesToAfter - 1f, false, true, true));
        Assert.AreEqual(KnockEnd.CameTo, adrift.Step(1f, false, true, true), "they come to swimming");

        var alone = new KnockedDown();
        alone.Knock();
        Assert.AreEqual(KnockEnd.Down, alone.Step(3f, false, true, true));
        Assert.AreEqual(KnockEnd.WashedUp, alone.Step(Dt, false, true, false), "the boat gone off: alone, washed up");
    }

    [Test]
    public void TheLightningsChargeAndAKnockGateTogether()
    {
        var k = new KnockedDown();
        var shock = new Shocked();
        var all = new SailorIntent { move = Vector2.one, look = Vector2.one, left = true, right = true, jump = true, take = new Grip() };
        var free = k.GateWith(all, shock);
        Assert.IsTrue(free.left && free.jump && free.take.HasValue, "neither: the hands are theirs");
        shock.Jolt(1f);
        var jolted = k.GateWith(all, shock);
        Assert.IsFalse(jolted.left || jolted.right || jolted.take.HasValue, "jolted, the hands open");
        Assert.IsTrue(jolted.jump, "jolted, the feet still go");
        shock.Up();
        k.Knock();
        var down = k.GateWith(all, shock);
        Assert.IsFalse(down.left || down.jump || down.take.HasValue || down.move != Vector2.zero, "knocked down: limp");
        Assert.AreEqual(Vector2.one, down.look, "the eyes still look");
    }

    [Test]
    public void ACallForHelpIsHeardAgain()
    {
        var heard = new HelpHeard();
        heard.Heard(5000.0);
        heard.ClockWentBack(5000.0, 4000.0);
        heard.Heard(4000.0);
        Assert.IsTrue(heard.On(4000.0));
    }
}

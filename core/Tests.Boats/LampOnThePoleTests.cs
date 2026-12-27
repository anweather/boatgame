// The lamp on the raft's pole on a dark night (LampLight, LampSwing): its light falls by the square of the distance and reaches the whole deck, its cone holds the deck, whoever sits on it and the foot of the sail, it dazzles whoever looks at it and hardly whoever has it behind, it ends as a point some kilometres off; it hangs still in still water, swings with the swell, settles, and swings the same at any frame rate; hung apart it is the lamp that stood on the pole.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class LampOnThePoleTests
{
    static readonly Vector3 Helm = new(0.36f, 1.35f, -1.5f);

    [Test]
    public void TwiceAsFarIsAQuarterOfTheLight() => Assert.That(LampLight.Falls(1f) / LampLight.Falls(2f), Is.EqualTo(4f).Within(0.05f));

    [Test]
    public void PastItsReachThereIsNone() => Assert.That(LampLight.Falls(LampLight.Reach + 0.1f), Is.Zero);

    [TestCase(-1.1f, 0.1f, 1.9f)]
    [TestCase(1.1f, 0.1f, 1.9f)]
    [TestCase(-1.1f, 0.1f, -1.7f)]
    [TestCase(0.62f, 1.2f, 0.68f)]
    [TestCase(0f, 1.6f, 1.4f)]
    [TestCase(0.1f, 0.2f, -1.3f)]
    public void TheConeHoldsTheDeckTheCrewAndTheFootOfTheSail(float x, float y, float z) =>
        Assert.That(Vector3.Angle(LampLight.Aim, new Vector3(x, y, z) - RaftMade.LampAt), Is.LessThan(LampLight.ConeWide * 0.5f));

    [Test]
    public void ItDazzlesWhoLooksIntoItAndHardlyWhoSteers()
    {
        float into = LampLight.Dazzles(Helm, RaftMade.LampAt - Helm, RaftMade.LampAt), ahead = LampLight.Dazzles(Helm, Vector3.forward, RaftMade.LampAt);
        Assert.That(ahead, Is.LessThan(into * 0.03f));
        Assert.That(into, Is.GreaterThan(0.4f), "the stars go");
        Assert.That(ahead, Is.LessThan(0.012f), "and stay for the helm");
    }

    [Test]
    public void AfarItIsAPointThatEnds()
    {
        Assert.That(LampLight.Point(500f, 0.97f), Is.GreaterThan(LampLight.Point(2000f, 0.9f)));
        Assert.That(LampLight.Point(2500f, 0.85f), Is.GreaterThan(0f));
        Assert.That(LampLight.Point(6000f, 0.7f), Is.Zero);
        Assert.That(LampLight.PointSize(40f, 0.55f), Is.EqualTo(0.55f));
    }

    static LampSwing Swung(float seconds, float frame, System.Func<float, Vector3> hook, out float widest)
    {
        var s = LampSwing.Still;
        widest = 0f;
        for (int i = 0; i * frame <= seconds; i++)
        {
            s.Move(hook(i * frame), frame);
            widest = Mathf.Max(widest, Vector3.Angle(Vector3.down, s.hangs));
        }
        return s;
    }

    static Vector3 Rolling(float t) => new(0.16f * Mathf.Sin(t * 2.1f), 2.1f, 0.05f * Mathf.Sin(t * 1.4f));

    [Test]
    public void InStillWaterItHangsStill()
    {
        Swung(5f, 1f / 60f, _ => Vector3.up, out float widest);
        Assert.That(widest, Is.LessThan(0.01f));
    }

    [Test]
    public void OnASwellItSwingsAndNeverTooFar()
    {
        Swung(60f, 1f / 60f, Rolling, out float widest);
        Assert.That(widest, Is.InRange(3f, 20f));
        Swung(60f, 1f / 60f, t => new Vector3(1.5f * Mathf.Sin(t * 5.5f), 2f, 0f), out float hard);
        Assert.That(hard, Is.LessThanOrEqualTo(LampSwing.Most + 0.1f));
    }

    [Test]
    public void ItComesToRest() => Assert.That(Vector3.Angle(Vector3.down, Swung(14f, 1f / 60f, t => t < 2f ? Rolling(t) : Rolling(2f), out _).hangs), Is.LessThan(0.5f));

    [Test]
    public void ItSwingsAlikeAtAnyFrameRate()
    {
        var quick = Swung(9.99f, 1f / 100f, Rolling, out _).hangs;
        var slow = Swung(9.99f, 1f / 30f, Rolling, out _).hangs;
        Assert.That(Vector3.Angle(quick, slow), Is.LessThan(2.5f));
    }

    [Test]
    public void ALongFrameOrAJumpDoesNotFlingIt()
    {
        var s = LampSwing.Still;
        s.Move(Vector3.zero, 0.02f);
        s.Move(Vector3.right * 500f, 1f);
        Assert.That(s.hangs, Is.EqualTo(Vector3.down));
    }

    [Test]
    public void ABarePoleWaitsForTheLampAndNoneStandsWhenNoneIsToBeFound()
    {
        RaftDressed Bare(bool waits) => new() { poleWaits = waits };
        var waiting = new RaftSkins();
        RaftMadeLamp.Pole(waiting);
        Assert.That(waiting.Triangles, Is.GreaterThan(0));
        Assert.That(RaftMade.Over(Bare(true)).Triangles - RaftMade.Over(Bare(false)).Triangles, Is.EqualTo(waiting.Triangles));
        var lit = Bare(true);
        lit.steps.Add(RaftStep.Lamp);
        Assert.That(RaftMade.Over(lit).Triangles - RaftMade.Over(Bare(true)).Triangles, Is.EqualTo(RaftMadeLamp.Hung(lit).Triangles), "the lamp and nothing else comes with it");
    }

    [Test]
    public void TheCampsLampIsAsLongAsTheOneOnThePole()
    {
        Assert.That((RaftMade.LampHook - RaftMade.LampAt).magnitude, Is.EqualTo(FirstLamp.High).Within(0.01f));
        Assert.IsFalse(FirstLamp.On, "off with no switch");
        Assert.That(FirstLamp.Id, Is.InRange(64, 69), "between the moulds' numbers (60 to 63) and the timber's (from 70)");
        Assert.IsFalse(FirstLamp.HasLeft(Vector3.one, Vector3.one));
        Assert.IsTrue(FirstLamp.HasLeft(Vector3.one, Vector3.one + Vector3.right * 0.3f));
    }

    [Test]
    public void HungApartItIsTheSameLamp()
    {
        var whole = RaftDressed.After(8);
        var apart = RaftDressed.After(8);
        apart.lampApart = true;
        Assert.That(RaftMade.Build(apart).Triangles + RaftMadeLamp.Hung(whole).Triangles, Is.EqualTo(RaftMade.Build(whole).Triangles));
        Assert.That(RaftMadeLamp.Hung(whole).skins.Values.SelectMany(p => p.vertices).Max(v => v.y), Is.LessThanOrEqualTo(RaftMade.LampHook.y + 0.02f));
    }

    [Test]
    public void ItsShadowsGoSoftlyWhereNobodyCouldTellThemAnyMore()
    {
        Assert.That(LampLight.ShadowAt(0f), Is.EqualTo(1f));
        Assert.That(LampLight.ShadowAt(3f * LampLight.Reach), Is.EqualTo(1f), "from the beach they are whole");
        Assert.That(LampLight.ShadowAt(LampLight.ShadowSeen), Is.Zero);
        for (float away = 0f; away < 80f; away += 0.25f) Assert.That(LampLight.ShadowAt(away) - LampLight.ShadowAt(away + 0.25f), Is.InRange(0f, 0.05f));
    }
}

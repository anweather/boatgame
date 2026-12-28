using System;
using NUnit.Framework;
using UnityEngine;

// Whoever is held fast gets free again (HeldFast, FirmPlaces, SetFree), a test for each sentence of the rule: ten seconds of one's own trying, four clearly different directions, two jumps, not half a metre away; who is not held fast; and where one is set back.
public class HeldFastTests
{
    const float Dt = 1f / 30f, WalkPace = 2.4f;

    static readonly Vector3 Pit = new(9f, -1f, 0f);
    static readonly Func<Vector3, bool> Anywhere = _ => true;

    static Vector3 Way(float turned) => new(Mathf.Sin(turned * Mathf.Deg2Rad), 0f, Mathf.Cos(turned * Mathf.Deg2Rad));

    static float? HeldAfter(float seconds, Func<float, float> turned, Func<float, bool> jumps, Func<float, Vector3> at = null, Func<float, bool> apart = null, Func<float, bool> pushes = null)
    {
        var held = new HeldFast();
        held.Begins(Pit);
        for (int k = 0; k * Dt < seconds; k++)
        {
            float t = k * Dt;
            var tries = new HeldTries { at = at?.Invoke(t) ?? Pit, wished = pushes == null || pushes(t) ? Way(turned(t)) * (WalkPace * Dt) : Vector3.zero, jumps = jumps(t), rests = true, apart = apart != null && apart(t) };
            if (held.Step(tries, Dt)) return t + Dt;
        }
        return null;
    }

    static float FourWays(float t) => Mathf.Floor(t) * 90f;

    static bool Twice(float t) => Mathf.Abs(t - 2f) < Dt * 0.5f || Mathf.Abs(t - 5f) < Dt * 0.5f;

    [Test]
    public void WhoTriesFourWaysAndJumpsTwiceForTenSecondsIsHeldFast() => Assert.AreEqual(HeldFast.TriesFor, HeldAfter(60f, FourWays, Twice).Value, 0.1f);

    [Test]
    public void ThreeWaysAreNotEnough() => Assert.IsNull(HeldAfter(60f, t => Mathf.Floor(t) % 3f * 90f, Twice));

    [Test]
    public void FourWaysAlikeAreNotClearlyDifferent() => Assert.IsNull(HeldAfter(60f, t => Mathf.Floor(t) % 4f * 40f, Twice));

    [Test]
    public void OneJumpIsNotEnough() => Assert.IsNull(HeldAfter(60f, FourWays, t => t == 0f));

    [Test]
    public void AKeyHeldDownIsNotManyJumpsInAMoment() => Assert.IsNull(HeldAfter(60f, FourWays, t => t < 0.2f));

    [Test]
    public void WhoHasComeHalfAMetreBeginsAgain() => Assert.IsNull(HeldAfter(60f, FourWays, t => Twice(t % 9f), t => Pit + Vector3.right * (Mathf.Floor(t / 9f) % 2f * 0.6f)));

    [Test]
    public void WhoHasClimbedHalfAMetreBeginsAgain() => Assert.IsNull(HeldAfter(60f, FourWays, t => Twice(t % 9f), t => Pit + Vector3.up * (Mathf.Floor(t / 9f) * 0.6f)));

    [Test]
    public void WhoStandsStillIsNotHeldFast() => Assert.IsNull(HeldAfter(120f, FourWays, _ => false, pushes: _ => false));

    [Test]
    public void AMomentsRestDoesNotCountAndDoesNotBeginAgain() => Assert.AreEqual(HeldFast.TriesFor * 2f, HeldAfter(60f, t => Mathf.Floor(t * 0.5f) * 90f, Twice, pushes: t => t % 2f >= 1f).Value, 1.1f);

    [Test]
    public void WhoLeansOnAWallWhileTalkingIsNotHeldFast() => Assert.IsNull(HeldAfter(120f, t => 10f * Mathf.Sin(t), Twice));

    [Test]
    public void WhoStandsInACornerAndLooksRoundIsNotHeldFast() => Assert.IsNull(HeldAfter(120f, t => 65f * Mathf.Sin(t), Twice));

    [Test]
    public void WhoStepsAboutOnTheSpotIsNotHeldFast()
    {
        var at = Pit;
        Assert.IsNull(HeldAfter(120f, t => Mathf.Floor(t * 8f) * 90f, Twice, t => at += Way(Mathf.Floor(t * 8f) * 90f) * (WalkPace * Dt)));
    }

    [Test]
    public void WhoIsApartIsNotHeldFast()
    {
        Assert.IsNull(HeldAfter(120f, FourWays, t => Twice(t % 6f), apart: _ => true));
        Assert.IsNull(HeldAfter(120f, FourWays, t => Twice(t % 6f), apart: t => t % 8f < Dt), "a wave over the feet now and then");
    }

    static FirmPlaces Walked(params Vector3[] line)
    {
        var firm = new FirmPlaces();
        Walks(firm, line);
        return firm;
    }

    static void Walks(FirmPlaces firm, params Vector3[] line)
    {
        var at = line[0];
        for (int k = 1; k < line.Length; k++)
            while (at != line[k])
            {
                var was = at;
                at = Vector3.MoveTowards(at, line[k], WalkPace * Dt);
                firm.Step(new HeldTries { at = at, wished = at - was, rests = true });
            }
    }

    [Test]
    public void TheLastFirmPlacesAreAFewSomeMetresApart()
    {
        var firm = Walked(Vector3.zero, Vector3.right * 100f);
        Assert.AreEqual(FirmPlaces.Many, firm.Count);
        for (int k = 1; k < firm.Count; k++) Assert.GreaterOrEqual((firm[k] - firm[k - 1]).magnitude, FirmPlaces.Apart - 0.01f);
        Assert.Less(100f - firm[firm.Count - 1].x, FirmPlaces.Apart * 2f + 0.2f);
    }

    [Test]
    public void OnlyWhereOneWalkedFreelyIsAFirmPlace()
    {
        var firm = new FirmPlaces();
        for (int k = 0; k < 900; k++) firm.Step(new HeldTries { at = Vector3.right * (k * 0.02f), wished = Vector3.right * 0.08f, rests = true });
        Assert.AreEqual(0, firm.Count, "slid along a wall");
        firm.Begins();
        for (int k = 0; k < 900; k++) firm.Step(new HeldTries { at = Vector3.right * (k * 0.08f), wished = Vector3.right * 0.08f });
        Assert.AreEqual(0, firm.Count, "in the air");
        for (int k = 0; k < 900; k++) firm.Step(new HeldTries { at = Vector3.right * (k * 0.08f), wished = Vector3.right * 0.08f, rests = true, apart = true });
        Assert.AreEqual(0, firm.Count, "in the sea");
    }

    static (Vector3 at, float took, float darkest)? Freed(SetFree free, Vector3 at, float seconds, Func<Vector3, bool> stands)
    {
        float darkest = 0f;
        for (int k = 0; k * Dt < seconds; k++)
        {
            float t = k * Dt;
            bool back = free.Step(new HeldTries { at = at, wished = Way(FourWays(t)) * (WalkPace * Dt), jumps = Twice(t % 7f), rests = true }, stands, Dt, out var to);
            darkest = Mathf.Max(darkest, free.Dark);
            if (back) return (to, t, darkest);
            Assert.AreEqual(at, to);
        }
        return null;
    }

    static SetFree WalkedTo(Vector3 pit)
    {
        var free = new SetFree();
        for (var at = Vector3.zero; at.x < pit.x - 0.2f; at += Vector3.right * (WalkPace * Dt)) free.Step(new HeldTries { at = at, wished = Vector3.right * (WalkPace * Dt), rests = true }, Anywhere, Dt, out _);
        return free;
    }

    [Test]
    public void TheGreyClosesAndOneStandsOnTheLastFirmPlaceAFewMetresOff()
    {
        var (at, took, darkest) = Freed(WalkedTo(Pit), Pit, 30f, Anywhere).Value;
        Assert.That(took, Is.InRange(10f, 15f));
        Assert.AreEqual(1f, darkest);
        Assert.AreEqual(0f, at.y);
        Assert.That(Pit.x - at.x, Is.InRange(FirmPlaces.SameTrap, 7f));
    }

    [Test]
    public void WhenTheLastFirmPlaceIsTheSameTrapItIsTheOneBefore()
    {
        var free = WalkedTo(Pit);
        var first = Freed(free, Pit, 30f, Anywhere).Value.at;
        while (free.Falls) free.Step(new HeldTries { at = first, rests = true }, Anywhere, Dt, out _);
        var second = Freed(free, first, 30f, Anywhere).Value.at;
        Assert.LessOrEqual(second.x, first.x - FirmPlaces.Apart + 0.1f);
    }

    [Test]
    public void NobodyIsSetInTheSeaOrInsideSomething()
    {
        var at = Freed(WalkedTo(Pit), Pit, 30f, p => p.x < 2f).Value.at;
        Assert.Less(at.x, 2f);
        Assert.IsNull(Freed(WalkedTo(Pit), Pit, 30f, _ => false));
    }

    [Test]
    public void WhoWalkedNowhereYetStaysWhereTheyAre() => Assert.IsNull(Freed(new SetFree(), Pit, 60f, Anywhere));

    [Test]
    public void WhoWalkedTwoStepsIntoATrapIsSetWhereTheyBegan() => Assert.AreEqual(0f, Freed(WalkedTo(Vector3.right * 2f), Vector3.right * 2f, 30f, Anywhere).Value.at.x, 0.1f);

    [Test]
    public void WhoWentElsewhereIsNotSetBackThere()
    {
        var free = WalkedTo(Pit);
        free.Elsewhere(Pit);
        Assert.IsNull(Freed(free, Pit, 60f, Anywhere));
        Assert.IsNull(Freed(WalkedTo(Pit), Pit + Vector3.forward * 60f, 60f, Anywhere), "an island away");
    }

    [Test]
    public void WhoGotAwayUnderTheGreyIsLeftWhereTheyAre()
    {
        var free = WalkedTo(Pit);
        for (int k = 0; !free.Falls; k++) free.Step(new HeldTries { at = Pit, wished = Way(FourWays(k * Dt)) * (WalkPace * Dt), jumps = Twice(k * Dt), rests = true }, Anywhere, Dt, out _);
        while (free.Falls) Assert.IsFalse(free.Step(new HeldTries { at = Pit, apart = true }, Anywhere, Dt, out _), "they climbed a ladder");
        for (int k = 0; !free.Falls; k++) free.Step(new HeldTries { at = Pit, wished = Way(FourWays(k * Dt)) * (WalkPace * Dt), jumps = Twice(k * Dt), rests = true }, Anywhere, Dt, out _);
        while (free.Falls) Assert.IsFalse(free.Step(new HeldTries { at = Pit + Vector3.right, rests = true }, Anywhere, Dt, out _), "they found the way out");
    }
}

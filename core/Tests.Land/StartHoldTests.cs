// The hold at a new game's start (StartHold): never let go before the ground under the player is there, however long that takes; let go then once what one sees from there stands, or once a far shape stands in for it, or a while after with neither, and once the shaders the first sight is drawn with are ready, waited for a few seconds at most; a line only while it holds, honest past two minutes and when the ground cannot be made; and a mark that moves with the work and never with the clock.
using NUnit.Framework;

public class StartHoldTests
{
    static float LetGoAfter(StartHold hold, float groundAt, float readyAt, float most = 2000f, float step = 0.5f, float standsInAt = float.PositiveInfinity)
    {
        for (float t = step; t < most; t += step)
            if (!hold.Step(step, t >= groundAt, t >= readyAt, t >= standsInAt, false)) return t;
        return float.PositiveInfinity;
    }

    [Test, Category("Smoke")]
    public void ThePlayerIsNeverLetGoBeforeTheGroundIsThere()
    {
        Assert.AreEqual(float.PositiveInfinity, LetGoAfter(new StartHold(), float.PositiveInfinity, 1f), "not after thirty seconds, not after half an hour");
        foreach (float ground in new[] { 7f, 34f, 90f, 600f }) Assert.AreEqual(ground, LetGoAfter(new StartHold(), ground, ground));
    }

    [Test]
    public void WithTheGroundThereTheRestIsWaitedForButNotForEver()
    {
        Assert.AreEqual(20f, LetGoAfter(new StartHold(), 5f, 20f));
        Assert.AreEqual(StartHold.RestFor, LetGoAfter(new StartHold(), 5f, float.PositiveInfinity));
        Assert.AreEqual(50f, LetGoAfter(new StartHold(), 50f, float.PositiveInfinity), "past that the ground alone lets go");
        Assert.AreEqual(1f, LetGoAfter(new StartHold(), 0f, 0f), "and no picture of it for one frame alone");
    }

    [Test]
    public void AFarShapeWillDoForAnIslandNotRaisedYet()
    {
        Assert.AreEqual(3f, LetGoAfter(new StartHold(), 2f, 40f, standsInAt: 3f));
        Assert.AreEqual(8f, LetGoAfter(new StartHold(), 2f, 8f, standsInAt: 9f), "the island itself is let in as soon as it stands");
        Assert.AreEqual(18f, LetGoAfter(new StartHold(), 2f, 40f, standsInAt: 18f), "with nothing drawn there one would see it come out of an empty sea");
        Assert.AreEqual(25f, LetGoAfter(new StartHold(), 25f, 40f, standsInAt: 3f), "and never before the ground");
    }

    static float LetGoWithForms(float groundAt, float formsAt, float step = 0.5f)
    {
        var hold = new StartHold();
        for (float t = step; t < 2000f; t += step)
        {
            hold.FormsInHand = t < formsAt;
            if (!hold.Step(step, t >= groundAt, t >= groundAt, false, false)) return t;
        }
        return float.PositiveInfinity;
    }

    [Test, Category("Smoke")]
    public void TheDarkEndsWithTheFirstSightsShadersReadyButWaitsForThemOnlyAWhile()
    {
        Assert.AreEqual(21.5f, LetGoWithForms(20f, 21.5f), "the last form came a moment after the ground");
        Assert.AreEqual(20f, LetGoWithForms(20f, 12f), "nothing is waited for where they are ready before it");
        Assert.AreEqual(20f, LetGoWithForms(20f, 0f), "nor where a build makes none ready");
        Assert.AreEqual(20f + StartHold.FormsFor, LetGoWithForms(20f, float.PositiveInfinity), "and never for long");
        Assert.AreEqual(90f, LetGoWithForms(90f, 60f), "nor instead of the ground");
    }

    [Test]
    public void OnlyTheTimeTheFormsAloneHeldIsTheirs()
    {
        var hold = new StartHold { FormsInHand = true };
        hold.Step(10f, false, false, false, false);
        Assert.AreEqual((0f, true), (hold.WaitedForForms, hold.Holds));
        hold.Step(8f, true, true, false, false);
        Assert.AreEqual((0f, true), (hold.WaitedForForms, hold.Holds), "the long frame the ground came in is not theirs");
        hold.FormsInHand = false;
        Assert.IsFalse(hold.Step(1f, true, true, false, false));
        Assert.AreEqual(1f, hold.WaitedForForms);
    }

    [Test, Category("Smoke")]
    public void ItSaysSoOnlyWhileItIsTrueAndHonestlyPastTwoMinutes()
    {
        var hold = new StartHold();
        Assert.AreEqual("The islands are being made.", hold.Line);
        hold.Step(119f, false, false, false, false);
        Assert.AreEqual(StartHold.Making, hold.Line);
        hold.Step(2f, false, false, false, false);
        StringAssert.Contains("more than two minutes", hold.Line);
        hold.Step(1f, false, false, false, true);
        Assert.AreEqual(StartHold.Failed, hold.Line);
        hold.Step(1f, true, true, false, false);
        Assert.IsNull(hold.Line);
        Assert.IsFalse(hold.Step(1f, false, false, false, false), "once let go it never holds again");
    }

    [Test]
    public void TheMarkMovesWithTheWorkAndNotWithTheClock()
    {
        var hold = new StartHold();
        hold.Worked(3, 12);
        for (int i = 0; i < 100; i++) hold.Step(1f, false, false, false, false);
        Assert.AreEqual(0.25f, hold.Share);
        hold.Worked(5, 24);
        Assert.AreEqual(0.25f, hold.Share, "an island more to make does not take it back");
        hold.Worked(24, 24);
        Assert.AreEqual(1f, hold.Share);
        hold.Worked(0, 0);
        Assert.AreEqual(1f, hold.Share);
    }

    [Test]
    public void TheLogSaysWhereTheTimeFromTheClickWent()
    {
        Assert.AreEqual("START one can move 9.5 s after the click: the engine 1.5, the scene 4.0, the cay solid 3.0 later, let go 1.0 after that", StartHold.FromTheClick(1.5, 4.0, 7.0, 8.0));
    }

    [Test]
    public void ANewVersionsFirstStartWaitsLongerForItsFormsAndSaysWhy()
    {
        var hold = new StartHold { FormsInHand = true, FormsAreNew = true };
        hold.Step(1f, true, true, false, false);
        float waited = 0f;
        for (; hold.Step(0.5f, true, true, false, false) && waited < 100f; waited += 0.5f)
            if (waited > StartHold.FormsFor) Assert.AreEqual(StartHold.FirstTime, hold.Line);
        Assert.That(waited, Is.EqualTo(StartHold.FormsForTheFirstTime).Within(1f));
    }

    static int Uncovered(StartHold hold, params float[] pictures)
    {
        for (int k = 0; k < pictures.Length; k++)
            if (hold.Uncovers(pictures[k])) return k + 1;
        return -1;
    }

    [Test]
    public void TheDarkStaysOverTheLongPicturesThatOpenTheGameAsMeasured()
    {
        var hold = new StartHold();
        Assert.That(hold.Covers, Is.True);
        Assert.That(Uncovered(hold, 4.02f, 0.251f, 0.108f, 0.1f, 0.02f, 0.012f, 0.009f, 0.008f, 0.008f), Is.EqualTo(8));
        Assert.That(hold.Covers, Is.False);
        Assert.That(Uncovered(new StartHold(), 0.01f, 0.01f, 0.01f, 0.01f), Is.EqualTo(4), "where nothing is long it is over at once");
    }

    [Test]
    public void AMachineWhosePicturesAreAlwaysLongIsNotKeptInTheDark()
    {
        var hold = new StartHold();
        float dark = 0f;
        while (!hold.Uncovers(0.08f)) dark += 0.08f;
        Assert.That(dark, Is.LessThan(StartHold.CoversFor));
    }

    [Test]
    public void TheBlackStaysWhileTheShipIsStillBeingMadeButNotForEver()
    {
        var hold = new StartHold { StillComes = true };
        for (int k = 0; k < 20; k++) Assert.That(hold.Uncovers(0.01f), Is.False);
        hold.StillComes = false;
        Assert.That(hold.Uncovers(0.01f), Is.True);
        var never = new StartHold { StillComes = true };
        int pictures = 0;
        while (!never.Uncovers(0.3f)) pictures++;
        Assert.That(pictures, Is.InRange(18, 21));
    }
}

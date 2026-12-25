// Echo for the drums (G15): a leader after 4 s of quiet, a phrase ended by 1.5 s of silence; an echo 18% slow is out and 12% slow passes; a wrong tone is out; strokes off turn are ignored; the lead passes round; the last one in wins.
using NUnit.Framework;

public class EchoTests
{
    const int A = 0, B = 1, C = 2;
    const double Gap = 0.6;

    static double S => VillageRounds.Start;

    static readonly int[] Tones = { 0, 1, 2, 3, 1 };

    static double Play(DrumEcho echo, int player, double from, double gap, int[] tones)
    {
        double t = from;
        for (int i = 0; i < tones.Length; i++)
        {
            echo.Strike(player, tones[i], t);
            if (i < tones.Length - 1) t += gap;
        }
        return t;
    }

    static double Settle(DrumEcho echo, double last) => last + DrumEcho.PhraseEnds + DrumEcho.LagAllowed;

    static DrumEcho Led(GameRound round, out double echoFrom)
    {
        var echo = new DrumEcho(round);
        Assert.IsFalse(echo.Strike(B, 0, S + 1.0), "too soon after the start: no leader yet");
        double from = S + 1.0 + DrumEcho.QuietToLead;
        double last = Play(echo, A, from, Gap, Tones);
        Assert.AreEqual(A, echo.Leader);
        Assert.AreEqual(EchoHeard.Phrase, echo.Step(Settle(echo, last)));
        Assert.AreEqual(EchoStage.Echoing, echo.Stage);
        echoFrom = Settle(echo, last) + 0.2;
        return echo;
    }

    [Test]
    public void EighteenPercentSlowIsOut()
    {
        var round = VillageRounds.PlayingLetGo(A, B, C);
        var echo = Led(round, out double t);
        Assert.AreEqual(B, round.Players[echo.Turn]);
        double last = Play(echo, B, t, Gap * 1.18, Tones);
        Assert.AreEqual(EchoHeard.Out, echo.Step(Settle(echo, last)));
        Assert.IsFalse(echo.Playing(B));
    }

    [Test]
    public void TwelvePercentSlowPasses()
    {
        var round = VillageRounds.PlayingLetGo(A, B, C);
        var echo = Led(round, out double t);
        double last = Play(echo, B, t, Gap * 1.12, Tones);
        Assert.AreEqual(EchoHeard.Passed, echo.Step(Settle(echo, last)));
        Assert.IsTrue(echo.Playing(B));
        Assert.AreEqual(C, echo.In[echo.Turn]);
        Assert.AreEqual(0.08, DrumEcho.GapAllowed(0.2), 1e-9, "a short gap is allowed 80 ms");
    }

    [Test]
    public void AWrongToneIsOut()
    {
        var round = VillageRounds.PlayingLetGo(A, B);
        var echo = Led(round, out double t);
        double last = Play(echo, B, t, Gap, new[] { 0, 1, 2, 2, 1 });
        Assert.AreEqual(EchoHeard.Won, echo.Step(Settle(echo, last)));
        CollectionAssert.AreEqual(new[] { A }, round.Winners, "the leader is the last one in");
    }

    [Test]
    public void StrokesOffTurnAreIgnored()
    {
        var round = VillageRounds.PlayingLetGo(A, B, C);
        var echo = Led(round, out double t);
        Assert.IsFalse(echo.Strike(C, 3, t + 0.3), "not C's turn");
        Assert.IsFalse(echo.Strike(A, 3, t + 0.9), "nor the leader's");
        double last = Play(echo, B, t, Gap, Tones);
        Assert.AreEqual(EchoHeard.Passed, echo.Step(Settle(echo, last)));
    }

    [Test]
    public void TheLeadPassesRoundAndTheLastOneInWins()
    {
        var round = VillageRounds.PlayingLetGo(A, B, C);
        var echo = Led(round, out double t);
        double last = Play(echo, B, t, Gap, Tones);
        echo.Step(Settle(echo, last));
        last = Play(echo, C, Settle(echo, last) + 0.1, Gap, Tones);
        Assert.AreEqual(EchoHeard.Passed, echo.Step(Settle(echo, last)));
        Assert.AreEqual(EchoStage.Waiting, echo.Stage);
        Assert.AreEqual(B, echo.Leader, "the lead passes to the next ribbon");
        t = Settle(echo, last) + 0.5;
        last = Play(echo, B, t, 0.4, new[] { 3, 3, 0 });
        echo.Step(Settle(echo, last));
        Assert.AreEqual(C, echo.In[echo.Turn]);
        last = Play(echo, C, Settle(echo, last) + 0.1, 0.4, new[] { 3, 3, 1 });
        Assert.AreEqual(EchoHeard.Out, echo.Step(Settle(echo, last)));
        Assert.AreEqual(A, echo.In[echo.Turn]);
        double waited = Settle(echo, last) + DrumEcho.BeginWithin + 1.0;
        Assert.AreEqual(EchoHeard.Won, echo.Step(waited), "an echo never begun is out, leaving one");
        CollectionAssert.AreEqual(new[] { B }, round.Winners);
    }
}

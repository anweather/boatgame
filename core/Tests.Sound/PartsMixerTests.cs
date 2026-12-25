// The plain mixer of the sounds made from real recordings (T181): a loop the same every time from its seed, as long as asked, its end running into its start with no seam, every span read from inside its own piece, the fades at equal power, each layer its own pieces when there are enough, no piece again until three others have played, and each sound's plan within its bank.
using System;
using NUnit.Framework;

public class PartsMixerTests
{
    const int Rate = 22050;

    static float[] Bank(int[] pieces, uint seed)
    {
        int n = 0;
        foreach (int p in pieces) n += p;
        var bank = new float[n];
        uint s = seed;
        for (int i = 0; i < n; i++)
        {
            s ^= s << 13;
            s ^= s >> 17;
            s ^= s << 5;
            bank[i] = (s >> 8) / 8388608f - 1f;
        }
        return bank;
    }

    static PartsPlan Plan(int layers = 2, float seconds = 40f) =>
        new("test", new[] { 9 * Rate, 12 * Rate, 7 * Rate, 10 * Rate, 11 * Rate, 9 * Rate, 8 * Rate }, seconds, layers, 1.5f, 4f, 8f, 7, 0f);

    [Test]
    public void EachLayerPlaysItsOwnPiecesWhenThereAreEnough()
    {
        var plan = Plan(2, 60f);
        foreach (var s in PartsMixer.Spans(plan, Rate)) Assert.AreEqual(s.layer, s.piece % 2);
        var few = new PartsPlan("few", new[] { 9 * Rate, 9 * Rate, 9 * Rate }, 40f, 2, 1.5f, 4f, 8f, 7, 0f);
        Assert.IsTrue(PartsMixer.Shares(few));
        Assert.IsTrue(PartsMixer.InLayer(few, 1, 0));
    }

    [Test]
    public void TheLoopIsTheSameEveryTimeAndAsLongAsAsked()
    {
        var plan = Plan();
        var bank = Bank(plan.pieces, 3);
        var a = PartsMixer.Loop(plan, bank, Rate);
        CollectionAssert.AreEqual(a, PartsMixer.Loop(plan, bank, Rate));
        Assert.AreEqual(40 * Rate, a.Length);
    }

    [Test]
    public void EveryLayerCoversTheLoopOnceRoundWithItsFadesOverlapping()
    {
        foreach (int layers in new[] { 1, 2, 3 })
        {
            var plan = Plan(layers, 33f);
            int n = PartsMixer.Length(plan, Rate), lap = (int)(plan.fade * Rate);
            var spans = PartsMixer.Spans(plan, Rate);
            for (int layer = 0; layer < layers; layer++)
            {
                var power = new double[n];
                foreach (var s in spans)
                    if (s.layer == layer)
                        for (int i = 0; i < s.length; i++)
                        {
                            float g = PartsMixer.Fade(i, s.length, lap);
                            power[(s.at + i) % n] += g * g;
                        }
                foreach (double p in power) Assert.AreEqual(1.0, p, 1e-3);
            }
        }
    }

    [Test]
    public void EverySpanIsReadFromInsideItsOwnPieceAndNoPieceAgainSoon()
    {
        var plan = Plan(3, 60f);
        var spans = PartsMixer.Spans(plan, Rate);
        for (int k = 0; k < spans.Length; k++)
        {
            var s = spans[k];
            Assert.IsTrue(PartsMixer.InLayer(plan, s.piece, s.layer));
            Assert.GreaterOrEqual(s.from, 0);
            Assert.LessOrEqual(s.from + s.length, plan.pieces[s.piece]);
            Assert.GreaterOrEqual(s.length, 2 * (int)(plan.fade * Rate));
            for (int back = 1; back <= PartsMixer.Recent(plan) && back <= k; back++)
                if (spans[k - back].layer == s.layer) Assert.AreNotEqual(spans[k - back].piece, s.piece);
        }
    }

    [Test]
    public void TheLoopsEndRunsIntoItsStartWithNoJump()
    {
        var plan = Plan();
        var a = PartsMixer.Loop(plan, Bank(plan.pieces, 5), Rate);
        float most = 0f;
        for (int i = 1; i < a.Length; i++) most = Math.Max(most, Math.Abs(a[i] - a[i - 1]));
        Assert.LessOrEqual(Math.Abs(a[0] - a[a.Length - 1]), most);
        float rms = PartsMixer.Rms(a);
        Assert.Greater(rms, 0.3f);
        Assert.Less(rms, 0.8f);
    }

    [Test]
    public void ALoopIsScaledToItsPlansLoudnessWithItsPeaksSoftlyHeld()
    {
        var p = Plan();
        var plan = new PartsPlan(p.name, p.pieces, p.seconds, p.layers, p.fade, p.shortest, p.longest, p.seed, 0.1f);
        var a = PartsMixer.Loop(plan, Bank(plan.pieces, 9), Rate);
        Assert.AreEqual(0.1f, PartsMixer.Rms(a), 0.002f);
        foreach (float v in a) Assert.LessOrEqual(Math.Abs(v), 1f);
        Assert.AreEqual(0.5f, PartsMixer.Soft(0.5f));
    }

    [Test]
    public void EachSoundsPlanFitsItsBankAndIsLongEnoughNeverToRepeatWithinHalfAMinute()
    {
        Assert.IsNotEmpty(RecordedParts.All);
        foreach (var plan in RecordedParts.All)
        {
            Assert.GreaterOrEqual(plan.seconds, 30f, plan.name);
            foreach (int p in plan.pieces) Assert.GreaterOrEqual(p, (int)(plan.shortest * Rate), plan.name);
            Assert.LessOrEqual(plan.fade * 2f, plan.shortest, plan.name);
            Assert.GreaterOrEqual(plan.pieces.Length, 2, plan.name);
            var a = PartsMixer.Loop(plan, Bank(plan.pieces, 11), Rate);
            Assert.AreEqual(plan.rms, PartsMixer.Rms(a), plan.rms * 0.05f, plan.name);
        }
    }

    [Test]
    public void TheSwitchIsOffByDefault()
    {
        Assert.IsFalse(NewSounds.Recorded);
        Assert.AreEqual("-sound-3", NewSounds.RecordedFlag);
    }
}

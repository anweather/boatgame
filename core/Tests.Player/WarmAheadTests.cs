// The shaders' forms made ready ahead, their plain half: a form named the same whatever order its keywords come in and read from Unity's own line (ShaderForm, HeardForm), what a recording lacks of what was heard, how many are made ready in a frame (WarmPace), and what a stop is told as (StopLines).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class WarmAheadTests
{
    const string Line = "Uploaded shader variant to the GPU driver: Boat/Land (instance 0x2a4), pass: ForwardLit, stage: fragment, keywords _MAIN_LIGHT_SHADOWS GROUND_NEW, time: 312.5 ms";

    static ShaderForm Form(string text) => ShaderForm.Read(text);

    [Test]
    public void AFormIsNamedTheSameWhateverTheOrder()
    {
        var a = new ShaderForm("Boat/Land", "ForwardLit", new List<string> { "B", "A", "" });
        Assert.That(a.name, Is.EqualTo("Boat/Land | FORWARDLIT | A B"));
        Assert.That(new ShaderForm("Boat/Land", "FORWARDLIT", new List<string> { "A", "B", "A" }).name, Is.EqualTo(a.name));
        Assert.That(new ShaderForm("S", "P", new List<string> { "_a", "_B" }).name, Is.EqualTo("S | P | _B _a"), "by the letters' numbers, as the tools sort them");
        Assert.That(Form(a.name + " | kept").name, Is.EqualTo(a.name));
        Assert.That(Form("Boat/Sea | FORWARD | -").on, Is.Empty);
        Assert.That(ShaderForm.Read("# WindowsPlayer | a | b"), Is.Null);
    }

    [Test]
    public void UnitysLineIsRead()
    {
        var h = HeardForm.Read(Line);
        Assert.That((h.form.name, h.stage, h.took), Is.EqualTo(("Boat/Land | FORWARDLIT | GROUND_NEW _MAIN_LIGHT_SHADOWS", "fragment", "312.5")));
        h = HeardForm.Read("Uploaded shader variant to the GPU driver: Boat/Sea, pass: Sea, stage: vertex, keywords <no keywords>, time: 0.4 ms\nat somewhere");
        Assert.That((h.form.name, h.VertexAlone), Is.EqualTo(("Boat/Sea | SEA | -", true)));
        Assert.That(HeardForm.Read("SAVE loaded"), Is.Null);
    }

    [Test]
    public void WhatWasHeardAndNotKeptIsNamedOnce()
    {
        HeardForm Heard(string form, string stage) => new(Form(form), stage, "1");
        var missing = HeardForm.NotIn(new List<ShaderForm> { Form("Land | LIT | A B") }, new List<HeardForm>
        {
            Heard("Land | LIT | A", "vertex"), Heard("Land | LIT | A B", "fragment"), Heard("Land | SHADOWCASTER | -", "vertex"),
            Heard("Land | SHADOWCASTER | -", "fragment"), Heard("Land | LIT | A C", "pixel"), Heard("Land | LIT | D", "vertex"),
        });
        Assert.That(missing.Select(m => m.form.name), Is.EqualTo(new[] { "Land | SHADOWCASTER | -", "Land | LIT | A C", "Land | LIT | D" }));
    }

    static List<double> Made(Func<int, double> costs, int forms, out WarmPace pace, int most = 4)
    {
        pace = new WarmPace();
        var frames = new List<double>();
        for (int made = 0, i = 0; made < forms && i < 100000; i++)
        {
            int n = Math.Min(pace.Next(WarmPace.FrameMs, most), forms - made);
            double ms = 0.0;
            for (int k = 0; k < n; k++) ms += costs(made++);
            if (n > 0) pace.Took(ms, n, WarmPace.FrameMs);
            frames.Add(ms);
        }
        return frames;
    }

    [TestCase(0.2)]
    [TestCase(1.0)]
    [TestCase(1.9)]
    [TestCase(2.9)]
    public void FormsOfOneCostNeverHoldAFrameOverItsTime(double each)
    {
        var frames = Made(_ => each, 400, out var pace);
        Assert.That(frames.Max(), Is.LessThanOrEqualTo(WarmPace.FrameMs));
        Assert.That(pace.Over, Is.Zero);
        Assert.That(frames.Count, Is.LessThan(400 * 8 / 7 + 10));
    }

    [Test]
    public void ADearFormIsPaidBackAndTheNextGoesAlone()
    {
        var frames = Made(i => i == 100 ? 40.0 : 0.1, 200, out var pace);
        int at = frames.FindIndex(ms => ms >= 40.0);
        Assert.That(frames.Skip(at + 1).Take(12), Is.All.Zero, "37 ms over is twelve frames' time");
        Assert.That(frames.Skip(at + 1).First(ms => ms > 0.0), Is.EqualTo(0.1).Within(1e-9), "one alone after it");
        Assert.That((pace.Over, frames.Count(ms => ms > WarmPace.FrameMs)), Is.EqualTo((1, 1)));
    }

    [Test]
    public void AFrameMakesNoneNowAndThenAndTellsHowLongAFrameIsWithout()
    {
        var frames = Made(_ => 0.1, 200, out var pace);
        for (int i = 0; i + WarmPace.Breath <= frames.Count - 1; i++) Assert.That(frames.Skip(i).Take(WarmPace.Breath).Any(ms => ms == 0.0), Is.True);
        Assert.That(pace.Beyond(30.0), Is.Zero, "nothing is known before a quiet frame");
        for (int i = 0; i < 40; i++) pace.Quiet(8.0);
        Assert.That(pace.Beyond(11.0), Is.EqualTo(3.0).Within(1e-3));
    }

    [Test]
    public void AStopNamesWhatIsNewAndASlowMachineIsNotToldForever()
    {
        var lines = new StopLines();
        lines.New(new List<string> { "Boat/Sea " });
        Assert.That(lines.Looks(10f), Is.True);
        string told = lines.Told(1360.0, 412f, "at (1, 2, 3) at hour 15.5", "{before:1360.0_render:1350.0}", lines.New(new List<string> { "Boat/Sea ", "Boat/Skyline LIT" }));
        Assert.That(told, Is.EqualTo("STOP 1360 ms, 412 s after the start, at (1, 2, 3) at hour 15.5 {before:1360.0_render:1350.0}; 1 new to the eye since one could see: Boat/Skyline LIT"));
        Assert.That(lines.Looks(414f), Is.False);
        Assert.That(lines.Told(150.0, 414f, "", "", null), Does.Contain("not looked at"));
        Assert.That(lines.Told(150.0, 420f, "", "", lines.New(new List<string> { "Boat/Sea " })), Does.Contain("since 412 s"));
        while (lines.Tells) told = lines.Told(150.0, 500f, "", "", null);
        Assert.That(told, Does.EndWith("no more stops are told"));
    }
}

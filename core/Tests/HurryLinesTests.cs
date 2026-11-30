// A crew mate's line with each thing a hurry tells (C83): the same seed, kind and minute give the same line on every machine; a wind backing, veering, freshening and easing, dawn, dusk and a sign each have their own lines, short and plain; across the minutes of a passage every line of a kind is said.
using System.Collections.Generic;
using NUnit.Framework;

public class HurryLinesTests
{
    [Test]
    public void TheSameSeedKindAndMinuteGiveTheSameLine()
    {
        foreach (HurryLines.Kind k in System.Enum.GetValues(typeof(HurryLines.Kind)))
            for (double world = 0.0; world < 3600.0; world += 37.0)
                Assert.AreEqual(HurryLines.Say(1, k, world), HurryLines.Say(1, k, world + 0.0), k.ToString());
        Assert.AreEqual(HurryLines.Say(1, HurryLines.Kind.Backing, 600.0), HurryLines.Say(1, HurryLines.Kind.Backing, 659.9), "within a minute");
    }

    [Test]
    public void EachKindHasItsOwnShortLinesAndEveryOneIsSaid()
    {
        foreach (HurryLines.Kind k in System.Enum.GetValues(typeof(HurryLines.Kind)))
        {
            var lines = HurryLines.Lines[(int)k];
            Assert.GreaterOrEqual(lines.Length, 2, k.ToString());
            var said = new HashSet<string>();
            for (int minute = 0; minute < 200; minute++) said.Add(HurryLines.Say(7, k, minute * HurryLines.Minute));
            Assert.AreEqual(lines.Length, said.Count, k + ": every line said");
            foreach (var l in lines) Assert.LessOrEqual(l.Split(' ').Length, 7, l);
        }
    }

    [Test]
    public void TheKindIsWhatHappened()
    {
        Assert.AreEqual(HurryLines.Kind.Sign, HurryLines.KindOf(Hurry.Why.Sign, 10f, 2f, 90f, 2f, 90f));
        Assert.AreEqual(HurryLines.Kind.Dawn, HurryLines.KindOf(Hurry.Why.Light, 6f, 2f, 90f, 2f, 90f));
        Assert.AreEqual(HurryLines.Kind.Dusk, HurryLines.KindOf(Hurry.Why.Light, 18.5f, 2f, 90f, 2f, 90f));
        Assert.AreEqual(HurryLines.Kind.Backing, HurryLines.KindOf(Hurry.Why.Wind, 10f, 2f, 90f, 2f, 30f));
        Assert.AreEqual(HurryLines.Kind.Veering, HurryLines.KindOf(Hurry.Why.Wind, 10f, 2f, 350f, 2f, 50f));
        Assert.AreEqual(HurryLines.Kind.Freshening, HurryLines.KindOf(Hurry.Why.Wind, 10f, 2f, 90f, 3.2f, 100f));
        Assert.AreEqual(HurryLines.Kind.Easing, HurryLines.KindOf(Hurry.Why.Wind, 10f, 3f, 90f, 1.8f, 80f));
    }
}

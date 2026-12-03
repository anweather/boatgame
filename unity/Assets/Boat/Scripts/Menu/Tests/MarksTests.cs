using System.Collections.Generic;
using NUnit.Framework;

// The ring's marks (B08): every kind of handle has one, no two share one, and each one is drawn.
public class MarksTests
{
    [Test]
    public void EachGripHasItsOwnMark()
    {
        var seen = new Dictionary<Mark, Grip>();
        foreach (Grip g in System.Enum.GetValues(typeof(Grip)))
        {
            var m = Marks.Of(g);
            Assert.AreNotEqual(Mark.None, m, g + " has no mark");
            Assert.IsFalse(seen.ContainsKey(m), g + " shares its mark with " + (seen.ContainsKey(m) ? seen[m].ToString() : ""));
            seen[m] = g;
        }
    }

    [Test]
    public void EveryMarkIsDrawnAndNothingIsNothing()
    {
        foreach (Mark m in System.Enum.GetValues(typeof(Mark)))
        {
            if (m == Mark.None) { Assert.IsNull(Marks.Texture(m)); continue; }
            var t = Marks.Texture(m);
            Assert.IsNotNull(t, m + " is not drawn");
            int lit = 0;
            foreach (var c in t.GetPixels32()) if (c.a > 128) lit++;
            Assert.Greater(lit, 40, m + " is too faint to see");
        }
        Assert.AreEqual(Mark.None, Marks.For(null));
    }
}

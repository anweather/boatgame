// The cheaper grass at the settings menu's Detail low (F64, the user, 2026-12-11): four shells in place of eight there, today's eight at medium, the default, and high; the four reach as high as the eight and are each twice as deep, and end nearer (#1647).
using NUnit.Framework;

public class GrassFewTests
{
    [Test]
    public void OnlyDetailLowDrawsTheFewShells()
    {
        Assert.IsTrue(GrassPlan.FewAt(0));
        Assert.IsFalse(GrassPlan.FewAt(1));
        Assert.IsFalse(GrassPlan.FewAt(2));
        Assert.AreEqual(GrassPlan.Shells / 2, GrassPlan.FewShells);
    }

    [Test]
    public void OnlyTheFewShellsEndNearerAndFadeOverAsLongAShareOfTheirReach()
    {
        Assert.AreEqual((GrassPlan.FadeFrom, GrassPlan.Reach), GrassPlan.Seen(false));
        var (from, reach) = GrassPlan.Seen(true);
        Assert.Less(reach, GrassPlan.Reach);
        Assert.AreEqual(GrassPlan.FadeFrom / GrassPlan.Reach, from / reach, 1e-6f);
        Assert.Greater(reach, GrassPlan.MovedBy, "the patch is built again before its edge is reached");
    }
}

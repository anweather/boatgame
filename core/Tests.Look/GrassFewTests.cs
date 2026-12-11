// The cheaper grass at the settings menu's Detail low (F64, the user, 2026-12-11): four shells in place of eight there, today's eight at medium, the default, and high; the four reach as high as the eight and are each twice as deep.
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
}

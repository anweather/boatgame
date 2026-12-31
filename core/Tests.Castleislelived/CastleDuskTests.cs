using NUnit.Framework;

// The hours at which the castle island's lamps burn (#1823).
public class CastleDuskTests
{
    [Test]
    public void TheLampsBurnFromDuskTillTheMorning()
    {
        foreach (float day in new[] { 7f, 9f, 12f, 12.4f, 17f }) Assert.AreEqual(0f, CastleDusk.Dark(day), 0.001f, $"by day at {day}");
        foreach (float night in new[] { 18.4f, 21f, 23.9f, 0f, 3f, 5.5f }) Assert.AreEqual(1f, CastleDusk.Dark(night), 0.001f, $"by night at {night}");
        Assert.Greater(CastleDusk.Dark(18f), CastleDusk.Lit);
        Assert.Less(CastleDusk.Dark(17.4f), CastleDusk.Lit);
    }
}

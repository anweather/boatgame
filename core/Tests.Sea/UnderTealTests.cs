using NUnit.Framework;

// The teal water under the surface: off unless asked for, and at nothing the water and its falls are as they were.
public class UnderTealTests
{
    [TearDown]
    public void AsBefore() => UnderTeal.Strength = 0f;

    [Test]
    public void OffUnlessAskedFor()
    {
        Assert.That(UnderTeal.Asked(new[] { "Boat.exe" }), Is.EqualTo(0f));
        Assert.That(UnderTeal.Asked(new[] { "Boat.exe", UnderTeal.Flag }), Is.EqualTo(1f));
        Assert.That(UnderTeal.Asked(new[] { "Boat.exe", UnderTeal.Flag, "0.5" }), Is.EqualTo(0.5f));
        Assert.That(UnderTeal.Asked(new[] { "Boat.exe", AllLooks.Flag }), Is.EqualTo(0f));
    }

    [Test]
    public void OnlyTheGreenReachesDeeper()
    {
        UnderTeal.Strength = 0f;
        Assert.That(UnderTeal.Falls(0.4f, 1), Is.EqualTo(0.4f));
        UnderTeal.Strength = 1f;
        Assert.That(UnderTeal.Falls(0.4f, 0), Is.EqualTo(0.4f));
        Assert.That(UnderTeal.Falls(0.4f, 1), Is.EqualTo(0.4f * UnderTeal.GreenFallsSlower).Within(1e-6f));
    }
}

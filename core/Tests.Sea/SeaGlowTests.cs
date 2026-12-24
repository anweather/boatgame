using NUnit.Framework;

// The sea's own light at night, its switch and sums (SeaGlow): off unless asked for, never over whole, as strong as the plankton are thick, and what a stir lights gone within about a second at any frame rate.
public class SeaGlowTests
{
    [Test]
    public void OnWithNoSwitchLeftOutByItsNameAndNeverOverWhole()
    {
        Assert.That(SeaGlow.Strength(new[] { "Boat.exe" }), Is.EqualTo(1f));
        Assert.That(SeaGlow.Strength(new[] { "Boat.exe", "-not", "sea-glow" }), Is.EqualTo(0f));
        Assert.That(SeaGlow.Strength(new[] { "Boat.exe", "-sea-glow" }), Is.EqualTo(1f));
        Assert.That(SeaGlow.Strength(new[] { "Boat.exe", "-sea-glow", "-foam-torn" }), Is.EqualTo(1f));
        Assert.That(SeaGlow.Strength(new[] { "Boat.exe", "-sea-glow", "0.3" }), Is.EqualTo(0.3f));
        Assert.That(SeaGlow.Strength(new[] { "Boat.exe", "-sea-glow", "4" }), Is.EqualTo(1f));
        Assert.That(SeaGlow.Shown(0f, 1f).x, Is.EqualTo(0f));
    }

    [Test]
    public void AsStrongAsThePlanktonAreThick()
    {
        Assert.That(SeaGlow.Shown(1f, 0f).x, Is.EqualTo(0f));
        Assert.That(SeaGlow.Shown(0.5f, 0.5f).x, Is.EqualTo(0.25f));
        Assert.That(SeaGlow.Shown(1f, 3f).x, Is.EqualTo(1f));
    }

    [Test]
    public void OnlyThickWaterIsStainedByDay()
    {
        Assert.That(SeaGlow.Shown(1f, 0.4f).z, Is.EqualTo(0f));
        Assert.That(SeaGlow.Shown(0f, 1f).z, Is.EqualTo(0f));
        Assert.That(SeaGlow.Shown(1f, 0.95f).z, Is.EqualTo(1f));
    }

    [Test]
    public void WhereNobodySaysHowThickTheyAreTheSeaShinesByNightAndIsNotStainedByDay()
    {
        Assert.That(SeaGlow.Thickness, Is.Null);
        Assert.That(SeaGlow.Shown(1f, null).x, Is.EqualTo(1f));
        Assert.That(SeaGlow.Shown(0.3f, null).x, Is.EqualTo(0.3f));
        Assert.That(SeaGlow.Shown(1f, null).z, Is.EqualTo(0f));
    }

    [Test]
    public void AStirsLightIsGoneInAboutASecondAtAnyFrameRate()
    {
        float slow = 1f, fast = 1f;
        for (int i = 0; i < 30; i++) slow *= SeaGlow.WakeLeft(1f / 30f);
        for (int i = 0; i < 120; i++) fast *= SeaGlow.WakeLeft(1f / 120f);
        Assert.That(slow, Is.LessThan(0.15f));
        Assert.That(fast, Is.EqualTo(slow).Within(1e-4f));
    }
}

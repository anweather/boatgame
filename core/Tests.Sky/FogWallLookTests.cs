// A fog bank's wall is ragged only off the eye and over it (F36, FogWallLook): close round an eye standing in the bank, or under an eye over its top, it thins by height alone, so no tall blurred columns stand over the sea; seen from kilometres off it stands up to 2.5 times as tall, near it as before (B111).
using NUnit.Framework;

public class FogWallLookTests
{
    [Test]
    public void AWallCloseRoundTheEyeIsNotRagged()
    {
        Assert.That(FogWallLook.Ragged(0f, 30f, 80f), Is.EqualTo(0f));
        Assert.That(FogWallLook.Ragged(FogWallLook.RaggedFrom, 2f, 80f), Is.EqualTo(0f));
    }

    [Test]
    public void AWallWellOffAndOverTheEyeIsRagged()
    {
        Assert.That(FogWallLook.Ragged(600f, 2f, 80f), Is.EqualTo(1f));
        Assert.That(FogWallLook.Ragged(FogWallLook.RaggedFull, 30f, 80f), Is.EqualTo(1f));
        float half = FogWallLook.Ragged((FogWallLook.RaggedFrom + FogWallLook.RaggedFull) * 0.5f, 2f, 80f);
        Assert.That(half, Is.GreaterThan(0.2f).And.LessThan(0.8f));
    }

    [Test]
    public void AnEyeOverTheWallsTopSeesNoRaggedLine()
    {
        Assert.That(FogWallLook.Ragged(600f, 80f, 80f), Is.EqualTo(0f));
        Assert.That(FogWallLook.Ragged(600f, 300f, 80f), Is.EqualTo(0f));
        Assert.That(FogWallLook.Ragged(600f, 60f, 80f), Is.EqualTo(0.5f).Within(1e-5f));
    }

    [Test]
    public void AFarBankStandsTallerAndANearOneAsBefore()
    {
        Assert.That(FogWallLook.Tall(0f), Is.EqualTo(1f));
        Assert.That(FogWallLook.Tall(FogWallLook.TallFrom), Is.EqualTo(1f));
        Assert.That(FogWallLook.Tall(FogWallLook.TallFull), Is.EqualTo(FogWallLook.TallMost));
        Assert.That(FogWallLook.Tall(Fog.BankSeenFrom), Is.EqualTo(FogWallLook.TallMost));
        Assert.That(FogWallLook.Tall(2000f), Is.GreaterThan(FogWallLook.Tall(1500f)));
    }
}

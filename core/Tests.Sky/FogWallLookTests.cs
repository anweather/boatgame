// A fog bank's wall is ragged only off the eye and over it (F36, FogWallLook): close round an eye standing in the bank, or under an eye over its top, it thins by height alone, so no tall blurred columns stand over the sea; seen from kilometres off it stands up to 2.5 times as tall, near it as before (B111).
using NUnit.Framework;
using UnityEngine;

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

    [Test]
    public void ItsFootIsSoftOnlyToAnEyeThatLooksDownOnIt()
    {
        Assert.AreEqual(0f, FogWallLook.FootSoft(4f, 80f), "from a deck");
        Assert.AreEqual(1f, FogWallLook.FootSoft(230f, 200f), "from home's peak");
        float before = 0f;
        for (float up = 0f; up <= 300f; up += 1f)
        {
            float soft = FogWallLook.FootSoft(up, 200f);
            Assert.That(soft, Is.InRange(before, before + 0.02f), $"{up} m up");
            before = soft;
        }
    }

    [Test]
    public void ItIsDrawnRoundThroughEachWayLookedWithNoCornerThere()
    {
        var ways = new float[32];
        for (int k = 0; k < ways.Length; k++) ways[k] = 2000f + 900f * Mathf.Sin(k * Mathf.PI * 2f / ways.Length * 3f);
        int points = ways.Length * FogWallLook.Between;
        for (int k = 0; k < ways.Length; k++) Assert.AreEqual(ways[k], FogWallLook.Round(ways, k * FogWallLook.Between), 0.01f);
        float Corner(System.Func<int, float> at, int k, int n)
        {
            Vector2 P(int i) => new Vector2(Mathf.Sin(i * Mathf.PI * 2f / n), Mathf.Cos(i * Mathf.PI * 2f / n)) * at((i + n) % n);
            return Vector2.Angle(P(k) - P(k - 1), P(k + 1) - P(k));
        }
        float flats = 0f, round = 0f;
        for (int k = 0; k < ways.Length; k++) flats = Mathf.Max(flats, Corner(i => ways[i], k, ways.Length));
        for (int k = 0; k < points; k++) round = Mathf.Max(round, Corner(i => FogWallLook.Round(ways, i), k, points));
        Assert.That(round, Is.LessThan(0.6f * flats));
    }

    [Test]
    public void AnEyeWellOverItsTopSeesNoWallAndADeckSeesItWhole()
    {
        Assert.AreEqual(1f, FogWallLook.FromAloft(4f, 80f), "from a deck");
        Assert.AreEqual(1f, FogWallLook.FromAloft(90f, 200f), "a far bank from a low hill");
        Assert.AreEqual(0f, FogWallLook.FromAloft(230f, 200f), "from home's peak");
        Assert.AreEqual(0f, FogWallLook.FromAloft(900f, 200f), "from high up");
        float before = 1f;
        for (float up = 0f; up <= 300f; up += 1f)
        {
            float seen = FogWallLook.FromAloft(up, 200f);
            Assert.That(seen, Is.InRange(before - 0.02f, before), $"{up} m up");
            before = seen;
        }
    }
}

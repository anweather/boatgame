using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

// The sea discards inside a hull only in its SEA_KEPT_OUT variant, and that variant is on only while the eye is near the hull (F29): elsewhere the sea draws without a discard, which an Apple GPU needs to keep its hidden-surface removal.
public class SeaKeptOutTests
{
    static readonly GlobalKeyword Kept = GlobalKeyword.Create("SEA_KEPT_OUT");

    [TearDown]
    public void Off() => SeaKeptOut.Off();

    [Test]
    public void TheSeasDiscardIsAVariantOfItsOwn()
    {
        var sea = Shader.Find("Boat/Sea");
        Assert.IsNotNull(sea);
        Assert.AreEqual("SEA_KEPT_OUT", sea.keywordSpace.FindKeyword("SEA_KEPT_OUT").name);
    }

    [Test]
    public void TheDiscardIsOnOnlyWhileTheEyeIsNearTheHull()
    {
        var hull = new Vector3(100f, 0f, 200f);
        Assert.IsTrue(SeaKeptOut.InsideSeen(hull + new Vector3(40f, 8f, 0f), hull));
        Assert.IsFalse(SeaKeptOut.InsideSeen(hull + new Vector3(SeaKeptOut.InsideSeenWithin + 1f, 0f, 0f), hull));
        SeaKeptOut.Lies(Matrix4x4.identity, 30f, -3f, 4f, true);
        Assert.IsTrue(Shader.IsKeywordEnabled(Kept));
        SeaKeptOut.Lies(Matrix4x4.identity, 30f, -3f, 4f, false);
        Assert.IsFalse(Shader.IsKeywordEnabled(Kept));
        SeaKeptOut.Lies(Matrix4x4.identity, 30f, -3f, 4f, true);
        SeaKeptOut.Off();
        Assert.IsFalse(Shader.IsKeywordEnabled(Kept));
    }
}

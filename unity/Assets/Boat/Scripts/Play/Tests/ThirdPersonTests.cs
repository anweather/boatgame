// The third person view's plan (B244, ThirdPerson): behind and above the eyes along the look, pulled in short of what is in the way with room to spare, never through it, eased back out, kept over the sea, inside a hut's wall and under its wall top, and cut by a sail's cloth; at a helm further back and higher, so one's own head sits well under the look (P04); turned on, it begins where it belongs, not at the eyes (P04); flying, one's own body drawn only for a camera clear of it (P03).
using NUnit.Framework;
using UnityEngine;

public class ThirdPersonTests
{
    static void Near(Vector3 want, Vector3 got) => Assert.Less((want - got).magnitude, 1e-3f, $"want {want}, got {got}");

    [Test]
    public void TheCameraIsBehindAndAboveTheEyesLookingTheSameWay()
    {
        var eyes = new Vector3(2f, 1.6f, 5f);
        Near(eyes + new Vector3(0f, ThirdPerson.Over, -ThirdPerson.Back), ThirdPerson.Wanted(eyes, Quaternion.identity));
        Near(eyes + new Vector3(-ThirdPerson.Back, ThirdPerson.Over, 0f), ThirdPerson.Wanted(eyes, Quaternion.Euler(0f, 90f, 0f)));
        var down = ThirdPerson.Wanted(eyes, Quaternion.Euler(45f, 0f, 0f));
        Assert.Greater(down.y, eyes.y + ThirdPerson.Over + 2f);
    }

    [Test]
    public void SomethingInTheWayPullsItInShortOfItNeverThrough()
    {
        Assert.AreEqual(ThirdPerson.Back, ThirdPerson.Allowed(ThirdPerson.Back, 10f), 1e-5f);
        Assert.AreEqual(1.2f - ThirdPerson.Room, ThirdPerson.Allowed(ThirdPerson.Back, 1.2f), 1e-5f);
        Assert.AreEqual(0f, ThirdPerson.Allowed(ThirdPerson.Back, 0.1f), 1e-5f);
    }

    [Test]
    public void PulledInAtOnceEasedBackOut()
    {
        Assert.AreEqual(0.8f, ThirdPerson.Eased(3f, 0.8f, 0.016f), 1e-5f);
        float back = 0.8f;
        back = ThirdPerson.Eased(back, 3f, 0.016f);
        Assert.Greater(back, 0.8f);
        Assert.Less(back, 1f);
        for (int i = 0; i < 120; i++) back = ThirdPerson.Eased(back, 3f, 0.016f);
        Assert.AreEqual(3f, back, 0.01f);
    }

    [Test]
    public void AtAHelmItStandsFurtherBackAndHigherSoTheHeadSitsUnderTheLook()
    {
        Assert.Greater(ThirdPerson.BackFor(true), ThirdPerson.BackFor(false));
        Assert.AreEqual(ThirdPerson.Back, ThirdPerson.BackFor(true, true), "on a walked deck it stays inboard of her rail");
        Assert.Greater(ThirdPerson.OverFor(true), ThirdPerson.OverFor(false));
        Assert.AreEqual(ThirdPerson.Back, ThirdPerson.BackFor(false));
        Assert.AreEqual(ThirdPerson.Over, ThirdPerson.OverFor(false));
        Assert.GreaterOrEqual(Mathf.Atan2(ThirdPerson.HelmOver, ThirdPerson.HelmBack) * Mathf.Rad2Deg, 12f);
        Assert.GreaterOrEqual(Mathf.Atan2(ThirdPerson.HelmOver, ThirdPerson.Back) * Mathf.Rad2Deg, 12f);
    }

    [Test]
    public void TurnedOnItBeginsWhereItBelongsNotAtTheEyes()
    {
        Assert.AreEqual(ThirdPerson.HelmBack, ThirdPerson.Begun(0f, ThirdPerson.HelmBack, false, 0.016f), 1e-5f);
        Assert.AreEqual(1.2f, ThirdPerson.Begun(3f, 1.2f, true, 0.016f), 1e-5f);
        Assert.Less(ThirdPerson.Begun(0.8f, 3f, true, 0.016f), 1f);
    }

    [Test]
    public void NeverUnderTheSea()
    {
        Near(new Vector3(1f, 0.2f + ThirdPerson.AboveSea, 2f), ThirdPerson.OverTheSea(new Vector3(1f, -1f, 2f), 0.2f));
        Near(new Vector3(1f, 3f, 2f), ThirdPerson.OverTheSea(new Vector3(1f, 3f, 2f), 0.2f));
    }

    [Test]
    public void InAHutItStaysInsideTheWallAndUnderItsTop()
    {
        var middle = new Vector3(10f, 0f, 10f);
        var from = middle + new Vector3(0f, 2f, 0f);
        Assert.AreEqual(3f, ThirdPerson.InRoom(from, Vector3.back, 5f, middle, 3f, 2.5f), 1e-4f);
        Assert.AreEqual(1f, ThirdPerson.InRoom(from, Vector3.back, 1f, middle, 3f, 2.5f), 1e-4f);
        var up = new Vector3(0f, 0.6f, -0.8f);
        Assert.AreEqual(0.5f / 0.6f, ThirdPerson.InRoom(from, up, 5f, middle, 3f, 2.5f), 1e-4f);
        Assert.AreEqual(4f, ThirdPerson.InRoom(middle + new Vector3(0f, 2f, 1f), Vector3.back, 5f, middle, 3f, 2.5f), 1e-4f);
    }

    [Test]
    public void ASailsClothCutsTheWayBack()
    {
        var cloth = new Vector3[9];
        for (int j = 0; j <= 2; j++)
            for (int i = 0; i <= 2; i++)
                cloth[j * 3 + i] = new Vector3(-1f + i, j, 0f);
        Assert.AreEqual(0.25f, ThirdPerson.GridCut(new Vector3(0.2f, 1f, -1f), new Vector3(0.2f, 1f, 3f), cloth, 2, 2), 1e-4f);
        Assert.AreEqual(float.PositiveInfinity, ThirdPerson.GridCut(new Vector3(3f, 1f, -1f), new Vector3(3f, 1f, 3f), cloth, 2, 2));
        Assert.AreEqual(float.PositiveInfinity, ThirdPerson.GridCut(new Vector3(0.2f, 1f, -3f), new Vector3(0.2f, 1f, -1f), cloth, 2, 2));
    }

    [Test]
    public void FlyingTheBodyIsDrawnOnlyForACameraClearOfIt()
    {
        var eyes = new Vector3(0f, 20f, 0f);
        var feet = eyes + new Vector3(0f, 0f, -1.62f);
        var behindAndOver = ThirdPerson.Wanted(eyes, Quaternion.identity);
        Assert.IsTrue(ThirdPerson.BodyShown(true, true, behindAndOver, eyes, feet));
        Assert.IsFalse(ThirdPerson.BodyShown(true, false, eyes, eyes, feet));
        Assert.IsFalse(ThirdPerson.BodyShown(true, true, eyes + new Vector3(0.1f, 0.2f, -0.8f), eyes, feet));
        Assert.IsTrue(ThirdPerson.BodyShown(false, false, eyes, eyes, feet));
        Assert.IsTrue(ThirdPerson.BodyShown(false, true, eyes + new Vector3(0f, 0f, -0.8f), eyes, feet));
        Assert.AreEqual(1f, ThirdPerson.OffTheBody(feet - new Vector3(0f, 0f, 1f), eyes, feet), 1e-4f);
        Assert.AreEqual(0.5f, ThirdPerson.OffTheBody(eyes + new Vector3(0f, 0.5f, -1f), eyes, feet), 1e-4f);
        Assert.AreEqual(0.3f, ThirdPerson.OffTheBody(eyes + new Vector3(0.3f, 0f, 0f), eyes, eyes), 1e-4f);
    }
}

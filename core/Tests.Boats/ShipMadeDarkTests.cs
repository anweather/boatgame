// The ship's inside as dark as she is built (ShipMadeDark): her hold is black, her lower deck has the hatch's and the ports' little day, her stern room its windows', and on her deck and round her nothing changes.
using System;
using NUnit.Framework;
using UnityEngine;

public class ShipMadeDarkTests
{
    static readonly Lazy<DarkBox> Box = new(() => ShipMadeDark.Laid(new ShipDress()));

    static float Sky(float x, float y, float z) => Box.Value.At(new Vector3(x, y, z)).sky;

    [Test]
    public void TheHoldIsBlackAndTheLowerDeckNearlySo()
    {
        Assert.Less(Sky(0f, -3.4f, 6f), 0.01f, "the hold");
        Assert.Less(Sky(1.1f, -1.2f, -4f), 0.12f, "the lower deck");
        Assert.Greater(Sky(1.1f, -1.2f, -4f), 0.0005f, "but not black");
    }

    [Test]
    public void TheSternRoomIsLighterByItsWindowsAndItsDoorThanBetweenThem()
    {
        float between = Sky(0f, 1f, -11f);
        TestContext.Out?.WriteLine($"by the windows {Sky(0f, 1f, -12.6f)}, between {between}, by the door {Sky(0f, 1f, -9f)}");
        Assert.Greater(Sky(0f, 1f, -12.6f), between);
        Assert.Greater(Sky(0f, 1f, -9f), between);
    }

    [Test]
    public void ByDayThereIsLightToWorkByOnTheLowerDeckAndNoneInTheHold()
    {
        float hold = Sky(0f, -3.4f, 6f);
        Box.Value.Sum(null, 1f);
        try
        {
            foreach (float z in new[] { -4f, 0f, 4.35f })
            {
                float here = Sky(1.1f, -1.2f, z);
                TestContext.Out?.WriteLine($"the lower deck at {z}: {here}, seen {here * EyeOpens.Wanted(1f, here, 0f, 1f)}");
                Assert.Greater(here * EyeOpens.Wanted(1f, here, 0f, 1f), 0.2f, $"at {z}");
            }
            Assert.AreEqual(hold, Sky(0f, -3.4f, 6f), "the hold keeps its dark");
            Assert.AreEqual(1f, Sky(0f, 3f, 1f), "and her deck its light");
        }
        finally
        {
            Box.Value.Sum(null);
        }
    }

    [Test]
    public void OnDeckAndBesideHerItIsAsItWas()
    {
        Assert.AreEqual(1f, Sky(0f, 3f, 1f));
        Assert.AreEqual(1f, Sky(3.9f, 1f, 0f));
    }

    [Test]
    public void ItStaysSmall() => Assert.Less(Box.Value.Count * (long)DarkBox.BytesACell, 2_000_000);
}

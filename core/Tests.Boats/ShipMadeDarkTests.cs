// The ship's inside as dark as she is built (ShipMadeDark): her hold is black, her lower deck has the hatch's and the ports' little day, her stern room its windows', and on her deck and round her nothing changes.
using System;
using System.IO;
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
    public void OnDeckAndBesideHerItIsAsItWas()
    {
        Assert.AreEqual(1f, Sky(0f, 3f, 1f));
        Assert.AreEqual(1f, Sky(3.9f, 1f, 0f));
    }

    [Test]
    public void ItStaysSmall() => Assert.Less(Box.Value.Count * (long)DarkBox.BytesACell, 2_000_000);

    const string LayAnew = "lay it anew: dotnet run --project core/Experiments/E0647 -c Release -- light unity/Assets/Resources/ShipLight";

    static readonly Lazy<byte[]> Shipped = new(() =>
    {
        var at = new DirectoryInfo(AppContext.BaseDirectory);
        while (at != null && !Directory.Exists(Path.Combine(at.FullName, "unity", "Assets"))) at = at.Parent;
        return File.ReadAllBytes(Path.Combine(at.FullName, "unity", "Assets", "Resources", ShipMadeDark.Folder, ShipMadeDark.File + ".bytes"));
    });

    [Test]
    public void TheLightThatComesWithTheGameWasLaidFromTheShipAsSheIsBuilt() =>
        Assert.That(DarkBoxKept.Off(ShipMadeDark.Read(Shipped.Value).mark, DarkBoxKept.Mark(ShipMadeDark.Place(ShipMadeDark.New))), Is.LessThan(DarkBoxKept.SameMark), LayAnew);

    [Test]
    public void TheLightThatComesWithTheGameIsWhatIsLaidAnew()
    {
        DarkBox kept = ShipMadeDark.Read(Shipped.Value).box, anew = ShipMadeDark.Laid(ShipMadeDark.New);
        Assert.AreEqual((anew.low, anew.size, anew.across, anew.up, anew.deep), (kept.low, kept.size, kept.across, kept.up, kept.deep), LayAnew);
        CollectionAssert.AreEqual(anew.Indoors, kept.Indoors, LayAnew);
        double off = 0;
        for (int i = 0; i < kept.Count; i++) off += Math.Abs(kept.light[i].a - anew.light[i].a);
        Assert.Less(off / kept.Count, 2.0, LayAnew);
    }

    [Test]
    public void OnlyHerFirstRoomsAreTheSameInEveryGame()
    {
        Assert.IsTrue(ShipMadeDark.SameInEveryGame(new ShipStory().Dress()));
        var named = new ShipStory();
        named.Call("TERN");
        Assert.IsTrue(ShipMadeDark.SameInEveryGame(named.Dress()), "her name is on her outside");
        var called = new ShipStory();
        called.CallAt("bells");
        Assert.IsFalse(ShipMadeDark.SameInEveryGame(called.Dress()));
    }
}

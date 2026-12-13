using NUnit.Framework;
using UnityEngine;

// A view given a wind shows that wind's sea (B393), the same whatever view came before it (B411): a hand-set sea eases toward its wind only as the world's clock runs, and a still holds the clock, so a view that sets the wind settles the sea to it the frame before its shot, as waves=1 does.
public class ViewSeaTests
{
    [Test]
    public void AViewGivenAWindSettlesTheSeaBeforeItsShot()
    {
        Assert.That(ViewTaker.SettlesTheSea(new ViewSpec { wind = 5.5f }), Is.True, "a still in a storm's wind shows the storm's sea, not the sea of before");
        Assert.That(ViewTaker.SettlesTheSea(new ViewSpec { waves = true }), Is.True);
        Assert.That(ViewTaker.SettlesTheSea(new ViewSpec()), Is.False, "a view whose weather drives the sea keeps the sea it has");
    }

    [Test]
    public void AViewGivenAWindGetsTheWholeSeaFromItsWindAlone()
    {
        var w = SeaWeather.OfWind(4f);
        Assert.That(w.windStrength, Is.EqualTo(4f));
        var d = SeaWeather.Default;
        d.windStrength = 4f;
        Assert.That(w, Is.EqualTo(d), "the wind's way, its gusts and the swell a view does not name are the default's, not what the view before left");
        Assert.That(w.seaBelow, Is.Zero);
        Assert.That(w.still, Is.Zero);
    }
}

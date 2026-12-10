using NUnit.Framework;

// A view given a wind shows that wind's sea (B393): a hand-set sea eases toward its wind only as the world's clock runs, and a still holds the clock, so a view that sets the wind settles the sea to it the frame before its shot, as waves=1 does.
public class ViewSeaTests
{
    [Test]
    public void AViewGivenAWindSettlesTheSeaBeforeItsShot()
    {
        Assert.That(ViewTaker.SettlesTheSea(new ViewSpec { wind = 5.5f }), Is.True, "a still in a storm's wind shows the storm's sea, not the sea of before");
        Assert.That(ViewTaker.SettlesTheSea(new ViewSpec { waves = true }), Is.True);
        Assert.That(ViewTaker.SettlesTheSea(new ViewSpec()), Is.False, "a view whose weather drives the sea keeps the sea it has");
    }
}

using NUnit.Framework;
using UnityEngine;

// The trees' and plants' stand-ins (F49, TreeLevels): the lines stand where the plan put them (the forest whole to 240 m, a palm to 180 m (the user's, 2026-12-12; 280 m before, as the old palms were seen with the LoD bias of 2), the low growth out at 110 m, an island's small plants at 90 m and the rest at 220 m); a share moves to its level over FadeSeconds and no faster, and takes it at once when out of the view; at every share of a cross-fade the whole's band and the plain's meet with no gap and no overlap and together keep what is shown; a palm's three bands (whole, plain and, past 600 m, distant, C158) meet the same way at every pair of shares, even both fading at once; a band rides a place's bottom row without moving any point drawn by it, and a place untouched keeps every pixel.
public class TreeLevelsTests
{
    [Test]
    public void TheLinesStandWhereThePlanPutThem()
    {
        Assert.That(TreeLevels.ForestWholeTo, Is.EqualTo(240f));
        Assert.That(TreeLevels.PalmWholeTo, Is.EqualTo(180f));
        Assert.That(TreeLevels.LowGrowthTo, Is.EqualTo(110f));
        Assert.That(TreeLevels.PlantsLowTo, Is.LessThan(TreeLevels.PlantsHighTo));
        Assert.That(TreeLevels.ShrubWholeTo, Is.LessThan(TreeLevels.LowGrowthTo));
        Assert.That(TreeLevels.LowGrowthTo, Is.LessThan(TreeLevels.ForestWholeTo));
    }

    [Test]
    public void AShareMovesOverTheFadeAndNoFaster()
    {
        bool off = TreeLevels.Off;
        TreeLevels.Off = false;
        try
        {
            float share = 1f;
            int frames = 0;
            while (share > 0f && frames < 1000)
            {
                share = TreeLevels.Toward(share, false, 1f / 60f);
                frames++;
            }
            Assert.That(frames, Is.EqualTo(Mathf.RoundToInt(TreeLevels.FadeSeconds * 60f)).Within(1));
            Assert.That(TreeLevels.Toward(0.5f, true, 0f), Is.EqualTo(0.5f));
            Assert.That(TreeLevels.Toward(0.3f, true, -1f), Is.EqualTo(1f), "out of the view: at once");
            TreeLevels.Off = true;
            Assert.That(TreeLevels.Toward(1f, false, 1f / 60f), Is.EqualTo(0f), "off: at once, as before");
        }
        finally
        {
            TreeLevels.Off = off;
        }
    }

    [Test]
    public void TheTwoBandsMeetAndKeepWhatIsShown()
    {
        for (int s = 0; s <= 10; s++)
            for (int w = 0; w <= 10; w++)
            {
                float shown = s / 10f, whole = w / 10f;
                var a = TreeLevels.Whole(shown, whole);
                var b = TreeLevels.Plain(shown, whole);
                Assert.That(a.x, Is.Zero);
                Assert.That(b.x, Is.EqualTo(a.y).Within(1e-6f), "they meet");
                Assert.That(b.y, Is.EqualTo(shown).Within(1e-6f), "together they keep what is shown");
                Assert.That(a.y - a.x + b.y - b.x, Is.EqualTo(shown).Within(1e-6f));
            }
        Assert.That(TreeLevels.Full(TreeLevels.Whole(1f, 1f)), Is.True);
        Assert.That(TreeLevels.Drawn(TreeLevels.Plain(1f, 1f)), Is.False);
        Assert.That(TreeLevels.Drawn(TreeLevels.Whole(0f, 1f)), Is.False);
    }

    [Test]
    public void ABandRidesAPlaceWithoutMovingIt()
    {
        var place = Matrix4x4.TRS(new Vector3(10f, 2f, -4f), Quaternion.Euler(0f, 37f, 0f), new Vector3(1.3f, 1.3f, 1.3f));
        Assert.That(TreeLevels.BandOf(place).x, Is.Zero, "untouched: every pixel");
        Assert.That(TreeLevels.BandOf(place).y, Is.EqualTo(1f));
        var banded = TreeLevels.Banded(place, new Vector2(0.25f, 0.75f));
        Assert.That(TreeLevels.BandOf(banded).x, Is.EqualTo(0.25f));
        Assert.That(TreeLevels.BandOf(banded).y, Is.EqualTo(0.75f).Within(1e-6f));
        var p = new Vector3(0.5f, 6f, -1f);
        Assert.That((banded.MultiplyPoint3x4(p) - place.MultiplyPoint3x4(p)).magnitude, Is.LessThan(1e-6f));
    }

    [Test]
    public void APalmsThreeBandsMeetWithNoGapAndNoOverlapAtEveryShare()
    {
        Assert.That(TreeLevels.PalmPlainTo, Is.GreaterThan(TreeLevels.PalmWholeTo * 2f));
        for (int a = 0; a <= 10; a++)
            for (int b = 0; b <= 10; b++)
            {
                float whole = a / 10f, distant = b / 10f;
                var w = TreeLevels.Whole(1f, whole);
                var p = TreeLevels.Plain(1f, whole, distant);
                var d = TreeLevels.Distant(1f, whole, distant);
                Assert.That(w.x, Is.EqualTo(0f));
                Assert.That(p.x, Is.EqualTo(w.y), $"whole {whole}, distant {distant}");
                Assert.That(d.x, Is.EqualTo(p.y), $"whole {whole}, distant {distant}");
                Assert.That(d.y, Is.EqualTo(1f));
                Assert.That(p.y, Is.GreaterThanOrEqualTo(p.x));
                if (a == 0 && b == 0) Assert.That(TreeLevels.Full(p), Is.True, "plain alone between the lines");
                if (a == 0 && b == 10) Assert.That(TreeLevels.Full(d), Is.True, "distant alone past PalmPlainTo");
                if (a == 0 && b < 10) Assert.That(d.y - d.x, Is.EqualTo(distant).Within(1e-6f));
            }
        Assert.That(TreeLevels.Plain(1f, 0.3f, 0f), Is.EqualTo(TreeLevels.Plain(1f, 0.3f)), "no distant share: the plain band as before");
    }
}

// The great storm heard (#1628, #1648): how loud each of its sounds is by the storm's own hour (the low note that only grows until the door shuts, the roar over the wind before every push, the eye's silence, the hill from behind, rain outlasting the wind, a hut's walls and its thatch going), and its recipes, whole, the same every time and with no jump at a loop's seam.
using System;
using System.Linq;
using NUnit.Framework;

[NonParallelizable]
public class StormHeardTests
{
    static readonly StormShape shape = StormShape.Default;

    static StormHeard.Levels At(float since) => StormHeard.At(shape, since);

    [Test]
    public void EveryLevelIsAPlainLoudnessAtEveryHour()
    {
        for (float t = -300f; t < shape.Over + 300f; t += 0.5f)
        {
            var l = At(t);
            foreach (float v in new[] { l.low, l.roar, l.hill, l.wind, l.pressed, l.shriek, l.rain, l.lash, l.surf, l.drips, l.thatch })
            {
                Assert.IsFalse(float.IsNaN(v), $"at {t}");
                Assert.GreaterOrEqual(v, 0f, $"at {t}");
                Assert.LessOrEqual(v, 1.3f, $"at {t}");
            }
        }
    }

    [Test]
    public void TheLowNoteOnlyGrowsUntilTheDoorShuts()
    {
        float last = At(-StormHeard.LowFrom).low;
        Assert.AreEqual(0f, last, 1e-5f);
        for (float t = -StormHeard.LowFrom; t <= shape.EyeFrom - StormShape.Edge; t += 1f)
        {
            Assert.GreaterOrEqual(At(t).low, last - 1e-5f, $"at {t}");
            last = At(t).low;
        }
        Assert.Greater(At(-10f).low, 5f * At(-70f).low);
        Assert.AreEqual(0f, At(shape.EyeFrom).low, 1e-4f);
    }

    [Test]
    public void EachPushIsLedByItsRoarWhileTheWindIsStillInTheLull()
    {
        foreach (int push in new[] { 1, 2, 4 })
        {
            float strikes = shape.PushFrom(push), lull = strikes - (push < 3 ? 34f : 60f);
            Assert.Greater(At(strikes - 18f).roar, 2.5f * At(lull).roar, $"push {push}");
            Assert.Less(At(strikes - 18f).wind, 0.72f, $"push {push}");
            Assert.Greater(At(strikes + 15f).pressed, 1.7f * At(lull).pressed, $"push {push}");
        }
    }

    [Test]
    public void TheEyeIsStillAndTheHillRoarsBeforeTheWindIsBack()
    {
        var still = At(shape.EyeFrom + 45f);
        foreach (float v in new[] { still.low, still.roar, still.hill, still.wind, still.shriek, still.rain }) Assert.Less(v, 0.01f);
        Assert.Greater(still.drips, 0.95f);
        var before = At(shape.EyeTo - 15f);
        Assert.Greater(before.hill, 0.25f);
        Assert.Greater(before.hill, 5f * At(shape.EyeTo - 60f).hill);
        Assert.Less(before.wind, 0.01f);
        Assert.AreEqual(0f, At(shape.rise).hill);
    }

    [Test]
    public void TheWindDiesBeforeTheRainAndThenItDrips()
    {
        var late = At(shape.SecondTo + shape.tail * 0.75f);
        Assert.Less(late.wind, 0.02f);
        Assert.Greater(late.rain, 0.4f);
        Assert.Greater(At(shape.Over).drips, 0.95f);
        Assert.Less(At(shape.Over).rain, 0.01f);
    }

    [Test]
    public void AHutHoldsTheStormOutUntilItsThatchGoes()
    {
        Assert.Greater(StormHeard.RoofGoes, shape.PushFrom(1));
        Assert.Less(StormHeard.RoofGoes, shape.PushFrom(2));
        Assert.AreEqual(StormHeard.WallsHz, StormHeard.IndoorsHz(0f), 0.5f);
        Assert.AreEqual(StormHeard.BareHz, StormHeard.IndoorsHz(400f), 1f);
        Assert.Less(StormHeard.IndoorsShare(0f), StormHeard.IndoorsShare(400f));
    }

    [Test]
    public void EveryStormSoundIsWholeAndTheSameEachTime()
    {
        foreach (var r in StormHeard.All)
        {
            bool loops = StormHeard.Loops.Contains(r);
            var a = loops ? r.Looped() : r.Once();
            Assert.AreEqual((int)(r.seconds * Noise.Rate), a.Length, r.name);
            CollectionAssert.AreEqual(a, loops ? r.Looped() : r.Once(), r.name);
            Assert.IsFalse(a.Any(v => float.IsNaN(v)), r.name);
            Assert.LessOrEqual(a.Max(v => Math.Abs(v)), Noise.Top + 1e-4f, r.name);
            Assert.Greater(a.Max(v => Math.Abs(v)), 0.2f, r.name);
            if (!loops) continue;
            float most = 0f;
            for (int i = 1; i < a.Length; i++) most = Math.Max(most, Math.Abs(a[i] - a[i - 1]));
            Assert.LessOrEqual(Math.Abs(a[0] - a[a.Length - 1]), most, r.name);
        }
    }

    [Test]
    public void LightRainIsNeverABrokenLoudness()
    {
        bool was = NewSounds.On;
        try
        {
            NewSounds.On = true;
            for (int i = 0; i <= 200000; i++) Assert.IsFalse(float.IsNaN(SeaRecipes.RainLightLoud(i / 200000f)), $"rain {i / 200000f}");
        }
        finally
        {
            NewSounds.On = was;
        }
    }
}

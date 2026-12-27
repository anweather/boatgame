// The weeds in paving are drawn near by only (PavingWeeds, #1769): fewer all the way out, each shrinking before it goes, none smaller than a few dots, and no line where they end.
using System.Linq;
using NUnit.Framework;

public class PavingWeedsTests
{
    static readonly float Dot = PavingWeeds.DotOf(60f, 1080f);

    static float Share(float away) => Enumerable.Range(0, 400).Average(k => PavingWeeds.Shown(0.3f + 0.7f * (k * 7 % 400) / 400f, k / 400f, away, Dot));

    [Test]
    public void TheyGrowFewerWithDistanceAndEndAtNoLine()
    {
        float before = Share(0.5f);
        Assert.Greater(before, 0.9f);
        for (float away = 1f; away <= 40f; away += 0.5f)
        {
            float now = Share(away);
            Assert.LessOrEqual(now, before + 1e-4f, $"at {away} m");
            Assert.Less(before - now, 0.09f, $"a line at {away} m");
            before = now;
        }
        Assert.AreEqual(0f, Share(PavingWeeds.Farthest));
    }

    [Test]
    public void NoneIsDrawnSmallerThanAFewDots()
    {
        foreach (float size in new[] { 0.25f, 0.6f, 1f })
            for (float away = 1f; away < 60f; away += 1f)
                if (size * PavingWeeds.Tall / away < PavingWeeds.FewDots * Dot) Assert.AreEqual(0f, PavingWeeds.Shown(size, 1f, away, Dot));
    }

    [Test]
    public void ACoarserScreenOrAWiderViewShowsThemLessFar()
    {
        Assert.Less(PavingWeeds.ReachOf(0.6f, 1f, PavingWeeds.DotOf(60f, 540f)), PavingWeeds.ReachOf(0.6f, 1f, Dot));
        Assert.Less(PavingWeeds.ReachOf(0.6f, 1f, PavingWeeds.DotOf(90f, 1080f)), PavingWeeds.ReachOf(0.6f, 1f, Dot));
    }
}

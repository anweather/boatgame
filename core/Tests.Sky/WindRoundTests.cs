// The wind close by upright rock (brief 427): nearly still behind a needle for four of its widths and back by ten, its edges swinging; a little harder at its flanks; between two needles harder the narrower and the straighter it blows in; in a chasm turned along it, and next to none where it blows across; each gap has a note of its own, lower the wider, silent in a light air; and with no needles the wind shadow is as it was.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class WindRoundTests
{
    static readonly Vector2 South = new(0f, -1f), East = new(1f, 0f);

    static WindRound Needles(params (float x, float z, float round)[] at) => WindRound.Between(at.Select(a => new WindRound.Post(new Vector2(a.x, a.z), a.round, 200f)).ToList());

    static float Mean(WindRound r, Vector2 at, Vector2 toward) => Enumerable.Range(0, 60).Average(k => r.At(at, toward, 1000.0 + 3.7 * k).share);

    [Test]
    public void BehindANeedleItIsNearlyStillForFourWidthsAndBackByTen()
    {
        var r = Needles((0f, 0f, 20f));
        for (float widths = 1f; widths <= 3.5f; widths += 0.5f) Assert.Less(Mean(r, South * widths * 40f, South), 0.45f, $"{widths} widths behind");
        Assert.That(Mean(r, South * 280f, South), Is.InRange(0.4f, 0.95f));
        Assert.AreEqual(1f, r.At(South * 401f, South, 5.0).share, 1e-4f);
        Assert.AreEqual(1f, r.At(-South * 60f, South, 5.0).share, 1e-4f, "up the wind of it");
        Assert.Greater(Mean(r, new Vector2(30f, 0f), South), 1.05f, "at its flank");
    }

    [Test]
    public void TheWakesEdgesSwing()
    {
        var r = Needles((0f, 0f, 20f));
        var at = Enumerable.Range(0, 40).Select(k => r.At(new Vector2(22f, -90f), South, k * 1.0)).ToList();
        Assert.Greater(at.Max(a => a.share) - at.Min(a => a.share), 0.3f, "no gusts");
        Assert.Greater(at.Max(a => a.turn), 6f);
        Assert.Less(at.Min(a => a.turn), -6f);
        for (int k = 1; k < 400; k++) Assert.Less(Mathf.Abs(r.At(new Vector2(22f, -90f), South, 1e6 + k * 0.05).share - r.At(new Vector2(22f, -90f), South, 1e6 + (k - 1) * 0.05).share), 0.03f, "it jumps");
    }

    [Test]
    public void BetweenTwoNeedlesItBlowsHarderTheNarrowerAndTheStraighter()
    {
        WindRound wide = Needles((-60f, 0f, 25f), (60f, 0f, 25f)), narrow = Needles((-37f, 0f, 25f), (37f, 0f, 25f));
        Assert.AreEqual(1, wide.gaps.Count);
        Assert.AreEqual(24f, narrow.gaps[0].wide, 0.01f);
        Assert.Greater(narrow.At(Vector2.zero, South, 3.0).share, wide.At(Vector2.zero, South, 3.0).share + 0.05f);
        Assert.Greater(narrow.At(Vector2.zero, South, 3.0).share, 1.12f);
        var aslant = new Vector2(0.92f, -0.39f).normalized;
        Assert.Less(narrow.At(Vector2.zero, aslant, 3.0).share, narrow.At(Vector2.zero, South, 3.0).share);
        Assert.AreEqual(0, Needles((-37f, 0f, 25f), (0f, 0f, 5f), (37f, 0f, 25f)).gaps.Count(g => g.middle.magnitude < 1f), "a needle stands in it");
    }

    [Test]
    public void InAChasmItIsTurnedAlongItAndAcrossItThereIsNextToNone()
    {
        var chasm = new WindRound(new List<WindRound.Post>(), new List<WindRound.Gap> { new(Vector2.zero, new Vector2(0f, 1f), 30f, 400f) });
        var (share, turn, _) = chasm.At(new Vector2(3f, 100f), new Vector2(0.5f, -0.866f), 9.0);
        Assert.AreEqual(-30f, turn, 1f, "not turned along it");
        Assert.AreEqual(StreetWind.Squeezed(30f), share, 0.03f);
        Assert.Less(chasm.At(new Vector2(3f, 100f), East, 9.0).share, 0.12f);
        Assert.AreEqual((1f, 0f, 0f), chasm.At(new Vector2(60f, 0f), East, 9.0));
    }

    [Test]
    public void EveryGapHasItsOwnNoteLowInTheWindAlone()
    {
        var r = Needles((-37f, 0f, 25f), (37f, 0f, 25f), (150f, 0f, 30f), (150f, 95f, 28f));
        Assert.AreEqual(r.gaps.Count, r.gaps.Select(g => Mathf.RoundToInt(g.Hz * 10f)).Distinct().Count());
        foreach (var g in r.gaps) Assert.That(g.Hz, Is.InRange(WindRound.LowestHz, WindRound.HighestHz));
        var two = r.gaps.OrderBy(g => g.wide).ToList();
        for (int k = 1; k < two.Count; k++) Assert.Less(two[k].Hz, two[k - 1].Hz, "the wider the lower");
        Assert.AreEqual(0f, WindRound.Sings(r.gaps[0], South, 2f), "it sings in a light air");
        Assert.Greater(WindRound.Sings(r.gaps[0], South, 12f), 0.5f);
        Assert.AreEqual(0f, WindRound.Sings(r.gaps[0], East, 12f), 1e-3f);
        var loud = new (int gap, float loud)[2];
        r.Loudest(new Vector2(10f, -20f), South, 12f, loud);
        Assert.AreEqual(0, loud[0].gap);
        Assert.GreaterOrEqual(loud[0].loud, loud[1].loud);
    }

    [Test]
    public void WithNoNeedlesTheWindShadowIsAsItWasAndWithThemItHoldsBoth()
    {
        var hill = new WindShadow.Hill { top = Vector2.zero, centre = Vector2.zero, turned = East, high = 60f, whole = 1f, half = 200f, stretch = 1f, seed = 7 };
        WindShadow bare = new(), both = new() { round = Needles((0f, -900f, 20f)) };
        foreach (var s in new[] { bare, both })
        {
            s.Lay(hill);
            s.Blow(South, 3f, 1f, 50.0);
        }
        Assert.AreEqual(bare.At(South * 500f), both.At(South * 500f), "far from the needle");
        Assert.Less(both.At(South * 980f).share, 0.6f * bare.At(South * 980f).share);
        Assert.Greater(both.At(South * 980f).shade, bare.At(South * 980f).shade);
    }
}

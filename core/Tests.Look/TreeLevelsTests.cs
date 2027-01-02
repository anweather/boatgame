using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The trees' and plants' stand-ins (F49, TreeLevels): the lines stand where the plan put them (the forest whole to 240 m, a palm to 180 m (the user's, 2026-12-12; 280 m before, as the old palms were seen with the LoD bias of 2), the low growth out at 110 m, an island's small plants at 90 m and the rest at 220 m); a share moves to its level over FadeSeconds and no faster, and takes it at once when out of the view; at every share of a cross-fade the whole's band and the plain's meet with no gap and no overlap and together keep what is shown; a palm's three bands (whole, plain and, past 600 m, distant, C158) meet the same way at every pair of shares, even both fading at once; a band rides a place's bottom row without moving any point drawn by it, and a place untouched keeps every pixel.
public class TreeLevelsTests
{
    [Test]
    public void ALineStaysWhileABoatsSpeedWidensTheViewALittle()
    {
        float line = TreeLevels.ForestWholeTo, kept = 0f;
        int moved = 0;
        for (int k = 0; k < 2000; k++)
        {
            float now = line * (1f + 0.009f * Mathf.Sin(k * 0.05f));
            if (!TreeLevels.LineMoved(kept, now)) continue;
            kept = now;
            moved++;
        }
        Assert.That(moved, Is.EqualTo(1));
        Assert.IsTrue(TreeLevels.LineMoved(line, line * 1.05f));
        Assert.IsTrue(TreeLevels.LineMoved(-1f, line));
        Assert.That(TreeLevels.LineKeeps, Is.LessThan(TreeLevels.OwnSpread / 5f));
    }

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

    static List<Matrix4x4> Wood()
    {
        var places = new List<Matrix4x4>();
        for (int k = 0; k < 200; k++) places.Add(Matrix4x4.TRS(new Vector3(k % 14 * 2.3f, 0f, k / 14 * 2.7f), Quaternion.identity, Vector3.one));
        return places;
    }

    [Test]
    public void ASquareGoesOverInLotsStrungOutOverSomeMetres()
    {
        Assert.That(TreeLevels.Goal(85f, 100f), Is.EqualTo(1f));
        Assert.That(TreeLevels.Goal(100f, 100f), Is.EqualTo(0.5f));
        Assert.That(TreeLevels.Goal(115f, 100f), Is.Zero);
        float last = 1f;
        int steps = 0;
        for (float away = 80f; away < 120f; away += 0.25f)
        {
            float goal = TreeLevels.Goal(away, 100f);
            Assert.That(goal, Is.LessThanOrEqualTo(last));
            Assert.That(last - goal, Is.LessThanOrEqualTo(1f / TreeLevels.Lots + 1e-5f), "one lot at a time");
            if (goal != last) steps++;
            last = goal;
        }
        Assert.That(steps, Is.EqualTo(TreeLevels.Lots));
        var lots = Wood().GroupBy(TreeLevels.LotOf).ToList();
        Assert.That(lots.Count, Is.EqualTo(TreeLevels.Lots));
        Assert.That(lots.Min(l => l.Count()), Is.GreaterThan(25), "the lots are about alike");
    }

    [Test]
    public void EveryPlantIsDrawnOnceAtEveryShareAndNoneIsHalfDrawnBetweenLots()
    {
        var wood = Wood();
        for (int w = 0; w <= 16; w++)
            for (int d = 0; d <= 16; d += 4)
            {
                float whole = w / 16f, distant = whole > 0f ? 0f : d / 16f;
                var kept = new Dictionary<(float, float), float>();
                bool fades = false;
                foreach (TreeLevels.Form form in System.Enum.GetValues(typeof(TreeLevels.Form)))
                {
                    var into = new List<Matrix4x4>();
                    TreeLevels.Add(into, wood, form, 1f, whole, distant);
                    fades |= TreeLevels.AnyFades(into);
                    foreach (var m in into)
                    {
                        var band = TreeLevels.BandOf(m);
                        kept.TryGetValue((m.m03, m.m23), out float before);
                        kept[(m.m03, m.m23)] = before + band.y - band.x;
                    }
                }
                Assert.That(kept.Count, Is.EqualTo(wood.Count));
                foreach (float share in kept.Values) Assert.That(share, Is.EqualTo(1f).Within(1e-5f), $"whole {whole}, distant {distant}");
                Assert.That(fades, Is.EqualTo(w % 4 != 0 || distant * 4f % 1f != 0f), "only between two lots does anything fade");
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

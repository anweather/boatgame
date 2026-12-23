// A cold front's broken line of storms (#1293, off by default) as a sailor meets it: its storms ten to twenty kilometres apart along the front, the newer end's smaller, a gap between two dry with the front's cloud thin in it, rain under each storm, none from a weak front, and none over the home waters.
using NUnit.Framework;
using UnityEngine;

public class StormLineTests
{
    const int Seed = 1;
    static readonly Vector2 FarSea = new Vector2(World.HomeCentre.x + 400000f, World.HomeCentre.y + 100000f);

    static WeatherCells.Systems Around(Vector2 at) => new WeatherCells.Systems { around = at, radius = 100000f, ahead = Vector2.right, line = new StormLine.Laid() };

    static WeatherCells.Systems Front(int slot, float depth)
    {
        var s = Around(FarSea);
        StormLine.Lay(Seed, slot, 0, FarSea, Vector2.right, Vector2.up, depth, 0f, 0f, s);
        return s;
    }

    [Test]
    public void ItsStormsStandTenKilometresApartAndMoreWithAPlaceHereAndThereLeftEmpty()
    {
        int storms = 0, places = 0, empties = 0;
        for (int slot = 0; slot < 60; slot++)
        {
            var line = Front(slot, 0.8f).line;
            for (int i = 0; i < line.count; i++)
            {
                Assert.That(line.alongAt[i], Is.InRange(4000f, 60000f), "within the front");
                Assert.AreEqual(line.alongAt[i], line.discs[i].at.x - FarSea.x, 1f, "along the front");
                Assert.AreEqual(1500f, line.discs[i].at.y - FarSea.y, 200f, "a little ahead of it");
                if (i == 0) continue;
                float apart = line.alongAt[i] - line.alongAt[i - 1];
                Assert.GreaterOrEqual(apart, 10000f);
                if (apart > 20000f) empties++;
                places++;
            }
            storms += line.count;
        }
        Assert.That(storms / 60f, Is.InRange(2f, 5f));
        Assert.That(empties / (float)places, Is.InRange(0.05f, 0.4f));
    }

    [Test]
    public void AWeakFrontCarriesNoStormsAndAStrongOneSmallerStormsTowardItsNewEnd()
    {
        for (int slot = 0; slot < 30; slot++) Assert.AreEqual(0, Front(slot, 0.08f).line.count);
        float old = 0f, newer = 0f;
        int olds = 0, news = 0;
        for (int slot = 0; slot < 200; slot++)
        {
            var line = Front(slot, 0.8f).line;
            for (int i = 0; i < line.count; i++)
            {
                Assert.That(line.discs[i].size, Is.InRange(0.2f, 1f));
                Assert.AreEqual(1f, line.discs[i].storm, 1e-4f, "each a full storm");
                if (line.alongAt[i] < 20000f) { old += line.discs[i].size; olds++; }
                if (line.alongAt[i] > 45000f) { newer += line.discs[i].size; news++; }
            }
        }
        Assert.Less(newer / news, 0.85f * old / olds);
    }

    [Test]
    public void ItRainsUnderAStormOfTheLineAndNotInTheGap()
    {
        var s = Around(FarSea);
        float wide = StormLine.Hold(Seed, FarSea, 2f, 0f, 0.8f, true, false, s);
        Assert.Greater(wide, 1000f, "a gap to sail through");
        var gap = FarSea + new Vector2(0f, 2000f);
        Assert.AreEqual(0f, StormLine.StormAt(gap, s));
        Assert.Greater(s.line.count, 1);
        for (int i = 0; i < s.line.count; i++) Assert.Greater(StormLine.StormAt(s.line.discs[i].at, s), 0.9f, $"under storm {i}");
        Assert.AreEqual(0f, StormLine.StormAt(gap + new Vector2(0f, 40000f), s), "well past the line");
    }

    static float Thickest(WeatherCells.Systems s)
    {
        float most = 0f;
        for (float across = -3000f; across <= 3000f; across += 250f)
        {
            var l = new WeatherCells.Local();
            float sized = 0f, sizes = 0f;
            StormLine.Add(FarSea + new Vector2(0f, 2000f - StormLine.Ahead + across), s, ref l, ref sized, ref sizes);
            most = Mathf.Max(most, l.humidity);
        }
        return most;
    }

    [Test]
    public void TheFrontsLowCloudIsThickByAStormAndThinInTheGap()
    {
        var gapped = Around(FarSea);
        StormLine.Hold(Seed, FarSea, 2f, 0f, 0.8f, true, false, gapped);
        var unbroken = Around(FarSea);
        StormLine.Hold(Seed, FarSea, 2f, 0f, 0.8f, false, true, unbroken);
        float most = Thickest(gapped), whole = Thickest(unbroken);
        Assert.Greater(whole, 0.2f, "a front with no storms on it is one bank of cloud");
        Assert.AreEqual(0.3f * whole, most, 0.05f * whole, "in the gap under a third of it is left");
    }

    [Test]
    public void TheLinesRainKeepsOutOfTheHomeWaters()
    {
        var s = Around(World.HomeCentre);
        s.pace = PaceSettings.Default;
        s.homeAt = World.HomeCentre;
        s.line.discs[0] = new Storms.Disc { at = World.HomeCentre, from = World.HomeCentre, to = World.HomeCentre, size = 0.8f, storm = 1f, towers = 1f };
        s.line.discs[1] = new Storms.Disc { at = FarSea, from = FarSea, to = FarSea, size = 0.8f, storm = 1f, towers = 1f };
        s.line.count = 2;
        StormLine.Settle(Seed, s);
        Assert.AreEqual(0f, s.line.discs[0].storm, 1e-4f);
        Assert.Greater(s.line.discs[1].storm, 0f, "far out it rains");
    }
}

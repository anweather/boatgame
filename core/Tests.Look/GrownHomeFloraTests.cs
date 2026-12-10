// The plant zones on the grown home island (C154): the hilltop is the top of the ridge and the dry slope its upper flanks, not the whole ridge above today's 27 m, the village's ground is neither, and the side section walks from beyond the village's reef to the true summit.
using NUnit.Framework;
using UnityEngine;

public class GrownHomeFloraTests
{
    [Test]
    public void TheZonesPutTheHilltopAtTheTop()
    {
        var p = IslandPlan.MakeGrownHome(1);
        float peak = p.Extent.peak;
        int land = 0, hilltop = 0, dry = 0;
        float lowestTop = float.MaxValue;
        for (float x = -p.half; x <= p.half; x += 16f)
            for (float z = -p.half; z <= p.half; z += 16f)
            {
                var at = p.centre + new Vector2(x, z);
                float h = p.Height(at);
                if (h <= 0f) continue;
                land++;
                var zone = FloraZones.At(p, at);
                if (zone == FloraZone.Hilltop)
                {
                    hilltop++;
                    lowestTop = Mathf.Min(lowestTop, h);
                }
                if (zone == FloraZone.DrySlope) dry++;
            }
        TestContext.Out?.WriteLine($"ZONES: {hilltop} of {land} land points hilltop (the lowest {lowestTop:0} m of a {peak:0} m peak), {dry} dry slope");
        Assert.AreEqual(FloraZone.Hilltop, FloraZones.At(p, p.Grown.HighestAt), "the summit is the hilltop");
        Assert.Greater(lowestTop, peak * 0.7f, "the hilltop only near the top");
        Assert.Less(hilltop, land / 20, "a small open top, not the whole ridge");
        Assert.Greater(dry, 0);
        Assert.Less(dry, land / 4);
        var village = FloraZones.At(p, p.village);
        Assert.AreNotEqual(FloraZone.Hilltop, village);
        Assert.AreNotEqual(FloraZone.DrySlope, village);
    }

    [Test]
    public void TheSectionWalksFromBeyondTheReefToTheTrueSummit()
    {
        var p = IslandPlan.MakeGrownHome(1);
        var s = FloraSection.Of(p);
        TestContext.Out?.WriteLine($"SECTION: {s.points.Count} points from {s.start} ({p.Height(s.start):0.0} m) to {s.summit} ({p.Height(s.summit):0} m)");
        Assert.AreEqual(p.Grown.HighestAt, s.summit);
        Assert.AreEqual(p.Extent.peak, s.points[^1].height, 0.5f);
        Assert.Greater((s.start - p.village).magnitude, (p.DockHead - p.village).magnitude, "it starts out past the dock");
        Assert.Less(p.Height(s.start), -2f, "in water beyond the reef");
    }
}

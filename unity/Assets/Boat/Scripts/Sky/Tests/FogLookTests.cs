using NUnit.Framework;
using UnityEngine;

// How fog looks (B66): in clear air nothing is drawn differently; at a fog's thickest a dark shape is lost at the setting's distance (its contrast falls to 5% there) and is gone at three times it, while a light's glow is still a fifth of its strength at four times it; the haze before a fog sees between a kilometre and twice the clear air's distance (B242: before, about 760 m); and the distance falls steadily as the fog thickens.
public class FogLookTests
{
    const float ClearSee = 1573f;

    [Test]
    public void ClearAirIsDrawnAsBefore()
    {
        var pace = PaceSettings.Default;
        Assert.AreEqual(0f, Sky.ShareOf(Fog.Clear, pace));
        Assert.AreEqual(0f, Sky.LookOf(0f));
        Assert.AreEqual(Fog.Clear, Sky.SeenAt(0f, ClearSee, pace[Fog.FogSee]));
        Assert.AreEqual(0f, Sky.GlowAt(100f, 0f, Fog.Clear));
    }

    [Test]
    public void AtItsThickestAShapeIsLostAtTheSettingAndALightGlowsFurther()
    {
        var pace = PaceSettings.Default;
        float thick = pace[Fog.FogSee];
        float look = Sky.LookOf(Sky.ShareOf(thick, pace));
        float seen = Sky.SeenAt(look, ClearSee, thick);
        Assert.AreEqual(1f, look, 1e-5f);
        Assert.AreEqual(thick, seen, thick * 0.01f);
        Assert.AreEqual(0.05f, Sky.ShapeLeft(seen, seen), 0.001f);
        Assert.Less(Sky.ShapeLeft(3f * seen, seen), 1e-10f);
        Assert.Greater(Sky.GlowAt(4f * seen, look, seen), 0.2f);
    }

    [Test]
    public void TheHazeSoftensAndTheFogClosesInSteadily()
    {
        var pace = PaceSettings.Default;
        float thick = pace[Fog.FogSee];
        float haze = Sky.SeenAt(Sky.LookOf(Sky.ShareOf(Fog.HazeSee, pace)), ClearSee, thick);
        Assert.Greater(haze, 1000f, $"in the haze {haze:0} m");
        Assert.Less(haze, Fog.DrawnFurther * ClearSee, $"in the haze {haze:0} m");
        float before = float.MaxValue;
        for (float share = 0.05f; share <= 1.001f; share += 0.05f)
        {
            float seen = Sky.SeenAt(Sky.LookOf(share), ClearSee, thick);
            Assert.Less(seen, before, $"at {share:0.00}");
            before = seen;
        }
    }
}

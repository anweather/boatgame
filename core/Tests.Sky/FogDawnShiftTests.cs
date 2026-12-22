using NUnit.Framework;
using UnityEngine;

// The dawn fogs come in the hour round dawn of the sky's hour, so the village's gong, a night's sleep and washing up, which move the sky's day, move them with it (#1359, as B437 did for the noon calms).
public class FogDawnShiftTests
{
    const int Seed = 1;

    static float ShiftedHour(double start, Vector2 site, PaceSettings pace, float hourShift)
    {
        double days = start / pace.DaySeconds + (pace.startHour + hourShift) / 24.0 + Warmth.DaysEast(site.x);
        return (float)((days - System.Math.Floor(days)) * 24.0);
    }

    static bool InTheDawnHour(float hour) =>
        hour >= Fog.DawnHour + Fog.DawnFrom - 0.01f && hour <= Fog.DawnHour + Fog.DawnFrom + Fog.DawnSpan + 0.01f;

    static int AtDawn(float hourShift, out int planned)
    {
        var pace = PaceSettings.Default;
        int dawn = 0;
        planned = 0;
        for (int k = 0; k < 60; k++)
        {
            var site = Fog.SiteOf(Seed, new Vector2(k * 7300f, 20000f + k % 4 * 9000f), pace);
            var when = Fog.Plan(Seed, k, 3 + k % 5, 4 + k % 3, site, pace, hourShift);
            if (double.IsNaN(when.start) || when.why != Fog.AtDawn) continue;
            planned++;
            if (InTheDawnHour(ShiftedHour(when.start, site, pace, hourShift))) dawn++;
        }
        return dawn;
    }

    [Test]
    public void TheDawnFogComesAtDawnOfTheShiftedHour()
    {
        int still = AtDawn(0f, out int plain);
        int shifted = AtDawn(8f, out int planned);
        TestContext.Out?.WriteLine($"no shift: {still} of {plain} dawn fogs at dawn; shifted 8 h: {shifted} of {planned} at the sky's dawn");
        Assert.Greater(plain, 10);
        Assert.Greater(planned, 10);
        Assert.AreEqual(plain, still, "no shift: the dawn fogs come at the world's dawn");
        Assert.AreEqual(planned, shifted, "shifted: they come at the sky's dawn");
    }
}

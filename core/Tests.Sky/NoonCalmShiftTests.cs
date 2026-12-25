using NUnit.Framework;
using UnityEngine;

// The hot south's calms come at the local noon of the sky's hour (W23), so the village's gong and washing up, which move the sky's day, move them with it (B437).
public class NoonCalmShiftTests
{
    const int Seed = 1;

    static float ShiftedHour(double start, Vector2 site, PaceSettings pace, float hourShift)
    {
        double from = Storms.Clock(pace.Weather(0.0), pace);
        double days = (start - from) / pace.DaySeconds + (pace.startHour + hourShift) / 24.0 + Warmth.DaysEast(site.x);
        return (float)((days - System.Math.Floor(days)) * 24.0);
    }

    static int AtNoon(float hourShift, out int planned)
    {
        var pace = PaceSettings.Default;
        int noon = 0;
        planned = 0;
        for (int k = 0; k < 120; k++)
        {
            var site = Calm.SiteOf(Seed, new Vector2(k * 3700f, Warmth.WallLine - 105000f - k % 3 * 9000f), pace);
            if (Calm.Hot(site) < 0.5f) continue;
            var when = Calm.Plan(Seed, k, 7, 3 + k % 5, site, pace, hourShift);
            if (double.IsNaN(when.start)) continue;
            planned++;
            if (Mathf.Abs(ShiftedHour(when.start, site, pace, hourShift) - Calm.NoonHour) < 0.25f) noon++;
        }
        return noon;
    }

    [Test]
    public void TheNoonCalmComesAtNoonOfTheShiftedHour()
    {
        int still = AtNoon(0f, out int plain);
        int shifted = AtNoon(8f, out int planned);
        TestContext.Out?.WriteLine($"no shift: {still} of {plain} at noon; shifted 8 h: {shifted} of {planned} at the sky's noon");
        Assert.Greater(planned, 40);
        Assert.GreaterOrEqual(still, plain / 6, "no shift: the hot south's calms come at the world's noon");
        Assert.GreaterOrEqual(shifted, planned / 6, "shifted: they come at the sky's noon");
    }
}

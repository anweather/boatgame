using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

// Experiment #1347: when our moon is up by day and in the dusk over its 8-day month, how far its lit part and its dark part stand out from the sky beside them on the screen, today's and with the moon's light rising from sunset on, the earth's light growing as the crescent thins and the air reddening it low down; and the scenes the real shader is drawn at.
public static class Program
{
    const float AshThin = 0.09f, DuskFrom = 0.03f, DuskTo = -0.12f;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    struct Seen
    {
        public float lit, ash, red;
    }

    static double DaysAt(int evening, float hour) => evening + hour / 24.0;

    static float Up(Vector3 d) => Mathf.Asin(d.y) * Mathf.Rad2Deg;

    static float Bearing(Vector3 d) => Mathf.Repeat(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 360f);

    static void Trial(SkyLit s) => s.moonLight = new Vector3(1f, 0.98f, 0.92f) * Mathf.Lerp(0.3f, 1.1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(DuskFrom, DuskTo, s.sun.y)));

    static Vector3 TrialMoon(SkyLit s, Vector3 d)
    {
        float thin = 1f - s.moonLit;
        var low = Atmosphere.Transmittance(Atmosphere.Ground + 0.002f, Mathf.Max(s.moon.y, 0f));
        var high = Atmosphere.Transmittance(Atmosphere.Ground + 0.002f, 1f);
        return SkyLit.Times(SkySum.Moon(s, d, out _, 0.012f + AshThin * Mathf.Pow(thin, 8f) * Mathf.Clamp01((s.moonLight.x - 0.3f) / 0.8f)), new Vector3(low.x / high.x, low.y / high.y, low.z / high.z));
    }

    static Seen Look(SkyLit s, bool trial)
    {
        var side = Vector3.Cross(s.moon, Vector3.up).normalized;
        var up = Vector3.Cross(side, s.moon);
        Vector3 Shown(float x, float y, bool moon)
        {
            var d = (s.moon + (side * x + up * y) * Mathf.Tan(s.moonSize)).normalized;
            return SkySum.Shown(SkySum.Linear(s, d, null, moon, moon && trial ? TrialMoon : null));
        }
        var lits = new List<float>();
        var ashes = new List<float>();
        float red = 0f, most = -1f;
        for (int j = -19; j <= 19; j++)
            for (int i = -19; i <= 19; i++)
            {
                float x = i / 20f, y = j / 20f;
                if (x * x + y * y > 0.86f) continue;
                var n = side * x + up * y - s.moon * Mathf.Sqrt(1f - x * x - y * y);
                float sun = Vector3.Dot(n, s.sun);
                var with = Shown(x, y, true);
                float over = SkySum.Grey(with) - SkySum.Grey(Shown(x, y, false));
                if (sun > 0.1f) lits.Add(over);
                else if (sun < -0.05f) ashes.Add(over);
                if (sun <= 0.1f || over <= most) continue;
                most = over;
                red = with.x - with.z;
            }
        return new Seen { lit = lits.Count > 0 ? Middle(lits) : float.NaN, ash = ashes.Count > 0 ? Middle(ashes) : float.NaN, red = red };
    }

    static float Middle(List<float> v)
    {
        v.Sort();
        return v[v.Count / 2];
    }

    static string N(float v, string how = "0.0") => float.IsNaN(v) ? "-" : v.ToString(how, Inv);

    public static void Main(string[] args)
    {
        string doc = args.Length > 0 ? args[0] : "docs/research/experiments/1347-day-moon", scenes = args.Length > 1 ? args[1] : null;
        Directory.CreateDirectory(doc);
        var md = new StringBuilder("# #1347: the numbers\n\nMade by `dotnet run -c Release --project core/Experiments/E1347`. Home's latitude, clear air. \"Steps\" are of 255 on the screen after the tone curve, against the sky the moon stands before; the middle of its lit part and of its dark part. The month is 8 days, so the moon's place among the days comes round the same every month: full on day 1, new in the middle of day 5.\n\n");
        int day = 0, both = 0, dayHigh = 0;
        for (int k = 0; k < 8 * 24 * 12; k++)
        {
            double days = k / (24.0 * 12.0);
            float hour = (float)(days % 1.0 * 24.0);
            var sun = Sky.SunDirection(hour, NightStars.HomeLatitude);
            if (sun.y <= 0f) continue;
            day++;
            float up = Up(MoonAt(days, hour));
            if (up > 0f) both++;
            if (up > 10f) dayHigh++;
        }
        md.Append(string.Format(Inv, "The moon is over the line in {0:0}% of the month's daylight and over 10 degrees up in {1:0}%.\n\n## By day\n\n| day of the month | hour | sun from the moon | lit | moon's height, bearing | lit part | dark part | dark part, trial |\n|---|---|---|---|---|---|---|---|\n", both * 100f / day, dayHigh * 100f / day));
        for (int d = 0; d < 8; d++)
            foreach (float hour in new[] { 9f, 12f, 15f, 17f })
            {
                var s = SkyLit.At(hour, DaysAt(d, hour));
                if (Up(s.moon) < 8f) continue;
                var today = Look(s, false);
                Trial(s);
                md.Append(string.Format(Inv, "| {0} | {1:0} | {2:0} | {3:0}% | {4:0}, {5:0} | {6} | {7} | {8} |\n", d + 1, hour, s.elongation, s.moonLit * 100f, Up(s.moon), Bearing(s.moon), N(today.lit), N(today.ash), N(Look(s, true).ash)));
            }
        md.Append("\n## The crescent after sunset and before dawn\n\n| when | sun's height | sun from the moon | lit | moon's height, bearing | lit, today | dark part, today | lit, trial | dark part, trial | red less blue, today | trial |\n|---|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (var (d, hours) in new (int, float[])[] { (4, new[] { 17.5f, 18f, 18.25f, 18.5f, 18.75f, 19f, 19.5f, 20f }), (5, new[] { 18.25f, 19f, 20f }), (3, new[] { 4.5f, 5f, 5.5f, 5.75f, 6f }) })
            foreach (float hour in hours)
            {
                var s = SkyLit.At(hour, DaysAt(d, hour));
                if (Up(s.moon) < 0.5f) continue;
                var today = Look(s, false);
                Trial(s);
                var trial = Look(s, true);
                md.Append(string.Format(Inv, "| day {0}, {1}:{2:00} | {3:0.0} | {4:0} | {5:0}% | {6:0}, {7:0} | {8} | {9} | {10} | {11} | {12} | {13} |\n", d + 1, (int)hour, (hour % 1f) * 60f, Up(s.sun), s.elongation, s.moonLit * 100f, Up(s.moon), Bearing(s.moon), N(today.lit), N(today.ash), N(trial.lit), N(trial.ash), N(today.red, "0"), N(trial.red, "0")));
            }
        File.WriteAllText(Path.Combine(doc, "numbers.md"), md.ToString());
        Console.Write(md.ToString());
        if (scenes == null) return;
        foreach (var (name, d, hour, fov) in new[] { ("day", 5, 15f, 60f), ("day-near", 5, 15f, 12f), ("sunset-near", 4, 18f, 12f), ("dusk", 4, 18.25f, 60f), ("dusk-near", 4, 18.25f, 12f), ("dark", 4, 19.25f, 60f), ("dark-near", 4, 19.25f, 12f) })
            foreach (bool trial in new[] { false, true })
            {
                var s = SkyLit.At(hour, DaysAt(d, hour));
                if (trial) Trial(s);
                float aim = fov > 30f && Up(s.moon) < 30f ? 15f : Up(s.moon);
                s.Write(Path.Combine(scenes, "1347-" + name + (trial ? "-b-trial" : "-a-today") + ".json"), Bearing(s.moon), aim, fov, trial ? "moon" : "");
            }
    }

    static Vector3 MoonAt(double days, float hour)
    {
        float month = (float)(days / SkyLit.MonthDays % 1.0);
        return Sky.SunDirection(hour - 12f - month * 24f, NightStars.HomeLatitude + 14f * Mathf.Sin(month * 2f * Mathf.PI * 1.07f + 1f));
    }
}

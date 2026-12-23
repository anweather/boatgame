using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

// Experiment #1178: today's even clock beside one that spends the same day unevenly, the sun at a half or a third of its speed from 2 degrees up to 12 down: the seconds of each twilight, the seconds the pole star and the sea's line both show, what the day and the night lose, how fast the sky still changes; and the dusk's pictures for the real shader, laid out second by second as P14's strip asks.
public static class Program
{
    const float SeaShare = 0.1f, SeaOwn = 0.0095f, StarPlain = 25f, LinePlain = 10f, RaftSpeed = 1.7f, ShipSpeed = 4.8f;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly (string name, float speed, float from, float to)[] Clocks = { ("today", 1f, 2f, -12f), ("half", 0.5f, 2f, -12f), ("third", 1f / 3f, 2f, -12f), ("quarter, 0 to 9 down", 0.25f, 0f, -9f) };
    static readonly double HourSeconds = PaceSettings.Default.DaySeconds / 24.0;

    static double Seconds(UnevenClockTrial c, float fromUp, float toUp, float latitude) => (c.EvenHour(UnevenClockTrial.HourOf(toUp, latitude)) - c.EvenHour(UnevenClockTrial.HourOf(fromUp, latitude))) * HourSeconds;

    static float Up(float hour, float latitude) => Mathf.Asin(Sky.SunDirection(hour, latitude).y) * Mathf.Rad2Deg;

    struct Both
    {
        public float star, line, sunUp;
        public bool Shows(float starPlain, float linePlain) => star >= starPlain && line >= linePlain;
    }

    static Both Look(float hour, float latitude)
    {
        var s = SkyLit.At(hour, 1.0, latitude, moonAt: Vector3.down);
        var at = NightStars.ToWorld(s.figure.pole.place, hour, latitude).normalized;
        var behind = SkySum.Linear(s, at, null, false);
        float shine = s.figure.pole.peak * s.night * s.starsShown * Mathf.Clamp01(at.y * 6f + 0.1f);
        var over = SkySum.Linear(s, SkySum.View(0f, 0.5f), null, false);
        var sea = over * SeaShare + Vector3.one * SeaOwn;
        return new Both
        {
            star = SkySum.Grey(SkySum.Shown(behind + new Vector3(0.9f, 0.95f, 1f) * shine)) - SkySum.Grey(SkySum.Shown(behind)),
            line = SkySum.Grey(SkySum.Shown(over)) - SkySum.Grey(SkySum.Shown(sea)), sunUp = Up(hour, latitude),
        };
    }

    static float Changed(float hourA, float hourB, float latitude)
    {
        var a = SkyLit.At(hourA, 1.0, latitude, moonAt: Vector3.down);
        var b = SkyLit.At(hourB, 1.0, latitude, moonAt: Vector3.down);
        float sum = 0f;
        int n = 0;
        for (float up = 1f; up <= 45f; up += 4f)
            for (float bearing = 230f; bearing <= 310f; bearing += 10f)
            {
                var d = SkySum.Shown(SkySum.Linear(a, SkySum.View(bearing, up), null, false)) - SkySum.Shown(SkySum.Linear(b, SkySum.View(bearing, up), null, false));
                sum += (Mathf.Abs(d.x) + Mathf.Abs(d.y) + Mathf.Abs(d.z)) / 3f;
                n++;
            }
        return sum / n;
    }

    public static void Main(string[] args)
    {
        string doc = args.Length > 0 ? args[0] : "docs/research/experiments/1178-slow-dusk", scenes = args.Length > 1 ? args[1] : null;
        Directory.CreateDirectory(doc);
        const float home = NightStars.HomeLatitude;
        var md = new StringBuilder("# #1178: the numbers\n\nMade by `dotnet run -c Release --project core/Experiments/E1178`. Seconds are of play, at the 20-minute day.\n\n## The twilights at each latitude\n\n| latitude | clock | sunset to 6 down | to 12 down | to 18 down | sun over the line, a day | sun under 12 down, a night | the sun's speed the rest of the day | sunset, by an even clock | farthest from the even clock |\n|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (float latitude in new[] { 0f, 15f, 30f, 45f, 60f })
            foreach (var (name, speed, first, last) in Clocks)
            {
                var c = new UnevenClockTrial(speed, latitude, first, last);
                float sunset = c.EvenHour(18f), farthest = Enumerable.Range(0, 2400).Max(i => Mathf.Abs(c.SunHour(i / 100f) - i / 100f));
                md.Append(string.Format(Inv, "| {0:0} | {1} | {2:0} | {3:0} | {4:0} | {5:0} | {6:0} | {7:0.00} | {8}:{9:00} | {10:0} min |\n", latitude, name, Seconds(c, 0f, -6f, latitude), Seconds(c, 0f, -12f, latitude), Seconds(c, 0f, -18f, latitude),
                    2f * (sunset - 12f) * HourSeconds, 2f * (24f - c.EvenHour(UnevenClockTrial.HourOf(-12f, latitude))) * HourSeconds, c.fast, (int)sunset, (sunset % 1f) * 60f, farthest * 60f));
            }
        md.Append(string.Format(Inv, "\n## The pole star and the sea's line together, home, no moon\n\nSteps of 255 on the screen. The star is the pole star's middle against the sky behind it, plain at {0:0} steps; the line is the sky half a degree over it against the sea under it, plain at {1:0}. No sea is drawn without Unity: its brightness is {2} of the sky over the line and {3} of its own, laid to five golden views (dawn, low-sun, horizon-sunset, night-north, dock-night).\n\n| sun's height | pole star | the line |\n|---|---|---|\n", StarPlain, LinePlain, SeaShare, SeaOwn));
        foreach (float up in new[] { 0f, -2f, -3f, -4f, -5f, -6f, -7f, -8f, -9f, -9.7f, -10.5f, -12f, -15f, -18f, -30f })
        {
            var b = Look(UnevenClockTrial.HourOf(up, home), home);
            md.Append(string.Format(Inv, "| {0:0.0} | {1:0} | {2:0} |\n", up, b.star, b.line));
        }
        md.Append("\n| clock | both plain from | to | seconds, a dusk | the raft goes in it | the ship |\n|---|---|---|---|---|---|\n");
        foreach (var (name, speed, first, last) in Clocks)
        {
            var c = new UnevenClockTrial(speed, home, first, last);
            float from = float.NaN, to = float.NaN;
            double seconds = 0.0;
            for (double t = 0.0; t < 6.0 * HourSeconds; t += 0.5)
            {
                float hour = c.SunHour(c.EvenHour(17.8f) + (float)(t / HourSeconds));
                var b = Look(hour, home);
                if (!b.Shows(StarPlain, LinePlain)) continue;
                if (float.IsNaN(from)) from = b.sunUp;
                to = b.sunUp;
                seconds += 0.5;
            }
            md.Append(string.Format(Inv, "| {0} | {1:0.0} | {2:0.0} | {3:0} | {4:0} m | {5:0} m |\n", name, from, to, seconds, seconds * RaftSpeed, seconds * ShipSpeed));
        }
        var lines = new[] { 5f, 7.5f, 10f, 15f, 20f };
        md.Append("\nThe same seconds if the line, or the star, must stand out less or more to be plain:\n\n| clock | star plain at |" + string.Concat(lines.Select(l => string.Format(Inv, " line at {0} |", l))) + "\n|---|---|" + string.Concat(lines.Select(_ => "---|")) + "\n");
        foreach (var (name, speed, first, last) in Clocks)
        {
            var c = new UnevenClockTrial(speed, home, first, last);
            var looks = Enumerable.Range(0, 400).Select(i => Look(c.SunHour(c.EvenHour(17.8f) + (float)(i * 0.75 / HourSeconds)), home)).ToArray();
            foreach (float star in new[] { 15f, StarPlain, 60f })
                md.Append(string.Format(Inv, "| {0} | {1:0} |", name, star) + string.Concat(lines.Select(l => string.Format(Inv, " {0:0} |", looks.Count(b => b.Shows(star, l)) * 0.75))) + "\n");
        }
        md.Append("\n## How much the western sky changes\n\nThe mean change of a channel, steps of 255, between two looks 5 s apart, from sunset on (a held picture is 0; a step is about the least an eye sees side by side).\n\n| seconds after sunset |");
        for (int t = 0; t < 130; t += 10) md.Append($" {t} |");
        md.Append("\n|---|" + string.Concat(Enumerable.Repeat("---|", 13)) + "\n");
        foreach (var (name, speed, first, last) in Clocks)
        {
            var c = new UnevenClockTrial(speed, home, first, last);
            md.Append($"| {name} |");
            for (int t = 0; t < 130; t += 10)
            {
                float a = c.EvenHour(18f) + (float)(t / HourSeconds);
                md.Append(string.Format(Inv, " {0:0.0} |", Changed(c.SunHour(a), c.SunHour(a + (float)(5.0 / HourSeconds)), home)));
            }
            md.Append('\n');
        }
        File.WriteAllText(Path.Combine(doc, "numbers.md"), md.ToString());
        Console.Write(md.ToString());
        if (scenes == null) return;
        foreach (var (name, speed, first, last) in new[] { Clocks[0], Clocks[2] })
            for (int t = 0; t <= 120; t += 20)
            {
                var c = new UnevenClockTrial(speed, home, first, last);
                var s = SkyLit.At(c.SunHour(c.EvenHour(18f) + (float)(t / HourSeconds)), 1.75, home);
                s.cirrus = 0.35f;
                s.Write(Path.Combine(scenes, $"1178-{name}-{t:000}.json"), 270f, 14f, 60f, "", "480x270");
            }
        SkyLit.At(UnevenClockTrial.HourOf(-6f, home), 1.75, home).Write(Path.Combine(scenes, "1178-north-6.json"), 0f, 14f, 60f);
    }
}

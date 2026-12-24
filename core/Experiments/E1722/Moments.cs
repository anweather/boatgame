using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

// The seeds' own breathing showers to picture (#1722): one that stands alone by day in a steady wind, its place at its first drop, its way, and where its gust's edge lies at a moment; and the wind round one as arrows for the drawing from above.
public static class Moments
{
    public static void Print(int from, int to)
    {
        var pace = Passing.Pace(1f);
        var lines = new string[to - from + 1];
        Parallel.For(from, to + 1, seed =>
        {
            var s = new WeatherCells.Systems();
            var said = new StringBuilder();
            var place = World.HomeCentre + new Vector2(Mathf.Sin(seed * 2.4f), Mathf.Cos(seed * 2.4f)) * 27000f;
            var seen = new System.Collections.Generic.HashSet<double>();
            for (double t = 3100.0; t < 14000.0; t += 200.0)
            {
                WeatherCells.Now(seed, pace.Weather(t), pace, place, s, 9000f);
                for (int k = 0; k < s.showerCount; k++)
                {
                    var c = s.showers[k];
                    if (c.shown < 0.95f || c.rain < 0.95f || !seen.Add(c.begins)) continue;
                    double at = c.begins + 200.0;
                    float hour = pace.HourAt(at, 0f, c.at), alone = 1e6f;
                    for (int j = 0; j < s.showerCount; j++)
                        if (j != k) alone = Mathf.Min(alone, (s.showers[j].at - c.at).magnitude);
                    var m = WeatherAhead.At(seed, c.at, c.begins, Passing.Pace(0f), 0f, Sky.DefaultLatitude, new WeatherCells.Systems());
                    if (hour < 8f || hour > 17.5f || alone < 7000f || m.storm > 0f || m.still > 0f || m.wind.magnitude < 5f || m.wind.magnitude > 8f || m.fog > 0.05f || m.local.overcast > 0.3f) continue;
                    var born = c.at - s.ahead * (Showers.Drift * c.since);
                    said.AppendLine($"seed {seed} begins {c.begins:0.0} hour {hour:0.0} lasts {c.ends - c.begins:0} radius {c.radius:0} born {born.x:0} {born.y:0} way {s.ahead.x:0.000} {s.ahead.y:0.000} wind {m.wind.x:0.0} {m.wind.y:0.0} ({Vector2.Angle(m.wind, s.ahead):0} degrees off its way) damp {m.local.humidity:0.00} next {alone / 1000f:0.0} km");
                }
            }
            lines[seed - from] = said.ToString();
        });
        Console.Write(string.Concat(lines));
    }

    public static void Above(string file, int seed, double world, float x, float z)
    {
        var pace = Passing.Pace(1f);
        var s = new WeatherCells.Systems();
        var middle = new Vector2(x, z);
        WeatherCells.Now(seed, pace.Weather(world), pace, middle, s, 9000f);
        var c = s.showers.Take(s.showerCount).OrderBy(o => (o.at - middle).sqrMagnitude).First();
        var wind = WeatherCells.Wind(seed, c.at, s);
        var blow = ShowerWind.Blow(c, s.ahead);
        var arrows = new StringBuilder();
        for (float a = -6000f; a <= 6000f; a += 500f)
            for (float b = -6000f; b <= 6000f; b += 500f)
            {
                var l = new WeatherCells.Local();
                ShowerWind.Add(c.at + new Vector2(a, b), s, ref l);
                var w = ShowerWind.Laid(wind, l);
                arrows.Append(arrows.Length > 0 ? "," : "").Append($"[{a:0},{b:0},{w.x:0.00},{w.y:0.00}]");
            }
        File.WriteAllText(file, $"{{\"radius\":{c.radius:0},\"lead\":{blow.lead:0},\"moves\":{blow.moves},\"way\":[{s.ahead.x:0.000},{s.ahead.y:0.000}],\"wind\":[{wind.x:0.00},{wind.y:0.00}],\"since\":{c.since:0},\"arrows\":[{arrows}]}}");
    }
}

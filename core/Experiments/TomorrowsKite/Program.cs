using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

// Tomorrow's kite counted: `dotnet run --project core/Experiments/TomorrowsKite -c Release -- count` says how often the two kites differ to the eye over 60 days of worlds 1 to 3 at the peak.
public static class Program
{
    const int Days = 60, First = 2, Steps = 48;
    static readonly CultureInfo C = CultureInfo.InvariantCulture;

    static Vector2 Peak(int seed)
    {
        var (km, bearing) = new[] { (53.5f, 206f), (39.1f, 218f), (53.3f, 276f) }[seed - 1];
        float a = bearing * Mathf.Deg2Rad;
        return World.HomeCentre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * km * 1000f;
    }

    static int Bits(int seed, int times)
    {
        var pace = PaceSettings.Default;
        var place = Peak(seed);
        var s = new WeatherCells.Systems();
        Console.WriteLine($"{place.x:R} {place.y:R}");
        Vector4[] into = new Vector4[StormsAfar.Most], life = new Vector4[StormsAfar.Most];
        for (int k = 0; k < times; k++)
        {
            double world = 1300.0 + k * 517.0;
            var a = TomorrowsKite.Now(seed, place, world, pace, s);
            int found = TomorrowsKite.StormsSeen(seed, place, world, pace, s, into, life);
            Console.WriteLine(string.Join(" ", new[] { a.toward.x, a.toward.y, a.speed, a.gusts, a.storm, a.rain, TomorrowsKite.Rise(a.speed), found, into[0].x, into[0].y, into[0].z, into[0].w, into[1].x, into[1].y }.Select(v => BitConverter.SingleToUInt32Bits(v).ToString("x8"))));
        }
        return 0;
    }

    static int Table(int seed, int days, double[] hours)
    {
        var (pace, place, s) = (PaceSettings.Default, Peak(seed), new WeatherCells.Systems());
        Vector4[] into = new Vector4[StormsAfar.Most], life = new Vector4[StormsAfar.Most];
        string Near(double world) => string.Join(" ", into.Take(TomorrowsKite.StormsSeen(seed, place, world, pace, s, into, life)).Select(v => $"{(new Vector2(v.x, v.y) - place).magnitude / 1000f:0}"));
        for (int d = 1; d <= days; d++)
            Console.WriteLine($"{d,3} " + string.Join("  ", hours.Select(h =>
            {
                var a = TomorrowsKite.Now(seed, place, WeatherAhead.DayBegins(d, pace) + h / 24.0 * pace.DaySeconds, pace, s);
                return string.Format(C, "{0,3:0}@{1,4:0.0}{2}", Mathf.Repeat(Mathf.Atan2(a.toward.x, a.toward.y) * Mathf.Rad2Deg, 360f), a.speed, a.storm > 0.5f ? "S" : a.rain > 0.3f ? "r" : " ");
            })) + "  storms at 9 " + Near(WeatherAhead.DayBegins(d, pace) + 9 / 24.0 * pace.DaySeconds) + "; at 15 " + Near(WeatherAhead.DayBegins(d, pace) + 15 / 24.0 * pace.DaySeconds));
        return 0;
    }

    static string N(float v) => v.ToString("R", C);

    static string At(Vector2 v) => $"[{N(v.x)},{N(v.y)}]";

    static string Isles(int seed, Vector2 place, float range)
    {
        var near = new List<IslandSeen>();
        IslandsSeen.NearInWorld(seed, place, range, near);
        return "[" + string.Join(",", near.Select(i =>
        {
            var e = i.Extent;
            return $"[{(int)i.kind},{string.Join(",", new[] { e.centre.x, e.centre.y, e.radius, e.stretch, e.turn, e.rough, e.reefAt, e.peak, i.half, i.peak }.Select(N))}]";
        })) + "]";
    }

    static string Told(int seed)
    {
        var (place, home, lane) = (Peak(seed), IslandsSeen.Home(seed), SkyFaces.Plan.Lane(seed));
        return $"{{\"seed\":{seed},\"place\":{At(place)},\"steering\":{At(SkyFaces.Plan.Steering(seed))},\"toTheVillage\":{At(SkyFaces.Plan.ToTheVillage(seed))},\"lane\":[{At(lane.home)},{At(lane.city)},{(lane.any ? "true" : "false")}],\"village\":{At(home.Village)},\"villageWay\":{At(home.VillageWay)},\"isles\":{Isles(seed, place, 170000f)}}}";
    }

    public static int Main(string[] args)
    {
        if (args.Length > 2 && args[0] == "table") return Table(int.Parse(args[1]), int.Parse(args[2]), args.Length > 3 ? args[3].Split(',').Select(h => double.Parse(h, C)).ToArray() : new[] { 7.0, 9.0, 11.0, 13.0, 15.0, 17.0, 19.0 });
        if (args.Length > 1 && args[0] == "told")
        {
            File.WriteAllText(args[1], "[\n" + string.Join(",\n", (args.Length > 2 ? new[] { int.Parse(args[2]) } : new[] { 1, 2, 3 }).Select(Told)) + "\n]\n");
            return 0;
        }
        if (args.Length > 2 && args[0] == "bits") return Bits(int.Parse(args[1]), int.Parse(args[2]));
        var pace = PaceSettings.Default;
        var rows = Enumerable.Range(1, 3).AsParallel().AsOrdered().Select(seed =>
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var place = Peak(seed);
            var s = new WeatherCells.Systems();
            var airs = Enumerable.Range(0, (Days + 1) * Steps).Select(k => TomorrowsKite.Now(seed, place, WeatherAhead.DayBegins(First, pace) + k * pace.DaySeconds / Steps, pace, s)).ToArray();
            int days = 0, hours = 0, all = 0, long_ = 0;
            var apartBy = new int[4];
            for (int d = 0; d < Days; d++)
            {
                int n = 0;
                for (int k = 12; k < 40; k++)
                {
                    var (a, b) = (airs[d * Steps + k], airs[(d + 1) * Steps + k]);
                    all++;
                    if (TomorrowsKite.Apart(a, b)) n++;
                    if (TomorrowsKite.Flies(a.speed) != TomorrowsKite.Flies(b.speed)) apartBy[0]++;
                    else if (Vector2.Angle(a.toward, b.toward) > 90f) apartBy[1]++;
                    if (b.storm > 0.5f) apartBy[2]++;
                    if (a.speed < TomorrowsKite.LiftsFrom) apartBy[3]++;
                }
                hours += n;
                if (n > 0) days++;
                if (n >= 14) long_++;
            }
            var sp = airs.Select(a => a.speed).OrderBy(v => v).ToArray();
            return string.Format(C, "world {0}: differ {1:P0} of daylight; some time on {2} of {3} days, half the day or more on {4}; one flies one hangs {5:P0}, opposite {6:P0}, storm tomorrow {7:P1}, hangs {8:P0}; speeds {9:0.0} {10:0.0} {11:0.0} {12:0.0}; {13} ms for {14}", seed, hours / (float)all, days, Days, long_, apartBy[0] / (float)all, apartBy[1] / (float)all, apartBy[2] / (float)all, apartBy[3] / (float)all, sp[sp.Length / 10], sp[sp.Length / 2], sp[sp.Length * 9 / 10], sp[^1], clock.ElapsedMilliseconds, airs.Length);
        }).ToArray();
        foreach (var r in rows) Console.WriteLine(r);
        return 0;
    }
}

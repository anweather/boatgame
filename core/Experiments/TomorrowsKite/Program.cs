using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

// Tomorrow's kite counted: `dotnet run --project core/Experiments/TomorrowsKite -c Release -- count` says how often the two kites differ to the eye over 60 days of worlds 1 to 3 at the peak; `sea` whether the blue one is still right a day later aboard something that sails on; `table <world> <days> [hours]` the wind there by the hour; `told <file> [world]` writes what the weather asks of the islands, for the page (tools/kite-page); `bits <world> <moments>` the weather's own bits, which the page's are held against.
public static class Program
{
    const int Days = 60, First = 2, Steps = 48;
    static readonly CultureInfo C = CultureInfo.InvariantCulture;

    static Vector2 Peak(int seed)
    {
        var (km, bearing) = new[] { (53.5f, 206f), (39.1f, 218f), (53.3f, 276f) }[seed - 1];
        return World.HomeCentre + Toward(bearing) * (km * 1000f);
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

    static string Sea(int seed)
    {
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        var text = new StringBuilder();
        TomorrowsKite.Air Air(Vector2 at, double world) => TomorrowsKite.Now(seed, World.Wrap(at), world, pace, s);
        foreach (float speed in new[] { 0f, 3f, 6f })
        {
            int all = 0, kiteTrue = 0, todayTrue = 0, storms = 0, stormsTold = 0, alarms = 0, falseAlarms = 0, waitWins = 0, goWins = 0;
            for (int d = 0; d < Days; d++)
                foreach (double hour in new[] { 8.0, 12.0, 16.0 })
                {
                    double world = WeatherAhead.DayBegins(First + d, pace) + hour / 24.0 * pace.DaySeconds;
                    float bearing = Seeded.Unit(seed, d, 5) * 360f, out_ = 9000f + 30000f * Seeded.Unit(seed, d, 6), way = Seeded.Unit(seed, d, 7) * 360f;
                    var at = World.HomeCentre + Toward(bearing) * out_;
                    var later = at + Toward(way) * (speed * (float)pace.DaySeconds);
                    var today = Air(at, world);
                    var told = Air(at, world + pace.DaySeconds);
                    var came = speed == 0f ? told : Air(later, world + pace.DaySeconds);
                    all++;
                    if (!TomorrowsKite.Apart(told, came)) kiteTrue++;
                    if (!TomorrowsKite.Apart(today, came)) todayTrue++;
                    bool gale = came.speed >= 17f, says = told.speed >= 17f;
                    if (gale) storms++;
                    if (gale && says) stormsTold++;
                    if (says) alarms++;
                    if (says && !gale) falseAlarms++;
                    bool Bears(TomorrowsKite.Air a) => a.speed >= 3f && a.speed < 17f && Vector2.Dot(a.toward, Toward(way)) > -0.5f;
                    if (!Bears(today) && Bears(told)) waitWins++;
                    if (Bears(today) && !Bears(told)) goWins++;
                }
            text.AppendLine(string.Format(C, "world {0}, {1} m/s: the blue one right a day later {2:P0}, the wind of today as a guess {3:P0}; gales {4}, told {5}, alarms {6}, false {7}; better to wait a day {8:P0}, better to go now {9:P0} of {10}", seed, speed, kiteTrue / (float)all, todayTrue / (float)all, storms, stormsTold, alarms, falseAlarms, waitWins / (float)all, goWins / (float)all, all));
        }
        return text.ToString();
    }

    static Vector2 Toward(float bearing) => new(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));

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
        if (args.Length > 0 && args[0] == "sea")
        {
            foreach (string told in (args.Length > 1 ? new[] { int.Parse(args[1]) } : new[] { 1, 2, 3 }).AsParallel().AsOrdered().Select(Sea)) Console.Write(told);
            return 0;
        }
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

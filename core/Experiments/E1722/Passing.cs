using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Fifty showers passed (#1722): each boat is set so that, held straight on, she and the shower's middle meet when it rains hardest; she sails to a mark straight ahead, turned aside by so many degrees from when the shower is first seen until it has gone by. What a choice is worth is the difference between the best way round by one side and the best by the other.
public static class Passing
{
    const float Step = 10f;
    const int Wanted = 50;
    static readonly float[] Turned = { -90f, -60f, -30f, 30f, 60f, 90f };

    public struct Met
    {
        public int seed;
        public Vector2 at, way;
        public Vector2 wind;
        public float radius, lasts;
        public double begins;
    }

    struct Sailed
    {
        public float seconds, least, most, slack, turned;
    }

    public static PaceSettings Pace(float breathes)
    {
        var pace = PaceSettings.Default;
        pace[CloudsBreathe.On] = breathes;
        return pace;
    }

    static List<Met> Of(int seed, PaceSettings pace)
    {
        var found = new List<Met>();
        var s = new WeatherCells.Systems();
        for (int k = 0; k < 3; k++)
        {
            float round = seed * 2.4f + k * 2.1f;
            var place = World.HomeCentre + new Vector2(Mathf.Sin(round), Mathf.Cos(round)) * 27000f;
            for (double t = 3100.0; t < 14000.0 && found.Count < 4; t += 400.0)
            {
                WeatherCells.Now(seed, pace.Weather(t), pace, place, s, 6000f);
                for (int i = 0; i < s.showerCount && found.Count < 4; i++)
                {
                    var c = s.showers[i];
                    if (c.rain < 0.9f || c.shown < 0.8f || found.Any(f => Math.Abs(f.begins - c.begins) < 600.0) || !Steady(seed, c, out var wind)) continue;
                    found.Add(new Met { seed = seed, at = c.at - s.ahead * (Showers.Drift * c.since), way = s.ahead, radius = c.radius, lasts = (float)(c.ends - c.begins), begins = c.begins, wind = wind });
                }
            }
        }
        return found;
    }

    public static List<Met> Showers50(PaceSettings pace, int wanted = Wanted)
    {
        var found = new List<Met>();
        for (int from = 1; from < 80 && found.Count < wanted; from += 8)
        {
            var some = new List<Met>[8];
            Parallel.For(0, 8, k => some[k] = Of(from + k, pace));
            found.AddRange(some.SelectMany(x => x));
        }
        return found.Take(wanted).ToList();
    }

    static bool Steady(int seed, Showers.Shower c, out Vector2 wind)
    {
        var m = WeatherAhead.At(seed, c.at, c.begins, Pace(0f), 0f, Sky.DefaultLatitude, new WeatherCells.Systems());
        wind = m.wind;
        return m.still <= 0f && m.storm <= 0f && m.wind.magnitude >= 4f && m.wind.magnitude <= 11f;
    }

    public static float[,] Speeds(bool ship)
    {
        string folder = AppContext.BaseDirectory;
        while (!Directory.Exists(Path.Combine(folder, "unity/Assets"))) folder = Path.GetDirectoryName(folder);
        var lines = File.ReadAllLines(Path.Combine(folder, "docs/design/studies/W14/speeds-seed1.txt"));
        var v = new float[3, 8];
        for (int l = 0; l < 3; l++)
            for (int k = 0; k < 8; k++) v[l, k] = float.Parse(lines[(ship ? 48 : 0) + l * 8 + k], CultureInfo.InvariantCulture) * Passage.MetresAKnot;
        return v;
    }

    static float Speed(float[,] v, float level, float off)
    {
        float At(int l)
        {
            var row = new float[8];
            for (int k = 0; k < 8; k++) row[k] = v[l, k];
            return Passage.Between(QuickRun.ReachOffs, row, off);
        }
        if (level < 1f) return At(0) * Mathf.Max(level, 0f);
        return level >= 3f ? At(2) : Mathf.Lerp(At((int)level - 1), At(Mathf.Min((int)level, 2)), level - (int)level);
    }

    public static bool InTheWeather;

    static Vector2 Wind2(this SeaWeather w) => w.windToward.normalized * w.WindSpeed;

    static Vector2 Wind(Met c, Vector2 at, double world, PaceSettings pace, WeatherCells.Systems s)
    {
        if (InTheWeather)
        {
            var m = WeatherAhead.At(c.seed, at, world, pace, 0f, Sky.DefaultLatitude, s);
            return WeatherHere.Felt(SeaWeather.Default, m.wind, m.local, m.still, c.seed, m.weather, pace).Wind2();
        }
        if (pace[CloudsBreathe.On] <= 0f) return c.wind;
        double weather = pace.Weather(world);
        s.pace = pace;
        s.ahead = WeatherCells.Steering(c.seed);
        if (weather != s.weatherTime || (at - s.around).sqrMagnitude > 1f)
        {
            Showers.Gather(c.seed, weather, pace, at, WeatherAhead.Near, s, 0f);
            for (int k = 0; k < s.showerCount; k++) s.showers[k].shown = pace[CloudsBreathe.On];
            s.weatherTime = weather;
            s.around = at;
        }
        var l = new WeatherCells.Local();
        ShowerWind.Add(at, s, ref l);
        return ShowerWind.Laid(c.wind, l);
    }

    static Sailed Sail(Met c, float[,] boat, Vector2 from, Vector2 mark, double begins, double until, float aside, PaceSettings pace)
    {
        var s = new WeatherCells.Systems();
        var at = from;
        var r = new Sailed { least = 99f };
        Vector2 first = default;
        for (double t = begins; r.seconds < 7200f; t += Step)
        {
            var to = mark - at;
            var w = Wind(c, at, t, pace, s);
            float strong = w.magnitude, level = WeatherCells.Strength(strong);
            if (r.seconds == 0f) first = w;
            float want = Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg + (t < until ? aside : 0f), blows = Mathf.Atan2(w.x, w.y) * Mathf.Rad2Deg, best = -1f;
            var move = Vector2.zero;
            for (int h = -80; h <= 80; h += 10)
            {
                float off = 180f - Mathf.Abs(Mathf.DeltaAngle(want + h, blows)), v = Speed(boat, level, off), made = v * Mathf.Cos(h * Mathf.Deg2Rad);
                if (made <= best) continue;
                best = made;
                move = new Vector2(Mathf.Sin((want + h) * Mathf.Deg2Rad), Mathf.Cos((want + h) * Mathf.Deg2Rad)) * v;
            }
            float left = to.magnitude;
            if (left <= Mathf.Max(best, 0.05f) * Step)
            {
                r.seconds += left / Mathf.Max(best, 0.05f);
                break;
            }
            at += move * Step;
            r.seconds += Step;
            r.least = Mathf.Min(r.least, strong);
            r.most = Mathf.Max(r.most, strong);
            if (strong < 2f) r.slack += Step;
            r.turned = Mathf.Max(r.turned, Vector2.Angle(first, w));
        }
        return r;
    }

    static string Row(IEnumerable<float> v)
    {
        var a = v.OrderBy(x => x).ToArray();
        return $"{a[a.Length / 2]:0.0} ({a[a.Length / 10]:0.0} to {a[a.Length * 9 / 10]:0.0})";
    }

    public static void Print(float breathes, string only = null)
    {
        var on = Pace(breathes);
        var off = Pace(0f);
        var met = Showers50(on);
        Console.WriteLine($"{met.Count} showers, {met.Select(m => m.seed).Distinct().Count()} worlds, wind {Row(met.Select(m => m.wind.magnitude))} m/s, wide {Row(met.Select(m => m.radius * 2f / 1000f))} km, raining {Row(met.Select(m => m.lasts / 60f))} min; the clouds' way off the wind's {Row(met.Select(m => Vector2.Angle(m.way, m.wind)))} degrees");
        foreach (bool ship in new[] { false, true })
        {
            if (only != null && only != (ship ? "ship" : "raft")) continue;
            var boat = Speeds(ship);
            var rows = new (float side, float better, float slack, float least, float most, float turned, float lee, float none, float givenLee, float givenWindward, float slackNone)[met.Count];
            Parallel.For(0, met.Count, i =>
            {
                var c = met[i];
                var wind = c.wind.normalized;
                float course = Mathf.Atan2(wind.x, wind.y) * Mathf.Rad2Deg + new[] { 90f, -90f, 60f, -60f }[i % 4];
                var ahead = new Vector2(Mathf.Sin(course * Mathf.Deg2Rad), Mathf.Cos(course * Mathf.Deg2Rad));
                float speed = ship ? 3.2f : 1.7f, grows = CloudsBreathe.Grows(on), middle = 0.5f * c.lasts;
                var meets = c.at + c.way * (Showers.Drift * middle);
                double begins = c.begins - 0.75 * grows, until = c.begins + middle;
                var from = meets - ahead * (speed * (float)(until - begins));
                var mark = meets + ahead * (speed * (c.lasts * 0.5f + ShowerWind.Lingers + 300f));
                Sailed Go(float aside, PaceSettings pace) => Sail(c, boat, from, mark, begins, until, aside, pace);
                var straight = Go(0f, on);
                var none = Go(0f, off);
                var relative = c.way * Showers.Drift - ahead * speed;
                var aside = new Vector2(relative.y, -relative.x).normalized;
                if (Vector2.Dot(aside, wind) < 0f) aside = -aside;
                bool ToLee(float a) => Vector2.Dot(new Vector2(Mathf.Sin((course + a) * Mathf.Deg2Rad), Mathf.Cos((course + a) * Mathf.Deg2Rad)) - ahead, aside) > 0f;
                Sailed Beside(float by, PaceSettings pace) => Sail(c, boat, from + aside * (by * (c.radius + 700f)), mark + aside * (by * (c.radius + 700f)), begins, begins, 0f, pace);
                var ways = Turned.Select(a => (lee: ToLee(a), on: Go(a, on).seconds, off: Go(a, off).seconds)).ToArray();
                float Best(bool lee, bool with) => ways.Where(w => w.lee == lee).Select(w => with ? w.on : w.off).DefaultIfEmpty(with ? straight.seconds : none.seconds).Min();
                float lee = Best(true, true) - Best(true, false), windward = Best(false, true) - Best(false, false);
                float givenLee = (Beside(1f, off).seconds - Beside(1f, on).seconds) / 60f, givenWindward = (Beside(-1f, off).seconds - Beside(-1f, on).seconds) / 60f;
                rows[i] = (Mathf.Abs(Best(true, true) - Best(false, true)) / 60f, Mathf.Abs(lee - windward) / 60f, straight.slack / 60f, straight.least, straight.most, straight.turned, (windward - lee) / 60f, (none.seconds - straight.seconds) / 60f, givenLee, givenWindward, none.slack / 60f);
            });
            string three(IEnumerable<float> v) => $"3 min or more in {v.Count(x => Mathf.Abs(x) >= 3f)}";
            Console.WriteLine($"{(ship ? "ship" : "raft")}: turned to one side when it is first seen, against the other: apart by {Row(rows.Select(r => r.side))} min, by the shower's wind alone {Row(rows.Select(r => r.better))}, {three(rows.Select(r => r.better))}; lee better in {rows.Count(r => r.lee > 0f)} by {Row(rows.Select(r => r.lee))}; straight on wins {Row(rows.Select(r => r.none))}");
            Console.WriteLine($"  on one side of its track or the other: lee wins {Row(rows.Select(r => r.givenLee))}, windward {Row(rows.Select(r => r.givenWindward))}; apart by {Row(rows.Select(r => Mathf.Abs(r.givenLee - r.givenWindward)))}, {three(rows.Select(r => r.givenLee - r.givenWindward))}; lee better in {rows.Count(r => r.givenLee > r.givenWindward)} by {Row(rows.Select(r => r.givenLee - r.givenWindward))}");
            Console.WriteLine($"  straight on: least wind {Row(rows.Select(r => r.least))}, most {Row(rows.Select(r => r.most))} m/s, turned by {Row(rows.Select(r => r.turned))} degrees; becalmed {Row(rows.Select(r => r.slack))} min, a minute or more in {rows.Count(r => r.slack >= 1f)}; without the rule {Row(rows.Select(r => r.slackNone))}, {rows.Count(r => r.slackNone >= 1f)}");
        }
        Truth(met, on, off);
    }

    static void Truth(List<Met> met, PaceSettings on, PaceSettings off)
    {
        var rows = new (float own, float with, bool outward)[met.Count * 4];
        Parallel.For(0, met.Count, i =>
        {
            var c = met[i];
            var s = new WeatherCells.Systems();
            for (int k = 0; k < 4; k++)
            {
                var side = new Vector2(Mathf.Cos(k * Mathf.PI / 2f), Mathf.Sin(k * Mathf.PI / 2f));
                var at = c.at + c.way * (Showers.Drift * 200f) + side * (c.radius + 900f);
                Vector2 Felt(double t, PaceSettings pace)
                {
                    var m = WeatherAhead.At(c.seed, at, t, pace, 0f, Sky.DefaultLatitude, s);
                    return WeatherHere.Felt(SeaWeather.Default, m.wind, m.local, m.still, c.seed, m.weather, pace).Wind2();
                }
                Vector2 before = Felt(c.begins - 400.0, on), then = Felt(c.begins + 200.0, on), bare = Felt(c.begins + 200.0, off), was = Felt(c.begins - 400.0, off);
                rows[i * 4 + k] = (Vector2.Angle(was, bare), Vector2.Angle(bare, then), Vector2.Dot(then - before, side) > 0f);
            }
        });
        Console.WriteLine($"in the whole weather, 900 m outside its rain on four sides: in the ten minutes before, the wind turns of itself by {Row(rows.Select(r => r.own))} degrees, and by the shower {Row(rows.Select(r => r.with))}; what a crew feels change points out of the rain in {100f * rows.Count(r => r.outward) / rows.Length:0}%");
    }
}

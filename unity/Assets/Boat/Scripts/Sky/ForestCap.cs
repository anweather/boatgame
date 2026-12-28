using System.Text;
using UnityEngine;

// The forest island's cloud cap (B148), as numbers from the weather model: damp air carried over the island's ridge is lifted, cools and heaps into a cloud that stands over the peak while the rest drift by, streaming off downwind, thinning to nothing in dry air and lost in a storm's own cloud; when it is thick, rain hangs on the island's weather side. Plain arithmetic for the core; Sky works it out over the peak, ForestBeacon draws the cap and the rain.
public static class ForestCap
{
    public const float DampFrom = 0.4f, DampFull = 0.8f, StillLift = 0.35f, LiftWind = 7f, StormFrom = 0.3f, StormGone = 0.6f;
    public const float StreamShortest = 500f, StreamPerWind = 160f, StreamLongest = 3200f, RainFrom = 0.7f, RainFull = 0.95f, Seen = 0.25f, Rains = 0.2f;
    public const int DaySteps = 96;

    public struct Cap
    {
        public float amount, rain, length, humidity, wind;
        public Vector2 over, downwind;
    }

    public static Cap Of(IslandSeen forest, WeatherCells.Local l, Vector2 wind)
    {
        float speed = wind.magnitude;
        float damp = Smooth(DampFrom, DampFull, l.humidity);
        float lift = Mathf.Lerp(StillLift, 1f, Mathf.Clamp01(speed / LiftWind));
        float mine = 1f - Smooth(StormFrom, StormGone, l.storm);
        float amount = damp * lift * mine;
        var downwind = speed > 0.1f ? wind / speed : forest.Tall ? -forest.TallWeather : Vector2.right;
        return new Cap
        {
            amount = amount,
            rain = Smooth(RainFrom, RainFull, amount),
            length = Mathf.Clamp(StreamShortest + StreamPerWind * speed, StreamShortest, StreamLongest),
            over = forest.Tall ? forest.TallTop : forest.centre,
            downwind = downwind,
            humidity = l.humidity,
            wind = speed,
        };
    }

    public const float HomeLeast = 0.5f, FlatBase = 0.45f;

    public static Vector3 HeapPoint(float a, float b, bool closed)
    {
        var v = new Vector3(Mathf.Cos(b) * Mathf.Cos(a), Mathf.Sin(b), Mathf.Cos(b) * Mathf.Sin(a));
        float bumps = 0.16f * Mathf.Sin(3f * a + 1f) * Mathf.Cos(2f * b) + 0.1f * Mathf.Sin(5f * a + 2f * b + 0.5f) + (v.y > 0f ? 0.12f * Mathf.Sin(7f * a) * v.y : 0f);
        if (!closed) return v * (1f + bumps);
        var p = v * (1f + bumps * Mathf.Cos(b));
        p.y = Mathf.Max(p.y, -FlatBase);
        return p;
    }

    public static Cap OfHome(IslandSeen home, WeatherCells.Local l, Vector2 wind)
    {
        var c = Of(home, l, wind);
        c.over = home.GrownHighestAt;
        c.amount = Mathf.Max(c.amount, HomeLeast * (1f - Smooth(StormFrom, StormGone, l.storm)));
        c.rain = Smooth(RainFrom, RainFull, c.amount);
        return c;
    }

    public const float SoftWide = 360f, SoftTall = 190f, SoftLeast = 0.62f, SoftFalls = 1.15f, SoftStands = 1.2f, SoftBox = 1.7f, SoftWider = 2.3f, SoftRuns = 0.6f, FlowsAt = 4.5f, GroundHalf = 800f;
    public const float ClothOf = 3f, ClothTall = 150f, ClothPast = 300f;
    public const int GroundTexels = 64;
    public const float CliffsUnderPlan = 8f;

    public readonly struct Soft
    {
        public readonly Vector4 cap, at, way, reach;

        public Soft(Cap c, Vector2 over, float foot, float drift, float near, float which)
        {
            float grown = Mathf.Lerp(SoftLeast, 1f, c.amount), wide = SoftWide * grown, tall = SoftTall * grown;
            cap = new Vector4(c.amount, drift * FlowsAt, near, which);
            at = new Vector4(over.x, foot, over.y, Mathf.Max(c.length * SoftRuns, wide * 1.9f));
            way = new Vector4(c.downwind.x, c.downwind.y, wide, tall);
            reach = new Vector4(wide * SoftBox, tall * SoftFalls, wide, tall * SoftStands);
        }

        public Soft(Vector4 cap, Vector4 at, Vector4 way, Vector4 reach)
        {
            this.cap = cap;
            this.at = at;
            this.way = way;
            this.reach = reach;
        }

        public Soft(TableCloth.Lying c, Vector2 middle, float half, float top, float wall, float drift)
        {
            cap = new Vector4(c.amount, drift * FlowsAt, 0f, ClothOf);
            at = new Vector4(middle.x, top, middle.y, half + ClothPast);
            way = new Vector4(c.toward.x, c.toward.y, half, ClothTall * Mathf.Lerp(SoftLeast, 1f, c.amount));
            reach = new Vector4(half, wall * c.down, half, ClothTall * SoftStands);
        }

        public float Away(Vector3 eye) => new Vector2(at.x - eye.x, at.z - eye.z).magnitude;

        public Vector3 Size => new(reach.x * 2f, reach.y + reach.w, reach.z + at.w);

        public Vector3 Middle => new Vector3(at.x, at.y + (reach.w - reach.y) * 0.5f, at.z) + new Vector3(way.x, 0f, way.y) * ((at.w - reach.z) * 0.5f);
    }

    public static Vector2 GroundAt(Vector2 middle, int x, int z) =>
        middle + new Vector2((x + 0.5f) / GroundTexels * 2f - 1f, (z + 0.5f) / GroundTexels * 2f - 1f) * GroundHalf;

    public static float GroundUnder(IslandSeen isle, Vector2 at) => isle.Height(at) - CliffsUnderPlan;

    public static float HomeBase(IslandSeen home) => home.CapBase + (home.GrownHighest - home.CapBase) * 0.5f;

    public static Cap At(int seed, double world, PaceSettings pace, WeatherCells.Systems s)
    {
        var forest = IslandsSeen.Forest(seed);
        var at = forest.Tall ? forest.TallTop : forest.centre;
        double weather = pace.Weather(world);
        WeatherCells.Now(seed, weather, pace, at, s, WeatherAhead.Near);
        var drifted = WeatherCells.Steering(seed) * 8f;
        var l = WeatherCells.At(seed, at, new Vector2((float)(drifted.x * weather), (float)(drifted.y * weather)), s);
        var wind = WeatherCells.Wind(seed, at, s);
        return Of(forest, l, wind);
    }

    public static Cap[] Day(int seed, PaceSettings pace, int day = 0)
    {
        var s = new WeatherCells.Systems();
        var caps = new Cap[DaySteps];
        double from = day * pace.DaySeconds;
        for (int i = 0; i < DaySteps; i++) caps[i] = At(seed, from + (i + 0.5) * pace.DaySeconds / DaySteps, pace, s);
        return caps;
    }

    public static string Table(int seed, PaceSettings pace, int days = 1)
    {
        var text = new StringBuilder();
        text.AppendLine($"seed {seed}: the forest island's cloud cap (B148), a day of the world in {DaySteps} steps from the world's start ({pace.startHour:0} h)");
        text.AppendLine("hour  | humidity | wind m/s | cap  | streams m | rain");
        float capped = 0f, rained = 0f;
        for (int d = 0; d < days; d++)
        {
            var caps = Day(seed, pace, d);
            float dayCapped = 0f, dayRained = 0f, damp = 0f;
            foreach (var c in caps)
            {
                if (c.amount >= Seen) dayCapped += 24f / DaySteps;
                if (c.rain >= Rains) dayRained += 24f / DaySteps;
                damp += c.humidity / DaySteps;
            }
            text.AppendLine($"day {d}: humidity {damp:0.00} on the day, a cap {dayCapped:0.0} h, rain {dayRained:0.0} h");
            for (int i = 0; i < caps.Length; i++)
            {
                var c = caps[i];
                if (c.amount >= Seen) capped += 24f / DaySteps;
                if (c.rain >= Rains) rained += 24f / DaySteps;
                if (d == 0 && i % 4 == 0)
                {
                    float hour = pace.Sun.SkyHour((pace.startHour + 24f * (i + 0.5f) / DaySteps) % 24f);
                    text.AppendLine($"{hour,5:0.0} | {c.humidity,8:0.00} | {c.wind,8:0.0} | {c.amount,4:0.00} | {c.length,9:0} | {c.rain,4:0.00}");
                }
            }
        }
        text.AppendLine($"hours with a cap (at least {Seen:0.00}): {capped / days:0.0} of 24; with rain on the weather side (at least {Rains:0.00}): {rained / days:0.0} of 24 (over {days} day(s))");
        return text.ToString();
    }

    static float Smooth(float from, float to, float x)
    {
        float k = Mathf.Clamp01((x - from) / (to - from));
        return k * k * (3f - 2f * k);
    }
}

using UnityEngine;

// The sun's pace near the horizon as one of the world's settings (Climate/SlowSun.cs has the sums): slowSun is how many times slower the sun goes there, 1 the even sun and as it always was, 3 with -slow-sun and no number; shortNights is how many times as fast the deep night goes as the deep day, 1 as it always was, 1.6 with -short-nights and no number (six minutes of twenty are then dark). They are kept with the kinds of weather's settings, so a save keeps them, the host's are everyone's and the debug panel changes them.
public static class SunPace
{
    static readonly SlowSun Everybodys = new(SlowSun.Asked, 0.0, SlowSun.NightsQuicker);

    public static float EverybodysHour(float clockHour) => Everybodys.SkyHour(clockHour);

    public static readonly WeatherSetting Slow = new("slowSun", SlowSun.Even, SlowSun.Even, SlowSun.Slowest, "how many times slower the sun goes within 7.5 degrees of the horizon, the day as long as before (1: not at all; 3 when no number is given)", "slow sun {0:0.#}", 1f, bare: SlowSun.Asked);

    public static readonly WeatherSetting NightPace = new("shortNights", SlowSun.Even, SlowSun.Even, SlowSun.NightsQuickest, "how many times as fast the deep night goes as the deep day, the whole day as long as before (1: just as fast; 1.6 when no number is given)", "short nights {0:0.#}", 0.2f, bare: SlowSun.NightsQuicker);

    public sealed class Dial : WeatherKind
    {
        public override string Name => "slow-sun";

        public override int Order => 95;

        public override WeatherSetting[] Settings => new[] { Slow };

        public override string Say(PaceSettings p) => p[Slow] > SlowSun.Even ? string.Format(System.Globalization.CultureInfo.InvariantCulture, "the sun {0:0.#} times slower near the horizon", p[Slow]) : null;

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s) => 0f;
    }

    public sealed class NightsDial : WeatherKind
    {
        public override string Name => "short-nights";

        public override int Order => 97;

        public override WeatherSetting[] Settings => new[] { NightPace };

        public override string Say(PaceSettings p) => p[NightPace] > SlowSun.Even ? string.Format(System.Globalization.CultureInfo.InvariantCulture, "the deep night {0:0.#} times as fast as the day", p[NightPace]) : null;

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s) => 0f;
    }
}

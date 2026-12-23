using UnityEngine;

// The sun's pace near the horizon as one of the world's settings (World/SlowSun.cs has the sums): slowSun is how many times slower the sun goes there, 1 the even sun and as it always was, 3 with -slow-sun and no number. It is kept with the kinds of weather's settings, so a save keeps it, the host's is everyone's and the debug panel changes it.
public static class SunPace
{
    public static readonly WeatherSetting Slow = new("slowSun", SlowSun.Even, SlowSun.Even, SlowSun.Slowest, "how many times slower the sun goes within 7.5 degrees of the horizon, the day as long as before (1: not at all; 3 when no number is given)", "slow sun {0:0.#}", 1f, bare: SlowSun.Asked);

    public sealed class Dial : WeatherKind
    {
        public override string Name => "slow-sun";

        public override int Order => 95;

        public override WeatherSetting[] Settings => new[] { Slow };

        public override string Say(PaceSettings p) => p.Sun.On ? string.Format(System.Globalization.CultureInfo.InvariantCulture, "the sun {0:0.#} times slower near the horizon", p[Slow]) : null;

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s) => 0f;
    }
}

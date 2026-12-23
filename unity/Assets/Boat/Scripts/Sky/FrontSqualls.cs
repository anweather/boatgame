using UnityEngine;

// A cold front's squall as a kind of weather (GLOSSARY: front squall), and the warning of it that needs no eyes. Some minutes ahead of the front's line the wind gets up in two steps (FirstStepKm, SecondStepKm), by the pace's frontGetsUp levels in all, and turns gusty; never past HarmsNoMast, the most a raft's mast stands with her sail up, so the warning does no harm itself; and where the wind already blows so hard that it has little room to get up (BacksFrom, BacksWhole), it backs by BacksBy degrees too, from BacksKm. Its signs are read up to SquallTakesOver seconds before the squall, which then takes over from them. It blows up through a fog, to MostInFog there; a calm stills it as it stills the rest, and the wind coming back is then the crew's warning (a calm is planned to be over before a squall reaches its middle). It is never a lull, which is a calm's sign and a fog's. The squall itself is as WeatherCells.Wind makes it. The calms and the fogs are planned without the warning (WeatherCells.Unbelted), so they keep their places and times. A pure function of the lows' fronts, so of the seed, the clock and the place (D2). Distances in km ahead of the front's line.
public static class FrontSqualls
{
    public static readonly WeatherSetting GetsUp = new("frontGetsUp", 1.6f, 0f, 3f, "how many wind levels the wind gets up by in the minutes before a cold front's squall, its warning in the dark and in fog (0 takes the warning away)", "front warns {0:0.#}", 0.2f);

    public const float SquallSpeed = 9f, SquallFromKm = 2.5f, SquallFullKm = 0.8f, SquallToKm = -0.3f, SquallGoneKm = -2f, SquallIsHere = 0.3f;
    public const float FirstStepKm = 8.2f, SecondStepKm = 6.9f, BacksKm = 6f, StepTakesKm = 0.7f, SignWholeKm = 1.6f, SignGoneKm = 0f;
    public const float HarmsNoMast = 3.3f, MostInFog = 2.9f, BacksBy = 50f, BacksFrom = 1.2f, BacksWhole = 2.2f, BackAgainFromKm = 2.4f, BackAgainKm = 0f, FeltAsAStep = 0.4f, FeltAsATurn = 45f, SquallTakesOver = 120f;
    public const float CrossesAt = WeatherCells.SystemSpeed * 0.8191520f;
    const float WeakestFront = 0.05f, WholeFront = 0.15f;

    static readonly Passing passing = new();

    public static WeatherKind Weather => passing;

    public sealed class Passing : WeatherKind
    {
        static readonly WeatherSign[] signs =
        {
            new("the wind gets up", 1f, FeltAsAStep, true, true),
            new("the wind gets up again or backs round, gusty", SecondStepKm / FirstStepKm, 2f * FeltAsAStep, true, true),
        };

        public override string Name => "front-squalls";

        public override int Order => 80;

        public override WeatherSetting[] Settings => new[] { GetsUp };

        public override float Over => SquallIsHere;

        public override WeatherSign[] Signs => signs;

        public override float Lead(PaceSettings pace) => FirstStepKm * 1000f / (CrossesAt * Mathf.Max(pace.weatherPace, 0.01f));

        public override string Say(PaceSettings p) => string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "the wind up {0:0.##} levels before a cold front's squall", p[GetsUp]);

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s)
        {
            WeatherCells.Now(seed, pace.Weather(world), pace, place, s, WeatherAhead.Near, hourShift);
            return WeatherCells.Squall(place, s);
        }

        public override SignLevels ReadSigns(int seed, Vector2 place, double arrives, PaceSettings pace, WeatherCells.Systems s)
        {
            var unwarned = pace;
            unwarned[GetsUp] = 0f;
            return (at, into) =>
            {
                WeatherCells.Now(seed, pace.Weather(System.Math.Min(at, arrives - SquallTakesOver)), pace, place, s, WeatherAhead.Near);
                var warned = WeatherCells.Wind(seed, place, s);
                s.pace = unwarned;
                var wind = WeatherCells.Wind(seed, place, s);
                s.pace = pace;
                float turned = wind.sqrMagnitude > 0f && warned.sqrMagnitude > 0f ? Vector2.Angle(wind, warned) / FeltAsATurn : 0f;
                into[0] = into[1] = Mathf.Max(WeatherCells.Strength(warned.magnitude) - WeatherCells.Strength(wind.magnitude), turned);
            };
        }
    }

    public struct Sign
    {
        public float up, back;

        public readonly Sign Or(Sign o) => new() { up = Mathf.Max(up, o.up), back = Mathf.Max(back, o.back) };

        public readonly Sign Times(float k) => new() { up = up * k, back = back * k };
    }

    public static float Squall(float aheadKm) => S(SquallFromKm, SquallFullKm, aheadKm) * S(SquallGoneKm, SquallToKm, aheadKm);

    public static Sign Ahead(float front, float aheadKm)
    {
        float there = S(WeakestFront, WholeFront, front), whole = there * S(SignGoneKm, SignWholeKm, aheadKm);
        return new Sign { up = whole * 0.5f * (Step(FirstStepKm, aheadKm) + Step(SecondStepKm, aheadKm)), back = there * S(BackAgainKm, BackAgainFromKm, aheadKm) * Step(BacksKm, aheadKm) };
    }

    static float Step(float fromKm, float aheadKm) => S(fromKm, fromKm - StepTakesKm, aheadKm);

    public static Vector2 Warned(Vector2 wind, Vector2 squall, Sign sign, float levels, float fogged, Vector2 squallsWay)
    {
        if (sign.up <= 0f || levels <= 0f) return wind;
        float before = (wind - squall).magnitude, speed = wind.magnitude, level = WeatherCells.Strength(before);
        float most = Mathf.Lerp(MostInFog, HarmsNoMast, Mathf.InverseLerp(0.5f * (1f + Fog.FogWind), 1f, fogged));
        float to = Mathf.Min(level + levels * sign.up, Mathf.Max(level, most));
        float up = before + SeaWeather.Table(SeaWeather.Speeds, to) - SeaWeather.Table(SeaWeather.Speeds, level) - speed;
        if (up > 0f)
        {
            var way = speed >= 1f ? wind : wind + squallsWay * (1f - speed);
            wind += (way.sqrMagnitude > 1e-8f ? way.normalized : squallsWay) * up;
        }
        float back = sign.back * BacksBy * S(BacksFrom, BacksWhole, level) * Mathf.Deg2Rad;
        return back > 0f ? new Vector2(wind.x * Mathf.Cos(back) - wind.y * Mathf.Sin(back), wind.x * Mathf.Sin(back) + wind.y * Mathf.Cos(back)) : wind;
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}

using UnityEngine;

// The fair start (GLOSSARY): for a new world's first fairMinutes of its own weather, over the home waters and as far as is seen from them, the sky is blue with heaped clouds and a steady wind blows from the starting island to the village; one storm stands far off on the horizon, building, storming and thinning out as it drifts by, so a new crew has something to watch that cannot reach them. The heaps come from the seed's own damp, held between Driest and Dampest; a low that would reach home while it lasts is left out for its whole life (Spoils), so no front fades in over the crew afterwards: what comes next comes over the horizon with its signs. No fog and no calm lie there meanwhile. It hands over to the seed's own weather in HandsOver seconds. At 0 a world begins as it did before, under the start's own low. A pure function of the seed, the clock and the place (D2).
public static class FairStart
{
    public static readonly WeatherSetting Minutes = new("fairMinutes", 30f, 0f, 60f, "how long a new world begins fair, in minutes: heaped clouds, a steady wind to the village and one storm far off (0: the start's own low, its rain and its grey)", "fair {0:0} min", 5f);

    public const float HandsOver = 900f, WholeWithin = 25000f, GoneBeyond = 45000f;
    public const float Driest = 0.4f, Dampest = 0.48f, MostDeck = 0.08f;
    public const float WindSpeed = 6.4f;
    public const float StormOff = 22000f, StormDrifts = 6f, StormRadius = 9000f, StormBegins = 0.28f, StormFadesBy = 1.2f;
    public const float HomeWatersReach = 6000f;
    public const int StormKey = 999;

    static readonly Opening opening = new();

    public static WeatherKind Weather => opening;

    public sealed class Opening : WeatherKind
    {
        public override string Name => "fair-start";

        public override int Order => 90;

        public override WeatherSetting[] Settings => new[] { Minutes };

        public override string Say(PaceSettings p) => string.Format(System.Globalization.CultureInfo.InvariantCulture, "a new world fair for its first {0:0.#} min", p[Minutes]);

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s) => Share(place, pace.Weather(world), pace);
    }

    public static bool On(PaceSettings pace) => pace[Minutes] > 0f && pace.weatherPace > 0f;

    public static double Seconds(PaceSettings pace) => On(pace) ? pace[Minutes] * 60.0 : 0.0;

    public static float Share(Vector2 xz, double weather, PaceSettings pace)
    {
        if (double.IsNaN(weather) || weather < 0.0 || !On(pace)) return 0f;
        double past = Storms.Clock(weather, pace) - Seconds(pace);
        if (past >= HandsOver) return 0f;
        return S(HandsOver, 0f, (float)past) * S(GoneBeyond, WholeWithin, World.Distance(xz, World.HomeCentre));
    }

    public static float Damp(float humidity, float share) => Mathf.Lerp(humidity, Mathf.Clamp(humidity, Driest, Dampest), share);

    public static float Deck(float overcast, float share) => Mathf.Lerp(overcast, Mathf.Min(overcast, MostDeck), share);

    public static Vector2 Wind(int seed) => SkyFaces.Plan.ToTheVillage(seed) * WindSpeed;

    public static bool Spoils(Vector2 low, Vector2 ahead, double weather, double born, double dies, float reach, PaceSettings pace)
    {
        if (!On(pace)) return false;
        double from = System.Math.Max(0.0, born), to = System.Math.Min(Seconds(pace) * pace.weatherPace, dies);
        if (from >= to) return false;
        double middle = 0.5 * (from + to);
        var then = World.Near(low + ahead * (float)((middle - weather) * WeatherCells.SystemSpeed), World.HomeCentre) - World.HomeCentre;
        float half = (float)(0.5 * (to - from) * WeatherCells.SystemSpeed);
        float along = Mathf.Clamp(Vector2.Dot(then, ahead), -half, half);
        reach += HomeWatersReach;
        return (then - ahead * along).sqrMagnitude < reach * reach;
    }

    public static bool Storm(int seed, double weather, PaceSettings pace, Vector2 ahead, Vector2 around, out Vector2 at, out float life)
    {
        at = default;
        life = 0f;
        if (!On(pace) || weather < 0.0) return false;
        double clock = Storms.Clock(weather, pace), lasts = Seconds(pace) * StormFadesBy;
        if (clock >= lasts) return false;
        life = Mathf.Lerp(StormBegins, 1f, (float)(clock / lasts));
        var side = new Vector2(ahead.y, -ahead.x);
        if (Vector2.Dot(side, SkyFaces.Plan.ToTheVillage(seed)) < 0f) side = -side;
        at = World.Near(World.HomeCentre + side * StormOff + ahead * (float)((clock - 0.5 * lasts) * StormDrifts), around);
        return true;
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}

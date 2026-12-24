using UnityEngine;

// What tells of a squall before it strikes (behind -first-squall-warns; D2: every danger has a sign one can learn to read), as plain sums that the game and the page of the first ten minutes both ask. Half a minute or so before the first trip's squall a small gust comes up from behind: the light dips, the water goes black with white crests, the sail is shoved, and one sees it run on ahead. In the last seconds before the squall itself the light goes and the wind drops, so that the sail hangs. A ribbon on the mast says that it is wind and no cloud's shadow: it is snatched straight ahead by the small gust, and before the squall it falls limp and then lifts back toward whoever steers. The air is heard coming over the water before either. All of it is smaller for a smaller squall (Size).
public static class SquallSigns
{
    public const string Flag = "-first-squall-warns", CrestsKeyword = "SEA_SQUALL_CRESTS";
    public const float GustAt = 240f, GustWarns = 5f, GustPushes = 3f, GustShown = 15f, GustStrength = 1.7f, GustWide = 42f, GustLong = 34f, GustDark = 1.35f;
    public const float Lull = 0.3f, LullFrom = 6f, LullEases = 2f, DarkFrom = 8f, DarkGoes = 0.6f, GustDims = 0.32f, SmallestSquall = 2f;
    public const float BackFrom = 5f, BackWhole = 2.5f, HeardFrom = 7f;

    public struct Told
    {
        public double strikes, gust;
        public float strength;

        public static Told None => new Told { strikes = double.NaN, gust = double.NaN };
    }

    public static bool GustComes(float fromTheDock) => fromTheDock < GustAt;

    public static float Size(float strength) => Mathf.Clamp01((strength - SmallestSquall) / (StartingWind.GustStrength - SmallestSquall));

    static float Since(double time, double moment) => double.IsNaN(moment) ? float.NegativeInfinity : (float)(time - moment);

    static float Soft(float v) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(v));

    public static float Hangs(float since) => Mathf.Lerp(1f, Lull, Mathf.InverseLerp(-LullFrom, LullEases - LullFrom, since));

    public static float Shoves(float since) => since <= 0f || since >= GustPushes ? 1f : Mathf.Lerp(1f, GustStrength, Mathf.Min(since / StartingWind.Rises, (GustPushes - since) / StartingWind.Rises));

    public static float Breath(double time, Told t)
    {
        float size = Size(t.strength), since = Since(time, t.strikes);
        if (since > -LullFrom) return Mathf.Lerp(1f, Hangs(Mathf.Min(since, 0f)), size);
        return Mathf.Lerp(1f, Shoves(Since(time, t.gust)), size);
    }

    public static float Light(double time, Told t)
    {
        float since = Since(time, t.strikes), before = Since(time, t.gust), dims = 0f;
        if (since > -DarkFrom && since < 20f) dims = DarkGoes * Soft((since + DarkFrom) / 5f) * (1f - Soft((since - 6f) / 14f));
        else if (before > -1.5f && before < 3.5f) dims = GustDims * Soft((before + 1.5f) / 1.5f) * (1f - Soft((before - 2f) / 1.5f));
        return 1f - dims * Size(t.strength);
    }

    public static bool GustSeen(double time, Told t)
    {
        float before = Since(time, t.gust);
        return before > -GustWarns && before < GustShown && Since(time, t.strikes) < -StartingWind.Warns;
    }

    public static WeatherHereNow.Squall SmallGust(double time, Told t, Vector2 place, Vector2 toward)
    {
        if (!GustSeen(time, t)) return default;
        float before = Since(time, t.gust), shown = Mathf.InverseLerp(-GustWarns, 1f - GustWarns, before) * Mathf.InverseLerp(GustShown, GustShown - 4f, before);
        var way = toward.sqrMagnitude > 0.01f ? toward.normalized : Vector2.up;
        return new WeatherHereNow.Squall
        {
            at = new Vector4(place.x, place.y, -before * WeatherHereNow.GustRuns, shown * GustDark * Size(t.strength)),
            way = new Vector4(way.x, way.y, GustWide, GustLong),
        };
    }

    public static float RibbonBack(double time, Told t)
    {
        float since = Since(time, t.strikes);
        return since < -BackFrom || since > StartingWind.Rises ? 0f : Soft((since + BackFrom) / (BackFrom - BackWhole)) * (1f - Soft(since / StartingWind.Rises)) * Size(t.strength);
    }

    public static float RibbonPulled(double time, Told t, float wind)
    {
        float since = Since(time, t.strikes), before = Since(time, t.gust), pulled = Mathf.InverseLerp(0.5f, 9f, wind);
        if (since > -LullFrom && since <= 0f) pulled = Mathf.Lerp(pulled, Mathf.Lerp(0.05f, 0.75f, RibbonBack(time, t)), Size(t.strength) * Soft((since + LullFrom) / 0.8f));
        else if (before > 0f && before < GustPushes) pulled = Mathf.Lerp(pulled, 1f, Size(t.strength) * (Shoves(before) - 1f) / (GustStrength - 1f));
        return pulled;
    }

    public static float Heard(double time, Told t)
    {
        float since = Since(time, t.strikes), before = Since(time, t.gust), coming = 0f;
        if (since > -HeardFrom && since < StartingWind.Holds) coming = since < 0f ? (since + HeardFrom) / HeardFrom : 1f;
        else if (before > -HeardFrom && before < GustPushes) coming = 0.6f * (before < 0f ? (before + HeardFrom) / HeardFrom : 1f - before / GustPushes);
        return coming * coming * Size(t.strength);
    }
}

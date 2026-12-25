using UnityEngine;

// The gull at home's stall (#1564, the keeper's own words: "one leg, straight for the good fish. That is the tax"): once a day, in the keeper's morning, at a time fixed by the seed, it circles over the stall in plain sight, stoops, stands a moment on its one leg, and is away with one fish, the same on every machine from the clock alone. It goes for a fish on the trading mat that nobody stands by, and else for one of the stall's own; somebody within Shoos of a fish keeps it. All places are in the stall's own frame (TradeFrame), +z toward whoever stands before it.
public enum GullDoes { Away, Circles, Stoops, Stands, Leaves }

public readonly struct GullNow
{
    public readonly GullDoes does;
    public readonly Vector3 at;
    public readonly float turn, beat;
    public readonly bool fish;

    public GullNow(GullDoes does, Vector3 at, float turn, float beat, bool fish)
    {
        this.does = does;
        this.at = at;
        this.turn = turn;
        this.beat = beat;
        this.fish = fish;
    }
}

public static class GullTax
{
    public const float FromHour = 8.4f, ToHour = 10.6f, CirclesFor = 32f, StoopsFor = 2.6f, StandsFor = 4f, LeavesFor = 9f, TakesAt = CirclesFor + StoopsFor + 2f, Shoos = 2.5f;
    public const float High = 9f, Wide = 7f, Round = 8f, Beats = 3.2f;
    const int Salt = 15640;

    public static float Hour(int seed, int day) => Mathf.Lerp(FromHour, ToHour, Seeded.Unit(seed, day, Salt));

    public static float Since(int seed, int day, float hour, float secondsAnHour) => (hour - Hour(seed, day)) * secondsAnHour;

    static Vector3 Circling(float t)
    {
        float a = 2f * Mathf.PI * t / Round, near = Mathf.Clamp01(t / CirclesFor);
        float wide = Mathf.Lerp(Wide * 1.6f, Wide * 0.7f, near);
        return new Vector3(Mathf.Sin(a) * wide, Mathf.Lerp(High * 1.5f, High * 0.75f, near), 2f + Mathf.Cos(a) * wide);
    }

    static float Toward(Vector3 way) => Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;

    public static GullNow At(float since, Vector3 fish, bool took)
    {
        if (since < 0f || since > CirclesFor + StoopsFor + StandsFor + LeavesFor) return default;
        if (since < CirclesFor)
        {
            var at = Circling(since);
            return new GullNow(GullDoes.Circles, at, Toward(Circling(since + 0.1f) - at), since * Beats * 0.35f, false);
        }
        var from = Circling(CirclesFor);
        since -= CirclesFor;
        if (since < StoopsFor)
        {
            float s = since / StoopsFor;
            s = s * s * (3f - 2f * s);
            return new GullNow(GullDoes.Stoops, Vector3.Lerp(from, fish, s) + Vector3.down * (0.6f * s * (1f - s)), Toward(fish - from), 0f, false);
        }
        since -= StoopsFor;
        if (since < StandsFor) return new GullNow(GullDoes.Stands, fish, Toward(fish - from), 0f, took && since >= TakesAt - CirclesFor - StoopsFor);
        since -= StandsFor;
        float up = since / LeavesFor;
        var away = fish + new Vector3(-6f * up, 16f * up * (0.4f + 0.6f * up), 34f * up * up);
        return new GullNow(GullDoes.Leaves, away, Toward(new Vector3(-6f, 0f, 68f * up)), since * Beats, took);
    }
}

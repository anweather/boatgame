using UnityEngine;

// How one of us answers the people of the reef (brief 351): a hand closed on nothing over one's own breastbone hums for as long as it is closed and the breath lasts, as high as one looks (or as the hand is raised). Whoever leaves the third note of a chord free breathes it the louder the nearer one comes, so that the two tones beat: fast, slower, slow, still. Still for a while is in. Also the pull of a net, when a hum put in at the right moment makes it light, and what the town hears of one at the hour the lamps are fed. Numbers in, numbers out: nothing here is shown, counted or rolled.
public static class ThirdNote
{
    public const float Lowest = 0.7f, Highest = 3.4f, LooksLow = -42f, LooksHigh = 42f, Follows = 0.11f;
    public const float OneBreath = 13f, BreathBack = 4.5f, BreathThin = 0.2f, BreathBegins = 0.18f;
    public const float DrawnWithin = 2.4f, DrawnWhole = 1f, StillUnder = 0.4f, StillLong = 1.5f;
    public const float GivesFrom = 260f, GivesWhole = 70f, Answered = 7f, HeardOver = 0.22f, FriendReach = 14f;
    public const float ShimmerMost = 2.6f, ShimmerHalf = 2.5f, Notices = 16f;
    public const float PullEvery = 3.4f, PullAt = 1.05f, PullRight = 0.13f, PullLate = 0.34f, PullTrue = 45f, PullFalse = 220f, PullUntrue = 0.3f;
    public const float RisesAlone = 0.1f, RisesLight = 0.5f, SlipsBack = 0.07f, NetDeep = 3f;
    public const float BesideNear = 2.3f, BesideSlow = 0.35f, BesideLong = 12f;
    public const int Partials = 8;

    static float Eased(float u)
    {
        u = Mathf.Clamp01(u);
        return u * u * (3f - 2f * u);
    }

    public static float OfHand(float raised) => Lowest * Mathf.Pow(Highest / Lowest, Mathf.Clamp01(raised));

    public static float OfLook(float degreesUp) => OfHand((degreesUp - LooksLow) / (LooksHigh - LooksLow));

    public static float Raised(float ratio) => Mathf.Log(ratio / Lowest) / Mathf.Log(Highest / Lowest);

    public static float LookFor(float ratio) => LooksLow + (LooksHigh - LooksLow) * Raised(ratio);

    public static float Cents(float ratio, float note) => 1200f * Mathf.Log(ratio / note) / Mathf.Log(2f);

    public static float Apart(float ratio, float note) => Mathf.Abs(ratio - note) * ReefSpeaks.Ground;

    public static float Slides(float now, float wanted, float dt) => now * Mathf.Pow(wanted / now, 1f - Mathf.Exp(-dt / Follows));

    public static float Drawn(float ratio, float note)
    {
        float off = Apart(ratio, note);
        return off >= DrawnWithin ? ratio : note + (ratio - note) * Mathf.Max(0f, (off - DrawnWhole) / (DrawnWithin - DrawnWhole));
    }

    public static float SameNote(float ratio, float note) => Eased((120f - Mathf.Abs(Cents(ratio, note))) / 40f);

    public static float Gives(float ratio, float note) => 1f - Eased((Mathf.Abs(Cents(ratio, note)) - GivesWhole) / (GivesFrom - GivesWhole));

    public static float Breath(float left, bool humming, float dt) => Mathf.Clamp01(humming ? left - dt / OneBreath : left + dt / BreathBack);

    public static float BreathLoud(float left) => Eased(left / BreathThin);

    public static int Sought(int family, int free, bool any, float ratio)
    {
        if (!any) return free;
        int best = 0;
        for (int n = 1; n < 3; n++)
            if (Mathf.Abs(Cents(ratio, ReefSpeaks.Chord(family, n))) < Mathf.Abs(Cents(ratio, ReefSpeaks.Chord(family, best)))) best = n;
        return best;
    }

    public static float Partial(int which, float hz) => hz * which > ReefHum.Highest * 0.85f ? 0f : ReefHum.Rings(hz * which, 1f) / Mathf.Pow(which, 0.35f);

    public static float Shimmer(float beat) => ShimmerMost * (1f - Mathf.Exp(-beat / ShimmerHalf));

    public static float ShimmerSeen(float beat, float gives) => gives * (1f - Eased((beat - Notices * 0.5f) / (Notices * 0.5f)));

    public static bool Heard(float loud, float metres) => loud * DeepHearing.Hum(metres, Answered) > HeardOver;

    public static float Between(float metres) => DeepHearing.Hum(metres, FriendReach);

    public static float PullsWith(float sinceCall, float cents)
    {
        float late = 1f - Eased((Mathf.Abs(sinceCall - PullAt) - PullRight) / (PullLate - PullRight));
        return late * Mathf.Lerp(1f, PullUntrue, (Mathf.Abs(cents) - PullTrue) / (PullFalse - PullTrue));
    }

    public static float Risen(float net, float light) => Mathf.Clamp(net + RisesAlone + RisesLight * light - SlipsBack, 0f, NetDeep);

    public static bool TownLacks(float sinceTown) => sinceTown >= ReefSpeaks.GapFrom && sinceTown < ReefSpeaks.GapFilled;

    public static float InTown(float ratio, float sinceTown)
    {
        if (TownLacks(sinceTown)) return Gives(ratio, ReefSpeaks.Chord(ReefSpeaks.Lacking, 2));
        float best = 0f;
        for (int f = 0; f < ReefSpeaks.Families; f++)
            for (int n = 0; n < 3; n++) best = Mathf.Max(best, 1f - Eased(Mathf.Abs(Cents(ratio, ReefSpeaks.Chord(f, n))) / GivesWhole));
        return best;
    }

    public static void Sung(float[] data, float ratio, float loud)
    {
        float hz = ratio * ReefSpeaks.Ground;
        for (int h = 1; h <= Partials; h++)
        {
            float much = loud * Partial(h, hz);
            for (int i = 0; i < data.Length && much > 0f; i++) data[i] += much * (float)System.Math.Sin(2.0 * System.Math.PI * hz * h * i / Noise.Rate);
        }
    }
}

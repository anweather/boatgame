using UnityEngine;

// The village's fire carried in a clay pot (#1744, behind -fire-in-a-pot, off), as plain rules: how long its embers live alone, what a breath gives them and what counts as one (the pot in both hands, held up close, the body still), and what rain, spray, a sea over the deck and a fall into the water take. Under a roof and below deck it is sheltered. Once out it stays out. Seconds are the player's own, not the hurried world's; PotAboard says whose hands it is in.
public struct PotEmbers
{
    public float life, held, sinceBreath;
    public bool wasClose;

    public readonly bool Out => life <= 0f;

    public static PotEmbers Fresh => new() { life = 1f, sinceBreath = 100f };
}

public struct EmberAir
{
    public float rain, spray;
    public bool sheltered, over, inTheSea, close;
}

public struct EmberHands
{
    public bool both, close;
    public float moves, turns;
}

public static class EmberPot
{
    public const string Flag = "-fire-in-a-pot";
    public static readonly bool On = CommandLine.Has(Flag);

    public const float AloneFor = 600f, RainTakes = 80f, SprayTakes = 400f, SeaOver = 0.45f, InTheLee = 0.4f;
    public const float BreathGives = 0.4f, DrawnIn = 1.4f, BlowsFor = 1.6f, StillUnder = 0.35f, TurnsUnder = 30f;
    public const float Dull = 0.5f, Grey = 0.3f, Failing = 0.22f, GroundReach = 3.2f;

    public static float Loses(in EmberAir air)
    {
        float wet = air.sheltered ? 0f : Rain(air.rain) / RainTakes + Mathf.Clamp01(air.spray) / SprayTakes;
        return 1f / AloneFor + wet * (air.close ? InTheLee : 1f);
    }

    static float Rain(float rain) => rain < Torches.Drizzle ? 0f : Mathf.Min(1f, rain / Torches.SteadyRain);

    public static bool Breathes(in EmberHands h) => h.both && h.close && h.moves < StillUnder && h.turns < TurnsUnder;

    public static PotEmbers Step(PotEmbers e, in EmberAir air, in EmberHands hands, float seconds)
    {
        if (e.Out) return e;
        if (air.inTheSea) return Dead(e);
        e.sinceBreath += seconds;
        e.life -= Loses(air) * seconds;
        if (air.over && !e.wasClose) e.life -= SeaOver * (air.close ? InTheLee : 1f);
        e.wasClose = air.over;
        e.held = Breathes(hands) ? e.held + seconds : 0f;
        if (e.held >= DrawnIn + BlowsFor && e.life > 0f)
        {
            e.held = 0f;
            e.life = Mathf.Min(1f, e.life + BreathGives);
        }
        if (e.held >= DrawnIn && e.life > 0f) e.sinceBreath = 0f;
        return e.life <= 0f ? Dead(e) : e;
    }

    static PotEmbers Dead(PotEmbers e) => new() { sinceBreath = e.sinceBreath, wasClose = e.wasClose };

    public static float Flare(in PotEmbers e) => e.Out ? 0f : e.held >= DrawnIn ? Mathf.Clamp01((e.held - DrawnIn) / FirstFire.FlareUp) : Mathf.Clamp01(1f - e.sinceBreath / FirstFire.FlareGone);

    public static float Glow(in PotEmbers e) => e.Out ? 0f : Mathf.Clamp01(0.06f + 0.34f * e.life + 0.6f * Flare(e));

    public static float Smoke(in PotEmbers e) => e.Out ? 0f : Mathf.Clamp01((Failing - e.life) / Failing) * 0.7f + 0.3f * Flare(e);

    public static Color Colour(in PotEmbers e) => e.Out ? new Color(0.09f, 0.08f, 0.075f) : Color.Lerp(Color.Lerp(new Color(0.24f, 0.04f, 0.02f), new Color(0.95f, 0.3f, 0.07f), Mathf.Sqrt(e.life)), new Color(1f, 0.62f, 0.22f), Flare(e));
}

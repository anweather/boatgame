using UnityEngine;

// The fisher who lies at anchor over a shoal of home's ways by night with a lamp in the boat (-sea-on-the-way), as plain sums of the place, the seed and the clock: out from dusk to dawn (Out), the boat with its bow to the wind and slowly swinging; a hand raised in a boat within Hears is a hail, and the answer is a call and the lamp lifted twice (Lifted), the same on every machine that sees the hand. A voice spoken within HearsVoice, or shouted within HearsShout, is a hail too. Whoever sits in the boat (FisherBody) turns to a crew within MindsFrom. The boat is the dugout of the thing half way (Boat).
public static class FisherAtNight
{
    public const float From = 17.6f, To = 6.4f, SeenFrom = 2600f, Hears = 170f, AnswersFor = 4.2f, AnswersAfter = 0.8f, Again = 9f, LampWide = 0.4f, FadesFrom = 1900f, NoPop = 700f, MindsFrom = 70f, MindsBy = 38f, HearsVoice = 70f, HearsShout = 140f, VoiceFrom = 0.12f, NearTo = 60f, FarTo = 420f, TurnsRate = 1.5f;

    public static bool Out(float hour) => hour >= From || hour <= To;

    public static float Lit(float hour, float away) => Out(hour) ? Mathf.Clamp01((SeenFrom - away) / (SeenFrom - FadesFrom)) : 0f;

    public static float Turn(int seed, float toTheWind, double world)
    {
        float own = Seeded.Unit(seed, 1, 5790);
        return toTheWind + 14f * Mathf.Sin((float)(world / (31.0 + 12.0 * own) % 1.0) * 6.2831853f) + 6f * Mathf.Sin((float)(world / 11.3 % 1.0) * 6.2831853f);
    }

    public static bool Answers(double now, double hailed, double answered) => now - hailed < 0.5 && now - answered > Again;

    public static float Lifted(double sinceAnswered)
    {
        float t = (float)sinceAnswered - AnswersAfter;
        return t < 0f || t > AnswersFor ? 0f : Mathf.Abs(Mathf.Sin(t / AnswersFor * 2f * Mathf.PI));
    }

    public static bool HeardFrom(float metres, float voice) => voice > VoiceFrom && metres < Mathf.Lerp(HearsVoice, HearsShout, Mathf.Clamp01((voice - VoiceFrom) / (1f - VoiceFrom)));

    public static bool Hailed(float metres, bool raised, float voice) => raised && metres < Hears || HeardFrom(metres, voice);

    public static float Every(float away) => away < NearTo ? 0f : away < FarTo ? 0.1f : 1.5f;

    public static float Minds(float metres) => Mathf.SmoothStep(0f, 1f, (MindsFrom - metres) / (MindsFrom - MindsBy));

    public static float Grips(double sinceAnswered)
    {
        float t = (float)sinceAnswered;
        return Mathf.SmoothStep(0f, 1f, t / AnswersAfter) * Mathf.SmoothStep(0f, 1f, (AnswersAfter + AnswersFor + 0.7f - t) / 0.7f);
    }

    public static SeatedNow Now(double world, Vector3 crew, float metres, float watched, double sinceAnswered, float water)
    {
        var from = SeatedAt.Sits + Vector3.up * 1.1f;
        float called = Grips(sinceAnswered);
        return new SeatedNow { t = (float)(world % 3600.0), watches = watched, up = Mathf.Atan2(crew.y - from.y, Mathf.Max(1f, metres)), minds = Mathf.Max(Minds(metres), called), lifted = Lifted(sinceAnswered), grips = called, water = water };
    }

    public static float GlowWide(float metres) => LampWide * Mathf.Lerp(0.3f, 1f, metres / 160f);

    public static float Bearing(Vector3 crew) => Mathf.Atan2(crew.x - SeatedAt.Sits.x, crew.z - SeatedAt.Sits.z);

    public static KitRecipe Boat(int seed)
    {
        var r = HalfWayShapes.Canoe(seed);
        RigShapes.Line(new Grown(r), HalfWayShapes.Painter, HalfWayShapes.Painter + new Vector3(0f, -2.6f, 3.4f), 0.1f, 0.022f, 8, CityLooks.OldRope);
        return r;
    }
}

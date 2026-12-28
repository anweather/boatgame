using UnityEngine;

// One's ears in the city under the sea as they are told to the sound (brief 414), over DeepHearing: how much of the water lies on each (both a little while one is in it, for the city's own sounds are made as an ear has them there; out of it in a bell of air one clears at once and the other after two seconds, which one by the bell), how long since one went in or out, and how a sound in the water comes: duller by its metres, left and right drawn in, and into a bell of air hardly at all.
public sealed class DeepEars
{
    public const float InTheWater = 0.35f, Shut = 0.85f, FirstBells = -30f, SkinDull = 0.8f, HzNear = 1800f, HzFar = 700f, HzBy = 25f;

    bool dry, known, lower;
    float since = 1000f, clock;

    public float? Since => since < 60f ? since : null;

    public bool Dry => dry;

    public void Step(bool nowDry, float airHigh, float time)
    {
        since += known ? Mathf.Max(0f, time - clock) : 0f;
        clock = time;
        if (known && nowDry != dry) since = 0f;
        (dry, known) = (nowDry, true);
        if (nowDry) lower = airHigh < FirstBells;
    }

    static float Left(float since, bool second)
    {
        float from = second ? DeepHearing.SecondEar : DeepHearing.FirstEar;
        return since < from ? Shut : Shut * Mathf.Exp(-(since - from) / DeepHearing.EarSwallows);
    }

    public (float first, float second) Dulled()
    {
        if (!dry) return (InTheWater, InTheWater);
        float a = Left(since, false), b = Left(since, true);
        if (a < 0.002f) a = 0f;
        if (b < 0.002f) b = 0f;
        return lower ? (b, a) : (a, b);
    }

    public static float Hz(float metres) => HzFar + HzNear * Mathf.Exp(-metres / HzBy);

    public double[] Comes(Vector3 ear, Vector3 ahead, Vector3 at)
    {
        var to = at - ear;
        float metres = to.magnitude, dull = Mathf.Clamp01(Mathf.Log(Hz(metres) / Openest) / Mathf.Log(Shuttest / Openest)), left = Mathf.Pow(10f, Down * dull / 20f);
        ahead.y = 0f;
        ahead = ahead.sqrMagnitude > 1e-4f ? ahead.normalized : Vector3.forward;
        var right = new Vector3(ahead.z, 0f, -ahead.x);
        float side = metres > 0.05f ? DeepHearing.Sides * Vector3.Dot(to, right) / metres : 0f;
        var from = ear + (right * side + ahead * Mathf.Sqrt(1f - side * side)) * Mathf.Max(metres, 1f);
        if (dry) (dull, left) = (SkinDull, Mathf.Pow(10f, (DeepHearing.SkinDb + Down * SkinDull) / 20f));
        return new double[] { metres, dull, left, from.x, from.y, from.z };
    }

    const float Openest = 16000f, Shuttest = 450f, Down = 12f;
}

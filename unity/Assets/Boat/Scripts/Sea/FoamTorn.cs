using UnityEngine;

// The foam torn from the waves (on since D65; -foam-torn <s> sets its strength, -not foam-torn leaves it out): the square of foam round the view (SeaFoam) is laid by a step of its own (SeaFoam.compute StepTorn) from every wave of the sea and not only those the mesh is fine enough to draw, so many small crests break beside the few large and the same share of the sea is foam near the eye and far from it; it keeps, beside the foam lying there and how fresh it is, the bubbles stirred under it and what breaks this moment, and spreads the foam along the wind alone. The sea's shader draws it by FoamTorn.hlsl. BreaksUnder is where a crest breaks (the surface's Jacobian) by the wind's strength, 0 to 6, set so that the share of the square in foam is what the plain foam's is at each (docs/sea-and-waves.md).
public static class FoamTorn
{
    public const string Flag = "-foam-torn";

    public static readonly float[] BreaksUnder = { -0.1f, 0.03f, 0.135f, 0.1f, 0.195f, 0.095f, 0.175f };

    public const float LastsFor = 3f, FreshFor = 1.5f, NowFor = 0.22f, StainFor = 2.6f, AlongSpread = 0.8f, StainSpread = 1.6f, MostSpread = 0.2f, LongShare = 0.35f, ShortShare = 2.6f, NearMore = 0.07f, NearFull = 70f, NearGone = 190f, FarShare = 0.6f, ShortFrom = 30f, ShortWhole = 11f;

    public static readonly float Switched = Strength(CommandLine.Given);

    public static float Strength(string[] args) => AllLooks.Strength(args, Flag);

    public const float LeastStep = 1f / 75f, LeastStepLow = 1f / 40f, MostStep = 0.05f;
    public const long MovesFor = 8;

    public static bool StepDue(float waited, long movedTexels, bool low = false) => waited >= (low ? LeastStepLow : LeastStep) || movedTexels >= MovesFor;

    static float Left(float dt, float lasts) => Mathf.Pow(1f / 3f, dt / lasts);

    public static Vector4 Laid(float strength, float dt) => new Vector4(Breakers.FoldAt(BreaksUnder, strength), Left(dt, LastsFor), Left(dt, NowFor), Left(dt, StainFor));

    public const float Finest = 0.9f, LongFrom = 16f, NotLaid = -1f, WindSea = 0f;
    public const int LongCoarser = 4;

    public static int Waves(Vector4[] waveA, Vector4[] waveB, int drawn, Vector2 windToward, Vector4[] longer, Vector4[] shortWay, Vector4[] shortFold)
    {
        var way = windToward.normalized;
        int shorter = 0;
        for (int i = 0; i < longer.Length; i++)
        {
            Vector4 a = waveA[i], b = waveB[i];
            float length = 2f * Mathf.PI / a.z, plain = i < drawn ? Mathf.Clamp01((length / Finest - 2f) * 0.5f) : 0f, squeeze = b.x * a.w * plain * a.z;
            var fold = new Vector4(squeeze * a.x * a.x, squeeze * a.y * a.y, squeeze * a.x * a.y, Weight(a, way));
            bool isShort = plain > 0f && length < LongFrom && b.w == WindSea;
            longer[i] = plain > 0f && !isShort ? fold : new Vector4(0f, 0f, 0f, NotLaid);
            if (!isShort) continue;
            shortWay[shorter] = new Vector4(a.x * a.z, a.y * a.z, b.y, i);
            shortFold[shorter++] = fold;
        }
        return shorter;
    }

    static float Weight(Vector4 wave, Vector2 way)
    {
        float from = 2f * Mathf.PI / ShortFrom, whole = 2f * Mathf.PI / ShortWhole, along = Mathf.Clamp01(wave.x * way.x + wave.y * way.y);
        return Mathf.Lerp(LongShare, ShortShare, Eased(from, whole, wave.z)) * Mathf.Lerp(1f, along * along, Eased(0.5f * from, from, wave.z));
    }

    static float Eased(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    public static readonly Vector4 Near = new Vector4(NearMore, NearFull, NearGone, 0f);

    public static float Fresh(float dt) => Left(dt, FreshFor);

    public static Vector4 Spread(Vector2 windToward, float dt)
    {
        var way = windToward.normalized;
        return new Vector4(way.x, way.y, Mathf.Min(AlongSpread * dt, MostSpread), Mathf.Min(StainSpread * dt, MostSpread));
    }

    public static Vector4 Shown(float strength) => new Vector4(Mathf.Clamp01(strength), FarShare, 0f, 0f);
}

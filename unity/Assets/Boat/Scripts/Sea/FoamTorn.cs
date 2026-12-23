using UnityEngine;

// The foam torn from the waves (off by default; -foam-torn <s> turns it on, s its strength, 1 when no number follows): the square of foam round the view (SeaFoam) is laid by a step of its own (SeaFoam.compute StepTorn) from every wave of the sea and not only those the mesh is fine enough to draw, so many small crests break beside the few large and the same share of the sea is foam near the eye and far from it; it keeps, beside the foam lying there and how fresh it is, the bubbles stirred under it and what breaks this moment, and spreads the foam along the wind alone. The sea's shader draws it by FoamTorn.hlsl. BreaksUnder is where a crest breaks (the surface's Jacobian) by the wind's strength, 0 to 6, set so that the share of the square in foam is what the plain foam's is at each (docs/sea-and-waves.md).
public static class FoamTorn
{
    public const string Flag = "-foam-torn";

    public static readonly float[] BreaksUnder = { -0.1f, 0.03f, 0.145f, 0.125f, 0.225f, 0.225f, 0.225f };

    public const float LastsFor = 3f, FreshFor = 1.5f, NowFor = 0.22f, StainFor = 2.6f, AlongSpread = 0.8f, StainSpread = 1.6f, MostSpread = 0.2f, LongShare = 0.35f, ShortShare = 2.6f, NearMore = 0.045f, NearFull = 25f, NearGone = 100f, FarShare = 0.6f, ShortFrom = 30f, ShortWhole = 11f;

    public static float Strength(string[] args)
    {
        int at = System.Array.IndexOf(args, Flag);
        if (at < 0) return 0f;
        if (at + 1 < args.Length && float.TryParse(args[at + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float s)) return Mathf.Max(0f, s);
        return 1f;
    }

    static float Left(float dt, float lasts) => Mathf.Pow(1f / 3f, dt / lasts);

    public static Vector4 Laid(float strength, float dt) => new Vector4(Breakers.FoldAt(BreaksUnder, strength), Left(dt, LastsFor), Left(dt, NowFor), Left(dt, StainFor));

    public static readonly Vector4 Short = new Vector4(LongShare, ShortShare, 2f * Mathf.PI / ShortFrom, 2f * Mathf.PI / ShortWhole);

    public static readonly Vector4 Near = new Vector4(NearMore, NearFull, NearGone, 0f);

    public static float Fresh(float dt) => Left(dt, FreshFor);

    public static Vector4 Spread(Vector2 windToward, float dt)
    {
        var way = windToward.normalized;
        return new Vector4(way.x, way.y, Mathf.Min(AlongSpread * dt, MostSpread), Mathf.Min(StainSpread * dt, MostSpread));
    }

    public static Vector4 Shown(float strength) => new Vector4(Mathf.Clamp01(strength), FarShare, 0f, 0f);
}

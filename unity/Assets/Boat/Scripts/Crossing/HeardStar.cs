using UnityEngine;

// The low star that is the fire over the city above the clouds, as the numbers one draws it from (ShoreSign.shader's glow, its cards a few pixels wide): laid at Drawn from the eye and no farther, for the far plane would cut it, in its true direction and as high over the sea's edge as the round world leaves it (CitiesHeard.StarUp); and how bright: a wood fire of three square metres is some 30,000 candles, thinned by the air between (Air) and by the square of the way, held against the faintest star an eye is sure of; and its path on the water on a still night (Path), as any light so low has one, from the sea's edge to the eye and broken by the waves, gone as the wind rises past Ruffled. The lamp on a raft that goes by itself, and the lights of the fish, are the same card laid where they are (Lamp).
public static class HeardStar
{
    public const float Drawn = 12000f, Candles = 30000f, Faintest = 1.6e-8f, Magnitudes = 5f, Wide = 1.7f, PathKind = 10f, PathFrom = 14f, PathTo = 2600f, PathWide = 0.0042f, Still = 2f, Ruffled = 7f, PathShare = 0.55f;
    public const int Cards = 9, PathCards = 220;
    static readonly Vector3 warm = new(1f, 0.6f, 0.3f);

    public static float Lux(float away, float humidity) => Candles * Mathf.Exp(-away / Air.ReachIn(humidity)) / (away * away);

    public static float Share(float away, float humidity) => Mathf.Clamp01(2.5f * Mathf.Log10(Mathf.Max(1e-12f, Lux(away, humidity)) / Faintest) / Magnitudes);

    public static (Vector4 at, Vector4 kind, Vector4 colour) Card(Vector3 eye, Vector2 way, float up, float share, float pixel)
    {
        float dip = WorldShapes.Now.HorizonDip(eye.y), wide = Drawn * pixel * Wide;
        float high = eye.y + Drawn * (Mathf.Tan(up * Mathf.Deg2Rad) - dip) + WorldShapes.Now.Drop(Drawn, 0f);
        return (new Vector4(eye.x + way.x * Drawn, high, eye.z + way.y * Drawn, 1f), new Vector4((float)ShoreLook.Glow, wide * 2.2f, pixel * ShoreSignCards.PixelsLeast, wide), new Vector4(warm.x, warm.y, warm.z, 7f * share));
    }

    public static float PathSeen(float wind) => Mathf.Clamp01((Ruffled - wind) / (Ruffled - Still));

    public static (Vector4 at, Vector4 kind, Vector4 wind, Vector4 colour) Path(Vector3 eye, float level, Vector2 way, float share, float pixel, float to = PathTo) =>
        (new Vector4(eye.x, level, eye.z, PathFrom), new Vector4(PathKind, to, pixel * ShoreSignCards.PixelsLeast * 0.6f, PathWide * Mathf.Sqrt(Mathf.Max(1f, (eye.y - level) / 2.5f))), new Vector4(way.x, 0f, way.y, PathShare * share), new Vector4(warm.x, warm.y, warm.z, 1.5f));

    public static (Vector4 at, Vector4 kind, Vector4 colour) Lamp(Vector3 at, float away, float size, float share, float pixel)
    {
        float wide = Mathf.Max(size, away * pixel * Wide);
        return (new Vector4(at.x, at.y, at.z, 1f), new Vector4((float)ShoreLook.Glow, wide * 1.4f, pixel * ShoreSignCards.PixelsLeast, wide * 0.6f), new Vector4(1f, 0.68f, 0.34f, 5f * share));
    }
}

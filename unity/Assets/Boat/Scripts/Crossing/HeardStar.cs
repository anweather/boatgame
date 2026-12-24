using UnityEngine;

// The low star that is the fire over the city above the clouds, as the numbers one draws it from (ShoreSign.shader's glow, its cards a few pixels wide): laid at Drawn from the eye and no farther, for the far plane would cut it, in its true direction and as high over the sea's edge as the round world leaves it (CitiesHeard.StarUp); and how bright: a wood fire of three square metres is some 30,000 candles, thinned by the air between (Air) and by the square of the way, held against the faintest star an eye is sure of.
public static class HeardStar
{
    public const float Drawn = 12000f, Candles = 30000f, Faintest = 1.6e-8f, Magnitudes = 5f, Wide = 1.7f;
    public const int Cards = 9;

    public static float Lux(float away, float humidity) => Candles * Mathf.Exp(-away / Air.ReachIn(humidity)) / (away * away);

    public static float Share(float away, float humidity) => Mathf.Clamp01(2.5f * Mathf.Log10(Mathf.Max(1e-12f, Lux(away, humidity)) / Faintest) / Magnitudes);

    public static (Vector4 at, Vector4 kind, Vector4 colour) Card(Vector3 eye, Vector2 way, float up, float share, float pixel)
    {
        float dip = WorldShapes.Now.HorizonDip(eye.y), wide = Drawn * pixel * Wide;
        float high = eye.y + Drawn * (Mathf.Tan(up * Mathf.Deg2Rad) - dip) + WorldShapes.Now.Drop(Drawn, 0f);
        return (new Vector4(eye.x + way.x * Drawn, high, eye.z + way.y * Drawn, 1f), new Vector4((float)ShoreLook.Glow, wide * 2.2f, pixel * ShoreSignCards.PixelsLeast, wide), new Vector4(1f, 0.7f, 0.42f, 7f * share));
    }
}

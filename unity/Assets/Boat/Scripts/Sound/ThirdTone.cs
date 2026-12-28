using UnityEngine;

// The wave of one throat of the third note (briefs 351 and 390): how loud each of its partials is, and a tone of them, for the tests that listen to two of them beat.
public static class ThirdTone
{
    public const int Partials = 8;

    public static float Partial(int which, float hz) => hz * which > ReefHum.Highest * 0.85f ? 0f : ReefHum.Rings(hz * which, 1f) / Mathf.Pow(which, 0.35f);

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

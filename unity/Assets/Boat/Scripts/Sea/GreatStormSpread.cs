using UnityEngine;

// How wide a great storm's cloud spreads as drawn (B135): its deck, rain and grey veils shading out tens of kilometres from its heart and its high veil wider still, added to the drawn copy of the weather map only; the map the sea and the boats read is left as the weather makes it.
public static class GreatStormSpread
{
    public const float DeckReach = 30000f, VeilReach = 55000f;
    public const float DeckDark = 0.62f, DeckOvercast = 0.75f, DeckDamp = 0.8f, RainSheet = 0.7f, MidVeil = 0.8f, HighVeil = 0.7f;

    public static float Greatness(WeatherCells.Local l) =>
        l.storm * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Sky.MurkFromSize, Sky.MurkFullSize, l.size));

    public static void Spread(float[] great, int n, float texel, float reach, float[] veil)
    {
        float step = texel / reach, slant = step * 1.41421356f;
        for (int k = 0; k < n * n; k++) veil[k] = great[k];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float v = veil[j * n + i];
                if (i > 0) v = Mathf.Max(v, veil[j * n + i - 1] - step);
                if (j > 0)
                {
                    v = Mathf.Max(v, veil[(j - 1) * n + i] - step);
                    if (i > 0) v = Mathf.Max(v, veil[(j - 1) * n + i - 1] - slant);
                    if (i < n - 1) v = Mathf.Max(v, veil[(j - 1) * n + i + 1] - slant);
                }
                veil[j * n + i] = v;
            }
        for (int j = n - 1; j >= 0; j--)
            for (int i = n - 1; i >= 0; i--)
            {
                float v = veil[j * n + i];
                if (i < n - 1) v = Mathf.Max(v, veil[j * n + i + 1] - step);
                if (j < n - 1)
                {
                    v = Mathf.Max(v, veil[(j + 1) * n + i] - step);
                    if (i < n - 1) v = Mathf.Max(v, veil[(j + 1) * n + i + 1] - slant);
                    if (i > 0) v = Mathf.Max(v, veil[(j + 1) * n + i - 1] - slant);
                }
                veil[j * n + i] = v;
            }
        for (int k = 0; k < n * n; k++) veil[k] = Mathf.Max(0f, veil[k]);
    }

    public static float Shade(float spread) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(spread));

    public static uint Weather(uint px, float deck) =>
        Up(Up(Up(px, 0, DeckDamp * deck), 16, DeckDark * deck), 24, DeckOvercast * deck);

    public static uint Sheets(uint px, float deck, float veil) =>
        Up(Up(Up(px, 0, HighVeil * veil), 8, MidVeil * deck), 16, RainSheet * deck * deck);

    public static uint Up(uint px, int shift, float to)
    {
        uint was = (px >> shift) & 255u, now = (uint)Mathf.RoundToInt(Mathf.Clamp01(to) * 255f);
        return now > was ? (px & ~(255u << shift)) | (now << shift) : px;
    }
}

// The thatch's palette, a texel a straw's tone, as TestGroundScattered (Unity's half) colours it: the numbers are its own, written again here as that file cannot build without Unity.
using UnityEngine;

public static class Straw
{
    const float Shaded = 0.45f, Sunned = 0.77f, Greyed = 0.7f, Dulled = 0.52f, Shadow = 0.68f, Aged = 0.6f;

    static readonly Color TurfSoil = new Color(0.2f, 0.16f, 0.11f), TurfDead = new Color(0.36f, 0.31f, 0.19f), TurfDark = new Color(0.2f, 0.24f, 0.12f), TurfLight = new Color(0.43f, 0.45f, 0.26f);

    public static Color Colour(int i, int j)
    {
        const float last = GabledThatch.StrawColumns - 1f;
        if (j >= GabledThatch.TurfRow)
        {
            var turf = i == 0 ? TurfSoil : i == 1 ? TurfDead : Color.Lerp(TurfDark, TurfLight, (i - 2f) / (last - 2f));
            return j % 2 == 1 ? turf * Shadow : turf;
        }
        var swatch = Swatches.Base(Substance.Straw).colour;
        float grey = 0.299f * swatch.r + 0.587f * swatch.g + 0.114f * swatch.b;
        var aged = Color.Lerp(swatch, new Color(grey, grey, grey), Greyed) * Dulled;
        var c = Color.Lerp(swatch * Shaded, swatch * Sunned, i / last);
        if (j >= GabledThatch.OldRow) c = Color.Lerp(c, aged * (0.8f + 0.4f * i / last), Aged);
        return j % 2 == 1 ? c * Shadow : c;
    }
}

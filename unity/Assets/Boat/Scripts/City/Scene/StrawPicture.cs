using UnityEngine;

// The small picture a thatched roof is coloured from (GabledThatch): straw from the material library's, fresh to old and greyed, turf with its soil and dead grass in the rows from TurfRow, every second row a lip's shadow.
public static class StrawPicture
{
    const float StrawShaded = 0.45f, StrawSunned = 0.77f, StrawGreyed = 0.7f, StrawDulled = 0.52f, StrawShadow = 0.68f, StrawAged = 0.6f;

    static readonly Color TurfSoil = new(0.2f, 0.16f, 0.11f), TurfDead = new(0.36f, 0.31f, 0.19f), TurfDark = new(0.2f, 0.24f, 0.12f), TurfLight = new(0.43f, 0.45f, 0.26f);

    static Color TurfColour(int i, int j)
    {
        var c = i == 0 ? TurfSoil : i == 1 ? TurfDead : Color.Lerp(TurfDark, TurfLight, (i - 2f) / (GabledThatch.StrawColumns - 3f));
        if (j % 2 == 1) c *= StrawShadow;
        c.a = 0f;
        return c;
    }

    public static Texture2D Made()
    {
        var t = new Texture2D(GabledThatch.StrawColumns, GabledThatch.StrawRows, TextureFormat.RGBA32, false) { name = "Straw", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        for (int j = 0; j < t.height; j++)
            for (int i = 0; i < t.width; i++) t.SetPixel(i, j, Colour(i, j));
        t.Apply(false);
        return t;
    }

    public static Color Colour(int i, int j)
    {
        if (j >= GabledThatch.TurfRow) return TurfColour(i, j);
        var swatch = Swatches.Base(Substance.Straw).colour;
        var grey = new Color(swatch.grayscale, swatch.grayscale, swatch.grayscale);
        var aged = Color.Lerp(swatch, grey, StrawGreyed) * StrawDulled;
        var c = Color.Lerp(swatch * StrawShaded, swatch * StrawSunned, i / (GabledThatch.StrawColumns - 1f));
        if (j >= 2) c = Color.Lerp(c, aged * (0.8f + 0.4f * i / (GabledThatch.StrawColumns - 1f)), StrawAged);
        if (j % 2 == 1) c *= StrawShadow;
        c.a = 0f;
        return c;
    }
}

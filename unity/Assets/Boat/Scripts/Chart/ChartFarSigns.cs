using UnityEngine;

// The marks on the chart for what a crew saw from a seat at a trail's end (-trails-to-views): a mast with a flag on a lying hull, a smoke, or three strokes over an island behind; and a ring wound round and round for a whirlpool a found stick told of.
internal static class ChartFarSigns
{
    public static void Draw(Chart chart, ChartCanvas cv, System.Func<float, float> PX, System.Func<float, float> PY)
    {
        int g = cv.look.glyph;
        foreach (var s in chart.seen.Values)
        {
            float x = PX(s.x), y = PY(s.y);
            if (s.what == SeenFar.Mast) Mast(cv, x, y, g);
            else if (s.what == SeenFar.Smoke) Smoke(cv, x, y, g);
            else if (s.what == SeenFar.Whirl) Whirl(cv, x, y, g);
            else Strokes(cv, x, y, g);
        }
    }

    static void Mast(ChartCanvas cv, float x, float y, int g)
    {
        cv.Line(x - g * 1.1f, y + g * 0.3f, x + g * 1.1f, y + g * 0.6f, 1.8f, 0.9f);
        cv.Line(x - g * 0.5f, y + g * 0.4f, x + g * 0.15f, y - g * 2f, 1.5f, 0.9f);
        cv.Line(x + g * 0.6f, y + g * 0.45f, x + g * 0.15f, y - g * 2f, 1.5f, 0.9f);
        cv.Line(x + g * 0.15f, y - g * 2f, x + g * 1.3f, y - g * 1.6f, 1.8f, 0.9f);
    }

    static void Smoke(ChartCanvas cv, float x, float y, int g)
    {
        for (int k = 0; k < 18; k++) cv.Dot(x + g * 0.35f * Mathf.Sin(k * 0.55f) + 0.02f * g * k, y - g * (0.6f + 0.16f * k), 0.9f + 0.05f * k, 0.75f);
    }

    static void Whirl(ChartCanvas cv, float x, float y, int g)
    {
        for (int k = 0; k < 40; k++)
        {
            float a = k * 0.36f, b = a + 0.36f, near = g * (0.25f + 0.055f * k), far = g * (0.25f + 0.055f * (k + 1));
            cv.Line(x + near * Mathf.Cos(a), y + near * Mathf.Sin(a) * 0.8f, x + far * Mathf.Cos(b), y + far * Mathf.Sin(b) * 0.8f, 1.6f, 0.9f);
        }
    }

    static void Strokes(ChartCanvas cv, float x, float y, int g)
    {
        for (int k = 0; k < 3; k++) cv.Line(x + g * (k - 1f) * 0.8f, y - g * 1.4f, x + g * (k - 1f) * 1.2f, y - g * 2.1f, 1.3f, 0.8f);
    }
}

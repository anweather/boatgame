using UnityEngine;

// The chart's span and its redrawing (H10, the user: "this fills up the entire map that you're looking at when you only know a little bit, and then as you know more, the little bit you know is smaller"): the cloth shows a span of the world that is a whole number of steps up from the first (a few of the home island's lengths across), centred on what is known; when what is known, with a margin, no longer fits, the chart is redrawn at the smallest step that holds it (each step half the scale of the one before), eased from the old span to the new, and never between. The span is worked out from what is known alone, so it says nothing of the world beyond it; once the crew has sailed round, the span is the world's own width and the cloth's east and west edges join.
public sealed class ChartSpan
{
    public int step = -1;
    public float centreX, centreY;
    public bool joined;
    public int redraws;
    public float yardstick;

    float fromWidth, fromX, fromY, since = float.MaxValue;

    public float Width(ChartSettings s) => joined ? World.Around : yardstick * s.homesAcrossFirst * Mathf.Pow(s.stepScale, Mathf.Max(step, 0));

    public float Height(ChartSettings s) => Width(s) / s.aspect;

    public bool Easing(ChartSettings s) => since < s.easeSeconds;

    public void Fit(Chart chart)
    {
        var s = chart.settings;
        yardstick = chart.Yardstick;
        if (!chart.Known(out var box)) return;
        if (joined) return;
        if (step >= 0 && !chart.round && Holds(box, Width(s), centreX, centreY, s)) return;
        float oldWidth = step >= 0 ? Width(s) : 0f, oldX = centreX, oldY = centreY;
        if (chart.round)
        {
            joined = true;
            centreX = IslandPlan.Home(chart.worldSeed).centre.x;
            centreY = Snap(box.CentreY, Width(s) * s.centreSnap);
        }
        else
            for (int n = Mathf.Max(step, 0); n <= s.mostSteps; n++)
            {
                step = n;
                float w = Width(s);
                float x = Snap(box.CentreX, w * s.centreSnap), y = Snap(box.CentreY, w * s.centreSnap);
                if (!Holds(box, w, x, y, s) && n < s.mostSteps) continue;
                centreX = x;
                centreY = y;
                break;
            }
        if (oldWidth > 0f)
        {
            redraws++;
            fromWidth = oldWidth;
            fromX = oldX;
            fromY = oldY;
            since = 0f;
        }
    }

    static float Snap(float v, float grid) => grid > 0f ? Mathf.Round(v / grid) * grid : v;

    public static bool Holds(ChartBox box, float width, float x, float y, ChartSettings s)
    {
        float height = width / s.aspect, m = s.margin * width;
        return box.xMin - m >= x - width * 0.5f && box.xMax + m <= x + width * 0.5f && box.yMin - m >= y - height * 0.5f && box.yMax + m <= y + height * 0.5f;
    }

    public void Advance(float seconds, ChartSettings s)
    {
        if (since < s.easeSeconds) since += seconds;
    }

    public void Settle() => since = float.MaxValue;

    public void Drawn(ChartSettings s, out float width, out float x, out float y)
    {
        width = Width(s);
        x = centreX;
        y = centreY;
        if (since >= s.easeSeconds || fromWidth <= 0f) return;
        float t = Mathf.Clamp01(since / s.easeSeconds);
        t = t * t * (3f - 2f * t);
        width = Mathf.Exp(Mathf.Lerp(Mathf.Log(fromWidth), Mathf.Log(width), t));
        x = Mathf.Lerp(fromX, x, t);
        y = Mathf.Lerp(fromY, y, t);
    }
}

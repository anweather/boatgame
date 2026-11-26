using UnityEngine;

// The chart's span and its redrawing (H10, H12; the user: "this fills up the entire map that you're looking at when you only know a little bit, and then as you know more, the little bit you know is smaller", and 2026-11-26: "each redraw doubles the distance the sheet covers"): the sheet shows a span of the world that is a whole number of doublings up from the first (a few of the home island's lengths across), centred on what is known; when what is known, with a margin, no longer fits, the chart is redrawn at twice the span, one doubling a redraw, what is known set against the side it has not outgrown so that the room lies the way it grew (centred on it along a side it fits), an event the game hears (Chart.Redrawn), eased from the old span to the new, and never between. Each redraw takes the day's sail its knotted cord is tied by. The span is worked out from what is known alone, so it says nothing of the world beyond it; once the crew has sailed round, the span is the world's own width and the sheet's east and west edges join.
public sealed class ChartSpan
{
    public int step = -1;
    public float centreX, centreY;
    public bool joined;
    public int redraws;
    public float yardstick;
    public float daySail;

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
        if (step < 0 && chart.round)
        {
            joined = true;
            step = 0;
            centreX = IslandPlan.Home(chart.worldSeed).centre.x;
            centreY = Snap(box.CentreY, Width(s) * s.centreSnap);
            daySail = chart.DaySail;
            return;
        }
        if (step < 0)
        {
            First(box, s);
            daySail = chart.DaySail;
            return;
        }
        float easeFrom = Width(s), easeX = centreX, easeY = centreY;
        if (chart.round)
        {
            float was = Width(s);
            joined = true;
            centreX = IslandPlan.Home(chart.worldSeed).centre.x;
            centreY = Snap(box.CentreY, Width(s) * s.centreSnap);
            Redrawn(chart, was);
        }
        else
        {
            float wasW = Width(s), wasH = wasW / s.aspect, m = s.margin * wasW;
            int eastward = box.xMax + m > centreX + wasW * 0.5f ? 1 : box.xMin - m < centreX - wasW * 0.5f ? -1 : 0;
            int northward = box.yMax + m > centreY + wasH * 0.5f ? 1 : box.yMin - m < centreY - wasH * 0.5f ? -1 : 0;
            while (step < s.mostSteps)
            {
                float was = Width(s);
                step++;
                float w = Width(s);
                centreX = Snap(Lean(box.xMin, box.xMax, w, s.margin * w, w * s.centreSnap, eastward), w * s.centreSnap);
                centreY = Snap(Lean(box.yMin, box.yMax, w / s.aspect, s.margin * w, w * s.centreSnap, northward), w * s.centreSnap);
                Redrawn(chart, was);
                if (Holds(box, w, centreX, centreY, s)) break;
            }
        }
        fromWidth = easeFrom;
        fromX = easeX;
        fromY = easeY;
        since = 0f;
    }

    static float Lean(float min, float max, float across, float margin, float grid, int toward)
    {
        float middle = (min + max) * 0.5f, room = across - (max - min) - 2f * margin;
        return middle + toward * Mathf.Max(0f, room * 0.5f - grid);
    }

    void First(ChartBox box, ChartSettings s)
    {
        for (int n = 0; n <= s.mostSteps; n++)
        {
            step = n;
            float w = Width(s);
            float x = Snap(box.CentreX, w * s.centreSnap), y = Snap(box.CentreY, w * s.centreSnap);
            if (!Holds(box, w, x, y, s) && n < s.mostSteps) continue;
            centreX = x;
            centreY = y;
            return;
        }
    }

    void Redrawn(Chart chart, float was)
    {
        redraws++;
        daySail = chart.DaySail;
        chart.Redrew(new ChartRedraw { from = was, to = Width(chart.settings), daySail = daySail, joined = joined, redraws = redraws });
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

public struct ChartRedraw
{
    public float from, to, daySail;
    public bool joined;
    public int redraws;
}

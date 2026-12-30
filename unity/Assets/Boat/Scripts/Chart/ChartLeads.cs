using System.Collections.Generic;
using UnityEngine;

// The crew's leading marks drawn on its chart (#1782, behind -leading-marks): the low mark a round dot, the tall one a red top on a staff behind it, set apart so they can be told at any span, and in red strokes the line out to sea on which the two are one.
internal static class ChartLeads
{
    const float Apart = 1.7f, OutLeast = 5f, OutMetres = 500f, Stroke = 0.7f;

    public static void Draw(IReadOnlyList<LeadingLine> leads, ChartCanvas cv, float mpp, System.Func<float, float> PX, System.Func<float, float> PY)
    {
        int g = cv.look.glyph;
        foreach (var l in leads)
        {
            var stone = new Vector2(PX(l.near.x), PY(l.near.y));
            var sea = new Vector2(l.Seaward.x, -l.Seaward.y);
            var pole = stone - sea * Mathf.Max(l.Between / mpp, g * Apart);
            float out_ = Mathf.Max(OutMetres / mpp, g * OutLeast);
            for (float t = g; t < out_; t += g * Stroke * 1.7f)
            {
                var from = stone + sea * t;
                var to = stone + sea * Mathf.Min(t + g * Stroke, out_);
                cv.Line(from.x, from.y, to.x, to.y, 1.5f, 0.9f, true);
            }
            cv.Dot(stone.x, stone.y, g * 0.36f, 0.95f);
            cv.Line(pole.x, pole.y, pole.x, pole.y - g * 1.5f, 1.6f, 0.95f);
            cv.Triangle(new Vector2(pole.x - g * 0.55f, pole.y - g * 1.3f), new Vector2(pole.x + g * 0.55f, pole.y - g * 1.3f), new Vector2(pole.x, pole.y - g * 2.3f), 0.95f, true);
        }
    }
}

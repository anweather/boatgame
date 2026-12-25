using System.Collections.Generic;
using UnityEngine;

// The marks of a crew that has lost the land it knows (#1670), on the crew's chart: at the last place it was sure of, her small picture, smaller and paler, a short stroke the way she headed and nothing ahead of it, and the hour as the sun's arc over the sea's line, a dot where the sun stood (a star, under the line, by night); and, when known land is in sight again, a loop drawn round that island by hand, its ends crossing.
public static class ChartLostMarks
{
    internal const float FullInk = 0.95f, PaleInk = 0.45f, LastSureSize = 0.75f, ArcRadius = 12f, StrokeLong = 30f, LoopOut = 9f;

    internal static void LastSure(ChartCanvas cv, float x, float y, ChartMark mark, List<SheetBox> taken)
    {
        float turn = mark.heading * Mathf.Deg2Rad;
        var way = new Vector2(Mathf.Sin(turn), -Mathf.Cos(turn));
        cv.Dot(x, y, 2.2f, PaleInk, true);
        cv.Line(x + way.x * 5f, y + way.y * 5f, x + way.x * StrokeLong, y + way.y * StrokeLong, 1.3f, PaleInk, true);
        var at = ChartLines.Beside(cv, x, y, way, taken);
        if (!mark.afoot) ChartLines.HerPicture(cv, at, mark.kind, 1, LastSureSize, PaleInk);
        Hour(cv, ChartLines.Beside(cv, x, y, way, taken), mark.hour);
    }

    static void Hour(ChartCanvas cv, Vector2 at, float hour)
    {
        cv.Line(at.x - ArcRadius * 1.3f, at.y, at.x + ArcRadius * 1.3f, at.y, 1.2f, PaleInk, true);
        for (int k = 0; k <= 24; k++)
        {
            float a = k / 24f * Mathf.PI;
            cv.Dot(at.x + Mathf.Cos(a) * ArcRadius, at.y - Mathf.Sin(a) * ArcRadius, 0.6f, PaleInk * 0.7f, true);
        }
        var sun = SunOnArc(hour);
        float sx = at.x + sun.x * ArcRadius, sy = at.y - sun.y * ArcRadius;
        if (sun.y >= 0f)
        {
            cv.Dot(sx, sy, 2.6f, 0.85f, true);
            return;
        }
        cv.Line(sx - 3.5f, sy, sx + 3.5f, sy, 1.2f, 0.85f, true);
        cv.Line(sx, sy - 3.5f, sx, sy + 3.5f, 1.2f, 0.85f, true);
    }

    public static Vector2 SunOnArc(float hour)
    {
        float a = (hour - 6f) / 12f * Mathf.PI;
        return new Vector2(Mathf.Cos(a), Mathf.Sin(a));
    }

    internal static void KnownAgain(Chart chart, ChartCanvas cv, float mpp, System.Func<float, float> PX, System.Func<float, float> PY, Dictionary<long, float> grown, long found)
    {
        if (!chart.islands.TryGetValue(found, out var island)) return;
        float x = PX(island.x), y = PY(island.y), r = island.width * 0.5f * grown[found] / mpp + LoopOut;
        const float Round = 2f * Mathf.PI * 1.08f;
        int n = Mathf.CeilToInt(r * Round);
        for (int k = 0; k <= n; k++)
        {
            float t = k / (float)n, a = -1.2f + t * Round, wide = r * (0.96f + 0.12f * t + 0.03f * Mathf.Sin(a * 2f));
            cv.Dot(x + Mathf.Cos(a) * wide * 1.08f, y + Mathf.Sin(a) * wide, 1.1f, 0.8f, true);
        }
    }
}

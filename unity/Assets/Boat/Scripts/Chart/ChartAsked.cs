using System.Collections.Generic;
using UnityEngine;

// Marks handed in to be drawn on the chart in its red ink (#1568): each a small picture in strokes, beside the island it is for and clear of it, a second for the same island next to the first; or, for an island off the sheet, at the edge toward it, where the chart has its faint peak; or, for a place the chart has not got, at the sheet's edge on its bearing from where it is looked for. The chart is told what to draw and where, and not what for.
public readonly struct AskedMark
{
    public readonly long island;
    public readonly Vector2 from;
    public readonly float bearing;
    public readonly bool atTheEdge;
    public readonly Vector2[][] strokes;

    public AskedMark(long island, Vector2 from, float bearing, bool atTheEdge, Vector2[][] strokes)
    {
        this.island = island;
        this.from = from;
        this.bearing = bearing;
        this.atTheEdge = atTheEdge;
        this.strokes = strokes;
    }
}

public static class ChartAsked
{
    const float Size = 2.4f, Thick = 2.6f, Clear = 1.5f;

    internal static void Draw(Chart chart, ChartCanvas cv, float mpp, System.Func<float, float> PX, System.Func<float, float> PY, Dictionary<long, float> grown, IReadOnlyList<AskedMark> marks)
    {
        float size = cv.look.glyph * Size, inset = cv.look.border + size * Clear;
        var taken = new Dictionary<long, int>();
        foreach (var mark in marks)
        {
            Vector2 at;
            if (mark.atTheEdge) at = Edge(cv, new Vector2(PX(mark.from.x), PY(mark.from.y)), mark.bearing, inset);
            else if (chart.islands.TryGetValue(mark.island, out var island))
            {
                taken.TryGetValue(mark.island, out int before);
                taken[mark.island] = before + 1;
                float off = Mathf.Max(island.width * 0.5f * grown[island.key] / mpp, 3f) + size * Clear;
                Vector2 lies = new(PX(island.x), PY(island.y)), middle = new(cv.w * 0.5f, cv.h * 0.5f);
                bool onTheSheet = lies.x > inset && lies.y > inset && lies.x < cv.w - inset && lies.y < cv.h - inset;
                at = onTheSheet ? lies + new Vector2(off + before * size * 2.6f, -off * 0.4f) : Edge(cv, middle, Mathf.Atan2(lies.x - middle.x, middle.y - lies.y) * Mathf.Rad2Deg, inset) - new Vector2(before * size * 2.6f, 0f);
            }
            else continue;
            at = new Vector2(Mathf.Clamp(at.x, inset, cv.w - inset), Mathf.Clamp(at.y, inset, cv.h - inset - cv.look.cordInset));
            foreach (var stroke in mark.strokes)
                for (int k = 1; k < stroke.Length; k++) cv.Line(at.x + stroke[k - 1].x * size, at.y - stroke[k - 1].y * size, at.x + stroke[k].x * size, at.y - stroke[k].y * size, Thick, 1f, true);
        }
    }

    static Vector2 Edge(ChartCanvas cv, Vector2 from, float bearing, float inset)
    {
        var way = new Vector2(Mathf.Sin(bearing * Mathf.Deg2Rad), -Mathf.Cos(bearing * Mathf.Deg2Rad));
        float Until(float at, float along, float most) => Mathf.Abs(along) < 1e-4f ? float.MaxValue : ((along > 0f ? most - inset : inset) - at) / along;
        return from + way * Mathf.Max(0f, Mathf.Min(Until(from.x, way.x, cv.w), Until(from.y, way.y, cv.h)));
    }
}

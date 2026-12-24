using System.Collections.Generic;
using UnityEngine;

// Each boat's way on the chart in red, told apart by the boat (#1665): the raft's in dots, a canoe's in short strokes, the ship's in long ones, a second of a kind's in twos, her own small picture beside the end of it, clear of the islands; a person's who is aboard none in footprints; and an arrowhead at the end of the one line that is the chart holder's, the way they go (B369).
internal static class ChartLines
{
    public static void Tracks(Chart chart, ChartCanvas cv, float mpp, System.Func<float, float> PX, System.Func<float, float> PY, List<SheetBox> islands, ChartTrack arrow, ChartMark mark)
    {
        var taken = new List<SheetBox>(islands);
        if (mark != null && !mark.sure) ChartLostMarks.LastSure(cv, PX(mark.at.x), PY(mark.at.y), mark, taken);
        foreach (var track in chart.tracks)
        {
            if (track.legs.Count == 0) continue;
            int number = track.afoot ? 1 : Mathf.Clamp(chart.NumberOfHerKind(track), 1, cv.look.tallyMost);
            foreach (var leg in track.legs) Leg(cv, leg, track, number, mpp, PX, PY);
            float x = PX(track.End.x), y = PY(track.End.y);
            var way = track.Way(out var from, out var to) ? new Vector2((World.Near(to.x, from.x) - from.x) / mpp, PY(to.y) - PY(from.y)).normalized : Vector2.zero;
            bool hers = mark != null && !mark.sure && track.of == mark.line && track.afoot == mark.afoot, elsewhere = mark != null && mark.elsewhere.Contains(track.of);
            if (hers) continue;
            if (!track.afoot) HerPicture(cv, Beside(cv, x, y, way, taken), track.kind, number, 1f, elsewhere ? ChartLostMarks.PaleInk : ChartLostMarks.FullInk);
            if (track == arrow && !elsewhere && way != Vector2.zero) WayGoing(cv, x, y, way);
        }
    }

    static readonly float[] SidesTried = { 90f, -90f, 135f, -135f, 45f, -45f, 180f, 0f };

    internal static Vector2 Beside(ChartCanvas cv, float x, float y, Vector2 way, List<SheetBox> taken)
    {
        float s = cv.look.boatMark, going = way == Vector2.zero ? 0f : Mathf.Atan2(way.y, way.x);
        int half = Mathf.CeilToInt(s * 1.2f), edge = cv.look.border + half;
        Vector2 At(float side, float off) => new Vector2(x + Mathf.Cos(going + side * Mathf.Deg2Rad) * off, y + Mathf.Sin(going + side * Mathf.Deg2Rad) * off);
        SheetBox Round(Vector2 at) => new SheetBox(Mathf.RoundToInt(at.x) - half, Mathf.RoundToInt(at.y) - half, half * 2, half * 2);
        var best = At(SidesTried[0], s * 1.6f);
        for (int ring = 0; ring < cv.look.markRings; ring++)
            foreach (float side in SidesTried)
            {
                var at = At(side, s * (1.6f + ring));
                if (at.x < edge || at.y < edge || at.x > cv.w - edge || at.y > cv.h - edge) continue;
                var box = Round(at);
                bool free = true;
                foreach (var t in taken) free &= !t.Overlaps(box);
                if (!free) continue;
                taken.Add(box);
                return at;
            }
        taken.Add(Round(best));
        return best;
    }

    static void Leg(ChartCanvas cv, List<Vector2Int> leg, ChartTrack track, int number, float mpp, System.Func<float, float> PX, System.Func<float, float> PY)
    {
        var look = cv.look;
        float around = World.Around / mpp;
        float stroke = track.afoot ? look.footLong : track.kind == AskBoat.Ship ? look.shipStroke : track.kind == AskBoat.Canoe ? look.canoeStroke : 0f;
        float every = track.afoot ? look.footEvery : look.trackDots + stroke, group = number * every + (number > 1 ? look.trackDots : 0f);
        float x = PX(leg[0].x), y = PY(leg[0].y), gone = 0f, next = 0f;
        int count = 0;
        for (int k = 1; k < leg.Count; k++)
        {
            float dx = (World.Near(leg[k].x, leg[k - 1].x) - leg[k - 1].x) / mpp, dy = PY(leg[k].y) - PY(leg[k - 1].y);
            float len = Mathf.Sqrt(dx * dx + dy * dy);
            if (len <= 0f) continue;
            dx /= len;
            dy /= len;
            while (next < gone + len)
            {
                float t = next - gone, aside = track.afoot ? (count / Dabs % 2 == 0 ? look.footAside : -look.footAside) : 0f;
                float px = x + dx * t - dy * aside, py = y + dy * t + dx * aside;
                if (around < cv.w + 1f) px -= cv.w * Mathf.Floor(px / cv.w);
                if (stroke <= 0f) cv.Dot(px, py, 1.1f, 0.75f, true);
                else cv.Dot(px, py, track.afoot ? 0.7f : 0.8f, 0.55f, true);
                count++;
                next = StartOf(count, stroke, every, group, number);
            }
            gone += len;
            x += dx * len;
            y += dy * len;
        }
    }

    const int Dabs = 4;

    static float StartOf(int count, float stroke, float every, float group, int number)
    {
        int dabs = stroke <= 0f ? 1 : Dabs * Mathf.Max(1, Mathf.RoundToInt(stroke / Dabs));
        int strokes = count / dabs;
        return strokes / number * group + strokes % number * every + (dabs > 1 ? count % dabs * stroke / (dabs - 1) : 0f);
    }

    internal static void HerPicture(ChartCanvas cv, Vector2 at, AskBoat kind, int number, float size = 1f, float ink = ChartLostMarks.FullInk)
    {
        float x = at.x, y = at.y, s = cv.look.boatMark * size;
        void Line(float ax, float ay, float bx, float by) => cv.Line(x + ax * s, y + ay * s, x + bx * s, y + by * s, 1.5f, ink, true);
        if (kind == AskBoat.Raft)
        {
            Line(-0.8f, 0.4f, 0.8f, 0.4f);
            Line(-0.8f, 0.62f, 0.8f, 0.62f);
            for (int k = -2; k <= 2; k++) Line(k * 0.4f, 0.4f, k * 0.4f, 0.62f);
            Line(0f, 0.4f, 0f, -0.85f);
            Line(-0.5f, -0.7f, 0.5f, -0.7f);
            Line(0.5f, -0.7f, 0.5f, 0.1f);
            Line(0.5f, 0.1f, -0.5f, 0.1f);
            Line(-0.5f, 0.1f, -0.5f, -0.7f);
        }
        else if (kind == AskBoat.Canoe)
        {
            Line(-1f, 0.15f, -0.6f, 0.5f);
            Line(-0.6f, 0.5f, 0.6f, 0.5f);
            Line(0.6f, 0.5f, 1f, 0.15f);
            Line(-0.1f, 0.5f, -0.4f, -0.8f);
            Line(-0.1f, 0.5f, 0.75f, -0.6f);
            Line(-0.4f, -0.8f, 0.2f, -0.35f);
            Line(0.2f, -0.35f, 0.75f, -0.6f);
        }
        else
        {
            Line(-1f, 0.2f, -0.75f, 0.65f);
            Line(-0.75f, 0.65f, 0.75f, 0.65f);
            Line(0.75f, 0.65f, 1f, 0.05f);
            Line(1f, 0.05f, 0.6f, 0.25f);
            Line(0.6f, 0.25f, -1f, 0.2f);
            for (int k = -1; k <= 1; k++)
            {
                float high = k == 0 ? -0.95f : -0.7f;
                Line(k * 0.55f, 0.2f, k * 0.55f, high);
                Line(k * 0.55f - 0.2f, high + 0.15f, k * 0.55f + 0.2f, high + 0.15f);
                Line(k * 0.55f - 0.22f, -0.1f, k * 0.55f + 0.22f, -0.1f);
            }
        }
        for (int k = 0; number > 1 && k < number; k++) Line((k - (number - 1) * 0.5f) * 0.4f, 0.85f, (k - (number - 1) * 0.5f) * 0.4f, 1.2f);
    }

    static void WayGoing(ChartCanvas cv, float x, float y, Vector2 way)
    {
        float head = cv.look.glyph * 1.6f;
        for (int side = -1; side <= 1; side += 2)
        {
            float wx = -way.x * 0.8f - side * way.y * 0.6f, wy = -way.y * 0.8f + side * way.x * 0.6f;
            for (float t = 0f; t <= head; t += 0.5f) cv.Dot(x + wx * t, y + wy * t, 1.3f, 0.9f, true);
        }
    }
}

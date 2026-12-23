// The tracks as a plan seen from above (#1686): the sand at the bottom, the surf's reach and the gap, the stream as short arrows, and each thing's way with a dot every ten seconds.
using System.Globalization;
using System.Text;
using UnityEngine;

public static class TracksDrawn
{
    const float Scale = 6f, HalfAlong = 95f, Sand = 14f;

    public static string Of(RipFlow flow, float rows)
    {
        float far = flow.surfWide * 2f + 6f, wide = 2f * HalfAlong * Scale, high = (far + Sand) * Scale;
        var to = new StringBuilder();
        void Add(string s) => to.Append(s).Append('\n');
        string F(float v) => v.ToString("0.0", CultureInfo.InvariantCulture);
        string At(Vector2 p) => $"{F((p.x + HalfAlong) * Scale)},{F((far - flow.Off(p)) * Scale)}";
        float Down(float off) => (far - off) * Scale;
        Add($"<svg xmlns='http://www.w3.org/2000/svg' width='{F(wide)}' height='{F(high)}' font-family='sans-serif' font-size='17'>");
        Add($"<rect width='100%' height='100%' fill='#2f6f86'/><rect y='{F(Down(flow.surfWide))}' width='100%' height='{F(flow.surfWide * Scale)}' fill='#a9cdd3'/>");
        Add($"<rect x='{F((HalfAlong + flow.beach.at - flow.beach.width / 2) * Scale)}' y='{F(Down(flow.surfWide))}' width='{F(flow.beach.width * Scale)}' height='{F((flow.surfWide - 6f) * Scale)}' fill='#2f6f86'/>");
        Add($"<rect y='{F(Down(0f))}' width='100%' height='{F(Sand * Scale)}' fill='#e2cd9b'/>");
        for (float off = 4f; off < far; off += 7f)
            for (float along = -91f; along < HalfAlong; along += 7f)
            {
                var p = new Vector2(along, flow.beach.Edge(along) - off);
                var v = flow.Steady(p, 100.0);
                if (v.magnitude < 0.04f) continue;
                var tip = p + v * 7f;
                var side = new Vector2(-v.y, v.x).normalized * 0.7f;
                var neck = p + v * 7f - v.normalized * 1.6f;
                Add($"<path d='M{At(p)} L{At(tip)} M{At(neck + side)} L{At(tip)} L{At(neck - side)}' stroke='#123' stroke-opacity='0.45' stroke-width='1.6' fill='none'/>");
            }
        void Way(Track t, string colour, string said, int row)
        {
            Add($"<polyline points='{string.Join(" ", t.path.ConvertAll(At))}' fill='none' stroke='{colour}' stroke-width='4'/>");
            for (int k = 0; k < t.path.Count; k += 10) Add($"<circle cx='{At(t.path[k]).Replace(",", "' cy='")}' r='4.5' fill='{colour}' stroke='#fff'/>");
            Add($"<rect x='12' y='{F(12 + row * 26)}' width='20' height='16' fill='{colour}' stroke='#fff'/><text x='40' y='{F(26 + row * 26)}' fill='#fff'>{said}: {(t.there ? F(t.time) + " s" : "not back in " + F(t.time) + " s")}</text>");
        }
        Way(Tracks.StraightIn(flow, 40.0, 600f), "#d62839", "a swimmer who swims straight back", 0);
        Way(Tracks.AsideFirst(flow, 40.0, 600f), "#ffd166", "one who goes 20 m aside first", 1);
        Way(Tracks.Floating(flow, 40.0, 360f, 2f), "#7b2cbf", "one who only floats", 2);
        Way(Tracks.Out(flow, 40.0, rows, 0f, 600f), "#111111", "a raft rowed out by the gap", 3);
        Way(Tracks.Out(flow, 40.0, rows, -Tracks.Beside, 600f), "#ff7b00", "a raft rowed out 40 m beside it", 4);
        Add("</svg>");
        return to.ToString();
    }
}

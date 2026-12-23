// The charts of experiment #1151, as SVG: two streams' long profiles today and stepped with their calm runs marked, and our drops beside the measured steps of two real streams (Lenzi 2001, the Rio Cordon's step-pool reaches before the flood of 1994, his Table III; Molnar and others 2008, the Erlenbach in 2004, their Table 1).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class Charts
{
    const string Ink = "#191919", Soft = "#666666", Grid = "#e4e4e4", Ground = "#d8d2c8", Today = "#eb6834", Stepped = "#2a78d6";

    static readonly (string name, float wide, float drop, float spacing, float valley)[] RioCordon =
    {
        ("SP1", 6.60f, 1.06f, 5.66f, 0.22f), ("SP2", 4.76f, 0.78f, 4.46f, 0.17f), ("SP3", 6.19f, 0.77f, 6.53f, 0.12f), ("SP4", 6.23f, 0.91f, 6.42f, 0.14f),
        ("SP5", 4.96f, 0.51f, 4.22f, 0.12f), ("SP6", 4.87f, 0.47f, 3.95f, 0.12f), ("SP7", 6.12f, 0.61f, 6.48f, 0.09f), ("SP8", 5.92f, 0.61f, 5.23f, 0.12f),
    };

    static string Text(float x, float y, string said, string ink = Ink, int size = 13, string anchor = "start", bool bold = false) =>
        $"<text x=\"{x:0.#}\" y=\"{y:0.#}\" font-family=\"Helvetica, Arial, sans-serif\" font-size=\"{size}\" fill=\"{ink}\" text-anchor=\"{anchor}\"{(bold ? " font-weight=\"600\"" : "")}>{said}</text>";

    static string Line(IEnumerable<(float x, float y)> points, string ink, float wide, string more = "") =>
        $"<polyline fill=\"none\" stroke=\"{ink}\" stroke-width=\"{wide}\" stroke-linejoin=\"round\" {more} points=\"{string.Join(" ", points.Select(p => $"{p.x:0.0},{p.y:0.0}"))}\"/>";

    public static void Profiles(string folder)
    {
        const float wide = 1120f, left = 58f, right = 24f;
        var svg = new StringBuilder();
        float y = 34f;
        svg.Append(Text(left, y, "The same two streams today and with their beds in steps (seed 1)", Ink, 17, "start", true));
        y += 24f;
        svg.Append($"<rect x=\"{left}\" y=\"{y - 9}\" width=\"22\" height=\"3\" fill=\"{Today}\"/>").Append(Text(left + 28, y - 3, "water today"));
        svg.Append($"<rect x=\"{left + 130}\" y=\"{y - 9}\" width=\"22\" height=\"3\" fill=\"{Stepped}\"/>").Append(Text(left + 158, y - 3, "water stepped"));
        svg.Append($"<rect x=\"{left + 276}\" y=\"{y - 13}\" width=\"22\" height=\"11\" fill=\"{Stepped}\" fill-opacity=\"0.28\"/>").Append(Text(left + 304, y - 3, "calm run of 5 m or more"));
        svg.Append($"<rect x=\"{left + 480}\" y=\"{y - 13}\" width=\"22\" height=\"11\" fill=\"{Ground}\"/>").Append(Text(left + 508, y - 3, "ground under the stepped water"));
        y += 16f;
        y = Panel(svg, y, wide, left, right, "forest", 1, 0f, 64f, 10f, 10f, 28f, "The forest island's stream, from its falls' pool to the beach");
        y = Panel(svg, y + 26f, wide, left, right, "home", 1, 288f, 706f, 14f, 50f, 15f, "Home's first stream, its lower valley");
        Save(folder, "profiles", svg, wide, y + 8f);
    }

    static float Panel(StringBuilder svg, float top, float wide, float left, float right, string which, int line, float from, float to, float high, float every, float tall, string title)
    {
        var plan = Program.Island(which, 1);
        var was = new Water(Program.Raised(plan, 1, false));
        var island = Program.Raised(plan, 1, true);
        var now = new Water(island);
        float across = (wide - left - right) / (to - from), low = top + 26f + high * tall;
        float X(float s) => left + (s - from) * across;
        float Y(float h) => low - h * tall;
        svg.Append(Text(left, top + 14f, title, Ink, 14, "start", true)).Append(Text(wide - right, top + 14f, $"metres over the sea, drawn {tall / across:0.0} times the metres along", Soft, 12, "end"));
        for (float h = 0f; h <= high + 0.01f; h += high > 12f ? 4f : 2f)
        {
            svg.Append($"<line x1=\"{left}\" x2=\"{wide - right}\" y1=\"{Y(h):0.0}\" y2=\"{Y(h):0.0}\" stroke=\"{Grid}\"/>").Append(Text(left - 8f, Y(h) + 4f, $"{h:0}", Soft, 12, "end"));
        }
        var a = was.lines[line].Where(h => h.along >= from && h.along <= to).ToList();
        var b = now.lines[line].Where(h => h.along >= from && h.along <= to).ToList();
        foreach (var c in now.calm.Where(c => c.line == line && c.Long >= Numbers.LongRun))
        {
            float s0 = Mathf.Max(from, c.from * Water.Every), s1 = Mathf.Min(to, c.to * Water.Every);
            if (s1 > s0) svg.Append($"<rect x=\"{X(s0):0.0}\" y=\"{Y(high):0.0}\" width=\"{(s1 - s0) * across:0.0}\" height=\"{high * tall:0.0}\" fill=\"{Stepped}\" fill-opacity=\"0.12\"/>");
        }
        var ground = b.Where((_, i) => i % 3 == 0).Select(h => (X(h.along), Y(Mathf.Max(0f, now.Drawn(h.at))))).ToList();
        svg.Append($"<polygon fill=\"{Ground}\" points=\"{X(b[0].along):0.0},{low:0.0} {string.Join(" ", ground.Select(p => $"{p.Item1:0.0},{p.Item2:0.0}"))} {X(b[^1].along):0.0},{low:0.0}\"/>");
        svg.Append(Line(a.Select(h => (X(h.along), Y(h.y))), Today, 2f)).Append(Line(b.Select(h => (X(h.along), Y(h.y))), Stepped, 2.5f));
        for (float s = from; s <= to + 0.01f; s += every) svg.Append(Text(X(s), low + 17f, $"{s - from:0}", Soft, 12, "middle"));
        svg.Append(Text(wide - right, low + 33f, "metres down the stream", Soft, 12, "end"));
        return low + 38f;
    }

    public static void BesideReal(string folder)
    {
        const float wide = 1120f, panel = 470f, high = 300f, top = 92f;
        var svg = new StringBuilder();
        svg.Append(Text(40f, 32f, "Our drops beside real streams' steps", Ink, 17, "start", true));
        svg.Append($"<circle cx=\"48\" cy=\"52\" r=\"4.5\" fill=\"{Stepped}\" fill-opacity=\"0.55\"/>").Append(Text(60f, 56f, "ours: each drop of the forest's and home's streams, seed 1"));
        svg.Append($"<rect x=\"452\" y=\"47\" width=\"10\" height=\"10\" fill=\"{Today}\"/>").Append(Text(470f, 56f, "real: the means of the Rio Cordon's eight step-pool reaches (Lenzi 2001)"));
        svg.Append($"<path d=\"M 906 58 l 6 -11 l 6 11 z\" fill=\"{Ink}\"/>").Append(Text(924f, 56f, "real: the Erlenbach (2008)"));
        var ours = new List<(float valley, float height, float widths)>();
        foreach (string which in new[] { "forest", "home" })
            foreach (var s in SteppedStreams.Of(Program.Island(which, 1)))
                for (int i = 0; i < s.drops.Count; i++)
                {
                    float spacing = s.runs[i].to - s.drops[i].lip;
                    ours.Add(((s.Today(s.drops[i].lip) - s.Today(s.runs[i].to)) / spacing, s.drops[i].height, spacing / (2f * FallsShape.StreamWide)));
                }
        const float mostFall = 0.32f;
        void Chart(float x0, string title, float most, float every, (float from, float to, string said)? band, Func<(float valley, float height, float widths), float> of, Func<(string name, float wide, float drop, float spacing, float valley), float> real, float? erlenbach)
        {
            float X(float v) => x0 + 34f + Mathf.Min(v, mostFall) / mostFall * (panel - 44f);
            float Y(float v) => top + 30f + high * (1f - Mathf.Min(v, most) / most);
            svg.Append(Text(x0, top + 4f, title, Ink, 14, "start", true));
            if (band is { } b)
            {
                svg.Append($"<rect x=\"{X(0f)}\" y=\"{Y(b.to):0.0}\" width=\"{X(mostFall) - X(0f):0.0}\" height=\"{Y(b.from) - Y(b.to):0.0}\" fill=\"{Today}\" fill-opacity=\"0.1\"/>");
                svg.Append(Text(X(mostFall), Y(b.to) - 7f, b.said, Soft, 12, "end"));
            }
            for (float v = 0f; v <= most + 1e-3f; v += every) svg.Append($"<line x1=\"{X(0f)}\" x2=\"{X(mostFall)}\" y1=\"{Y(v):0.0}\" y2=\"{Y(v):0.0}\" stroke=\"{Grid}\"/>").Append(Text(X(0f) - 7f, Y(v) + 4f, every < 1f ? $"{v:0.0}" : $"{v:0}", Soft, 12, "end"));
            for (int p = 0; p <= 30; p += 5) svg.Append(Text(X(p / 100f), Y(0f) + 18f, $"{p}%", Soft, 12, "middle"));
            svg.Append(Text(X(mostFall), Y(0f) + 36f, "the valley's fall there", Soft, 12, "end"));
            foreach (var o in ours) svg.Append($"<circle cx=\"{X(o.valley):0.0}\" cy=\"{Y(of(o)):0.0}\" r=\"4.5\" fill=\"{Stepped}\" fill-opacity=\"0.55\"/>");
            foreach (var r in RioCordon) svg.Append($"<rect x=\"{X(r.valley) - 5f:0.0}\" y=\"{Y(real(r)) - 5f:0.0}\" width=\"10\" height=\"10\" fill=\"{Today}\" stroke=\"#ffffff\" stroke-width=\"1.5\"/>");
            if (erlenbach is { } e) svg.Append($"<path d=\"M {X(0.152f) - 6f:0.0} {Y(e) + 6f:0.0} l 6 -11 l 6 11 z\" fill=\"{Ink}\"/>");
        }
        Chart(40f, "How tall a drop is, m", 1.6f, 0.4f, null, o => o.height, r => r.drop, 0.68f);
        Chart(40f + panel + 90f, "From lip to lip, in stream widths (12 and over at the top)", 12f, 2f, (1f, 4f, "step-pool streams in general (Montgomery and Buffington 1997)"), o => o.widths, r => r.spacing / r.wide, null);
        Save(folder, "beside-real", svg, wide, top + high + 82f);
    }

    static void Save(string folder, string name, StringBuilder body, float wide, float high)
    {
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, name + ".svg"), $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {wide:0} {high:0}\" width=\"{wide:0}\" height=\"{high:0}\"><rect width=\"100%\" height=\"100%\" fill=\"#ffffff\"/>{body}</svg>\n");
    }
}

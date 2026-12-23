using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

// #1285's three pictures: what the needle does round a warm and a cold front, how long a warning the glass gives beside the crew's own eyes and skin, and the glass's dial as big as it would be on the screen.
public static class Charts
{
    static readonly Color Surface = Canvas.Hex("#ffffff"), Ink = Canvas.Hex("#191919"), Second = Canvas.Hex("#666666"), Grid = Canvas.Hex("#e7e7e7"), Axis = Canvas.Hex("#c2c2c2"), Blue = Canvas.Hex("#257de0"), Orange = Canvas.Hex("#f47230"), Rest = Canvas.Hex("#c2c2c2"), RestInk = Canvas.Hex("#666666");
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static float At(List<float> sorted, float share)
    {
        float at = share * (sorted.Count - 1);
        int lo = (int)at, hi = Math.Min(lo + 1, sorted.Count - 1);
        return Mathf.Lerp(sorted[lo], sorted[hi], at - lo);
    }

    static float Middle(IEnumerable<double> values) => At(values.Select(v => (float)v).OrderBy(v => v).ToList(), 0.5f);

    static float Needle(Watch.Front f, double minutes)
    {
        double k = (f.t + minutes * 60.0 - f.at.from) / Glass.Step;
        int lo = (int)Math.Floor(k);
        if (lo < 3 || lo + 1 >= f.at.hpa.Length) return float.NaN;
        return Mathf.Lerp(Glass.Needle(f.at.hpa, lo), Glass.Needle(f.at.hpa, lo + 1), (float)(k - lo));
    }

    static (float low, float mid, float high) Round(List<Watch.Front> fronts, double minutes)
    {
        var v = fronts.Select(f => Needle(f, minutes) - Needle(f, 0.0)).Where(x => !float.IsNaN(x)).OrderBy(x => x).ToList();
        return (At(v, 0.25f), At(v, 0.5f), At(v, 0.75f));
    }

    public static void RoundAFront(string path, List<Watch.Front> fronts)
    {
        const float Left = 70f, Top = 120f, Wide = 520f, Tall = 340f, Apart = 70f, From = -45f, To = 30f, Low = -5f, High = 25f;
        var c = new Canvas((int)(Left + 2 * Wide + Apart + 40f), (int)(Top + Tall + 80f), Surface);
        c.Write(24, 20, "What the needle does as a front goes by", 3, Ink);
        c.Write(24, 56, "hPa from where it stands as the front's line passes (1 hPa turns the needle 3 degrees)", 2, Second);
        c.Write(24, 78, "Line: the middle passage. Band: the middle half of them.", 2, Second);
        for (int side = 0; side < 2; side++)
        {
            var g = fronts.Where(f => f.cold == (side == 1)).ToList();
            float x0 = Left + side * (Wide + Apart);
            float X(double m) => x0 + (float)((m - From) / (To - From)) * Wide;
            float Y(float hpa) => Top + (High - hpa) / (High - Low) * Tall;
            for (float h = Low; h <= High; h += 5f)
            {
                c.Fill(x0, Y(h), x0 + Wide, Y(h) + 1f, h == 0f ? Axis : Grid);
                c.Write(x0 - 8f, Y(h) - 7f, h.ToString("+0;-0;0", Inv), 2, Second, 1f);
            }
            c.Fill(X(0), Top, X(0) + 1f, Top + Tall, Axis);
            for (float m = From; m <= To; m += 15f) c.Write(X(m), Top + Tall + 10f, m.ToString("+0;-0;0", Inv), 2, Second, 0.5f);
            c.Write(x0 + 0.5f * Wide, Top + Tall + 34f, "minutes from the front's line", 2, Second, 0.5f);
            var top = new List<Vector2>();
            var mid = new List<Vector2>();
            var bottom = new List<Vector2>();
            for (double m = From; m <= To + 1e-6; m += 1.0)
            {
                var (low, middle, high) = Round(g, m);
                top.Add(new Vector2(X(m), Y(Mathf.Min(high, High))));
                mid.Add(new Vector2(X(m), Y(middle)));
                bottom.Add(new Vector2(X(m), Y(Mathf.Max(low, Low))));
            }
            c.Band(top, bottom, Blue, 0.14f);
            c.Path(mid, 2.5f, Blue);
            c.Write(x0 + 8f, Top + 8f, side == 0 ? $"A warm front ({g.Count.ToString("N0", Inv)})" : $"A cold front ({g.Count.ToString("N0", Inv)})", 2, Ink);
            void Mark(double minutes, string what, bool glass, float up)
            {
                var at = new Vector2(X(-minutes), Y(Round(g, -minutes).mid));
                c.Path(new[] { at, at + new Vector2(0f, -up) }, 1f, Second);
                c.Disc(at, 7f, Surface);
                c.Disc(at, 5f, glass ? Blue : Second);
                c.Write(at.x, up > 0f ? at.y - up - 18f : at.y - up + 4f, what, 2, Ink, 0.5f);
            }
            if (side == 0)
            {
                Mark(Middle(g.Select(f => f.Told)), $"glass {Middle(g.Select(f => f.Told)).ToString("0", Inv)} min", true, 96f);
                Mark(Middle(g.Select(f => f.felt)), $"felt {Middle(g.Select(f => f.felt)).ToString("0", Inv)} min", false, -46f);
            }
            else
            {
                Mark(Middle(g.Select(f => f.day)), $"seen by day {Middle(g.Select(f => f.day)).ToString("0", Inv)} min", false, 60f);
                c.Write(X(-43), Y(-2.2f), $"the glass tells of {100f * g.Count(f => f.Told > 0) / g.Count:0}% beforehand", 2, Ink);
            }
        }
        c.Save(path);
    }

    static readonly (string name, Func<Watch.Front, double> of)[] Rows =
    {
        ("the glass", f => f.Told),
        ("the crew, by day", f => f.day),
        ("the crew, at night, no moon", f => f.night),
        ("the crew, in fog", f => f.felt),
        ("the crew, as it really was", f => f.real),
    };

    public static void Warnings(string path, List<Watch.Front> fronts)
    {
        const float Left = 372f, Top = 130f, Wide = 380f, Apart = 60f, RowTall = 52f, Most = 35f;
        float tall = Rows.Length * RowTall;
        var c = new Canvas((int)(Left + 2 * Wide + Apart + 60f), (int)(Top + tall + 80f), Surface);
        c.Write(24, 20, "Minutes of warning before a front", 3, Ink);
        c.Write(24, 56, "Bar: the middle half of the passages. Dot and number: the middle one.", 2, Second);
        for (int side = 0; side < 2; side++)
        {
            var g = fronts.Where(f => f.cold == (side == 1)).ToList();
            float x0 = Left + side * (Wide + Apart);
            float X(float m) => x0 + m / Most * Wide;
            c.Write(x0, Top - 34f, side == 0 ? $"Warm fronts ({g.Count.ToString("N0", Inv)})" : $"Cold fronts ({g.Count.ToString("N0", Inv)})", 2, Ink);
            for (float m = 0f; m <= Most; m += 5f)
            {
                c.Fill(X(m), Top, X(m) + 1f, Top + tall, m == 0f ? Axis : Grid);
                if (m % 10f == 0f) c.Write(X(m), Top + tall + 10f, m.ToString("0", Inv), 2, Second, 0.5f);
            }
            c.Write(x0 + 0.5f * Wide, Top + tall + 34f, "minutes before the front's line", 2, Second, 0.5f);
            for (int r = 0; r < Rows.Length; r++)
            {
                float y = Top + (r + 0.5f) * RowTall;
                if (side == 0) c.Write(Left - 24f, y - 7f, Rows[r].name, 2, Ink, 1f);
                var v = g.Select(f => (float)Rows[r].of(f)).OrderBy(x => x).ToList();
                float low = At(v, 0.25f), mid = At(v, 0.5f), high = At(v, 0.75f);
                c.Bar(X(low), y - 9f, Mathf.Max(X(high), X(low) + 8f), y + 9f, 4f, r == 0 ? Canvas.Hex("#9dc8f7") : Canvas.Hex("#d9d9d9"));
                c.Disc(new Vector2(X(mid), y), 8f, Surface);
                c.Disc(new Vector2(X(mid), y), 6f, r == 0 ? Blue : Second);
                c.Write(Mathf.Max(X(high), X(mid) + 8f) + 10f, y - 7f, mid > 0f && mid < 1f ? "under 1" : mid.ToString("0", Inv), 2, Ink);
            }
        }
        c.Save(path);
    }

    public static void Dials(string path, List<Watch.Front> fronts)
    {
        const float Across = 249f, Apart = 40f, Top = 100f;
        var warm = fronts.Where(f => !f.cold).ToList();
        var cold = fronts.Where(f => f.cold).ToList();
        float told = Middle(warm.Where(f => f.Told > 0).Select(f => f.Told)), line = At(warm.Select(f => Needle(f, 0.0)).OrderBy(v => v).ToList(), 0.5f), coldLine = At(cold.Select(f => Needle(f, 0.0)).OrderBy(v => v).ToList(), 0.5f);
        var toldOf = warm.Where(f => f.Told > 0).ToList();
        float set = line + At(toldOf.Select(f => Needle(f, -f.Told - Glass.Set.look) - Needle(f, 0.0)).OrderBy(v => v).ToList(), 0.5f), seen = line + At(toldOf.Select(f => Needle(f, -f.Told) - Needle(f, 0.0)).OrderBy(v => v).ToList(), 0.5f);
        float after = coldLine + Round(cold, 10.0).mid;
        var shown = new (string top, string under, float needle, float marker)[]
        {
            ("the marker is set", $"{told + Glass.Set.look:0} min before", set, set),
            ("the glass tells", $"{told:0} min before", seen, set),
            ("a warm front passes", "marker not moved", line, set),
            ("a cold front gone by", "10 min after its line", after, coldLine),
        };
        var c = new Canvas((int)(24f + 4 * Across + 3 * Apart + 24f), (int)(Top + Across + 70f), Surface);
        c.Write(24, 20, "The dial, as big as it would be on a 1080-line screen", 3, Ink);
        c.Write(24, 56, "12 cm across, held 45 cm from the eye. Dark: the needle. Orange: the marker the crew sets.", 2, Second);
        for (int i = 0; i < shown.Length; i++)
        {
            var at = new Vector2(24f + 0.5f * Across + i * (Across + Apart), Top + 0.5f * Across);
            float r = 0.5f * Across;
            c.Disc(at, r, Canvas.Hex("#c2c2c2"));
            c.Disc(at, r - 7f, Canvas.Hex("#fbfaf5"));
            Vector2 Way(float hpa)
            {
                float a = (hpa - 1000f) * Glass.DegreesPerHpa * Mathf.Deg2Rad;
                return new Vector2(Mathf.Sin(a), -Mathf.Cos(a));
            }
            for (int h = 952; h <= 1048; h += 2)
            {
                bool big = h % 10 == 0;
                var w = Way(h);
                c.Path(new[] { at + w * (r - (big ? 24f : 17f)), at + w * (r - 11f) }, big ? 2f : 1f, Second);
                if (h % 20 != 0) continue;
                var p = at + w * (r - 42f);
                c.Write(p.x, p.y - 4f, h.ToString(Inv), 1, Second, 0.5f);
            }
            void Hand(float hpa, float share, float wide, Color colour) => c.Path(new[] { at - Way(hpa) * 14f, at + Way(hpa) * (share * r) }, wide, colour);
            Hand(shown[i].marker, 0.834f, 2.5f, Orange);
            Hand(shown[i].needle, 0.834f, 3f, Ink);
            c.Disc(at, 6f, Ink);
            c.Write(at.x, Top + Across + 14f, shown[i].top, 2, Ink, 0.5f);
            c.Write(at.x, Top + Across + 40f, shown[i].under, 2, Second, 0.5f);
        }
        c.Save(path);
        Console.WriteLine($"dials: set {set:0.0}, told {seen:0.0}, warm line {line:0.0}, cold line {coldLine:0.0}, 10 min after {after:0.0}");
    }
}

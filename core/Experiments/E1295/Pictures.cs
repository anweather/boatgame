using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The charts and maps of experiment #1295: how tall a glassy disc stands from each eye, the calm discs drifting over a crossing with the raft's held and steered tracks, and today's calm over the same water.
public static class Pictures
{
    public static void Fill(Png png, byte r, byte g, byte b)
    {
        for (int y = 0; y < png.height; y++)
            for (int x = 0; x < png.width; x++) png.Set(x, y, r, g, b);
    }

    public static void Dot(Png png, float x, float y, int size, byte r, byte g, byte b)
    {
        for (int dy = -size; dy <= size; dy++)
            for (int dx = -size; dx <= size; dx++)
                if (dx * dx + dy * dy <= size * size) png.Set((int)x + dx, (int)y + dy, r, g, b);
    }

    public static void Segment(Png png, float x0, float y0, float x1, float y1, int size, byte r, byte g, byte b)
    {
        int n = (int)Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)) + 1;
        for (int k = 0; k <= n; k++)
        {
            float t = k / (float)n;
            Dot(png, Mathf.Lerp(x0, x1, t), Mathf.Lerp(y0, y1, t), size, r, g, b);
        }
    }

    public static void Ring(Png png, float cx, float cy, float radius, int size, byte r, byte g, byte b)
    {
        int n = Mathf.Max(24, (int)(radius * 6f));
        for (int k = 0; k < n; k++)
        {
            float a = k * 2f * Mathf.PI / n;
            Dot(png, cx + radius * Mathf.Cos(a), cy + radius * Mathf.Sin(a), size, r, g, b);
        }
    }

    public static void Shade(Png png, float cx, float cy, float radius, Vector3 colour, float share)
    {
        for (int y = (int)(cy - radius); y <= (int)(cy + radius); y++)
            for (int x = (int)(cx - radius); x <= (int)(cx + radius); x++)
            {
                if ((x - cx) * (x - cx) + (y - cy) * (y - cy) > radius * radius) continue;
                var was = png.Get(x, y);
                var c = Vector3.Lerp(was, colour, share);
                png.Set(x, y, (byte)c.x, (byte)c.y, (byte)c.z);
            }
    }

    public static void SightChart(string path)
    {
        var png = new Png(900, 520);
        Fill(png, 250, 250, 247);
        int left = 70, top = 60, w = 790, h = 400;
        float most = 6000f, mostPx = 12f;
        Segment(png, left, top + h, left + w, top + h, 0, 60, 60, 60);
        Segment(png, left, top, left, top + h, 0, 60, 60, 60);
        for (int km = 0; km <= 6; km++)
        {
            float x = left + km * 1000f / most * w;
            Segment(png, x, top + h, x, top + h + 5, 0, 60, 60, 60);
            Font.Write(png, (int)x - 4, top + h + 10, km.ToString(), 2, 60, 60, 60);
        }
        for (int p = 0; p <= 12; p += 2)
        {
            float y = top + h - p / mostPx * h;
            Segment(png, left - 5, y, left, y, 0, 60, 60, 60);
            Font.Write(png, left - 30, (int)y - 5, p.ToString(), 2, 60, 60, 60);
        }
        float one = top + h - 1f / mostPx * h;
        for (int x = left; x < left + w; x += 8) Segment(png, x, one, x + 4, one, 0, 200, 60, 60);
        Font.Write(png, left + w - 160, (int)one - 14, "1 PX: SEEN", 2, 200, 60, 60);
        var eyes = new[] { (Program.RaftEye, "RAFT DECK 1.8 M", (byte)20, (byte)110, (byte)200), (Program.WheelEye, "SHIP WHEEL 6.7 M", (byte)230, (byte)140, (byte)20), (Program.NestEye, "CROWS NEST 14.9 M", (byte)30, (byte)150, (byte)80) };
        int row = 0;
        foreach (var (eye, name, r, g, b) in eyes)
        {
            float px = -1f, py = -1f;
            for (int k = 1; k <= 600; k++)
            {
                float d = k * 10f;
                float band = Mathf.Min(Program.Band(eye, d, d + 5000f), mostPx);
                float x = left + d / most * w, y = top + h - band / mostPx * h;
                if (px >= 0f) Segment(png, px, py, x, y, 1, r, g, b);
                px = x;
                py = y;
            }
            Font.Write(png, left + w - 260, top + 10 + row * 22, name, 2, r, g, b);
            row++;
        }
        Font.Write(png, left, 18, "A 5 KM GLASSY DISC: ITS HEIGHT ON SCREEN (PX AT 1280X720, 60 DEG) BY DISTANCE TO ITS NEAR EDGE (KM)", 2, 30, 30, 30);
        png.Save(path);
    }

    const int MapSize = 900;
    const float MapMetres = 30000f;

    static (float x, float y) ToMap(Vector2 p, Vector2 middle) => (MapSize * 0.5f + (p.x - middle.x) / MapMetres * MapSize, MapSize * 0.5f - (p.y - middle.y) / MapMetres * MapSize);

    public static void Map(PaceSettings pace, string path)
    {
        var shown = Program.Shown;
        if (shown.discs == null) return;
        var png = new Png(MapSize, MapSize);
        Fill(png, 205, 222, 235);
        var middle = shown.start + shown.course * Program.CrossingMetres * 0.5f;
        var wind = WeatherCells.Steering(shown.seed);
        var raft = new Program.Boat { name = "raft", knots = Program.Raft.knots, row = 0f, eye = Program.RaftEye };
        var field = new Program.Discs { list = shown.discs };
        var hold = Program.Sail(raft, 1f, wind, shown.start, shown.course, shown.t0, field, null, true);
        var steer = Program.Sail(raft, 1f, wind, shown.start, shown.course, shown.t0, field, shown.discs, true);
        double end = shown.t0 + Math.Max(hold.time, steer.time);
        float scale = MapSize / MapMetres;
        foreach (var d in shown.discs)
        {
            for (double t = shown.t0; t <= end; t += 600.0)
            {
                float r = d.RadiusAt(t);
                if (r <= 0f) continue;
                var (x, y) = ToMap(d.Centre(t), middle);
                Ring(png, x, y, r * scale, 0, (byte)(d.trailing ? 220 : 120), (byte)(d.trailing ? 170 : 150), (byte)(d.trailing ? 120 : 170));
            }
        }
        foreach (var d in shown.discs)
        {
            double t = shown.t0 + 0.5 * hold.time;
            float r = d.RadiusAt(t);
            if (r <= 0f) continue;
            var (x, y) = ToMap(d.Centre(t), middle);
            Shade(png, x, y, r * scale, new Vector3(240f, 248f, 255f), 0.75f);
            Ring(png, x, y, r * scale, 1, 90, 110, 130);
            var (ax, ay) = ToMap(d.Centre(t) + d.velocity * 1800f, middle);
            Segment(png, x, y, ax, ay, 1, 90, 110, 130);
        }
        Track(png, hold.track, middle, 200, 50, 50);
        Track(png, steer.track, middle, 30, 140, 60);
        var (sx, sy) = ToMap(shown.start, middle);
        Dot(png, sx, sy, 6, 30, 30, 30);
        var (wx, wy) = (60f, 60f);
        Segment(png, wx, wy, wx + wind.x * 40f, wy - wind.y * 40f, 2, 30, 30, 30);
        Font.Write(png, 20, 110, "WIND", 2, 30, 30, 30);
        Segment(png, 20, MapSize - 30, 20 + 5000f * scale, MapSize - 30, 2, 30, 30, 30);
        Font.Write(png, 20, MapSize - 50, "5 KM", 2, 30, 30, 30);
        Font.Write(png, 140, 14, "CALM DISCS OVER A RAFT CROSSING  FRESH WIND  NOBODY ROWING (SEED " + shown.seed + ")", 2, 30, 30, 30);
        Font.Write(png, 140, 34, "WHITE: THE DISCS HALFWAY THROUGH. RINGS: EVERY 10 MIN (ORANGE BEHIND A STORM)", 2, 30, 30, 30);
        Font.Write(png, 140, 54, string.Format(System.Globalization.CultureInfo.InvariantCulture, "RED: HELD COURSE {0:0} MIN. GREEN: STEERED AT FIRST SIGHT {1:0} MIN", hold.time / 60.0, steer.time / 60.0), 2, 30, 30, 30);
        png.Save(path);
    }

    static void Track(Png png, List<Vector2> track, Vector2 middle, byte r, byte g, byte b)
    {
        for (int k = 1; k < track.Count; k++)
        {
            var (x0, y0) = ToMap(track[k - 1], middle);
            var (x1, y1) = ToMap(track[k], middle);
            Segment(png, x0, y0, x1, y1, 1, r, g, b);
        }
    }

    public static void TodayMap(PaceSettings pace, string path)
    {
        var shown = Program.Shown;
        if (shown.discs == null) return;
        var today = new Program.Today { seed = shown.seed, pace = pace };
        var wind = WeatherCells.Steering(shown.seed);
        var raft = new Program.Boat { name = "raft", knots = Program.Raft.knots, row = 0f, eye = Program.RaftEye };
        Program.Trip hold = default;
        double t0 = shown.t0;
        for (int k = 0; k < 400; k++, t0 += 300.0)
        {
            hold = Program.Sail(raft, 1f, wind, shown.start, shown.course, t0, today, null, true);
            if (hold.met && today.Wind(hold.track[hold.track.Count / 3], t0 + hold.track.Count / 3 * Program.Step) > 0.9f && today.Wind(hold.track[hold.track.Count / 2], t0 + hold.track.Count / 2 * Program.Step) < Program.Dead) break;
        }
        double worstAt = t0;
        float worst = 2f;
        for (int k = 0; k < hold.track.Count; k++)
        {
            double t = t0 + k * Program.Step;
            float f = today.Wind(hold.track[k], t);
            if (f < worst)
            {
                worst = f;
                worstAt = t;
            }
        }
        var png = new Png(MapSize, MapSize);
        var middle = shown.start + shown.course * Program.CrossingMetres * 0.5f;
        float scale = MapMetres / MapSize;
        for (int y = 0; y < MapSize; y += 2)
            for (int x = 0; x < MapSize; x += 2)
            {
                var p = middle + new Vector2((x - MapSize * 0.5f) * scale, (MapSize * 0.5f - y) * scale);
                float f = today.Wind(p, worstAt);
                var c = Vector3.Lerp(new Vector3(240f, 248f, 255f), new Vector3(205f, 222f, 235f), f);
                for (int dy = 0; dy < 2; dy++)
                    for (int dx = 0; dx < 2; dx++) png.Set(x + dx, y + dy, (byte)c.x, (byte)c.y, (byte)c.z);
            }
        Track(png, hold.track, middle, 200, 50, 50);
        var (sx, sy) = ToMap(shown.start, middle);
        Dot(png, sx, sy, 6, 30, 30, 30);
        int at = (int)Math.Round((worstAt - t0) / Program.Step);
        if (at < hold.track.Count)
        {
            var (bx, by) = ToMap(hold.track[at], middle);
            Ring(png, bx, by, 9, 1, 30, 30, 30);
        }
        Segment(png, 20, MapSize - 30, 20 + 5000f / scale, MapSize - 30, 2, 30, 30, 30);
        Font.Write(png, 20, MapSize - 50, "5 KM", 2, 30, 30, 30);
        Font.Write(png, 20, 14, "TODAY: THE FIXED SITE CALM OVER THE SAME WATER (CALM.REGIONAL), WHITE WHERE THE WIND IS DEAD", 2, 30, 30, 30);
        Font.Write(png, 20, 34, string.Format(System.Globalization.CultureInfo.InvariantCulture, "AT THE MOMENT IT HOLDS THE RAFT (RING). RED: HER HELD COURSE, {0:0} MIN, {1:0} MIN OF IT IN THE CALM", hold.time / 60.0, hold.still / 60.0), 2, 30, 30, 30);
        Font.Write(png, 20, 54, "NO SHARP EDGE: THE STILL AIR FADES IN OVER ABOUT 4 KM, AND IT COMES ALL AT ONCE IN TIME.", 2, 30, 30, 30);
        png.Save(path);
    }
}

using System.Collections.Generic;
using UnityEngine;

// The night sky's plan (D15, H03, W21), with no engine: the stars as Sky.shader scatters them from the seed (its two sheets on a cube), the pole star a little off the sky's pole and a little brighter than its ten nearest stars, three pointer stars on one line that leads to it, and the turn of the sky about the pole by the local hour, once a day and no more (the world spins and does not go round its sun, so there is one star sky everywhere). Places are on the stars' own sphere (x east, y up, z north as seen from home's latitude at midnight's turn of nought); seen from another latitude the whole sphere tips about the east so the pole stands as high as that latitude, due north.
public static class NightStars
{
    public struct Star
    {
        public Vector3 place;
        public float peak, width;
        public float Shine => peak * width * width;
    }

    public struct Figure
    {
        public Star pole;
        public Star[] pointers;
    }

    public const float PoleStarOff = 0.4f, PoleStarLead = 1.25f, FigureWidth = 1.3f;
    public const int Neighbours = 10;
    public static readonly float[] PointerAway = { 5f, 8f, 11f }, PointerPeak = { 2.8f, 2.6f, 2.4f };

    struct Sheet
    {
        public float cells, share, bright, width;
    }

    static readonly Sheet[] Sheets =
    {
        new Sheet { cells = 11f, share = 0.5f, bright = 3f, width = 1.3f },
        new Sheet { cells = 42f, share = 0.55f, bright = 0.7f, width = 1f },
    };

    public static Vector3 Pole(float latitude) => new Vector3(0f, Mathf.Sin(latitude * Mathf.Deg2Rad), Mathf.Cos(latitude * Mathf.Deg2Rad));

    public const float HomeLatitude = Warmth.HomeLatitude, DegreesAnHour = 360f / Warmth.HoursADay;

    public static float PoleStands(float northSouth) => Warmth.Latitude(northSouth);

    public static float Turned(float localHour) => Mathf.Repeat(localHour * DegreesAnHour, 360f);

    public static Quaternion Tipped(float latitude) => Quaternion.FromToRotation(Pole(HomeLatitude), Pole(latitude));

    public static Vector3 ToWorld(Vector3 star, float localHour, float latitude) => Tipped(latitude) * Turn(star, Pole(HomeLatitude), Turned(localHour));

    public static Vector3 Turn(Vector3 v, Vector3 axis, float degrees)
    {
        float a = degrees * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
        return v * c + Vector3.Cross(axis, v) * s + axis * (Vector3.Dot(axis, v) * (1f - c));
    }

    public static float Bearing(Vector3 d) => Mathf.Repeat(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 360f);

    public static float Altitude(Vector3 d) => Mathf.Asin(Mathf.Clamp(d.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;

    public static float Apart(Vector3 a, Vector3 b) => Mathf.Atan2(Vector3.Cross(a.normalized, b.normalized).magnitude, Vector3.Dot(a.normalized, b.normalized)) * Mathf.Rad2Deg;

    public static Figure Plan(int seed)
    {
        var pole = Pole(HomeLatitude);
        var poleStar = Away(pole, Seeded.Stars(seed, 1) * 360f, PoleStarOff);
        float line = Seeded.Stars(seed, 2) * 360f;
        var pointers = new Star[PointerAway.Length];
        float lead = 0f;
        for (int i = 0; i < pointers.Length; i++)
        {
            pointers[i] = new Star { place = Away(poleStar, line, PointerAway[i]), peak = PointerPeak[i], width = FigureWidth };
            lead = Mathf.Max(lead, pointers[i].Shine);
        }
        foreach (var s in Nearest(Scatter(seed), poleStar, Neighbours)) lead = Mathf.Max(lead, s.Shine);
        return new Figure
        {
            pole = new Star { place = poleStar, peak = PoleStarLead * lead / (FigureWidth * FigureWidth), width = FigureWidth },
            pointers = pointers,
        };
    }

    public static List<Star> All(int seed)
    {
        var all = Scatter(seed);
        var plan = Plan(seed);
        all.Add(plan.pole);
        all.AddRange(plan.pointers);
        return all;
    }

    public static List<Star> Nearest(List<Star> stars, Vector3 to, int count, Vector3? leaveOut = null)
    {
        var near = new List<Star>();
        foreach (var s in stars)
            if (leaveOut == null || s.place != leaveOut.Value) near.Add(s);
        near.Sort((a, b) => Vector3.Dot(b.place, to).CompareTo(Vector3.Dot(a.place, to)));
        if (near.Count > count) near.RemoveRange(count, near.Count - count);
        return near;
    }

    public static List<Star> Scatter(int seed)
    {
        var stars = new List<Star>();
        foreach (var sheet in Sheets)
            for (int face = 0; face < 6; face++)
                for (int cy = 0; cy < (int)sheet.cells; cy++)
                    for (int cx = 0; cx < (int)sheet.cells; cx++)
                    {
                        var h = StarHash(cx, cy, face, seed);
                        if (h.z > sheet.share) continue;
                        float u = (cx + 0.2f + 0.6f * h.x) / sheet.cells * 2f - 1f, v = (cy + 0.2f + 0.6f * h.y) / sheet.cells * 2f - 1f;
                        float how = h.z / sheet.share;
                        stars.Add(new Star { place = OnFace(face, u, v), peak = sheet.bright * (0.12f + 0.88f * Mathf.Pow(1f - how, 5f)), width = sheet.width });
                    }
        return stars;
    }

    static Vector3 OnFace(int face, float u, float v)
    {
        switch (face)
        {
            case 0: return new Vector3(1f, u, v).normalized;
            case 1: return new Vector3(-1f, u, v).normalized;
            case 2: return new Vector3(u, 1f, v).normalized;
            case 3: return new Vector3(u, -1f, v).normalized;
            case 4: return new Vector3(u, v, 1f).normalized;
            default: return new Vector3(u, v, -1f).normalized;
        }
    }

    static float Frac(float x) => x - Mathf.Floor(x);

    static Vector3 StarHash(int cx, int cy, int face, int seed)
    {
        var p = new Vector3(Frac(cx * 0.1031f), Frac(cy * 0.1030f), Frac((face * 17f + seed) * 0.0973f));
        float d = Vector3.Dot(p, new Vector3(p.y + 33.33f, p.x + 33.33f, p.z + 33.33f));
        p = new Vector3(p.x + d, p.y + d, p.z + d);
        return new Vector3(Frac((p.x + p.y) * p.z), Frac((p.x + p.x) * p.y), Frac((p.y + p.x) * p.x));
    }

    public static Vector3 Away(Vector3 from, float round, float degrees)
    {
        var east = Vector3.Cross(Vector3.up, from);
        east = east.sqrMagnitude > 1e-6f ? east.normalized : Vector3.right;
        var up = Vector3.Cross(from, east);
        var toward = east * Mathf.Cos(round * Mathf.Deg2Rad) + up * Mathf.Sin(round * Mathf.Deg2Rad);
        float a = degrees * Mathf.Deg2Rad;
        return (from * Mathf.Cos(a) + toward * Mathf.Sin(a)).normalized;
    }
}

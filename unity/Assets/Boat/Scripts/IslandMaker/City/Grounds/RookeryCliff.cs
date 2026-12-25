using System;
using System.Collections.Generic;
using UnityEngine;

// The shape of the cliff the rookery landing is cut in (docs/design/studies/city-from-ground/quarters/rookery/): one sea face given as the line of its foot (a bay between a low west head and a tall prow), a way into the rock at each place along it, and the level ledges and climbing flights cut in it one above another, each with its height and width along the face. Its ground's height map and its drawn face are both worked from this, so a ledge, a door and a stair stand where both say. No seed: every number is written here.
public enum CliffLedge { FirstFlight, LowGallery, SecondFlight, HighGallery, ThirdFlight, FourthFlight, FifthFlight, HallLedge, CountStair }

public static class RookeryCliff
{
    public const int Ledges = 9;
    public const float Deepest = -7f, FlightWide = 2.7f, HallHigh = 46f, RibOut = 13f, Cell = 0.5f, CountFoot = 375.5f, NestFoot = 199.6f;

    static readonly Vector2[] FootPoints =
    {
        new(-40f, 326f), new(20f, 320f), new(70f, 309f), new(112f, 302f), new(148f, 306f), new(176f, 320f), new(200f, 338f), new(226f, 352f), new(256f, 358f), new(288f, 354f), new(318f, 343f), new(344f, 326f),
        new(364f, 306f), new(381f, 287f), new(400f, 279f), new(420f, 286f), new(438f, 304f), new(462f, 322f), new(506f, 331f), new(560f, 328f), new(640f, 322f),
    };

    static readonly List<Vector2> foot = new(), into = new();
    static readonly float[][] levels = new float[Ledges][], widths = new float[Ledges][];
    static readonly float[] lips;
    public static readonly float Length, FlightFrom, FlightTo;

    static RookeryCliff()
    {
        var line = SettlementSums.Curve(FootPoints, 16);
        float left = 0f;
        for (int i = 1; i < line.Length; i++)
        {
            float l = Vector2.Distance(line[i - 1], line[i]);
            for (; left < l; left += Cell) foot.Add(Vector2.Lerp(line[i - 1], line[i], left / l));
            left -= l;
        }
        int n = foot.Count;
        const int reach = 32;
        for (int i = 0; i < n; i++)
        {
            var sum = Vector2.zero;
            for (int k = -reach; k <= reach; k += 4)
            {
                var t = (foot[Mathf.Clamp(i + k + 2, 0, n - 1)] - foot[Mathf.Clamp(i + k - 2, 0, n - 1)]).normalized;
                sum += new Vector2(-t.y, t.x) * (1f - Mathf.Abs(k) / (reach + 8f));
            }
            into.Add(sum.normalized);
        }
        Length = (n - 1) * Cell;
        FlightFrom = AlongAt(306.5f);
        FlightTo = AlongAt(325.5f);
        for (int k = 0; k < Ledges; k++) (levels[k], widths[k]) = (new float[n], new float[n]);
        lips = new float[n];
        for (int i = 0; i < n; i++) Cut(i);
    }

    static float Keyed(float x, params (float x, float v)[] keys)
    {
        if (x <= keys[0].x) return keys[0].v;
        for (int i = 1; i < keys.Length; i++)
            if (x <= keys[i].x) return Mathf.Lerp(keys[i - 1].v, keys[i].v, EasedShare.Smooth((x - keys[i - 1].x) / (keys[i].x - keys[i - 1].x)));
        return keys[keys.Length - 1].v;
    }

    public static float LipFor(float x) => Keyed(x, (0f, 44f), (70f, 53f), (112f, 58f), (150f, 47f), (178f, 45f), (205f, 57f), (228f, 66f), (246f, 61f), (274f, 70f), (300f, 72f), (330f, 78f), (352f, 88f), (378f, 104f), (398f, 107f), (412f, 97f), (432f, 70f), (452f, 57f), (500f, 62f), (560f, 47f), (600f, 43f));

    static void Cut(int i)
    {
        float s = i * Cell, x = foot[i].x, low = Keyed(x, (180f, 8.2f), (206f, 8.8f), (236f, 10.4f), (262f, 11f), (338f, 11.2f), (356f, 12.4f)), high = Keyed(x, (180f, 17.4f), (210f, 18.4f), (238f, 20f), (264f, 20.6f), (338f, 20.8f), (356f, 21.8f));
        const float third = 29.2f, fourth = 37.6f;
        float q = Mathf.Clamp01((s - FlightFrom - 2.2f) / (FlightTo - FlightFrom - 4.4f)), flights = EasedShare.Smooth((s - FlightFrom + 1.6f) / 1.6f) * EasedShare.Smooth((FlightTo + 1.6f - s) / 1.6f);
        void Ledge(CliffLedge k, float level, float wide) => (levels[(int)k][i], widths[(int)k][i]) = (level, wide);
        bool west = x < 206f;
        float lower = Mathf.Clamp01((x - 188.6f) / 10.8f), upper = Mathf.Clamp01((x - 188.6f) / 13.4f);
        Ledge(CliffLedge.FirstFlight, west ? x > NestFoot ? Mathf.Lerp(2.75f, 2.08f, (x - NestFoot) / 2.4f) : Mathf.Lerp(low, 2.75f, lower) : Mathf.Lerp(3.4f, low, q), FlightWide * (west ? EasedShare.Smooth((x - 185.5f) / 1.5f) * EasedShare.Smooth((202.6f - x) / 1.4f) : flights));
        Ledge(CliffLedge.LowGallery, low, Keyed(x, (183.5f, 0f), (186.5f, 3.4f), (192.5f, 3.4f), (196.5f, 5f), (225.5f, 5f), (229f, 2.7f), (237f, 2.7f), (243f, 5.4f), (287f, 5.2f), (296f, 3f), (328f, 3f), (331.5f, 5.7f), (350f, 5.6f), (355f, 0f)));
        Ledge(CliffLedge.SecondFlight, west ? Mathf.Lerp(low, high, upper) : Mathf.Lerp(high, low, q), FlightWide * (west ? EasedShare.Smooth((x - 185.5f) / 1.5f) * EasedShare.Smooth((205f - x) / 1.4f) : flights));
        Ledge(CliffLedge.HighGallery, high, Keyed(x, (199.5f, 0f), (202.5f, 4.4f), (210f, 8.6f), (232f, 8.6f), (239f, 2.6f), (246f, 2.6f), (250.5f, 4.9f), (284f, 4.9f), (293f, 2.8f), (328f, 3f), (331.5f, 5f), (352f, 5f), (357f, 0f)));
        Ledge(CliffLedge.ThirdFlight, Mathf.Lerp(high, third, q), FlightWide * flights);
        Ledge(CliffLedge.FourthFlight, Mathf.Lerp(fourth, third, q), FlightWide * flights);
        Ledge(CliffLedge.FifthFlight, Mathf.Lerp(fourth, HallHigh, q), FlightWide * flights);
        Ledge(CliffLedge.HallLedge, HallHigh, Keyed(s, (FlightTo - 5f, 0f), (FlightTo - 2.4f, 2.8f)) * Keyed(x, (0f, 1f), (351f, 1f), (355f, 1.5f), (363f, 1.55f), (368f, 3.1f), (377f, 4.7f), (411f, 4.7f), (417f, 3f), (424f, 0f)));
        float up = Mathf.Clamp01((376f - x) / 24f);
        Ledge(CliffLedge.CountStair, Mathf.Lerp(HallHigh, 58.5f, up), Keyed(x, (333f, 0f), (337f, 6f), (346f, 6f), (351f, 2.4f), (376f, 2.4f), (379f, 0f)));
        lips[i] = LipFor(x) + 1.8f * SettlementSums.Noise(s / 9f, 3.3f, 8601) + 0.9f * SettlementSums.Noise(s / 3.1f, 1.7f, 8602);
    }

    static float Of(float[] a, float s)
    {
        float i = Mathf.Clamp(s / Cell, 0f, a.Length - 1.001f);
        return Mathf.Lerp(a[(int)i], a[(int)i + 1], i - (int)i);
    }

    static Vector2 Of(List<Vector2> a, float s)
    {
        float i = Mathf.Clamp(s / Cell, 0f, a.Count - 1.001f);
        return Vector2.Lerp(a[(int)i], a[(int)i + 1], i - (int)i);
    }

    public static float AlongAt(float x)
    {
        int lo = 0, hi = foot.Count - 1;
        while (hi - lo > 1)
        {
            int mid = (lo + hi) / 2;
            if (foot[mid].x < x) lo = mid;
            else hi = mid;
        }
        return (lo + Mathf.Clamp01((x - foot[lo].x) / Mathf.Max(1e-4f, foot[hi].x - foot[lo].x))) * Cell;
    }

    public static Vector2 Foot(float s) => Of(foot, s);

    public static Vector2 Into(float s) => Of(into, s).normalized;

    public static float Level(CliffLedge k, float s) => Of(levels[(int)k], s);

    public static float Wide(CliffLedge k, float s) => Of(widths[(int)k], s);

    public static float Lip(float s) => Of(lips, s);

    static float Behind(int ledges, float s)
    {
        float sum = 0f;
        for (int k = 0; k < ledges; k++) sum += Of(widths[k], s);
        return sum;
    }

    static float Eased(float s, float y, float fade)
    {
        float sum = 0f;
        foreach (var k in new[] { CliffLedge.FirstFlight, CliffLedge.SecondFlight, CliffLedge.ThirdFlight, CliffLedge.FourthFlight, CliffLedge.FifthFlight }) sum += Mathf.Max(0f, FlightWide * fade - Wide(k, s)) * EasedShare.Smooth((y - Level(k, s)) / 5f);
        return sum;
    }

    static float Shape(float s, float y)
    {
        float x = Foot(s).x, t = Mathf.Clamp01(y / HallHigh);
        float batter = Keyed(x, (120f, 0.16f), (190f, 0.14f), (332f, 0.12f), (350f, 0f), (358f, -0.06f), (366f, -0.05f), (380f, 0.02f), (415f, 0.05f), (440f, 0.14f));
        float past = Mathf.Max(FlightFrom - 1f - s, s - FlightTo - 1f), fade = 1f - EasedShare.Smooth(past / Mathf.Lerp(8f, 11f, t)), rib = RibOut * fade - Eased(s, y, fade);
        float broad = 2.6f * SettlementSums.Noise(s / 31f, y / 44f, 8611) + 1.1f * SettlementSums.Noise(s / 12f, y / 19f, 8612), kept = Mathf.Clamp01((Mathf.Abs(s - (FlightFrom + FlightTo) * 0.5f) - 12f) / 10f) * Mathf.Clamp01((y + 4f) / 10f);
        float brow = x > 366f && x < 424f ? -5.5f * EasedShare.Smooth((y - 62f) / 26f) * EasedShare.Smooth((x - 366f) / 12f) * EasedShare.Smooth((424f - x) / 12f) : 0f;
        return batter * y - rib + broad * (0.35f + 0.65f * kept) * kept + brow;
    }

    public static float Back(float s, float y, int past) => Shape(s, y) + Behind(past, s);

    public static Vector3 At(float s, float back, float y)
    {
        var p = Foot(s) + Into(s) * back;
        return new Vector3(p.x, y, p.y);
    }

    public static float Inner(CliffLedge k, float s) => Back(s, Level(k, s), (int)k + 1);

    public static Vector3 On(CliffLedge k, float s, float out_) => At(s, Inner(k, s) - out_, Level(k, s));

    public static List<(float back, float y)> Section(float s, float shy)
    {
        var line = new List<(float, float)>();
        float from = Deepest;
        for (int k = 0; k <= Ledges; k++)
        {
            float to = k < Ledges ? Of(levels[k], s) : Lip(s), behind = Behind(k, s);
            int parts = k == Ledges ? 14 : 4;
            for (int j = 0; j <= parts; j++) line.Add((Shape(s, Mathf.Lerp(from, to, j / (float)parts)) + behind + shy, Mathf.Lerp(from, to, j / (float)parts)));
            from = to;
        }
        float lip = Lip(s), top = Shape(s, lip) + Behind(Ledges, s) + shy;
        for (int j = 1; j <= 4; j++) line.Add((top + 3f * j, lip + 1.1f * (1f - 1f / (1f + j))));
        return line;
    }
}

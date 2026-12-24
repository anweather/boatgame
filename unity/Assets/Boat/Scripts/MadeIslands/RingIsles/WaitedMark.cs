using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// One crew's boat scratched into the wall of the ring with one gap (brief 440): a raft, a canoe or a ship as it was the day its crew waited out a storm there, how long, how many masts and with a sail or bare poles, how many aboard, how many patches; a pure drawing of strokes in metres from the middle of its waterline, no word and no number in it, the hand's own unsteadiness from its seed. How old it is only makes it fainter. Kept in a save as one short text.
public readonly struct WaitedMark
{
    public enum Hull { Raft, Canoe, Ship }

    public const float WornAway = 0.82f, OldYears = 60f, DrawnPerMetre = 0.036f, Shortest = 0.27f, Longest = 0.92f;

    public readonly Hull hull;
    public readonly float length, years, u, up;
    public readonly int masts, crew, patches, hand;
    public readonly bool sail;

    public WaitedMark(Hull hull, float length, int masts, bool sail, int crew, int patches, int hand, float years, float u, float up)
    {
        (this.hull, this.length, this.masts, this.sail, this.crew) = (hull, Mathf.Clamp(length, 3f, 40f), Mathf.Clamp(masts, 0, 3), sail && masts > 0, Mathf.Clamp(crew, 1, 8));
        (this.patches, this.hand, this.years, this.u, this.up) = (Mathf.Clamp(patches, 0, 9), hand, Mathf.Max(0f, years), u, up);
    }

    public WaitedMark At(float u, float up) => new(hull, length, masts, sail, crew, patches, hand, years, u, up);

    public float Wide => Mathf.Clamp(length * DrawnPerMetre, Shortest, Longest);
    public float Tall => Wide * (masts > 0 ? 0.95f : 0.4f);
    public float Seen => 1f - WornAway * Mathf.Clamp01(years / OldYears);

    float Shakes(int k) => 0.011f * Wide * (2f * Seeded.Unit(hand, k, (int)hull, 4405) - 1f);

    public List<Vector2[]> Strokes()
    {
        var lines = new List<Vector2[]>();
        int shaken = 0;
        float w = Wide;
        var own = this;
        void Line(params Vector2[] at)
        {
            for (int k = 0; k < at.Length; k++) at[k] = at[k] * w + new Vector2(own.Shakes(shaken++), own.Shakes(shaken++));
            lines.Add(at);
        }
        float deck = hull == Hull.Raft ? 0.05f : hull == Hull.Canoe ? 0.09f : 0.17f;
        if (hull == Hull.Raft)
        {
            Line(new(-0.5f, 0f), new(0.5f, 0f));
            Line(new(-0.48f, deck), new(0.49f, deck));
            for (int k = 0; k <= 5; k++) Line(new(-0.46f + 0.184f * k, 0f), new(-0.46f + 0.184f * k, deck));
        }
        else
        {
            float rise = hull == Hull.Canoe ? 0.1f : 0.07f, stern = hull == Hull.Ship ? 0.1f : 0.04f;
            Line(new(-0.5f, deck + stern), new(-0.42f, 0.03f), new(-0.2f, 0f), new(0.22f, 0f), new(0.4f, 0.05f), new(0.52f, deck + rise));
            Line(new(-0.5f, deck + stern), new(-0.2f, deck), new(0.2f, deck), new(0.52f, deck + rise));
        }
        for (int m = 0; m < masts; m++)
        {
            float x = masts == 1 ? 0.06f : -0.28f + 0.56f * m / (masts - 1), high = (masts == 3 && m != 1 ? 0.6f : 0.74f) + deck;
            Line(new(x, deck), new(x + 0.01f, high));
            if (!sail)
            {
                Line(new(x - 0.14f, high - 0.09f), new(x + 0.15f, high - 0.07f));
                continue;
            }
            float half = masts == 1 ? 0.24f : 0.13f, foot = deck + 0.16f;
            Line(new(x - half, high - 0.05f), new(x + half, high - 0.04f), new(x + half * 0.9f, foot), new(x - half * 0.92f, foot + 0.01f), new(x - half, high - 0.05f));
        }
        for (int k = 0; k < crew; k++)
        {
            float x = -0.38f + 0.76f * (k + 0.5f) / crew;
            Line(new(x, deck + 0.01f), new(x + 0.004f, deck + 0.1f));
        }
        for (int k = 0; k < patches; k++)
        {
            float x = -0.4f + 0.8f * Seeded.Unit(hand, k, 1, 4406), y = sail && k % 2 == 0 ? deck + 0.3f + 0.2f * Seeded.Unit(hand, k, 2, 4406) : deck * 0.5f;
            if (sail && k % 2 == 0) x = 0.06f + 0.3f * (Seeded.Unit(hand, k, 1, 4406) - 0.5f);
            Line(new(x - 0.02f, y - 0.018f), new(x + 0.02f, y + 0.018f));
            Line(new(x - 0.02f, y + 0.018f), new(x + 0.02f, y - 0.018f));
        }
        return lines;
    }

    public bool Like(in WaitedMark o) => hull == o.hull && masts == o.masts && sail == o.sail && crew == o.crew && patches == o.patches && Mathf.Abs(length - o.length) < 1.5f;

    static string Say(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);

    public string Text(double day) => string.Join(",", ((int)hull).ToString(CultureInfo.InvariantCulture), Say(length), masts, sail ? 1 : 0, crew, patches, hand, Say(u), Say(up), day.ToString("0.##", CultureInfo.InvariantCulture));

    public static bool TryRead(string text, double now, out WaitedMark mark)
    {
        mark = default;
        var parts = (text ?? "").Split(',');
        var v = new double[10];
        if (parts.Length != v.Length) return false;
        for (int k = 0; k < v.Length; k++)
            if (!double.TryParse(parts[k], NumberStyles.Float, CultureInfo.InvariantCulture, out v[k]) || double.IsNaN(v[k]) || double.IsInfinity(v[k])) return false;
        if (v[0] < 0 || v[0] > 2 || System.Math.Abs(v[6]) > int.MaxValue) return false;
        mark = new WaitedMark((Hull)(int)v[0], (float)v[1], (int)v[2], v[3] > 0.5, (int)v[4], (int)v[5], (int)v[6], (float)((now - v[9]) / WaitedWall.DaysAYear), (float)v[7], (float)v[8]);
        return true;
    }
}

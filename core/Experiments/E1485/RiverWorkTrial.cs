// RiverWork copied for the trial (#1485): the same river line, but its cross-section changes down its length, a narrow steep notch near the head (its bed cut deeper there, within the cap) and, where the ground's fall is under three in a hundred (or, by length, over the lower part of the river), a flat floor beside the water widening to 15 to 30 m either side with a soft bank of (d / reach)^power up to the untouched ground, the cut still capped.
using System.Collections.Generic;
using UnityEngine;

public sealed class RiverWorkTrial
{
    public const float HeadShare = 0.25f, HeadHalf = 1.5f, HeadWall = 1.2f, HeadDeeper = 1.8f, LowerFrom = 0.55f, FlatFall = 0.03f, FullFall = 0.01f, FloorLeast = 15f, FloorMost = 30f;
    public const float FloorOver = 0.5f, Bank = 25f, Power = 2f, Lip = 1f, Deepest = 4f, FallOver = 40f;

    public sealed class Point
    {
        public Vector2 at;
        public float bed, half, wall, floor, fall, down;
    }

    public enum Rule { Today, ByFall, ByLength }

    public readonly List<Point> points = new();
    Vector2 min, max;

    public RiverWorkTrial(GorgePlan plan, Rule rule)
    {
        bool flat = rule != Rule.Today;
        var r = plan.river;
        var along = new float[r.Count];
        for (int k = 1; k < r.Count; k++) along[k] = along[k - 1] + (r[k].at - r[k - 1].at).magnitude;
        float length = Mathf.Max(along[r.Count - 1], 1f);
        min = new Vector2(float.MaxValue, float.MaxValue);
        max = new Vector2(float.MinValue, float.MinValue);
        for (int k = 0; k < r.Count; k++)
        {
            int a = k, b = k;
            while (a > 0 && along[k] - along[a] < FallOver * 0.5f) a--;
            while (b < r.Count - 1 && along[b] - along[k] < FallOver * 0.5f) b++;
            float fall = along[b] > along[a] ? (r[a].ground - r[b].ground) / (along[b] - along[a]) : 0f;
            float down = along[k] / length;
            var p = new Point { at = r[k].at, bed = r[k].bed, half = r[k].halfWidth, wall = r[k].wall, fall = fall, down = down };
            if (flat && r[k].wall < Gorge.GorgeWall - 0.01f)
            {
                if (down < HeadShare)
                {
                    p.half = HeadHalf;
                    p.wall = HeadWall;
                    p.bed = Mathf.Max(0f, p.bed - HeadDeeper * (1f - down / HeadShare));
                }
                float open = rule == Rule.ByFall ? Mathf.Clamp01((FlatFall - fall) / (FlatFall - FullFall)) : Mathf.Clamp01((down - LowerFrom) / 0.15f);
                p.floor = open * Mathf.Lerp(FloorLeast, FloorMost, down) * (down < HeadShare ? 0f : 1f);
            }
            if (points.Count > 0) p.bed = Mathf.Min(p.bed, points[points.Count - 1].bed);
            points.Add(p);
            min = Vector2.Min(min, p.at);
            max = Vector2.Max(max, p.at);
        }
        min -= new Vector2(160f, 160f);
        max += new Vector2(160f, 160f);
    }

    public float Nearest(Vector2 p, out Point here)
    {
        here = new Point();
        float best = float.MaxValue;
        for (int k = 1; k < points.Count; k++)
        {
            var a = points[k - 1].at;
            var ab = points[k].at - a;
            float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
            float d = (a + ab * t - p).sqrMagnitude;
            if (d >= best) continue;
            best = d;
            var x = points[k - 1];
            var y = points[k];
            here.bed = Mathf.Lerp(x.bed, y.bed, t);
            here.half = Mathf.Lerp(x.half, y.half, t);
            here.wall = Mathf.Lerp(x.wall, y.wall, t);
            here.floor = Mathf.Lerp(x.floor, y.floor, t);
            here.fall = Mathf.Lerp(x.fall, y.fall, t);
            here.down = Mathf.Lerp(x.down, y.down, t);
        }
        return Mathf.Sqrt(best);
    }

    public float Apply(Vector2 p, float h)
    {
        if (h <= 0f || p.x < min.x || p.y < min.y || p.x > max.x || p.y > max.y) return h;
        float d = Nearest(p, out var at);
        if (at.wall >= Gorge.GorgeWall - 0.01f) return Mathf.Min(h, at.bed + Mathf.Max(0f, d - at.half) * at.wall);
        float e = d - at.half;
        float cut;
        if (at.floor <= 0.01f) cut = at.bed + Mathf.Max(0f, e) * at.wall;
        else
        {
            float top = at.bed + FloorOver;
            float lip = Mathf.Min(top, at.bed + Mathf.Max(0f, e) * Lip);
            if (e <= at.floor) cut = lip;
            else
            {
                float u = (e - at.floor) / Bank;
                if (u >= 1f) return h;
                cut = top + (h - top) * Mathf.Pow(u, Power);
            }
        }
        return Mathf.Max(Mathf.Min(h, cut), h - Deepest);
    }

    public bool InWater(Vector2 p, float h)
    {
        if (p.x < min.x || p.y < min.y || p.x > max.x || p.y > max.y) return false;
        float d = Nearest(p, out var at);
        return d <= at.half && h <= at.bed + 0.3f;
    }
}

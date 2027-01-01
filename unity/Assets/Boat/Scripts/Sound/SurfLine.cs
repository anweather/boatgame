using System;
using UnityEngine;

// The surf from its whole line (-ears, #1512): the nearest breaking water in each of five parts of the round, one part looked at each tenth of a second, each a voice of its own that glides along the shore to its new place and, when that is far off, fades out, moves and fades in; as loud together as the one nearest point was, the nearer ones more; and growing louder from far off down to 18 m rather than 200, so its last stretch is heard.
public sealed class SurfLine
{
    public const int Parts = 5, BearingsEach = 24;
    public const float LookEvery = 0.1f, Glide = 18f, Leap = 50f, Fades = 0.8f, Near = Truly.SurfNear;

    public struct Point
    {
        public bool breaks;
        public Vector2 at, wanted;
        public float loud, share;

        public readonly bool Sounds => breaks || share > 0f;
    }

    public readonly Point[] points = new Point[Parts];
    int next;

    public void Look(Vector2 ear, float within, Func<Vector2, bool> breaks)
    {
        int part = next;
        next = (next + 1) % Parts;
        bool found = Nearest(ear, part, within, breaks, out var at);
        ref var p = ref points[part];
        p.breaks = found;
        if (!found) return;
        p.wanted = at;
        if (p.loud <= 0f) p.at = at;
    }

    public static bool Nearest(Vector2 ear, int part, float within, Func<Vector2, bool> breaks, out Vector2 found)
    {
        found = ear;
        float best = float.MaxValue;
        for (int b = 0; b < BearingsEach; b++)
        {
            float turn = (part + (b + 0.5f) / BearingsEach) * 2f * Mathf.PI / Parts;
            var way = new Vector2(Mathf.Sin(turn), Mathf.Cos(turn));
            float step = SurfHeard.Step;
            for (float d = step; d <= within && d < best; d += step)
            {
                step = d < 200f ? SurfHeard.Step : SurfHeard.Step * 2f;
                if (!breaks(ear + way * d)) continue;
                best = d;
                found = ear + way * d;
                break;
            }
        }
        return best < float.MaxValue;
    }

    public void Move(Vector2 ear, float far, float dt, float steep = SurfHeard.Steep)
    {
        float all = 0f, most = 0f;
        for (int i = 0; i < Parts; i++)
        {
            ref var p = ref points[i];
            bool leaps = p.breaks && (p.wanted - p.at).magnitude > Leap;
            p.loud = Mathf.MoveTowards(p.loud, p.breaks && !leaps ? 1f : 0f, dt / Fades);
            if (leaps && p.loud <= 0f) p.at = p.wanted;
            else if (!leaps) p.at += Vector2.ClampMagnitude(p.wanted - p.at, Glide * dt);
            float fall = Farness.Fall(Near, far, (p.at - ear).magnitude, steep);
            p.share = fall * p.loud;
            all += p.share * p.share;
            most = Mathf.Max(most, p.share);
        }
        float k = all > 0f ? most / Mathf.Sqrt(all) : 0f;
        for (int i = 0; i < Parts; i++) points[i].share *= k;
    }
}

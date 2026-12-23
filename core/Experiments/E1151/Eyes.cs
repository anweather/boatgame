// A walker's eyes along a stream (experiment #1151): 1.7 m over the ground as drawn, 3 m from the water's middle on either bank, every 5 m, looking 10 m up it and 10 m down it in a 60-degree picture; each eye's tallest stretch of calm water, in degrees, that the ground does not hide.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class Eyes
{
    public const float High = 1.7f, Aside = 3f, EveryMetres = 5f, Ahead = 10f, Tall = 60f, Shape = 16f / 9f, FarAway = 40f, Seen = 5f;

    public struct Look
    {
        public int line;
        public float along, tallest;
        public bool down;
        public Vector3 eye;
    }

    public static List<Look> Along(Water w, int line, float from, float to)
    {
        var looks = new List<Look>();
        var l = w.lines[line];
        for (float s = from; s <= to; s += EveryMetres)
            for (int bank = -1; bank <= 1; bank += 2)
                for (int way = -1; way <= 1; way += 2)
                {
                    int i = Mathf.Clamp(Mathf.RoundToInt(s / Water.Every), 0, l.Length - 1);
                    var at = l[i].at + l[i].side * (bank * Aside);
                    var eye = new Vector3(at.x, w.Drawn(at) + High, at.y);
                    int to10 = Mathf.Clamp(i + way * Mathf.RoundToInt(Ahead / Water.Every), 0, l.Length - 1);
                    if (Mathf.Abs(to10 - i) * Water.Every < 2f) continue;
                    looks.Add(new Look { line = line, along = s, down = way > 0, eye = eye, tallest = Tallest(w, line, eye, new Vector3(l[to10].at.x, l[to10].y, l[to10].at.y)) });
                }
        return looks;
    }

    static float Tallest(Water w, int line, Vector3 eye, Vector3 at)
    {
        var ahead = (at - eye).normalized;
        var right = Vector3.Cross(Vector3.up, ahead).normalized;
        var up = Vector3.Cross(ahead, right);
        float tall = Mathf.Tan(Tall * 0.5f * Mathf.Deg2Rad), wide = tall * Shape, most = 0f;
        var l = w.lines[line];
        foreach (var c in w.calm)
        {
            if (c.line != line) continue;
            float low = 0f, high = 0f;
            bool on = false;
            for (int i = c.from; i <= c.to; i += 2)
            {
                var p = new Vector3(l[i].at.x, l[i].y, l[i].at.y);
                var off = p - eye;
                float z = Vector3.Dot(off, ahead);
                bool seen = off.magnitude < FarAway && z > 0.3f && Mathf.Abs(Vector3.Dot(off, right)) < z * wide && Mathf.Abs(Vector3.Dot(off, up)) < z * tall && Clear(w, eye, p);
                if (!seen)
                {
                    on = false;
                    continue;
                }
                float angle = Mathf.Atan2(off.y, new Vector2(off.x, off.z).magnitude) * Mathf.Rad2Deg;
                if (!on) low = high = angle;
                on = true;
                low = Mathf.Min(low, angle);
                high = Mathf.Max(high, angle);
                most = Mathf.Max(most, high - low);
            }
        }
        return most;
    }

    static bool Clear(Water w, Vector3 eye, Vector3 p)
    {
        var off = p - eye;
        float flat = new Vector2(off.x, off.z).magnitude;
        int steps = Mathf.Max(2, Mathf.CeilToInt(flat / 0.4f));
        for (int i = 1; i < steps; i++)
        {
            float t = (float)i / steps;
            var q = eye + off * t;
            if (flat * (1f - t) < 0.5f) break;
            if (w.Drawn(new Vector2(q.x, q.z)) > q.y) return false;
        }
        return true;
    }
}

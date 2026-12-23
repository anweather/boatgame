using System;
using System.Collections.Generic;
using UnityEngine;

// A place to listen in with no Unity (PlacesByEar): boxes of a stuff for walls and roofs, a ground, trees that stop a line as leaves, the sea at nought; its rays are what Unity's colliders give the game's.
public sealed class EarScene
{
    public readonly List<(Vector3 lo, Vector3 hi, Stuff stuff)> boxes = new();
    public readonly Groves groves = new();
    public Func<Vector2, float> ground = _ => 2f;
    public Func<Vector2, bool> breaks = _ => false;
    public Func<Vector2, Stuff> under;
    public Func<Vector3, bool> hut = _ => false;

    public EarScene Box(float x0, float y0, float z0, float x1, float y1, float z1, Stuff stuff)
    {
        boxes.Add((new Vector3(Mathf.Min(x0, x1), Mathf.Min(y0, y1), Mathf.Min(z0, z1)), new Vector3(Mathf.Max(x0, x1), Mathf.Max(y0, y1), Mathf.Max(z0, z1)), stuff));
        return this;
    }

    public EarHit Ray(Vector3 from, Vector3 way, float reach)
    {
        float best = reach;
        bool over = false;
        var stuff = Stuff.None;
        foreach (var (lo, hi, of) in boxes)
        {
            float near = 0f, far = best;
            bool below = false;
            for (int a = 0; a < 3 && near <= far; a++)
            {
                float d = way[a], o = from[a];
                if (Mathf.Abs(d) < 1e-6f)
                {
                    if (o < lo[a] || o > hi[a]) far = -1f;
                    continue;
                }
                float t0 = (lo[a] - o) / d, t1 = (hi[a] - o) / d;
                if (Mathf.Min(t0, t1) > near) below = a == 1 && d > 0f;
                near = Mathf.Max(near, Mathf.Min(t0, t1));
                far = Mathf.Min(far, Mathf.Max(t0, t1));
            }
            if (near > far || near <= 0f || near >= best) continue;
            best = near;
            over = below;
            stuff = of;
        }
        for (float d = 0.5f; d < best; d += d < 6f ? 0.25f : 1.5f)
        {
            var p = from + way * d;
            var flat = new Vector2(p.x, p.z);
            float high = Mathf.Max(ground(flat), 0f);
            if (p.y > high) continue;
            float e = 0.4f, up = 1f / Mathf.Sqrt(1f + Sq((ground(flat + Vector2.right * e) - ground(flat - Vector2.right * e)) / (2f * e)) + Sq((ground(flat + Vector2.up * e) - ground(flat - Vector2.up * e)) / (2f * e)));
            return new EarHit(d, ground(flat) < 0f ? Stuff.Water : under != null ? under(flat) : Stuffs.Ground(up, high));
        }
        return new EarHit(best, stuff, over);
    }

    static float Sq(float v) => v * v;

    public bool Walled(Vector3 from, Vector3 to)
    {
        var way = to - from;
        float far = way.magnitude;
        if (far < 0.6f) return false;
        var hit = Ray(from, way / far, Mathf.Min(far - 0.4f, 200f));
        return hit.Hit && hit.stuff != Stuff.Leaves && boxes.Count > 0 && InBox(from + way / far * (hit.far + 0.05f));
    }

    bool InBox(Vector3 p)
    {
        foreach (var (lo, hi, _) in boxes)
            if (p.x >= lo.x && p.x <= hi.x && p.y >= lo.y && p.y <= hi.y && p.z >= lo.z && p.z <= hi.z) return true;
        return false;
    }
}

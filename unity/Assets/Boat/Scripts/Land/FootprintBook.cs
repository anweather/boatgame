using System.Collections.Generic;
using UnityEngine;

// Footprints as numbers (B94), for Footprints and its tests: a walker's trail lays a print a stride along the way it walks, left foot and right in turn; the book keeps the prints, ages them out after some minutes and lets the sea take one the moment the water reaches it, or the wind smooth it over with dry sand (#1731, RunningSand).
public struct Footprint
{
    public Vector3 at, forward, up;
    public bool left;
    public int walker, id;
    public float made, taken, sand, blown;
}

public class FootprintTrail
{
    public const float Stride = 0.7f, LongestStride = 1.25f, Apart = 0.1f, Jumped = 3f;

    Vector3 last, before;
    bool walking, left;
    float speed;

    public void Lift() => walking = false;

    public bool Step(Vector3 feet, float dt, out Vector3 at, out Vector3 forward, out bool leftFoot)
    {
        at = forward = Vector3.zero;
        leftFoot = false;
        var flat = new Vector3(feet.x - last.x, 0f, feet.z - last.z);
        if (!walking || flat.magnitude > Jumped + LongestStride)
        {
            walking = true;
            last = before = feet;
            speed = 0f;
            return false;
        }
        var moved = new Vector3(feet.x - before.x, 0f, feet.z - before.z);
        before = feet;
        if (dt > 0f) speed = Mathf.Lerp(speed, moved.magnitude / dt, Mathf.Clamp01(dt * 2f));
        float stride = Mathf.Clamp(Stride + 0.12f * Mathf.Max(0f, speed - 1.5f), Stride, LongestStride);
        if (flat.magnitude < stride) return false;
        forward = flat.normalized;
        var right = new Vector3(forward.z, 0f, -forward.x);
        leftFoot = left;
        left = !left;
        last += forward * stride;
        last.y = feet.y;
        at = last + right * (leftFoot ? -Apart : Apart);
        at.y = feet.y;
        return true;
    }
}

public class FootprintBook
{
    public float life = 300f, fades = 30f, washes = 1.2f;
    public int most = 600;

    public float blown;

    public readonly List<Footprint> prints = new();

    public void Add(Footprint p)
    {
        p.taken = float.NaN;
        p.blown = blown;
        if (prints.Count >= most) prints.RemoveAt(0);
        prints.Add(p);
    }

    public void Take(int i, float now)
    {
        var p = prints[i];
        if (!float.IsNaN(p.taken)) return;
        p.taken = now;
        prints[i] = p;
    }

    public float Shown(in Footprint p, float now)
    {
        float aged = Mathf.Clamp01((now - p.made - life) / fades);
        float washed = float.IsNaN(p.taken) ? 0f : Mathf.Clamp01((now - p.taken) / washes);
        return p.sand * (1f - aged) * (1f - washed) * (1f - RunningSand.Smoothed(blown - p.blown));
    }

    public bool Changing(float now)
    {
        foreach (var p in prints)
            if (!float.IsNaN(p.taken) || now - p.made > life) return true;
        return false;
    }

    public int Forget(float now)
    {
        int kept = 0;
        for (int i = 0; i < prints.Count; i++)
        {
            var p = prints[i];
            if ((!float.IsNaN(p.taken) && now - p.taken >= washes) || now - p.made >= life + fades || RunningSand.Smoothed(blown - p.blown) >= 1f) continue;
            prints[kept++] = p;
        }
        int gone = prints.Count - kept;
        if (gone > 0) prints.RemoveRange(kept, gone);
        return gone;
    }

    public int Count(int walker, bool includeTaken = false)
    {
        int n = 0;
        foreach (var p in prints)
            if (p.walker == walker && (includeTaken || float.IsNaN(p.taken))) n++;
        return n;
    }
}

using System.Collections.Generic;
using UnityEngine;

// Footprints as numbers (B94), for Footprints and its tests: a walker's trail lays a print a stride along the way it walks, left foot and right in turn; the book keeps the prints, ages them out after some minutes and lets the sea take one the moment the water reaches it. LandLook says where the land's shader draws sand, grass and its line of weed and shell.
public struct Footprint
{
    public Vector3 at, forward, up;
    public bool left;
    public int walker, id;
    public float made, taken, sand;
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

    public readonly List<Footprint> prints = new();

    public void Add(Footprint p)
    {
        p.taken = float.NaN;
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
        return p.sand * (1f - aged) * (1f - washed);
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
            if ((!float.IsNaN(p.taken) && now - p.taken >= washes) || now - p.made >= life + fades) continue;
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

public static class LandLook
{
    static float Frac(float x) => x - Mathf.Floor(x);

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static float Hash(Vector2 p)
    {
        p = new Vector2(Frac(p.x * 0.1031f), Frac(p.y * 0.1030f));
        float d = p.x * (p.y + 33.33f) + p.y * (p.x + 33.33f);
        p += new Vector2(d, d);
        return Frac((p.x + p.y) * p.y);
    }

    static float Noise(Vector2 p)
    {
        var i = new Vector2(Mathf.Floor(p.x), Mathf.Floor(p.y));
        var f = p - i;
        var u = new Vector2(f.x * f.x * (3f - 2f * f.x), f.y * f.y * (3f - 2f * f.y));
        return Mathf.Lerp(Mathf.Lerp(Hash(i), Hash(i + new Vector2(1f, 0f)), u.x), Mathf.Lerp(Hash(i + new Vector2(0f, 1f)), Hash(i + new Vector2(1f, 1f)), u.x), u.y);
    }

    static float Rough(Vector2 local) => Noise(local * 0.35f) * 0.6f + Noise(local * 1.7f) * 0.4f;

    public static float GreenAt(Vector2 local, float y, float upright) => Smooth(1.7f, 3.6f, y + (Noise(local * 0.06f) - 0.5f) * 2.2f + (Rough(local) - 0.5f) * 0.8f) * Smooth(0.45f, 0.62f, upright);

    public static float BareAt(Vector2 local, float y, float upright) => (1f - Smooth(0.42f, 0.58f, upright + (Rough(local) - 0.5f) * 0.12f)) * Smooth(0.3f, 1.2f, y);

    public static float HighWaterAt(Vector2 local) => 0.75f + 0.25f * Noise(local * 0.06f);

    public static float SandAt(Vector2 local, float y, float upright) => (1f - GreenAt(local, y, upright)) * (1f - BareAt(local, y, upright));
}

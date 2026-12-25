// Today's rules, copied from Fish.Swim, Fish.Flee and Fish.Hunt (unity/Assets/Boat/Scripts/Life/Fish.cs) with no swimmer: each fish is pulled to the school's set middle, circles it, keeps apart from five fixed partners and flees each hunter alone.
using System.Collections.Generic;
using UnityEngine;

public sealed class SchoolBodies
{
    public readonly Vector3[] at, going;
    public Vector3 middle, heading;

    public SchoolBodies(int n)
    {
        at = new Vector3[n];
        going = new Vector3[n];
    }

    public void Place(FishKind kind, Vector3 middleNow)
    {
        for (int i = 0; i < at.Length; i++)
        {
            float a = i * 2.39996f, r = kind.apart * Mathf.Sqrt(i + 0.5f) * 0.8f;
            at[i] = middleNow + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(i * 1.7f) * r * 0.35f, Mathf.Sin(a) * r);
            going[i] = new Vector3(Mathf.Cos(a + 1.5f), 0f, Mathf.Sin(a + 1.5f)) * kind.cruise;
        }
        middle = middleNow;
    }
}

public static class OursTrial
{
    public static void Swim(SchoolBodies s, FishKind kind, float top, float bottom, List<Vector3> threats, float dt)
    {
        int n = s.at.Length;
        float hold = kind.apart * Mathf.Sqrt(n) * 0.75f;
        for (int i = 0; i < n; i++)
        {
            var p = s.at[i];
            var v = s.going[i];
            var toMiddle = s.middle - p;
            var want = toMiddle * (0.35f * Mathf.Max(toMiddle.magnitude / Mathf.Max(hold, 0.1f) - 0.35f, 0f)) + s.heading * 0.6f;
            want += Vector3.Cross(Vector3.up, toMiddle).normalized * (kind.cruise * 0.7f);
            for (int k = 1; k <= 5; k++)
            {
                var away = p - s.at[(i + k * 7) % n];
                float d = away.magnitude;
                if (d < kind.apart && d > 1e-4f) want += away / d * ((kind.apart - d) / kind.apart * 2.5f);
            }
            float fear = 0f;
            foreach (var t in threats) Flee(p, t, 5.5f, ref want, ref fear);
            float fastest = Mathf.Lerp(kind.cruise * 1.6f, kind.burst, fear);
            v += want * (dt * Mathf.Lerp(1.6f, 6f, fear));
            if (p.y > top) v.y -= (p.y - top) * 8f * dt + 0.5f * dt;
            if (p.y < bottom) v.y += (bottom - p.y) * 8f * dt + 0.5f * dt;
            v.y *= 1f - 1.5f * dt;
            float speed = v.magnitude;
            if (speed > fastest) v *= Mathf.Lerp(1f, fastest / speed, 1f - Mathf.Exp(-dt / 0.3f));
            if (speed < kind.cruise * 0.5f) v += (speed > 1e-3f ? v / speed : Vector3.forward) * (kind.cruise * dt);
            s.going[i] = v;
            s.at[i] = p + v * dt;
        }
    }

    public static void Flee(Vector3 p, Vector3 from, float within, ref Vector3 want, ref float fear)
    {
        var away = p - from;
        float d = away.magnitude;
        if (d >= within || d < 1e-4f) return;
        float near = 1f - d / within;
        want += away / d * (near * 9f);
        fear = Mathf.Max(fear, near);
    }

    public static void Hunt(SchoolBodies s, FishKind kind, bool striking, float dt)
    {
        float fastest = striking ? kind.burst : kind.cruise * 1.5f;
        for (int i = 0; i < s.at.Length; i++)
        {
            float a = i * 2.1f;
            var place = s.middle + new Vector3(Mathf.Cos(a), 0.3f * Mathf.Sin(a * 1.3f), Mathf.Sin(a)) * (kind.apart * (s.at.Length > 1 ? 1f : 0f));
            var to = place - s.at[i];
            var v = s.going[i] + to * (dt * (striking ? 4f : 1.2f));
            float speed = v.magnitude;
            if (speed > fastest) v *= fastest / speed;
            v *= 1f - 0.4f * dt;
            s.going[i] = v;
            s.at[i] += v * dt;
        }
    }
}

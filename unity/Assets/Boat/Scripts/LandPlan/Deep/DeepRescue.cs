// Nobody drowns in the city under the sea (briefs 344 and 361): when one's breath is gone, one of theirs comes from beside, takes one by the wrist and swims with one to the nearest air, always through open water, by the way spread out from every bell (DeepAirward).
using System.Collections.Generic;
using UnityEngine;

public sealed class DeepRescue
{
    public const float Comes = 1.8f, Tows = 4.6f;

    public readonly Vector3 from;
    public readonly bool bell;
    readonly List<Vector3> path = new();
    readonly float whole;
    public Vector3 eye, way;
    public float time, gone;

    public DeepRescue(DeepSolid solid, Vector3 eye, float yaw)
    {
        this.eye = eye;
        float a = yaw * Mathf.Deg2Rad, s = Mathf.Sin(a), c = Mathf.Cos(a);
        from = new Vector3(eye.x - s * 2.2f + c * 3.4f, eye.y + 0.7f, eye.z - c * 2.2f - s * 3.4f);
        way = new Vector3(s, 0f, c);
        path.Add(eye);
        foreach (var p in solid.ToAir(eye, out bell)) path.Add(p);
        for (int i = 1; i < path.Count; i++) whole += Vector3.Distance(path[i], path[i - 1]);
    }

    public Vector3 At(float metres)
    {
        float m = Mathf.Max(0f, metres);
        for (int i = 0; i + 1 < path.Count; i++)
        {
            float d = Vector3.Distance(path[i], path[i + 1]);
            if (m <= d) return path[i] + (path[i + 1] - path[i]) * (m / Mathf.Max(d, 1e-6f));
            m -= d;
        }
        return path[path.Count - 1];
    }

    public void Step(float dt)
    {
        time += dt;
        float t = time - Comes;
        if (t > 0f) gone = Mathf.Min(whole, gone + dt * Mathf.Min(1f, t / 1.2f) * (0.35f + 0.65f * Mathf.Min(1f, (whole - gone) / 4f)) * Tows);
        var next = At(gone);
        var ahead = At(gone + 1.8f) - next;
        var to = Vector3.Distance(Vector3.zero, ahead) > 0.4f ? ahead.normalized : way;
        way = (way + (to - way) * (1f - Mathf.Exp(-dt * 3f))).normalized;
        eye = next;
    }

    public bool Holds => time > Comes;

    public float Near
    {
        get
        {
            float s = Mathf.Min(1f, time / Comes);
            return s * s * (3f - 2f * s);
        }
    }

    public bool Done => gone >= whole - 0.05f;
}

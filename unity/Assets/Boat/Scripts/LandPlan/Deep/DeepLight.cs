// What light comes to a place in the city under the sea (brief 316): how much of the sky's one can see from it, over the rock and the houses, and what the living lamps near it throw there through the water.
using System.Collections.Generic;
using UnityEngine;

public sealed class DeepLight
{
    public static readonly Vector3 Ember = new(1f, 0.47f, 0.17f), Glow = new(0.2f, 0.62f, 0.6f);
    public const float Carries = 11f;

    readonly DeepField field;
    public readonly List<(Vector3 at, Vector3 light)> lamps = new();
    static readonly (Vector3 way, float share)[] Ways = Made();

    static (Vector3, float)[] Made()
    {
        var w = new List<(Vector3, float)> { (Vector3.up, 0.18f) };
        for (int i = 0; i < 5; i++) w.Add((new Vector3(Mathf.Cos(i * 1.2566f) * 0.5f, 0.87f, Mathf.Sin(i * 1.2566f) * 0.5f), 0.1f));
        for (int i = 0; i < 6; i++) w.Add((new Vector3(Mathf.Cos(i * 1.0472f + 0.4f) * 0.87f, 0.5f, Mathf.Sin(i * 1.0472f + 0.4f) * 0.87f), 0.042f));
        for (int i = 0; i < 4; i++) w.Add((new Vector3(Mathf.Cos(i * 1.5708f + 0.7f), 0.05f, Mathf.Sin(i * 1.5708f + 0.7f)).normalized, 0.017f));
        return w.ToArray();
    }

    public DeepLight(DeepField field)
    {
        this.field = field;
        void Lit(Vector3 at, DeepHome.Lamp l) => lamps.Add((at, (l.ember ? Ember : Glow) * l.strong));
        foreach (var l in field.town.lamps) Lit(l.at, l);
        foreach (var h in field.town.homes)
            foreach (var l in h.lamps) Lit(h.World(l.at), l);
    }

    public float Sky(Vector3 p, Vector3 n)
    {
        float sum = 0f, whole = 0f;
        var from = p + n * 0.12f;
        foreach (var (way, share) in Ways)
        {
            float faces = 0.35f + 0.65f * Mathf.Max(0f, Vector3.Dot(way, n));
            whole += share * (0.35f + 0.65f * Mathf.Max(0f, way.y));
            if (Vector3.Dot(way, n) < -0.2f) continue;
            sum += share * faces * field.Clear(from, way, 26f);
        }
        return Mathf.Clamp01(sum / whole + Thrown(p, n));
    }

    static readonly Vector3[] Pools = { new(5f, DeepRock.GrottoFloor + 1f, -37f), new(24f, DeepRock.GrottoFloor + 1f, -45f) };

    float Thrown(Vector3 p, Vector3 n)
    {
        if (p.z > DeepRock.Edge(p.x) - 6f || p.y < DeepRock.GrottoFloor - 1f || p.y > -11f) return 0f;
        float sum = 0f;
        foreach (var pool in Pools)
        {
            var to = pool - p;
            float m = to.magnitude, edge = Mathf.Max(0f, 1f - m / 46f), faces = 0.3f + 0.7f * Mathf.Max(0f, Vector3.Dot(to / Mathf.Max(m, 0.01f), n));
            if (edge > 0f && field.Clear(p + n * 0.3f, to / m, m - 1f, 0.2f) > 0f) sum += 0.34f * edge * faces;
        }
        return sum;
    }

    public Vector3 Lamps(Vector3 p, Vector3 n, bool round = false)
    {
        var sum = Vector3.zero;
        foreach (var (at, light) in lamps)
        {
            var to = at - p;
            float m = to.magnitude;
            if (m > Carries) continue;
            var way = to / Mathf.Max(m, 1e-3f);
            float faces = round ? 0.6f : Mathf.Max(0f, 0.22f + 0.78f * Vector3.Dot(way, n));
            if (faces <= 0f) continue;
            float edge = 1f - m / Carries, k = faces * edge * edge * 1.9f / (m * m + 1.7f);
            if (k < 0.002f) continue;
            if (field.Clear(p + n * 0.1f, way, m - 0.35f, 0.04f) <= 0f) k *= 0.06f;
            var through = DeepWater.Through(m);
            sum += new Vector3(light.x * through.x, light.y * through.y, light.z * through.z) * k;
        }
        return sum;
    }
}

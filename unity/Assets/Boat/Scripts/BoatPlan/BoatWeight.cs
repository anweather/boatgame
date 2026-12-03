using System.Collections.Generic;
using UnityEngine;

// A craft's weight and balance as plain sums (T15): each hull's own weight and the water in it, the crew and the loose things where they are, the beams; the mass, its middle and the inertia Boat.Weigh gives the body, the same in the game and the core.
public sealed class BoatWeight
{
    public const float CrewMass = 75f, CrewHigh = 0.55f;

    struct Part
    {
        public float mass, wet, designMass;
        public Vector3 at, wetAt, inertia;
        public bool hull;
    }

    readonly List<Part> parts = new List<Part>();
    int hulls;
    bool loaded;

    public float Mass { get; private set; }
    public Vector3 Centre { get; private set; }
    public Vector3 Inertia { get; private set; }
    public bool Spread => hulls > 1 || loaded;

    public static float HullMass(BoatDesign d) => d.rowers > 0 || d.sailArea > 0f || d.motorPush > 0f ? Mathf.Max(d.mass - CrewMass, d.mass * 0.5f) : d.mass;

    public static Vector3 CrewAt(Vector3 place) => place + Vector3.up * CrewHigh;

    public static Vector3 CrewAt(Vector3 place, float high) => place + Vector3.up * high;

    public static Vector3 OnDeck(BoatDesign d, Vector3 place) => new(
        Mathf.Clamp(place.x, -d.beam * 0.5f, d.beam * 0.5f),
        Mathf.Clamp(place.y, -d.depth, d.depth + 1f),
        Mathf.Clamp(place.z, -d.length * 0.5f, d.length * 0.5f));

    public void Clear()
    {
        parts.Clear();
        hulls = 0;
        loaded = false;
    }

    public void Hull(float mass, Vector3 at, float wet, Vector3 wetAt, Vector3 dryInertia, float designMass)
    {
        parts.Add(new Part { hull = true, mass = mass, at = at, wet = wet, wetAt = wetAt, inertia = dryInertia, designMass = designMass });
        hulls++;
    }

    public void Load(float mass, Vector3 at)
    {
        parts.Add(new Part { mass = mass, at = at });
        loaded = true;
    }

    public void Beam(float mass, Vector3 at) => parts.Add(new Part { mass = mass, at = at });

    public void Sum()
    {
        float dry = 0f, wet = 0f;
        Vector3 dryMoment = Vector3.zero, wetMoment = Vector3.zero;
        for (int i = 0; i < parts.Count; i++)
        {
            var p = parts[i];
            dry += p.mass;
            dryMoment += p.at * p.mass;
            if (!p.hull) continue;
            wet += p.wet;
            wetMoment += p.wetAt * p.wet;
        }
        var dryAt = dryMoment / dry;
        var first = parts[0];
        var inertia = first.inertia * (first.mass / first.designMass);
        if (Spread)
        {
            inertia = Vector3.zero;
            for (int i = 0; i < parts.Count; i++)
            {
                var p = parts[i];
                if (p.hull) inertia += p.inertia * (p.mass / p.designMass) + Parallel(p.mass, p.at - dryAt);
                else inertia += Parallel(p.mass, p.at - dryAt);
            }
        }
        Mass = dry + wet;
        Centre = (dryMoment + wetMoment) / (dry + wet);
        Inertia = inertia * (1f + 0.5f * wet / dry);
    }

    static Vector3 Parallel(float m, Vector3 d) => m * new Vector3(d.y * d.y + d.z * d.z, d.x * d.x + d.z * d.z, d.x * d.x + d.y * d.y);
}

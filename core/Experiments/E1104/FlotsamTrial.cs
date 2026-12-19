// Experiment #1104: the game's Flotsam step copied onto a core body (Held, lifted and slowed at its middle against still water, as Flotsam.FixedUpdate does now) beside the trial (Sampled, three points along its length, each lifted by the water over it and dragged against the water's own velocity, from one SampleMany a step).
using UnityEngine;

public sealed class FlotsamTrial
{
    public const float Lift = 1.7f, Slowing = 2.2f, Spin = 0.4f;

    public readonly CoreBody body = new CoreBody();
    public readonly bool sampled;
    public readonly float radius, length;

    readonly Vector3[] points, places;
    readonly float[] height;
    readonly Vector3[] flow;

    public FlotsamTrial(bool sampled, float mass, float radius, float length, Vector3 at, Quaternion turn)
    {
        this.sampled = sampled;
        this.radius = radius;
        this.length = length;
        body.mass = mass;
        body.linearDamping = 0.4f;
        body.angularDamping = 3f;
        body.maxAngularVelocity = 7f;
        float across = mass * (3f * radius * radius + length * length) / 12f;
        body.inertiaTensor = new Vector3(across, across, 0.5f * mass * radius * radius);
        body.position = at;
        body.rotation = turn;
        points = length > 4f * radius ? new[] { new Vector3(0f, 0f, -length / 3f), Vector3.zero, new Vector3(0f, 0f, length / 3f) } : new[] { Vector3.zero };
        places = new Vector3[points.Length];
        height = new float[points.Length];
        flow = new Vector3[points.Length];
    }

    public int Points => sampled ? points.Length : 1;

    public void Step(OpenSea sea)
    {
        if (sampled) StepSampled(sea);
        else StepHeld(sea);
    }

    void StepHeld(OpenSea sea)
    {
        var p = body.WorldCenterOfMass;
        float under = sea.HeightAt(p) - (p.y - radius);
        if (under <= 0f) return;
        float share = Mathf.Clamp01(under / (2f * radius));
        body.AddForce(Vector3.up * (body.mass * 9.81f * Lift * share));
        body.AddForce(-body.velocity * (body.mass * Slowing * share));
        body.AddTorque(-body.angularVelocity * (body.mass * Spin * share));
    }

    void StepSampled(OpenSea sea)
    {
        int n = points.Length;
        for (int i = 0; i < n; i++) places[i] = body.TransformPoint(points[i]);
        sea.SampleMany(places, n, height, flow);
        float part = 1f / n, wet = 0f;
        for (int i = 0; i < n; i++)
        {
            float under = height[i] - (places[i].y - radius);
            if (under <= 0f) continue;
            float share = Mathf.Clamp01(under / (2f * radius)) * part;
            wet += share;
            body.AddForceAtPosition(Vector3.up * (body.mass * 9.81f * Lift * share), places[i]);
            body.AddForceAtPosition(-(body.GetPointVelocity(places[i]) - flow[i]) * (body.mass * Slowing * share), places[i]);
        }
        if (wet > 0f) body.AddTorque(-body.angularVelocity * (body.mass * Spin * wet));
    }
}

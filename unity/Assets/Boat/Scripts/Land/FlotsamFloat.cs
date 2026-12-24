using UnityEngine;

// A thing adrift (a log, a spar, a bundle) held up and slowed by the water at points along its length (X51, experiment #1104): a long one at three points a third of its length apart, each with a third of the lift and of the drag against the water's own velocity there, so it pitches with the swell and rides the waves' orbit; a short one at its middle alone. While the sea's own drift is off (B418) the water's flow averages backward, so it is dragged against the flow less its mean over the last quarter minute and does not creep against the waves; with the drift on, against the flow itself. The sea's steady current is never taken off, and the body's own damping is given back against it, so what floats goes with the current as a raft does (#1688). Flotsam runs it on Unity's body, the core on its own.
public sealed class FlotsamFloat
{
    public const float Lift = 1.7f, Slowing = 2.2f, Spin = 0.4f, LongOver = 4f, MeanOver = 15f;

    readonly Vector3[] points, places, flow;
    readonly float[] height;
    public readonly float radius;
    public float bodyDamping;
    Vector3 meanFlow, steady;

    public FlotsamFloat(float radius, Vector3 centre, Vector3 halfAlong)
    {
        this.radius = radius;
        points = IsLong(radius, halfAlong.magnitude * 2f)
            ? new[] { centre - halfAlong * (2f / 3f), centre, centre + halfAlong * (2f / 3f) }
            : new[] { centre };
        places = new Vector3[points.Length];
        height = new float[points.Length];
        flow = new Vector3[points.Length];
    }

    public static bool IsLong(float radius, float length) => length > LongOver * radius;

    public int Points => points.Length;

    public Vector3 PointAt(int i) => places[i];

    public Vector3 MeanFlow => meanFlow;

    public float Step(IBody body, IWaterSurface sea, bool stillOnTheMean, float dt)
    {
        int n = points.Length;
        var middle = body.WorldCenterOfMass;
        for (int i = 0; i < n; i++) places[i] = middle + body.TransformDirection(points[i]);
        sea.SampleMany(places, n, height, flow);
        steady = sea is ISteadyWater current ? current.SteadyFlow(middle) : Vector3.zero;
        steady.y = 0f;
        if (stillOnTheMean) TakeTheMeanOff(n, dt);
        float part = 1f / n, wet = 0f, weight = body.Mass * 9.81f;
        for (int i = 0; i < n; i++)
        {
            float under = height[i] - (places[i].y - radius);
            if (under <= 0f) continue;
            float share = Mathf.Clamp01(under / (2f * radius)) * part;
            wet += share;
            body.AddForceAtPosition(Vector3.up * (weight * Lift * share), places[i]);
            body.AddForceAtPosition(-(body.GetPointVelocity(places[i]) - flow[i]) * (body.Mass * Slowing * share), places[i]);
        }
        if (wet > 0f) body.AddForce(steady * (body.Mass * bodyDamping));
        return wet;
    }

    void TakeTheMeanOff(int n, float dt)
    {
        var here = Vector3.zero;
        for (int i = 0; i < n; i++) here += new Vector3(flow[i].x, 0f, flow[i].z);
        meanFlow += (here / n - steady - meanFlow) * Mathf.Min(1f, dt / MeanOver);
        for (int i = 0; i < n; i++) flow[i] -= meanFlow;
    }

    public static Vector3 SpinSlowing(float wet, float mass, Vector3 angularVelocity) => -angularVelocity * (mass * Spin * wet);
}

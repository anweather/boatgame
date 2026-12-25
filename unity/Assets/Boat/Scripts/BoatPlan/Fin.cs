using System.Collections.Generic;
using UnityEngine;

// A foil under a hull (B269, B285): a strip of the hull's underwater side, its keel or its rudder, felt as a low wing across the flow. Every boat's lateral plane is made of them from its hull and keel below its waterline (LateralPlane). Water meeting a strip at an angle alpha lifts it across the flow by its slope (Helmbold's for its aspect ratio, the hull above it a mirror: at a low aspect ratio the lifting line's 2 pi alpha / (1 + 2 / AR) of the strip alone) up to the stall, a flat plate's sin 2 alpha after it scaled to meet; it drags by its induced drag, CL^2 / (pi AR 0.8), and 1.2 sin^2 alpha once stalled (the skin's friction is HullWater's); and it counts only as far as it is under the sea. Each strip at its own place along the hull, so a turn meets the strips at the ends at the widest angles.
[System.Serializable]
public sealed class Fin
{
    const float WaterDensity = 1025f;
    public const float StallAt = 18f, StalledDrag = 1.2f, SpanEfficiency = 0.8f;

    public float forward, low, area, slope, aspect, span;

    public Fin() { }

    public Fin(float forward, float low, float area, float slope, float aspect = 0f, float span = 0f)
    {
        this.forward = forward;
        this.low = low;
        this.area = area;
        this.slope = slope;
        this.aspect = aspect;
        this.span = span;
    }

    public static float AspectOf(float span, float chord) => 2f * span / Mathf.Max(chord, 1e-3f);

    public static float SlopeOf(float span, float chord)
    {
        float a = AspectOf(span, chord);
        return 2f * Mathf.PI * a / (2f + Mathf.Sqrt(a * a + 4f));
    }

    public static float LiftOf(float slope, float alpha)
    {
        float stall = StallAt * Mathf.Deg2Rad, a = Mathf.Abs(alpha);
        if (a <= stall) return slope * alpha;
        float plate = slope * stall / Mathf.Sin(2f * stall);
        return Mathf.Sign(alpha) * plate * Mathf.Sin(2f * Mathf.Min(a, Mathf.PI * 0.5f));
    }

    public static float DragOf(float cl, float aspect, float alpha)
    {
        float induced = aspect > 0f ? cl * cl / (Mathf.PI * aspect * SpanEfficiency) : 0f;
        float sin = Mathf.Sin(alpha);
        return induced + (Mathf.Abs(alpha) > StallAt * Mathf.Deg2Rad ? StalledDrag * sin * sin : 0f);
    }

    public float WetShare(IBody body, System.Func<Vector3, float> seaHeightAt)
    {
        if (span <= 0f || seaHeightAt == null) return 1f;
        return WetShare(body, seaHeightAt(Foot(body)));
    }

    public Vector3 Foot(IBody body) => body.TransformPoint(new Vector3(0f, low - span * 0.5f, forward));

    public float WetShare(IBody body, float seaAtFoot)
    {
        if (span <= 0f) return 1f;
        Vector3 bottom = Foot(body);
        Vector3 top = body.TransformPoint(new Vector3(0f, low + span * 0.5f, forward));
        float tall = top.y - bottom.y;
        if (tall <= 1e-3f) return seaAtFoot > bottom.y ? 1f : 0f;
        return Mathf.Clamp01((seaAtFoot - bottom.y) / tall);
    }

    Vector3 Flow(IBody body, Vector3 water, Vector3 at)
    {
        Vector3 flow = body.InverseTransformDirection(water - body.GetPointVelocity(at));
        flow.y = 0f;
        return flow;
    }

    public bool Works(IBody body, Vector3 water) => area > 0f && Flow(body, water, body.TransformPoint(new Vector3(0f, low, forward))).magnitude >= 0.05f;

    public void Apply(IBody body, Vector3 water, System.Func<Vector3, float> seaHeightAt = null)
    {
        if (Works(body, water)) Push(body, water, WetShare(body, seaHeightAt));
    }

    public void Push(IBody body, Vector3 water, float wet)
    {
        if (wet <= 0f) return;
        Vector3 at = body.TransformPoint(new Vector3(0f, low, forward));
        Vector3 flow = Flow(body, water, at);
        float speed = flow.magnitude;
        Vector3 f = flow / speed;
        float alpha = Mathf.Asin(Mathf.Clamp(-f.x, -1f, 1f));
        float q = 0.5f * WaterDensity * speed * speed * area * wet;
        float cl = LiftOf(slope, alpha);
        Vector3 lift = new Vector3(f.z, 0f, -f.x) * (q * cl);
        Vector3 drag = f * (q * DragOf(cl, aspect, alpha));
        body.AddForceAtPosition(body.TransformDirection(lift + drag), at);
    }

    public static float UnderAt(BoatDesign d, float waterline, float z)
    {
        float hull = Mathf.Max(0f, waterline - HullPlan.BottomAt(d, z));
        bool keel = Mathf.Abs(z) <= d.length * 0.5f * d.keelLength;
        return hull > 0f && keel ? hull + d.keelDepth : hull;
    }

    public static Fin[] LateralPlane(BoatDesign d, float waterline, int strips)
    {
        var under = new List<(float z, float span)>();
        float step = d.length / strips, area = 0f, deepest = 0f;
        for (int i = 0; i < strips; i++)
        {
            float z = -d.length * 0.5f + step * (i + 0.5f);
            float span = UnderAt(d, waterline, z);
            if (span <= 0f) continue;
            under.Add((z, span));
            area += span * step;
            deepest = Mathf.Max(deepest, span);
        }
        float chord = area / Mathf.Max(deepest, 1e-3f);
        float slope = SlopeOf(deepest, chord), aspect = AspectOf(deepest, chord);
        var fins = new List<Fin>();
        foreach (var (z, span) in under) fins.Add(new Fin(z, waterline - span * 0.5f, span * step, slope, aspect, span));
        return fins.ToArray();
    }
}

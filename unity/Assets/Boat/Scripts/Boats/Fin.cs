using UnityEngine;

// A fixed fin of a hull's lateral plane (B269): a strip of the hull's underwater side, its keel or its skeg, felt as a low wing across the flow. Water meeting it at an angle pushes it sideways in proportion to the angle (its lift, by the lateral plane's aspect ratio), and square across the flow it is a plate's drag; each strip at its own place along the hull, so a turn meets the strips at the ends at the widest angles. The hull's own faces (HullWater) give the water's push only as the square of the angle, so without these a long hull is not held by her shape.
[System.Serializable]
public sealed class Fin
{
    const float WaterDensity = 1025f, StallAt = 25f, Across = 0.6f;

    public float forward, low, area, slope;

    public Fin() { }

    public Fin(float forward, float low, float area, float slope)
    {
        this.forward = forward;
        this.low = low;
        this.area = area;
        this.slope = slope;
    }

    public static float SlopeOf(float span, float chord)
    {
        float a = 2f * span / Mathf.Max(chord, 1e-3f);
        return 2f * Mathf.PI * a / (2f + Mathf.Sqrt(a * a + 4f));
    }

    public void Apply(IBody body, Vector3 water)
    {
        Vector3 at = body.TransformPoint(new Vector3(0f, low, forward));
        Vector3 flow = body.InverseTransformDirection(water - body.GetPointVelocity(at));
        flow.y = 0f;
        float speed = flow.magnitude;
        if (speed < 0.05f || area <= 0f) return;
        Vector3 f = flow / speed;
        float alpha = Mathf.Asin(Mathf.Clamp(-f.x, -1f, 1f));
        float sin = Mathf.Sin(alpha);
        float q = 0.5f * WaterDensity * speed * speed * area;
        float cl = slope * sin * Mathf.Clamp01(1.6f - Mathf.Abs(alpha) * Mathf.Rad2Deg / StallAt);
        Vector3 lift = new Vector3(f.z, 0f, -f.x) * (q * cl);
        Vector3 drag = f * (q * Across * sin * sin);
        body.AddForceAtPosition(body.TransformDirection(lift + drag), at);
    }
}

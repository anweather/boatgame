// Experiment #1105's far float: a hull no player is near, set from a plane fitted (least squares) through six sea samples under her waterline, eased toward that plane's height, and toward its tilt by a roll spring and a pitch spring of her own rates (so she can roll at her own period), her way kept by a plain drag toward the water's mean velocity, and handed back to the full hull model (HullWater on CoreBoat) by copying its pose and velocities.
using UnityEngine;

public sealed class FarFloatTrial
{
    public Vector3 position, velocity, spin;
    public Quaternion rotation = Quaternion.identity;
    public float rideHigh, heaveRate, heaveDamping = 0.7f, rollRate, rollDamping = 0.7f, pitchRate, pitchDamping = 0.7f, wayDrag = 0.5f;
    public bool keepWay = true;

    readonly Vector3[] local, places, flow;
    readonly float[] height;

    public FarFloatTrial(BoatDesign d, float rideHigh, float heaveRate, float rollRate, float pitchRate)
    {
        this.rideHigh = rideHigh;
        this.heaveRate = heaveRate;
        this.rollRate = rollRate;
        this.pitchRate = pitchRate;
        float l = d.length * 0.4f, b = d.beam * 0.4f;
        local = new[] { new Vector3(0f, 0f, l), new Vector3(0f, 0f, -l), new Vector3(b, 0f, l * 0.5f), new Vector3(-b, 0f, l * 0.5f), new Vector3(b, 0f, -l * 0.5f), new Vector3(-b, 0f, -l * 0.5f) };
        places = new Vector3[local.Length];
        flow = new Vector3[local.Length];
        height = new float[local.Length];
    }

    public void From(CoreBody body)
    {
        position = body.position;
        rotation = body.rotation;
        velocity = body.velocity;
        spin = body.angularVelocity;
    }

    public void Into(CoreBody body)
    {
        body.position = position;
        body.rotation = rotation;
        body.velocity = velocity;
        body.angularVelocity = spin;
    }

    public Vector3 Up => rotation * Vector3.up;

    Quaternion Heading
    {
        get
        {
            var f = rotation * Vector3.forward;
            f.y = 0f;
            return f.sqrMagnitude > 1e-6f ? Quaternion.LookRotation(f.normalized, Vector3.up) : Quaternion.identity;
        }
    }

    public (float height, Vector3 up, Vector3 flow) Plane(IWaterSurface sea)
    {
        var heading = Heading;
        for (int i = 0; i < local.Length; i++) places[i] = new Vector3(position.x, 0f, position.z) + heading * local[i];
        sea.SampleMany(places, local.Length, height, flow);
        float n = local.Length, sx = 0f, sz = 0f, sh = 0f, sxx = 0f, szz = 0f, sxz = 0f, sxh = 0f, szh = 0f;
        var mean = Vector3.zero;
        for (int i = 0; i < local.Length; i++)
        {
            float x = local[i].x, z = local[i].z, h = height[i];
            sx += x; sz += z; sh += h; sxx += x * x; szz += z * z; sxz += x * z; sxh += x * h; szh += z * h;
            mean += flow[i];
        }
        float mx = sx / n, mz = sz / n, mh = sh / n;
        float cxx = sxx / n - mx * mx, czz = szz / n - mz * mz, cxz = sxz / n - mx * mz, cxh = sxh / n - mx * mh, czh = szh / n - mz * mh;
        float det = cxx * czz - cxz * cxz;
        float bx = det > 1e-9f ? (cxh * czz - czh * cxz) / det : 0f;
        float bz = det > 1e-9f ? (czh * cxx - cxh * cxz) / det : 0f;
        float at = mh - bx * mx - bz * mz;
        var up = heading * new Vector3(-bx, 1f, -bz).normalized;
        return (at, up, mean / n);
    }

    public void Step(IWaterSurface sea, float dt)
    {
        var (h, up, water) = Plane(sea);
        float target = h + rideHigh;
        velocity.y += (heaveRate * heaveRate * (target - position.y) - 2f * heaveDamping * heaveRate * velocity.y) * dt;
        if (keepWay)
        {
            var drift = new Vector3(water.x - velocity.x, 0f, water.z - velocity.z);
            velocity += drift * Mathf.Clamp01(wayDrag * dt);
        }
        var nowUp = Up;
        var error = Vector3.Cross(nowUp, up);
        var along = rotation * Vector3.forward;
        var across = rotation * Vector3.right;
        float rollError = Vector3.Dot(error, along), pitchError = Vector3.Dot(error, across);
        float rolling = Vector3.Dot(spin, along), pitching = Vector3.Dot(spin, across);
        spin += along * ((rollRate * rollRate * rollError - 2f * rollDamping * rollRate * rolling) * dt);
        spin += across * ((pitchRate * pitchRate * pitchError - 2f * pitchDamping * pitchRate * pitching) * dt);
        spin -= Vector3.Dot(spin, nowUp) * nowUp * Mathf.Clamp01(4f * dt);
        position += velocity * dt;
        float angle = spin.magnitude * dt;
        if (angle > 1e-9f) rotation = Quaternion.AngleAxis(angle * Mathf.Rad2Deg, spin.normalized) * rotation;
        float q = Mathf.Sqrt(rotation.x * rotation.x + rotation.y * rotation.y + rotation.z * rotation.z + rotation.w * rotation.w);
        rotation = new Quaternion(rotation.x / q, rotation.y / q, rotation.z / q, rotation.w / q);
    }
}

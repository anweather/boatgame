// The game's Sail.Apply copied, with a second way to push: lift and drag from a cambered sail's table that stalls past 20 degrees, beside the flat plate the game has.
using UnityEngine;

public enum SailPush { Flat, Polar }

public sealed class SailTrial
{
    const float AirDensity = 1.225f;

    public SailPush push;
    public float drives = Sail.Drives;
    public float sheet;
    public float area, set = 1f;
    public bool spilled;

    public float StallAt = 20f;
    public float LiftMost = 1.45f;
    public float Aspect = 3f;
    public float SpanEfficiency = 0.8f;
    public float Profile = 0.06f;
    public float PlateLift = 1.0f;
    public float StalledDrag = 1.2f;
    public float StallFades = 8f;
    public float StallRamp = 4f;

    readonly float height, forward, minBoom, maxBoom, normalCoefficient;
    readonly bool drivesAlong;
    readonly float lean;
    float side;

    public float Boom { get; private set; }
    public float AngleOfAttack { get; private set; }
    public Vector3 ApparentWind { get; private set; }
    public float Lift { get; private set; }
    public float Drag { get; private set; }

    public SailTrial(Sail s, SailPush push)
    {
        this.push = push;
        height = s.height;
        forward = s.forward;
        minBoom = s.minBoom;
        maxBoom = s.maxBoom;
        normalCoefficient = s.normalCoefficient;
        drivesAlong = s.drivesAlong;
        lean = s.lean;
        area = s.area;
        sheet = s.sheet;
        Boom = s.Boom;
        if (normalCoefficient < 1.3f) LiftMost *= normalCoefficient / 1.3f;
    }

    public float MinBoom => minBoom;
    public float MaxBoom => maxBoom;

    public float BestSheet()
    {
        var w = ApparentWind;
        if (w.sqrMagnitude < 0.01f) return sheet;
        float free = Mathf.Abs(Mathf.Atan2(w.x, -w.z) * Mathf.Rad2Deg);
        return Mathf.Clamp(free - 20f, minBoom, maxBoom);
    }

    public static (float lift, float drag) FlatOf(float alpha, float normalCoefficient)
    {
        float cn = normalCoefficient * Mathf.Sin(Mathf.Min(alpha * 2.2f, 90f) * Mathf.Deg2Rad);
        float a = alpha * Mathf.Deg2Rad;
        return (cn * Mathf.Cos(a), cn * Mathf.Sin(a) + 0.05f);
    }

    public (float lift, float drag) PolarOf(float alpha)
    {
        float a = alpha * Mathf.Deg2Rad;
        float plate = PlateLift * Mathf.Sin(2f * a);
        float cl;
        if (alpha <= StallAt) cl = LiftMost * alpha / StallAt;
        else
        {
            float plateAtStall = PlateLift * Mathf.Sin(2f * StallAt * Mathf.Deg2Rad);
            cl = plate + (LiftMost - plateAtStall) * Mathf.Exp(-(alpha - StallAt) / StallFades);
        }
        float sin = Mathf.Sin(a);
        float stalled = Mathf.Clamp01((alpha - StallAt) / (2f * StallRamp));
        float cd = Profile + cl * cl / (Mathf.PI * Aspect * SpanEfficiency) + stalled * StalledDrag * sin * sin;
        return (cl, cd);
    }

    public (float lift, float drag) Of(float alpha) => push == SailPush.Flat ? FlatOf(alpha, normalCoefficient) : PolarOf(alpha);

    public void Apply(IBody body, Vector3 wind, float dt)
    {
        Vector3 at = body.TransformPoint(new Vector3(0f, height, forward));
        Vector3 apparent = wind - body.GetPointVelocity(at);
        Vector3 local = body.InverseTransformDirection(apparent);
        local.y = 0f;
        ApparentWind = local;
        sheet = Mathf.Clamp(sheet, minBoom, maxBoom);
        if (area <= 0f || set <= 0.01f || local.sqrMagnitude < 1e-4f)
        {
            AngleOfAttack = 0f;
            if (minBoom < 30f) Boom = Mathf.MoveTowards(Boom, 0f, 1f);
            else if (Mathf.Abs(Boom) < minBoom) Boom = Mathf.MoveTowards(Boom, (Boom < 0f ? -1f : 1f) * minBoom, 1f);
            return;
        }

        float free = Mathf.Atan2(local.x, -local.z) * Mathf.Rad2Deg;
        float wants = Mathf.Sign(free == 0f ? 1f : free);
        if (side == 0f) side = wants;
        else if (wants != side && Mathf.Abs(free) > Sail.TackBy && Mathf.Abs(free) < 180f - Mathf.Max(Sail.TackBy, Mathf.Abs(Boom))) side = wants;
        float boom = Mathf.MoveTowards(Boom, side * Mathf.Clamp(Mathf.Abs(free), minBoom, sheet), 140f * dt);
        Boom = boom;

        float rad = boom * Mathf.Deg2Rad;
        Vector3 chord = new Vector3(Mathf.Sin(rad), 0f, -Mathf.Cos(rad));
        Vector3 w = local.normalized;
        float alpha = Mathf.Acos(Mathf.Clamp(Vector3.Dot(w, chord), -1f, 1f)) * Mathf.Rad2Deg;
        if (alpha > 90f) alpha = 180f - alpha;
        AngleOfAttack = alpha;
        if (spilled)
        {
            AngleOfAttack = 0f;
            return;
        }

        Vector3 normal = new Vector3(chord.z, 0f, -chord.x);
        if (Vector3.Dot(normal, w) < 0f) normal = -normal;
        float q = 0.5f * AirDensity * local.sqrMagnitude * area * set;
        Vector3 pushLocal;
        if (push == SailPush.Flat)
        {
            float cn = normalCoefficient * Mathf.Sin(Mathf.Min(alpha * 2.2f, 90f) * Mathf.Deg2Rad);
            pushLocal = normal * (q * cn) + w * (q * 0.05f);
            var (l, d) = FlatOf(alpha, normalCoefficient);
            Lift = l;
            Drag = d;
        }
        else
        {
            Vector3 across = normal - Vector3.Dot(normal, w) * w;
            across = across.sqrMagnitude > 1e-8f ? across.normalized : new Vector3(-w.z, 0f, w.x);
            var (cl, cd) = PolarOf(alpha);
            Lift = cl;
            Drag = cd;
            pushLocal = across * (q * cl) + w * (q * cd);
        }
        Vector3 force = body.TransformDirection(pushLocal);
        body.AddForceAtPosition(drivesAlong ? body.TransformDirection(new Vector3(0f, 0f, pushLocal.z)) : force, at);
        body.AddForce(body.TransformDirection(new Vector3(0f, 0f, pushLocal.z * (drives - 1f))));
        if (drivesAlong && lean > 0f) body.AddForceAtPosition(body.TransformDirection(new Vector3(pushLocal.x * lean, 0f, 0f)), body.TransformPoint(new Vector3(0f, height, 0f)));
    }
}

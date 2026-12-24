using UnityEngine;

// A sail on a mast: it swings on its sheet like a weathervane, as far as the sheet lets it, and the
// wind it feels (the true wind less the boat's own motion, the apparent wind) pushes on it as on a
// flat plate. Let the sheet out too far and the sail lines up with the wind and luffs (flaps, no push);
// haul it in and the wind meets it at an angle and drives the boat. The push is applied up the mast,
// so it also heels the boat. Sailing upwind works only because the hull resists sliding sideways (a
// keel): the sail pushes across the boat as much as along it.
//
// The boom's angle is measured from the stern: 0 is along the centreline, 90 degrees square across.
// A square sail can't be braced as close to the centreline as a fore-and-aft one (minBoom), so it
// can't point as high into the wind.
//
// The sail goes over to the other side only when the wind has crossed the line of its yard or boom, as a real
// sail is backed (B186): before the wind with the yard well out it holds its side through a raft's yawing, and a
// raft running with the sheet out does not flip its sail from side to side.
public class Sail
{
    const float AirDensity = 1.225f;

    public float area, height, forward;
    public bool drivesAlong;
    public float lean;
    public float minBoom, maxBoom, normalCoefficient;
    public const float TackBy = 12f;
    public const float Drives = 4f, MastFeels = 1.5f;

    public float sheet = 40f;
    public float set = 1f;
    public bool Spilled;
    public bool SheetParted;
    public bool Flaps;
    public const float FlapDrag = 0.1f;

    public float Boom { get; private set; }
    public float AngleOfAttack { get; private set; }
    public Vector3 ApparentWind { get; private set; }
    public Vector3 Force { get; private set; }
    public Vector3 Carried { get; private set; }

    float side;

    public void Show(float boom) => Boom = boom;

    public float HeardHaul;

    public float Haul(bool runElsewhere) => runElsewhere ? HeardHaul : Force.magnitude;

    public bool Split { get; private set; }
    float wholeArea;

    public void SplitMast()
    {
        if (Split) return;
        Split = true;
        wholeArea = area;
        area = 0f;
    }

    public void MendMast()
    {
        if (!Split) return;
        Split = false;
        area = wholeArea;
        set = 0f;
    }

    public float Burnt { get; private set; }

    public void Burn(float share)
    {
        share = Mathf.Clamp01(share);
        if (share <= Burnt) return;
        float keep = (1f - share) / (1f - Burnt);
        area *= keep;
        wholeArea *= keep;
        Burnt = share;
    }

    public void NewCloth(float whole, bool mastUp)
    {
        Burnt = 0f;
        if (Split) wholeArea = whole;
        else if (mastUp) area = whole;
    }

    public void Square()
    {
        side = 0f;
        Boom = 0f;
    }

    public bool Luffing => set > 0.01f && AngleOfAttack < 4f;

    public Sail(BoatDesign d)
    {
        area = d.sailArea;
        height = d.sailHeight;
        forward = d.mastForward;
        minBoom = d.squareSail ? 38f : 12f;
        maxBoom = 88f;
        normalCoefficient = d.squareSail ? 1.15f : 1.3f;
        sheet = Mathf.Clamp(45f, minBoom, maxBoom);
    }

    public float BestSheet()
    {
        var w = ApparentWind;
        if (w.sqrMagnitude < 0.01f) return sheet;
        float free = Mathf.Abs(Mathf.Atan2(w.x, -w.z) * Mathf.Rad2Deg);
        return Mathf.Clamp(free - 20f, minBoom, maxBoom);
    }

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
            Force = Carried = Vector3.zero;
            AngleOfAttack = 0f;
            if (minBoom < 30f) Boom = Mathf.MoveTowards(Boom, 0f, 1f);
            else if (Mathf.Abs(Boom) < minBoom) Boom = Mathf.MoveTowards(Boom, (Boom < 0f ? -1f : 1f) * minBoom, 1f);
            return;
        }

        float free = Mathf.Atan2(local.x, -local.z) * Mathf.Rad2Deg;
        float wants = Mathf.Sign(free == 0f ? 1f : free);
        if (side == 0f) side = wants;
        else if (wants != side && Mathf.Abs(free) > TackBy && Mathf.Abs(free) < 180f - Mathf.Max(TackBy, Mathf.Abs(Boom))) side = wants;
        float boom = Mathf.MoveTowards(Boom, side * Mathf.Clamp(Mathf.Abs(free), minBoom, sheet), 140f * dt);
        Boom = boom;

        float rad = boom * Mathf.Deg2Rad;
        Vector3 chord = new(Mathf.Sin(rad), 0f, -Mathf.Cos(rad));
        Vector3 w = local.normalized;
        float alpha = Mathf.Acos(Mathf.Clamp(Vector3.Dot(w, chord), -1f, 1f)) * Mathf.Rad2Deg;
        if (alpha > 90f) alpha = 180f - alpha;
        AngleOfAttack = alpha;
        if (Spilled)
        {
            AngleOfAttack = 0f;
            Force = Carried = Vector3.zero;
            if (!Flaps) return;
            Force = Carried = body.TransformDirection(local) * (0.5f * AirDensity * local.magnitude * area * set * FlapDrag);
            body.AddForceAtPosition(Force, at);
            return;
        }

        float cn = normalCoefficient * Mathf.Sin(Mathf.Min(alpha * 2.2f, 90f) * Mathf.Deg2Rad);
        Vector3 normal = new(chord.z, 0f, -chord.x);
        if (Vector3.Dot(normal, w) < 0f) normal = -normal;
        float q = 0.5f * AirDensity * local.sqrMagnitude;
        Vector3 pushLocal = normal * (q * area * set * cn) + w * (q * area * set * 0.05f);
        Force = body.TransformDirection(pushLocal);
        Carried = body.TransformDirection(new Vector3(pushLocal.x, pushLocal.y, pushLocal.z * MastFeels));
        body.AddForceAtPosition(drivesAlong ? body.TransformDirection(new Vector3(0f, 0f, pushLocal.z)) : Force, at);
        body.AddForce(body.TransformDirection(new Vector3(0f, 0f, pushLocal.z * (Drives - 1f))));
        if (drivesAlong && lean > 0f) body.AddForceAtPosition(body.TransformDirection(new Vector3(pushLocal.x * lean, 0f, 0f)), body.TransformPoint(new Vector3(0f, height, 0f)));
    }
}

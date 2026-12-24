using UnityEngine;

// A raft lashed to the ship on ropes with give (B522, #1449; the user, 2026-12-19: "let her ride"): she keeps her own body and floats on her own water, pulled back to her place alongside (LashPlan.Placed) by LashPlan.RopePull when she drifts past the slack, turned to the ship's heading, free to rise, fall and roll beside her; each machine pulls the end it runs (the raft's on hers, the ship's on the ship's, as the tow does, #1378), and the ropes part past LashPlan.RopePartsAt, a heavy sea's pull. Two ropes are drawn from her bow and stern to the ship's side. Cast off, she keeps the component with nothing at its other end and its lines hidden, so she can be roped again in the same frame, as a load does (#1574).
public class BoatRope : MonoBehaviour
{
    public const float RopeWide = 0.03f;

    public Boat To { get; private set; }
    public Vector3 Place { get; private set; }
    public float Pull { get; private set; }
    public float MostPull { get; private set; }

    Boat boat;
    LineRenderer bow, stern;

    public static BoatRope Of(Boat b) => b != null ? b.GetComponent<BoatRope>() : null;

    public static Boat RopedTo(Boat b) => Of(b) is { } r && r.To != null ? r.To : null;

    public static void Tie(Boat keep, Boat join, Vector3 place)
    {
        var rope = Of(join) ?? join.gameObject.AddComponent<BoatRope>();
        rope.boat = join;
        rope.To = keep;
        rope.Place = place;
        rope.MostPull = 0f;
        rope.Draw();
        Debug.Log($"ROPE the {join.design.name} roped alongside the {keep.design.name} at ({place.x:0.0}, {place.y:0.0}, {place.z:0.0})");
    }

    public static void CastOff(Boat join, string why)
    {
        var rope = Of(join);
        if (rope == null || rope.To == null) return;
        Debug.Log($"ROPE the {join.design.name}'s ropes to the {rope.To.design.name} {why}");
        rope.To = null;
        rope.Pull = 0f;
        rope.Drawn(false);
    }

    public static void Show(Boat join, Boat keep, Vector3 place)
    {
        if (keep == null) CastOff(join, "let go on another machine");
        else if (RopedTo(join) != keep) Tie(keep, join, place);
    }

    void Draw()
    {
        if (bow == null)
        {
            bow = Line("Rope bow");
            stern = Line("Rope stern");
        }
        Drawn(true);
    }

    void Drawn(bool on)
    {
        if (bow == null) return;
        bow.enabled = on;
        stern.enabled = on;
    }

    LineRenderer Line(string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        var line = go.AddComponent<LineRenderer>();
        line.sharedMaterial = boat.RopeLook;
        line.widthMultiplier = RopeWide;
        line.positionCount = 2;
        line.useWorldSpace = true;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return line;
    }

    void OnDestroy()
    {
        if (bow != null) Destroy(bow.gameObject);
        if (stern != null) Destroy(stern.gameObject);
    }

    Vector3 OnHer(float along) => boat.transform.TransformPoint(new Vector3(0f, boat.Floor, along * boat.design.length * 0.4f));

    Vector3 OnShip(float along)
    {
        float side = Place.x < 0f ? -1f : 1f;
        return To.transform.TransformPoint(new Vector3(Place.x - side * LashPlan.Gap(To.design, boat.design) * 0.5f, 0f, Place.z + along * boat.design.length * 0.4f));
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("BoatRope.LateUpdate");
        if (To == null || bow == null) return;
        bow.SetPosition(0, OnHer(1f));
        bow.SetPosition(1, OnShip(1f));
        stern.SetPosition(0, OnHer(-1f));
        stern.SetPosition(1, OnShip(-1f));
    }

    void FixedUpdate()
    {
        using var cost = Cost.Of("BoatRope.FixedUpdate");
        Pull = 0f;
        if (To == null || boat == null || boat.Body == null || To.Body == null || boat.Stowed || To.Stowed) return;
        bool pullsHer = !boat.remote && !boat.Body.isKinematic, pullsShip = !To.remote && !To.Body.isKinematic;
        if (!pullsHer && !pullsShip) return;
        var anchor = To.transform.TransformPoint(Place);
        var at = boat.Body.worldCenterOfMass;
        var stretch = at - anchor;
        var closing = boat.Body.linearVelocity - To.Body.GetPointVelocity(anchor);
        float mass = boat.Body.mass;
        var pull = LashPlan.RopePull(stretch, closing, mass);
        Pull = pull.magnitude;
        MostPull = Mathf.Max(MostPull, Pull);
        if (LashPlan.RopeParts(pull, mass))
        {
            if (pullsHer) CastOff(boat, $"parted, pulling {Pull:0} N");
            return;
        }
        if (pullsHer)
        {
            boat.Body.AddForce(pull);
            float turn = Vector3.SignedAngle(Flat(boat.transform.forward), Flat(To.transform.forward), Vector3.up) * Mathf.Deg2Rad;
            float spin = boat.Body.angularVelocity.y - To.Body.angularVelocity.y;
            float w = 2f * Mathf.PI / LashPlan.RopePeriod;
            float inertia = boat.Body.inertiaTensor.y;
            boat.Body.AddTorque(Vector3.up * inertia * (w * w * turn * LashPlan.RopeTurn - 2f * LashPlan.RopeDamping * w * spin));
        }
        if (pullsShip) To.Body.AddForceAtPosition(-pull, anchor);
    }

    static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z).normalized;
}

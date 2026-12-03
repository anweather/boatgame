using Unity.Jobs;
using UnityEngine;

// A hull in the water (T14): the component holds its shape's mesh, its settings and its Rigidbody (its own, or, lashed to
// other hulls, the one they share: Boat.Lash), and each physics step hands them with the sea to HullWater, which has the sums.
public class Hull : MonoBehaviour, ISeaHull
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    [Tooltip("The hull's shape for the water: closed, outward-facing, a few hundred triangles at most.")]
    public Mesh hullMesh;

    // Kerner's C_PD1, C_PD2, f_P and C_SD1, C_SD2, f_S, scaled so a face square-on to the flow feels about
    // a flat plate's push (0.5 rho Cd v^2 with Cd near 1) and a face at a fine angle (the bow) very little
    // (falloff 2, as in Newtonian flow). His suggested numbers left the sides far too weak against
    // sliding sideways: every boat crabbed (the probe's first run, 2026-11-14).
    [Header("Pressure drag (Kerner's C_PD1, C_PD2, f_P) and suction (C_SD1, C_SD2, f_S)")]
    [Tooltip("How much of the pressure drag and suction this hull feels (1: all of it). Less for a hull that is to go faster than its shape would (the game's raft: a real one makes half a knot).")]
    public float slips = 1f;
    public float slipsAcross = -1f;
    public float pressureLinear = 100f;
    public float pressureQuadratic = 520f;
    [Range(0.1f, 3f)] public float pressureFalloff = 2f;
    public float suctionLinear = 100f;
    public float suctionQuadratic = 200f;
    [Range(0.1f, 3f)] public float suctionFalloff = 2f;
    [Tooltip("The eddies off the hull as it turns (B284): a face's motion square to it from the turning alone is pushed against as rho A eddy |v| v.")]
    public float eddy = 0.5f;

    [Header("Slamming")]
    [Tooltip("How fast a face's wetted area must grow (as a speed over a step, m/s^2) for the water to stop it dead.")]
    public float slamAt = 160f;
    [Tooltip("How sharply the stopping falls off below that (2 and up).")]
    public float slamPower = 2f;
    [Tooltip("The most the slam pushes, in the boat's own weights.")]
    public float slamMost = 8f;

    [Header("Wave-making drag")]
    [Tooltip("The hull's length at the waterline (m): it sets the speed past which the boat climbs its own bow wave (the hull speed).")]
    public float waterlineLength = 5f;
    [Tooltip("The drag at the hull speed as a share of the boat's weight.")]
    public float waveDragAtHullSpeed = 0.03f;
    [Tooltip("Reference speed for the pressure drag (m/s).")]
    public float referenceSpeed = 1f;
    [Tooltip("The weight the wave-making drag scales with (kg): this hull's own boat's, when it shares a body with others.")]
    public float dragMass;
    [Tooltip("The most the wave-making drag grows to, as a share of the weight (a hull that planes); 0: no limit.")]
    public float planingDrag;
    public float speedWall;

    public float Submerged => water.Submerged;
    public float WettedArea => water.WettedArea;
    public float Volume => water.Volume;
    public float DepthOf(int vertex) => water.DepthOf(vertex);
    public Vector3 CornerOf(int vertex) => water.CornerOf(vertex);
    public Vector3 WaterVelocity => water.WaterVelocity;
    public Vector3 Force => water.Force;
    public Vector3 Torque => water.Torque;
    public float Slam => water.Slam;

    Boat boatOf;
    bool boatLooked;

    public Mesh Shape => hullMesh;

    public bool IsBoat => BoatOf != null;

    public float Thrust
    {
        get
        {
            var motor = BoatOf != null ? BoatOf.Motor : null;
            return motor != null && motor.InWater ? motor.throttle : 0f;
        }
    }

    Boat BoatOf
    {
        get
        {
            if (!boatLooked) { boatOf = GetComponent<Boat>(); boatLooked = true; }
            return boatOf;
        }
    }
    public Vector3[] TorqueByKind => water.TorqueByKind;
    public int PieceCount => water.PieceCount;

    public HullWater Water => water;

    readonly HullWater water = new();
    UnityBody body;
    SummedBody summedBody;
    bool ownBody;

    [System.NonSerialized] public bool summed;

    void OnDestroy()
    {
        Every<Hull>.Leave(this);
        early.Complete();
        ahead.Dispose();
    }

    readonly SeaAhead ahead = new();
    Vector3[] corners = new Vector3[0], gunwale = new Vector3[0];
    static double askedAt = double.NaN;

    static JobHandle early;
    static double earlyAt = double.NaN;

    static JobHandle ScheduleAll(Sea sea)
    {
        JobHandle all = default;
        foreach (var hull in Every<Hull>.All)
            if (hull != null && hull.isActiveAndEnabled && hull.water.Loaded && hull.theSea.InScene == sea) all = JobHandle.CombineDependencies(all, hull.Ask(sea));
        return all;
    }

    public static void AskEarly(Sea sea)
    {
        double now = GameClock.TimeAsDouble;
        if (sea == null || now == askedAt || now == earlyAt) return;
        earlyAt = now;
        early = ScheduleAll(sea);
        JobHandle.ScheduleBatchedJobs();
    }

    static void AskAhead(Sea sea, double now)
    {
        using var wait = Cost.Of("Hull.SeaWait");
        if (now == earlyAt)
        {
            early.Complete();
            return;
        }
        early.Complete();
        ScheduleAll(sea).Complete();
    }

    JobHandle Ask(Sea sea)
    {
        int n = water.CornerCount, edges = water.GunwaleCount;
        if (corners.Length != n) corners = new Vector3[n];
        if (gunwale.Length != edges) gunwale = new Vector3[edges];
        water.Corners(transform.localToWorldMatrix, corners);
        if (edges > 0) water.Gunwale(corners, gunwale);
        return ahead.Ask(sea, corners, n, gunwale, edges);
    }

    void Awake()
    {
        Every<Hull>.Join(this);
        HullsAhead.Begin();
        Attach(GetComponentInParent<Rigidbody>());
        Load();
    }

    public void Attach(Rigidbody b)
    {
        body = b != null ? new UnityBody(b, transform) : null;
        summedBody = b != null ? new SummedBody(b, transform) : null;
        ownBody = b != null && b.gameObject == gameObject;
    }

    public void SetShape(Mesh shape)
    {
        hullMesh = shape;
        Load();
    }

    void Load()
    {
        if (hullMesh == null) return;
        water.Load(hullMesh.vertices, hullMesh.triangles, hullMesh.bounds.size.z);
    }

    void FixedUpdate()
    {
        using var cost = Cost.Of("Hull.FixedUpdate");
        if (!theSea.Here || !water.Loaded) return;
        var drawn = theSea.InScene;
        double now = GameClock.TimeAsDouble;
        if (drawn != null && now != askedAt)
        {
            askedAt = now;
            AskAhead(drawn, now);
        }
        ISeaSurface sea = drawn != null ? ahead : theSea;
        water.slips = slips;
        water.slipsAcross = slipsAcross;
        water.pressureLinear = pressureLinear;
        water.pressureQuadratic = pressureQuadratic;
        water.pressureFalloff = pressureFalloff;
        water.suctionLinear = suctionLinear;
        water.suctionQuadratic = suctionQuadratic;
        water.suctionFalloff = suctionFalloff;
        water.eddy = eddy;
        water.slamAt = slamAt;
        water.slamPower = slamPower;
        water.slamMost = slamMost;
        water.waterlineLength = waterlineLength;
        water.waveDragAtHullSpeed = waveDragAtHullSpeed;
        water.referenceSpeed = referenceSpeed;
        water.dragMass = dragMass;
        water.planingDrag = planingDrag;
        water.speedWall = speedWall;
        if (summed && ownBody)
        {
            summedBody.Begin();
            water.Step(summedBody, sea, ownBody, GameClock.PhysicsStep);
            summedBody.End();
        }
        else water.Step(body, sea, ownBody, GameClock.PhysicsStep);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.6f);
        for (int i = 0; i < water.PieceCount; i++)
        {
            var p = water.PieceAt(i);
            Gizmos.DrawLine(p.a, p.b);
            Gizmos.DrawLine(p.b, p.c);
            Gizmos.DrawLine(p.c, p.a);
        }
    }
}

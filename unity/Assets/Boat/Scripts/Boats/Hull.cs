using System.Collections.Generic;
using UnityEngine;

// A hull in the water: the per-triangle model from Jacques Kerner's "Water interaction model for boats
// in video games" (2015), docs/IDEAS.md. Every physics step each triangle of a simple closed hull mesh
// is cut at the sea's surface (Sea.Sample under each corner), and each piece under water gets:
//   - hydrostatic pressure on its face (buoyancy; it also rights or tips the boat),
//   - viscous drag along its face (skin friction),
//   - pressure drag against its face as it moves through the water (and suction behind it),
//   - slamming: a face that goes under fast (a hull coming down off a crest) is stopped hard, the
//     harder the faster its wetted area grows (Kerner's second part).
// The hull's shape does the work: a keel is a pair of big faces side-on to the water, so it resists
// sliding sideways (low leeway); a flat bottom slides; a narrow hull tips. Velocities are against the
// water's own orbit in the waves, so waves push the boat about too.
//
// Water in the hull is Bilge's. A hull pushes the
// rigidbody it's part of: its own, or, lashed to other hulls (a catamaran), the one they share (Boat.Lash).
public class Hull : MonoBehaviour
{
    const float WaterDensity = 1025f, Gravity = 9.81f, Viscosity = 1.0e-6f;

    [Tooltip("The hull's shape for the water: closed, outward-facing, a few hundred triangles at most.")]
    public Mesh hullMesh;

    // Kerner's C_PD1, C_PD2, f_P and C_SD1, C_SD2, f_S, scaled so a face square-on to the flow feels about
    // a flat plate's push (0.5 rho Cd v^2 with Cd near 1) and a face at a fine angle (the bow) very little
    // (falloff 2, as in Newtonian flow). His suggested numbers left the sides far too weak against
    // sliding sideways: every boat crabbed (the probe's first run, 2026-11-14).
    [Header("Pressure drag (Kerner's C_PD1, C_PD2, f_P) and suction (C_SD1, C_SD2, f_S)")]
    [Tooltip("How much of the pressure drag and suction this hull feels (1: all of it). Less for a hull that is to go faster than its shape would (the game's raft: a real one makes half a knot).")]
    public float slips = 1f;
    public float pressureLinear = 100f;
    public float pressureQuadratic = 520f;
    [Range(0.1f, 3f)] public float pressureFalloff = 2f;
    public float suctionLinear = 100f;
    public float suctionQuadratic = 200f;
    [Range(0.1f, 3f)] public float suctionFalloff = 2f;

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

    /// <summary>The share of the hull's volume under water now (0 out, 1 under), roughly by area.</summary>
    public float Submerged { get; private set; }

    /// <summary>The wetted area now (m^2).</summary>
    public float WettedArea { get; private set; }

    /// <summary>The volume the closed hull shell holds (m^3).</summary>
    public float Volume { get; private set; }

    /// <summary>How far a corner of the hull mesh was under the sea's surface in the last step (m, negative above it).</summary>
    public float DepthOf(int vertex) => depth != null && vertex < depth.Length ? depth[vertex] : -1f;

    /// <summary>Where a corner of the hull mesh was in the last step (world).</summary>
    public Vector3 CornerOf(int vertex) => world[vertex];

    /// <summary>The water's velocity at the hull's centre (its orbit in the waves).</summary>
    public Vector3 WaterVelocity { get; private set; }

    /// <summary>The water's push on the hull in the last step, and its turn about the centre of mass (world, for probes).</summary>
    public Vector3 Force { get; private set; }
    public Vector3 Torque { get; private set; }
    /// <summary>How hard the water stopped the hull in the last step (N, upward mostly): a landing.</summary>
    public float Slam { get; private set; }
    /// <summary>The same split by kind: hydrostatic, viscous, pressure drag and suction (world torque about the centre of mass).</summary>
    public readonly Vector3[] TorqueByKind = new Vector3[4];

    Rigidbody body;
    Vector3[] local;
    int[] tris;
    Vector3[] world;
    float[] depth;
    Vector3[] flow;
    float totalArea, length;
    float[] wetNow, wetBefore;     // each triangle's area under water, this step and the last
    Vector3[] wentBefore;          // each triangle's velocity through the water, the last step

    // One piece of a triangle under the water, in world space.
    struct Piece
    {
        public Vector3 a, b, c;
        public float da, db, dc; // depth under the surface at each corner (m, >= 0)
        public Vector3 water; // the water's velocity there
    }

    readonly List<Piece> pieces = new();

    /// <summary>The pieces under water in the last step (for drawing).</summary>
    public int PieceCount => pieces.Count;

    void Awake()
    {
        body = GetComponentInParent<Rigidbody>();
        Load();
    }

    /// <summary>Push this body from now on (lashed to another boat, or cut loose again).</summary>
    public void Attach(Rigidbody b) => body = b;

    /// <summary>A new shape for the water (the boat was built again).</summary>
    public void SetShape(Mesh shape)
    {
        hullMesh = shape;
        Load();
    }

    void Load()
    {
        if (hullMesh == null) return;
        local = hullMesh.vertices;
        tris = hullMesh.triangles;
        world = new Vector3[local.Length];
        depth = new float[local.Length];
        flow = new Vector3[local.Length];
        wetNow = new float[tris.Length / 3];
        wetBefore = new float[tris.Length / 3];
        wentBefore = new Vector3[tris.Length / 3];
        totalArea = 0f;
        float volume = 0f;
        for (int i = 0; i < tris.Length; i += 3)
        {
            Vector3 a = local[tris[i]], b = local[tris[i + 1]], c = local[tris[i + 2]];
            totalArea += Vector3.Cross(b - a, c - a).magnitude * 0.5f;
            volume += Vector3.Dot(a, Vector3.Cross(b, c)) / 6f; // the divergence theorem, faces out
        }
        Volume = volume;
        length = hullMesh.bounds.size.z;
    }

    void FixedUpdate()
    {
        using var cost = Cost.Of("Hull.FixedUpdate");
        var sea = Sea.Instance;
        if (sea == null || local == null) return;

        // Each corner's depth under the sea's surface, and the water's velocity above it.
        var m = transform.localToWorldMatrix;
        for (int i = 0; i < local.Length; i++) world[i] = m.MultiplyPoint3x4(local[i]);
        sea.SampleMany(world, local.Length, depth, flow); // (the heights, into depth for a moment)
        for (int i = 0; i < local.Length; i++) depth[i] -= world[i].y;

        Cut();

        Vector3 centre = body.worldCenterOfMass;
        float speed = body.linearVelocity.magnitude;
        // Skin friction (ITTC 1957), from the Reynolds number along the hull.
        float rn = Mathf.Max(speed * length / Viscosity, 1e3f);
        float lg = Mathf.Log10(rn) - 2f;
        float cf = 0.075f / (lg * lg);

        float wet = 0f;
        Vector3 forceSum = Vector3.zero, torqueSum = Vector3.zero;
        for (int k = 0; k < 4; k++) TorqueByKind[k] = Vector3.zero;
        Vector3 waterSum = Vector3.zero;
        foreach (var p in pieces)
        {
            Vector3 n = Vector3.Cross(p.b - p.a, p.c - p.a);
            float area = n.magnitude * 0.5f;
            if (area < 1e-6f) continue;
            n /= area * 2f;
            Vector3 at = (p.a + p.b + p.c) / 3f;
            float d = (p.da + p.db + p.dc) / 3f;
            wet += area;
            waterSum += p.water * area;

            // Hydrostatic: the water pushes in on the face, harder the deeper it is.
            Vector3 force = -WaterDensity * Gravity * d * area * n;
            Vector3 arm = at - centre;
            TorqueByKind[0] += Vector3.Cross(arm, force);

            // The face's velocity through the water.
            Vector3 v = body.GetPointVelocity(at) - p.water;
            float vm = v.magnitude;
            if (vm > 1e-4f)
            {
                // Viscous: along the face, against the flow.
                Vector3 vt = v - Vector3.Dot(v, n) * n;
                Vector3 viscous = -0.5f * WaterDensity * cf * area * vt.magnitude * vt;
                force += viscous;
                TorqueByKind[1] += Vector3.Cross(arm, viscous);

                // Pressure drag: pushing into the water (face forward) or pulling away from it (suction).
                float cos = Vector3.Dot(v / vm, n);
                float r = vm / referenceSpeed;
                if (cos > 0f)
                {
                    Vector3 push = -(pressureLinear * r + pressureQuadratic * r * r) * slips * area * Mathf.Pow(cos, pressureFalloff) * n;
                    force += push;
                    TorqueByKind[2] += Vector3.Cross(arm, push);
                }
                else
                {
                    Vector3 pull = (suctionLinear * r + suctionQuadratic * r * r) * slips * area * Mathf.Pow(-cos, suctionFalloff) * n;
                    force += pull;
                    TorqueByKind[3] += Vector3.Cross(arm, pull);
                }
            }

            body.AddForceAtPosition(force, at);
            forceSum += force;
            torqueSum += Vector3.Cross(arm, force);
        }
        forceSum += Slamming(centre);
        WaveDrag();
        Force = forceSum;
        Torque = torqueSum;
        WettedArea = wet;
        Submerged = totalArea > 0f ? wet / totalArea : 0f;
        WaterVelocity = wet > 0f ? waterSum / wet : Vector3.zero;
    }

    // Slamming (Kerner): for each triangle, how fast the water it sweeps is growing (its wetted area
    // times its speed, against the last step's). Where that is fast, the water stops the face: up to
    // the push that would stop the face's share of the boat in one step.
    Vector3 Slamming(Vector3 centre)
    {
        float dt = GameClock.PhysicsStep;
        float mass = dragMass > 0f ? dragMass : body.mass;
        Vector3 sum = Vector3.zero;
        for (int t = 0; t < wetNow.Length; t++)
        {
            int i0 = tris[t * 3], i1 = tris[t * 3 + 1], i2 = tris[t * 3 + 2];
            Vector3 at = (world[i0] + world[i1] + world[i2]) / 3f;
            Vector3 v = body.GetPointVelocity(at) - (flow[i0] + flow[i1] + flow[i2]) / 3f;
            float wet = wetNow[t], before = wetBefore[t];
            Vector3 went = wentBefore[t];
            wetBefore[t] = wet;
            wentBefore[t] = v;
            if (wet <= 1e-5f) continue;
            Vector3 n = Vector3.Cross(world[i1] - world[i0], world[i2] - world[i0]);
            float whole = n.magnitude * 0.5f;
            if (whole < 1e-6f) continue;
            n /= whole * 2f;
            float vm = v.magnitude;
            float cos = vm > 1e-3f ? Vector3.Dot(v / vm, n) : 0f;
            if (cos <= 0f) continue; // leaving the water
            float growing = (wet * vm - before * went.magnitude) / (whole * dt);
            if (growing <= 0f) continue;
            float share = Mathf.Pow(Mathf.Clamp01(growing / slamAt), slamPower);
            Vector3 force = -n * (share * cos * mass * vm * (2f * wet / totalArea) / dt);
            body.AddForceAtPosition(force, at);
            sum += force;
        }
        // (Never more than a few of the boat's weights: a step is a long time for a blow.)
        float most = mass * Gravity * slamMost;
        if (sum.magnitude > most)
        {
            body.AddForce(sum * (most / sum.magnitude - 1f));
            sum *= most / sum.magnitude;
        }
        Slam = sum.magnitude;
        return sum;
    }

    // A displacement hull pushes a wave ahead of it; near the hull speed (a Froude number of about 0.4,
    // where the wave is as long as the hull) the drag climbs steeply. So a long hull is faster than a
    // short one, the per-triangle model can't make this itself, and it acts against the way the boat
    // moves along its own length.
    void WaveDrag()
    {
        if (waterlineLength <= 0f || Submerged <= 0f) return;
        Vector3 fwd = transform.forward;
        Vector3 v = body.linearVelocity - WaterVelocity;
        float along = Vector3.Dot(v, fwd);
        float fn = Mathf.Abs(along) / Mathf.Sqrt(Gravity * waterlineLength);
        float x = fn / 0.4f;
        float share = waveDragAtHullSpeed * x * x * x * x * (x > 1f ? x : 1f);
        if (planingDrag > 0f) share = Mathf.Min(share, planingDrag);
        float drag = (dragMass > 0f ? dragMass : body.mass) * Gravity * share;
        // On a shared body, at this hull: a hull dragging on one side turns the boat.
        if (body.gameObject == gameObject) body.AddForce(-Mathf.Sign(along) * drag * fwd);
        else body.AddForceAtPosition(-Mathf.Sign(along) * drag * fwd, transform.position);
    }

    // Each triangle cut at the waterline: whole if all three corners are under, nothing if none are,
    // and otherwise the part under the surface (one or two pieces), its new corners where the edges
    // cross the surface (found by the depths along them, as Kerner does).
    void Cut()
    {
        pieces.Clear();
        for (int t = 0; t < tris.Length; t += 3)
        {
            int first = pieces.Count;
            int i0 = tris[t], i1 = tris[t + 1], i2 = tris[t + 2];
            bool u0 = depth[i0] > 0f, u1 = depth[i1] > 0f, u2 = depth[i2] > 0f;
            int under = (u0 ? 1 : 0) + (u1 ? 1 : 0) + (u2 ? 1 : 0);
            if (under == 0) { wetNow[t / 3] = 0f; continue; }
            if (under == 3)
            {
                Add(world[i0], world[i1], world[i2], depth[i0], depth[i1], depth[i2], (flow[i0] + flow[i1] + flow[i2]) / 3f);
                wetNow[t / 3] = Area(first);
                continue;
            }
            // Turn the corners so the odd one out is first, keeping the winding.
            int a = i0, b = i1, c = i2;
            if (under == 1)
            {
                if (u1) (a, b, c) = (i1, i2, i0);
                else if (u2) (a, b, c) = (i2, i0, i1);
                // a is under, b and c are out: one piece, a to where ab and ac cross.
                Vector3 ab = Cross(a, b), ac = Cross(a, c);
                Add(world[a], ab, ac, depth[a], 0f, 0f, flow[a]);
            }
            else
            {
                if (!u1) (a, b, c) = (i1, i2, i0);
                else if (!u2) (a, b, c) = (i2, i0, i1);
                // a is out, b and c are under: a four-sided piece, two triangles.
                Vector3 ab = Cross(b, a), ac = Cross(c, a);
                var w = (flow[b] + flow[c]) * 0.5f;
                Add(ab, world[b], world[c], 0f, depth[b], depth[c], w);
                Add(ab, world[c], ac, 0f, depth[c], 0f, w);
            }
            wetNow[t / 3] = Area(first);
        }
    }

    // The area of the pieces from one on.
    float Area(int first)
    {
        float area = 0f;
        for (int i = first; i < pieces.Count; i++) area += Vector3.Cross(pieces[i].b - pieces[i].a, pieces[i].c - pieces[i].a).magnitude * 0.5f;
        return area;
    }

    // Where the edge from an under corner to an out one crosses the surface.
    Vector3 Cross(int under, int out_)
    {
        float t = depth[under] / (depth[under] - depth[out_]);
        return Vector3.Lerp(world[under], world[out_], t);
    }

    void Add(Vector3 a, Vector3 b, Vector3 c, float da, float db, float dc, Vector3 water) =>
        pieces.Add(new Piece { a = a, b = b, c = c, da = Mathf.Max(da, 0f), db = Mathf.Max(db, 0f), dc = Mathf.Max(dc, 0f), water = water });

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.6f);
        foreach (var p in pieces)
        {
            Gizmos.DrawLine(p.a, p.b);
            Gizmos.DrawLine(p.b, p.c);
            Gizmos.DrawLine(p.c, p.a);
        }
    }
}

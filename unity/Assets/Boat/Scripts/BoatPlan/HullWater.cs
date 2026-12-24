using System.Collections.Generic;
using UnityEngine;

// A hull in the water as plain C# (T14): the per-triangle model from Jacques Kerner's "Water interaction model for boats
// in video games" (2015), docs/design/IDEAS.md. Every physics step each triangle of a simple closed hull shell is cut at the
// water's surface (IWaterSurface, the hull's water contract, R29, under each corner), and each piece under water gets:
//   - hydrostatic pressure on its face (buoyancy; it also rights or tips the boat), pushing at the piece's centre of pressure
//     (B274: pushed at its middle, a hull lying still in still water was turned by its own buoyancy),
//   - viscous drag along its face (skin friction, ITTC 1957 from the Reynolds number along the hull),
//   - pressure drag against its face as it moves through the water (and suction behind it): Kerner's C_PD1, C_PD2,
//     f_P and C_SD1, C_SD2, f_S, scaled so a face square-on feels about a flat plate's push and a fine one very little,
//   - eddies off it as the hull turns (B284): the part of the piece's motion square to its face that comes from the turning
//     alone, v_r, pushed against as rho A eddy |v_r| v_r, so a hull's rolling dies in the water and not by a fixed damping,
//   - breaking crests (B286): where the water it floats on knows them (IBreakingWater), the water under each station surges with
//     the crest, the water's Surge of its speed times how hard it breaks at that side's gunwale, fading with depth,
//   - slamming: a face that goes under fast (a hull coming down off a crest) is stopped hard, the harder the faster
//     its wetted area grows, up to the push that stops its share of the boat in one step, never past slamMost weights,
//   - the drag and the eddies of each piece together never past the push that stops its share of the boat (its wetted
//     area's share of her mass) against the water in one step (B332: quadratic in the speed with no cap, a fast roll or
//     a yank pushed a face back past still, faster each step, until NaN: the canoe thrown at 10^14 N),
//   - and along its length the wave-making drag, climbing steeply near the hull speed (a Froude number of 0.4), never past
//     the push that stops her along in one step.
// Velocities are against the water's own orbit in the waves. It pushes an IBody whose transform is the hull's own:
// in the game Hull (the component) hands it the hull's mesh, its tuning (HullWaterParameters, validated as it is set), the sea and
// its Rigidbody, its own or a lashed craft's.
public sealed class HullWater
{
    public const float WaterDensity = 1025f, Gravity = 9.81f, Viscosity = 1.0e-6f;

    HullWaterParameters tuning = HullWaterParameters.Default;

    public HullWaterParameters Parameters
    {
        get => tuning;
        set => tuning = value.Validated();
    }

    public float slips { get => tuning.slips; set { var t = tuning; t.slips = value; Parameters = t; } }
    public float slipsAcross { get => tuning.slipsAcross; set { var t = tuning; t.slipsAcross = value; Parameters = t; } }
    public float pressureLinear { get => tuning.pressureLinear; set { var t = tuning; t.pressureLinear = value; Parameters = t; } }
    public float pressureQuadratic { get => tuning.pressureQuadratic; set { var t = tuning; t.pressureQuadratic = value; Parameters = t; } }
    public float pressureFalloff { get => tuning.pressureFalloff; set { var t = tuning; t.pressureFalloff = value; Parameters = t; } }
    public float suctionLinear { get => tuning.suctionLinear; set { var t = tuning; t.suctionLinear = value; Parameters = t; } }
    public float suctionQuadratic { get => tuning.suctionQuadratic; set { var t = tuning; t.suctionQuadratic = value; Parameters = t; } }
    public float suctionFalloff { get => tuning.suctionFalloff; set { var t = tuning; t.suctionFalloff = value; Parameters = t; } }
    public float eddy { get => tuning.eddy; set { var t = tuning; t.eddy = value; Parameters = t; } }
    public float slamAt { get => tuning.slamAt; set { var t = tuning; t.slamAt = value; Parameters = t; } }
    public float slamPower { get => tuning.slamPower; set { var t = tuning; t.slamPower = value; Parameters = t; } }
    public float slamMost { get => tuning.slamMost; set { var t = tuning; t.slamMost = value; Parameters = t; } }
    public float waterlineLength { get => tuning.waterlineLength; set { var t = tuning; t.waterlineLength = value; Parameters = t; } }
    public float waveDragAtHullSpeed { get => tuning.waveDragAtHullSpeed; set { var t = tuning; t.waveDragAtHullSpeed = value; Parameters = t; } }
    public float referenceSpeed { get => tuning.referenceSpeed; set { var t = tuning; t.referenceSpeed = value; Parameters = t; } }
    public float dragMass { get => tuning.dragMass; set { var t = tuning; t.dragMass = value; Parameters = t; } }
    public float planingDrag { get => tuning.planingDrag; set { var t = tuning; t.planingDrag = value; Parameters = t; } }
    public float speedWall { get => tuning.speedWall; set { var t = tuning; t.speedWall = value; Parameters = t; } }
    public const float WallSteepness = 24f;
    public const float Swiftness = 2f;

    public float Submerged { get; private set; }
    public float WettedArea { get; private set; }
    public float Volume { get; private set; }
    public Vector3 WaterVelocity { get; private set; }
    public Vector3 SteadyFlow { get; private set; }
    public Vector3 Force { get; private set; }
    public Vector3 Torque { get; private set; }
    public float Slam { get; private set; }
    public readonly Vector3[] TorqueByKind = new Vector3[4];
    public enum Kind { Held, Viscous, Pressure, Suction, Eddy, Slam, WaveDrag }
    public readonly Vector3[] ForceByKind = new Vector3[7];

    public bool Loaded => local != null;
    public Vector3 CrestVelocity { get; private set; }
    public bool Breaking { get; private set; }
    public float Reach => breakers != null ? breakers.Reach : BreakingWater.Reach;
    public float Inflow => breakers != null ? breakers.Inflow : BreakingWater.Inflow;
    public float Square => breakers != null ? breakers.Square : BreakingWater.Square;
    public float BreakingOf(int vertex) => breaking != null && vertex < breaking.Length ? breaking[vertex] : 0f;
    public float BreakingAt(Vector3 at) => Breaking && breakers != null ? breakers.BreakingAt(at) : 0f;
    public float DepthOf(int vertex) => depth != null && vertex < depth.Length ? depth[vertex] : -1f;
    public Vector3 CornerOf(int vertex) => world[vertex];

    public struct Piece
    {
        public Vector3 a, b, c;
        public float da, db, dc;
        public Vector3 water;
    }

    public int PieceCount => pieces.Count;
    public Piece PieceAt(int i) => pieces[i];

    Vector3[] local;
    int[] tris;
    Vector3[] world;
    float[] depth;
    Vector3[] flow;
    float[] breaking;
    Vector3[] edgesAt;
    float[] edgesBreaking;
    IBreakingWater breakers;
    float totalArea, length;
    float[] wetNow, wetBefore;
    Vector3[] wentBefore;
    readonly List<Piece> pieces = new();

    public void Load(Vector3[] vertices, int[] triangles, float shapeLength)
    {
        local = vertices;
        tris = triangles;
        world = new Vector3[local.Length];
        depth = new float[local.Length];
        flow = new Vector3[local.Length];
        breaking = new float[local.Length];
        wetNow = new float[tris.Length / 3];
        wetBefore = new float[tris.Length / 3];
        wentBefore = new Vector3[tris.Length / 3];
        totalArea = 0f;
        float volume = 0f;
        for (int i = 0; i < tris.Length; i += 3)
        {
            Vector3 a = local[tris[i]], b = local[tris[i + 1]], c = local[tris[i + 2]];
            totalArea += Vector3.Cross(b - a, c - a).magnitude * 0.5f;
            volume += Vector3.Dot(a, Vector3.Cross(b, c)) / 6f;
        }
        Volume = volume;
        length = shapeLength;
    }

    public float Afloat(float mass)
    {
        float low = float.MaxValue, high = float.MinValue;
        foreach (var v in local)
        {
            low = Mathf.Min(low, v.y);
            high = Mathf.Max(high, v.y);
        }
        float under = -high, over = -low;
        for (int i = 0; i < 40; i++)
        {
            float mid = (under + over) * 0.5f;
            if (StillBuoyancy(mid) > mass * Gravity) under = mid;
            else over = mid;
        }
        return (under + over) * 0.5f;
    }

    float StillBuoyancy(float height)
    {
        for (int i = 0; i < local.Length; i++)
        {
            world[i] = local[i] + Vector3.up * height;
            depth[i] = -world[i].y;
            flow[i] = Vector3.zero;
        }
        Cut();
        float lift = 0f;
        foreach (var p in pieces)
        {
            Vector3 n = Vector3.Cross(p.b - p.a, p.c - p.a);
            float area = n.magnitude * 0.5f;
            if (area < 1e-6f) continue;
            lift -= WaterDensity * Gravity * (p.da + p.db + p.dc) / 3f * n.y * 0.5f;
        }
        pieces.Clear();
        return lift;
    }

    public int Capped { get; private set; }

    struct Moment
    {
        public Vector3 centre;
        public float friction, wetAll, mass, dt;
    }

    struct Drags
    {
        public Vector3 swirled, rubbed, pushed, pulled;
        public Vector3 Sum => Vector3.zero + swirled + rubbed + pushed + pulled;
    }

    public void Step(IBody body, IWaterSurface sea, bool ownBody, float dt)
    {
        Capped = 0;
        AskTheSea(body, sea);
        Cut();

        var now = new Moment { centre = body.WorldCenterOfMass, friction = Friction(body.Velocity.magnitude), wetAll = Area(0), mass = body.Mass, dt = dt };
        for (int k = 0; k < TorqueByKind.Length; k++) TorqueByKind[k] = Vector3.zero;
        for (int k = 0; k < ForceByKind.Length; k++) ForceByKind[k] = Vector3.zero;
        Vector3 forceSum = Vector3.zero, torqueSum = Vector3.zero, waterSum = Vector3.zero;
        float wet = 0f;
        foreach (var p in pieces)
        {
            Vector3 n = Vector3.Cross(p.b - p.a, p.c - p.a);
            float area = n.magnitude * 0.5f;
            if (area < 1e-6f) continue;
            n /= area * 2f;
            wet += area;
            waterSum += p.water * area;
            Push(body, p, n, area, now, ref forceSum, ref torqueSum);
        }
        forceSum += Slamming(body, now.centre, dt);
        WaveDrag(body, ownBody, dt);
        Force = forceSum;
        Torque = torqueSum;
        WettedArea = wet;
        Submerged = totalArea > 0f ? wet / totalArea : 0f;
        WaterVelocity = wet > 0f ? waterSum / wet : Vector3.zero;
    }

    void AskTheSea(IBody body, IWaterSurface sea)
    {
        var m = body.LocalToWorld;
        for (int i = 0; i < local.Length; i++) world[i] = m.MultiplyPoint3x4(local[i]);
        sea.SampleMany(world, local.Length, depth, flow);
        SteadyFlow = sea is ISteadyWater steady ? steady.SteadyFlow(body.WorldCenterOfMass) : Vector3.zero;
        for (int i = 0; i < local.Length; i++) depth[i] -= world[i].y;
        Surge(sea);
    }

    float Friction(float speed)
    {
        float reynolds = Mathf.Max(speed * length / Viscosity, 1e3f);
        float lg = Mathf.Log10(reynolds) - 2f;
        return 0.075f / (lg * lg);
    }

    void Push(IBody body, in Piece p, Vector3 n, float area, in Moment now, ref Vector3 forceSum, ref Vector3 torqueSum)
    {
        Vector3 at = (p.a + p.b + p.c) / 3f, arm = at - now.centre;
        Vector3 held = Hold(body, p, n, area, at, now.centre, out var heldTurn);
        Vector3 pointVelocity = body.GetPointVelocity(at);
        var drags = new Drags();
        Swirl(body, pointVelocity, n, area, arm, ref drags);
        Rub(body, pointVelocity - p.water, n, area, arm, now, ref drags);
        Vector3 force = drags.Sum;
        float stops = now.wetAll > 0f ? now.mass * area / now.wetAll * (pointVelocity - p.water).magnitude / now.dt : 0f;
        float kept = 1f;
        if (force.sqrMagnitude > stops * stops)
        {
            kept = stops / force.magnitude;
            force *= kept;
            Capped++;
        }
        ForceByKind[(int)Kind.Eddy] += drags.swirled * kept;
        ForceByKind[(int)Kind.Viscous] += drags.rubbed * kept;
        ForceByKind[(int)Kind.Pressure] += drags.pushed * kept;
        ForceByKind[(int)Kind.Suction] += drags.pulled * kept;
        body.AddForceAtPosition(force, at);
        forceSum += held + force;
        torqueSum += heldTurn + Vector3.Cross(arm, force);
    }

    Vector3 Hold(IBody body, in Piece p, Vector3 n, float area, Vector3 at, Vector3 centre, out Vector3 turn)
    {
        float d = (p.da + p.db + p.dc) / 3f, deep = p.da + p.db + p.dc;
        Vector3 held = -WaterDensity * Gravity * d * area * n;
        Vector3 pressed = deep > 1e-6f ? (p.a * p.da + p.b * p.db + p.c * p.dc + (p.a + p.b + p.c) * deep) / (4f * deep) : at;
        turn = Vector3.Cross(pressed - centre, held);
        TorqueByKind[0] += turn;
        ForceByKind[(int)Kind.Held] += held;
        body.AddForceAtPosition(held, pressed);
        return held;
    }

    void Swirl(IBody body, Vector3 pointVelocity, Vector3 n, float area, Vector3 arm, ref Drags drags)
    {
        if (tuning.eddy <= 0f) return;
        float vr = Vector3.Dot(pointVelocity - body.Velocity, n);
        drags.swirled = -WaterDensity * tuning.eddy * area * Mathf.Abs(vr) * vr * n;
        TorqueByKind[2] += Vector3.Cross(arm, drags.swirled);
    }

    void Rub(IBody body, Vector3 v, Vector3 n, float area, Vector3 arm, in Moment now, ref Drags drags)
    {
        float vm = v.magnitude;
        if (!(vm > 1e-4f)) return;
        Vector3 vt = v - Vector3.Dot(v, n) * n;
        Vector3 viscous = -0.5f * WaterDensity * now.friction * area * vt.magnitude * vt;
        drags.rubbed = viscous;
        TorqueByKind[1] += Vector3.Cross(arm, viscous);

        float cos = Vector3.Dot(v / vm, n);
        float r = vm / tuning.referenceSpeed;
        float slide = Slide(body, v, vm);
        if (cos > 0f)
        {
            Vector3 push = -(tuning.pressureLinear * r + tuning.pressureQuadratic * r * r) * slide * area * Mathf.Pow(cos, tuning.pressureFalloff) * n;
            drags.pushed = push;
            TorqueByKind[2] += Vector3.Cross(arm, push);
        }
        else
        {
            Vector3 pull = (tuning.suctionLinear * r + tuning.suctionQuadratic * r * r) * slide * area * Mathf.Pow(-cos, tuning.suctionFalloff) * n;
            drags.pulled = pull;
            TorqueByKind[3] += Vector3.Cross(arm, pull);
        }
    }

    float Slide(IBody body, Vector3 v, float vm)
    {
        if (tuning.slipsAcross < 0f) return tuning.slips;
        float across = Vector3.Dot(v, body.TransformDirection(Vector3.right)) / vm;
        return tuning.slips + (tuning.slipsAcross - tuning.slips) * across * across;
    }

    void Surge(IWaterSurface sea)
    {
        breakers = sea as IBreakingWater;
        int ring = HullPlan.HalfSection * 2 + 1, stations = HullPlan.Stations;
        Breaking = breakers != null && breakers.Breaks && local.Length >= (stations + 1) * ring;
        if (!Breaking)
        {
            CrestVelocity = Vector3.zero;
            return;
        }
        CrestVelocity = breakers.CrestVelocity;
        int edges = GunwaleCount;
        if (edgesAt == null || edgesAt.Length != edges)
        {
            edgesAt = new Vector3[edges];
            edgesBreaking = new float[edges];
        }
        Gunwale(world, edgesAt);
        breakers.BreakingMany(edgesAt, edges, edgesBreaking);
        for (int s = 0; s <= stations; s++)
        {
            int port = s * ring, starboard = port + ring - 1;
            float bp = edgesBreaking[s * 2], bs = edgesBreaking[s * 2 + 1];
            breaking[port] = bp;
            breaking[starboard] = bs;
            if (bp <= 0f && bs <= 0f) continue;
            for (int j = 0; j < ring; j++)
            {
                int i = port + j;
                if (depth[i] <= 0f) continue;
                float b = j < HullPlan.HalfSection ? bp : j > HullPlan.HalfSection ? bs : Mathf.Max(bp, bs);
                flow[i] += CrestVelocity * BreakingWater.SurgeShare(b, depth[i], breakers.Surge);
            }
        }
    }

    public int CornerCount => local != null ? local.Length : 0;

    public void Corners(Matrix4x4 m, Vector3[] into)
    {
        for (int i = 0; i < local.Length; i++) into[i] = m.MultiplyPoint3x4(local[i]);
    }

    public int GunwaleCount => local != null && local.Length >= (HullPlan.Stations + 1) * (HullPlan.HalfSection * 2 + 1) ? (HullPlan.Stations + 1) * 2 : 0;

    public void Gunwale(Vector3[] corners, Vector3[] into)
    {
        int ring = HullPlan.HalfSection * 2 + 1;
        for (int s = 0; s <= HullPlan.Stations; s++)
        {
            into[s * 2] = corners[s * ring];
            into[s * 2 + 1] = corners[s * ring + ring - 1];
        }
    }

    Vector3 Slamming(IBody body, Vector3 centre, float dt)
    {
        float mass = tuning.dragMass > 0f ? tuning.dragMass : body.Mass;
        Vector3 sum = Vector3.zero;
        for (int t = 0; t < wetNow.Length; t++)
        {
            float wet = wetNow[t], before = wetBefore[t];
            if (wet == 0f)
            {
                wetBefore[t] = 0f;
                wentBefore[t] = Vector3.zero;
                continue;
            }
            int i0 = tris[t * 3], i1 = tris[t * 3 + 1], i2 = tris[t * 3 + 2];
            Vector3 at = (world[i0] + world[i1] + world[i2]) / 3f;
            Vector3 v = body.GetPointVelocity(at) - (flow[i0] + flow[i1] + flow[i2]) / 3f;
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
            if (cos <= 0f) continue;
            float growing = (wet * vm - before * went.magnitude) / (whole * dt);
            if (growing <= 0f) continue;
            float share = Mathf.Pow(Mathf.Clamp01(growing / tuning.slamAt), tuning.slamPower);
            Vector3 force = -n * (share * cos * mass * vm * (2f * wet / totalArea) / dt);
            body.AddForceAtPosition(force, at);
            sum += force;
        }
        float most = mass * Gravity * tuning.slamMost;
        if (sum.magnitude > most)
        {
            body.AddForce(sum * (most / sum.magnitude - 1f));
            sum *= most / sum.magnitude;
        }
        Slam = sum.magnitude;
        ForceByKind[(int)Kind.Slam] = sum;
        return sum;
    }

    void WaveDrag(IBody body, bool ownBody, float dt)
    {
        if (tuning.waterlineLength <= 0f || Submerged <= 0f) return;
        Vector3 fwd = body.Forward;
        Vector3 v = body.Velocity - WaterVelocity;
        float along = Vector3.Dot(v, fwd);
        float fn = Mathf.Abs(along) / Swiftness / Mathf.Sqrt(Gravity * tuning.waterlineLength);
        float x = fn / 0.4f;
        float share = tuning.waveDragAtHullSpeed * x * x * x * x * (x > 1f ? x : 1f);
        if (tuning.planingDrag > 0f) share = Mathf.Min(share, tuning.planingDrag);
        if (tuning.speedWall > 0f) share += tuning.speedWall * Mathf.Pow(x, WallSteepness);
        float drag = Mathf.Min((tuning.dragMass > 0f ? tuning.dragMass : body.Mass) * Gravity * share, body.Mass * Mathf.Abs(along) / dt);
        ForceByKind[(int)Kind.WaveDrag] = -Mathf.Sign(along) * drag * fwd;
        if (ownBody) body.AddForce(-Mathf.Sign(along) * drag * fwd);
        else body.AddForceAtPosition(-Mathf.Sign(along) * drag * fwd, body.Position);
    }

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
            int a = i0, b = i1, c = i2;
            if (under == 1)
            {
                if (u1) (a, b, c) = (i1, i2, i0);
                else if (u2) (a, b, c) = (i2, i0, i1);
                Vector3 ab = Cross(a, b), ac = Cross(a, c);
                Add(world[a], ab, ac, depth[a], 0f, 0f, flow[a]);
            }
            else
            {
                if (!u1) (a, b, c) = (i1, i2, i0);
                else if (!u2) (a, b, c) = (i2, i0, i1);
                Vector3 ab = Cross(b, a), ac = Cross(c, a);
                var w = (flow[b] + flow[c]) * 0.5f;
                Add(ab, world[b], world[c], 0f, depth[b], depth[c], w);
                Add(ab, world[c], ac, 0f, depth[c], 0f, w);
            }
            wetNow[t / 3] = Area(first);
        }
    }

    float Area(int first)
    {
        float area = 0f;
        for (int i = first; i < pieces.Count; i++) area += Vector3.Cross(pieces[i].b - pieces[i].a, pieces[i].c - pieces[i].a).magnitude * 0.5f;
        return area;
    }

    Vector3 Cross(int under, int out_)
    {
        float t = depth[under] / (depth[under] - depth[out_]);
        return Vector3.Lerp(world[under], world[out_], t);
    }

    void Add(Vector3 a, Vector3 b, Vector3 c, float da, float db, float dc, Vector3 water) =>
        pieces.Add(new Piece { a = a, b = b, c = c, da = Mathf.Max(da, 0f), db = Mathf.Max(db, 0f), dc = Mathf.Max(dc, 0f), water = water });
}

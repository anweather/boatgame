using System.Collections.Generic;
using UnityEngine;

// A boat from its design (BoatDesign): its hull in the water (Hull), the water in it (Bilge), its
// oars, rudder and sail, and what its crew asks of them. The crew are sailors aboard (Sailor), each
// with two hands on its handles (Handle, D7): the tiller, an oar a side, the sheet, the halyard, a
// bucket. The test's helm keys (Helm) can drive it too. The boat turns all of it into forces every
// physics step. Online the host will run this (D1) and each player sends what their hands do.
//
// Boats can be lashed together with spars (Lash, Beam): two canoes become a catamaran. The one lashed
// on keeps its hull, sail, oars and crew, and pushes the first one's rigidbody; the beams between them
// carry the load and can snap, setting it free again. A mast carries its sail's push and can break too
// (a gale with the sail full); a spare spar stepped in its place is a new mast.
[RequireComponent(typeof(Hull))]
public class Boat : MonoBehaviour
{
    public BoatDesign design = BoatDesign.Canoe;
    public Material hullMaterial, sailMaterial, trimMaterial, waterMaterial, maskMaterial;

    [Header("At the helm")]
    [Tooltip("Rowing: -1 back water .. 1 full ahead.")]
    [Range(-1f, 1f)] public float row;
    [Tooltip("The motor, if it has one: -1 full astern .. 1 full ahead.")]
    [Range(-1f, 1f)] public float throttle;
    [Tooltip("Steering: -1 to port .. 1 to starboard (the rudder, and the oars when rowing).")]
    [Range(-1f, 1f)] public float steer;
    [Tooltip("How many of the crew are bailing.")]
    public int bailing;

    public Sail Sail { get; private set; }
    public Oars Oars { get; private set; }
    public Motor Motor { get; private set; }
    public Anchor Anchor { get; private set; }

    /// <summary>Put by: not in the world (unseen, untouched, held still) until it is wanted, as a raft not yet built is.</summary>
    public bool Stowed { get; private set; }
    readonly List<Renderer> hidden = new();
    readonly List<Collider> unsolid = new();

    public void Stow(bool stow)
    {
        if (stow == Stowed) return;
        Stowed = stow;
        if (stow)
        {
            hidden.Clear();
            unsolid.Clear();
            foreach (var r in GetComponentsInChildren<Renderer>(true)) if (r.enabled) { r.enabled = false; hidden.Add(r); }
            foreach (var c in GetComponentsInChildren<Collider>(true)) if (c.enabled) { c.enabled = false; unsolid.Add(c); }
            if (Body != null) Body.isKinematic = true;
            return;
        }
        foreach (var r in hidden) if (r != null) r.enabled = true;
        foreach (var c in unsolid) if (c != null) c.enabled = true;
        if (Body != null && !remote)
        {
            Body.isKinematic = false;
            Body.linearVelocity = Vector3.zero;
            Body.angularVelocity = Vector3.zero;
        }
    }

    /// <summary>How long the hull has been wholly out of the water now (s; 0 afloat), the longest such flight, and all of them together.</summary>
    public float Flying { get; private set; }
    public float LongestFlight { get; private set; }
    public float TimeFlying { get; private set; }
    /// <summary>How hard the water is stopping the craft now, in its own weights (a landing off a crest: 1 and up is felt), and the hardest yet.</summary>
    public float Slam { get; private set; }
    public float HardestSlam { get; private set; }
    public Rudder Rudder { get; private set; }
    public Bilge Bilge { get; private set; }
    public Hull Hull { get; private set; }
    public Rigidbody Body { get; private set; }

    [Header("Strength")]
    [Tooltip("The most bending a lashed beam takes (N m).")]
    public float beamStrength = 800f;

    /// <summary>The boat this one is lashed to and moves with, or null.</summary>
    public Boat LashedTo { get; private set; }
    /// <summary>The boat the whole lashed-up craft moves as: this one, or the one it's lashed to.</summary>
    public Boat Root => LashedTo != null ? LashedTo : this;
    /// <summary>On the root: the boats lashed to it, and the beams holding them.</summary>
    public readonly List<Boat> Lashed = new();
    public readonly List<Beam> Beams = new();

    /// <summary>This boat and every boat lashed to it (call on the root).</summary>
    public IEnumerable<Boat> Craft
    {
        get
        {
            yield return this;
            foreach (var b in Lashed) yield return b;
        }
    }

    public bool MastBroken { get; private set; }
    public const float WovenSailShare = 1.5f;
    public SailCloth Cloth { get; private set; }
    public float ClothArea => Cloth == SailCloth.Woven ? design.sailArea * WovenSailShare : design.sailArea;
    /// <summary>How hard the mast is working: its sail's bending over its strength (1 breaks it).</summary>
    public float MastStrain { get; private set; }

    /// <summary>Something that just happened to the boat (a beam snapped), and when, for the crew.</summary>
    public string News { get; private set; }
    public float NewsAt { get; private set; } = -100f;

    /// <summary>The sailors aboard.</summary>
    public readonly List<ICrew> Crew = new();
    public readonly List<Loose> Cargo = new();
    [Tooltip("A copy of a boat another machine runs (Net/NetBoat): it is moved and shown, and feels no water here.")]
    [System.NonSerialized] public bool remote;

    /// <summary>What hands can take hold of.</summary>
    public readonly List<Handle> Handles = new();

    const int SailAcross = 14, SailUp = 12;
    Mesh sailMesh;
    Vector3[] sailPoints;
    Transform yardVisual;
    float yardAhead = 1f;
    float sailFill, sailShiver; // how full the wind has it (signed: + to starboard), and how much it is shivering
    Transform sailVisual, boomVisual, pennant, bilgeVisual, tillerVisual, rig;
    Vector3 pennantWay = Vector3.back;
    public const float PennantHangs = 80f, PennantLimpBelow = 0.2f, PennantStreamsFrom = 2f;
    float mastLoad;
    Vector3 dryCentre, dryInertia;
    Quaternion dryInertiaRotation;
    readonly Dictionary<Boat, Vector3> lastPointVelocity = new();
    readonly Transform[] oarVisual = new Transform[2];
    LineRenderer sheetLine, otherSheet, anchorLine, painterLine;
    Handle painter;
    Vector3 painterCleat, painterRest;

    /// <summary>The post on the dock this boat's painter is made fast to (none: free), and the line's length (m). B03.</summary>
    public Bollard TiedTo { get; private set; }
    public float TieLength { get; private set; }
    /// <summary>Where the painter is made fast aboard (local), and how far from a post it reaches.</summary>
    public Vector3 PainterCleat => painterCleat;
    public const float PainterReach = 6f;

    /// <summary>Makes the boat fast to a post on a line of this length, or (none) casts it off. On a crew member's
    /// machine it asks the host (Net/NetBoat).</summary>
    public void MakeFast(Bollard post, float length)
    {
        if (remote)
        {
            if (TryGetComponent(out NetBoat net)) net.AskMoor(post != null ? post.Index : -1, length);
            return;
        }
        ShowTie(post, length);
    }

    /// <summary>The tie as it is (the host's, or as the host has it on a copy).</summary>
    public void ShowTie(Bollard post, float length)
    {
        TiedTo = post;
        TieLength = post != null ? Mathf.Clamp(length, 1f, PainterReach) : 0f;
    }

    // Tied: the painter pulls the bow toward its post when it is taut, as a short anchor line that never drags.
    void Moor()
    {
        if (TiedTo == null) return;
        var at = transform.TransformPoint(painterCleat);
        var to = TiedTo.Top - at;
        float far = to.magnitude;
        if (far <= TieLength || far < 1e-3f) return;
        var along = to / far;
        float k = Body.mass * 6f, c = Body.mass * 3.5f;
        float pull = Mathf.Max(0f, k * (far - TieLength) - c * Vector3.Dot(Body.GetPointVelocity(at), along));
        Body.AddForceAtPosition(along * pull, at);
    }

    // The painter's line from the bow to its post; its coil at the bow (or in a hand).
    void ShowPainter()
    {
        if (painterLine == null) return;
        bool tied = TiedTo != null;
        painterLine.enabled = tied;
        if (!tied) return;
        var from = transform.TransformPoint(painterCleat);
        var to = TiedTo.Top;
        float slack = Mathf.Max(0f, TieLength - (to - from).magnitude);
        for (int i = 0; i < 6; i++)
        {
            float f = i / 5f;
            painterLine.SetPosition(i, Vector3.Lerp(from, to, f) + Vector3.down * (Mathf.Sin(f * Mathf.PI) * Mathf.Min(slack * 0.4f, 1.5f)));
        }
    }
    UnityBody forces;
    System.Func<Vector3, float> seaHeightAt;
    Transform anchorStone;
    Vector3 anchorRest;
    Handle sheetHandle;
    float waterlineLocal;

    void Awake()
    {
        Body = GetComponent<Rigidbody>();
        forces = new UnityBody(Body, transform);
        seaHeightAt = at => Sea.Instance.HeightAt(at);
        Hull = GetComponent<Hull>();
        Build();
        // Put in the water a little high, so it settles down onto its waterline rather than up to it.
        transform.position += Vector3.up * design.depth * 0.4f;
    }

    /// <summary>Everything from the design again: hull, weight, oars, rudder, sail and their look.</summary>
    public void Build()
    {
        var shape = HullShape.Build(design);
        Hull.SetShape(shape);
        Hull.waterlineLength = design.length * (design.endSharpness > 0f ? 0.9f : 1f);

        if (!TryGetComponent(out MeshCollider collider)) collider = gameObject.AddComponent<MeshCollider>();
        collider.sharedMesh = HullShape.Collider(design);
        collider.convex = true;
        SetUpBody();
        Hull.dragMass = design.mass;
        Hull.planingDrag = design.planingDrag;
        Hull.slips = design.slips;
        waterlineLocal = -design.depth * 0.5f;
        Bilge = new Bilge(design, Hull.Water);
        MastBroken = false;

        Sail = new Sail(design);
        Sail.area = ClothArea;
        Oars = new Oars(design);
        Motor = new Motor(design);
        Anchor = new Anchor();
        Rudder = new Rudder(design);
        BuildLook(shape);
    }

    // The body on its own: its weight, inertia from the hull's shape, the centre of mass where the design puts it.
    void SetUpBody()
    {
        // (Measured as a free body: one held still, as Netcode's rigidbody holds it until a session
        // spawns it, has no inertia of its own to read.)
        bool held = Body.isKinematic;
        Body.isKinematic = false;
        Body.mass = design.mass;
        Body.linearDamping = 0.01f;
        Body.angularDamping = 0.05f;
        Body.interpolation = RigidbodyInterpolation.Interpolate;
        Body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        Body.ResetInertiaTensor();
        Body.centerOfMass = new Vector3(0f, -design.depth + design.centreOfMassHeight, 0f);
        dryCentre = Body.centerOfMass;
        dryInertia = Body.inertiaTensor;
        dryInertiaRotation = Body.inertiaTensorRotation;
        Body.isKinematic = held;
    }

    void FixedUpdate()
    {
        using var cost = Cost.Of("Boat.FixedUpdate");
        var sea = Sea.Instance;
        if (sea == null) return;
        float dt = GameClock.PhysicsStep;
        if (Stowed)
        {
            if (!Body.isKinematic) Body.isKinematic = true;
            return;
        }
        if (remote) return;
        if (LashedTo == null)
        {
            Weigh();
            Strain(dt);
        }

        // Steering: the rudder follows the helm (a tiller swings back to the middle when let go), and
        // when rowing, one side pulls harder than the other.
        // The crew's hands: whoever holds the tiller steers; each hand on an oar is one rower of that
        // side's; each bucket is a bailer.
        float tiller = 0f, lever = 0f, portHands = 0f, starboardHands = 0f;
        int buckets = 0;
        float anchoring = 0f;
        foreach (var s in Crew)
        {
            anchoring += s.Anchoring;
            if (s.HasTiller) { tiller = s.Steer; lever = s.Throttle; }
            portHands += s.OarPort;
            starboardHands += s.OarStarboard;
            if (s.Bailing) buckets++;
        }
        float perSide = Mathf.Max(1f, design.rowers * 0.5f);

        Rudder.angle = Mathf.MoveTowards(Rudder.angle, Mathf.Clamp(steer + tiller, -1f, 1f) * 35f, 90f * dt);
        Oars.port = Mathf.Clamp(row + steer * 0.6f + portHands / perSide, -1f, 1f);
        Oars.starboard = Mathf.Clamp(row - steer * 0.6f + starboardHands / perSide, -1f, 1f);
        if (Mathf.Abs(row) < 0.01f && Mathf.Abs(steer) > 0.01f && Body.linearVelocity.magnitude < 0.6f)
        {
            // Dead in the water: turn by paddling one side forward and the other back.
            Oars.port = steer * 0.7f;
            Oars.starboard = -steer * 0.7f;
        }

        // (The speed it had before it touched the ground, for Touch.)
        if (GameClock.Time - touchedAt > 0.1f)
        {
            var free = Body.linearVelocity;
            free.y = 0f;
            freeSpeed = free.magnitude;
        }
        // Thrown clear of the water (off a crest, at speed): how long for.
        bool clear = true;
        foreach (var b in Craft) clear &= b.Hull.Submerged <= 0.0005f;
        Flying = clear ? Flying + dt : 0f;
        if (clear) TimeFlying += dt;
        LongestFlight = Mathf.Max(LongestFlight, Flying);
        float slam = 0f;
        foreach (var b in Craft) slam += b.Hull.Slam;
        Slam = slam / (Body.mass * 9.81f);
        HardestSlam = Mathf.Max(HardestSlam, Slam);

        Bilge.bailers = bailing + buckets;
        Bilge.Step(forces, Hull.Water, dt);
        Oars.Apply(forces, waterlineLocal, dt);
        Rudder.Apply(forces, Hull.WaterVelocity);
        if (islands == null) islands = FindFirstObjectByType<Islands>();
        Anchor.Step(forces, Mathf.Clamp(anchoring, -1f, 1f), xz => islands != null ? islands.HeightAt(xz) : -1000f, dt);
        Moor();
        if (TiedTo != null) Body.AddTorque(Berth.Upright(transform.up, Body.angularVelocity, dt), ForceMode.VelocityChange);
        Motor.throttle = Mathf.Clamp(throttle + lever, -1f, 1f);
        Motor.Apply(forces, seaHeightAt, Rudder.angle);
        // With nobody aboard the sail spills its wind, as a sheet let fly does: it stays up and luffs, and the
        // boat does not sail away from whoever went over the side (B04). (Any of a lashed craft's hulls will do.)
        bool manned = false;
        foreach (var b in Root.Craft) manned |= b.Crew.Count > 0;
        Sail.Spilled = !manned;
        Sail.Apply(forces, sea.WindAt(transform.position), dt);

        // The mast bends with its sail's push; past its strength it breaks.
        float bending = MastBroken ? 0f : Sail.Force.magnitude * design.MastArm;
        mastLoad = Mathf.Lerp(mastLoad, bending, Mathf.Clamp01(dt / 0.4f));
        MastStrain = design.MastStrength > 0f ? mastLoad / design.MastStrength : 0f;
        if (!MastBroken && MastStrain >= 1f) BreakMast();
    }

    // The craft's weight and balance: every hull's own, the water in each, the beams. A lone boat's
    // inertia is its hull's, grown with the water in it; lashed hulls add theirs, out where they sit.
    /// <summary>A crew member's weight (kg), and how high its middle is over the deck (m): B27. Aboard, the crew
    /// crouch and kneel (their eyes a metre over the deck: Sailor.eyeHeight), so their middle is about half that,
    /// not a standing person's 0.9 (with that, a crewed dugout canoe went over in a moderate breeze).</summary>
    public const float CrewMass = 75f, CrewHigh = 0.55f;

    // The hull's own weight: its design's mass counts one of its crew in, as a lump at the middle; that one
    // is taken out and every crew member aboard weighed where it stands (B27), so an empty boat is lighter
    // and one with one aboard is what it was. (A float with no oars, sail or motor carries no crew.)
    float HullMass => design.rowers > 0 || design.sailArea > 0f || design.motorPush > 0f ? Mathf.Max(design.mass - CrewMass, design.mass * 0.5f) : design.mass;

    void Weigh()
    {
        float dry = 0f, wet = 0f;
        Vector3 dryMoment = Vector3.zero, wetMoment = Vector3.zero;
        bool crewed = false;
        foreach (var b in Craft)
        {
            float hull = b.HullMass;
            dry += hull;
            dryMoment += Local(b, b.dryCentre) * hull;
            wet += b.Bilge.Mass;
            wetMoment += Local(b, b.Bilge.Centre) * b.Bilge.Mass;
            foreach (var c in b.Crew)
            {
                dry += CrewMass;
                dryMoment += Local(b, c.Place + Vector3.up * CrewHigh) * CrewMass;
                crewed = true;
            }
            foreach (var load in b.Cargo)
            {
                dry += load.Mass;
                dryMoment += Local(b, load.transform.localPosition) * load.Mass;
                crewed = true;
            }
        }
        foreach (var beam in Beams)
        {
            dry += Beam.Mass;
            dryMoment += beam.look.localPosition * Beam.Mass;
        }
        var dryAt = dryMoment / dry;
        var inertia = dryInertia * (HullMass / design.mass);
        if (Lashed.Count > 0 || crewed)
        {
            inertia = Vector3.zero;
            foreach (var b in Craft)
            {
                inertia += b.dryInertia * (b.HullMass / b.design.mass) + Parallel(b.HullMass, Local(b, b.dryCentre) - dryAt);
                foreach (var c in b.Crew) inertia += Parallel(CrewMass, Local(b, c.Place + Vector3.up * CrewHigh) - dryAt);
                foreach (var load in b.Cargo) inertia += Parallel(load.Mass, Local(b, load.transform.localPosition) - dryAt);
            }
            foreach (var beam in Beams) inertia += Parallel(Beam.Mass, beam.look.localPosition - dryAt);
        }
        Body.mass = dry + wet;
        Body.centerOfMass = (dryMoment + wetMoment) / (dry + wet);
        Body.inertiaTensorRotation = Lashed.Count > 0 || crewed ? Quaternion.identity : dryInertiaRotation;
        Body.inertiaTensor = inertia * (1f + 0.5f * wet / dry);
    }

    Vector3 Local(Boat b, Vector3 local) => b == this ? local : transform.InverseTransformPoint(b.transform.TransformPoint(local));

    static Vector3 Parallel(float m, Vector3 d) => m * new Vector3(d.y * d.y + d.z * d.z, d.x * d.x + d.z * d.z, d.x * d.x + d.y * d.y);

    // The beams' load. What the lashed hull needs to move with the craft, less what pushes it (the
    // water, its sail, its weight), is what the beams give it; up and down across the gap, that bends
    // them at their lashings. Shared by the beams between the pair, smoothed over a moment.
    void Strain(float dt)
    {
        foreach (var b in Lashed)
        {
            var at = b.transform.TransformPoint(b.dryCentre);
            var v = Body.GetPointVelocity(at);
            var accel = lastPointVelocity.TryGetValue(b, out var last) ? (v - last) / dt : Vector3.zero;
            lastPointVelocity[b] = v;
            float m = b.design.mass + b.Bilge.Mass;
            var pushed = b.Hull.Force + b.Sail.Force + m * Physics.gravity;
            var held = m * accel - pushed;
            float span = Mathf.Abs(b.transform.localPosition.x);
            int n = 0;
            foreach (var beam in Beams) if (beam.other == b) n++;
            if (n == 0) continue;
            float bending = Mathf.Abs(Vector3.Dot(held, transform.up)) * span / n;
            foreach (var beam in Beams)
            {
                if (beam.other != b) continue;
                beam.Age += dt;
                if (beam.Age > Beam.Settle) beam.Load = Mathf.Lerp(beam.Load, bending, Mathf.Clamp01(dt / 0.3f));
            }
        }
        for (int i = 0; i < Beams.Count; i++)
        {
            if (Beams[i].Strain < 1f) continue;
            Snap(Beams[i]);
            break; // one at a time: the rest take its share next step
        }
    }

    /// <summary>Lash two boats together with a spar across them (a beam). If they're already lashed,
    /// it's one more beam between them. They must lie alongside, near parallel, close enough for a spar
    /// to reach. Says what happened.</summary>
    public static (bool done, string said) Lash(Boat a, Boat b)
    {
        if (a == null || b == null || a == b) return (false, "");
        var root = a.Root;
        if (b.Root == root)
        {
            var other = a == root ? b : b == root ? a : null;
            if (other == null) return (false, "Lash each hull to the middle one.");
            int n = 0;
            foreach (var beam in root.Beams) if (beam.other == other) n++;
            if (n >= 4) return (false, "No room for another beam.");
            root.AddBeam(other);
            return (true, $"Another beam: {n + 1} hold them now.");
        }
        // The one joining is a boat on its own.
        Boat keep = root, join = b;
        if (b.Root.Lashed.Count > 0 || b.LashedTo != null)
        {
            if (root.Lashed.Count > 0) return (false, "Both are lashed up already.");
            keep = b.Root;
            join = a;
        }
        var p = keep.transform.InverseTransformPoint(join.transform.position);
        float apart = Mathf.Abs(p.x);
        float reach = keep.design.beam * 0.5f + join.design.beam * 0.5f + 3.5f;
        if (apart > reach || Mathf.Abs(p.z) > keep.design.length * 0.6f) return (false, "Too far apart: bring them alongside.");
        if (Vector3.Angle(Flat(keep.transform.forward), Flat(join.transform.forward)) > 35f) return (false, "Bring them alongside, pointing the same way.");
        float side = p.x < 0f ? -1f : 1f;
        foreach (var l in keep.Lashed)
            if (Mathf.Sign(l.transform.localPosition.x) == side) return (false, "A hull is lashed on that side already.");
        float gap = keep.design.beam * 0.5f + join.design.beam * 0.5f + 0.4f;
        keep.Take(join, side * Mathf.Max(apart, gap), Mathf.Clamp(p.z, -keep.design.length * 0.3f, keep.design.length * 0.3f));
        return (true, $"Lashed: the {keep.design.name} and the {join.design.name} move as one. One beam is weak: lash another.");
    }

    static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z).normalized;

    // Take a boat alongside: it gives up its own body and pushes this one's, set square and level.
    void Take(Boat b, float x, float z)
    {
        DestroyImmediate(b.Body);
        b.transform.SetParent(transform, true);
        b.transform.SetLocalPositionAndRotation(new Vector3(x, 0f, z), Quaternion.identity);
        b.Body = Body;
        b.forces = new UnityBody(Body, b.transform);
        b.Hull.Attach(Body);
        b.LashedTo = this;
        Lashed.Add(b);
        AddBeam(b);
    }

    void AddBeam(Boat b)
    {
        int n = 0;
        foreach (var beam in Beams) if (beam.other == b) n++;
        // Spread along the shorter hull: forward, aft, then between.
        float half = Mathf.Min(design.length, b.design.length) * 0.5f, bz = b.transform.localPosition.z;
        float[] places = { 0.6f, -0.6f, 0.2f, -0.2f };
        float z = bz + places[Mathf.Min(n, 3)] * half;
        var made = new Beam(this, b, z, beamStrength);
        float x = b.transform.localPosition.x;
        // It rests on the higher of the two gunwales where it crosses them (the sheer rises toward the ends).
        float top = Mathf.Max(Gunwale(design, z), Gunwale(b.design, z - bz)) + 0.06f;
        made.look = Round(transform, "Beam", trimMaterial, new Vector3(x * 0.5f, top, z), 0.12f, Mathf.Abs(x) + 0.6f, Quaternion.Euler(0f, 0f, 90f));
        Beams.Add(made);
    }

    // The gunwale's height at a place along a hull (local y): the sheer, rising toward the ends.
    static float Gunwale(BoatDesign d, float z)
    {
        float u = Mathf.Clamp(z / (d.length * 0.5f), -1f, 1f);
        return d.sheer * u * u;
    }

    // A beam gives and falls into the sea. With none left between them, the lashed boat is free again.
    void Snap(Beam beam)
    {
        Beams.Remove(beam);
        Drop(beam.look);
        int left = 0;
        foreach (var other in Beams) if (other.other == beam.other) left++;
        if (left == 0)
        {
            CutLoose(beam.other);
            Tell($"The last beam snapped: the {beam.other.design.name} is loose!");
        }
        else Tell($"A beam snapped! {left} left.");
    }

    void CutLoose(Boat b)
    {
        var v = Body.GetPointVelocity(b.transform.position);
        Lashed.Remove(b);
        lastPointVelocity.Remove(b);
        b.transform.SetParent(null, true);
        b.LashedTo = null;
        b.Body = b.gameObject.AddComponent<Rigidbody>();
        b.forces = new UnityBody(b.Body, b.transform);
        b.SetUpBody();
        b.Body.linearVelocity = v;
        b.Body.angularVelocity = Body.angularVelocity;
        b.Hull.Attach(b.Body);
    }

    static void Drop(Transform piece)
    {
        if (piece == null) return;
        piece.SetParent(null, true);
        piece.gameObject.AddComponent<Rigidbody>().mass = Beam.Mass;
        piece.gameObject.AddComponent<CapsuleCollider>();
        Destroy(piece.gameObject, 8f);
    }

    /// <summary>Whether the hull is on the ground now (a reef, a beach, a rock).</summary>
    public bool Aground => GameClock.Time - touchedAt < 0.3f;
    /// <summary>The last time the hull struck the ground hard, and how hard (the speed it lost, m/s).</summary>
    public float StruckAt { get; private set; } = -100f;
    public float StruckBy { get; private set; }
    float touchedAt = -100f;

    // Hitting the ground (an island's: reef, rock, sand): a touch is nothing, but a hull that loses
    // real speed to it has struck. On coral or rock it is holed, the harder the worse, and leaks
    // until it is mended (D9; mending is still to come: the test's Backspace puts the boat back
    // whole); sand only stops it. The sign is the pale and the white water over the shallows (D2).
    float freeSpeed, firstTouch = -100f;
    bool struck;
    static readonly List<IslandPlan> under = new();
    static Islands islands;

    void OnCollisionEnter(Collision hit) => Touch(hit);
    void OnCollisionStay(Collision hit) => Touch(hit);

    void Touch(Collision hit)
    {
        if (hit.rigidbody != null) return; // another boat: the beams' business
        if (GameClock.Time - touchedAt > 0.5f)
        {
            firstTouch = GameClock.Time;
            struck = false;
        }
        touchedAt = GameClock.Time;
        // Struck: it has lost half the speed it came with (and a walking pace at least) soon after touching.
        var going = Body.linearVelocity;
        going.y = 0f;
        float lost = freeSpeed - going.magnitude;
        if (struck || GameClock.Time - firstTouch > 1.5f || lost < Mathf.Max(1.5f, freeSpeed * 0.5f)) return;
        struck = true;
        StruckAt = GameClock.Time;
        StruckBy = GameClock.Time - firstTouch < 0.6f ? freeSpeed : lost;
        var at = hit.GetContact(0).point;
        Wake.Splash(at, 0.6f + design.beam * 0.5f, 0.15f);
        // What it struck: the island's plan says (coral and rock break planks; sand doesn't).
        float hard = 0f;
        if (islands == null) islands = FindFirstObjectByType<Islands>();
        if (islands != null)
        {
            IslandPlan.Near(islands.seed, new Vector2(at.x, at.z), 10f, under);
            foreach (var plan in under)
            {
                plan.Shape(new Vector2(at.x, at.z), out float coral, out float rock, out _);
                hard = Mathf.Max(hard, Mathf.Max(coral, rock));
            }
        }
        string what = hard > 0.4f ? "the reef" : "the sand";
        if (hard > 0.4f && Bilge.Hold > 0f)
        {
            Bilge.holed += Mathf.Min((StruckBy - 1.2f) * (StruckBy - 1.2f) * 0.5f, 12f);
            Tell($"Struck {what} at {StruckBy * 1.944f:0} knots: the hull is holed ({Bilge.holed:0.0} L/s)");
        }
        else Tell($"Ran onto {what} at {StruckBy * 1.944f:0} knots");
    }

    // The anchor: its stone on the deck, or on its line in the water; the line from the bow to it.
    void ShowAnchor()
    {
        if (anchorStone == null) return;
        bool down = Anchor.Out > 0.01f;
        anchorLine.enabled = down;
        if (!down)
        {
            anchorStone.localPosition = anchorRest;
            return;
        }
        var from = transform.TransformPoint(Anchor.cleat);
        anchorStone.position = Anchor.Stone;
        // (The line hangs in a sag when it is slack.)
        float slack = Mathf.Max(0f, Anchor.Out - (Anchor.Stone - from).magnitude);
        for (int i = 0; i < 8; i++)
        {
            float f = i / 7f;
            anchorLine.SetPosition(i, Vector3.Lerp(from, Anchor.Stone, f) + Vector3.down * (Mathf.Sin(f * Mathf.PI) * Mathf.Min(slack * 0.45f, 6f)));
        }
    }

    void Tell(string news)
    {
        News = news;
        NewsAt = GameClock.Time;
    }

    // The mast goes over the side, to leeward, and the sail with it.
    public void BreakMast()
    {
        MastBroken = true;
        Sail.area = 0f;
        mastLoad = 0f;
        brokenLee = Vector3.Dot(Sail.Force, transform.right) >= 0f ? 1f : -1f;
        if (rig != null) rig.localRotation = Quaternion.Euler(0f, 0f, -brokenLee * 70f);
        Tell("The mast broke! Step a spare spar in its place.");
    }

    /// <summary>A spar stepped in place of a broken mast: the sail goes back on it, furled.</summary>
    public void StepMast()
    {
        MastBroken = false;
        Sail.area = ClothArea;
        Sail.set = 0f;
        mastLoad = 0f;
        if (rig != null) rig.localRotation = Quaternion.identity;
        Tell("A new mast. Raise the sail on the halyard.");
    }

    float brokenLee = 1f;

    public void Fit(SailCloth cloth)
    {
        if (cloth == Cloth || design.sailArea <= 0f) return;
        Cloth = cloth;
        if (!MastBroken) Sail.area = ClothArea;
        var look = transform.Find("Look");
        if (look == null) return;
        if (rig != null)
        {
            rig.gameObject.SetActive(false);
            Gone(rig.gameObject);
        }
        BuildRig(look);
    }

    static void Gone(Object thing)
    {
        if (Application.isPlaying) Destroy(thing);
        else DestroyImmediate(thing);
    }

    /// <summary>Where the mast stands in the bottom of the boat (world).</summary>
    /// <summary>The mast as another machine has it (a copy's): broken, or stepped again.</summary>
    public void ShowMast(bool broken)
    {
        if (broken && !MastBroken) BreakMast();
        else if (!broken && MastBroken) StepMast();
    }

    public Vector3 MastFoot => transform.TransformPoint(new Vector3(0f, design.awash ? 0f : -design.depth * 0.6f, design.mastForward));

    void LateUpdate()
    {
        using var cost = Cost.Of("Boat.LateUpdate");
        ShowBilge();
        ShowHandles();
        ShowAnchor();
        ShowPainter();
        if (sailVisual == null) return;
        // The boom swings on its sheet; a luffing sail shakes it a little (a steady shake, not a random one).
        float flutter = Sail.Luffing ? Mathf.Sin(GameClock.Time * 23f) * 2f + Mathf.Sin(GameClock.Time * 37f) * 1f : 0f;
        boomVisual.localRotation = Quaternion.Euler(0f, -(Sail.Boom + flutter), 0f);
        ShapeSail(GameClock.Step);
        var w = new Vector3(Sail.ApparentWind.x, 0f, Sail.ApparentWind.z);
        if (remote) return;
        if (w.sqrMagnitude > 0.01f) pennantWay = w.normalized;
        float droop = PennantHangs * Mathf.Deg2Rad * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(PennantLimpBelow, PennantStreamsFrom, w.magnitude)));
        pennant.localRotation = Quaternion.LookRotation(pennantWay * Mathf.Cos(droop) + Vector3.down * Mathf.Sin(droop), Vector3.up);
    }

    // The water in the hull: a level surface as high as it's filled, run to the low side. A crew can
    // see how much they've shipped (D2: the sign before the boat swamps).
    void ShowBilge()
    {
        if (bilgeVisual == null || Bilge == null) return;
        bool show = Bilge.Water > 0.002f;
        if (bilgeVisual.gameObject.activeSelf != show) bilgeVisual.gameObject.SetActive(show);
        if (!show) return;
        var (height, width, length) = Bilge.Surface;
        var c = Bilge.Centre;
        bilgeVisual.position = transform.TransformPoint(new Vector3(c.x * 0.5f, height, c.z * 0.5f));
        var ahead = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
        bilgeVisual.rotation = Quaternion.LookRotation(ahead.sqrMagnitude > 1e-4f ? ahead : Vector3.forward, Vector3.up) * Quaternion.Euler(90f, 0f, 0f);
        float level = Mathf.Abs(Vector3.Dot(transform.up, Vector3.up)); // a level sheet in a heeled hull spans less of it
        bilgeVisual.localScale = new Vector3(width * level * 0.9f, length * 0.9f, 1f);
    }

    // The tiller swings with the rudder; an oar sweeps with the stroke while it's pulled; the sheet runs
    // from its hand to the boom's end.
    void ShowHandles()
    {
        if (tillerVisual != null) tillerVisual.localRotation = Quaternion.Euler(0f, -Rudder.angle, 0f);
        for (int i = 0; i < 2; i++)
        {
            if (oarVisual[i] == null) continue;
            float effort = i == 0 ? Oars.port : Oars.starboard;
            float sweep = Mathf.Abs(effort) > 0.01f ? Mathf.Sin(Oars.Stroke * 2f * Mathf.PI) * 30f * Mathf.Sign(effort) : 0f;
            oarVisual[i].localRotation = Quaternion.Euler(0f, (i == 0 ? 1f : -1f) * sweep, 0f);
        }
        if (sheetLine != null && boomVisual != null)
        {
            sheetLine.SetPosition(0, sheetHandle.transform.position);
            if (design.squareSail && sailPoints != null)
            {
                // A square sail's two sheets: from each lower corner to its own side of the boat.
                var port = boomVisual.TransformPoint(sailPoints[0]);
                var starboard = boomVisual.TransformPoint(sailPoints[SailAcross]);
                var cleat = sheetHandle.transform.position;
                var other = transform.TransformPoint(Vector3.Scale(transform.InverseTransformPoint(cleat), new Vector3(-1f, 1f, 1f)));
                bool swap = (port - cleat).sqrMagnitude > (starboard - cleat).sqrMagnitude;
                sheetLine.SetPosition(1, swap ? starboard : port);
                if (otherSheet != null)
                {
                    otherSheet.SetPosition(0, other);
                    otherSheet.SetPosition(1, swap ? port : starboard);
                }
            }
            else sheetLine.SetPosition(1, boomVisual.TransformPoint(new Vector3(0f, SailFoot, -SailWidth)));
        }
    }

    // The sail's cloth, each frame: held along the mast and its spars, and between them the wind
    // fills it. How full goes by the push on it for its size (it puffs out in a gust and falls slack
    // in a lull, a moment behind the wind); with no wind it hangs in folds; luffing, waves run back
    // through it from the mast; reefed, the yard comes down and there is less of it. For the eye
    // only: the push on the boat is Sail's own. A steady motion from the clock, nothing random (D2).
    void ShapeSail(float dt)
    {
        if (sailMesh == null) return;
        float set = Mathf.Max(Sail.set, 0.02f), wide = SailWidth, tall = SailHeight * set;
        // The push across the sail, in the boom's frame, as a pressure (N/m^2): a fresh breeze fills it.
        float across = Vector3.Dot(Force(), boomVisual.right);
        float pressure = across / Mathf.Max(ClothArea * set, 0.1f);
        float want = Mathf.Sign(pressure) * Mathf.Clamp01(Mathf.Abs(pressure) / 22f);
        if (MastBroken || Sail.set < 0.01f) want = 0f;
        float k = dt <= 0f ? 1f : 1f - Mathf.Exp(-dt / 0.22f);
        sailFill = Mathf.Lerp(sailFill, want, k);
        sailShiver = Mathf.Lerp(sailShiver, Sail.Luffing ? 1f : 0f, dt <= 0f ? 1f : 1f - Mathf.Exp(-dt / 0.3f));
        float full = Mathf.Abs(sailFill), side = sailFill >= 0f ? 1f : -1f;
        float slack = 1f - full;
        float time = (float)(GameClock.Now % 1000.0);
        float wind = Mathf.Clamp01(Sail.ApparentWind.magnitude / 12f);
        bool square = design.squareSail;
        // A square sail's yard hangs on the mast's forward side, and the cloth with it: the mast is
        // behind the sail seen from ahead. Blown back against the mast (the wind from ahead: aback),
        // the cloth can't pass through it: it lies on the mast down its middle and bellies either side.
        // (Which way along the sail's own x is toward the bow. Kept until the yard has properly swung
        // round: with the yard near fore and aft it is neither, and the cloth and the yard once jumped
        // from one side of the mast to the other and back every frame.)
        float toBow = Vector3.Dot(boomVisual.right, transform.forward);
        if (Mathf.Abs(toBow) > 0.2f) yardAhead = toBow > 0f ? 1f : -1f;
        float ahead = yardAhead;
        float clear = square ? ahead * (MastWidth * 0.5f + 0.05f) : 0f;
        bool aback = square && side * ahead < 0f;
        // A square sail hangs from its yard with a loose foot; a fore-and-aft one is laced to its boom.
        float looseFoot = square ? 1f : 0.08f;

        for (int j = 0; j <= SailUp; j++)
            for (int i = 0; i <= SailAcross; i++)
            {
                float u = i / (float)SailAcross, v = j / (float)SailUp;
                float hold, up, free, along;
                if (square)
                {
                    // Held along the yard (v = 1) and at the two lower corners, where the sheets are: the
                    // middle bellies most, low down; the sides bow less; the corners hardly move.
                    float out_ = Mathf.Abs(2f * u - 1f);                 // 0 at the mast, 1 at either side
                    float corner = Mathf.Pow(out_, 3f) * Mathf.Pow(1f - v, 3f);
                    hold = (0.4f + 0.6f * Mathf.Cos(out_ * Mathf.PI * 0.5f)) * (1f - corner);
                    up = Mathf.Sin(Mathf.PI * 0.5f * Mathf.Pow(1f - v, 0.7f));
                    free = hold * up;
                    along = u - 0.5f;                                    // its middle at the mast
                }
                else
                {
                    // Held along the mast (u = 0), the head (v = 1) and, as far as it is laced, the boom (v = 0).
                    hold = Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.8f)) * (0.25f + 0.75f * u);
                    up = Mathf.Sin(Mathf.PI * Mathf.Lerp(looseFoot * 0.5f, 1f, v));
                    free = Mathf.Max(hold * up, u * (1f - v) * looseFoot);
                    along = u;
                }
                // Full: a belly a fifth of its width deep.
                float x = side * full * wide * 0.19f * hold * (square ? up : 0.35f + 0.65f * up);
                // Slack: it hangs in a few upright folds that sway.
                x += slack * 0.035f * wide * free * Mathf.Sin(u * 9f + v * 1.3f + 0.9f * Mathf.Sin(time * 0.9f + v * 2f));
                // Luffing: waves run through it, bigger toward the free edges.
                x += sailShiver * wide * 0.07f * (0.3f + 0.7f * wind) * free * (Mathf.Sin(u * 11f - time * 17f + v * 2.5f) + 0.5f * Mathf.Sin(u * 19f - time * 29f - v * 4f));
                // Full in a breeze: the free edge trembles.
                float edge = square ? (1f - v) * (1f - v) : u * u * (1f - Mathf.Abs(2f * v - 1f) * 0.5f);
                x += full * wind * wide * 0.012f * edge * Mathf.Sin((square ? u : v) * 14f - time * 21f + (square ? v : u) * 5f);
                // The cloth is no longer than it is: bellied or folded, it draws in a little, and a full
                // square sail's foot lifts.
                float drawn = 1f - 0.035f * full * Mathf.Abs(along) * (square ? 2f : 1f) - 0.02f * slack * Mathf.Abs(along);
                float lift = square ? full * 0.05f * tall * (1f - v) * hold : 0f;
                // Slack, a loose foot's free corner droops.
                float droop = square ? 0f : slack * looseFoot * 0.12f * tall * u * (1f - v) * (1f - v);
                if (aback)
                {
                    // Held off by the mast: nothing at the mast's line, the full belly a quarter of the way out.
                    float off = Mathf.Abs(2f * u - 1f);
                    x *= Mathf.Clamp01(off * 2.4f) * (0.6f + 0.4f * off);
                }
                sailPoints[j * (SailAcross + 1) + i] = new Vector3(x + clear, SailFoot + tall * v - droop + lift, -wide * along * drawn);
            }
        sailMesh.vertices = sailPoints;
        sailMesh.RecalculateNormals();
        sailMesh.RecalculateBounds();
        if (yardVisual != null) yardVisual.localPosition = new Vector3(clear, SailFoot + tall, square ? 0f : -wide * 0.5f);
    }

    // The push on the sail now (world), smoothed by ShapeSail.
    Vector3 Force() => Sail != null ? Sail.Force : Vector3.zero;

    float MastWidth => 0.08f * Mathf.Max(1f, design.beam * 0.4f);
    float SailHeight => Mathf.Sqrt(design.sailArea) * (design.squareSail ? 1f : 1.25f);
    float SailWidth => ClothArea / Mathf.Max(SailHeight, 0.01f);
    float SailFoot => Mathf.Max(0.4f, design.sailHeight - SailHeight * 0.5f);

    // The look: the hull faceted, a mast, a boom that swings with its sail, and a pennant at the top.
    void BuildLook(Mesh shape)
    {
        var old = transform.Find("Look");
        if (old != null) Destroy(old.gameObject);
        var look = new GameObject("Look").transform;
        look.SetParent(transform, false);

        if (design.awash && !design.carved) Logs(look);
        else
        {
            var hull = new GameObject("Hull").transform;
            hull.SetParent(look, false);
            hull.gameObject.AddComponent<MeshFilter>().sharedMesh = HullShape.Look(design);
            hull.gameObject.AddComponent<MeshRenderer>().sharedMaterial = hullMaterial;
        }

        if (!design.awash)
        {
            var lid = new GameObject("Lid (keeps the sea out of the look)");
            lid.transform.SetParent(look, false);
            lid.AddComponent<MeshFilter>().sharedMesh = HullShape.Lid(design);
            var lidRenderer = lid.AddComponent<MeshRenderer>();
            lidRenderer.sharedMaterial = maskMaterial;
            lidRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lid.SetActive(maskMaterial != null);

            var water = GameObject.CreatePrimitive(PrimitiveType.Quad);
            water.name = "Bilge water";
            Destroy(water.GetComponent<Collider>());
            water.GetComponent<MeshRenderer>().sharedMaterial = waterMaterial != null ? waterMaterial : hullMaterial;
            water.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            bilgeVisual = water.transform;
            bilgeVisual.SetParent(look, true);
            water.SetActive(false);
        }

        BuildHandles(look);
        BuildRig(look);
    }

    void BuildRig(Transform look)
    {
        if (design.sailArea <= 0f) return;
        if (sailMesh != null) Gone(sailMesh);
        float mastHeight = SailFoot + SailHeight + 0.4f;
        float mastWidth = MastWidth;
        float foot = -design.depth * 0.5f;
        rig = new GameObject("Rig").transform;
        rig.SetParent(look, false);
        rig.localPosition = new Vector3(0f, foot, design.mastForward);
        Round(rig, "Mast", trimMaterial, new Vector3(0f, (mastHeight - foot) * 0.5f, 0f), mastWidth, mastHeight - foot, Quaternion.identity);
        var pivot = new GameObject("Boom").transform;
        pivot.SetParent(rig, false);
        pivot.localPosition = new Vector3(0f, -foot, 0f);
        boomVisual = pivot;
        var cloth = new GameObject("Sail");
        cloth.transform.SetParent(pivot, false);
        sailVisual = cloth.transform;
        sailMesh = new Mesh { name = "Sail cloth", hideFlags = HideFlags.DontSave };
        sailMesh.MarkDynamic();
        sailPoints = new Vector3[(SailAcross + 1) * (SailUp + 1)];
        var uv = new Vector2[sailPoints.Length];
        var tris = new int[SailAcross * SailUp * 6];
        for (int j = 0, t = 0; j <= SailUp; j++)
            for (int i = 0; i <= SailAcross; i++)
            {
                uv[j * (SailAcross + 1) + i] = new Vector2(i / (float)SailAcross * SailWidth * 0.5f, j / (float)SailUp * SailHeight * 0.5f);
                if (i == SailAcross || j == SailUp) continue;
                int a = j * (SailAcross + 1) + i, b = a + 1, c = a + SailAcross + 1, d = c + 1;
                tris[t++] = a; tris[t++] = c; tris[t++] = b;
                tris[t++] = b; tris[t++] = c; tris[t++] = d;
            }
        sailMesh.vertices = sailPoints;
        sailMesh.uv = uv;
        sailMesh.triangles = tris;
        cloth.AddComponent<MeshFilter>().sharedMesh = sailMesh;
        var clothRenderer = cloth.AddComponent<MeshRenderer>();
        clothRenderer.sharedMaterial = sailMaterial;
        clothRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.TwoSided;
        if (!design.squareSail) Round(pivot, "Boom spar", trimMaterial, new Vector3(0f, SailFoot, -SailWidth * 0.5f), 0.05f, SailWidth, Quaternion.Euler(90f, 0f, 0f));
        yardVisual = Round(pivot, "Yard", trimMaterial, new Vector3(0f, SailFoot + SailHeight, design.squareSail ? 0f : -SailWidth * 0.5f), 0.06f, SailWidth * (design.squareSail ? 1.08f : 1f), Quaternion.Euler(90f, 0f, 0f));
        sailFill = 0f;
        ShapeSail(0f);
        if (MastBroken) rig.localRotation = Quaternion.Euler(0f, 0f, -brokenLee * 70f);
        var p = new GameObject("Pennant").transform;
        p.SetParent(rig, false);
        p.localPosition = new Vector3(0f, mastHeight - foot, 0f);
        pennant = p;
        float flag = Mathf.Clamp(design.sailHeight * 0.18f, 0.2f, 0.8f);
        Part(p, "Cloth", sailMaterial, new Vector3(0f, 0f, flag * 0.5f), new Vector3(0.015f, flag * 0.2f, flag));
    }

    // What the crew's hands take hold of, each with a look: a tiller over the stern, an oar each side
    // amidships, the sheet's end aft, the halyard at the mast's foot, a bucket in the bottom.
    void BuildHandles(Transform look)
    {
        Handles.Clear();
        if (design.rowers <= 0 && design.sailArea <= 0f) return; // a float: nothing to hold
        float half = design.length * 0.5f, floor = design.awash ? 0.05f : -design.depth * 0.6f;
        float beamHalf = HullShape.HalfWidth(design, 0f);
        float size = Mathf.Clamp(design.length / 6f, 0.7f, 1.6f);

        // The tiller: a bar forward from the sternpost, turning with the rudder; held at its end.
        var pivot = new GameObject("Tiller").transform;
        pivot.SetParent(look, false);
        pivot.localPosition = new Vector3(0f, design.sheer + 0.05f, -half + 0.05f);
        tillerVisual = pivot;
        Part(pivot, "Bar", trimMaterial, new Vector3(0f, 0f, 0.45f * size), new Vector3(0.05f, 0.05f, 0.9f * size));
        AddHandle(pivot, Grip.Tiller, 0, new Vector3(0f, 0f, 0.85f * size)).motor = design.motorPush > 0f;
        RudderBlade = RudderEdge = null;
        if (design.rudderArea > 0f && design.motorPush <= 0f) BuildRudder(pivot);
        if (design.motorPush > 0f)
        {
            // The motor: a head on the stern and a leg down to the propeller, turning with the tiller.
            Part(pivot, "Motor", trimMaterial, new Vector3(0f, 0.1f, -0.2f), new Vector3(0.3f, 0.32f, 0.45f));
            Part(pivot, "Leg", trimMaterial, new Vector3(0f, -0.45f, -0.25f), new Vector3(0.08f, 0.9f, 0.14f));
        }

        // The oars: one each side, over the gunwale amidships, the blade out and down in the water.
        for (int i = 0; i < 2; i++)
        {
            int side = i == 0 ? -1 : 1;
            var oar = new GameObject(side < 0 ? "Port oar" : "Starboard oar").transform;
            oar.SetParent(look, false);
            oar.localPosition = new Vector3(side * beamHalf, 0.05f, 0f);
            oarVisual[i] = oar;
            float length = Mathf.Clamp(design.beam * 1.4f, 2f, 4.2f);
            Round(oar, "Shaft", trimMaterial, new Vector3(side * length * 0.3f, -0.25f, 0f), 0.05f, length, Quaternion.Euler(0f, 0f, side * -18f + 90f));
            Part(oar, "Blade", trimMaterial, new Vector3(side * length * 0.78f, -0.42f - length * 0.12f, 0f), new Vector3(0.5f, 0.04f, 0.16f));
            AddHandle(oar, Grip.Oar, side, new Vector3(-side * 0.35f, 0.12f, 0f));
        }

        if (design.sailArea > 0f)
        {
            sheetHandle = AddHandle(look, Grip.Sheet, 0, new Vector3(beamHalf * 0.5f, 0.05f, -half + Mathf.Min(1.4f, design.length * 0.25f)));
            Part(sheetHandle.transform, "Cleat", trimMaterial, Vector3.zero, new Vector3(0.12f, 0.05f, 0.05f));
            sheetLine = sheetHandle.gameObject.AddComponent<LineRenderer>();
            sheetLine.sharedMaterial = trimMaterial;
            sheetLine.widthMultiplier = 0.02f;
            sheetLine.positionCount = 2;
            sheetLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            otherSheet = null;
            if (design.squareSail)
            {
                var second = new GameObject("Other sheet");
                second.transform.SetParent(look, false);
                otherSheet = second.AddComponent<LineRenderer>();
                otherSheet.sharedMaterial = trimMaterial;
                otherSheet.widthMultiplier = 0.02f;
                otherSheet.positionCount = 2;
                otherSheet.useWorldSpace = true;
                otherSheet.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            var halyard = AddHandle(look, Grip.Halyard, 0, new Vector3(0.12f, floor + 0.7f, design.mastForward));
            Part(halyard.transform, "Line", trimMaterial, Vector3.zero, new Vector3(0.03f, 0.25f, 0.03f));
        }

        if (!design.awash)
        {
            var bucket = AddHandle(look, Grip.Bucket, 0, new Vector3(-beamHalf * 0.3f, floor + 0.1f, -0.6f));
            bucket.carried = true;
            Round(bucket.transform, "Pail", trimMaterial, Vector3.zero, 0.2f, 0.22f, Quaternion.identity);
        }

        // The anchor: a stone at the bow, and its line on a post there for a hand to work.
        Anchor.cleat = new Vector3(0f, floor + 0.3f, design.length * 0.38f);
        var post = AddHandle(look, Grip.Anchor, 0, Anchor.cleat);
        Round(post.transform, "Post", trimMaterial, new Vector3(0f, -0.12f, 0f), 0.09f, 0.4f, Quaternion.identity);
        Round(post.transform, "Coil", trimMaterial, new Vector3(0f, -0.26f, 0f), 0.3f, 0.07f, Quaternion.identity);
        anchorRest = Anchor.cleat + new Vector3(Mathf.Min(0.35f, beamHalf * 0.4f), -0.14f, -0.15f);
        var stone = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        stone.name = "Anchor stone";
        Destroy(stone.GetComponent<Collider>());
        stone.transform.SetParent(look, false);
        stone.transform.localPosition = anchorRest;
        stone.transform.localScale = new Vector3(0.42f, 0.3f, 0.34f);
        stone.GetComponent<MeshRenderer>().sharedMaterial = trimMaterial;
        stone.GetComponent<MeshRenderer>().material.color = new Color(0.36f, 0.35f, 0.33f);
        anchorStone = stone.transform;
        var rope = new GameObject("Anchor line");
        rope.transform.SetParent(look, false);
        anchorLine = rope.AddComponent<LineRenderer>();
        anchorLine.sharedMaterial = trimMaterial;
        anchorLine.widthMultiplier = 0.035f;
        anchorLine.positionCount = 8;
        anchorLine.useWorldSpace = true;
        anchorLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        anchorLine.enabled = false;

        // The painter: a coil of line beside the anchor's post, its end made fast aboard; carried to a post on
        // the dock and let go looking at it, the boat is made fast there (B03).
        painterCleat = Anchor.cleat + new Vector3(-Mathf.Min(0.4f, beamHalf * 0.5f), -0.15f, -0.05f);
        painterRest = painterCleat + new Vector3(0f, -0.05f, -0.12f);
        painter = AddHandle(look, Grip.Painter, 0, painterRest);
        painter.carried = true;
        Round(painter.transform, "Painter coil", trimMaterial, Vector3.zero, 0.26f, 0.06f, Quaternion.identity);
        var painterRope = new GameObject("Painter");
        painterRope.transform.SetParent(look, false);
        painterLine = painterRope.AddComponent<LineRenderer>();
        painterLine.sharedMaterial = trimMaterial;
        painterLine.widthMultiplier = 0.03f;
        painterLine.positionCount = 6;
        painterLine.useWorldSpace = true;
        painterLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        painterLine.enabled = false;

        // A speaking horn: with it in hand a voice carries several times as far (Net/NetVoice).
        var horn = AddHandle(look, Grip.Horn, 0, new Vector3(-beamHalf * 0.35f, floor + 0.1f, 0.5f));
        horn.carried = true;
        Round(horn.transform, "Horn", trimMaterial, new Vector3(0f, 0f, 0.1f), 0.14f, 0.3f, Quaternion.Euler(90f, 0f, 0f));
        Round(horn.transform, "Mouthpiece", trimMaterial, new Vector3(0f, 0f, -0.1f), 0.05f, 0.14f, Quaternion.Euler(90f, 0f, 0f));

        // A spare spar along the bottom: a new mast if this one breaks, or a beam to lash on another boat.
        var spar = AddHandle(look, Grip.Spar, 0, new Vector3(beamHalf * 0.35f, floor + 0.06f, -0.2f));
        spar.carried = true;
        Round(spar.transform, "Spar", trimMaterial, Vector3.zero, 0.09f, Mathf.Min(3f, design.length * 0.6f), Quaternion.Euler(90f, 0f, 0f));
        spareSpar = spar;
    }

    Handle spareSpar;

    public bool HasSpare => spareSpar != null && Handles.Contains(spareSpar);

    public void Spare(bool aboard)
    {
        if (spareSpar == null || HasSpare == aboard) return;
        if (aboard)
        {
            Handles.Add(spareSpar);
            spareSpar.transform.localPosition = spareSpar.Rest;
        }
        else Handles.Remove(spareSpar);
        spareSpar.gameObject.SetActive(aboard);
    }

    /// <summary>The rudder's blade as drawn (a raft's or a dugout's: its steering oar's), and a point on its trailing edge;
    /// null on a boat with none. Drawn only: the physics' rudder is Rudder (B36).</summary>
    public Transform RudderBlade { get; private set; }
    public Transform RudderEdge { get; private set; }

    /// <summary>The blade as drawn: which way its trailing edge points from the stock, seen from above in the
    /// boat's frame (degrees, + to starboard; 0 with no blade). The bow turns toward that side.</summary>
    public float RudderBladeAngle
    {
        get
        {
            if (RudderEdge == null || tillerVisual == null) return 0f;
            var e = transform.InverseTransformPoint(RudderEdge.position) - transform.InverseTransformPoint(tillerVisual.position);
            return Mathf.Atan2(e.x, -e.z) * Mathf.Rad2Deg;
        }
    }

    // The rudder seen (B36): on the tiller's pivot, so it turns about the same stock as the bar, the blade
    // aft of it and the bar forward of it: the blade's trailing edge swings to the side the bow turns
    // toward, the bar the other way. A planked boat hangs a blade on a stock at the sternpost, from the
    // rudder's depth (Rudder.low) up out of the water; a raft or a dugout trails a steering oar over its
    // stern, its loom down from the bar and its blade upright in the water. No collider, no force.
    void BuildRudder(Transform pivot)
    {
        float low = -design.depth * 0.8f - pivot.localPosition.y; // the rudder's depth, from the pivot
        if (SteeringOar)
        {
            // (Its blade's middle some 0.27 m below the bar, at the water.)
            const float loom = 1.5f, bladeLength = 0.8f, bladeHeight = 0.42f;
            float slope = Mathf.Asin(0.27f / (loom - bladeLength * 0.5f)) * Mathf.Rad2Deg;
            var aft = Quaternion.Euler(slope, 180f, 0f); // aft and a little down
            var along = aft * Vector3.forward;
            Round(pivot, "Steering oar", trimMaterial, along * (loom * 0.5f), 0.07f, loom, Quaternion.FromToRotation(Vector3.up, along));
            RudderBlade = Part(pivot, "Steering oar blade", trimMaterial, along * (loom - bladeLength * 0.5f), new Vector3(0.04f, bladeHeight, bladeLength));
            RudderBlade.localRotation = aft;
        }
        else
        {
            float chord = Mathf.Clamp(Mathf.Sqrt(design.rudderArea) * 0.8f, 0.2f, 0.7f);
            float under = design.rudderArea / chord; // the blade's height under water
            float top = Mathf.Min(low + under + 0.3f, -0.08f);
            float thick = Mathf.Clamp(chord * 0.12f, 0.03f, 0.07f);
            Round(pivot, "Rudder stock", trimMaterial, new Vector3(0f, low * 0.5f, 0f), thick * 1.3f, -low + 0.08f, Quaternion.identity);
            // (Hung a little aft of the stock on its arms, as on a sternpost, so the hull's end does not hide it.)
            const float hung = 0.14f;
            RudderBlade = Part(pivot, "Rudder blade", trimMaterial, new Vector3(0f, (low + top) * 0.5f, -hung - chord * 0.5f), new Vector3(thick, top - low, chord));
            Part(pivot, "Rudder head", trimMaterial, new Vector3(0f, top - 0.05f, -hung * 0.5f), new Vector3(thick, 0.08f, hung + 0.02f));
            Part(pivot, "Rudder heel", trimMaterial, new Vector3(0f, low + 0.05f, -hung * 0.5f), new Vector3(thick, 0.08f, hung + 0.02f));
        }
        // (The trailing edge: the blade's aft end, at its middle.)
        RudderEdge = new GameObject("Rudder trailing edge").transform;
        RudderEdge.SetParent(RudderBlade, false);
        RudderEdge.localPosition = new Vector3(0f, 0f, SteeringOar ? 0.5f : -0.5f);
    }

    // A raft and a dugout are steered by an oar over the stern: a hung rudder's blade, close under a dugout's
    // upswept stern, is out of sight of a helm kneeling a metre forward of it (B36).
    bool SteeringOar => design.awash || design.carved;

    Handle AddHandle(Transform parent, Grip grip, int side, Vector3 at)
    {
        var go = new GameObject(grip == Grip.Oar ? (side < 0 ? "Port oar grip" : "Starboard oar grip") : grip.ToString());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = at;
        var h = go.AddComponent<Handle>();
        h.grip = grip;
        h.side = side;
        h.Rest = at;
        Handles.Add(h);
        return h;
    }

    // A raft's look: its logs side by side, and two cross beams lashed over them.
    void Logs(Transform look)
    {
        int n = Mathf.Max(1, Mathf.RoundToInt(design.beam / Mathf.Max(design.depth, 0.1f)));
        float d = design.beam / n;
        for (int i = 0; i < n; i++)
        {
            // Each log a little different, as trees are: fixed by its place, not rolled (D2).
            float wobble = Mathf.Sin(i * 2.3f) * 0.04f;
            Round(look, $"Log {i + 1}", hullMaterial, new Vector3(-design.beam * 0.5f + d * (i + 0.5f), -design.depth * 0.5f, wobble * design.length),
                d * (0.96f + wobble), design.length * (1f - Mathf.Abs(wobble)), Quaternion.Euler(90f, 0f, 0f));
        }
        for (int i = 0; i < 2 && n > 1; i++)
            Round(look, "Cross beam", hullMaterial, new Vector3(0f, d * 0.12f, design.length * (i == 0 ? -0.32f : 0.32f)),
                d * 0.5f, design.beam * 1.04f, Quaternion.Euler(0f, 0f, 90f));
    }

    // A round part (a cylinder) this thick and long, lying along local y turned by turn.
    static Transform Round(Transform parent, string name, Material m, Vector3 at, float thickness, float length, Quaternion turn)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = at;
        go.transform.localRotation = turn;
        go.transform.localScale = new Vector3(thickness, length * 0.5f, thickness);
        go.GetComponent<MeshRenderer>().sharedMaterial = m;
        return go.transform;
    }

    static Transform Part(Transform parent, string name, Material m, Vector3 at, Vector3 size)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = at;
        go.transform.localScale = size;
        go.GetComponent<MeshRenderer>().sharedMaterial = m;
        return go.transform;
    }
}

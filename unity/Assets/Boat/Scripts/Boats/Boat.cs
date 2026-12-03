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
public class Boat : MonoBehaviour, ILandBoat
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public BoatDesign design = BoatDesign.Canoe;
    public Material hullMaterial, sailMaterial, trimMaterial, ropeMaterial, waterMaterial, maskMaterial;
    public Material belowDeckWaterMaterial;

    public Material RopeLook => ropeMaterial != null ? ropeMaterial : trimMaterial;
    public bool stowedAtStart;
    public bool ownRaft;

    public bool IsTheRaft => design.awash && design.sailArea > 0f && !ownRaft;

    public const float GroundGrip = 0.3f;

    readonly Dictionary<object, (Vector3 force, Vector3 at, float until)> shoves = new();
    readonly List<object> shovesDone = new();

    public void Shove(object by, Vector3 force, Vector3 at) => shoves[by] = (force, at, GameClock.Time + 0.15f);

    public bool Shoved => shoves.Count > 0;

    void TakeShoves()
    {
        if (shoves.Count == 0) return;
        foreach (var s in shoves)
        {
            if (GameClock.Time > s.Value.until) { shovesDone.Add(s.Key); continue; }
            Body.AddForceAtPosition(s.Value.force, s.Value.at);
        }
        foreach (var k in shovesDone) shoves.Remove(k);
        shovesDone.Clear();
    }
    static PhysicsMaterial wetWood;
    static PhysicsMaterial WetWood => wetWood != null ? wetWood : wetWood = new PhysicsMaterial("Wet wood") { staticFriction = GroundGrip, dynamicFriction = GroundGrip * 0.8f, frictionCombine = PhysicsMaterialCombine.Minimum, bounceCombine = PhysicsMaterialCombine.Minimum };

    [Header("At the helm")]
    [Tooltip("Rowing: -1 back water .. 1 full ahead.")]
    [Range(-1f, 1f)] public float row;
    [Tooltip("The motor, if it has one: -1 full astern .. 1 full ahead.")]
    [Range(-1f, 1f)] public float throttle;
    [Tooltip("Steering: -1 to port .. 1 to starboard (the rudder, and the oars when rowing).")]
    [Range(-1f, 1f)] public float steer;
    [Tooltip("How many of the crew are bailing.")]
    public int bailing;

    public BoatStep Step { get; private set; }
    public Sail Sail => Step?.Sail;
    public int MastCount => Step != null ? Step.Sails.Length : 1;
    public Sail SailOf(int mast) => Step == null ? null : Step.Sails[Mathf.Clamp(mast, 0, Step.Sails.Length - 1)];

    public void SetSails(float set)
    {
        if (Step != null) Step.SetAll(set);
    }
    public Oars Oars => Step?.Oars;
    public Motor Motor => Step?.Motor;
    public Anchor Anchor => Step?.Anchor;

    /// <summary>Put by: not in the world (unseen, untouched, held still) until it is wanted, as a raft not yet built is.</summary>
    bool stowed;
    public bool Stowed => LashedTo != null ? LashedTo.Stowed : stowed;
    readonly List<Renderer> hidden = new();
    readonly List<Collider> unsolid = new();
    readonly List<Hull> stilled = new();

    public bool Resting { get; private set; }
    public const float RestAfter = 15f, RestStill = 0.3f;
    Vector3 restAt;
    float restYaw, restAfloat, stillSince = -1f;
    int restShown;
    bool wakeAsked;

    public float RestHeel { get; set; }

    public void Settle()
    {
        if (Stowed || remote || LashedTo != null || Body == null) return;
        Weigh();
        Resting = true;
        restAt = transform.position;
        restYaw = transform.eulerAngles.y;
        restAfloat = Hull != null && Hull.Water.Loaded ? Hull.Water.Afloat(Body.mass) : 0f;
        restShown = 0;
        wakeAsked = false;
        if (Hull != null) Hull.enabled = false;
        if (!Body.isKinematic)
        {
            Body.linearVelocity = Vector3.zero;
            Body.angularVelocity = Vector3.zero;
        }
        Body.isKinematic = true;
        ridePlaced = false;
    }

    public void Stir()
    {
        stillSince = -1f;
        if (!Resting) return;
        Resting = false;
        wakeAsked = false;
        if (Hull != null) Hull.enabled = true;
        if (Body != null && !remote && !Stowed)
        {
            Body.isKinematic = false;
            Body.linearVelocity = Vector3.zero;
            Body.angularVelocity = Vector3.zero;
        }
    }

    public Bollard HeldBy { get; set; }
    public bool Alongside => TiedTo != null && TiedTo == HeldBy;

    bool Roused => wakeAsked || !Alongside && (Crew.Count > 0 || Cargo.Count > 0 || shoves.Count > 0) || TiedTo == null;

    int rideSkipped;
    bool ridePlaced;
    float rideAdded;

    public const float RidesNear = 300f;
    public const int FarRidesEvery = 4;
    public static int Rides, RidesSkipped;

    bool RideSeen()
    {
        var cam = Camera.main;
        return cam == null || (cam.transform.position - restAt).sqrMagnitude < RidesNear * RidesNear;
    }

    void Ride(ISea sea)
    {
        bool seen = RideSeen();
        if (!seen && ++rideSkipped < FarRidesEvery)
        {
            RidesSkipped++;
            return;
        }
        rideSkipped = 0;
        Rides++;
        var at = restAt;
        at.y = sea.HeightAt(at) + restAfloat;
        float added = SeaHeightSources.HeightAt(at, GameClock.World), addedRose = added - rideAdded;
        rideAdded = added;
        var turned = Level(sea, at, Quaternion.Euler(0f, restYaw, 0f)) * Quaternion.Euler(0f, 0f, RestHeel);
        if (!seen || !ridePlaced || SeaJumped(Body.position + Vector3.up * addedRose, at, GameClock.PhysicsStep))
        {
            if (seen && ridePlaced) RidesJumped++;
            ridePlaced = true;
            Body.position = at;
            Body.rotation = turned;
            transform.SetPositionAndRotation(at, turned);
            return;
        }
        Body.MovePosition(at);
        Body.MoveRotation(turned);
    }

    public const float SeaRisesAtMost = 4f;
    public static int RidesJumped;

    public static bool SeaJumped(Vector3 from, Vector3 to, float seconds) => (to - from).magnitude > SeaRisesAtMost * seconds;

    void RestWhenStill()
    {
        if (!ownRaft || TiedTo == null || Crew.Count > 0 || Cargo.Count > 0 || Body.isKinematic
            || Body.linearVelocity.magnitude > RestStill || Body.angularVelocity.magnitude > RestStill)
        {
            stillSince = -1f;
            return;
        }
        if (stillSince < 0f) stillSince = GameClock.Time;
        else if (GameClock.Time - stillSince > RestAfter) Settle();
    }

    public void KeepHidden(Renderer r)
    {
        hidden.Remove(r);
        r.enabled = false;
    }

    public Transform RigOf(int mast) => mast == 0 ? rig : mast - 1 < otherRigs.Count ? otherRigs[mast - 1].rig : null;

    public void HideWhileStowed()
    {
        if (!stowed) return;
        foreach (var r in GetComponentsInChildren<Renderer>(true)) if (r.enabled) { r.enabled = false; hidden.Add(r); }
    }

    public void Stow(bool stow)
    {
        if (stow == stowed) return;
        Resting = false;
        stillSince = -1f;
        stowed = stow;
        if (stow)
        {
            hidden.Clear();
            unsolid.Clear();
            foreach (var r in GetComponentsInChildren<Renderer>(true)) if (r.enabled) { r.enabled = false; hidden.Add(r); }
            foreach (var c in GetComponentsInChildren<Collider>(true)) if (c.enabled) { c.enabled = false; unsolid.Add(c); }
            if (Body != null) Body.isKinematic = true;
            stilled.Clear();
            foreach (var h in GetComponentsInChildren<Hull>()) if (h.enabled) { h.enabled = false; stilled.Add(h); }
            return;
        }
        foreach (var h in stilled) if (h != null) h.enabled = true;
        stilled.Clear();
        if (Hull != null) Hull.enabled = true;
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
    public float Flying => Step != null ? Step.Flying : 0f;
    public float LongestFlight => Step != null ? Step.LongestFlight : 0f;
    public float TimeFlying => Step != null ? Step.TimeFlying : 0f;
    /// <summary>How hard the water is stopping the craft now, in its own weights (a landing off a crest: 1 and up is felt), and the hardest yet.</summary>
    public float Slam => Step != null ? Step.Slam : 0f;
    public float HardestSlam => Step != null ? Step.HardestSlam : 0f;
    public Rudder Rudder => Step?.Rudder;
    public Bilge Bilge => Step?.Bilge;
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

    public CraftSet Craft => new CraftSet(this);

    public bool MastBroken => Step != null && Step.MastBroken;
    public const float WovenSailShare = BoatDesign.WovenSailShare;
    public SailCloth Cloth { get; private set; }
    public float ClothArea => design.SailAreaOf(Cloth);
    /// <summary>How hard the mast is working: its sail's bending over its strength (1 breaks it).</summary>
    public float MastStrain => Step != null ? Step.MastStrain : 0f;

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
    Vector3 pennantWasAt, pennantGoing;
    bool pennantKnown;

    public Vector3 PennantPoints => pennant != null ? pennant.localRotation * Vector3.forward : pennantWay;

    Vector3 PennantWind()
    {
        var at = transform.position;
        float dt = GameClock.Step;
        if (pennantKnown && dt > 1e-4f)
        {
            var moved = (at - pennantWasAt) / dt;
            moved.y = 0f;
            pennantGoing = moved.magnitude < PennantJumps ? Vector3.Lerp(pennantGoing, moved, 1f - Mathf.Exp(-dt / PennantSmooth)) : Vector3.zero;
        }
        pennantWasAt = at;
        pennantKnown = true;
        var wind = WindAt(at);
        var local = transform.InverseTransformDirection(wind - pennantGoing);
        local.y = 0f;
        return local;
    }

    Vector3 WindAt(Vector3 at)
    {
        var sea = theSea;
        var sky = theSky;
        if (!sea.Here) return Vector3.zero;
        var xz = new Vector2(at.x, at.z);
        if (!sky.Here || !sky.DrivesSea || !Application.isPlaying || (xz - sky.PlaceHere).sqrMagnitude < PennantOwnWindPast * PennantOwnWindPast) return sea.WindAt(at);
        double now = GameClock.World;
        if (now - windHereAt >= PennantWindEvery || now < windHereAt)
        {
            windHereAt = now;
            var m = WeatherAhead.At(sky.Seed, xz, now, Pace.Settings, sky.HourShift, sky.Latitude, windSystems);
            windHere = WeatherHere.Breeze(WeatherHere.Felt(sea.Weather, m.wind, m.local, m.still, sky.Seed, m.weather, Pace.Settings), now, sky.FirstBreezeNow).Wind;
        }
        return windHere * sea.Gust(at);
    }

    Vector3 windHere;
    double windHereAt = double.NegativeInfinity;
    readonly WeatherCells.Systems windSystems = new();

    public const float PennantJumps = 25f, PennantSmooth = 0.6f, PennantTurnsFrom = 0.5f, PennantOwnWindPast = 250f, PennantWindEvery = 1f;
    public const float PennantHangs = 80f, PennantLimpBelow = 0.2f, PennantStreamsFrom = 2f;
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
            Shared?.AskMoor(OwnRafts.PostNumber(post), length);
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
    SummedBody summedForces;
    [System.NonSerialized] public float furledDrawn;
    readonly HashSet<Mesh> stillFurled = new();
    Vector3[] seaFlow;
    System.Func<Vector3, float> seaHeightAt;
    System.Func<Vector2, float> bedAt;
    System.Func<Vector3, Vector3> windAt;
    readonly BoatWeight weight = new();
    Transform anchorStone, cone;
    Vector3 anchorRest, coneRest;
    public SeaAnchor SeaAnchor => Step?.SeaAnchor;
    public bool ConeOnLine => Step != null && Step.ConeOnLine;

    public void TakeInAnchors()
    {
        if (Step != null) Step.TakeInAnchors();
    }

    public int BeamsTo(Boat other)
    {
        int n = 0;
        foreach (var beam in Beams) if (beam.other == other) n++;
        return n;
    }

    public void StreamCone(Vector3 cone, float lineOut)
    {
        if (Step == null || lineOut <= 0f || design.seaAnchorArea <= 0f) return;
        Step.ConeOnLine = true;
        Step.SeaAnchor.Restore(cone, lineOut);
    }

    public void Flood(float water)
    {
        if (Bilge == null) return;
        Bilge.Empty();
        if (water > 0f) Bilge.Pour(water);
    }
    Handle sheetHandle;

    void SeaHeights(Vector3[] at, int n, float[] into)
    {
        if (seaFlow == null || seaFlow.Length < n) seaFlow = new Vector3[n];
        theSea.SampleMany(at, n, into, seaFlow);
    }

    void Awake()
    {
        Body = GetComponent<Rigidbody>();
        forces = new UnityBody(Body, transform);
        seaHeightAt = at => theSea.HeightAt(at);
        bedAt = xz => islands != null ? islands.HeightAt(xz) : -1000f;
        windAt = at => theSea.WindAt(at);
        Hull = GetComponent<Hull>();
        Build();
        // Put in the water a little high, so it settles down onto its waterline rather than up to it.
        transform.position += Vector3.up * design.depth * 0.4f;
    }

    void OnEnable() => Every<Boat>.Join(this);

    void OnDisable() => Every<Boat>.Leave(this);

    public ISharedBoat Shared => TryGetComponent(out ISharedBoat s) ? s : null;

    public void Jump(Vector3 to, Quaternion turned) => Shared?.Jump(to, turned);

    BoatDesign ILandBoat.design => design;
    bool ILandBoat.remote => remote;
    bool ILandBoat.ownRaft => ownRaft;
    bool ILandBoat.stowedAtStart => stowedAtStart;
    Component ILandBoat.Deck => this;
    bool ILandBoat.Lashed => LashedTo != null;
    bool ILandBoat.LashedAtStart => TryGetComponent(out LashedAtStart _);
    bool ILandBoat.HasSail => Sail != null;
    float ILandBoat.SailSet { get => Sail.set; set => Sail.set = value; }
    float ILandBoat.SailArea => Sail.area;
    List<Loose> ILandBoat.Cargo => Cargo;

    void Start()
    {
        if (stowedAtStart) Stow(true);
    }

    /// <summary>Everything from the design again: hull, weight, oars, rudder, sail and their look.</summary>
    public void Build()
    {
        var shape = HullShape.Build(design);
        Hull.SetShape(shape);
        Hull.summed = design.summedInWater;
        Hull.waterlineLength = design.WaterlineLength;

        if (!TryGetComponent(out MeshCollider collider)) collider = gameObject.AddComponent<MeshCollider>();
        collider.sharedMesh = HullShape.Collider(design);
        collider.convex = true;
        collider.sharedMaterial = WetWood;
        SetUpBody();
        Hull.dragMass = design.mass;
        Hull.planingDrag = design.planingDrag;
        Hull.speedWall = design.speedWall;
        Hull.slips = design.slips;
        Hull.slipsAcross = design.slipsAcross;
        Step = new BoatStep(design, ClothArea, Hull.Water, Crew, forces, seaHeightAt, bedAt, windAt);
        if (ShipWalk.Walks(design)) foreach (var s in Step.Sails) s.Show(s.maxBoom);
        if (design.summedInWater) Step.seaHeightsAt = SeaHeights;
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
        Body.linearDamping = design.LinearDamping;
        Body.angularDamping = BoatDesign.TurnDamping;
        Body.maxAngularVelocity = BoatDesign.MostSpin;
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
        var sea = theSea;
        if (!sea.Here) return;
        float dt = GameClock.PhysicsStep;
        if (Stowed)
        {
            laid = true;
            if (!Body.isKinematic) Body.isKinematic = true;
            return;
        }
        if (remote)
        {
            Oars?.Keep(dt);
            return;
        }
        if (WheelOrders.SailsFrom(design)) WorkTheWheel(dt);
        if (Resting)
        {
            if (!Roused)
            {
                Ride(sea);
                return;
            }
            Stir();
        }
        if (LashedTo == null)
        {
            Weigh();
            if (!laid) LayOnSea(sea);
            Strain(dt);
        }

        if (GameClock.Time - touchedAt > 0.1f)
        {
            var free = Body.linearVelocity;
            free.y = 0f;
            freeSpeed = free.magnitude;
        }
        bool summing = design.summedInWater && LashedTo == null;
        if (summing)
        {
            if (summedForces == null) summedForces = new SummedBody(Body, transform);
            summedForces.Begin();
            Step.body = summedForces;
        }
        bool clear = true;
        foreach (var b in Craft) clear &= b.Hull.Submerged <= 0.0005f;
        float slam = 0f;
        foreach (var b in Craft) slam += b.Hull.Slam;
        Step.Fly(clear, slam, dt);
        if (islands == null) islands = FindFirstObjectByType<Islands>();
        bool manned = false;
        foreach (var b in Root.Craft) manned |= b.Crew.Count > 0;
        Step.tied = TiedTo != null;
        if (Step.tied) Step.post = TiedTo.Top;
        Step.tieLength = TieLength;
        Step.painterCleat = painterCleat;
        if (Pegged) HoldPeg(sea);
        bool breaks = Step.Step(design, row, throttle, steer, bailing, manned, dt);
        if (summing)
        {
            summedForces.End();
            Step.body = forces;
        }
        if (breaks) BreakMast();
        TakeShoves();
        if (TiedTo != null) Body.AddTorque(Berth.Upright(transform.up, Body.angularVelocity, dt), ForceMode.VelocityChange);
        RestWhenStill();
    }

    // The craft's weight and balance: every hull's own, the water in each, the beams. A lone boat's
    // inertia is its hull's, grown with the water in it; lashed hulls add theirs, out where they sit.
    /// <summary>A crew member's weight (kg), and how high its middle is over the deck (m): B27. Aboard, the crew
    /// crouch and kneel (their eyes a metre over the deck: Sailor.eyeHeight), so their middle is about half that,
    /// not a standing person's 0.9 (with that, a crewed dugout canoe went over in a moderate breeze).</summary>
    public const float CrewMass = BoatWeight.CrewMass, CrewHigh = BoatWeight.CrewHigh;

    float HullMass => BoatWeight.HullMass(design);

    void Weigh()
    {
        weight.Clear();
        foreach (var b in Craft)
        {
            weight.Hull(b.HullMass, Local(b, b.dryCentre), b.Bilge.Mass, Local(b, b.Bilge.Centre), b.dryInertia, b.design.mass);
            foreach (var c in b.Crew) weight.Load(CrewMass, Local(b, BoatWeight.CrewAt(BoatWeight.OnDeck(b.design, c.Place), c.High)));
            foreach (var load in b.Cargo) weight.Load(load.Mass, Local(b, load.transform.localPosition));
        }
        foreach (var beam in Beams) weight.Beam(Beam.Mass, beam.look.localPosition);
        weight.Sum();
        Body.mass = weight.Mass;
        Body.centerOfMass = weight.Centre;
        Body.inertiaTensorRotation = weight.Spread ? Quaternion.identity : dryInertiaRotation;
        Body.inertiaTensor = weight.Inertia;
    }

    bool laid;

    public void LayOnSeaAgain()
    {
        laid = false;
        Jumped();
    }

    public void Jumped()
    {
        lastPointVelocity.Clear();
        foreach (var beam in Beams)
        {
            beam.Age = 0f;
            beam.Load = 0f;
        }
    }

    public Vector3 Floating(ISeaLevel sea, Vector3 at)
    {
        if (sea.Here && LashedTo == null && Hull.Water.Loaded) at.y = sea.HeightAt(at) + Hull.Water.Afloat(Body.mass);
        return at;
    }

    public Quaternion Level(ISeaLevel sea, Vector3 at, Quaternion turned)
    {
        if (!sea.Here) return turned;
        Vector3 ahead = turned * Vector3.forward * design.length, beside = turned * Vector3.right * design.beam;
        var along = ahead + Vector3.up * (sea.HeightAt(at + ahead * 0.5f) - sea.HeightAt(at - ahead * 0.5f));
        var across = beside + Vector3.up * (sea.HeightAt(at + beside * 0.5f) - sea.HeightAt(at - beside * 0.5f));
        return Quaternion.LookRotation(along, Vector3.Cross(along, across));
    }

    void LayOnSea(ISea sea)
    {
        laid = true;
        if (LashedTo != null || !Hull.Water.Loaded) return;
        var at = Floating(sea, Body.position);
        Body.position = at;
        transform.position = at;
        if (Body.isKinematic) return;
        Body.linearVelocity = Vector3.zero;
        Body.angularVelocity = Vector3.zero;
    }

    Vector3 Local(Boat b, Vector3 local) => b == this ? local : transform.InverseTransformPoint(b.transform.TransformPoint(local));

    // The beams' load. What the lashed hull needs to move with the craft, less what pushes it (the
    // water, its sail, its weight), is what the beams give it; up and down across the gap, that bends
    // them at their lashings. Shared by the beams between the pair, smoothed over a moment.
    void Strain(float dt)
    {
        if (Body.isKinematic)
        {
            Jumped();
            return;
        }
        foreach (var b in Lashed)
        {
            var at = b.transform.TransformPoint(b.dryCentre);
            var v = Body.GetPointVelocity(at);
            var accel = lastPointVelocity.TryGetValue(b, out var last) ? (v - last) / dt : Vector3.zero;
            lastPointVelocity[b] = v;
            float m = b.design.mass + b.Bilge.Mass;
            var pushed = b.Hull.Force + b.Sail.Force + m * Physics.gravity + b.groundPush;
            b.groundPush = Vector3.zero;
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
            if (n >= LashPlan.MostBeams) return (false, "No room for another beam.");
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
        if (apart > LashPlan.Farthest(keep.design, join.design) || Mathf.Abs(p.z) > keep.design.length * 0.6f) return (false, "Too far apart: bring them alongside.");
        if (Vector3.Angle(Flat(keep.transform.forward), Flat(join.transform.forward)) > 35f) return (false, "Bring them alongside, pointing the same way.");
        var placed = LashPlan.Placed(keep.design, join.design, p);
        foreach (var l in keep.Lashed)
            if (Mathf.Sign(l.transform.localPosition.x) == Mathf.Sign(placed.x)) return (false, "A hull is lashed on that side already.");
        keep.Take(join, placed);
        return (true, $"Lashed: the {keep.design.name} and the {join.design.name} move as one. One beam is weak: lash another.");
    }

    static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z).normalized;

    // Take a boat alongside: it gives up its own body and pushes this one's, set square and level.
    void Take(Boat b, Vector3 placed)
    {
        Stir();
        b.Stir();
        if (b.Shared == null) DestroyImmediate(b.Body);
        else b.HoldOwnBody(this, true);
        b.transform.SetParent(transform, true);
        b.transform.SetLocalPositionAndRotation(placed, Quaternion.identity);
        if (b.heldBody != null) b.KeelUnder(this);
        b.Jump(b.transform.position, b.transform.rotation);
        b.Body = Body;
        b.forces = new UnityBody(Body, b.transform);
        b.Step.body = b.forces;
        b.Hull.Attach(Body);
        b.LashedTo = this;
        Lashed.Add(b);
        AddBeam(b);
    }

    void AddBeam(Boat b)
    {
        int n = 0;
        foreach (var beam in Beams) if (beam.other == b) n++;
        var at = LashPlan.BeamAt(design, b.design, b.transform.localPosition, n);
        var made = new Beam(this, b, at.z, LashPlan.Strength(beamStrength, b.design, b.transform.localPosition.x));
        made.look = Round(transform, "Beam", trimMaterial, at, 0.12f, Mathf.Abs(b.transform.localPosition.x) + 0.6f, Quaternion.Euler(0f, 0f, 90f));
        Beams.Add(made);
    }

    // A beam gives and falls into the sea. With none left between them, the lashed boat is free again.
    void Snap(Beam beam)
    {
        Beams.Remove(beam);
        Drop(beam.look);
        int left = 0;
        foreach (var other in Beams) if (other.other == beam.other) left++;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "BEAM snapped between the {0} and the {1} at {2:0.0} s, {3} left", design.name, beam.other.design.name, GameClock.Time, left));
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
        if (b.heldBody != null) b.HoldOwnBody(this, false);
        else b.Body = b.gameObject.AddComponent<Rigidbody>();
        b.forces = new UnityBody(b.Body, b.transform);
        b.Step.body = b.forces;
        b.SetUpBody();
        b.Body.isKinematic = false;
        b.Body.linearVelocity = v;
        b.Body.angularVelocity = Body.angularVelocity;
        b.Hull.Attach(b.Body);
    }

    Rigidbody heldBody;

    void HoldOwnBody(Boat root, bool hold)
    {
        var own = hold ? Body : heldBody;
        if (hold)
        {
            own.linearVelocity = Vector3.zero;
            own.angularVelocity = Vector3.zero;
            own.interpolation = RigidbodyInterpolation.None;
            own.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            own.isKinematic = true;
            heldBody = own;
        }
        else
        {
            Body = own;
            heldBody = null;
            DropKeel(root);
        }
        foreach (var mine in GetComponentsInChildren<Collider>(true))
        {
            if (mine.attachedRigidbody != own) continue;
            foreach (var theirs in root.GetComponentsInChildren<Collider>(true))
                if (theirs.attachedRigidbody == root.Body) Physics.IgnoreCollision(mine, theirs, hold);
        }
    }

    public const float KeelInset = 0.99f;

    MeshCollider keel;
    readonly Dictionary<Collider, Boat> keels = new();


    void KeelUnder(Boat root)
    {
        if (keel != null || !TryGetComponent(out MeshCollider hull)) return;
        var go = new GameObject("Lashed hull's keel");
        go.layer = gameObject.layer;
        go.transform.SetParent(root.transform, false);
        go.transform.SetLocalPositionAndRotation(transform.localPosition, transform.localRotation);
        go.transform.localScale = Vector3.one * KeelInset;
        keel = go.AddComponent<MeshCollider>();
        keel.sharedMesh = hull.sharedMesh;
        keel.convex = true;
        keel.sharedMaterial = hull.sharedMaterial;
        root.keels[keel] = this;
        foreach (var mine in GetComponentsInChildren<Collider>(true))
            if (mine.attachedRigidbody == heldBody) Physics.IgnoreCollision(mine, keel, true);
        foreach (var other in root.Lashed)
            if (other != this && other.heldBody != null)
                foreach (var theirs in other.GetComponentsInChildren<Collider>(true))
                    if (theirs.attachedRigidbody == other.heldBody) Physics.IgnoreCollision(theirs, keel, true);
    }

    void DropKeel(Boat root)
    {
        if (keel == null) return;
        root.keels.Remove(keel);
        keel.enabled = false;
        Destroy(keel.gameObject);
        keel = null;
    }

    public void ShowLashed(Boat root, int beams)
    {
        if (LashedTo != null && LashedTo != root)
        {
            var was = LashedTo;
            for (int i = was.Beams.Count - 1; i >= 0; i--)
            {
                if (was.Beams[i].other != this) continue;
                if (was.Beams[i].look != null) Destroy(was.Beams[i].look.gameObject);
                was.Beams.RemoveAt(i);
            }
            was.Lashed.Remove(this);
            transform.SetParent(null, true);
            LashedTo = null;
        }
        if (root == null) return;
        if (LashedTo == null)
        {
            transform.SetParent(root.transform, true);
            LashedTo = root;
            root.Lashed.Add(this);
        }
        while (root.BeamsTo(this) < beams) root.AddBeam(this);
        for (int i = root.Beams.Count - 1; i >= 0 && root.BeamsTo(this) > beams; i--)
        {
            if (root.Beams[i].other != this) continue;
            if (root.Beams[i].look != null) Destroy(root.Beams[i].look.gameObject);
            root.Beams.RemoveAt(i);
        }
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
        if (keels.Count == 0 || hit.contactCount == 0)
        {
            Touch(hit, hit.contactCount > 0 ? hit.GetContact(0).point : transform.position);
            return;
        }
        bool own = false;
        Vector3 ownAt = transform.position;
        Boat pushedHull = null;
        for (int i = 0; i < hit.contactCount; i++)
        {
            var c = hit.GetContact(i);
            if (keels.TryGetValue(c.thisCollider, out var lashed) && lashed != null)
            {
                lashed.Touch(hit, c.point);
                pushedHull ??= lashed;
            }
            else if (!own) { own = true; ownAt = c.point; }
        }
        if (pushedHull != null && !own && hit.rigidbody == null) pushedHull.groundPush += GroundPush(hit);
        if (own) Touch(hit, ownAt);
    }

    Vector3 groundPush;

    static Vector3 GroundPush(Collision hit)
    {
        var normal = hit.GetContact(0).normal;
        if (Vector3.Dot(normal, Vector3.up) < 0f) normal = -normal;
        return normal * (hit.impulse.magnitude / Mathf.Max(GameClock.PhysicsStep, 1e-4f));
    }

    void Touch(Collision hit, Vector3 at)
    {
        if (Resting && hit.rigidbody != null && !hit.rigidbody.isKinematic) wakeAsked = true;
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
            Bilge.holed += Bilge.HoledBy(StruckBy);
            Tell($"Struck {what} at {StruckBy * 1.944f:0} knots: the hull is holed ({Bilge.holed:0.0} L/s)");
        }
        else Tell($"Ran onto {what} at {StruckBy * 1.944f:0} knots");
    }

    // The anchor: its stone on the deck, or on its line in the water; the line from the bow to it.
    void ShowAnchor()
    {
        if (anchorStone == null) return;
        if (ShowCone()) return;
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

    bool ShowCone()
    {
        if (cone == null) return false;
        bool streamed = ConeOnLine && SeaAnchor.Out > 0.01f;
        if (!streamed)
        {
            cone.localPosition = coneRest;
            cone.localRotation = Quaternion.identity;
            cone.localScale = Vector3.one * ConeStowed;
            return false;
        }
        anchorStone.localPosition = anchorRest;
        anchorLine.enabled = true;
        var post = transform.TransformPoint(Anchor.cleat);
        var from = transform.TransformPoint(SeaAnchor.stem);
        var to = SeaAnchor.Cone - from;
        float far = to.magnitude;
        cone.position = SeaAnchor.Cone;
        cone.rotation = Quaternion.LookRotation(far > 1e-3f ? to / far : transform.forward, Vector3.up);
        float mouth = Mathf.Sqrt(Mathf.Max(design.seaAnchorArea, 0.01f) / Mathf.PI);
        cone.localScale = new Vector3(mouth, mouth, mouth * ConeLong) / Mathf.Max(transform.lossyScale.x, 1e-3f);
        float slack = SeaAnchor.Taut ? 0f : Mathf.Max(0f, SeaAnchor.Out - far);
        anchorLine.SetPosition(0, post);
        for (int i = 1; i < 8; i++)
        {
            float f = (i - 1) / 6f;
            anchorLine.SetPosition(i, Vector3.Lerp(from, SeaAnchor.Cone, f) + Vector3.down * (Mathf.Sin(f * Mathf.PI) * Mathf.Min(slack * 0.45f, 6f)));
        }
        return true;
    }

    const float ConeLong = 1.6f, ConeStowed = 0.22f;

    static Mesh coneMesh;

    static Mesh ConeMesh()
    {
        if (coneMesh != null) return coneMesh;
        const int Sides = 16;
        var v = new Vector3[Sides * 2 * 2];
        var t = new int[Sides * 6];
        for (int i = 0; i < Sides; i++)
        {
            float a = i * Mathf.PI * 2f / Sides, b = (i + 1) * Mathf.PI * 2f / Sides;
            var ra = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
            var rb = new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0f);
            var tip = new Vector3(0f, 0f, 1f);
            int k = i * 4;
            v[k] = ra; v[k + 1] = rb; v[k + 2] = tip; v[k + 3] = tip;
            t[i * 6] = k; t[i * 6 + 1] = k + 2; t[i * 6 + 2] = k + 1;
            t[i * 6 + 3] = k; t[i * 6 + 4] = k + 1; t[i * 6 + 5] = k + 3;
        }
        coneMesh = new Mesh { name = "Sea anchor cone", vertices = v, triangles = t };
        coneMesh.RecalculateNormals();
        coneMesh.RecalculateBounds();
        return coneMesh;
    }

    void BuildCone(Transform look)
    {
        if (design.seaAnchorArea <= 0f) return;
        SeaAnchor.cleat = Anchor.cleat;
        var go = new GameObject("Sea anchor");
        go.transform.SetParent(look, false);
        go.AddComponent<MeshFilter>().sharedMesh = ConeMesh();
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = BuildingKit.Of(KitLook.Cloth) is { } cloth ? cloth : trimMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.TwoSided;
        coneRest = Anchor.cleat + new Vector3(0f, -0.2f, -0.45f);
        cone = go.transform;
        cone.localPosition = coneRest;
        cone.localScale = Vector3.one * ConeStowed;
    }

    void Tell(string news)
    {
        News = news;
        NewsAt = GameClock.Time;
    }

    // The mast goes over the side, to leeward, and the sail with it.
    public void BreakMast()
    {
        Step.BreakMast();
        brokenLee = Vector3.Dot(Sail.Force, transform.right) >= 0f ? 1f : -1f;
        if (rig != null) rig.localRotation = Quaternion.Euler(0f, 0f, -brokenLee * 70f);
        FollowRigs(GameClock.Step);
        Tell("The mast broke! Step a spare spar in its place.");
    }

    /// <summary>A spar stepped in place of a broken mast: the sail goes back on it, furled.</summary>
    public void StepMast()
    {
        Step.StepMast(ClothArea);
        if (rig != null) rig.localRotation = Quaternion.identity;
        FollowRigs(GameClock.Step);
        Tell("A new mast. Raise the sail on the halyard.");
    }

    float brokenLee = 1f;

    public void Fit(SailCloth cloth)
    {
        if (cloth == Cloth || design.sailArea <= 0f) return;
        Cloth = cloth;
        Step.MastStrength = design.MastStrengthUnder(cloth);
        if (!MastBroken) foreach (var s in Step.Sails) s.area = ClothArea / Step.Sails.Length;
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

    void Update()
    {
        using var cost = Cost.Of("Boat.Update");
        if (Stowed) return;
        ShowHandles();
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("Boat.LateUpdate");
        if (Stowed) return;
        if (Resting && !remote && restShown++ > 5)
        {
            ShowPainter();
            if (Bilge != null && Bilge.Floored)
            {
                Bilge.Still(transform.InverseTransformDirection(Vector3.down));
                ShowBilge();
            }
            if (sailVisual != null)
            {
                ShowPennant();
                FollowPennants();
            }
            return;
        }
        ShowBilge();
        ShowAnchor();
        ShowPainter();
        if (sailVisual == null) return;
        // The boom swings on its sheet; a luffing sail shakes it a little (a steady shake, not a random one).
        float flutter = Sail.Luffing ? Mathf.Sin(GameClock.Time * 23f) * 2f + Mathf.Sin(GameClock.Time * 37f) * 1f : 0f;
        boomVisual.localRotation = Quaternion.Euler(0f, -(Sail.Boom + flutter), 0f);
        sailOwed += GameClock.Step;
        bool shape = SailSeen();
        if (shape) ShapeSail(sailOwed);
        ShowPennant();
        FollowRigs(shape ? sailOwed : -1f);
        if (shape) sailOwed = 0f;
        SailsShaped += shape ? 1 : 0;
        SailsSkipped += shape ? 0 : 1;
    }

    public const float SailsNear = 300f;
    public const int FarSailsEvery = 4;
    public static int SailsShaped, SailsSkipped;

    float sailOwed;
    Renderer sailRenderer;

    bool SailSeen()
    {
        if (sailRenderer == null && sailVisual != null) sailRenderer = sailVisual.GetComponent<Renderer>();
        if (sailRenderer != null && !sailRenderer.isVisible) return false;
        var cam = Camera.main;
        if (cam == null || (cam.transform.position - transform.position).sqrMagnitude < SailsNear * SailsNear) return true;
        return (GameClock.Frame + GetInstanceID()) % FarSailsEvery == 0;
    }

    void ShowPennant()
    {
        var w = PennantWind();
        if (w.magnitude > PennantTurnsFrom) pennantWay = w.normalized;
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
        if (Bilge.Floored)
        {
            if (remote) Bilge.Still(transform.InverseTransformDirection(Vector3.down));
            ShowWaterOnTheFloor();
            return;
        }
        var (height, width, length) = Bilge.Surface;
        var c = Bilge.Centre;
        bilgeVisual.position = transform.TransformPoint(new Vector3(c.x * 0.5f, height, c.z * 0.5f));
        var ahead = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
        bilgeVisual.rotation = Quaternion.LookRotation(ahead.sqrMagnitude > 1e-4f ? ahead : Vector3.forward, Vector3.up) * Quaternion.Euler(90f, 0f, 0f);
        float level = Mathf.Abs(Vector3.Dot(transform.up, Vector3.up)); // a level sheet in a heeled hull spans less of it
        bilgeVisual.localScale = new Vector3(width * level * 0.9f, length * 0.9f, 1f);
    }

    public float WaterSheet => bilgeVisual != null && bilgeVisual.gameObject.activeSelf ? transform.InverseTransformPoint(bilgeVisual.position).y : float.NaN;

    void ShowWaterOnTheFloor()
    {
        var b = Bilge;
        var middle = transform.TransformPoint(new Vector3(0f, b.FloorY, b.FloorMiddleZ));
        middle.y = transform.TransformPoint(b.SurfacePoint).y;
        bilgeVisual.position = middle;
        var ahead = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
        bilgeVisual.rotation = Quaternion.LookRotation(ahead.sqrMagnitude > 1e-4f ? ahead : Vector3.forward, Vector3.up) * Quaternion.Euler(90f, 0f, 0f);
        bilgeVisual.localScale = new Vector3(b.FloorWidth, b.FloorLength, 1f);
    }

    public float WheelTurn => Rudder != null ? ShipPlan.WheelTurn(Rudder.angle, Rudder.Most) : 0f;

    public (Vector3 a, Vector3 b, float worked) GripLine(Handle h, bool atRest = false)
    {
        var at = h.transform.position;
        switch (h.grip)
        {
            case Grip.Tiller when design.wheel:
            {
                var spoke = transform.TransformPoint(ShipPlan.WheelGrip(WheelTurn));
                return (spoke, spoke, 0f);
            }
            case Grip.Tiller:
                return (tillerVisual != null ? tillerVisual.TransformPoint(new Vector3(0f, 0f, 0.4f * HandleSize)) : at, at, 0f);
            case Grip.Oar:
            {
                var oar = h.transform.parent;
                var inboard = new Vector3(-h.side, 0f, 0f);
                if (atRest) return (oar.parent.TransformPoint(oar.localPosition + h.Rest + inboard * (h.paddle ? PaddleLoom : OarLoom)), oar.parent.TransformPoint(oar.localPosition + h.Rest - inboard * 0.2f), 0f);
                return (oar.TransformPoint(h.Rest + inboard * (h.paddle ? PaddleLoom : OarLoom)), oar.TransformPoint(h.Rest - inboard * 0.2f), 0f);
            }
            case Grip.Sheet:
            {
                var line = h.side > 0 ? SheetOf(h.side) : sheetLine;
                var clew = line != null ? line.GetPosition(1) : at;
                var own = SailOf(h.side);
                return (at, Vector3.Lerp(at, clew, SheetHeld), own != null ? own.sheet * 0.02f - (h.side > 0 ? 0f : sheetBehind) : 0f);
            }
            case Grip.Halyard:
            {
                var look = h.transform.parent;
                var own = SailOf(h.side);
                return (look.TransformPoint(h.Rest - new Vector3(0f, 0.45f, 0f)), look.TransformPoint(h.Rest + new Vector3(0f, 1.1f, 0f)), own != null ? own.set * SailHeight - (h.side > 0 ? 0f : setBehind) : 0f);
            }
            case Grip.Anchor:
            {
                if (ConeOnLine && SeaAnchor.Out > 0f)
                {
                    var toCone = SeaAnchor.Cone - at;
                    return (at, at + (toCone.sqrMagnitude > 1e-4f ? toCone.normalized : transform.forward) * 0.9f, SeaAnchor.Out - outBehind);
                }
                var anchor = Anchor;
                if (anchor == null || anchor.Out <= 0f) return (at, at, 0f);
                var toStone = anchor.Stone - at;
                return (at, at + (toStone.sqrMagnitude > 1e-4f ? toStone.normalized : transform.forward) * 0.9f, anchor.Out - outBehind);
            }
            default:
                var held = at + Vector3.up * Grips.CarryOver;
                return (held, held, 0f);
        }
    }

    const float OarLoom = 0.45f, PaddleLoom = 0.15f, SheetHeld = 0.3f;
    public const float RowingPlaceHigh = 0.1f, RowingSeatAft = 0.45f;

    public Handle RowingPlace => Handles.Find(h => h.grip == Grip.Rowing);

    public Handle OarOn(int side) => Handles.Find(h => h.grip == Grip.Oar && h.side == side);

    float HandleSize => Mathf.Clamp(design.length / 6f, 0.7f, 1.6f);

    // The tiller swings with the rudder; an oar sweeps with the stroke while it's pulled; the sheet runs
    // from its hand to the boom's end.
    float strokeBehind, sheetBehind, setBehind, outBehind, bailBehind, strokeWas, sheetWas, setWas, outWas, clockWas;
    bool paced;

    public float ShownStroke => Oars != null ? Mathf.Repeat(Oars.Stroke - strokeBehind, 1f) : 0f;

    public float ShownBailClock => GameClock.Time - bailBehind;

    public float BailDip(bool bailing) => bailing && Bilge != null ? Mathf.Abs(Mathf.Sin(ShownBailClock * Mathf.PI / Bilge.scoopPeriod)) * Grips.BailDip : 0f;

    public float Floor => CrewSums.Floor(design);

    public bool CrewSeated
    {
        get
        {
            if (Crew.Count == 0) return false;
            foreach (var c in Crew)
                if (!(c is ICrewMember m && m.Seated)) return false;
            return true;
        }
    }

    void KeepPace()
    {
        float stroke = Oars != null ? Oars.Strokes : 0f, sheet = Sail != null ? Sail.sheet * 0.02f : 0f, set = Sail != null ? Sail.set * SailHeight : 0f, line = Anchor != null ? (ConeOnLine ? SeaAnchor.Out : Anchor.Out) : 0f;
        if (paced)
        {
            float times = GameClock.Multiplier > 1f && CrewSeated ? GameClock.Multiplier : 1f, real = GameClock.FrameTookSeconds;
            strokeBehind = CrewSums.Behind(strokeBehind, stroke >= strokeWas ? stroke - strokeWas : stroke, 1f, times, real);
            sheetBehind = CrewSums.Behind(sheetBehind, sheet - sheetWas, Grips.Stroke, times, real);
            setBehind = CrewSums.Behind(setBehind, set - setWas, Grips.Stroke, times, real);
            outBehind = CrewSums.Behind(outBehind, line - outWas, Grips.Stroke, times, real);
            bailBehind = CrewSums.Behind(bailBehind, GameClock.Time - clockWas, Bilge != null ? Bilge.scoopPeriod : 0f, times, real);
        }
        paced = true;
        strokeWas = stroke;
        sheetWas = sheet;
        setWas = set;
        outWas = line;
        clockWas = GameClock.Time;
    }

    void ShowHandles()
    {
        KeepPace();
        if (tillerVisual != null) tillerVisual.localRotation = Quaternion.Euler(0f, -Rudder.angle, 0f);
        for (int i = 0; i < 2; i++)
        {
            if (oarVisual[i] == null) continue;
            float effort = i == 0 ? Oars.port : Oars.starboard;
            float sweep = Mathf.Abs(effort) > 0.01f ? Mathf.Sin(ShownStroke * 2f * Mathf.PI) * 30f * Mathf.Sign(effort) : 0f;
            oarVisual[i].localRotation = Quaternion.Euler(0f, (i == 0 ? 1f : -1f) * sweep, 0f);
        }
        if (ShipWalk.Walks(design) && design.squareSail)
        {
            ShipSheets();
            return;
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
        foreach (var o in otherRigs)
        {
            if (o.sheet == null || o.boom == null || o.points == null) continue;
            var cleat = o.sheet.transform.position;
            o.sheet.SetPosition(0, cleat);
            if (!design.squareSail)
            {
                o.sheet.SetPosition(1, o.boom.TransformPoint(new Vector3(0f, SailFoot, -SailWidth)));
                continue;
            }
            var port = o.boom.TransformPoint(o.points[0]);
            var starboard = o.boom.TransformPoint(o.points[SailAcross]);
            o.sheet.SetPosition(1, (port - cleat).sqrMagnitude < (starboard - cleat).sqrMagnitude ? port : starboard);
        }
    }

    void ShipSheets()
    {
        if (sheetLine != null && boomVisual != null && sailPoints != null)
        {
            bool set = Sail.set >= furledDrawn;
            Sheet(sheetLine, boomVisual.TransformPoint(sailPoints[0]), set);
            if (otherSheet != null) Sheet(otherSheet, boomVisual.TransformPoint(sailPoints[SailAcross]), set);
        }
        for (int i = 0; i < otherRigs.Count; i++)
        {
            var o = otherRigs[i];
            if (o.sheet == null || o.boom == null || o.points == null) continue;
            var cleat = o.sheet.transform.position;
            var port = o.boom.TransformPoint(o.points[0]);
            var starboard = o.boom.TransformPoint(o.points[SailAcross]);
            Sheet(o.sheet, (port - cleat).sqrMagnitude < (starboard - cleat).sqrMagnitude ? port : starboard, SailOf(i + 1).set >= furledDrawn);
        }
    }

    void Sheet(LineRenderer line, Vector3 clew, bool set)
    {
        if (line.enabled != set) line.enabled = set;
        line.SetPosition(0, transform.TransformPoint(ShipPlan.SheetBlock(design, transform.InverseTransformPoint(clew))));
        line.SetPosition(1, clew);
    }

    LineRenderer SheetOf(int mast) => mast >= 1 && mast - 1 < otherRigs.Count ? otherRigs[mast - 1].sheet : null;

    // The sail's cloth, each frame: held along the mast and its spars, and between them the wind
    // fills it. How full goes by the push on it for its size (it puffs out in a gust and falls slack
    // in a lull, a moment behind the wind); with no wind it hangs in folds; luffing, waves run back
    // through it from the mast; reefed, the yard comes down and there is less of it. For the eye
    // only: the push on the boat is Sail's own. A steady motion from the clock, nothing random (D2).
    void ShapeSail(float dt) => ShapeSail(Sail, sailMesh, sailPoints, boomVisual, yardVisual, ref sailFill, ref sailShiver, ref yardAhead, dt);

    void ShapeSail(Sail sail, Mesh mesh, Vector3[] points, Transform boom, Transform yard, ref float fill, ref float shiver, ref float yardSide, float dt)
    {
        if (mesh == null || sail == null) return;
        float set = Mathf.Max(sail.set, 0.02f), wide = SailWidth, tall = SailHeight * set;
        // The push across the sail, in the boom's frame, as a pressure (N/m^2): a fresh breeze fills it.
        float across = Vector3.Dot(sail.Force, boom.right);
        float pressure = across / Mathf.Max(ClothArea / Masts * set, 0.1f);
        float want = Mathf.Sign(pressure) * Mathf.Clamp01(Mathf.Abs(pressure) / 22f);
        if (MastBroken || sail.set < 0.01f) want = 0f;
        float k = dt <= 0f ? 1f : 1f - Mathf.Exp(-dt / 0.22f);
        fill = Mathf.Lerp(fill, want, k);
        shiver = Mathf.Lerp(shiver, sail.Luffing ? 1f : 0f, dt <= 0f ? 1f : 1f - Mathf.Exp(-dt / 0.3f));
        float full = Mathf.Abs(fill), side = fill >= 0f ? 1f : -1f;
        if (sail.set < Mathf.Min(furledDrawn, 0.01f) && full < 0.001f && shiver < 0.001f)
        {
            if (!stillFurled.Add(mesh)) return;
        }
        else stillFurled.Remove(mesh);
        float slack = 1f - full;
        float time = (float)(GameClock.Now % 1000.0);
        float wind = Mathf.Clamp01(sail.ApparentWind.magnitude / 12f);
        bool square = design.squareSail;
        // A square sail's yard hangs on the mast's forward side, and the cloth with it: the mast is
        // behind the sail seen from ahead. Blown back against the mast (the wind from ahead: aback),
        // the cloth can't pass through it: it lies on the mast down its middle and bellies either side.
        // (Which way along the sail's own x is toward the bow. Kept until the yard has properly swung
        // round: with the yard near fore and aft it is neither, and the cloth and the yard once jumped
        // from one side of the mast to the other and back every frame.)
        float toBow = Vector3.Dot(boom.right, transform.forward);
        if (Mathf.Abs(toBow) > 0.2f) yardSide = toBow > 0f ? 1f : -1f;
        float ahead = yardSide;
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
                x += shiver * wide * 0.07f * (0.3f + 0.7f * wind) * free * (Mathf.Sin(u * 11f - time * 17f + v * 2.5f) + 0.5f * Mathf.Sin(u * 19f - time * 29f - v * 4f));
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
                points[j * (SailAcross + 1) + i] = new Vector3(x + clear, SailFoot + tall * v - droop + lift, -wide * along * drawn);
            }
        mesh.vertices = points;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        if (yard != null) yard.localPosition = new Vector3(clear, SailFoot + tall, square ? 0f : -wide * 0.5f);
    }

    float MastWidth => 0.08f * Mathf.Max(1f, design.beam * 0.4f);
    const float DeckIn = 0.82f;

    static Mesh DeckUp(Mesh lid)
    {
        lid.RecalculateNormals();
        var n = lid.normals;
        float up = 0f;
        foreach (var v in n) up += v.y;
        if (up < 0f)
        {
            var t = lid.triangles;
            for (int i = 0; i < t.Length; i += 3) (t[i + 1], t[i + 2]) = (t[i + 2], t[i + 1]);
            lid.triangles = t;
            lid.RecalculateNormals();
        }
        lid.uv = System.Array.ConvertAll(lid.vertices, v => new Vector2(v.x * 0.5f, v.z * 0.5f));
        return lid;
    }

    int Masts => Mathf.Max(1, design.masts);
    float SailHeight => Mathf.Sqrt(design.sailArea / Masts) * (design.squareSail ? 1f : 1.25f);
    float SailWidth => ClothArea / Masts / Mathf.Max(SailHeight, 0.01f);

    sealed class OtherRig
    {
        public Transform rig, boom, yard, pennant;
        public Mesh mesh;
        public Vector3[] points;
        public float fill, shiver, ahead = 1f;
        public LineRenderer sheet;
    }

    readonly List<OtherRig> otherRigs = new();
    readonly List<LineRenderer> otherSheets = new();

    void OtherRigs(Transform look)
    {
        foreach (var o in otherRigs)
        {
            if (o.rig != null) Gone(o.rig.gameObject);
            if (o.mesh != null) Gone(o.mesh);
        }
        otherRigs.Clear();
        if (rig == null) return;
        for (int m = 1; m < Masts; m++)
        {
            var copy = Instantiate(rig.gameObject, look).transform;
            copy.name = "Rig " + (m + 1);
            copy.localPosition = rig.localPosition + new Vector3(0f, 0f, BoatStep.MastOffset(design, m));
            var o = new OtherRig { rig = copy, boom = copy.Find("Boom"), yard = copy.Find("Boom/Yard"), pennant = copy.Find("Pennant"), sheet = m - 1 < otherSheets.Count ? otherSheets[m - 1] : null };
            var cloth = copy.Find("Boom/Sail");
            if (cloth != null && sailMesh != null)
            {
                o.mesh = Instantiate(sailMesh);
                o.mesh.name = "Sail cloth " + (m + 1);
                o.mesh.hideFlags = HideFlags.DontSave;
                o.mesh.MarkDynamic();
                o.points = (Vector3[])sailPoints.Clone();
                cloth.GetComponent<MeshFilter>().sharedMesh = o.mesh;
            }
            otherRigs.Add(o);
        }
    }

    void FollowPennants()
    {
        foreach (var o in otherRigs)
            if (o.pennant != null) o.pennant.localRotation = pennant.localRotation;
    }

    void FollowRigs(float shaped)
    {
        for (int i = 0; i < otherRigs.Count; i++)
        {
            var o = otherRigs[i];
            if (o.rig == null) continue;
            o.rig.localRotation = rig.localRotation;
            var own = MastCount > i + 1 ? SailOf(i + 1) : null;
            if (o.boom != null && own != null && o.mesh != null)
            {
                if (shaped >= 0f) ShapeOther(i, o, own, shaped);
            }
            else
            {
                if (o.boom != null) o.boom.localRotation = boomVisual.localRotation;
                if (o.yard != null && yardVisual != null) o.yard.localPosition = yardVisual.localPosition;
            }
            if (o.pennant != null && pennant != null) o.pennant.localRotation = pennant.localRotation;
        }
    }

    void ShapeOther(int i, OtherRig o, Sail own, float shaped)
    {
        float flutter = own.Luffing ? Mathf.Sin(GameClock.Time * 23f + i) * 2f + Mathf.Sin(GameClock.Time * 37f + i) * 1f : 0f;
        o.boom.localRotation = Quaternion.Euler(0f, -(own.Boom + flutter), 0f);
        ShapeSail(own, o.mesh, o.points, o.boom, o.yard, ref o.fill, ref o.shiver, ref o.ahead, shaped);
    }

    public float SailCut(Vector3 from, Vector3 to)
    {
        float cut = 1f;
        if (sailMesh == null || sailPoints == null || sailVisual == null || !sailVisual.gameObject.activeInHierarchy) return cut;
        cut = Mathf.Min(cut, CutBy(sailVisual, from, to));
        foreach (var o in otherRigs)
        {
            var cloth = o.boom != null ? o.boom.Find("Sail") : null;
            if (cloth != null && cloth.gameObject.activeInHierarchy) cut = Mathf.Min(cut, CutBy(cloth, from, to));
        }
        return cut;
    }

    float CutBy(Transform cloth, Vector3 from, Vector3 to) =>
        Mathf.Min(1f, CrewSums.GridCut(cloth.InverseTransformPoint(from), cloth.InverseTransformPoint(to), sailPoints, SailAcross, SailUp));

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
            water.GetComponent<MeshRenderer>().sharedMaterial = design.levels && belowDeckWaterMaterial != null ? belowDeckWaterMaterial : waterMaterial != null ? waterMaterial : hullMaterial;
            water.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            bilgeVisual = water.transform;
            bilgeVisual.SetParent(look, true);
            water.SetActive(false);
        }

        if (design.deckBelow > 0f)
        {
            var deck = new GameObject("Deck");
            deck.transform.SetParent(look, false);
            deck.transform.localPosition = new Vector3(0f, -design.deckBelow, 0f);
            deck.transform.localScale = new Vector3(DeckIn, 1f, DeckIn + (1f - DeckIn) * 0.5f);
            deck.AddComponent<MeshFilter>().sharedMesh = DeckUp(HullShape.Lid(design));
            deck.AddComponent<MeshRenderer>().sharedMaterial = hullMaterial;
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
        mastLook = Round(rig, "Mast", trimMaterial, new Vector3(0f, (mastHeight - foot) * 0.5f, 0f), mastWidth, mastHeight - foot, Quaternion.identity);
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
        OtherRigs(look);
    }

    // What the crew's hands take hold of, each with a look: a tiller over the stern, an oar each side
    // amidships, the sheet's end aft, the halyard at the mast's foot, a bucket in the bottom.
    void BuildHandles(Transform look)
    {
        Handles.Clear();
        if (design.rowers <= 0 && design.sailArea <= 0f) return; // a float: nothing to hold
        float half = design.length * 0.5f, floor = design.awash ? 0.05f : design.deckBelow > 0f ? -design.deckBelow : -design.depth * 0.6f;
        float beamHalf = HullShape.HalfWidth(design, 0f);
        float size = HandleSize;

        // The tiller: a bar forward from the sternpost, turning with the rudder; held at its end.
        var pivot = new GameObject("Tiller").transform;
        pivot.SetParent(look, false);
        pivot.localPosition = new Vector3(0f, design.sheer + 0.05f, -half + 0.05f);
        tillerVisual = pivot;
        if (design.wheel) AddHandle(look, Grip.Tiller, 0, ShipPlan.WheelGrip(0f));
        else
        {
            Part(pivot, "Bar", trimMaterial, new Vector3(0f, 0f, 0.45f * size), new Vector3(0.05f, 0.05f, 0.9f * size));
            AddHandle(pivot, Grip.Tiller, 0, new Vector3(0f, 0f, 0.85f * size)).motor = design.motorPush > 0f;
        }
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
            AddHandle(oar, Grip.Oar, side, new Vector3(-side * 0.35f, 0.12f, 0f)).paddle = design.carved;
        }
        var place = new Vector3(0f, 0.05f, oarVisual[0].localPosition.z);
        AddHandle(look, Grip.Rowing, 0, place + Vector3.up * RowingPlaceHigh).paddle = design.carved;
        if (design.awash) Part(look, "Rowing seat", trimMaterial, place + new Vector3(0f, -0.02f, -RowingSeatAft), new Vector3(0.45f, 0.05f, 0.25f));

        if (design.sailArea > 0f)
        {
            sheetHandle = AddHandle(look, Grip.Sheet, 0, new Vector3(beamHalf * 0.5f, 0.05f, -half + Mathf.Min(1.4f, design.length * 0.25f)));
            Part(sheetHandle.transform, "Cleat", trimMaterial, Vector3.zero, new Vector3(0.12f, 0.05f, 0.05f));
            sheetLine = sheetHandle.gameObject.AddComponent<LineRenderer>();
            sheetLine.sharedMaterial = RopeLook;
            sheetLine.widthMultiplier = 0.02f;
            sheetLine.positionCount = 2;
            sheetLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            otherSheet = null;
            if (design.squareSail)
            {
                var second = new GameObject("Other sheet");
                second.transform.SetParent(look, false);
                otherSheet = second.AddComponent<LineRenderer>();
                otherSheet.sharedMaterial = RopeLook;
                otherSheet.widthMultiplier = 0.02f;
                otherSheet.positionCount = 2;
                otherSheet.useWorldSpace = true;
                otherSheet.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            var halyard = AddHandle(look, Grip.Halyard, 0, new Vector3(0.12f, floor + 0.7f, design.mastForward));
            Part(halyard.transform, "Line", RopeLook, Vector3.zero, new Vector3(0.03f, 0.25f, 0.03f));
            otherSheets.Clear();
            for (int m = 1; m < Masts; m++)
            {
                float at = design.mastForward + BoatStep.MastOffset(design, m);
                var sheet = AddHandle(look, Grip.Sheet, m, new Vector3((m % 2 == 1 ? 1f : -1f) * beamHalf * 0.5f, 0.05f, at - 1.6f));
                Part(sheet.transform, "Cleat", trimMaterial, Vector3.zero, new Vector3(0.12f, 0.05f, 0.05f));
                var line = sheet.gameObject.AddComponent<LineRenderer>();
                line.sharedMaterial = RopeLook;
                line.widthMultiplier = 0.02f;
                line.positionCount = 2;
                line.useWorldSpace = true;
                line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                otherSheets.Add(line);
                var raise = AddHandle(look, Grip.Halyard, m, new Vector3(0.12f, floor + 0.7f, at));
                Part(raise.transform, "Line", RopeLook, Vector3.zero, new Vector3(0.03f, 0.25f, 0.03f));
            }
        }

        if (!design.awash)
        {
            var bucket = AddHandle(look, Grip.Bucket, 0, new Vector3(-beamHalf * 0.3f, floor + 0.1f, -0.6f));
            bucket.carried = true;
            Round(bucket.transform, "Pail", trimMaterial, Vector3.zero, 0.2f, 0.22f, Quaternion.identity);
        }

        // The anchor: a stone at the bow, and its line on a post there for a hand to work.
        Anchor.cleat = new Vector3(0f, floor + 0.3f, design.AnchorPostForward);
        var post = AddHandle(look, Grip.Anchor, 0, Anchor.cleat);
        Round(post.transform, "Post", trimMaterial, new Vector3(0f, -0.12f, 0f), 0.09f, 0.4f, Quaternion.identity);
        Round(post.transform, "Coil", RopeLook, new Vector3(0f, -0.26f, 0f), 0.3f, 0.07f, Quaternion.identity);
        anchorRest = Anchor.cleat + new Vector3(Mathf.Min(0.35f, beamHalf * 0.4f), -0.14f, -0.15f);
        var stone = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        stone.name = "Anchor stone";
        Destroy(stone.GetComponent<Collider>());
        stone.transform.SetParent(look, false);
        stone.transform.localPosition = anchorRest;
        stone.transform.localScale = new Vector3(0.42f, 0.3f, 0.34f);
        if (BuildingKit.Of(KitLook.Stone) is { } kitStone) stone.GetComponent<MeshRenderer>().sharedMaterial = kitStone;
        else
        {
            stone.GetComponent<MeshRenderer>().sharedMaterial = trimMaterial;
            stone.GetComponent<MeshRenderer>().material.color = new Color(0.36f, 0.35f, 0.33f);
        }
        anchorStone = stone.transform;
        var rope = new GameObject("Anchor line");
        rope.transform.SetParent(look, false);
        anchorLine = rope.AddComponent<LineRenderer>();
        anchorLine.sharedMaterial = RopeLook;
        anchorLine.widthMultiplier = 0.035f;
        anchorLine.positionCount = 8;
        anchorLine.useWorldSpace = true;
        anchorLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        anchorLine.enabled = false;
        BuildCone(look);

        if (design.sailArea > 0f)
        {
            var peg = AddHandle(look, Grip.Peg, 0, design.wheel ? ShipPlan.Peg : new Vector3(-Mathf.Min(0.55f, beamHalf * 0.6f), design.sheer + 0.12f, -half + 0.5f * size));
            Round(peg.transform, "Peg", trimMaterial, new Vector3(0f, -0.06f, 0f), 0.05f, 0.24f, Quaternion.identity);
            pegLashing = Round(peg.transform, "Peg lashing", RopeLook, new Vector3(0.28f, 0.02f, 0f), 0.025f, 0.56f, Quaternion.Euler(0f, 0f, 90f));
            pegLashing.gameObject.SetActive(Pegged);
        }

        // The painter: a coil of line beside the anchor's post, its end made fast aboard; carried to a post on
        // the dock and let go looking at it, the boat is made fast there (B03).
        painterCleat = Anchor.cleat + new Vector3(-Mathf.Min(0.4f, beamHalf * 0.5f), -0.15f, -0.05f);
        painterRest = painterCleat + new Vector3(0f, -0.05f, -0.12f);
        painter = AddHandle(look, Grip.Painter, 0, painterRest);
        painter.carried = true;
        Round(painter.transform, "Painter coil", RopeLook, Vector3.zero, 0.26f, 0.06f, Quaternion.identity);
        var painterRope = new GameObject("Painter");
        painterRope.transform.SetParent(look, false);
        painterLine = painterRope.AddComponent<LineRenderer>();
        painterLine.sharedMaterial = RopeLook;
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

    public bool Pegged { get; private set; }
    bool pegByWheel, wheelWasHeld;
    readonly float[] trimmedByHandAt = { -100f, -100f, -100f };
    public const float HandTrimHolds = 1f;

    public int SailOrdered => Step != null && Step.Orders.Given ? Mathf.RoundToInt(Step.Orders.Wanted * 100f) : -1;
    public float SailWanted => Step != null && Step.Orders.Given ? Step.Orders.Wanted : -1f;
    public bool CrewRowing => Step != null && Step.CrewRowing;
    int orderShown = -1;

    public void TrimmedByHand(int mast) => trimmedByHandAt[Mathf.Clamp(mast, 0, trimmedByHandAt.Length - 1)] = GameClock.Time;

    public void ShowOrder(int order)
    {
        if (order == orderShown) return;
        var was = orderShown >= 0 ? WheelOrders.BandOf(orderShown / 100f) : (SailOrder)(-1);
        if (order >= 0 && Step != null) Step.Orders.Set(order / 100f);
        if (order >= 0 && WheelOrders.BandOf(order / 100f) != was) Tell(WheelOrders.Said(WheelOrders.BandOf(order / 100f)));
        orderShown = order;
    }

    void WorkTheWheel(float dt)
    {
        bool held = false;
        foreach (var c in Crew) held |= c.HasTiller;
        if (Step.HearTheWheel(dt)) Tell(WheelOrders.Said(Step.Orders.Order));
        orderShown = SailOrdered;
        if (Step.Orders.CastOffAsked)
        {
            Step.Orders.CastOff();
            if (TiedTo != null)
            {
                MakeFast(null, 0f);
                Debug.Log("WHEEL " + name + " cast off: " + WheelOrders.Said(Step.Orders.Order));
            }
        }
        if (wheelWasHeld && !held && Step.Orders.Given && TiedTo == null) HoldCourse();
        wheelWasHeld = held;
        for (int m = 0; m < Step.SailHeld.Length; m++)
        {
            bool hands = GameClock.Time - trimmedByHandAt[Mathf.Min(m, trimmedByHandAt.Length - 1)] < HandTrimHolds;
            foreach (var h in Handles) hands |= h.side == m && h.HeldBy != null && (h.grip == Grip.Sheet || h.grip == Grip.Halyard);
            Step.SailHeld[m] = hands;
        }
    }

    public void HoldCourse()
    {
        Peg(true);
        pegByWheel = true;
        Tell("Her crew hold her course.");
    }
    public float PegHeading { get; private set; }
    public string PegLetGo { get; private set; }
    Transform pegLashing;
    float pegLookAt = -1f;

    public void AskPeg()
    {
        if (remote && Shared != null) Shared.AskPeg(!Pegged);
        else Peg(!Pegged, Pegged ? "worked again" : null);
    }

    public void Peg(bool on, string why = null)
    {
        if (on == Pegged) return;
        Pegged = on;
        pegByWheel = false;
        PegHeading = PegPlan.Heading(transform.forward);
        PegLetGo = on ? null : why;
        if (!on) steer = 0f;
        ShowPeg(on);
        if (pegLashing != null) Sounds.Once("Peg: knock", pegLashing.position, 0.6f, 1f, 2f, 40f);
        if (on) Tell("The tiller lashed: the boat holds this heading.");
        else if (why == PegPlan.Land) Tell("The peg let go: land near.");
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, on ? "PEG {0} lashed at {1:0} deg" : "PEG {0} let go at {1:0} deg: {2}", name, PegPlan.Heading(transform.forward), why));
    }

    public void ShowCone(Vector3 at, float lineOut, bool taut)
    {
        if (Step == null) return;
        Step.ConeOnLine = lineOut > 0f;
        Step.SeaAnchor.Show(at, lineOut, taut);
    }

    public void ShowPeg(bool on)
    {
        if (pegLashing != null && pegLashing.gameObject.activeSelf != on) pegLashing.gameObject.SetActive(on);
        if (remote) Pegged = on;
    }

    void HoldPeg(ISea sea)
    {
        foreach (var c in Crew)
            if (c.HasTiller)
            {
                Peg(false, "the tiller taken");
                return;
            }
        if (!pegByWheel && GameClock.Time >= pegLookAt)
        {
            pegLookAt = GameClock.Time + PegPlan.CheckEvery;
            var at = transform.position;
            if (PegPlan.LandNear(new Vector2(at.x, at.z), bedAt, sea.Level))
            {
                Peg(false, PegPlan.Land);
                return;
            }
        }
        float now = PegPlan.Heading(transform.forward);
        steer = PegPlan.Steer(PegHeading, now, Body.angularVelocity.y * Mathf.Rad2Deg);
        foreach (var b in Root.Craft)
            for (int m = 0; m < b.MastCount; m++) if (b.SailOf(m) != null) b.SailOf(m).sheet = Mathf.MoveTowards(b.SailOf(m).sheet, b.SailOf(m).BestSheet(), 40f * GameClock.PhysicsStep);
    }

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
        h.Boat = this;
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
        crossBeamLog = n > 1 ? d : 0f;
        for (int i = 0; i < 2 && n > 1; i++)
            Round(look, "Cross beam", hullMaterial, new Vector3(0f, d * 0.12f, design.length * (i == 0 ? -0.32f : 0.32f)),
                d * 0.5f, design.beam * 1.04f, Quaternion.Euler(0f, 0f, 90f));
    }

    float crossBeamLog;
    Transform mastLook;

    public Vector3 AwayFromMast(Vector3 local, float room)
    {
        if (mastLook == null || !mastLook.gameObject.activeInHierarchy) return local;
        var mast = transform.InverseTransformPoint(mastLook.position);
        if (IntoMast(transform.TransformPoint(new Vector3(local.x, mast.y, local.z)), room) <= 0f) return local;
        var off = new Vector2(local.x - mast.x, local.z - mast.z);
        if (off.sqrMagnitude < 1e-6f) off = Vector2.down;
        off = off.normalized * (room + mastLook.lossyScale.x * 0.5f);
        return new Vector3(mast.x + off.x, local.y, mast.z + off.y);
    }

    public float IntoMast(Vector3 world, float radius)
    {
        if (mastLook == null || !mastLook.gameObject.activeInHierarchy) return float.NegativeInfinity;
        var p = mastLook.InverseTransformPoint(world);
        if (Mathf.Abs(p.y) > 1f) return float.NegativeInfinity;
        var size = mastLook.lossyScale;
        return 0.5f * size.x + radius - new Vector2(p.x * size.x, p.z * size.z).magnitude;
    }

    public Vector3 OffCrossBeams(Vector3 world, float round, Vector3 ahead) => transform.TransformPoint(AwayFromCrossBeams(transform.InverseTransformPoint(world), round, transform.InverseTransformPoint(world + ahead).z));

    public Vector3 AwayFromCrossBeams(Vector3 local, float room, float toward = float.NaN)
    {
        if (crossBeamLog <= 0f || Mathf.Abs(local.x) > design.beam * 0.52f + room) return local;
        float r = crossBeamLog * 0.25f + room;
        for (int i = 0; i < 2; i++)
        {
            float middle = design.length * (i == 0 ? -0.32f : 0.32f), dz = local.z - middle;
            if (Mathf.Abs(dz) < r) local.z = middle + ((float.IsNaN(toward) ? dz : toward - middle) < 0f ? -r : r);
        }
        return local;
    }

    public float CrossBeamTopOver(Vector3 world, float round = 0f)
    {
        if (crossBeamLog <= 0f) return float.NegativeInfinity;
        var p = transform.InverseTransformPoint(world);
        if (Mathf.Abs(p.x) > design.beam * 0.52f) return float.NegativeInfinity;
        float r = crossBeamLog * 0.25f + round, top = float.NegativeInfinity;
        for (int i = 0; i < 2; i++)
        {
            float dz = p.z - design.length * (i == 0 ? -0.32f : 0.32f);
            if (Mathf.Abs(dz) < r) top = Mathf.Max(top, crossBeamLog * 0.12f + Mathf.Sqrt(r * r - dz * dz));
        }
        return float.IsNegativeInfinity(top) ? top : transform.TransformPoint(new Vector3(p.x, top, p.z)).y;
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

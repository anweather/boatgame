using System.Collections.Generic;
using UnityEngine;

// A boat from its design (BoatDesign), put together from its parts (R28), each in a file of its own: the hull afloat
// (BoatAfloat: its body, weight, rest, mooring and the ground), the lashing (BoatLashing), the rig (BoatRig: the mast,
// the sails drawn, the pennant), the oars (BoatRowing), the crew's orders (BoatHelm: the helm and the oar place, the
// peg), the sharing between machines (BoatSharing), the look (BoatLook) and the gear hands take hold of (BoatGear).
// Each physics step it hands the crew's work to its step (BoatStep), which pushes the body.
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

    [Header("At the helm")]
    [Tooltip("Rowing: -1 back water .. 1 full ahead.")]
    [Range(-1f, 1f)] public float row;
    [Tooltip("The motor, if it has one: -1 full astern .. 1 full ahead.")]
    [Range(-1f, 1f)] public float throttle;
    [Tooltip("Steering: -1 to port .. 1 to starboard (the rudder, and the oars when rowing).")]
    [Range(-1f, 1f)] public float steer;
    [Tooltip("How many of the crew are bailing.")]
    public int bailing;

    [Header("Strength")]
    [Tooltip("The most bending a lashed beam takes (N m).")]
    public float beamStrength = 800f;

    [Tooltip("A copy of a boat another machine runs (Net/NetBoat): it is moved and shown, and feels no water here.")]
    [System.NonSerialized] public bool remote;

    BoatAfloat afloat;
    BoatLashing lashing;
    BoatRig rig;
    BoatRowing rowing;
    BoatHelm helm;
    BoatSharing sharing;
    BoatLook look;
    BoatGear gear;
    BoatHarpoon harpoon;
    BoatOnSand onSand;

    public BoatAfloat Afloat => afloat ??= new BoatAfloat(this);
    public BoatLashing Lashing => lashing ??= new BoatLashing(this);
    public BoatRig Rig => rig ??= new BoatRig(this);
    public BoatRowing Rowing => rowing ??= new BoatRowing(this);
    public BoatHelm Helm => helm ??= new BoatHelm(this);
    public BoatSharing Sharing => sharing ??= new BoatSharing(this);
    public BoatLook Look => look ??= new BoatLook(this);
    public BoatGear Gear => gear ??= new BoatGear(this);
    public BoatHarpoon Harpoon => harpoon ??= new BoatHarpoon(this);
    public BoatOnSand OnSand => onSand ??= new BoatOnSand(this);

    public BoatStep Step { get; private set; }
    public Sail Sail => Step?.Sail;
    [System.NonSerialized] public int bareYards;

    public bool YardBare(int mast) => (bareYards >> mast & 1) != 0;

    void KeepsBareYardsBare()
    {
        for (int m = 0; bareYards != 0 && m < MastCount; m++)
            if (YardBare(m)) SailOf(m).set = 0f;
    }

    public int MastCount => Step != null ? Step.Sails.Length : 1;
    public Sail SailOf(int mast) => Step == null ? null : Step.Sails[Mathf.Clamp(mast, 0, Step.Sails.Length - 1)];

    public void SetSails(float set)
    {
        if (Step != null) Step.SetAll(set);
    }

    public Oars Oars => Step?.Oars;
    public Motor Motor => Step?.Motor;
    public Anchor Anchor => Step?.Anchor;
    public Rudder Rudder => Step?.Rudder;
    public Bilge Bilge => Step?.Bilge;
    public SeaAnchor SeaAnchor => Step?.SeaAnchor;
    public Hull Hull { get; private set; }
    public Rigidbody Body { get; internal set; }

    public BoatKeepings Keepings
    {
        get
        {
            var k = BoatKeepings.Of(Step, Helm.PegHeading, Helm.PegByWheel, Body != null ? Body.linearVelocity : Vector3.zero, Body != null ? Body.angularVelocity : Vector3.zero);
            if (Harpoon.Fitted) Harpoon.Into(ref k);
            if (OnSand.Able) OnSand.Into(ref k);
            return k;
        }
    }

    public void Keep(BoatKeepings kept)
    {
        kept.Into(Step);
        Helm.KeepPeg(kept.pegHeading, kept.pegByWheel);
        if (Harpoon.Fitted) Harpoon.Keep(kept);
        OnSand.Hear(kept);
        OnSand.Lay(kept.sand, transform.position, transform.rotation);
        if (Body == null || Body.isKinematic) return;
        Body.linearVelocity = kept.going;
        Body.angularVelocity = kept.spin;
    }

    public Boat LashedTo { get; internal set; }
    public Boat Root => LashedTo != null ? LashedTo : this;
    public CraftSet Craft => new CraftSet(this);

    public readonly List<ICrew> Crew = new();
    public readonly List<Loose> Cargo = new();
    public readonly List<(float mass, Vector3 at)> Passengers = new();
    public readonly List<Handle> Handles = new();

    public float Floor => CrewSums.Floor(design);

    public string News { get; private set; }
    public float NewsAt { get; private set; } = -100f;

    internal void Tell(string news)
    {
        News = news;
        NewsAt = GameClock.Time;
    }

    bool stowed;
    public bool Stowed => LashedTo != null ? LashedTo.Stowed : stowed;
    readonly List<Renderer> hidden = new();
    readonly List<Collider> unsolid = new();
    readonly List<Hull> stilled = new();

    public void KeepHidden(Renderer r)
    {
        hidden.Remove(r);
        r.enabled = false;
    }

    public void HideWhileStowed()
    {
        if (!stowed) return;
        foreach (var r in GetComponentsInChildren<Renderer>(true)) if (r.enabled) { r.enabled = false; hidden.Add(r); }
    }

    public void Stow(bool stow)
    {
        if (stow == stowed) return;
        Afloat.Unrested();
        Afloat.WaitsNoMore();
        OnSand.Forget();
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

    internal UnityBody forces;
    SummedBody summedForces;
    Vector3[] seaFlow;
    System.Func<Vector3, float> seaHeightAt;
    internal System.Func<Vector2, float> bedAt;
    System.Func<Vector3, Vector3> windAt;
    internal static Islands islands;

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
        bedAt = xz => islands != null ? islands.GroundBelow(new Vector3(xz.x, 1f, xz.y)) : -1000f;
        windAt = at => theSea.WindAt(at);
        Hull = GetComponent<Hull>();
        Build();
        transform.position += Vector3.up * design.depth * 0.4f;
    }

    void OnEnable() => Every<Boat>.Join(this);

    void OnDisable() => Every<Boat>.Leave(this);

    void Start()
    {
        if (stowedAtStart) Stow(true);
    }

    public void Build()
    {
        var shape = HullShape.Build(design);
        Hull.SetShape(shape);
        Hull.summed = design.summedInWater;
        Hull.waterlineLength = design.WaterlineLength;

        if (!TryGetComponent(out MeshCollider collider)) collider = gameObject.AddComponent<MeshCollider>();
        collider.sharedMesh = HullShape.Collider(design);
        collider.convex = true;
        collider.sharedMaterial = BoatAfloat.WetWood;
        Afloat.SetUpBody();
        Hull.dragMass = design.mass;
        Hull.planingDrag = design.planingDrag;
        Hull.speedWall = design.speedWall;
        Hull.slips = design.slips;
        Hull.slipsAcross = design.slipsAcross;
        Step = new BoatStep(design, Rig.ClothArea, Hull.Water, Crew, forces, seaHeightAt, bedAt, windAt);
        if (ShipWalk.Walks(design)) foreach (var s in Step.Sails) s.Show(s.maxBoom);
        Step.seaHeightsAt = SeaHeights;
        Look.Build(shape);
    }

    void FixedUpdate()
    {
        using var cost = Cost.Of("Boat.FixedUpdate");
        var sea = theSea;
        if (!sea.Here) return;
        float dt = GameClock.PhysicsStep;
        KeepsBareYardsBare();
        if (Stowed)
        {
            Afloat.laid = true;
            if (!Body.isKinematic) Body.isKinematic = true;
            return;
        }
        if (remote)
        {
            Afloat.WaitsNoMore();
            Oars?.Keep(dt);
            return;
        }
        if (Afloat.Carry() || Afloat.WaitsForItsWater()) return;
        Harpoon.Step(dt, sea);
        if (WheelOrders.SailsFrom(design)) Helm.WorkTheWheel(dt);
        if (islands == null) islands = FindFirstObjectByType<Islands>();
        if (LashedTo == null && OnSand.Step(sea, dt)) return;
        if (Afloat.Settled)
        {
            if (!Afloat.Roused)
            {
                Afloat.Ride(sea);
                return;
            }
            Afloat.Stir();
        }
        if (LashedTo == null)
        {
            Afloat.Weigh();
            if (!Afloat.laid) Afloat.LayOnSea(sea);
            Lashing.Strain(dt);
        }

        Afloat.KeepFreeSpeed();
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
        Step.tied = Afloat.TiedTo != null;
        if (Step.tied) Step.post = Afloat.TiedTo.Top;
        Step.tieLength = Afloat.TieLength;
        Step.painterCleat = Gear.PainterCleat;
        if (Helm.Pegged) Helm.HoldPeg(sea);
        bool breaks = Step.Step(design, row, throttle, steer, bailing, manned, dt);
        if (summing)
        {
            summedForces.End();
            Step.body = forces;
        }
        if (breaks) Rig.BreakMast();
        Afloat.TakeShoves();
        if (Afloat.TiedTo != null)
        {
            Body.AddTorque(Berth.Upright(transform.up, Body.angularVelocity, dt), ForceMode.VelocityChange);
            Afloat.KeepWhereSheRested();
        }
        Afloat.RestWhenStill();
    }

    void OnCollisionEnter(Collision hit) => Touched(hit);
    void OnCollisionStay(Collision hit) => Touched(hit);

    void Touched(Collision hit)
    {
        HullTouched.Say(this, hit);
        Afloat.Touch(hit);
    }

    void Update()
    {
        using var cost = Cost.Of("Boat.Update");
        if (Stowed) return;
        OnSand.Sound();
        Rowing.KeepPace();
        Gear.ShowTiller();
        Rowing.ShowOars();
        Rig.ShowSheets();
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("Boat.LateUpdate");
        if (Stowed) return;
        Harpoon.Show();
        if (Afloat.Settled && !remote && Afloat.restShown++ > 5)
        {
            Gear.ShowPainter();
            if (Bilge != null && Bilge.Floored)
            {
                Bilge.Still(transform.InverseTransformDirection(Vector3.down));
                Look.ShowBilge();
            }
            Rig.ShowResting();
            return;
        }
        Look.ShowBilge();
        Gear.ShowAnchor();
        Gear.ShowPainter();
        Rig.ShowSail();
    }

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
    ISharedBoat ILandBoat.Shared => Sharing.Shared;
    Vector3 ILandBoat.MastFoot => Rig.MastFoot;
    bool ILandBoat.MastBroken => Rig.NeedsAMast;
    SailCloth ILandBoat.Cloth => Rig.Cloth;
    Bollard ILandBoat.TiedTo => Afloat.TiedTo;
    void ILandBoat.Spare(bool aboard) => Gear.Spare(aboard);
    void ILandBoat.BreakMast()
    {
        if (remote && Sharing.Shared is { IsSpawned: true } runner) runner.AskBreakMast();
        else Rig.BreakMast();
    }
    void ILandBoat.StepMast() => Rig.StepMast();
    void ILandBoat.LieToHerStone(float line) => Gear.LieToHerStone(line);
    bool ILandBoat.SailBurnt => Sail != null && Sail.Burnt > 0f;
    void ILandBoat.Fit(SailCloth cloth)
    {
        Rig.Fit(cloth);
        RaftFires.NewSail(this);
    }
    void ILandBoat.TakeInAnchors() => Gear.TakeInAnchors();
    void ILandBoat.ShowTie(Bollard post, float length) => Afloat.ShowTie(post, length);
    Vector3 ILandBoat.Floating(ISeaLevel sea, Vector3 at) => Afloat.Floating(sea, at);
    Quaternion ILandBoat.Level(ISeaLevel sea, Vector3 at, Quaternion turned) => Afloat.Level(sea, at, turned);
    void ILandBoat.LayOnSeaAgain() => Afloat.LayOnSeaAgain();
    void ILandBoat.Jump(Vector3 to, Quaternion turned) => Sharing.Jump(to, turned);
    void ILandBoat.Jumped() => Afloat.Jumped();
}

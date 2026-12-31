// A boat's hull afloat (R28, out of Boat): its body and weight, laid on the sea, resting and riding the swell while moored, shoved by hand, made fast to a post, and striking the ground.
using System.Collections.Generic;
using UnityEngine;

public sealed class BoatAfloat
{
    readonly Boat boat;

    public BoatAfloat(Boat boat) { this.boat = boat; }

    public const float GroundGrip = 0.3f;

    static PhysicsMaterial wetWood;
    internal static PhysicsMaterial WetWood => wetWood != null ? wetWood : wetWood = new PhysicsMaterial("Wet wood") { staticFriction = GroundGrip, dynamicFriction = GroundGrip * 0.8f, frictionCombine = PhysicsMaterialCombine.Minimum, bounceCombine = PhysicsMaterialCombine.Minimum };

    readonly Dictionary<object, (Vector3 force, Vector3 at, float until)> shoves = new();
    readonly List<object> shovesDone = new();

    public void Shove(object by, Vector3 force, Vector3 at) => shoves[by] = (force, at, GameClock.Time + 0.15f);

    public bool Shoved => shoves.Count > 0;

    internal void TakeShoves()
    {
        if (shoves.Count == 0) return;
        foreach (var s in shoves)
        {
            if (GameClock.Time > s.Value.until) { shovesDone.Add(s.Key); continue; }
            boat.Body.AddForceAtPosition(s.Value.force, s.Value.at);
        }
        foreach (var k in shovesDone) shoves.Remove(k);
        shovesDone.Clear();
    }

    public bool Settled { get; private set; }
    public bool Resting => Settled || Waits || boat.OnSand.Still;
    public bool Waits { get; private set; }
    public const float RestAfter = 15f, RestStill = 0.3f;
    Vector3 restAt;
    float restYaw, restAfloat, stillSince = -1f;
    internal int restShown;
    bool wakeAsked, keptAtRest;

    public float RestHeel { get; set; }

    internal void Unrested()
    {
        Settled = false;
        stillSince = -1f;
    }

    public System.Func<bool> LandWaits { private get; set; }

    internal bool WaitsForItsWater()
    {
        if (LandWaits != null && !LandWaits()) LandWaits = null;
        bool waits = LandWaits != null || CavesHere.Awaited(boat.Root.transform.position);
        if (!waits && !Waits) return false;
        bool changed = waits != Waits, still = waits || Settled || boat.OnSand.Still;
        Waits = waits;
        if (boat.Hull != null) boat.Hull.enabled = !still;
        if (boat.LashedTo != null) return waits;
        var body = boat.Body;
        if (still && !body.isKinematic) body.linearVelocity = body.angularVelocity = Vector3.zero;
        if (body.isKinematic != still) body.isKinematic = still;
        if (changed) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "BOAT the {0} at ({1:0.0}, {2:0.0}, {3:0.0}) {4}", boat.design.name, body.position.x, body.position.y, body.position.z, waits ? "lies still: the river under her is not here" : "floats again: the river is here"));
        return waits;
    }

    internal void WaitsNoMore()
    {
        if (!Waits) return;
        Waits = false;
        if (boat.Hull != null) boat.Hull.enabled = true;
    }

    public System.Func<(Vector3 at, Quaternion turn)?> Carried;

    internal bool Carry()
    {
        if (Carried == null) return false;
        var body = boat.Body;
        if (Carried() is not { } to)
        {
            Carried = null;
            Settle();
            return true;
        }
        if (boat.Hull != null) boat.Hull.enabled = false;
        if (!body.isKinematic) body.isKinematic = true;
        body.MovePosition(to.at);
        body.MoveRotation(to.turn);
        return true;
    }

    public void Settle()
    {
        var body = boat.Body;
        if (boat.Stowed || boat.remote || boat.LashedTo != null || body == null) return;
        Weigh();
        Settled = true;
        restAt = boat.transform.position;
        restYaw = boat.transform.eulerAngles.y;
        restAfloat = boat.Hull != null && boat.Hull.Water.Loaded ? boat.Hull.Water.Afloat(body.mass) : 0f;
        restShown = 0;
        wakeAsked = false;
        keptAtRest = true;
        if (boat.Hull != null) boat.Hull.enabled = false;
        if (!body.isKinematic)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
        body.isKinematic = true;
        ridePlaced = false;
    }

    public void Stir()
    {
        stillSince = -1f;
        if (!Settled) return;
        Settled = false;
        wakeAsked = false;
        if (boat.Hull != null) boat.Hull.enabled = true;
        var body = boat.Body;
        if (body != null && !boat.remote && !boat.Stowed)
        {
            body.isKinematic = false;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
    }

    internal void KeepWhereSheRested()
    {
        if (!keptAtRest || Resting) return;
        if (Roused || boat.LashedTo != null)
        {
            keptAtRest = false;
            return;
        }
        var body = boat.Body;
        body.AddForce(Berth.Kept(body.position, body.linearVelocity, restAt), ForceMode.Acceleration);
        body.AddTorque(Vector3.up * Berth.KeptTurn(boat.transform.eulerAngles.y, body.angularVelocity.y, restYaw), ForceMode.Acceleration);
    }

    public Bollard HeldBy { get; set; }
    public bool Alongside => TiedTo != null && TiedTo == HeldBy;

    internal bool Roused => wakeAsked || !Alongside && (boat.Crew.Count > 0 || boat.Cargo.Count > 0 || shoves.Count > 0) || TiedTo == null;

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

    readonly Vector3[] rideAt = new Vector3[5], rideFlows = new Vector3[5];
    readonly float[] rideHeights = new float[5];

    internal void Ride(ISea sea)
    {
        bool seen = RideSeen();
        if (!seen && ++rideSkipped < FarRidesEvery)
        {
            RidesSkipped++;
            return;
        }
        rideSkipped = 0;
        Rides++;
        var body = boat.Body;
        var at = restAt;
        var facing = Quaternion.Euler(0f, restYaw, 0f);
        var (ahead, beside) = Across(facing);
        (rideAt[0], rideAt[1], rideAt[2], rideAt[3], rideAt[4]) = (at, at + ahead * 0.5f, at - ahead * 0.5f, at + beside * 0.5f, at - beside * 0.5f);
        sea.SampleMany(rideAt, rideAt.Length, rideHeights, rideFlows);
        at.y = rideHeights[0] + restAfloat;
        float added = SeaHeightSources.HeightAt(at, GameClock.World), addedRose = added - rideAdded;
        rideAdded = added;
        var turned = Tilted(ahead, beside, rideHeights[1] - rideHeights[2], rideHeights[3] - rideHeights[4]) * Quaternion.Euler(0f, 0f, RestHeel);
        if (!seen || !ridePlaced || SeaJumped(body.position + Vector3.up * addedRose, at, GameClock.PhysicsStep))
        {
            if (seen && ridePlaced) RidesJumped++;
            ridePlaced = true;
            body.position = at;
            body.rotation = turned;
            boat.transform.SetPositionAndRotation(at, turned);
            return;
        }
        body.MovePosition(at);
        body.MoveRotation(turned);
    }

    public const float SeaRisesAtMost = 4f;
    public static int RidesJumped;

    public static bool SeaJumped(Vector3 from, Vector3 to, float seconds) => (to - from).magnitude > SeaRisesAtMost * seconds;

    internal void RestWhenStill()
    {
        var body = boat.Body;
        if (!boat.ownRaft || TiedTo == null || boat.Crew.Count > 0 || boat.Cargo.Count > 0 || body.isKinematic
            || body.linearVelocity.magnitude > RestStill || body.angularVelocity.magnitude > RestStill)
        {
            stillSince = -1f;
            return;
        }
        if (stillSince < 0f) stillSince = GameClock.Time;
        else if (GameClock.Time - stillSince > RestAfter) Settle();
    }

    public Bollard TiedTo { get; private set; }
    public float TieLength { get; private set; }
    public const float PainterReach = 6f;

    public void MakeFast(Bollard post, float length)
    {
        if (boat.remote)
        {
            boat.Sharing.Shared?.AskMoor(OwnRafts.PostNumber(post), length, post != null ? post.Top : Vector3.zero);
            return;
        }
        ShowTie(post, length);
    }

    public void ShowTie(Bollard post, float length)
    {
        TiedTo = post;
        TieLength = post != null ? Mathf.Clamp(length, 1f, PainterReach) : 0f;
    }

    public float Flying => boat.Step != null ? boat.Step.Flying : 0f;
    public float LongestFlight => boat.Step != null ? boat.Step.LongestFlight : 0f;
    public float TimeFlying => boat.Step != null ? boat.Step.TimeFlying : 0f;
    public float Slam => boat.remote ? (GameClock.Time - slamHeardAt < SlamHeldFor ? slamHeard : 0f) : boat.Step != null ? boat.Step.Slam : 0f;

    public const float SlamHeldFor = 0.1f;
    float slamHeard, slamHeardAt = -100f;

    public void HeardSlam(float slam)
    {
        slamHeard = slam;
        slamHeardAt = GameClock.Time;
    }

    public void HeardStruck(float by)
    {
        StruckAt = GameClock.Time;
        StruckBy = by;
    }
    public float HardestSlam => boat.Step != null ? boat.Step.HardestSlam : 0f;

    public void Flood(float water)
    {
        var bilge = boat.Bilge;
        if (bilge == null) return;
        bilge.Empty();
        if (water > 0f) bilge.Pour(water);
    }

    internal Vector3 dryCentre, dryInertia;
    Quaternion dryInertiaRotation;
    readonly BoatWeight weight = new();

    internal void SetUpBody()
    {
        var design = boat.design;
        var body = boat.Body;
        bool held = body.isKinematic;
        body.isKinematic = false;
        body.mass = design.mass;
        body.linearDamping = design.LinearDamping;
        body.angularDamping = BoatDesign.TurnDamping;
        body.maxAngularVelocity = BoatDesign.MostSpin;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.ResetInertiaTensor();
        body.centerOfMass = new Vector3(0f, -design.depth + design.centreOfMassHeight, 0f);
        dryCentre = body.centerOfMass;
        dryInertia = body.inertiaTensor;
        dryInertiaRotation = body.inertiaTensorRotation;
        body.isKinematic = held;
    }

    float HullMass => BoatWeight.HullMass(boat.design);

    internal void Weigh()
    {
        weight.Clear();
        foreach (var b in boat.Craft)
        {
            var a = b.Afloat;
            weight.Hull(a.HullMass, Local(b, a.dryCentre), b.Bilge.Mass, Local(b, b.Bilge.Centre), a.dryInertia, b.design.mass);
            foreach (var c in b.Crew) weight.Load(BoatWeight.CrewMass, Local(b, BoatWeight.CrewAt(BoatWeight.OnDeck(b.design, c.Place), c.High)));
            foreach (var load in b.Cargo) weight.Load(load.Mass, Local(b, load.transform.localPosition));
            foreach (var (mass, at) in b.Passengers) weight.Load(mass, Local(b, at));
        }
        foreach (var beam in boat.Lashing.Beams) weight.Beam(Beam.Mass, beam.look.localPosition);
        weight.Sum();
        var body = boat.Body;
        body.mass = weight.Mass;
        body.centerOfMass = weight.Centre;
        body.inertiaTensorRotation = weight.Spread ? Quaternion.identity : dryInertiaRotation;
        body.inertiaTensor = weight.Inertia;
    }

    Vector3 Local(Boat b, Vector3 local) => b == boat ? local : boat.transform.InverseTransformPoint(b.transform.TransformPoint(local));

    internal bool laid;

    public void LayAt(Vector3 at, Quaternion turned)
    {
        if (!boat.gameObject.activeSelf) boat.gameObject.SetActive(true);
        boat.Stow(false);
        Stir();
        boat.Gear.TakeInAnchors();
        ShowTie(null, 0f);
        var sea = boat.theSea;
        if (sea.Here && !CavesHere.Awaited(at))
        {
            at = Floating(sea, at);
            turned = Level(sea, at, turned);
        }
        boat.Body.position = at;
        boat.Body.rotation = turned;
        boat.transform.SetPositionAndRotation(at, turned);
        boat.Sharing.Jump(at, turned);
        if (!boat.Body.isKinematic) boat.Body.linearVelocity = boat.Body.angularVelocity = Vector3.zero;
        boat.SetSails(0f);
        LayOnSeaAgain();
    }

    public void LayOnSeaAgain()
    {
        laid = false;
        Jumped();
    }

    public void Jumped()
    {
        boat.OnSand.Forget();
        boat.Lashing.Jumped();
    }

    public Vector3 Floating(ISeaLevel sea, Vector3 at)
    {
        if (sea.Here && boat.LashedTo == null && boat.Hull.Water.Loaded) at.y = sea.HeightAt(at) + boat.Hull.Water.Afloat(boat.Body.mass);
        return at;
    }

    public Quaternion Level(ISeaLevel sea, Vector3 at, Quaternion turned)
    {
        if (!sea.Here) return turned;
        var (ahead, beside) = Across(turned);
        return Tilted(ahead, beside, sea.HeightAt(at + ahead * 0.5f) - sea.HeightAt(at - ahead * 0.5f), sea.HeightAt(at + beside * 0.5f) - sea.HeightAt(at - beside * 0.5f));
    }

    (Vector3 ahead, Vector3 beside) Across(Quaternion turned) => (turned * Vector3.forward * boat.design.length, turned * Vector3.right * boat.design.beam);

    static Quaternion Tilted(Vector3 ahead, Vector3 beside, float up, float over)
    {
        var along = ahead + Vector3.up * up;
        return Quaternion.LookRotation(along, Vector3.Cross(along, beside + Vector3.up * over));
    }

    internal void LayOnSea(ISea sea)
    {
        laid = true;
        if (boat.LashedTo != null || !boat.Hull.Water.Loaded) return;
        var body = boat.Body;
        var at = Floating(sea, body.position);
        body.position = at;
        boat.transform.position = at;
        if (body.isKinematic) return;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
    }

    public bool Aground => GameClock.Time - touchedAt < 0.3f;
    public float StruckAt { get; private set; } = -100f;
    public float StruckBy { get; private set; }
    float touchedAt = -100f;

    float freeSpeed, firstTouch = -100f;
    bool struck;
    static readonly List<IslandPlan> under = new();

    internal void KeepFreeSpeed()
    {
        if (GameClock.Time - touchedAt <= 0.1f) return;
        var free = boat.Body.linearVelocity;
        free.y = 0f;
        freeSpeed = free.magnitude;
    }

    internal void Touch(Collision hit)
    {
        var keels = boat.Lashing.keels;
        if (keels.Count == 0 || hit.contactCount == 0)
        {
            Touch(hit, hit.contactCount > 0 ? hit.GetContact(0).point : boat.transform.position);
            return;
        }
        bool own = false;
        Vector3 ownAt = boat.transform.position;
        Boat pushedHull = null;
        for (int i = 0; i < hit.contactCount; i++)
        {
            var c = hit.GetContact(i);
            if (keels.TryGetValue(c.thisCollider, out var lashed) && lashed != null)
            {
                lashed.Afloat.Touch(hit, c.point);
                pushedHull ??= lashed;
            }
            else if (!own) { own = true; ownAt = c.point; }
        }
        if (pushedHull != null && !own && hit.rigidbody == null) pushedHull.Lashing.groundPush += GroundPush(hit);
        if (own) Touch(hit, ownAt);
    }

    static Vector3 GroundPush(Collision hit)
    {
        var normal = hit.GetContact(0).normal;
        if (Vector3.Dot(normal, Vector3.up) < 0f) normal = -normal;
        return normal * (hit.impulse.magnitude / Mathf.Max(GameClock.PhysicsStep, 1e-4f));
    }

    void Touch(Collision hit, Vector3 at)
    {
        if (Resting && hit.rigidbody != null && !hit.rigidbody.isKinematic) wakeAsked = true;
        if (hit.rigidbody != null) return;
        if (GameClock.Time - touchedAt > 0.5f)
        {
            firstTouch = GameClock.Time;
            struck = false;
        }
        touchedAt = GameClock.Time;
        var going = boat.Body.linearVelocity;
        going.y = 0f;
        float lost = freeSpeed - going.magnitude;
        if (struck || GameClock.Time - firstTouch > 1.5f || lost < Mathf.Max(1.5f, freeSpeed * 0.5f)) return;
        struck = true;
        StruckAt = GameClock.Time;
        StruckBy = GameClock.Time - firstTouch < 0.6f ? freeSpeed : lost;
        Wake.Splash(at, 0.6f + boat.design.beam * 0.5f, 0.15f);
        bool ice = IceWallDrawn.IsIce(hit.collider);
        float hard = ice ? 1f : 0f;
        if (Boat.islands == null) Boat.islands = Object.FindFirstObjectByType<Islands>();
        var islands = Boat.islands;
        if (islands != null)
        {
            IslandPlan.Near(islands.seed, new Vector2(at.x, at.z), 10f, under);
            foreach (var plan in under)
            {
                plan.Shape(new Vector2(at.x, at.z), out float coral, out float rock, out _);
                hard = Mathf.Max(hard, Mathf.Max(coral, rock));
            }
        }
        string what = ice ? "the ice" : hard > 0.4f ? "the reef" : "the sand";
        var bilge = boat.Bilge;
        if (hard > 0.4f && bilge.Hold > 0f)
        {
            float litres = Bilge.HoledBy(StruckBy);
            var shown = boat.GetComponent<PatchesShown>();
            if (shown != null && shown.Set != null)
            {
                shown.Deed(PatchesShown.DeedHole, boat.transform.InverseTransformPoint(at), litres);
                boat.Tell($"Struck {what} at {StruckBy * 1.944f:0} knots: {BoatPatches.BrokenBy(litres)} patches of her hull broken");
            }
            else
            {
                bilge.holed += litres;
                boat.Tell($"Struck {what} at {StruckBy * 1.944f:0} knots: the hull is holed ({bilge.holed:0.0} L/s)");
            }
        }
        else boat.Tell($"Ran onto {what} at {StruckBy * 1.944f:0} knots");
    }
}

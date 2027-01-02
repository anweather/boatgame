using UnityEngine;

// The player on its own feet (B170, split from Sailor.cs): stepping, diving or jumping off a boat's edge (B240: a jump at the edge always goes over; into water DiveDeep deep or more under where you would land it is a dive, else an ordinary hop down onto the bottom, the sand or the dock, on your feet), walking, wading and swimming ashore and in the shallows, climbing aboard a boat taken hold of, crouching, sitting and lying, the pace underfoot.
public partial class Sailor
{
    System.Func<bool> sitAshore, lieAshore;
    float settleGround;

    void Leap(Vector3 way, bool dive)
    {
        var push = dive ? boat.Root.Body.GetPointVelocity(transform.position) : Vector3.zero;
        var out_ = boat.transform.TransformDirection(way.normalized);
        out_.y = 0f;
        Leave(way);
        if (!dive) return;
        OwnDive.Begins(Numbers, own, push, out_);
    }

    public const float DiveDeep = OwnDive.Deep, HopOut = 1.4f;

    public bool DeepEnoughToDive(Vector3 from, Vector3 way)
    {
        var sea = theSea;
        if (!sea.Here) return true;
        way.y = 0f;
        way.Normalize();
        return OwnDive.DeepEnough(d => sea.HeightAt(from + way * d) - Ground(from + way * d));
    }

    Vector3 Bottom(Vector3 from, Vector3 way)
    {
        way.y = 0f;
        var p = from + way.normalized * HopOut;
        return new Vector3(p.x, Ground(p), p.z);
    }

    enum Beyond { Water, Land, Boat }

    Beyond Ahead(Vector3 from, Vector3 way, Boat self, bool land, out Vector3 place, out Boat other)
    {
        var sea = theSea;
        way.y = 0f;
        way.Normalize();
        place = from;
        other = null;
        for (float d = 0.25f; d <= jumpReach + 0.01f; d += 0.25f)
        {
            var p = from + way * d;
            float water = sea.Here ? sea.HeightAt(p) : -1000f;
            float ground = Ground(p);
            if (land && ground > water + 0.2f)
            {
                place = SailorDeeds.LandedAt(p, ground, way);
                return Beyond.Land;
            }
            var b = BoatUnder(p + Vector3.up * 3f, 6f, out var top);
            if (b != null && b != self)
            {
                place = SailorDeeds.BoatLandedAt(top, way, HullShape.HalfWidth(b.design, 0f));
                other = b;
                return Beyond.Boat;
            }
        }
        return Beyond.Water;
    }

    static Boat BoatUnder(Vector3 from, float down, out Vector3 point)
    {
        int n = Physics.RaycastNonAlloc(from, Vector3.down, hits, down, ~0, QueryTriggerInteraction.Ignore);
        Boat found = null;
        point = from + Vector3.down * down;
        for (int i = 0; i < n; i++)
        {
            if (hits[i].rigidbody == null || hits[i].point.y <= point.y) continue;
            var b = hits[i].collider.GetComponentInParent<Boat>();
            if (b == null || b.Stowed) continue;
            found = b;
            point = hits[i].point;
        }
        return found;
    }

    Vector3 JumpFor(Vector3 from, Vector3 to, Vector3 carriedBy) => SailorSums.JumpFor(from, to, carriedBy, Numbers.jumpSpeed, Numbers.fallsBy);

    void JumpOff(Vector3 way, Vector3 to)
    {
        var push = boat.Root.Body.GetPointVelocity(transform.position);
        Leave(way, 0.1f);
        Swimming = false;
        InAir = true;
        rise = Numbers.jumpSpeed;
        fly = SailorSums.JumpHeld(JumpFor(at, to, push), push, Numbers.jumpsOffPace * 1.6f);
        JumpedFrom = at;
        JumpTop = at.y;
    }

    float overHead;

    void Afoot(Vector2 move, bool took, bool[] hand)
    {
        OffBoat();
        float dt = GameClock.StepAtMost(0.05f);
        var sea = theSea;
        bool town = TownWalk.At(at);
        if (GorgeSwitch.On && !town) at = GorgeRaisingStep.Carried(at);
        float look = Under > 0.05f ? standHeight - 0.05f : town ? TownStride.Look : 3f;
        float ground = Ground(at, look, out var underfoot, out overHead), water = -1000f;
        Vector3 flow = Vector3.zero;
        if (sea.Here) (water, flow) = sea.Sample(at);
        if (GorgeSwitch.On && GorgeRaisingStep.Water(at, out float fresh, out var draws) && fresh > water) (water, flow) = (fresh, draws);
        if (RiverRaisingStep.Water(at, out float river, out var runs) && river > water) (water, flow) = (river, runs);
        if (PoolWaterStep.Water(at, out float pooled) && pooled > water) (water, flow) = (pooled, Vector3.zero);
        if (InlandWater.At(at, out float held, out var bears) && held > water) (water, flow) = (held, bears);
        float depth = water - ground;
        var now = OwnSwim.Judges(Numbers, own, water, ground, InAir && at.y > ground + 0.25f || GameClock.Time - settledAt > 0.25f, dt);
        settledAt = GameClock.Time;
        if (!Swimming) CarriedBy = Vector3.zero;
        SettledDepth = own.settledWater - ground;
        if (now != OwnSwim.Now.AsBefore)
        {
            SwimChanges++;
            SwitchedWhere = at;
        }
        if (now == OwnSwim.Now.FellIn) Wake.Splash(new Vector3(at.x, water, at.z), 0.6f, 0.25f);
        settleGround = ground;
        if (!Swimming && !InAir && depth < Rest.Wet && TakesRestingPlace(took)) return;
        Settle(CarriedElse.Now.Sits(restPressed, Rest.Seated(Pose)), CarriedElse.Now.Walks(move.magnitude > 0.2f), !Swimming && !InAir && depth < Rest.Wet, sitAshore ??= () => SitAshore(settleGround), lieAshore ??= () => LieAshore(settleGround));

        var heading = SailorDeeds.Heading(yaw, move);
        if (!Swimming && Gangway.Instance is { } gangway && gangway.TakesAboard(at, heading, underfoot))
        {
            EaseTheView();
            Board(gangway.Ship, gangway.Ship.transform.TransformPoint(gangway.InboardLocal));
            return;
        }
        if (PulledUp.On && HeaveRaft(heading, hand, ref took, dt)) return;
        if (ShoveBoat(heading)) heading = Vector3.zero;
        Going = Swimming || InAir ? 1f : GoingAt(heading, ground, look, underfoot);
        var step = OwnWalk.Strides(Numbers, own, new OwnWalk.Seen { heading = heading, pushed = InAir ? Vector3.zero : Staggered(dt) + Blown, runs = Running, laden = CarriesLoose, strokesHard = Running && Carrying == 0, hauls = Hauls * CarriedElse.Now.Share(landSpeed * RunsBy), going = Going, crouches = Rest.Pace(Pose), depth = depth, weary = Weary, wearySlows = WashUp.Slowest }, dt);
        step = CarriedElse.Now.Stepped(step, dt);
        if (SolidFolk.Any && !Swimming) step = SolidFolk.Step(at, step, dt, standHeight, way => !Walled(at + Vector3.up * standHeight, way * SolidFolk.Arm, AfootRound));
        if (PlankPlaces.On && !Swimming && !InAir) step = OnPlanks(step, heading, dt);
        if (UpALadder(move, step, dt)) return;
        bool inTheWater = Swimming ? town || Under <= 0.05f : !InAir && depth >= OwnWalk.TooDeep;
        if (inTheWater && HaulsOutOfTheWater(heading, water, dt)) OwnWalk.Moves(Numbers, own, step, move, dt);
        else if (town && !Swimming)
        {
            OwnWalk.Moves(Numbers, own, step, move, dt);
            if (TownStep(step, dt, water, depth)) return;
        }
        else if (OpenStep(move, step, dt, water, ground, depth, look, flow)) return;
        OwnWalk.Gives(Numbers, own, dt);
        OwnSwim.Eases(Numbers, own, now != OwnSwim.Now.AsBefore, dt);
        transform.SetPositionAndRotation(town ? at + Vector3.up * Stride.Lift : at, Quaternion.Euler(0f, yaw, 0f));
        LendAHand(took, hand);
    }

    bool OpenStep(Vector2 move, Vector3 step, float dt, float water, float ground, float depth, float look, Vector3 flow)
    {
        var next = IslandPlantsStep.PastHedges(at, SolidTrunks.Out(at + step));
        float nextGround = Ground(next, look, out _, out float nextCeiling);
        bool dived = Under > 0.05f;
        bool walled = (dived || !Swimming) && step.sqrMagnitude > 1e-8f && (dived ? Walled(at + Vector3.up * standHeight, step, DivedRound) : MeetsAWall(step));
        walled |= Swimming && !dived && step.sqrMagnitude > 1e-8f && OwnSwim.Stops(Numbers, Walled(at + Vector3.up * standHeight, step, AfootRound), Ground(next + step.normalized * OwnSwim.PastTheFace, look), water);
        walled |= !Swimming && !dived && !GroundUnder.Fits(nextGround, at.y, nextCeiling, overHead);
        bool ontoIt = !walled && OwnWalk.LowThing(Numbers, own, step, ground, nextGround) && OwnWalk.Level(Numbers, ground, Ground(next + step.normalized * OwnWalk.FootLong, look));
        if (ontoIt) EaseTheView();
        nextGround = OwnWalk.Goes(Numbers, own, step, next, ground, nextGround, walled, move, dt, ontoIt);
        GroundUnder.Stopped(Underfoot, own, own.rise * dt);
        if (!Swimming) return WalkStep(dt, water, depth, nextGround, step);
        SwimStep(move, dt, water, depth, flow, theSea.SteadyFlow(at), step);
        return false;
    }

    void LendAHand(bool took, bool[] hand)
    {
        if (HelpUp.HelperStands(Swimming, InAir, Digging)) HelpDowned(hand);
        else Helping = null;

        CouldBoard = null;
        var eye = view.transform;
        int n = Physics.SphereCastNonAlloc(eye.position, 0.25f, eye.forward, hits, reach + 0.8f, ~0, QueryTriggerInteraction.Ignore);
        float nearest = float.MaxValue;
        Vector3 where = default;
        for (int i = 0; i < n; i++)
        {
            var b = hits[i].collider.GetComponentInParent<Boat>();
            if (b == null || b.Stowed || hits[i].distance >= nearest) continue;
            nearest = hits[i].distance;
            CouldBoard = b;
            where = hits[i].distance > 0f ? hits[i].point : b.transform.position;
        }
        if (CouldBoard != null && took && Carrying == 0 && !Reaching)
        {
            if (Swimming)
            {
                HangingOn = CouldBoard;
                HangAt = CouldBoard.transform.InverseTransformPoint(where);
                Climb = 0f;
                Under = 0f;
            }
            else Board(CouldBoard, where);
        }
    }

    public const float ShovePush = 700f, ShoveReach = 0.3f;
    const float ShoveLow = -0.4f, ShoveHigh = 1.1f, ShoveWidth = 0.25f;
    public Boat Shoving { get; private set; }
    public Vector3 ShoveForce { get; private set; }
    public Vector3 ShoveAt { get; private set; }

    bool ShoveBoat(Vector3 heading)
    {
        Shoving = null;
        if (Swimming || InAir || Carrying > 0 || heading.sqrMagnitude < 0.25f) return false;
        var way = heading.normalized;
        int n = Physics.CapsuleCastNonAlloc(at + Vector3.up * ShoveLow, at + Vector3.up * ShoveHigh, ShoveWidth, way, hits, ShoveReach, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
        {
            var b = hits[i].collider.GetComponentInParent<Boat>();
            if (b == null || b.Stowed) continue;
            Shoving = b.Root;
            ShoveForce = SailorDeeds.Shoved(way, ShovePush, heading);
            ShoveAt = hits[i].distance > 0f ? hits[i].point : b.transform.position;
            if (!Shoving.remote) Shoving.Afloat.Shove(this, ShoveForce, ShoveAt);
            return true;
        }
        return false;
    }

    float GoingAt(Vector3 heading, float ground, float look, Collider underfoot)
    {
        if (heading.sqrMagnitude < 1e-6f) return 1f;
        var way = heading.normalized;
        float grade = (Ground(at + way * Footing.Ahead, look) - ground) / Footing.Ahead;
        var xz = new Vector2(at.x, at.z);
        var islands = Islands.Instance;
        if (islands == null) return Footing.Climb(grade);
        return Footing.Underfoot(islands.PlanAt(xz), xz, islands.IsRock(underfoot) ? 1f : 0f) * Footing.Climb(grade);
    }

    public const float DivedRound = 0.2f, AfootRound = 0.08f, Grazes = 0.3f, WallAhead = 0.3f, UprightUnder = 0.45f;

    bool MeetsAWall(Vector3 step)
    {
        for (int k = 0; k < OwnWalk.WallsAsked(InAir); k++)
            if (Walled(at + Vector3.up * OwnWalk.WallAsked(k, standHeight - lowered), step, AfootRound)) return true;
        return false;
    }

    static bool Walled(Vector3 eye, Vector3 step, float round)
    {
        int n = Physics.SphereCastNonAlloc(eye, round, step.normalized, hits, step.magnitude + WallAhead, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
        {
            if (hits[i].rigidbody != null || Mathf.Abs(hits[i].normal.y) >= UprightUnder) continue;
            bool grazed = round < DivedRound && Vector3.Dot(hits[i].normal, step.normalized) > -Grazes;
            if (hits[i].distance > 0f ? !grazed : Deeper(hits[i].collider, eye, step)) return true;
        }
        return false;
    }

    public const float IntoAWall = 0.2f;

    static bool Deeper(Collider c, Vector3 eye, Vector3 step)
    {
        if (c is TerrainCollider) return false;
        if (c is MeshCollider m && !m.convex)
            return m.Raycast(new Ray(eye, step.normalized), out var met, step.magnitude + WallAhead) && Mathf.Abs(met.normal.y) < UprightUnder && Vector3.Dot(met.normal, step.normalized) < -Grazes;
        var away = eye - c.ClosestPoint(eye);
        if (away.sqrMagnitude < 1e-8f) away = eye - c.bounds.center;
        return SailorDeeds.IntoWall(away, step, IntoAWall);
    }

    void OffBoat()
    {
        LookingAt = null;
        CouldHelp = Pulling = null;
    }

    ViewTilt viewTilt;

    Quaternion DeckTilt(bool seated) => Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, boat.transform.up), seated ? Rest.TiltShare(rideShare, GameClock.Multiplier) : rideShare);

    Quaternion LooksAboard(bool seated) => viewTilt.Turned(ViewTilt.Aboard(boat.GetInstanceID(), seated), DeckTilt(seated), 0f, Quaternion.Euler(pitch, Heading(boat) + yaw, 0f), GameClock.Step);

    Quaternion LooksOffBoats() => viewTilt.Turned(ViewTilt.OffAllBoats, Quaternion.identity, SailorSums.Roll(Flying, flyBank, Swimming, stroke) + (Swimming ? CurrentFelt.Tips(CarriedBy, yaw) : 0f), Quaternion.Euler(pitch, yaw, 0f), GameClock.Step);

    void PlaceAfoot(Vector3 headBack)
    {
        bool dived = Under > 0.05f;
        float sway = Swimming ? SailorSums.Afloat(dived, stroke) + own.eyesOff : OwnWalk.Eyes(Numbers, own) + own.eyesOff + PlanksGive;
        var head = ClearOfHulls(transform.position + Vector3.up * (standHeight - lowered + sway) + headBack + CarriedElse.Now.eyes);
        var facing = LooksOffBoats();
        view.transform.SetPositionAndRotation(head, facing);
        if (restFov > 0f) view.fieldOfView = SailorDeeds.Widened(view.fieldOfView, restFov, Flying ? Flight.Widen(flyBoost) : 0f, GameClock.Step);
        var turned = Quaternion.Euler(0f, yaw, 0f);
        CarryNow(head, facing);
        var hand = handsAfoot;
        if (Swimming) PoseSwimming(head, facing, turned, dived, hand);
        else PoseWalking(head, facing, turned, hand);
        if (robot != null)
        {
            var from = SailorSums.BodyFrom(head, turned, HangingOn != null, Swimming, Diving);
            robot.Deck = null;
            robot.Thread(CarriedElse.Now.Wears?.Invoke(LooseThings.Me) ?? 0f);
            if (HangingOn != null) for (int i = 0; i < 2; i++) robot.GraspsRung(i, turned * Vector3.right);
            if (Flying) robot.Pose(head, Body, 0f, 0f, true, pitch, null, null, FlightLaid, Rest.Pose.Up, false, true);
            else robot.Pose(from, Body, SailorDeeds.AfootPace(moving, Swimming, swimSpeed, landSpeed, RunsBy, Rest.Pace(Pose)), lowered, Swimming, HangingOn != null ? 0f : pitch, GripAfoot(0, head, turned), GripAfoot(1, head, turned), Diving ? DiveWay : (Vector3?)null, Pose, OnEdge);
        }
    }

    readonly Vector3[] handsAfoot = new Vector3[2];

    Vector3? HeldAfoot(int i, Vector3 head, Quaternion turned)
    {
        var on = HeldOn(i, head, turned);
        if (on.HasValue && robot != null) robot.GraspsLoose(i, LooseThings.Me, TakesFrom(i, head, turned), on.Value);
        return on;
    }

    Vector3? HeldElse(int i, Vector3 head, Quaternion turned)
    {
        if (CarriedElse.Now.Of(LooseThings.Me, i) is not { } grip) return null;
        if (robot != null) robot.GraspsLoose(i, LooseThings.Me, LooseGrips.From(ShoulderOf(head, turned, i), turned), grip.on);
        return grip.on;
    }

    Vector3? GripAfoot(int i, Vector3 head, Quaternion turned) => WingHand(i, head, turned) ?? HeaveHand(i) ?? (Digging ? DigsAt(i, head) : HangingOn != null && held[i]
        ? SailorDeeds.HangHand(HangingOn.transform.TransformPoint(HangAt), turned, i)
        : Swimming ? HeldElse(i, head, turned) : HandOnChain(i) ?? PurseHeld(i, head, Quaternion.Euler(0f, Body, 0f)) ?? HeldAfoot(i, head, turned) ?? Touching(i, head, Quaternion.Euler(0f, Body, 0f)) ?? FreeHand(i, head, Quaternion.Euler(0f, Body, 0f), Quaternion.Euler(pitch, yaw, 0f)));

    sealed class OnItsFeet : WayOfBeing
    {
        public override int Order => 30;
        public override bool Takes(Sailor s, in Frame f)
        {
            if (s.boat != null) return false;
            s.Afoot(f.move, f.took, f.hand);
            return true;
        }

        public override bool Places(Sailor s, Vector3 headBack)
        {
            if (s.boat != null) return false;
            s.PlaceAfoot(headBack);
            return true;
        }
    }
}

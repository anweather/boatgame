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
        Diving = true;
        diveWet = false;
        diveSpeed = new Vector3(push.x, 0f, push.z) + out_.normalized * diveOut + Vector3.up * diveUp;
    }

    public const float DiveDeep = 1.5f, DiveFrom = 1f, DiveTo = 3f, HopOut = 1.4f;

    public bool DeepEnoughToDive(Vector3 from, Vector3 way)
    {
        var sea = theSea;
        if (!sea.Here) return true;
        way.y = 0f;
        way.Normalize();
        for (float d = DiveFrom; d <= DiveTo + 0.01f; d += 0.5f)
        {
            var p = from + way * d;
            if (sea.HeightAt(p) - Ground(p) < DiveDeep) return false;
        }
        return true;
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
                place = new Vector3(p.x, ground, p.z) + way * 0.5f;
                return Beyond.Land;
            }
            var b = BoatUnder(p + Vector3.up * 3f, 6f, out var top);
            if (b != null && b != self)
            {
                place = top + way * Mathf.Min(0.7f, HullShape.HalfWidth(b.design, 0f));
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

    Vector3 JumpFor(Vector3 from, Vector3 to, Vector3 carriedBy)
    {
        float lift = to.y - from.y, g = 9.81f;
        float under = jumpSpeed * jumpSpeed - 2f * g * lift;
        float time = under > 0f ? (jumpSpeed + Mathf.Sqrt(under)) / g : jumpSpeed / g;
        var flat = to - from;
        flat.y = 0f;
        return new Vector3(carriedBy.x, 0f, carriedBy.z) + flat / Mathf.Max(time, 0.2f);
    }

    void JumpOff(Vector3 way, Vector3 to)
    {
        var push = boat.Root.Body.GetPointVelocity(transform.position);
        Leave(way, 0.1f);
        Swimming = false;
        InAir = true;
        rise = jumpSpeed;
        fly = JumpFor(at, to, push);
        float most = jumpOut * 1.6f;
        var own = fly - new Vector3(push.x, 0f, push.z);
        if (own.magnitude > most) fly += own.normalized * (most - own.magnitude);
        JumpedFrom = at;
        JumpTop = at.y;
    }

    void Afoot(Vector2 move, bool took, bool[] hand)
    {
        OffBoat();
        float dt = GameClock.StepAtMost(0.05f);
        var sea = theSea;
        float look = Under > 0.05f ? standHeight - 0.05f : 3f;
        float ground = Ground(at, look, out var underfoot), water = -1000f;
        Vector3 flow = Vector3.zero;
        if (sea.Here) (water, flow) = sea.Sample(at);
        float depth = water - ground;
        bool aloft = at.y > Mathf.Max(ground + 0.03f, water + headAbove - standHeight);
        bool wasSwimming = Swimming;
        Swimming = Deep(water, ground, depth, dt) && (Swimming || !aloft);
        if (Swimming != wasSwimming)
        {
            SwimChanges++;
            SwitchedWhere = at;
        }
        if (Swimming && !wasSwimming && InAir)
        {
            Wake.Splash(new Vector3(at.x, water, at.z), 0.6f, 0.25f);
            Under = Mathf.Clamp(-rise * 0.12f, 0f, 1f);
            floatAt = water;
        }
        if (Swimming) InAir = false;
        settleGround = ground;
        if (!Swimming && !InAir && depth < Rest.Wet && TakesRestingPlace(took)) return;
        Settle(restPressed, move.magnitude > 0.2f, !Swimming && !InAir && depth < Rest.Wet, sitAshore ??= () => SitAshore(settleGround), lieAshore ??= () => LieAshore(settleGround));

        var heading = Quaternion.Euler(0f, yaw, 0f) * new Vector3(move.x, 0f, move.y);
        if (!Swimming && Gangway.Instance is { } gangway && gangway.TakesAboard(at, heading, underfoot))
        {
            EaseTheView();
            Board(gangway.Ship, gangway.Ship.transform.TransformPoint(gangway.InboardLocal));
            return;
        }
        if (ShoveBoat(heading)) heading = Vector3.zero;
        Going = Swimming || InAir ? 1f : GoingAt(heading, ground, look, underfoot);
        float speed = Hauls * (Swimming ? swimSpeed * (Running && Carrying == 0 ? swimsHard : 1f) * (1f - WashUp.Slowest * Weary)
            : Mathf.Lerp(landSpeed * RunsBy * Going * Rest.Pace(Pose), wadeSpeed, Mathf.InverseLerp(0.15f, 1.1f, depth)));
        if (!InAir) fly = heading * speed + Staggered(dt);
        var step = fly * dt;
        var next = SolidTrunks.Out(at + step);
        float nextGround = Ground(next, look);
        bool dived = Under > 0.05f;
        bool walled = (dived || !Swimming && !InAir) && step.sqrMagnitude > 1e-8f && Walled(at + Vector3.up * (dived ? standHeight : standHeight - lowered), step, dived ? DivedRound : AfootRound);
        if (!walled && (Swimming || nextGround - ground < Mathf.Max(step.magnitude * 1.5f, 0.02f) || at.y >= nextGround - scramble && InAir)) at = next;
        else nextGround = ground;
        stroke += step.magnitude * (Swimming ? 0.9f : 0.75f);

        moving = Mathf.Lerp(moving, Mathf.Clamp01(move.magnitude), 1f - Mathf.Exp(-dt / 0.25f));
        if (Swimming) SwimStep(move, dt, water, depth, flow, step);
        else if (WalkStep(dt, water, depth, nextGround)) return;
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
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
            ShoveForce = way * (ShovePush * Mathf.Clamp01(heading.magnitude));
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

    bool Deep(float water, float ground, float depth, float dt)
    {
        bool fresh = InAir && at.y > ground + 0.25f || GameClock.Time - settledAt > 0.25f;
        settledWater = fresh ? water : Mathf.Lerp(settledWater, water, 1f - Mathf.Exp(-dt / waterSettles));
        settledAt = GameClock.Time;
        SettledDepth = settledWater - ground;
        if (depth > standHeight + swimMargin) return true;
        return SettledDepth > swimDepth + (Swimming ? -swimMargin : swimMargin);
    }

    public const float DivedRound = 0.2f, AfootRound = 0.08f, Grazes = 0.3f;

    static bool Walled(Vector3 eye, Vector3 step, float round)
    {
        int n = Physics.SphereCastNonAlloc(eye, round, step.normalized, hits, step.magnitude + 0.3f, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
        {
            if (hits[i].rigidbody != null || Mathf.Abs(hits[i].normal.y) >= 0.45f) continue;
            bool grazed = round < DivedRound && Vector3.Dot(hits[i].normal, step.normalized) > -Grazes;
            if (hits[i].distance > 0f ? !grazed : Deeper(hits[i].collider, eye, step)) return true;
        }
        return false;
    }

    public const float IntoAWall = 0.2f;

    static bool Deeper(Collider c, Vector3 eye, Vector3 step)
    {
        if (c is MeshCollider m && !m.convex || c is TerrainCollider) return false;
        var away = eye - c.ClosestPoint(eye);
        if (away.sqrMagnitude < 1e-8f) away = eye - c.bounds.center;
        away.y = 0f;
        var flat = new Vector3(step.x, 0f, step.z);
        return away.sqrMagnitude > 1e-8f && flat.sqrMagnitude > 1e-8f && Vector3.Dot(away.normalized, flat.normalized) < -IntoAWall;
    }

    void OffBoat()
    {
        LookingAt = null;
        CouldHelp = Pulling = null;
    }

    void PlaceAfoot(Vector3 headBack)
    {
        bool dived = Under > 0.05f;
        float sway = Swimming ? 0.035f * Mathf.Sin(stroke * 2.2f) * (dived ? 0.3f : 1f) : 0.02f * Mathf.Abs(Mathf.Sin(stroke * 2.6f));
        var head = ClearOfHulls(transform.position + Vector3.up * (standHeight - lowered + sway) + headBack);
        var facing = Quaternion.Euler(pitch, yaw, Flying ? flyBank : Swimming ? 1.2f * Mathf.Sin(stroke * 1.1f) : 0f);
        view.transform.SetPositionAndRotation(head, facing);
        if (restFov > 0f) view.fieldOfView = Mathf.Lerp(view.fieldOfView, restFov + (Flying ? Flight.Widen(flyBoost) : 0f), 1f - Mathf.Exp(-GameClock.Step / 0.6f));
        var turned = Quaternion.Euler(0f, yaw, 0f);
        CarryNow(head, facing);
        var hand = handsAfoot;
        if (Swimming) PoseSwimming(head, facing, turned, dived, hand);
        else PoseWalking(head, facing, turned, hand);
        if (robot != null)
        {
            var from = HangingOn != null ? head - turned * new Vector3(0f, 0.22f, 0.45f) : Swimming && !Diving ? head - turned * new Vector3(0f, 0.3f, 0.5f) : head;
            robot.Deck = null;
            if (Flying) robot.Pose(head, Body, 0f, 0f, true, pitch, null, null, FlightLaid, Rest.Pose.Up, false, true);
            else robot.Pose(from, Body, moving * (Swimming ? swimSpeed : landSpeed * RunsBy * Rest.Pace(Pose)), lowered, Swimming, HangingOn != null ? 0f : pitch, GripAfoot(0, head, turned), GripAfoot(1, head, turned), Diving ? DiveWay : (Vector3?)null, Pose, OnEdge);
        }
    }

    readonly Vector3[] handsAfoot = new Vector3[2];

    Vector3? GripAfoot(int i, Vector3 head, Quaternion turned) => Digging ? sandAt[i] : HangingOn != null && held[i]
        ? HangingOn.transform.TransformPoint(HangAt) + turned * new Vector3(i == 0 ? -0.2f : 0.2f, 0.03f, 0f)
        : Swimming ? null : HeldOn(i, head, turned) ?? Touching(i, head, Quaternion.Euler(0f, Body, 0f)) ?? FreeHand(i, head, Quaternion.Euler(0f, Body, 0f), Quaternion.Euler(pitch, yaw, 0f));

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

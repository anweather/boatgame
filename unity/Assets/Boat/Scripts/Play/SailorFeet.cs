using UnityEngine;

// The player on its own feet (B170, split from Sailor.cs): stepping, diving or jumping off a boat's edge (B240: a jump at the edge always goes over; into water DiveDeep deep or more under where you would land it is a dive, else an ordinary hop down onto the bottom, the sand or the dock, on your feet), walking, wading and swimming ashore and in the shallows, climbing aboard a boat taken hold of, crouching, sitting and lying, the pace underfoot.
public partial class Sailor
{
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
        var sea = Sea.Instance;
        if (sea == null) return true;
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
        var sea = Sea.Instance;
        way.y = 0f;
        way.Normalize();
        place = from;
        other = null;
        for (float d = 0.25f; d <= jumpReach + 0.01f; d += 0.25f)
        {
            var p = from + way * d;
            float water = sea != null ? sea.HeightAt(p) : -1000f;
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

    void Afoot(Vector2 move, bool took)
    {
        LookingAt = null;
        CouldHelp = Pulling = null;
        float dt = GameClock.StepAtMost(0.05f);
        var sea = Sea.Instance;
        if (Diving && Dive(sea, dt)) return;
        if (HangingOn != null && Hang(sea, move, dt)) return;
        float look = Under > 0.05f ? standHeight - 0.05f : 3f;
        float ground = Ground(at, look, out var underfoot), water = -1000f;
        Vector3 flow = Vector3.zero;
        if (sea != null) (water, flow) = sea.Sample(at);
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
        Settle(restPressed, move.magnitude > 0.2f, !Swimming && !InAir && depth < Rest.Wet, () => SitAshore(ground), () => LieAshore(ground));

        var heading = Quaternion.Euler(0f, yaw, 0f) * new Vector3(move.x, 0f, move.y);
        if (ShoveBoat(heading)) heading = Vector3.zero;
        Going = Swimming || InAir ? 1f : GoingAt(heading, ground, look, underfoot);
        float speed = Hauls * (Swimming ? swimSpeed * (Running && Carrying == 0 ? swimsHard : 1f) * (1f - WashUp.Slowest * Weary)
            : Mathf.Lerp(landSpeed * RunsBy * Going * Rest.Pace(Pose), wadeSpeed, Mathf.InverseLerp(0.15f, 1.1f, depth)));
        if (!InAir) fly = heading * speed;
        var step = fly * dt;
        var next = at + step;
        float nextGround = Ground(next, look);
        bool walled = Under > 0.05f && step.sqrMagnitude > 1e-8f && Walled(at + Vector3.up * standHeight, step);
        if (!walled && (Swimming || nextGround - ground < Mathf.Max(step.magnitude * 1.5f, 0.02f) || at.y >= nextGround - scramble && InAir)) at = next;
        else nextGround = ground;
        stroke += step.magnitude * (Swimming ? 0.9f : 0.75f);

        moving = Mathf.Lerp(moving, Mathf.Clamp01(move.magnitude), 1f - Mathf.Exp(-dt / 0.25f));
        if (Swimming)
        {
            at += new Vector3(flow.x, 0f, flow.z) * (carried * dt * Mathf.Exp(-Under / 3f));
            var skull = at + Vector3.up * standHeight;
            int near = Physics.OverlapSphereNonAlloc(skull, HullClear, overlaps, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < near; i++)
            {
                var hull = overlaps[i];
                if (hull.attachedRigidbody == null || hull.GetComponentInParent<Boat>() == null) continue;
                var off = skull - hull.ClosestPoint(skull);
                float gap = off.magnitude;
                if (gap >= HullClear) continue;
                if (gap < 0.02f) { Under += 2.5f * dt; continue; }
                var push = off / gap * (HullClear - gap);
                at += new Vector3(push.x, 0f, push.z);
                if (push.y < 0f) Under += -push.y;
            }
            floatAt = Mathf.Lerp(floatAt, water, 1f - Mathf.Exp(-dt / Mathf.Lerp(0.1f, 1.1f, swimCalm)));
            floatAt = Mathf.Max(floatAt, water - headAbove + 0.05f);
            float down = Mathf.Sin(pitch * Mathf.Deg2Rad) * move.y * swimSpeed;
            if (Under <= 0f && pitch < 25f) down = 0f;
            if (Breath <= 0f) down = -1.6f;
            else if (Under > 0f) down -= 0.3f;
            if (Sinking) down = 1.2f;
            Under = Mathf.Clamp(Under + down * dt, 0f, Mathf.Min(deepest, Mathf.Max(0f, depth - 0.7f)));
            if (testDepth is { } held)
            {
                Under = Mathf.Clamp(held, 0f, Mathf.Min(deepest, Mathf.Max(0f, depth - 0.7f)));
                Breath = 1f;
            }
            if (Under > 0.05f)
            {
                float eyeNow = floatAt + headAbove - Under;
                int over = Physics.RaycastNonAlloc(new Vector3(at.x, eyeNow, at.z), Vector3.up, hits, 3f, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < over; i++)
                    if (hits[i].rigidbody == null && hits[i].distance < 0.4f) Under += 0.4f - hits[i].distance;
            }
            Breath = Mathf.Clamp01(Breath + (Under > 0.05f ? -dt / breathFor : dt / 3f));
            if (Under > 0f) at -= step * (1f - Mathf.Cos(pitch * Mathf.Deg2Rad)) * Mathf.Clamp01(move.y);
            at.y = floatAt + headAbove - Under - standHeight;
            stroke += (Under > 0f ? 0.5f : 0.35f) * (1f - moving) * dt;
        }
        else
        {
            bool onGround = at.y <= nextGround + 0.03f;
            if (onGround && jumped && depth < 0.5f)
            {
                rise = jumpSpeed;
                var facing = fly.sqrMagnitude > 0.01f ? fly : Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                if (Ahead(at, facing, null, false, out var to, out var deck) == Beyond.Boat)
                    fly = JumpFor(at, to, deck.Root.Body.GetPointVelocity(to));
                JumpedFrom = at;
                JumpTop = at.y;
            }
            if (!onGround || rise > 0f)
            {
                rise = Mathf.Max(rise - 9.81f * dt, -14f);
                at.y += rise * dt;
            }
            if (at.y <= nextGround)
            {
                at.y = nextGround;
                rise = 0f;
            }
            InAir = at.y > nextGround + 0.03f;
            JumpTop = Mathf.Max(JumpTop, at.y);
            if (InAir) TestTrail?.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.00}s feet {1:0.00} {2:0.00} {3:0.00}, ground {4:0.00}, water {5:0.00}; ", GameClock.Time, at.x, at.y, at.z, nextGround, water));
            if (InAir && rise <= 0f)
            {
                var deck = BoatUnder(at + Vector3.up * 1.2f, 1.3f, out var on);
                if (deck != null && on.y >= at.y)
                {
                    Board(deck, on);
                    return;
                }
            }
            floatAt = water;
            Under = 0f;
            Breath = Mathf.Clamp01(Breath + dt / 3f);
        }
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));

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
            if (!Shoving.remote) Shoving.Shove(this, ShoveForce, ShoveAt);
            return true;
        }
        return false;
    }

    void StandUp()
    {
        Pose = Rest.Pose.Up;
        OnEdge = false;
    }

    void Settle(bool pressed, bool walking, bool free, System.Func<bool> sitHere, System.Func<bool> lieHere)
    {
        bool canLie = Pose == Rest.Pose.Lying || pressed && Pose == Rest.Pose.Sitting && lieHere();
        var next = Rest.Next(Pose, pressed, walking, Running, free, Carrying == 0, canLie);
        if (next == Pose) return;
        if (next == Rest.Pose.Sitting && !Rest.Seated(Pose))
        {
            BodyYaw = yaw;
            OnEdge = sitHere();
        }
        if (next == Rest.Pose.Lying) pitch = Mathf.Min(pitch, Rest.LieLooks);
        Pose = next;
        if (!Rest.Seated(Pose)) OnEdge = false;
    }

    Vector3 Way => Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
    Vector3 HeadBack => Quaternion.Euler(0f, BodyYaw, 0f) * Vector3.back * Rest.HeadAt;

    bool SitAshore(float ground)
    {
        var from = at;
        var way = Way;
        var sea = Sea.Instance;
        float Height(float d)
        {
            var p = from + way * d;
            float g = Ground(p);
            return sea != null ? Mathf.Max(g, sea.HeightAt(p)) : g;
        }
        if (!Rest.EdgeAt(ground, Height, out float seat)) return false;
        at = from + way * seat;
        at.y = Mathf.Max(Ground(at), ground - Rest.Level);
        return true;
    }

    bool LieAshore(float ground)
    {
        var head = at + HeadBack;
        float g = Ground(head), water = Sea.Instance != null ? Sea.Instance.HeightAt(head) : -1000f;
        return Rest.CanLie(ground, g) && water - g < Rest.Wet;
    }

    static bool OnBoard(BoatDesign d, Vector3 local) => Mathf.Abs(local.z) <= d.length * 0.5f && Mathf.Abs(local.x) <= HullShape.HalfWidth(d, local.z);

    bool SitAboard()
    {
        var d = boat.design;
        if (!d.awash) return false;
        var way = Way;
        for (float s = Rest.EdgeStep; s <= Rest.EdgeReach + 1e-4f; s += Rest.EdgeStep)
        {
            if (OnBoard(d, feet + way * s)) continue;
            feet += way * Mathf.Max(0f, s - Rest.EdgeIn);
            feet.y = Floor(d);
            return true;
        }
        return false;
    }

    bool LieAboard()
    {
        var d = boat.design;
        var head = feet + HeadBack;
        return OnBoard(d, head) && Mathf.Abs(head.x) <= HullShape.HalfWidth(d, head.z) * (d.awash ? 0.95f : 0.8f);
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

    static bool Walled(Vector3 eye, Vector3 step)
    {
        int n = Physics.SphereCastNonAlloc(eye, 0.2f, step.normalized, hits, step.magnitude + 0.3f, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
            if (hits[i].rigidbody == null && hits[i].distance > 0f && Mathf.Abs(hits[i].normal.y) < 0.45f) return true;
        return false;
    }
}

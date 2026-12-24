using System.Collections.Generic;
using UnityEngine;

// One mate over the ship's side and their friends aboard (#1693), ship and swimmer stepped together on the core's sea: the friends work her only with what a hand reaches in the game (the wheel at its own rate, the sail wanted by forward and back, the oars, a walk between them, her crew holding the course of a wheel let go) and steer for where they last saw the one in the water, who swims for her side, hangs on once she goes slowly enough and climbs in; lost by the game's own rule (WashUpPlan). The wind blows toward +z.
public enum RescueHands { RowedStraightBack, HardOver, HardOverThenOars, SailsAbackThenOars, TwoFriends }

public struct MateFallen
{
    public RescueHands how;
    public float wind, off, after;
    public bool calls, course;
}

public struct MateEnded
{
    public bool aboard, lost, struck;
    public float seconds, nearest, furthest;
    public List<string> told;
    public string hit;
}

public sealed class MateRescue
{
    public const float For = 300f, RunUp = 25f, Walk = 6f, Swims = 1.2f, GrabsBelow = 2f, StruckOver = 1.2f, ArmsReach = 0.8f, SeenPlain = 86f, SeenCalling = 155f;

    readonly MateFallen c;
    readonly CoreBoat ship;
    readonly QuickRun.WheelHand wheel = new() { Place = ShipPlan.Helm };
    readonly QuickRun.OarHand oars = new() { Place = QuickRun.OarPlace(BoatDesign.Ship) };
    readonly float dt;
    readonly Vector3[] flows = new Vector3[64];
    Vector2 mate, known;
    float peg = float.NaN;

    public MateRescue(MateFallen c)
    {
        this.c = c;
        dt = CoreBody.PhysicsStep * (Coarse ? 2f : 1f);
        QuickRun.SwellSaid(out var w);
        w.windStrength = c.wind;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, w);
        var way = Toward(c.off);
        ship = new CoreBoat(BoatDesign.Ship, new OpenSea(waves) { strength = NoBreakers ? -1f : c.wind }, Vector3.zero, Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg);
        ship.step.seaHeightsAt = (at, n, into) => ship.sea.SampleMany(at, n, into, flows);
        ship.crew.Add(wheel);
        ship.LayOnSea();
        ship.time = QuickRun.TourClock;
        ship.wind = w.Wind;
        float set = c.wind < 3.5f ? 1f : 0.5f;
        ship.step.SetAll(set);
        ship.step.Orders.Want(set);
        ship.body.velocity = new Vector3(way.x, 0f, way.y) * (c.wind < 2.5f ? 8f : 11f);
    }

    static Vector2 Toward(float off) => new(Mathf.Sin(off * Mathf.Deg2Rad), -Mathf.Cos(off * Mathf.Deg2Rad));

    Vector2 At => new(ship.body.position.x, ship.body.position.z);
    Vector2 Going => new(ship.body.velocity.x, ship.body.velocity.z);
    float Off => Mathf.Atan2(ship.body.Forward.x, -ship.body.Forward.z) * Mathf.Rad2Deg;
    float Ahead => Vector3.Dot(ship.body.velocity, ship.body.Forward);

    Vector2 InHull(Vector2 at)
    {
        var d = at - At;
        var f = new Vector2(ship.body.Forward.x, ship.body.Forward.z).normalized;
        return new Vector2(Vector2.Dot(d, new Vector2(f.y, -f.x)), Vector2.Dot(d, f));
    }

    static readonly float[] Half = Outline();

    static float[] Outline()
    {
        var half = new float[(int)ShipPlan.Length * 2 + 1];
        for (int i = 0; i < half.Length; i++) half[i] = HullPlan.HalfWidthAt(BoatDesign.Ship, ShipPlan.Stern + i * 0.5f, ShipPlan.Waterline);
        return half;
    }

    static float HalfAt(float z)
    {
        float at = Mathf.Clamp((z - ShipPlan.Stern) * 2f, 0f, Half.Length - 1.001f);
        return Mathf.Lerp(Half[(int)at], Half[(int)at + 1], at - (int)at);
    }

    static Vector2 OnHull(Vector2 l)
    {
        if (l.y >= ShipPlan.Stern && l.y <= ShipPlan.Bow && Mathf.Abs(l.x) <= HalfAt(l.y)) return l;
        var best = Vector2.zero;
        float nearest = float.MaxValue;
        for (int i = 0; i < Half.Length; i++)
        {
            var p = new Vector2(Mathf.Clamp(l.x, -Half[i], Half[i]), ShipPlan.Stern + i * 0.5f);
            float d = (p - l).sqrMagnitude;
            if (d >= nearest) continue;
            nearest = d;
            best = p;
        }
        return best;
    }

    Vector2 World(Vector2 l)
    {
        var f = new Vector2(ship.body.Forward.x, ship.body.Forward.z).normalized;
        return At + new Vector2(f.y, -f.x) * l.x + f * l.y;
    }

    float Wanted(float want) => Mathf.Clamp(-Mathf.DeltaAngle(Off, want) / 25f - ship.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);

    void WheelTo(float over) => wheel.Steer = Mathf.Clamp((over * Rudder.Most - ship.step.Rudder.set) / 3f, -1f, 1f);

    void LeavesTheWheel()
    {
        if (!ship.crew.Remove(wheel)) return;
        peg = PegPlan.Heading(ship.body.Forward);
    }

    void Tick()
    {
        ship.steer = float.IsNaN(peg) ? 0f : PegPlan.Steer(peg, PegPlan.Heading(ship.body.Forward), ship.body.angularVelocity.y * Mathf.Rad2Deg);
        ship.Tick(dt);
    }

    public static bool Coarse, NoBreakers;
    public const float Beside = 9f;
    public const float Most = 3.5f;

    static bool HasWheel(CoreBoat s) => s.crew.Exists(h => h.HasTiller);

    void RowsFor(Vector2 to, bool steersByOars)
    {
        var d = to - At;
        if (d.magnitude > 20f) d += new Vector2(0f, -Beside);
        float far = d.magnitude, bearing = Mathf.Atan2(d.x, -d.y) * Mathf.Rad2Deg;
        bool near = far < 28f;
        float byBow = Mathf.Abs(Mathf.DeltaAngle(Off, bearing));
        if (end == 0f || !near && (end > 0f ? byBow > 125f : byBow < 55f)) end = byBow < 95f || !steersByOars && far > BowFrom ? 1f : -1f;
        float want = end > 0f ? bearing : bearing + 180f, error = Mathf.Abs(Mathf.DeltaAngle(Off, want)), turn = Wanted(want);
        float speed = near ? 0f : Mathf.Clamp((far - 24f) * 0.05f, 0f, Most) * Mathf.Clamp01(1.2f - error / 90f);
        oars.Stroke = Mathf.Clamp((end * speed - Ahead) * 2f, -1f, 1f);
        if (near && Mathf.Abs(Ahead) < 0.35f) oars.Stroke = 0f;
        bool round = !near && error > 60f;
        if (!round) wayRound = 0f;
        else if (wayRound == 0f) wayRound = error > 120f && Mathf.Abs(ship.body.angularVelocity.y) > 0.01f ? Mathf.Sign(ship.body.angularVelocity.y) : Mathf.Sign(turn);
        if (round)
        {
            oars.Stroke = 0f;
            turn = wayRound;
        }
        oars.Turn = near ? 0f : turn;
        if (!steersByOars) WheelTo(near ? 0f : turn);
        else if (c.course && PegPlan.SteeredFromTheOars(oars.OarPort, oars.OarStarboard)) peg = float.NaN;
    }

    public const float SailsBackFrom = 70f, SailsBackOff = 60f, BowFrom = 90f;
    float end;

    void Handles(float t)
    {
        float since = t - c.after, luff = Mathf.Sign(c.off);
        if (since < 0f)
        {
            if (HasWheel(ship)) WheelTo(Wanted(c.off));
            return;
        }
        if (c.how == RescueHands.TwoFriends && !back)
        {
            var d = known - At;
            if (first) { first = false; back = d.magnitude < SailsBackFrom || Mathf.Abs(Mathf.Atan2(d.x, -d.y)) * Mathf.Rad2Deg < SailsBackOff; rowsDown = back; }
            if (!back)
            {
                if (since >= Walk && !ship.crew.Contains(oars)) ship.crew.Add(oars);
                float bearing = Mathf.Atan2(d.x, -d.y) * Mathf.Rad2Deg, error = Mathf.DeltaAngle(Off, bearing);
                about |= Off * luff < 0f && Mathf.Abs(error) < 50f;
                WheelTo(about ? Wanted(bearing) : luff);
                oars.Turn = about ? 0f : luff;
                oars.Stroke = !about && Mathf.Abs(Off) < 50f ? 0.5f : 0f;
                back = about && d.magnitude < 110f || since > 60f;
                return;
            }
        }
        if (c.how == RescueHands.SailsAbackThenOars || c.how == RescueHands.TwoFriends && !about && !rowsDown) aback |= Ahead < 2f || since > 25f;
        else aback = true;
        wheel.Throttle = aback && ship.step.Orders.Wanted > 0f ? -1f : 0f;
        switch (c.how)
        {
            case RescueHands.HardOver: WheelTo(luff); break;
            case RescueHands.SailsAbackThenOars:
            case RescueHands.HardOverThenOars:
                if (oarsFrom < 0f)
                {
                    WheelTo(luff);
                    if (since > 3f && Ahead < 3f && ship.step.Orders.Wanted <= 0f)
                    {
                        LeavesTheWheel();
                        oarsFrom = t + Walk;
                    }
                }
                else if (t >= oarsFrom)
                {
                    if (!ship.crew.Contains(oars)) ship.crew.Add(oars);
                    RowsFor(known, true);
                }
                break;
            case RescueHands.TwoFriends:
                if (since >= Walk && !ship.crew.Contains(oars)) ship.crew.Add(oars);
                rowsBack |= since >= Walk && Ahead < 3f;
                if (rowsBack) RowsFor(known, false);
                else
                {
                    float round = about ? Mathf.Sign(Off) : luff;
                    WheelTo(round);
                    oars.Stroke = about ? -1f : 0f;
                    oars.Turn = round;
                }
                break;
            case RescueHands.RowedStraightBack:
                if (since < 2.5f) { WheelTo(Wanted(c.off)); break; }
                if (oarsFrom < 0f) { LeavesTheWheel(); oarsFrom = t + Walk; }
                if (t >= oarsFrom)
                {
                    if (!ship.crew.Contains(oars)) ship.crew.Add(oars);
                    var d = known - At;
                    oars.Stroke = d.magnitude < 25f ? 0f : 1f;
                    oars.Turn = Wanted(Mathf.Atan2(d.x, -d.y) * Mathf.Rad2Deg);
                }
                break;
        }
    }

    float Onto(Vector2 l)
    {
        var v = ship.body.GetPointVelocity(ship.body.position + ship.body.Forward * l.y);
        float slope = (HalfAt(l.y + 0.5f) - HalfAt(l.y - 0.5f)) / 1f, side = l.x < 0f ? -1f : 1f;
        var outward = l.y <= ShipPlan.Stern + 0.3f ? new Vector3(0f, 0f, -1f) : new Vector3(side, 0f, -slope).normalized;
        return Vector3.Dot(v, ship.body.TransformDirection(outward));
    }

    float oarsFrom = -1f, wayRound;
    bool rowsBack, rowsDown, aback, back, about, first = true;

    public MateEnded Play(bool tell = false)
    {
        for (float t = -RunUp; t < 0f; t += dt)
        {
            WheelTo(Wanted(c.off));
            Tick();
        }
        var e = new MateEnded { nearest = 999f, told = tell ? new List<string>() : null };
        mate = known = World(new Vector2(Mathf.Sign(c.off) * 5f, 0f));
        float adrift = 0f, holds = 0f, needs = SailorDeeds.ClimbNeeds(false, 2.5f, 5f, c.wind), next = 0f, sees = c.calls ? SeenCalling : SeenPlain;
        bool left = false;
        for (float t = 0f; t < For; t += dt)
        {
            Handles(t);
            Tick();
            var l = InHull(mate);
            var on = OnHull(l);
            var gap = on - l;
            float far = (mate - At).magnitude, speed = Going.magnitude;
            if (far <= sees) known = mate;
            left |= gap.magnitude > 3f;
            e.furthest = Mathf.Max(e.furthest, far);
            if (left && t > c.after + 15f) e.nearest = Mathf.Min(e.nearest, gap.magnitude);
            if (left && gap.magnitude <= ArmsReach && speed <= GrabsBelow) holds += dt;
            else
            {
                if (left && gap.magnitude < 0.05f && Onto(l) > StruckOver) { e.struck = true; if (e.hit == null) e.hit = System.FormattableString.Invariant($"{t:0}s at ({l.x:0.0},{l.y:0.0}) ahead {Ahead:0.0} speed {speed:0.0}"); }
                holds = 0f;
                var to = World(on) - mate;
                mate += to.normalized * Mathf.Min(Swims * (1f - WashUpPlan.Slowest * WashUpPlan.Weariness(adrift)) * dt, to.magnitude);
            }
            if (holds > 0f) mate = World(l + gap * 0.5f);
            adrift = WashUpPlan.Tick(adrift, holds <= 0f, WashUpPlan.FarFromAll(far, false), dt);
            if (tell && t >= next)
            {
                e.told.Add(System.FormattableString.Invariant($"{t,4:0} s  {far,4:0} m off, she makes {speed:0.0} m/s, heading {Off:0} off the wind, sails {ship.step.Sail.set:0.0}, stroke {oars.Stroke:0.0}{(holds > 0f ? ", hanging on" : "")}{(adrift > 0f ? $", adrift {adrift:0} s" : "")}"));
                next += 5f;
            }
            e.seconds = t;
            if (holds >= needs) { e.aboard = true; return e; }
            if (WashUpPlan.IsLost(adrift)) { e.lost = true; return e; }
        }
        return e;
    }
}

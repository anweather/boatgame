using System.Collections.Generic;
using UnityEngine;

// Flying, a debug way of getting about (B243, B317): turned on and off by the Debug page's row or both sticks clicked together, left where you are, or, over land this machine has not raised yet, held in the air until it stands (Alighting: let go at once one fell through the island into the sea under it), and over such land carried up its slope and never into it, for its far shape is hollow (#1762); well above the sea or the ground the pace builds the longer the move is held (Flight), the right hand's trigger boosts and the left's brakes, the view widening and banking into a turn (#1530), and the body is laid out in the air (RobotBody's flying pose).
public partial class Sailor
{
    public bool Flying { get; private set; }
    public Vector3 FlightVelocity { get; private set; }
    public float FlightSpeed { get; private set; }

    public float BoostPulled { get; private set; }
    public float BrakePulled { get; private set; }

    float flyBoost, flyBank, flyYawWas;
    float flyOver;
    float flyHeld, flyLandAhead = float.MaxValue, flyLookedAt = -1f;
    static readonly List<IslandPlan> flyNear = new();

    readonly Alighting alighting = new();

    public void FlyOrAlight()
    {
        if (Flying) alighting.Ask();
        else Fly(true);
    }

    public void Fly(bool on)
    {
        if (on == Flying) return;
        if (on && boat != null) Leave(Vector3.up, 0.3f);
        else if (on) at = transform.position;
        Flying = on;
        alighting.Over();
        HangingOn = null;
        Diving = false;
        Climb = 0f;
        Under = 0f;
        Swimming = false;
        StandUp();
        InAir = true;
        rise = 0f;
        fly = Vector3.zero;
        flyHeld = flyOver = 0f;
        flyBoost = flyBank = 0f;
        flyYawWas = yaw;
        flyLookedAt = -1f;
        FlightVelocity = Vector3.zero;
        FlightSpeed = 0f;
        Debug.Log(on ? "FLY on, from " + at.ToString("F1") : "FLY off, dropping from " + at.ToString("F1"));
    }

    void FlyAbout(Vector2 move, bool up, bool down)
    {
        float dt = GameClock.StepAtMost(0.05f);
        if (boat != null) Leave(Vector3.up, 0.3f);
        var way = Flight.Way(yaw, pitch, move, up, down);
        flyHeld = SailorDeeds.Held(flyHeld, move, dt);
                if (SailorDeeds.FlyLooksAgain(GameClock.Time, flyLookedAt))
        {
            flyLookedAt = GameClock.Time;
            flyLandAhead = LandAhead(new Vector2(way.x, way.z), way.y);
        }
        flyOver = Flight.OverEased(flyOver, Flight.Over(at.y, theSea.HeightAt(at), Highest(new Vector2(at.x, at.z))), dt);
        flyBoost = Flight.Toward(flyBoost, BoostPulled, dt, Flight.Eases);
        FlightSpeed = Flight.Pace(FlightSpeed, flyHeld, Running, flyLandAhead, flyOver, flyBoost, BrakePulled, dt);
        float turning = SailorDeeds.Turning(flyYawWas, yaw, dt);
        flyYawWas = yaw;
        flyBank = Flight.Toward(flyBank, MenuRows.Open ? 0f : Flight.Bank(turning), dt, Flight.BankEases);
        FlightVelocity = way * FlightSpeed;
        at = SolidTrunks.Out(Flight.OverUnraised(at, at + FlightVelocity * dt, Unraised, dt), SolidTrunks.Room, -1f, 1f);
        moving = SailorDeeds.Moving(moving, Mathf.Clamp01(move.magnitude), dt);
        LookingAt = null;
        CouldHelp = Pulling = null;
        CouldBoard = null;
        Swimming = false;
        InAir = true;
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
    }

    System.Func<Vector2, float> highestAt;

    float LandAhead(Vector2 heading, float up)
    {
        var islands = GroundHere.Now;
        int seed = islands != null ? islands.Seed : 1;
        var here = new Vector2(at.x, at.z);
        float far = Flight.Top * Flight.ClearAhead;
        IslandPlan.Near(seed, here, far, flyNear);
        if (flyNear.Count == 0) return far;
        return Flight.LandAhead(highestAt ??= Highest, here, heading, far, at.y, up / Mathf.Max(heading.magnitude, 0.01f));
    }

    static float Highest(Vector2 p)
    {
        float most = -1000f;
        foreach (var plan in flyNear) most = Mathf.Max(most, plan.Height(p));
        return most;
    }

    static float Unraised(Vector2 p)
    {
        float most = float.NegativeInfinity;
        foreach (var plan in flyNear)
            if (plan.Covers(p) && GroundHere.Now?.ShowsNear(plan) == false) most = Mathf.Max(most, Flight.ClearsUnraised(new IslandSeen(plan).Shape(p, out _, out _, out _)));
        return most;
    }

    public Vector3 FlightLaid => SailorDeeds.FlightLaid(FlightVelocity, yaw);

    sealed class FlyingNow : WayOfBeing
    {
        public override int Order => 0;
        public override bool Takes(Sailor s, in Frame f)
        {
            if (!s.Flying) return false;
            if (s.alighting.Asked)
            {
                if (!s.alighting.Comes(HeldAshore.NoLandYet(s.at, s.alighting.Waited), GameClock.FrameTookSeconds))
                {
                    s.FlyAbout(Vector2.zero, false, false);
                    return true;
                }
                s.Fly(false);
                return false;
            }
            s.FlyAbout(f.move, f.up, f.down);
            return true;
        }
    }
}

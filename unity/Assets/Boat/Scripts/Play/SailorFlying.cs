using System.Collections.Generic;
using UnityEngine;

// Flying, a debug way of getting about (B243, B317): turned on and off by the Debug page's row or both sticks clicked together, left where you are; over open sea the pace builds the longer the move is held (Flight), the right hand's trigger boosts and the left's brakes, the view widening and banking into a turn (#1530), and the body is laid out in the air (RobotBody's flying pose).
public partial class Sailor
{
    public bool Flying { get; private set; }
    public Vector3 FlightVelocity { get; private set; }
    public float FlightSpeed { get; private set; }

    public float BoostPulled { get; private set; }
    public float BrakePulled { get; private set; }

    float flyBoost, flyBank, flyYawWas;
    float flyHeld, flyLandAhead = float.MaxValue, flyLookedAt = -1f;
    static readonly List<IslandPlan> flyNear = new();

    public void Fly(bool on)
    {
        if (on == Flying) return;
        if (on && boat != null) Leave(Vector3.up, 0.3f);
        else if (on) at = transform.position;
        Flying = on;
        HangingOn = null;
        Diving = false;
        Climb = 0f;
        Under = 0f;
        Swimming = false;
        StandUp();
        InAir = true;
        rise = 0f;
        fly = Vector3.zero;
        flyHeld = 0f;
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
        flyHeld = move.magnitude > 0.2f ? flyHeld + dt : 0f;
        float overSea = at.y - theSea.HeightAt(at);
        if (GameClock.Time - flyLookedAt > 0.25f || flyLookedAt < 0f)
        {
            flyLookedAt = GameClock.Time;
            flyLandAhead = LandAhead(new Vector2(way.x, way.z));
        }
        flyBoost = Flight.Toward(flyBoost, BoostPulled, dt, Flight.Eases);
        FlightSpeed = Flight.Pace(FlightSpeed, flyHeld, Running, flyLandAhead, overSea, flyBoost, BrakePulled, dt);
        float turning = dt > 0f ? Mathf.DeltaAngle(flyYawWas, yaw) / dt : 0f;
        flyYawWas = yaw;
        flyBank = Flight.Toward(flyBank, MenuRows.Open ? 0f : Flight.Bank(turning), dt, Flight.BankEases);
        FlightVelocity = way * FlightSpeed;
        at = SolidTrunks.Out(at + FlightVelocity * dt, SolidTrunks.Room, -1f, 1f);
        moving = Mathf.Lerp(moving, Mathf.Clamp01(move.magnitude), 1f - Mathf.Exp(-dt / 0.25f));
        LookingAt = null;
        CouldHelp = Pulling = null;
        CouldBoard = null;
        Swimming = false;
        InAir = true;
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
    }

    float LandAhead(Vector2 heading)
    {
        var islands = Islands.Instance;
        int seed = islands != null ? islands.seed : 1;
        var here = new Vector2(at.x, at.z);
        float far = Flight.Top * Flight.ClearAhead;
        IslandPlan.Near(seed, here, far, flyNear);
        if (flyNear.Count == 0) return far;
        return Flight.LandAhead(Highest, here, heading, far);
    }

    static float Highest(Vector2 p)
    {
        float most = -1000f;
        foreach (var plan in flyNear) most = Mathf.Max(most, plan.Height(p));
        return most;
    }

    public Vector3 FlightLaid => FlightVelocity.sqrMagnitude > 1f ? FlightVelocity : Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, -0.15f, 1f);

    sealed class FlyingNow : WayOfBeing
    {
        public override int Order => 0;
        public override bool Takes(Sailor s, in Frame f)
        {
            if (!s.Flying) return false;
            s.FlyAbout(f.move, f.up, f.down);
            return true;
        }
    }
}

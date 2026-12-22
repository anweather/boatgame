using UnityEngine;

public partial class Sailor
{
    bool Hang(ISea sea, Vector2 move, float dt)
    {
        var on = HangingOn;
        if (on == null || (!held[0] && !held[1]))
        {
            HangingOn = null;
            Climb = 0f;
            return false;
        }
        var grip = on.transform.TransformPoint(HangAt);
        float water = sea.Here ? sea.HeightAt(grip) : grip.y;
        float need = SailorDeeds.ClimbNeeds(on.design.awash, climbRaft, climbHull, sea.Here ? sea.Weather.windStrength : 0f);
        bool hauling = SailorDeeds.Hauling(held, move);
        Climb = SailorDeeds.Climbed(Climb, hauling, dt, need);
        if (Climb >= 1f)
        {
            HangingOn = null;
            Climb = 0f;
            Board(on, grip);
            return true;
        }
        at = SailorDeeds.HangingAt(grip, SailorDeeds.Outward(grip, on.transform.position), water, headAbove, standHeight, Climb);
        Swimming = true;
        Under = 0f;
        floatAt = water;
        CouldBoard = on;
        moving = SailorDeeds.Moving(moving, hauling ? 1f : 0f, dt);
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
        return true;
    }

    sealed class HangingNow : WayOfBeing
    {
        public override int Order => 20;
        public override bool Takes(Sailor s, in Frame f)
        {
            if (s.boat != null || s.HangingOn == null) return false;
            s.OffBoat();
            return s.Hang(s.theSea, f.move, GameClock.StepAtMost(0.05f));
        }
    }
}

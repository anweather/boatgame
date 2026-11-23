using UnityEngine;

public partial class Sailor
{
    bool Hang(Sea sea, Vector2 move, float dt)
    {
        var on = HangingOn;
        if (on == null || (!held[0] && !held[1]))
        {
            HangingOn = null;
            Climb = 0f;
            return false;
        }
        var grip = on.transform.TransformPoint(HangAt);
        float water = sea != null ? sea.HeightAt(grip) : grip.y;
        float need = (on.design.awash ? climbRaft : climbHull) * (1f + 0.25f * (sea != null ? sea.weather.windStrength : 0f));
        bool hauling = held[0] && held[1] && move.y > 0.3f;
        Climb = hauling ? Climb + dt / need : Mathf.Max(0f, Climb - dt * 0.6f);
        if (Climb >= 1f)
        {
            HangingOn = null;
            Climb = 0f;
            Board(on, grip);
            return true;
        }
        var outward = grip - on.transform.position;
        outward.y = 0f;
        outward = outward.sqrMagnitude > 1e-4f ? outward.normalized : Vector3.forward;
        float eye = Mathf.Max(water + headAbove, grip.y - 0.25f) + Climb * 0.75f;
        at = new Vector3(grip.x, eye - standHeight, grip.z) + outward * Mathf.Lerp(0.4f, 0.1f, Climb);
        Swimming = true;
        Under = 0f;
        floatAt = water;
        CouldBoard = on;
        moving = Mathf.Lerp(moving, hauling ? 1f : 0f, 1f - Mathf.Exp(-dt / 0.25f));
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
            return s.Hang(Sea.Instance, f.move, GameClock.StepAtMost(0.05f));
        }
    }
}

using UnityEngine;

// One's own body hanging on to a boat's side from the water: carried with the grip, hauling oneself up while both hands hold and one pushes on, sinking back when one does not, let go when no hand holds, aboard when the haul is done. A boat with sides takes longer than a raft awash, and the wind longer still.
public static class OwnHang
{
    public enum Now { Hangs, LetGo, Aboard }

    public static Now Step(BodyNumbers n, BodyState s, Vector3 grip, Vector3 boat, bool awash, float water, float wind, bool left, bool right, float forward, float dt)
    {
        if (!left && !right)
        {
            s.haul = 0f;
            return Now.LetGo;
        }
        bool hauling = left && right && forward > SailorDeeds.HaulsFrom;
        s.haul = SailorDeeds.Climbed(s.haul, hauling, dt, SailorDeeds.ClimbNeeds(awash, n.haulsOntoRaftIn, n.haulsOntoHullIn, wind));
        if (s.haul >= 1f)
        {
            s.haul = 0f;
            return Now.Aboard;
        }
        s.at = SailorDeeds.HangingAt(grip, SailorDeeds.Outward(grip, boat), water, n.headAboveWater, n.eyesHigh, s.haul);
        s.swimming = true;
        s.under = 0f;
        s.floatAt = water;
        s.moving = SailorDeeds.Moving(s.moving, hauling ? 1f : 0f, dt);
        return Now.Hangs;
    }
}

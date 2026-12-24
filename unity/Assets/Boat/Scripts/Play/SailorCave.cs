using UnityEngine;

// The sailor in a cave (-hollow-ways, DarkWalk), by PassageBody's rules: walking on makes one stoop, kneel and lie as the roof comes down, turn the shoulders where it is narrow, wade, swim and go under where the way does, with one breath; a hand closed by a rope or by rungs in the rock climbs, both of them with the torch in the teeth. No key is new: the move keys, the look, the jump and the two hands. What the hands hold and the view are the sailor's own.
public partial class Sailor
{
    const float CaveMovedAway = 1.2f;

    PassageBody inCave;
    ICaveRock caveOf;

    public PassageBody InCave => boat == null && DarkWalk.At(at) ? inCave : null;

    void ThroughTheCave(Vector2 move, bool took, bool[] hand)
    {
        OffBoat();
        float dt = GameClock.StepAtMost(0.05f);
        var place = DarkWalk.Now.In(at);
        if (inCave == null || caveOf != DarkWalk.Now.shape || (inCave.at - place).sqrMagnitude > CaveMovedAway * CaveMovedAway)
        {
            inCave = new PassageBody(DarkWalk.Now.shape, place) { high = Mathf.Clamp(standHeight - lowered + PassageBody.EyeUnder, PassageBody.Least, PassageBody.Tall), breath = Breath * PassageBody.Breath };
            caveOf = DarkWalk.Now.shape;
        }
        inCave.torch = Holding[0] == null && Holding[1] == null && Carrying > 0;
        bool was = inCave.swims;
        inCave.Step(dt, new BodyAsks { yaw = (yaw - WaysHere.Turned) * Mathf.Deg2Rad, pitch = -pitch * Mathf.Deg2Rad, ahead = move.y, side = move.x, jump = jumped, left = held[0], right = held[1] });
        at = DarkWalk.Now.Out(inCave.at);
        own.lowered = standHeight - (inCave.high - PassageBody.EyeUnder);
        Swimming = inCave.swims;
        InAir = !inCave.grounded && !inCave.swims && inCave.holds == null;
        Breath = inCave.breath / PassageBody.Breath;
        Under = inCave.under ? Mathf.Max(0.06f, DarkWalk.Now.shape.WaterAt(inCave.at.x, inCave.Eye - 0.2f, inCave.at.z) - inCave.Eye) : 0f;
        if (Swimming && !was && theSea.Here) Wake.Splash(at + Vector3.up * inCave.high, 0.4f, 0.2f);
        rise = 0f;
        fly = Vector3.zero;
        JumpedFrom = at;
        JumpTop = at.y;
        moving = SailorSums.Moving(moving, move, dt);
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
        LendAHand(took, hand);
    }

    sealed class InACave : WayOfBeing
    {
        public override int Order => 25;

        public override bool Takes(Sailor s, in Frame f)
        {
            if (s.boat != null || s.HangingOn != null || !DarkWalk.At(s.at)) return false;
            s.ThroughTheCave(f.move, f.took, f.hand);
            return true;
        }

        public override bool Places(Sailor s, Vector3 headBack)
        {
            if (s.boat != null || s.HangingOn != null || !DarkWalk.At(s.at)) return false;
            s.PlaceAfoot(headBack);
            return true;
        }
    }
}

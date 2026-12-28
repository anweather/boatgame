using UnityEngine;

// The player under a wing of sailcloth (brief 412): the flight is World/WingFlight's, begun by the wings of the town (City/Game/WingsInPlay) and read from WingHeld; here the move keys are the bar and the lean, the look leans a little, one hand closed is that hand off the bar, the feet and the eyes go with the wing, and one's own two hands hold its bar, on foot too. Coming down, the feet are given back in the air, a little over what they came to, so that landing, falling in and swimming are the player's own as ever.
public partial class Sailor
{
    bool wasUnderTheWing;

    void GoesUnderTheWing(in Frame f)
    {
        float dt = GameClock.StepAtMost(0.05f);
        var w = WingHeld.Mine;
        if (!wasUnderTheWing)
        {
            EaseTheView();
            StandUp();
        }
        wasUnderTheWing = true;
        OffBoat();
        CouldBoard = null;
        HangingOn = null;
        Climb = Under = 0f;
        Swimming = false;
        yaw += w.Goes(dt, new WingWish(f.move, yaw * Mathf.Deg2Rad, f.hand[0] != f.hand[1] ? 1 : 2)) * Mathf.Rad2Deg;
        at = w.Feet;
        fly = Vector3.zero;
        rise = 0f;
        InAir = true;
        JumpedFrom = at;
        JumpTop = at.y;
        moving = 0f;
        if (!w.Flies) EaseTheView();
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
    }

    void LooksFromTheWing()
    {
        var w = WingHeld.Mine;
        var (look, up) = w.Eyes(yaw * Mathf.Deg2Rad, -pitch * Mathf.Deg2Rad);
        var facing = Quaternion.LookRotation(look, up);
        view.transform.SetPositionAndRotation(w.At, facing);
        if (restFov > 0f) view.fieldOfView = SailorDeeds.Widened(view.fieldOfView, restFov, 0f, GameClock.Step);
        var (right, above, ahead) = w.Frame;
        Vector3 On(int hand) => w.At + WingFlight.InFrame(right, above, ahead, WingSeen.Hand(hand, w.Bar, w.Lean));
        var body = Quaternion.LookRotation(ahead, above);
        if (arms != null && robot == null) arms.Pose(w.At + ahead * WingSeen.BodyAhead, body, On(0), On(1), facing);
        if (robot == null) return;
        robot.Deck = null;
        for (int i = 0; i < 2; i++) if (!held[i] || held[1 - i]) robot.GraspsRung(i, right);
        robot.Pose(w.At + ahead * WingSeen.BodyAhead, yaw, 0f, 0f, true, pitch, HandOff(0, facing) ?? On(0), HandOff(1, facing) ?? On(1), ahead, Rest.Pose.Up, false, true);
    }

    Vector3? HandOff(int i, Quaternion facing) => held[i] && !held[1 - i] ? WingHeld.Mine.At + facing * new Vector3(i == 0 ? -0.16f : 0.16f, -0.12f, 0.95f) : null;

    Vector3? WingHand(int i, Vector3 head, Quaternion turned)
    {
        if (!WingHeld.Carries || Swimming) return null;
        if (robot != null) robot.GraspsRung(i, turned * Vector3.right);
        return head + turned * WingSeen.Hand(i, 0f, 0f);
    }

    sealed class UnderAWing : WayOfBeing
    {
        public override int Order => 5;

        public override bool Takes(Sailor s, in Frame f)
        {
            if (s.boat != null || !WingHeld.Aloft)
            {
                s.wasUnderTheWing = false;
                return false;
            }
            s.GoesUnderTheWing(f);
            return true;
        }

        public override bool Places(Sailor s, Vector3 headBack)
        {
            if (s.boat != null || !WingHeld.Aloft) return false;
            s.LooksFromTheWing();
            return true;
        }
    }
}

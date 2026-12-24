using UnityEngine;

// The player where no ground is: out on a beam with a rope round them, or hanging from it (-hold-the-rope). Whoever keeps such a deed says where the feet are (CarriedElse.stands); here they are put there, the look stays free, the rest key crouches and gets up again, and which way one wants to go is handed back (wants). As soon as nobody says so any more one is on one's own feet again.
public partial class Sailor
{
    sealed class OnARope : WayOfBeing
    {
        public override int Order => 25;

        public override bool Takes(Sailor s, in Frame f)
        {
            var carried = CarriedElse.Now;
            if (s.boat != null || carried.stands is not { } feet)
            {
                carried.wants = carried.Both ? SailorDeeds.Heading(s.yaw, f.move) : Vector3.zero;
                return false;
            }
            s.OffBoat();
            s.OnTheRope(feet, f);
            return true;
        }
    }

    void OnTheRope(Vector3 feet, in Frame f)
    {
        CarriedElse.Now.wants = SailorDeeds.Heading(yaw, f.move);
        if (f.rest) Pose = Pose == Rest.Pose.Crouched ? Rest.Pose.Up : Rest.Pose.Crouched;
        else if (Rest.Seated(Pose)) StandUp();
        float gone = new Vector2(feet.x - at.x, feet.z - at.z).magnitude;
        moving = Mathf.MoveTowards(moving, gone > 0.1f * GameClock.Step ? 1f : 0f, GameClock.Step * 4f);
        (at, rise, fly, InAir, Swimming) = (feet, 0f, Vector3.zero, false, false);
        Stride.Settled();
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
    }
}

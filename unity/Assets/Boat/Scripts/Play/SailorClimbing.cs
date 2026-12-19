using UnityEngine;

// Climbing the ship's rope ladders (B264, D7, ShipClimb): an empty hand closed looking at a ladder within reach takes a rung; with both hands on it the move forward climbs hand over hand and back climbs down, each hand on its own rung; one hand holds you where you are; both let go and you drop to what is under you. At the top of the main mast's ladders you step into the crow's nest, at the foot onto the main deck; from the nest a hand closed on a ladder's head takes it again.
public partial class Sailor
{
    public int Climbing { get; private set; } = -1;
    public float ClimbedTo { get; private set; }
    public bool OnALadder => Climbing >= 0;

    bool TakeARung(bool[] hand)
    {
        if (boat == null || !ShipWalk.Walks(boat.design) || LookingAt != null) return false;
        bool closing = closedNow[0] && !Laden[0] || closedNow[1] && !Laden[1];
        if (!closing || Holding[0] != null || Holding[1] != null || CarriesLoose) return false;
        var eye = view.transform;
        var eyes = boat.transform.InverseTransformPoint(eye.position);
        var look = boat.transform.InverseTransformDirection(eye.forward);
        if (!ShipClimb.Taken(eyes, look, out int ladder, out float t)) return false;
        EaseTheView();
        Climbing = ladder;
        ClimbedTo = t;
        var facing = ShipClimb.Facing(ladder);
        yaw = Mathf.Atan2(facing.x, facing.z) * Mathf.Rad2Deg;
        pitch = Mathf.Clamp(pitch, -20f, 20f);
        StandUp();
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CLIMB took the {0}'s ladder at {1:0.0} m", ShipClimb.Of(ladder).mast.name, t));
        return true;
    }

    void ClimbFrame(Vector2 move, bool[] hand)
    {
        int i = Climbing;
        bool both = hand[0] && hand[1], either = hand[0] || hand[1];
        if (!either)
        {
            LetGoTheLadder(false);
            return;
        }
        if (both)
        {
            float was = ClimbedTo;
            ClimbedTo = Mathf.Clamp(ClimbedTo + move.y * ShipClimb.Speed * GameClock.Step, 0f, ShipClimb.Top(i));
            moving = Mathf.Lerp(moving, Mathf.Abs(ClimbedTo - was) > 1e-5f ? 1f : 0f, 1f - Mathf.Exp(-GameClock.Step / 0.25f));
            if (move.y > 0.3f && ShipClimb.AtTheTop(i, ClimbedTo) && ShipClimb.ToTheNest(i))
            {
                OffTheLadder(ShipClimb.StepOffAtHead(i), "into the crow's nest");
                return;
            }
            if (move.y < -0.3f && ShipClimb.AtTheFoot(ClimbedTo))
            {
                OffTheLadder(ShipClimb.StepOffAtFoot(i), "onto the main deck");
                return;
            }
        }
        feet = ShipClimb.FeetAt(i, ClimbedTo);
        var facing = ShipClimb.Facing(i);
        transform.localPosition = feet;
        transform.localRotation = Quaternion.LookRotation(facing, Vector3.up);
    }

    void OffTheLadder(Vector3 onto, string where)
    {
        Debug.Log($"CLIMB stepped off the {ShipClimb.Of(Climbing).mast.name}'s ladder {where}");
        EaseTheView();
        Climbing = -1;
        feet = onto;
        feet.y = ShipWalk.FloorUnder(onto + Vector3.up * 0.1f, onto.y, HatchShut);
        transform.localPosition = feet;
    }

    void LetGoTheLadder(bool quiet)
    {
        if (Climbing < 0) return;
        var from = ShipClimb.FeetAt(Climbing, ClimbedTo);
        if (!quiet) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CLIMB let go of the {0}'s ladder {1:0.0} m up: dropped", ShipClimb.Of(Climbing).mast.name, ClimbedTo));
        Climbing = -1;
        var under = new Vector3(from.x, from.y, from.z);
        under.x = Mathf.Clamp(under.x, -(ShipParts.Half(under.z) - 0.6f), ShipParts.Half(under.z) - 0.6f);
        float y = ShipPlan.MainDeck;
        foreach (var f in ShipParts.Floors)
            if (f.Holds(under.x, under.z) && f.y <= from.y + 0.05f && f.y > y) y = f.y;
        feet = new Vector3(under.x, y, under.z);
        transform.localPosition = feet;
        dipSpeed -= Mathf.Min(Mathf.Sqrt(2f * 9.81f * Mathf.Max(0f, from.y - y)), 6f) * joltBy;
    }

    Vector3 ClimbEyes() => boat.transform.TransformPoint(ShipClimb.EyesAt(Climbing, ClimbedTo));

    void PlaceClimbing()
    {
        int i = Climbing;
        var eyes = ClimbEyes();
        var facing = ShipClimb.Facing(i);
        float bodyYaw = Heading(boat) + Mathf.Atan2(facing.x, facing.z) * Mathf.Rad2Deg;
        var tilt = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, boat.transform.up), rideShare);
        var turn = tilt * Quaternion.Euler(pitch, Heading(boat) + yaw, 0f);
        view.transform.SetPositionAndRotation(eyes, turn);
        var body = Quaternion.Euler(0f, bodyYaw, 0f);
        var at = HandsOnRungs;
        HandsOnRungsBefore[0] = at[0];
        HandsOnRungsBefore[1] = at[1];
        for (int h = 0; h < 2; h++)
        {
            var shoulder = boat.transform.InverseTransformPoint(ShoulderOf(eyes, body, h));
            float reach = robot != null ? robot.ArmLength(h) * ReachShare : Grips.Reach;
            at[h] = boat.transform.TransformPoint(ShipClimb.HandWithin(i, ClimbedTo, h, shoulder, reach));
        }
        if (arms != null)
        {
            arms.Pose(eyes, body, at[0], at[1], turn);
            var feetAt = transform.position;
            arms.Stand(eyes, body, feetAt + Vector3.up * 0.9f, feetAt + body * new Vector3(-0.13f, 0.05f, 0f), feetAt + body * new Vector3(0.13f, 0.05f, 0f), body * Vector3.forward);
        }
        if (robot != null)
        {
            robot.Deck = boat;
            robot.DeckFloor = feet.y;
            robot.Pose(eyes, bodyYaw, 0f, Mathf.Max(0f, RobotBody.EyeHeight - (eyes.y - transform.position.y)), false, pitch, at[0], at[1], null, Rest.Pose.Up, false);
        }
    }

    public Vector3[] HandsOnRungs { get; } = new Vector3[2];
    public Vector3[] HandsOnRungsBefore { get; } = new Vector3[2];

    const float ReachShare = 0.95f;

    public bool TestClimb(int ladder, float at)
    {
        if (boat == null || !ShipWalk.Walks(boat.design) || ladder < 0 || ladder >= ShipClimb.Count) return false;
        Climbing = ladder;
        ClimbedTo = Mathf.Clamp(at, 0f, ShipClimb.Top(ladder));
        return true;
    }
}

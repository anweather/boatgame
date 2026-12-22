using UnityEngine;

public partial class Sailor
{
    System.Func<bool> sitAboard, lieAboard;
    bool triggerHeld;

    void OnDeckFrame(Vector2 move, bool[] hand, bool jump, bool rest)
    {
        if (OnALadder)
        {
            ClimbFrame(move, hand);
            return;
        }
        FindLookingAt();
        FindPost();
        if (TakeARung(hand))
        {
            ClimbFrame(move, hand);
            return;
        }
        int gun = Holding[0] != null && Holding[0].grip == Grip.HarpoonGun ? 0 : Holding[1] != null && Holding[1].grip == Grip.HarpoonGun ? 1 : -1;
        bool trigger = gun >= 0 && hand[1 - gun] && Holding[1 - gun] == null;
        if (trigger && !triggerHeld) boat.Harpoon.Trigger();
        triggerHeld = trigger;
        for (int i = 0; i < 2; i++)
        {
            if (gun >= 0 && i != gun) continue;
            if (hand[i] && Holding[i] == null && !Laden[i] && !Reaching && Free(LookingAt))
            {
                if (LookingAt.grip == Grip.Rowing && !boat.design.crewedOars) TakeTheOars(i);
                else Grab(i, LookingAt);
            }
            else if (!hand[i] && Holding[i] != null && !(AtTheOars && hand[OarsTakenBy])) LetGo(i);
        }

        YieldToMates();
        bool fixedHand = System.Array.Exists(Holding, h => h != null && h.grip is Grip.Tiller or Grip.Oar or Grip.Rowing or Grip.Sheet or Grip.Halyard or Grip.Anchor or Grip.HarpoonGun);
        bool bails = System.Array.Exists(Holding, h => h != null && h.grip == Grip.Bucket) && Mathf.Abs(move.y) > 0.3f;
        Settle(rest, move.magnitude > 0.2f && !fixedHand && !bails, true, sitAboard ??= SitAboard, lieAboard ??= LieAboard);
        if (GustThrows()) return;
        Work(move);
        if (boat == null) return;
        transform.localPosition = feet;
        transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

        FindCrewMateInWater();
        HelpDowned(hand);
        bool pulls = CouldHelp != null && (hand[0] && Holding[0] == null && !Laden[0] || hand[1] && Holding[1] == null && !Laden[1]);
        Pulling = pulls ? CouldHelp : null;
        pulled = pulls ? pulled + GameClock.Step : 0f;
        if (pulls && pulled >= pullFor)
        {
            pulled = 0f;
            var toward = boat.transform.InverseTransformPoint(CouldHelp.Eyes) - feet;
            toward.y = 0f;
            CouldHelp.PullAboard(boat, feet + toward.normalized * 0.7f);
            Debug.Log("NET PULL a crew mate out of the water");
        }

        if (jump && !HasTiller && System.Array.TrueForAll(Holding, h => h == null || h.carried))
        {
            var way = Quaternion.Euler(0f, yaw, 0f) * (move.sqrMagnitude > 0.01f ? new Vector3(move.x, 0f, move.y) : Vector3.forward);
            var probe = feet + way.normalized * 0.7f;
            bool overEdge = ShipWalk.Walks(boat.design) ? ShipWalk.OverHerSide(boat.design, probe) && !ShipWalk.SurfaceAt(probe, out _) : (Within(boat.design, probe) - new Vector3(probe.x, Floor(boat.design), probe.z)).sqrMagnitude > 0.04f;
            if (overEdge)
            {
                var over = boat.transform.TransformDirection(way);
                if (Ahead(transform.position, over, boat, true, out var to, out _) != Beyond.Water) JumpOff(way, to);
                else if (DeepEnoughToDive(transform.position, over)) Leap(way, true);
                else JumpOff(way, Bottom(transform.position, over));
            }
            else if (ShipWalk.Walks(boat.design) && hopAt < 0f) hopAt = GameClock.Time;
        }
    }

    public const float HopSpeed = 2.4f;
    float hopAt = -1f;

    public int Hops { get; private set; }

    float Hopped()
    {
        if (hopAt < 0f) return 0f;
        float t = GameClock.Time - hopAt, h = CrewSums.Hop(HopSpeed, t);
        if (h > 0f) return h;
        hopAt = -1f;
        Hops++;
        return 0f;
    }

    void PlaceAboard(Vector3 headBack)
    {
        if (OnALadder)
        {
            PlaceClimbing();
            return;
        }
        var fwd = Vector3.ProjectOnPlane(boat.transform.forward, Vector3.up);
        float heading = fwd.sqrMagnitude > 1e-4f ? Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg : 0f;
        var root = boat.Root;
        if (root.Afloat.Slam > 0.8f && GameClock.Time - joltedAt > 0.3f)
        {
            joltedAt = GameClock.Time;
            dipSpeed -= Mathf.Min(root.Afloat.Slam, 6f) * joltBy;
        }
        if (root.Afloat.StruckAt > struckSeen)
        {
            struckSeen = root.Afloat.StruckAt;
            dipSpeed -= Mathf.Min(root.Afloat.StruckBy, 8f) * joltBy;
        }
        float dt = GameClock.StepAtMost(0.05f);
        dipSpeed += (-dip * 180f - dipSpeed * 16f) * dt;
        dip += dipSpeed * dt;
        var eyes = transform.position + Vector3.up * (EyesAboard - lowered + Mathf.Clamp(dip, -0.35f, 0.1f) + Hopped()) + boat.transform.TransformVector(headBack) + Swayed();
        bool seated = Rest.Seated(Pose);
        steadyEyes = seated ? Rest.Steady(steadyEyes, eyes.y, GameClock.FrameTookSeconds) : eyes.y;
        eyes.y = steadyEyes;
        var tilt = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, boat.transform.up), seated ? Rest.TiltShare(rideShare, GameClock.Multiplier) : rideShare);
        var turn = tilt * Quaternion.Euler(pitch, heading + yaw, 0f);
        view.transform.SetPositionAndRotation(eyes + LeanedAhead(), turn);
        var going = root.Body.linearVelocity; going.y = 0f;
        view.fieldOfView = Mathf.Lerp(view.fieldOfView, restFov + Mathf.Clamp(going.magnitude - 3f, 0f, 9f) * widenBy, 1f - Mathf.Exp(-dt / 0.6f));

        var at = handsAboard;
        var body = Quaternion.Euler(0f, heading + yaw, 0f);
        CarryNow(eyes, turn);
        var loose = looseAboard;
        for (int i = 0; i < 2; i++)
        {
            loose[i] = false;
            var h = Holding[i];
            if (h != null && h.carried)
            {
                float dip = boat.Rowing.BailDip(Bailing);
                var carry = ShoulderOf(eyes, body, i) + body * new Vector3(i == 0 ? 0.06f : -0.06f, -Grips.CarryBelow - dip - Grips.CarryOver, Grips.CarryAhead);
                h.transform.position = carry;
                at[i] = carry + Vector3.up * Grips.CarryOver;
            }
            else if (h != null) h.Aim = at[i] = h.HandAt(ShoulderOf(eyes, body, i), ArmReach(i), false, true);
            else if (HeldOn(i, eyes, body) is Vector3 on)
            {
                at[i] = on;
                loose[i] = true;
            }
            else at[i] = eyes + turn * new Vector3(i == 0 ? -0.24f : 0.24f, -0.24f, 0.5f);
        }
        if (Holding[0] != null && Holding[0].grip == Grip.Sheet || Holding[1] != null && Holding[1].grip == Grip.Sheet) boat.Rig.SheetThroughTheHand();
        if (arms != null)
        {
            arms.Pose(eyes, body, at[0], at[1], turn);
            var deck = transform.position;
            var hips = deck + body * new Vector3(0f, 0.3f, -0.2f) + Vector3.up * Mathf.Clamp(dip, -0.2f, 0.05f);
            arms.Stand(eyes, body, hips, deck + body * new Vector3(-0.13f, 0.06f, -0.42f), deck + body * new Vector3(0.13f, 0.06f, -0.42f), body * new Vector3(0f, -0.25f, 1f));
        }
        if (robot != null)
        {
            robot.Deck = boat;
            robot.DeckFloor = FloorHere(boat.design);
            robot.Pose(eyes, heading + Body, 0f, RobotBody.EyeHeight - EyesAboard + lowered, false, pitch, HandAboard(0, eyes, heading), HandAboard(1, eyes, heading), null, Pose, OnEdge);
        }
    }

    readonly Vector3[] handsAboard = new Vector3[2];
    readonly bool[] looseAboard = new bool[2];

    Vector3? HandAboard(int i, Vector3 eyes, float heading) => Holding[i] != null || looseAboard[i] ? handsAboard[i] : Pulling != null && held[i] ? Pulling.Eyes + Vector3.up * 0.15f : FreeHand(i, eyes, Quaternion.Euler(0f, heading + Body, 0f), Quaternion.Euler(pitch, heading + yaw, 0f));

    sealed class AboardNow : WayOfBeing
    {
        public override int Order => 40;
        public override bool Takes(Sailor s, in Frame f)
        {
            if (s.boat == null) return false;
            s.OnDeckFrame(f.move, f.hand, f.jump, f.rest);
            return true;
        }

        public override bool Places(Sailor s, Vector3 headBack)
        {
            if (s.boat == null) return false;
            s.PlaceAboard(headBack);
            return true;
        }
    }
}

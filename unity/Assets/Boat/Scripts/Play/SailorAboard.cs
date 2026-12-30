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
        FindCut();
        if (TakeARung(hand))
        {
            ClimbFrame(move, hand);
            return;
        }
        int gun = AboardSums.GunHand(Holding[0] != null && Holding[0].grip == Grip.HarpoonGun, Holding[1] != null && Holding[1].grip == Grip.HarpoonGun);
        bool trigger = AboardSums.Trigger(gun, hand, gun >= 0 && Holding[1 - gun] == null);
        if (trigger && !triggerHeld) boat.Harpoon.Trigger();
        triggerHeld = trigger;
        for (int i = 0; i < 2; i++)
        {
            if (gun >= 0 && i != gun) continue;
            if (hand[i] && Holding[i] == null && !Laden[i] && !AtPurse(i) && !Reaching && Free(LookingAt))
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
        bool pulls = CouldHelp != null && (hand[0] && Holding[0] == null && !Laden[0] && !AtPurse(0) || hand[1] && Holding[1] == null && !Laden[1] && !AtPurse(1));
        Pulling = pulls ? CouldHelp : null;
        pulled = pulls ? pulled + GameClock.Step : 0f;
        if (pulls && pulled >= pullFor)
        {
            pulled = 0f;
            CouldHelp.PullAboard(boat, AboardSums.PulledTo(feet, boat.transform.InverseTransformPoint(CouldHelp.Eyes) - feet));
            Debug.Log("NET PULL a crew mate out of the water");
        }

        if (jump && !HasTiller && System.Array.TrueForAll(Holding, h => h == null || h.carried))
        {
            var way = AboardSums.JumpWay(yaw, move);
            var probe = AboardSums.JumpProbeAt(feet, way);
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
        float heading = AboardSums.Heading(boat.transform.forward);
        var root = boat.Root;
        if (AboardSums.Slammed(root.Afloat.Slam, GameClock.Time, joltedAt))
        {
            joltedAt = GameClock.Time;
            dipSpeed -= AboardSums.SlamJolt(root.Afloat.Slam, joltBy);
        }
        if (root.Afloat.StruckAt > struckSeen)
        {
            struckSeen = root.Afloat.StruckAt;
            dipSpeed -= AboardSums.StruckJolt(root.Afloat.StruckBy, joltBy);
        }
        float dt = GameClock.StepAtMost(0.05f);
        AboardSums.Spring(ref dip, ref dipSpeed, dt);
        var eyes = transform.position + Vector3.up * AboardSums.EyesUp(EyesAboard, lowered, dip, Hopped()) + boat.transform.TransformVector(headBack) + Swayed();
        bool seated = Rest.Seated(Pose);
        steadyEyes = seated ? Rest.Steady(steadyEyes, eyes.y, GameClock.FrameTookSeconds) : eyes.y;
        eyes.y = steadyEyes;
        var turn = LooksAboard(seated);
        var bent = BentDown.Asked(Shared.Me);
        var bows = BentDown.Moves(eyes, bent);
        eyes += bows;
        view.transform.SetPositionAndRotation(eyes + LeanedAhead(), turn);
        view.fieldOfView = AboardSums.Widened(view.fieldOfView, restFov, root.Body.linearVelocity, widenBy, dt);

        var at = handsAboard;
        var body = Quaternion.Euler(0f, heading + yaw, 0f);
        CarryNow(eyes, turn);
        var loose = looseAboard;
        bool sheet = Holding[0] != null && Holding[0].grip == Grip.Sheet || Holding[1] != null && Holding[1].grip == Grip.Sheet;
        if (sheet) boat.Rig.SheetThroughTheHand();
        for (int i = 0; i < 2; i++)
        {
            loose[i] = false;
            var h = Holding[i];
            if (h != null && h.carried)
            {
                float dip = boat.Rowing.BailDip(Bailing);
                var carry = SeesOwnHands ? OwnHands.Carried(eyes, body, i, dip) : AboardSums.Carried(ShoulderOf(eyes, body, i), body, i, dip);
                h.transform.position = carry;
                at[i] = OwnReach(i, eyes, body, carry + Vector3.up * Grips.CarryOver);
            }
            else if (h != null) h.Aim = at[i] = HandOn(i, h, ShoulderOf(eyes, body, i));
            else if (HeldOn(i, eyes, body) is Vector3 on)
            {
                at[i] = on;
                loose[i] = true;
            }
            else if (bent is { } low)
            {
                at[i] = Vector3.Lerp(AboardSums.EmptyHand(eyes, turn, i), low.Hand(i), low.share);
                loose[i] = true;
            }
            else at[i] = AboardSums.EmptyHand(eyes, turn, i);
        }
        if (sheet) boat.Rig.SheetThroughTheHand();
        if (arms != null)
        {
            arms.Pose(eyes, body, at[0], at[1], turn);
            var deck = transform.position;
            var hips = AboardSums.Hips(deck, body, dip);
            arms.Stand(eyes, body, hips, AboardSums.Foot(deck, body, 0), AboardSums.Foot(deck, body, 1), AboardSums.Facing(body));
        }
        if (robot != null)
        {
            robot.Deck = boat;
            robot.DeckFloor = FloorHere(boat.design);
            for (int i = 0; i < 2; i++)
                if (Holding[i] != null) robot.GraspsHandle(i, Holding[i], body * Vector3.right);
                else if (looseAboard[i] && bent == null) robot.GraspsLoose(i, LooseThings.Me, TakesFrom(i, eyes, body), at[i]);
            robot.BendsTo(bent?.share ?? 0f);
            robot.Pose(eyes, heading + Body, 0f, RobotBody.EyeHeight - EyesAboard + lowered - bows.y, false, pitch, HandAboard(0, eyes, heading), HandAboard(1, eyes, heading), null, Pose, OnEdge);
        }
    }

    readonly Vector3[] handsAboard = new Vector3[2];
    readonly bool[] looseAboard = new bool[2];

    Vector3? HandAboard(int i, Vector3 eyes, float heading) => Holding[i] != null || looseAboard[i] ? handsAboard[i] : Pulling != null && held[i] ? AboardSums.Lent(Pulling.Eyes) : PurseHeld(i, eyes, Quaternion.Euler(0f, heading + Body, 0f)) ?? FreeHand(i, eyes, Quaternion.Euler(0f, heading + Body, 0f), Quaternion.Euler(pitch, heading + yaw, 0f));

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

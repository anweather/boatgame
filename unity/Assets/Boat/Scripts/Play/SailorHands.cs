using UnityEngine;

// The player's hands (B170, split from Sailor.cs): keeping room among the crew, what the held things do with the move keys (the tiller, the oars, the lines, the bucket, the anchor), taking hold and letting go, a spar put where it is needed.
public partial class Sailor
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public const float Room = SailorSums.Room, SteppingAside = SailorSums.SteppingAside;

    void KeepRoom()
    {
        var away = Vector3.zero;
        void From(Vector3 other) => away = SailorSums.RoomFrom(feet, other, yaw, away);
        foreach (var c in boat.Crew)
            if (!ReferenceEquals(c, this) && !(c is IMate)) From(c.Place);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c is IMate o && !o.IsOwner && !o.InWater && o.OnBoat == boat) From(o.Place);
        feet = SailorSums.SteppedAside(feet, away, GameClock.Step);
    }

    static readonly bool OarsWhereTo = CommandLine.Has(OarsInHand.Flag);
    Vector2 rowStick;
    bool rowsByStick;
    float headingWas;

    void RowWhereTo(Vector2 move, bool atTheOars)
    {
        float heading = Heading(boat);
        rowsByStick = OarsWhereTo && atTheOars && !boat.design.crewedOars && (rowStick.magnitude > OarsInHand.Dead || rowsByStick && move.magnitude <= OarsInHand.Dead);
        if (rowsByStick)
        {
            BodyYaw = yaw = OarsInHand.LookKept(yaw, headingWas, heading);
            var oars = OarsInHand.Toward(yaw + OarsInHand.Way(rowStick), boat.Body.angularVelocity.y * Mathf.Rad2Deg, rowStick.magnitude);
            OarPort = oars.x;
            OarStarboard = oars.y;
        }
        headingWas = heading;
    }

    void Work(Vector2 move)
    {
        Clear();
        bool anchored = false, portOar = false, starboardOar = false, place = false;
        var sail = boat.Sail;
        foreach (var h in Holding)
        {
            if (h == null) continue;
            switch (h.grip)
            {
                case Grip.Tiller:
                    HasTiller = true;
                    Steer = move.x;
                    Throttle = h.motor || WheelOrders.SailsFrom(boat.design) ? move.y : 0f;
                    anchored = true;
                    break;
                case Grip.Oar:
                    if (h.side < 0) portOar = true; else starboardOar = true;
                    anchored = true;
                    break;
                case Grip.Rowing:
                    OarPort = SailorSums.Oar(move.y, move.x);
                    OarStarboard = SailorSums.Oar(move.y, -move.x);
                    place = true;
                    anchored = true;
                    break;
                case Grip.Sheet:
                {
                    var own = boat.SailOf(h.side);
                    own.sheet = SailorSums.Sheeted(own.sheet, move.y, GameClock.Step, own.minBoom, own.maxBoom);
                    anchored = true;
                    break;
                }
                case Grip.Halyard:
                {
                    var own = boat.SailOf(h.side);
                    if (!boat.YardBare(h.side)) own.set = SailorSums.Hoisted(own.set, move.y, GameClock.Step);
                    anchored = true;
                    break;
                }
                case Grip.Bucket:
                    Bailing = Mathf.Abs(move.y) > 0.3f;
                    break;
                case Grip.Anchor:
                    Anchoring = move.y;
                    anchored = true;
                    break;
                case Grip.HarpoonGun:
                    boat.Harpoon.Aim(view.transform.forward);
                    boat.Harpoon.Wind(GameClock.Step);
                    anchored = true;
                    break;
            }
        }
        float turn = portOar && starboardOar ? move.x : 0f;
        if (portOar) OarPort = SailorSums.Oar(move.y, turn);
        if (starboardOar) OarStarboard = SailorSums.Oar(move.y, -turn);
        RowWhereTo(move, place || portOar && starboardOar);

        Sliding = false;
        deckStep = Vector3.zero;
        if (anchored)
        {
            StepToGrips();
            return;
        }
        var d = boat.design;
        if (Rest.Seated(Pose))
        {
            var tipped = boat.transform.InverseTransformDirection(Vector3.down);
            if (surefooted || Rest.HoldsOn(d, tipped))
            {
                feet.y = FloorHere(d);
                return;
            }
            StandUp();
        }
        var walked = Vector3.zero;
        var stoodAt = feet;
        if (!Bailing) walked = OwnDeck.Walks(Numbers, own, move, Running, CarriesLoose, Rest.Pace(Pose), GameClock.Step);
        deckStep = walked;
        var pushed = boat.transform.InverseTransformVector(Staggered(GameClock.Step) * GameClock.Step);
        walked += SailorDeeds.Flat(pushed);
        feet += walked;
        KeepRoom();
        if (ShipWalk.Walks(d))
        {
            if (Gangway.Instance is { } gangway && gangway.OffAt(boat, feet, walked))
            {
                EaseTheView();
                feet = gangway.PortLocal;
                Leave(new Vector3(gangway.Side, 0f, 0f), Gangway.OffOnto);
                return;
            }
            feet = ShipWalk.Step(stoodAt, feet, HatchShut);
            return;
        }
        feet = boat.Rig.AwayFromMast(feet, MastRoom);
        var down = boat.transform.InverseTransformDirection(Vector3.down);
        float half = SailorSums.AboardWidth(HullShape.HalfWidth(d, SailorSums.AlongAboard(feet.z, d.length)), d.awash);
        var now = surefooted ? OwnDeck.Now.Stands : OwnDeck.Slides(Numbers, own, down, half, d.length, d.awash, GameClock.Step);
        Sliding = now == OwnDeck.Now.Slides;
        if (now == OwnDeck.Now.GoesOver)
        {
            Overboard = GameClock.Time;
            Leave(SailorDeeds.Flat(down));
            return;
        }
        OwnDeck.Keeps(own, half, d.length, Floor(d));
    }

    public static Vector3 Shoulder(Vector3 eyes, Quaternion body, int i) => SailorSums.Shoulder(eyes, body, i);

    Vector3 ShoulderOf(Vector3 eyes, Quaternion body, int i) => robot != null ? robot.Shoulder(i, eyes, Quaternion.Euler(0f, body.eulerAngles.y + Body - yaw, 0f)) : Shoulder(eyes, body, i);

    Vector3? HeldOn(int i, Vector3 eyes, Quaternion body)
    {
        var things = LooseThings.Instance;
        if (things == null) return null;
        return things.HandOn(LooseThings.Me, i, TakesFrom(i, eyes, body), out var on) ? OwnReach(i, eyes, body, on) : null;
    }

    Vector3 TakesFrom(int i, Vector3 eyes, Quaternion body) => (SeesOwnHands ? LooseThings.Instance.OwnHandFrom(i, eyes, body) : null) ?? LooseGrips.From(ShoulderOf(eyes, body, i), body);

    void CarryNow(Vector3 eyes, Quaternion look)
    {
        if (LooseThings.Instance != null) LooseThings.Instance.CarryMine(eyes, look);
        if (VillageMast.Instance != null) VillageMast.Instance.CarryMine(eyes, look.eulerAngles.y);
    }

    Vector3 HandOn(int i, Handle h, Vector3 shoulder) => robot != null ? robot.HandOn(i, h, shoulder, true) : h.HandAt(shoulder, ArmReach(i), false, true);

    float ArmReach(int i) => robot != null ? robot.ArmLength(i) * 0.95f : Grips.Reach;

    Vector3 Swayed()
    {
        var sway = Vector3.zero;
        int n = 0;
        foreach (var h in Holding)
        {
            if (h == null || h.grip != Grip.Oar) continue;
            sway += h.Sway();
            n++;
        }
        if (n == 0) return Vector3.zero;
        var swayed = feet + boat.transform.InverseTransformVector(sway / n);
        var clear = boat.Look.AwayFromCrossBeams(swayed, AboardSums.RoomFromBeams(Rest.Seated(Pose), CrossBeamRoomSeated, CrossBeamRoom), feet.z);
        return boat.transform.TransformVector(clear - feet);
    }

    void StepToGrips()
    {
        var d = boat.design;
        if (d.wheel && HasTiller)
        {
            lean = 0f;
            feet = ShipWalk.Step(feet, feet + AboardSums.GripStep(ShipPlan.Helm - feet, walkSpeed, GameClock.Step), HatchShut);
            return;
        }
        var eyes = boat.transform.TransformPoint(feet) + Vector3.up * AboardSums.EyesOver(EyesAboard, lowered);
        var body = Quaternion.Euler(0f, Heading(boat) + yaw, 0f);
        var step = Vector3.zero;
        float leans = 0f, gripsAt = 0f;
        int grips = 0;
        for (int i = 0; i < 2; i++)
        {
            var h = Holding[i];
            if (h == null || h.carried) continue;
            var shoulder = ShoulderOf(eyes, body, i);
            var hand = h.HandAt(shoulder, ArmReach(i), true);
            leans = Mathf.Max(leans, RobotBody.Leans(robot, AboardSums.ShoulderOver(shoulder.y, lowered, restLowered), hand.y, ArmReach(i)));
            step += Grips.Step(shoulder, hand, Grips.AtRest(h.grip, ArmReach(i)));
            gripsAt += boat.transform.InverseTransformPoint(hand).z;
            grips++;
        }
        lean = leans;
        if (step.sqrMagnitude < 1e-8f) return;
        var stepped = AboardSums.GripStep(boat.transform.InverseTransformVector(step), walkSpeed, GameClock.Step);
        if (ShipWalk.Walks(d))
        {
            feet = ShipWalk.Step(feet, feet + stepped, HatchShut);
            return;
        }
        feet += stepped;
        float half = SailorSums.AboardWidth(HullShape.HalfWidth(d, SailorSums.AlongAboard(feet.z, d.length)), d.awash);
        feet.z = SailorSums.AlongAboard(feet.z, d.length);
        feet.x = AboardSums.Across(feet.x, half);
        float room = AboardSums.RoomFromBeams(Rest.Seated(Pose), CrossBeamRoomSeated, CrossBeamRoom), faces = boat.transform.InverseTransformDirection(body * Vector3.forward).z;
        feet = boat.Rig.AwayFromMast(boat.Look.AwayFromCrossBeams(feet, RobotBody.RoomFromABeam(robot, room, faces), RobotBody.RoomFromABeam(robot, room, -faces), AboardSums.GripsAt(gripsAt, grips)), MastRoom);
    }

    public const float MastRoom = 0.5f, CrossBeamRoom = 0.3f, CrossBeamRoomSeated = 0.5f;

    [Header("Keeping your feet")]
    [Tooltip("Never slides or falls (for a test's pictures in a gale).")]
    public bool surefooted;
    public bool Sliding { get; private set; }
    public float Overboard { get; private set; } = -100f;
    public const float GustThrowsFrom = SailorSums.GustThrowsFrom, GustThrowsWithin = SailorSums.GustThrowsWithin, GustThrowsOut = SailorSums.GustThrowsOut;
    public double ThrownBy { get; private set; } = double.NaN;
    double gustJudged = double.NaN;

    public static bool ThrownByGust(float gustStrength, double sinceStrike, bool holding) => SailorSums.ThrownByGust(gustStrength, sinceStrike, holding);

    public const float ThrownClear = 0.6f;

    public static float OutOverTheSide(BoatDesign d, Vector3 feet, Vector3 way)
    {
        way.y = 0f;
        way = way.sqrMagnitude > 1e-6f ? way.normalized : Vector3.right;
        float outBy = 0f;
        while (outBy < d.length + d.beam && OnBoard(d, feet + way * outBy)) outBy += 0.05f;
        return outBy + ThrownClear;
    }

    public static Vector3 Thrown(Vector3 carried, Vector3 downwind) => SailorSums.Thrown(carried, downwind);

    bool GustThrows()
    {
        var sky = theSky.InScene;
        if (boat == null || sky == null || double.IsNaN(sky.gustStrikes) || gustJudged.Equals(sky.gustStrikes)) return false;
        double since = GameClock.World - sky.gustStrikes;
        if (since < 0.0 || since >= GustThrowsWithin) return false;
        gustJudged = sky.gustStrikes;
        bool holding = surefooted || System.Array.Exists(Holding, h => h != null);
        if (!ThrownByGust(sky.gustStrength, since, holding)) return false;
        var downwind = SailorSums.Downwind(sky.breezeToward);
        var local = boat.transform.InverseTransformDirection(downwind);
        local.y = 0f;
        var carried = boat.Body != null ? boat.Body.GetPointVelocity(transform.position) : Vector3.zero;
        Overboard = GameClock.Time;
        ThrownBy = sky.gustStrikes;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "GUST threw {0} off the {1} at {2:0.0} s, holding nothing", name, boat.name, GameClock.World));
        var thrownWay = local.sqrMagnitude > 1e-4f ? local : Vector3.right;
        Leave(thrownWay, OutOverTheSide(boat.design, feet, thrownWay));
        fly = Thrown(carried, downwind);
        return true;
    }

    void Clear()
    {
        lean = 0f;
        HasTiller = Bailing = false;
        Steer = Throttle = OarPort = OarStarboard = Anchoring = 0f;
    }

    void FindLookingAt()
    {
        LookingAt = null;
        float best = 14f;
        var eye = view.transform;
        foreach (var b in boat.Root.Craft)
        foreach (var h in b.Handles)
        {
            if (!h.isActiveAndEnabled) continue;
            if (!WheelOrders.PlayersTake(b.design, h.grip)) continue;
            if (h.HeldBy != null && !ReferenceEquals(h.HeldBy, this) || MateHolding(h) != null) continue;
            if (System.Array.IndexOf(Holding, h) >= 0) continue;
            var to = h.transform.position - eye.position;
            if (to.magnitude > reach) continue;
            float angle = Vector3.Angle(eye.forward, to);
            if (angle < best)
            {
                best = angle;
                LookingAt = h;
            }
        }
    }

    public bool TestGrab(int i, Grip grip) => TestGrab(i, grip, int.MinValue);

    public bool TestGrab(int i, Grip grip, int side)
    {
        if (boat == null || Holding[i] != null) return false;
        var h = boat.Handles.Find(x => x.grip == grip && (side == int.MinValue || x.side == side) && x.HeldBy == null && System.Array.IndexOf(Holding, x) < 0);
        if (h == null) return false;
        Grab(i, h);
        scripted.TakeHold(null, scripted.move);
        scripted.HandsClosed(Holding[0] != null, Holding[1] != null);
        return true;
    }

    public void TestLetGo()
    {
        for (int i = 0; i < 2; i++) LetGo(i);
        scripted.HandsClosed(false, false);
    }

    public static IMate MateHolding(Handle h)
    {
        if (h == null) return null;
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c is IMate m && !m.IsOwner && (ReferenceEquals(m.HandleIn(0), h) || ReferenceEquals(m.HandleIn(1), h))) return m;
        return null;
    }

    public static bool Free(Handle h) => h != null && h.HeldBy == null && MateHolding(h) == null;

    static int MyNumber()
    {
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsOwner) return c.Who;
        return int.MaxValue;
    }

    void YieldToMates()
    {
        for (int i = 0; i < 2; i++)
        {
            var h = Holding[i];
            if (h == null) continue;
            var mate = MateHolding(h);
            if (mate == null || mate.Who > MyNumber()) continue;
            Debug.Log($"NET HANDS let go of the {h.Label}: player {mate.Who} holds it");
            LetGo(i);
        }
    }

    public int OarsTakenBy { get; private set; } = -1;

    public bool AtTheOars => OarsTakenBy >= 0 && boat != null && Holding[0] != null && Holding[0].grip == Grip.Oar && Holding[1] != null && Holding[1].grip == Grip.Oar;

    public bool TakeTheOars(int by)
    {
        if (boat == null || boat.Rowing.AnyAway || Holding[0] != null || Holding[1] != null || Laden[0] || Laden[1]) return false;
        var port = boat.Rowing.OarOn(-1);
        var starboard = boat.Rowing.OarOn(1);
        if (!Free(port) || !Free(starboard)) return false;
        Grab(0, port);
        Grab(1, starboard);
        OarsTakenBy = by;
        return true;
    }

    public bool TestTakeTheOars()
    {
        if (!TakeTheOars(0)) return false;
        scripted.TakeHold(null, scripted.move);
        scripted.HandsClosed(true, false);
        return true;
    }

    void Grab(int i, Handle h)
    {
        Holding[i] = h;
        h.HeldBy = this;
        if (h.grip == Grip.Painter && boat != null && boat.Afloat.TiedTo != null) boat.Afloat.MakeFast(null, 0f);
        if (h.grip == Grip.Peg && h.Boat != null) h.Boat.Sharing.AskPeg();
        if (h.grip == Grip.RailPeg && h.Boat != null) h.Boat.Gear.RailPeg.Ask(RailPegPlan.InTheLoop);
        if (h.grip == Grip.Hatch && h.Boat != null) h.Boat.Sharing.AskBatten();
        if (h.grip == Grip.HarpoonGun) triggerHeld = true;
    }

    void LetGo(int i)
    {
        var h = Holding[i];
        if (h == null) return;
        OarsTakenBy = -1;
        Holding[i] = null;
        h.HeldBy = null;
        h.Aim = null;
        if (h.grip == Grip.Spar && boat != null && PutSpar(h)) return;
        if (h.grip == Grip.Painter && boat != null)
        {
            if (tieTo != null) boat.Afloat.MakeFast(tieTo, (tieTo.Top - boat.transform.TransformPoint(boat.Gear.PainterCleat)).magnitude);
            h.transform.localPosition = h.Rest;
            TieAt = null;
            tieTo = null;
            return;
        }
        if (h.grip == Grip.RailPeg && h.Boat != null)
        {
            if (h.Boat == boat && MateHolding(h) == null) boat.Gear.RailPeg.Ask(cutUnder);
            CutAt = null;
            cutUnder = RailPegPlan.InTheLoop;
            return;
        }
        if (h.carried && boat != null)
        {
            h.Rest = feet + new Vector3(0.25f, 0.05f, 0.2f);
            h.transform.localPosition = h.Rest;
        }
    }

    public const string AskedToLash = "You lash the spar across.";

    bool PutSpar(Handle spar)
    {
        var eye = view.transform;
        foreach (var b in boat.Root.Craft)
        {
            if (!b.Rig.NeedsAMast) continue;
            var foot = b.Rig.MastFoot;
            var to = foot - eye.position;
            if (to.magnitude < reach + 1.5f && Vector3.Angle(eye.forward, to) < 25f)
            {
                if (b.remote)
                {
                    var spareOn = spar.GetComponentInParent<Boat>();
                    if (b.Sharing.Shared is not { IsSpawned: true } shared || spareOn == null || spareOn.Sharing.Shared is not { IsSpawned: true } from) return false;
                    shared.AskStep(from.Id);
                    Use(spar, "You step the spar: a new mast. Raise the sail on the halyard.");
                    return true;
                }
                b.Rig.StepMast();
                Use(spar, "You step the spar: a new mast. Raise the sail on the halyard.");
                return true;
            }
        }
        var hits = Physics.RaycastAll(eye.position, eye.forward, 8f);
        System.Array.Sort(hits, (x, y) => x.distance.CompareTo(y.distance));
        foreach (var hit in hits)
        {
            var other = hit.collider.GetComponentInParent<Boat>();
            if (other == null || other == boat) continue;
            if (boat.remote || other.remote)
            {
                var spareOn = spar.GetComponentInParent<Boat>();
                if (boat.Sharing.Shared is not { IsSpawned: true } mine || other.Sharing.Shared is not { IsSpawned: true } theirs || spareOn == null || spareOn.Sharing.Shared is not { IsSpawned: true } from) return false;
                mine.AskLash(theirs.Id, from.Id);
                Use(spar, AskedToLash);
                return true;
            }
            var (done, said) = BoatLashing.Lash(boat, other);
            if (done) Use(spar, said);
            else Say(said);
            return done;
        }
        return false;
    }

    void Use(Handle spar, string said)
    {
        spar.GetComponentInParent<Boat>()?.Handles.Remove(spar);
        spar.gameObject.SetActive(false);
        Say(said);
    }

    void Say(string said)
    {
        Said = said;
        SaidAt = GameClock.Time;
    }
}

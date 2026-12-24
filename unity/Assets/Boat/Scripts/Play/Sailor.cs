using UnityEngine;

// A player aboard a boat with two hands (D7): move, look, a left hand and a right hand. A hand takes
// hold of what you're looking at (Handle) while its button is down, and what it holds decides what the
// move keys do: the tiller steers, an oar rows, the sheet trims, the halyard raises the sail, a bucket
// bails. Holding the tiller, an oar, the sheet or the halyard keeps you at your place; a bucket you
// carry about.
//
// The sailor stands on the boat, so it moves in the boat's frame; the eyes keep the horizon level (as
// a person's do), so the deck rolls under you and the sea doesn't. What the sailor does to the boat
// (Steer, oars, Bailing) is read by Boat each physics step: online, these are what a player sends.
//
// Off the boat (boat is null) the sailor is on its own feet in the world, always in first person: it
// walks the ground, wades where the water is shallow, and swims where it is deep, its head above the
// water and riding the waves (steadied: the eye follows the surface a moment behind, never under it).
// Aboard with no hand on anything fixed, a deck that tips far enough slides you down it and over the
// side; a hand on the tiller, an oar, a line or the anchor's post holds you on.
// Jump at a boat's edge steps over the side, or going forward dives off it head first. In the water,
// taking hold of a boat you look at is hanging on to its side, carried with it; hauling yourself
// aboard from there takes both hands, a push forward and some seconds (more on a boat that stands
// higher, more in a sea), and letting go drops you back. A crew mate aboard who takes hold of you
// has you on deck beside them in a moment (D7: move, look, jump and two hands; no new button).
//
// Keys: WASD walk (or work what you hold), mouse look, left / right mouse button left / right hand,
// Space or X jump (on the ground a jump; at a boat's edge, over the side). Shift held, or the left stick
// pressed (it stays on until you stop), runs. Gamepad: left stick, right stick, left / right trigger, the
// south button.
public partial class Sailor : MonoBehaviour, IHere, ICrewMember, ILandCrew, IBoards, ISwimmer
{
    public const int FlyRows = 300;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows() => MenuRows.Place(FlyRows, true, add =>
    {
        var me = Mine;
        if (me != null) add(me.Flying ? "Stop flying" : "Fly", () => me.Fly(!me.Flying));
    });

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public Boat boat;
    public Camera view;
    public Material handMaterial, sleeveMaterial;
    [Tooltip("Eyes above the floor (m): kneeling or sitting in a small boat.")]
    public float eyeHeight = 1.0f;
    public float EyesAboard => boat != null && ShipWalk.Walks(boat.design) ? standHeight : eyeHeight;
    public float walkSpeed = 1.5f;
    [Tooltip("How far a hand reaches (m).")]
    public float reach = 2.0f;
    public float mouseLook = 0.12f, padLook = 140f;
    public float MouseTurn => mouseLook * Settings.Mouse;

    public readonly Handle[] Holding = new Handle[2];
    Component ILandCrew.Deck => boat;
    bool ILandCrew.CanBoard => CouldBoard != null;
    Transform ILandCrew.LookedAt => LookingAt != null ? LookingAt.transform : null;
    bool[] ILandCrew.Laden => Laden;
    bool ILandCrew.Holds(int hand) => Holding[hand] != null;

    public Vector3 Palm(int hand, out Vector3 facing)
    {
        if (robot != null) return robot.PalmAt(hand, out facing);
        facing = Vector3.down;
        var shown = arms != null ? arms.Hand(hand) : null;
        return shown != null ? shown.position : transform.position;
    }
    void ILandCrew.BoardAt(Component deck, Vector3 where) => Board(deck as Boat, where);

    public float ArmsReach => reach;

    public bool Seated => Rest.Seated(Pose);

    public bool Hanging => HangingOn != null;

    public bool HandsEmpty => Carrying == 0 && !Laden[0] && !Laden[1] && Holding[0] == null && Holding[1] == null;

    public Handle LookingAt { get; private set; }

    public bool HasTiller { get; private set; }
    public float Steer { get; private set; }
    public float Throttle { get; private set; }
    public float OarPort { get; private set; }
    public float OarStarboard { get; private set; }
    public bool Bailing { get; private set; }
    public float Anchoring { get; private set; }

    public string Said { get; private set; }
    public float SaidAt { get; private set; } = -100f;

    [Tooltip("How much of the boat's heel and pitch the view takes (0 the horizon stays level, 1 the head is nailed to the boat).")]
    [Range(0f, 1f)] public float rideShare = 0.3f;
    [Tooltip("How far a landing knocks the view down, for each of the boat's weights it lands with (m/s).")]
    public float joltBy = 0.22f;
    [Tooltip("How much the view opens for each m/s over a walk (degrees).")]
    public float widenBy = 0.9f;

    [Header("Off the boat")]
    [Tooltip("Eyes above the feet standing on land (m).")]
    public float standHeight = 1.6f;
    [Tooltip("Walking on land, wading waist deep, and swimming (m/s).")]
    public float landSpeed = 3.2f, wadeSpeed = 1.2f, swimSpeed = 1.2f;
    [Tooltip("Running: how many times as fast on the ground and on a deck, and swimming hard; and how fast a jump leaves the ground (m/s: 4.4 is a metre high).")]
    public float runs = 1.75f, swimsHard = 1.35f, jumpSpeed = 4.4f;
    [Tooltip("Running with a loose thing in hand (a log, the mast, flax): how much of running empty-handed.")]
    [Range(0.5f, 1f)] public float carriedRuns = 0.8f;

    public bool Running { get; private set; }
    public bool InAir { get; private set; }
    public Rest.Pose Pose { get; private set; }
    public bool OnEdge { get; private set; }
    public float BodyYaw { get; private set; }
    public float High => Rest.High(Pose);
    public float Body => Pose == Rest.Pose.Lying || OnEdge ? BodyYaw : yaw;
    public float Lowered => lowered;
    public void TestRest() => scripted.rest = true;
    float lowered, backBy, restLowered, lean;
    bool restPressed;
    bool runOn, jumped;
    float rise;
    Vector3 fly;
    [Tooltip("Deeper than this you swim (m).")]
    public float swimDepth = 1.25f;
    [Tooltip("Between wading and swimming: how far past swimDepth the water must go, over or under, to change one for the other (m); and over how long a time the water's height is taken, so one passing wave does not change it (s).")]
    public float swimMargin = 0.2f, waterSettles = 2.5f;
    [Tooltip("Swimming, how far the eyes are above the water (m).")]
    public float headAbove = 0.16f;
    [Tooltip("How steady the swimmer's view is: 0 rides every wave as a cork does, 1 follows the sea's slow heave only.")]
    [Range(0f, 1f)] public float swimCalm = 0.5f;
    [Tooltip("How much the waves' own motion carries a swimmer along (0 none, 1 as the water goes); a steady current carries them whole.")]
    [Range(0f, 1f)] public float carried = 0.6f;

    [Tooltip("How long a breath lasts under water (s).")]
    public float breathFor = 30f;
    [Tooltip("How deep a dive can go (m).")]
    public float deepest = 25f;

    public float Under { get; private set; }
    public float Breath { get; private set; } = 1f;
    public float Weary { get; set; }
    public bool Sinking { get; set; }
    public Shocked Shock { get; } = new();
    public void Rested() => Breath = 1f;
    static Sailor mine;

    public static Sailor Mine
    {
        get => mine;
        private set
        {
            mine = value;
            Crews.Here = value;
        }
    }

    float moving;

    public Vector3 Feet => feet;
    public Vector3 Place => feet;
    public float Yaw => yaw;
    public float Pitch => pitch;

    readonly ScriptedIntent scripted = new();
    public ScriptedIntent Scripted => scripted;
    IIntentSource devices;

    public void TestTake(Grip? grip, Vector2 move) => scripted.TakeHold(grip, move);

    public bool Horn => System.Array.Exists(Holding, h => h != null && h.grip == Grip.Horn);

    public bool Aboard => boat != null;

    [Header("Getting aboard, and off")]
    [Tooltip("Seconds to haul yourself aboard alone from the water: a raft (awash), and a boat with sides; each wind strength adds a quarter.")]
    public float climbRaft = 2.5f, climbHull = 5f;
    [Tooltip("Seconds a crew mate must pull to have a swimmer aboard.")]
    public float pullFor = 0.7f;
    [Tooltip("A dive off a boat: how fast out and how fast up it starts (m/s).")]
    public float diveOut = 3.6f, diveUp = 3.1f;
    [Tooltip("A jump off a boat's edge toward a dock, the shore or another boat: how fast out it goes (m/s), and how far ahead such a place is looked for (m).")]
    public float jumpOut = 2.6f, jumpReach = 3.5f;
    [Tooltip("A jump or a fall against a ledge (a dock, a rock): how far below its top the feet may be and still scramble up onto it (m).")]
    public float scramble = 0.45f;

    public Boat HangingOn { get; private set; }
    public Vector3 HangAt { get; private set; }
    public float Climb { get; private set; }
    public bool Diving { get; private set; }
    public Vector3 DiveWay => diveSpeed.sqrMagnitude > 1e-4f ? diveSpeed.normalized : Vector3.down;
    public IMate CouldHelp { get; private set; }
    public IMate Pulling { get; private set; }

    Vector3 diveSpeed;
    bool diveWet;
    float pulled;
    public float PullShare => SailorDeeds.PullShare(pulled, pullFor);

    public void PulledAboard(Boat b, Vector3 where)
    {
        if (boat != null || b == null || Diving) return;
        if ((transform.position - b.transform.position).magnitude > b.design.length + 6f) return;
        HangingOn = null;
        Climb = 0f;
        Board(b, where);
        Debug.Log("NET PULLED aboard the " + b.design.name);
    }
    public bool Swimming { get; private set; }
    public float SettledDepth { get; private set; }
    public int SwimChanges { get; private set; }
    public Vector3 SwitchedWhere { get; private set; }
    float settledWater, settledAt = -100f;
    public Boat CouldBoard { get; private set; }

    Vector3 at;
    float floatAt;
    float stroke;
    readonly bool[] held = new bool[2];
    static readonly RaycastHit[] hits = new RaycastHit[16];

    float dip, dipSpeed, joltedAt, struckSeen, steadyEyes;
    static float restFov => Settings.Fov;
    Vector3 feet;
    float yaw, pitch;
    Arms arms;
    RobotBody robot;
    public RobotBody Robot => robot;

    void Start()
    {
        var go = new GameObject("Arms");
        go.SetActive(false);
        arms = go.AddComponent<Arms>();
        arms.skin = handMaterial;
        arms.sleeve = sleeveMaterial;
        go.SetActive(true);
        robot = RobotBody.Make("My body", true);
        if (robot != null) arms.Show(false);
        if (boat != null) Board(boat);
    }

    public void BodyIs(int player)
    {
        if (robot == null) return;
        if (!robot.AsPerson || robot.Figure == RobotKit.Instance.PersonOf(player))
        {
            robot.Dye(player);
            return;
        }
        var was = robot;
        robot = RobotBody.Make("My body", true, player);
        robot.gameObject.SetActive(was.gameObject.activeSelf);
        Destroy(was.gameObject);
    }

    void OnEnable()
    {
        Every<Sailor>.Join(this);
        Cursor.lockState = CursorLockMode.Locked;
        Mine = this;
        if (robot != null) robot.gameObject.SetActive(true);
    }

    void OnDisable()
    {
        Every<Sailor>.Leave(this);
        Cursor.lockState = CursorLockMode.None;
        for (int i = 0; i < 2; i++) LetGo(i);
        Clear();
        if (arms != null) arms.Show(false);
        if (robot != null) robot.gameObject.SetActive(false);
        if (view != null && restFov > 0f) view.fieldOfView = restFov;
    }

    public void Board(Boat b)
    {
        for (int i = 0; i < 2; i++) LetGo(i);
        if (boat != null) boat.Crew.Remove(this);
        Flying = false;
        Climbing = -1;
        boat = b;
        boat.Crew.Add(this);
        StandUp();
        transform.SetParent(boat.transform, false);
        var d = boat.design;
        feet = SailorDeeds.BoardedFeet(Floor(d), d.length);
        if (ShipWalk.Walks(d)) feet.y = ShipWalk.TopAt(feet.x, feet.z, feet.y);
        yaw = 0f;
        pitch = 15f;
        Swimming = false;
        InAir = false;
        rise = 0f;
        fly = Vector3.zero;
        CouldBoard = null;
        Under = 0f;
        if (arms != null) arms.Show(robot == null);
        OnDeck();
    }

    public void Board(Boat b, Vector3 where, float yawAboard)
    {
        Board(b, where);
        yaw = yawAboard;
    }

    public void Board(Boat b, Vector3 where)
    {
        float facing = transform.eulerAngles.y, look = pitch;
        Board(b);
        feet = Within(b.design, b.transform.InverseTransformPoint(where));
        if (ShipWalk.Walks(b.design)) feet.y = ShipWalk.TopAt(feet.x, feet.z, feet.y);
        yaw = Mathf.DeltaAngle(Heading(b), facing);
        pitch = look;
        OnDeck();
    }

    void OnDeck() => transform.SetLocalPositionAndRotation(feet, Quaternion.Euler(0f, yaw, 0f));

    public bool HandClosed { get; private set; }
    public bool ChartUp { get; set; }
    public bool HandHeld => held[0] || held[1];
    public bool Down(int hand) => held[hand];
    public bool Closed(int hand) => closedNow[hand];
    public readonly bool[] Laden = new bool[2];
    public bool LoosePuts { get; set; }
    public bool Reaching { get; set; }
    readonly bool[] closedNow = new bool[2];
    readonly bool[] handNow = new bool[2];
    public Vector3? LooseAt { get; set; }

    public int PurseHand { get; set; } = -1;
    public bool PurseReach { get; set; }

    bool AtPurse(int hand) => PurseReach || PurseHand == hand;

    public bool Hips(out Vector3 at, out Quaternion facing)
    {
        at = robot != null ? robot.HipsAt : transform.position;
        facing = robot != null ? Quaternion.Euler(0f, robot.transform.eulerAngles.y, 0f) : Quaternion.identity;
        return robot != null;
    }

    Vector3? PurseHeld(int hand, Vector3 eyes, Quaternion body)
    {
        if (PurseHand != hand || robot == null) return null;
        robot.OpensPalm(hand, OpenPalm.Up(pitch, body * Vector3.forward), body);
        return OpenPalm.Wrist(hand, eyes, body, pitch);
    }

    public ArmPoses FreeArms { get; private set; }
    public bool HandRaised => FreeArms.Has(FreePose.Above);
    public bool HandHeldOut => FreeArms.Has(FreePose.Ahead);
    ArmPoses? testFree;

    public void TestFree(FreePose? pose) => testFree = pose.HasValue ? ArmPoses.Both(pose.Value) : null;
    public void TestFree(ArmPoses poses) => testFree = poses;

    public bool AimsAtSomething => TieAt.HasValue || LookingAt != null || CouldHelp != null || LooseAt.HasValue || CouldBoard != null;

    Vector3? FreeHand(int i, Vector3 eyes, Quaternion body, Quaternion look) => robot != null ? FreeHands.Hand(FreeArms.Of(i), i, robot.Shoulder(i, eyes, body), body, look, robot.ArmLength(i) * 0.95f) : null;

    public const float TouchIn = SailorSums.TouchIn, TouchOut = SailorSums.TouchOut;
    Transform touchOn;
    Vector3 touchLocal;
    float touchFrom, touchFor;
    int touchHand;

    public int Touches { get; private set; }
    public int TouchHand => touchHand;
    public float TouchFor => touchFor;
    public Vector3? TouchPoint => touchOn != null ? touchOn.TransformPoint(touchLocal) : null;

    public void Touch(Transform on, Vector3 local, float seconds)
    {
        touchOn = on;
        touchLocal = local;
        touchFrom = GameClock.Time;
        touchFor = SailorSums.TouchLasts(seconds);
        touchHand = SailorSums.TouchHand(closedNow[0], closedNow[1], held[0]);
        Touches++;
    }

    Vector3? Touching(int i, Vector3 eyes, Quaternion body)
    {
        if (touchOn == null || i != touchHand || robot == null) return null;
        float t = GameClock.Time - touchFrom;
        if (t < 0f || t > touchFor)
        {
            touchOn = null;
            return null;
        }
        return Reach(i, robot.Shoulder(i, eyes, body), robot.ArmLength(i) * 0.95f, touchOn.TransformPoint(touchLocal), body, t, touchFor);
    }

    public static Vector3 Reach(int i, Vector3 shoulder, float arm, Vector3 target, Quaternion body, float t, float lasts) => SailorSums.Reach(i, shoulder, arm, target, body, t, lasts);
    public Vector3? TieAt { get; private set; }
    Bollard tieTo;

    void FindPost()
    {
        TieAt = null;
        tieTo = null;
        if (boat == null || !System.Array.Exists(Holding, h => h != null && h.grip == Grip.Painter)) return;
        var eye = view.transform;
        var bow = boat.transform.TransformPoint(boat.Gear.PainterCleat);
        float best = 20f;
        foreach (var post in Bollard.All)
        {
            if ((post.Top - bow).magnitude > BoatAfloat.PainterReach) continue;
            float off = Vector3.Angle(eye.forward, post.Top - eye.position);
            if (off < best) { best = off; tieTo = post; }
        }
        if (tieTo != null) TieAt = tieTo.Top;
    }

    public Vector2 Moving { get; private set; }
    public int Carrying { get; set; }
    public bool CarriesLoose => Carrying != 0 || Laden[0] || Laden[1];
    public float Hauls { get; set; } = 1f;
    public float Going { get; private set; } = 1f;
    public float RunsBy => Running ? runs * (CarriesLoose ? carriedRuns : 1f) : 1f;

    public void Strand(Vector3 where, float facing)
    {
        if (boat != null) Leave(Vector3.right);
        HangingOn = null;
        Diving = false;
        Climb = 0f;
        Under = 0f;
        Swimming = false;
        InAir = false;
        StandUp();
        rise = 0f;
        fly = Vector3.zero;
        at = where;
        yaw = facing;
        pitch = 0f;
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
    }

    public void Leave(Vector3 way) => Leave(way, 0.9f);

    void Leave(Vector3 way, float outBy)
    {
        if (boat == null) return;
        Climbing = -1;
        for (int i = 0; i < 2; i++) LetGo(i);
        Clear();
        StandUp();
        float facing = Heading(boat) + yaw;
        at = boat.transform.TransformPoint(feet + way.normalized * outBy);
        fly = Vector3.zero;
        rise = 0f;
        InAir = false;
        boat.Crew.Remove(this);
        boat = null;
        transform.SetParent(null, true);
        yaw = facing;
        var sea = theSea;
        floatAt = sea.Here ? sea.HeightAt(at) : at.y;
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
    }

    static float Heading(Boat b)
    {
        return AboardSums.Heading(b.transform.forward);
    }

    static Vector3 Within(BoatDesign d, Vector3 local)
    {
        local.z = SailorDeeds.WithinLength(local.z, d.length);
        local.x = SailorDeeds.WithinWidth(local.x, HullShape.HalfWidth(d, local.z), d.awash);
        local.y = Floor(d);
        return local;
    }

    public static float Floor(BoatDesign d) => CrewSums.Floor(d);

    float FloorHere(BoatDesign d) => ShipWalk.Walks(d) ? ShipWalk.FloorUnder(feet, feet.y, HatchShut) : Floor(d);

    bool HatchShut => boat != null && boat.Gear != null && boat.Gear.Battened;

    void Update()
    {
        using var cost = Cost.Of("Sailor.Update");
        if (view == null) return;
        devices ??= new DeviceIntent(this);
        var intent = scripted.Take(devices.Read());
        if (intent.take.HasValue && Holding[0] == null && boat != null)
        {
            Handle want = null;
            foreach (var h in boat.Handles)
                if (h.grip == intent.take.Value && h.HeldBy == null) { want = h; break; }
            if (want != null && want.grip == Grip.Rowing && !boat.design.crewedOars) TakeTheOars(0);
            else if (want != null) Grab(0, want);
        }
        intent = scripted.Hands(intent, Holding[0] != null);
        if (intent.lookAtSet)
        {
            var d = intent.lookAt - view.transform.position;
            float heading = boat != null ? Heading(boat) : 0f;
            SailorSums.LookedAt(d, heading, out yaw, out pitch);
        }
        intent = MenuGate.Gate(intent, MenuRows.Open);
        Shock.Step(GameClock.Step);
        OutInTheStorm(GameClock.Step);
        intent = KnockedGate(intent);
        BoostPulled = intent.boost;
        BrakePulled = intent.brake;
        var move = Vector2.ClampMagnitude(intent.move, 1f);
        var look = intent.look;
        var hand = handNow;
        hand[0] = intent.left;
        hand[1] = intent.right;
        FreeArms = FreeHands.Open(testFree ?? FreeHands.From(intent.left, intent.upLeft, intent.right, intent.upRight), Holding[0] == null && Holding[1] == null && Carrying == 0 && !Digging && HangingOn == null && Pulling == null && !Swimming, AimsAtSomething);
        FreeArms = FreeHands.Without(FreeArms, PurseHand);
        bool jump = intent.jump, rest = intent.rest;
        Moving = move;
        rowStick = intent.stick;
        if (intent.flyToggled)
        {
            runOn = false;
            Fly(!Flying);
        }
        if (intent.runToggled) runOn = !runOn;
        if (move.magnitude < 0.2f) runOn = false;
        Running = (runOn || intent.runHeld) && move.magnitude > 0.2f;
        if (jump && Pose != Rest.Pose.Up)
        {
            if (Rest.Seated(Pose)) jump = false;
            StandUp();
        }
        jumped = jump;
        restPressed = rest;
        if (boat == null && !Flying && DigAtSand(move, look, hand))
        {
            move = Vector2.zero;
            look = Vector2.zero;
            hand[0] = hand[1] = false;
        }
        yaw += look.x;
        if (Pose == Rest.Pose.Lying || OnEdge) yaw = Rest.Facing(yaw, BodyYaw);
        else BodyYaw = yaw;
        pitch = SailorDeeds.Pitched(pitch, look.y, Pose == Rest.Pose.Lying);

        bool took = hand[0] && !held[0] || hand[1] && !held[1];
        closedNow[0] = hand[0] && !held[0];
        closedNow[1] = hand[1] && !held[1];
        held[0] = hand[0];
        held[1] = hand[1];
        HandClosed = took;
        var frame = new Frame(move, hand, took, jump, rest, intent.jumpHeld, intent.restHeld);
        foreach (var way in Ways)
        {
            using var spent = Cost.Of(way.CostName);
            if (way.Takes(this, frame)) return;
        }
    }

    void FindCrewMateInWater()
    {
        CouldHelp = null;
        if (LookingAt == null)
            foreach (var c in Crews.Shared)
            {
                if (!Crews.Alive(c) || c is not IMate other || other.IsOwner || !other.InWater) continue;
                var to = other.Eyes - view.transform.position;
                if (to.magnitude < reach + 1.4f && Vector3.Angle(view.transform.forward, to) < 28f) CouldHelp = other;
            }
    }

    public void TestJump() => scripted.jump = true;

    public void TestStandAt(Vector3 local)
    {
        if (boat == null) return;
        feet = local;
        OnDeck();
    }
    public Vector3 JumpedFrom { get; private set; }
    public float JumpTop { get; private set; }

    public void TestLeap(bool dive)
    {
        if (boat == null) return;
        feet = Within(boat.design, new Vector3(100f, 0f, feet.z));
        yaw = 90f;
        Leap(Vector3.right, dive);
    }

    public void TestHang(bool haul)
    {
        Boat near = null;
        float best = 8f;
        foreach (var b in Every<Boat>.All)
        {
            float d = (b.transform.position - transform.position).magnitude;
            if (d < best) { best = d; near = b; }
        }
        if (near == null) return;
        var local = near.transform.InverseTransformPoint(transform.position);
        float half = HullShape.HalfWidth(near.design, 0f);
        HangingOn = near;
        HangAt = SailorDeeds.HangGrip(local, half, near.design.length);
        Climb = 0f;
        Under = 0f;
        Diving = false;
        scripted.Haul(haul);
    }

    public void TestLookAndHold(System.Func<Vector3?> where) => scripted.LookAt(where, true);

    public void TestLook(System.Func<Vector3?> where) => scripted.LookAt(where, false);

    public void TestClose(bool closed) => scripted.Close(closed);

    public void TestHands(bool left, bool right) => scripted.HandsClosed(left, right);

    public void TestMove(Vector2 move) => scripted.move = move;

    public void TestStand(Vector3 onDeck)
    {
        if (boat == null) return;
        Climbing = -1;
        feet = onDeck;
        if (ShipWalk.Walks(boat.design)) feet.y = ShipWalk.FloorUnder(onDeck + Vector3.up * 0.1f, onDeck.y, HatchShut);
        OnDeck();
    }

    float? testDepth;

    public void TestDepth(float? under)
    {
        testDepth = under;
        if (under != null && theSea.Here) floatAt = theSea.HeightAt(at);
    }

    public void TestRun(bool on) => scripted.run = on;

    public void TestHaul() => scripted.Haul(true);

    public System.Text.StringBuilder TestTrail;

    const float HullClear = 0.42f;
    static readonly Collider[] overlaps = new Collider[16];

    static float Ground(Vector3 p, float from = 3f) => Ground(p, from, out _);

    static float Ground(Vector3 p, float from, out Collider on)
    {
        int n = Physics.RaycastNonAlloc(new Vector3(p.x, p.y + from, p.z), Vector3.down, hits, 80f, ~0, QueryTriggerInteraction.Ignore);
        float best = -1000f;
        on = null;
        for (int i = 0; i < n; i++)
            if (hits[i].rigidbody == null && hits[i].point.y > best && !HighFloors.Overhead(hits[i].collider, hits[i].point.y, p.y))
            {
                best = hits[i].point.y;
                on = hits[i].collider;
            }
        return best;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("Sailor.LateUpdate");
        if (view == null) return;
        PlaceEyesAndBody();
        EaseView();
        PlaceDrawnView();
    }

    public bool ThirdPersonNow => Settings.ThirdPerson;

    void PlaceEyesAndBody()
    {
        float up = boat != null ? EyesAboard : standHeight, settles = SailorDeeds.Settles(GameClock.StepAtMost(0.05f));
        restLowered = up - Rest.Eyes(Pose, boat != null, up);
        lowered = Mathf.Lerp(lowered, restLowered + (boat != null ? lean : 0f), settles);
        backBy = Mathf.Lerp(backBy, Rest.Back(Pose), settles);
        var headBack = SailorDeeds.HeadBack(BodyYaw, backBy);
        foreach (var way in Ways)
            if (way.Places(this, headBack)) return;
    }
}

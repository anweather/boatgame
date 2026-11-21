using UnityEngine;
using UnityEngine.InputSystem;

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
public class Sailor : MonoBehaviour, ICrew
{
    public Boat boat;
    public Camera view;
    public Material handMaterial, sleeveMaterial;
    [Tooltip("Eyes above the floor (m): kneeling or sitting in a small boat.")]
    public float eyeHeight = 1.0f;
    public float walkSpeed = 1.5f;
    [Tooltip("How far a hand reaches (m).")]
    public float reach = 2.0f;
    public float mouseLook = 0.12f, padLook = 140f;
    /// <summary>How far the view turns for a unit of the mouse's movement, the player's setting with it (B14).</summary>
    public float MouseTurn => mouseLook * Settings.Mouse;

    /// <summary>What each hand holds (0 left, 1 right), or null.</summary>
    public readonly Handle[] Holding = new Handle[2];

    /// <summary>What you'd take hold of now.</summary>
    public Handle LookingAt { get; private set; }

    // What this sailor does to the boat now, read by Boat.
    public bool HasTiller { get; private set; }
    public float Steer { get; private set; }
    /// <summary>With a motor's tiller in hand: -1 astern .. 1 ahead.</summary>
    public float Throttle { get; private set; }
    public float OarPort { get; private set; }
    public float OarStarboard { get; private set; }
    public bool Bailing { get; private set; }
    public float Anchoring { get; private set; }

    /// <summary>What just happened from something this sailor did, and when (for the readout).</summary>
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

    /// <summary>Running now (Shift held, or the left stick pressed and still pushed).</summary>
    public bool Running { get; private set; }
    /// <summary>Off the ground on a jump or a fall.</summary>
    public bool InAir { get; private set; }
    public Rest.Pose Pose { get; private set; }
    public bool OnEdge { get; private set; }
    public float BodyYaw { get; private set; }
    public float High => Rest.High(Pose);
    public float Body => Pose == Rest.Pose.Lying || OnEdge ? BodyYaw : yaw;
    public float Lowered => lowered;
    public void TestRest() => testRest = true;
    float lowered, backBy;
    bool restPressed, testRest;
    bool runOn, jumped, testJump;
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
    [Tooltip("How much the waves' own motion carries a swimmer along (0 none, 1 as the water goes).")]
    [Range(0f, 1f)] public float carried = 0.6f;

    [Tooltip("How long a breath lasts under water (s).")]
    public float breathFor = 30f;
    [Tooltip("How deep a dive can go (m).")]
    public float deepest = 25f;

    /// <summary>Under the water now (a dive): how far the eyes are under the surface (m; 0 at the surface).</summary>
    public float Under { get; private set; }
    /// <summary>How much breath is left (1 a full breath, 0 none: you come up whether you will or not).</summary>
    public float Breath { get; private set; } = 1f;
    public float Weary { get; set; }
    public bool Sinking { get; set; }
    public void Rested() => Breath = 1f;
    /// <summary>The player's own sailor, for what goes by where its head is (the water's look from below, the sound).</summary>
    public static Sailor Mine { get; private set; }

    float moving;        // how much it is moving on its own feet or arms (0 still, 1 at its pace)

    /// <summary>Where it stands on its boat's deck, and the way it faces and looks (the yaw from the boat's
    /// heading aboard, from north off it), for telling the other players (Net/NetSailor).</summary>
    public Vector3 Feet => feet;
    /// <summary>(ICrew) where it stands on its boat's deck.</summary>
    public Vector3 Place => feet;
    public float Yaw => yaw;
    public float Pitch => pitch;

    Grip? testGrip;
    Vector2 testMove;

    /// <summary>For a test: take hold of a thing on the boat with the left hand and push the move keys one way (null: let it be).</summary>
    public void TestTake(Grip? grip, Vector2 move)
    {
        testGrip = grip;
        testMove = move;
        // (And no other test's hands or look left over: a look with open hands, TestLook, left set opened the
        // hand every frame and the grip let go every other frame, so a test's hold on the anchor's post in the
        // storm held only half the time. B19.)
        if (grip.HasValue)
        {
            testHold = 0;
            testLook = null;
        }
    }

    /// <summary>With the speaking horn in hand: its voice carries (Net/NetVoice).</summary>
    public bool Horn => System.Array.Exists(Holding, h => h != null && h.grip == Grip.Horn);

    /// <summary>On a boat (else on its own feet: ashore, wading or swimming).</summary>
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

    /// <summary>Hanging on to a boat's side in the water (and where on it, in the boat's frame), and how far it has hauled itself up (0 to 1).</summary>
    public Boat HangingOn { get; private set; }
    public Vector3 HangAt { get; private set; }
    public float Climb { get; private set; }
    /// <summary>In the air or just under the water on a dive, and the way it is going.</summary>
    public bool Diving { get; private set; }
    public Vector3 DiveWay => diveSpeed.sqrMagnitude > 1e-4f ? diveSpeed.normalized : Vector3.down;
    /// <summary>Aboard: the crew mate in the water it could pull aboard now (looked at, within reach), and the one it is pulling.</summary>
    public NetSailor CouldHelp { get; private set; }
    public NetSailor Pulling { get; private set; }

    Vector3 diveSpeed;
    bool diveWet;
    float pulled;
    /// <summary>How far through pulling a crew mate aboard (0 to 1).</summary>
    public float PullShare => Mathf.Clamp01(pulled / Mathf.Max(pullFor, 0.01f));

    /// <summary>A crew mate has pulled this sailor aboard a boat (it was in the water by it): on deck, at a place.</summary>
    public void PulledAboard(Boat b, Vector3 where)
    {
        if (boat != null || b == null || Diving) return;
        if ((transform.position - b.transform.position).magnitude > b.design.length + 6f) return;
        HangingOn = null;
        Climb = 0f;
        Board(b, where);
        Debug.Log("NET PULLED aboard the " + b.design.name);
    }
    /// <summary>Off the boat and out of its depth.</summary>
    public bool Swimming { get; private set; }
    public float SettledDepth { get; private set; }
    public int SwimChanges { get; private set; }
    public Vector3 SwitchedWhere { get; private set; }
    float settledWater, settledAt = -100f;
    /// <summary>Off the boat, the boat it could climb aboard now (looked at, within reach).</summary>
    public Boat CouldBoard { get; private set; }

    Vector3 at;          // off the boat: the feet, in the world
    float floatAt;       // swimming: the water's height as the body follows it
    float stroke;        // swimming and walking: how far through a stroke or a stride
    readonly bool[] held = new bool[2];
    static readonly RaycastHit[] hits = new RaycastHit[16];

    float dip, dipSpeed, joltedAt, struckSeen;
    static float restFov => Settings.Fov; // (the view's width at rest: the player's setting)
    Vector3 feet; // on the boat (local)
    float yaw, pitch; // yaw from the boat's heading
    Arms arms;
    RobotBody robot;
    /// <summary>Its own body, if the figure's kit is here (else plain limbs): for a test of what the eyes see of it.</summary>
    public RobotBody Robot => robot;

    void Start()
    {
        // The arms live in the world, not under the boat: they're posed in world space each frame.
        var go = new GameObject("Arms");
        go.SetActive(false);
        arms = go.AddComponent<Arms>();
        arms.skin = handMaterial;
        arms.sleeve = sleeveMaterial;
        go.SetActive(true);
        // The rigged figure, where the builder found one (RobotBody): then it is the body, and the plain limbs are put away.
        robot = RobotBody.Make("My body", true);
        if (robot != null) arms.Show(false);
        if (boat != null) Board(boat);
    }

    void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Mine = this;
        if (robot != null) robot.gameObject.SetActive(true);
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        for (int i = 0; i < 2; i++) LetGo(i);
        Clear();
        if (arms != null) arms.Show(false);
        if (robot != null) robot.gameObject.SetActive(false);
        if (view != null && restFov > 0f) view.fieldOfView = restFov;
    }

    /// <summary>Step aboard a boat, by its tiller.</summary>
    public void Board(Boat b)
    {
        for (int i = 0; i < 2; i++) LetGo(i);
        if (boat != null) boat.Crew.Remove(this);
        boat = b;
        boat.Crew.Add(this);
        StandUp();
        transform.SetParent(boat.transform, false);
        var d = boat.design;
        feet = new Vector3(0f, Floor(d), -d.length * 0.5f + Mathf.Min(1.2f, d.length * 0.2f));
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

    /// <summary>Climb aboard a boat at a place on it (world), keeping the way you face.</summary>
    public void Board(Boat b, Vector3 where)
    {
        float facing = transform.eulerAngles.y, look = pitch;
        Board(b);
        feet = Within(b.design, b.transform.InverseTransformPoint(where));
        yaw = Mathf.DeltaAngle(Heading(b), facing);
        pitch = look;
        OnDeck();
    }

    void OnDeck() => transform.SetLocalPositionAndRotation(feet, Quaternion.Euler(0f, yaw, 0f));

    /// <summary>Over the side, a step out from where you stand the way given (in the boat's frame).</summary>
    /// <summary>A hand closed this frame; and a hand is closed.</summary>
    public bool HandClosed { get; private set; }
    public bool HandHeld => held[0] || held[1];
    public bool Down(int hand) => held[hand];
    public bool Closed(int hand) => closedNow[hand];
    public readonly bool[] Laden = new bool[2];
    public bool LoosePuts { get; set; }
    public bool Reaching { get; set; }
    readonly bool[] closedNow = new bool[2];
    /// <summary>A loose thing on the ground a hand could take now, or the place the thing carried goes (Land/Castaway).</summary>
    public Vector3? LooseAt { get; set; }
    /// <summary>With the painter in hand: the head of the post it would be made fast to if let go now (B03).</summary>
    public Vector3? TieAt { get; private set; }
    Bollard tieTo;

    // The post looked at, within the painter's reach of the bow: the nearest to the look's line.
    void FindPost()
    {
        TieAt = null;
        tieTo = null;
        if (boat == null || !System.Array.Exists(Holding, h => h != null && h.grip == Grip.Painter)) return;
        var eye = view.transform;
        var bow = boat.transform.TransformPoint(boat.PainterCleat);
        float best = 20f;
        foreach (var post in Bollard.All)
        {
            if ((post.Top - bow).magnitude > Boat.PainterReach) continue;
            float off = Vector3.Angle(eye.forward, post.Top - eye.position);
            if (off < best) { best = off; tieTo = post; }
        }
        if (tieTo != null) TieAt = tieTo.Top;
    }

    /// <summary>The move keys or the stick now (for the hands' marks: B08).</summary>
    public Vector2 Moving { get; private set; }
    /// <summary>What it carries in both hands (0 nothing, 1 a log, 2 a mast).</summary>
    public int Carrying { get; set; }
    public bool CarriesLoose => Carrying != 0 || Laden[0] || Laden[1];
    public float Hauls { get; set; } = 1f;
    public float Going { get; private set; } = 1f;
    public float RunsBy => Running ? runs * (CarriesLoose ? carriedRuns : 1f) : 1f;

    /// <summary>Put on its own feet at a place (off whatever boat it was on), facing a way.</summary>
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
        var sea = Sea.Instance;
        floatAt = sea != null ? sea.HeightAt(at) : at.y;
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
    }

    static float Heading(Boat b)
    {
        var fwd = Vector3.ProjectOnPlane(b.transform.forward, Vector3.up);
        return fwd.sqrMagnitude > 1e-4f ? Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg : 0f;
    }

    // A place on a boat's deck, kept inside its sides.
    static Vector3 Within(BoatDesign d, Vector3 local)
    {
        local.z = Mathf.Clamp(local.z, -d.length * 0.42f, d.length * 0.42f);
        float half = HullShape.HalfWidth(d, local.z) * (d.awash ? 0.9f : 0.6f);
        local.x = Mathf.Clamp(local.x, -half, half);
        local.y = Floor(d);
        return local;
    }

    // Where you stand or kneel: on the floorboards of an open hull, on top of a raft.
    /// <summary>The height a crew member's feet stand at on a boat's deck or floor, in its own frame.</summary>
    public static float Floor(BoatDesign d) => d.awash ? 0.02f : -d.depth * 0.7f;

    void Update()
    {
        using var cost = Cost.Of("Sailor.Update");
        if (view == null) return;
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        var pad = Gamepad.current;

        Vector2 move = Vector2.zero, look = Vector2.zero;
        bool[] hand = new bool[2];
        bool jump = kb != null && (kb.spaceKey.wasPressedThisFrame || kb.xKey.wasPressedThisFrame) || pad != null && pad.buttonSouth.wasPressedThisFrame || testJump;
        testJump = false;
        bool rest = kb != null && kb.cKey.wasPressedThisFrame || pad != null && pad.buttonEast.wasPressedThisFrame || testRest;
        testRest = false;
        if (kb != null)
        {
            move += new Vector2((kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f), (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f));
            // (Esc is the menu's: Play/PauseMenu frees the mouse and takes it back.)
        }
        if (mouse != null)
        {
            if (Cursor.lockState == CursorLockMode.Locked) look += mouse.delta.ReadValue() * MouseTurn;
            else if (mouse.leftButton.wasPressedThisFrame && !PauseMenu.Open) Cursor.lockState = CursorLockMode.Locked;
            hand[0] |= mouse.leftButton.isPressed && Cursor.lockState == CursorLockMode.Locked;
            hand[1] |= mouse.rightButton.isPressed;
        }
        if (pad != null)
        {
            move += pad.leftStick.ReadValue();
            look += pad.rightStick.ReadValue() * (padLook * Settings.Pad) * GameClock.Step * new Vector2(1f, 1f);
            hand[0] |= pad.leftTrigger.ReadValue() > 0.4f;
            hand[1] |= pad.rightTrigger.ReadValue() > 0.4f;
        }
        if (Settings.InvertY) look.y = -look.y;
        // (A test's hand: it takes hold of one thing and pushes the move keys one way.)
        if (testGrip.HasValue)
        {
            move = testMove;
            hand[0] = true;
            if (Holding[0] == null && boat != null)
            {
                var want = boat.Handles.Find(h => h.grip == testGrip.Value && h.HeldBy == null);
                if (want != null) Grab(0, want);
            }
        }
        if (testHold != 0)
        {
            // (Below zero: only looking, with open hands and no other input.)
            hand[0] = testHold > 0 && testHold != 3;
            hand[1] = testHold == 2 || testHold == 3 || (testHold == 1 && testLook != null && Holding[0] != null);
            look = Vector2.zero;
            if (testHold < 0) move = Vector2.zero;
            if (!testGrip.HasValue) move = testMove;
            var to = testLook?.Invoke();
            if (to.HasValue)
            {
                var d = to.Value - view.transform.position;
                float heading = boat != null ? Heading(boat) : 0f;
                yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg - heading;
                pitch = -Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg;
            }
        }
        // (The menu is open: hands and feet are still.)
        if (PauseMenu.Open)
        {
            move = look = Vector2.zero;
            hand[0] = hand[1] = jump = rest = false;
        }
        move = Vector2.ClampMagnitude(move, 1f);
        Moving = move;
        // Running: Shift while it is held; the left stick's press turns it on until the stick is let go.
        if (pad != null && pad.leftStickButton.wasPressedThisFrame) runOn = !runOn;
        if (move.magnitude < 0.2f) runOn = false;
        Running = (runOn || testRun || kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed)) && move.magnitude > 0.2f;
        if (jump && Pose != Rest.Pose.Up)
        {
            if (Rest.Seated(Pose)) jump = false;
            StandUp();
        }
        jumped = jump;
        restPressed = rest;
        yaw += look.x;
        if (Pose == Rest.Pose.Lying || OnEdge) yaw = Rest.Facing(yaw, BodyYaw);
        else BodyYaw = yaw;
        pitch = Mathf.Clamp(pitch - look.y, -80f, Pose == Rest.Pose.Lying ? Rest.LieLowest : 85f);

        bool took = hand[0] && !held[0] || hand[1] && !held[1]; // a hand closed this frame
        closedNow[0] = hand[0] && !held[0];
        closedNow[1] = hand[1] && !held[1];
        held[0] = hand[0];
        held[1] = hand[1];
        HandClosed = took;
        if (boat == null)
        {
            Afoot(move, took);
            return;
        }

        FindLookingAt();
        FindPost();
        for (int i = 0; i < 2; i++)
        {
            if (hand[i] && Holding[i] == null && !Laden[i] && !Reaching && LookingAt != null && LookingAt.HeldBy == null) Grab(i, LookingAt);
            else if (!hand[i] && Holding[i] != null) LetGo(i);
        }

        bool fixedHand = System.Array.Exists(Holding, h => h != null && h.grip is Grip.Tiller or Grip.Oar or Grip.Sheet or Grip.Halyard or Grip.Anchor);
        bool bails = System.Array.Exists(Holding, h => h != null && h.grip == Grip.Bucket) && Mathf.Abs(move.y) > 0.3f;
        Settle(rest, move.magnitude > 0.2f && !fixedHand && !bails, true, SitAboard, LieAboard);
        Work(move);
        transform.localPosition = feet;
        transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

        // A crew mate in the water, looked at and within a reach down: a hand held on them pulls them aboard.
        CouldHelp = null;
        if (LookingAt == null)
            foreach (var other in NetSailor.All)
            {
                if (other == null || other.IsOwner || !other.InWater) continue;
                var to = other.Eyes - view.transform.position;
                if (to.magnitude < reach + 1.4f && Vector3.Angle(view.transform.forward, to) < 28f) CouldHelp = other;
            }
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

        // Jump at the edge: over the side, the way you are going (or looking). Not with a tiller, an
        // oar or a line in hand.
        if (jump && !HasTiller && System.Array.TrueForAll(Holding, h => h == null || h.carried))
        {
            var way = Quaternion.Euler(0f, yaw, 0f) * (move.sqrMagnitude > 0.01f ? new Vector3(move.x, 0f, move.y) : Vector3.forward);
            var probe = feet + way.normalized * 0.7f;
            if ((Within(boat.design, probe) - new Vector3(probe.x, Floor(boat.design), probe.z)).sqrMagnitude > 0.04f)
            {
                if (Ahead(transform.position, boat.transform.TransformDirection(way), boat, true, out var to, out _) != Beyond.Water) JumpOff(way, to);
                else Leap(way, move.y > 0.5f);
            }
        }
    }

    // Off the boat's edge. Going forward: a dive, out and up and over, head first. Standing: a step over the side.
    void Leap(Vector3 way, bool dive)
    {
        var push = dive ? boat.Root.Body.GetPointVelocity(transform.position) : Vector3.zero;
        var out_ = boat.transform.TransformDirection(way.normalized);
        out_.y = 0f;
        Leave(way);
        if (!dive) return;
        Diving = true;
        diveWet = false;
        diveSpeed = new Vector3(push.x, 0f, push.z) + out_.normalized * diveOut + Vector3.up * diveUp;
    }

    enum Beyond { Water, Land, Boat }

    Beyond Ahead(Vector3 from, Vector3 way, Boat self, bool land, out Vector3 place, out Boat other)
    {
        var sea = Sea.Instance;
        way.y = 0f;
        way.Normalize();
        place = from;
        other = null;
        for (float d = 0.25f; d <= jumpReach + 0.01f; d += 0.25f)
        {
            var p = from + way * d;
            float water = sea != null ? sea.HeightAt(p) : -1000f;
            float ground = Ground(p);
            if (land && ground > water + 0.2f)
            {
                place = new Vector3(p.x, ground, p.z) + way * 0.5f;
                return Beyond.Land;
            }
            var b = BoatUnder(p + Vector3.up * 3f, 6f, out var top);
            if (b != null && b != self)
            {
                place = top + way * Mathf.Min(0.7f, HullShape.HalfWidth(b.design, 0f));
                other = b;
                return Beyond.Boat;
            }
        }
        return Beyond.Water;
    }

    static Boat BoatUnder(Vector3 from, float down, out Vector3 point)
    {
        int n = Physics.RaycastNonAlloc(from, Vector3.down, hits, down, ~0, QueryTriggerInteraction.Ignore);
        Boat found = null;
        point = from + Vector3.down * down;
        for (int i = 0; i < n; i++)
        {
            if (hits[i].rigidbody == null || hits[i].point.y <= point.y) continue;
            var b = hits[i].collider.GetComponentInParent<Boat>();
            if (b == null || b.Stowed) continue;
            found = b;
            point = hits[i].point;
        }
        return found;
    }

    Vector3 JumpFor(Vector3 from, Vector3 to, Vector3 carriedBy)
    {
        float lift = to.y - from.y, g = 9.81f;
        float under = jumpSpeed * jumpSpeed - 2f * g * lift;
        float time = under > 0f ? (jumpSpeed + Mathf.Sqrt(under)) / g : jumpSpeed / g;
        var flat = to - from;
        flat.y = 0f;
        return new Vector3(carriedBy.x, 0f, carriedBy.z) + flat / Mathf.Max(time, 0.2f);
    }

    void JumpOff(Vector3 way, Vector3 to)
    {
        var push = boat.Root.Body.GetPointVelocity(transform.position);
        Leave(way, 0.1f);
        Swimming = false;
        InAir = true;
        rise = jumpSpeed;
        fly = JumpFor(at, to, push);
        float most = jumpOut * 1.6f;
        var own = fly - new Vector3(push.x, 0f, push.z);
        if (own.magnitude > most) fly += own.normalized * (most - own.magnitude);
        JumpedFrom = at;
        JumpTop = at.y;
    }

    public void TestJump() => testJump = true;
    public Vector3 JumpedFrom { get; private set; }
    public float JumpTop { get; private set; }

    // For tests (no keys to press): over the starboard side, stepping or diving; hold of the nearest
    // boat's side from the water, with one hand or with both and hauling; eyes and a hand on a place.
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
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
        {
            float d = (b.transform.position - transform.position).magnitude;
            if (d < best) { best = d; near = b; }
        }
        if (near == null) return;
        var local = near.transform.InverseTransformPoint(transform.position);
        float half = HullShape.HalfWidth(near.design, 0f);
        HangingOn = near;
        HangAt = new Vector3(Mathf.Sign(local.x) * half, 0.05f, Mathf.Clamp(local.z, -near.design.length * 0.3f, near.design.length * 0.3f));
        Climb = 0f;
        Under = 0f;
        Diving = false;
        testHold = haul ? 2 : 1;
        testMove = haul ? new Vector2(0f, 1f) : Vector2.zero;
    }

    public void TestLookAndHold(System.Func<Vector3?> where)
    {
        testLook = where;
        testHold = 1;
    }

    /// <summary>For tests: look at a place with open hands (then TestClose closes one on it).</summary>
    public void TestLook(System.Func<Vector3?> where)
    {
        testLook = where;
        testHold = -1;
    }

    public void TestClose(bool closed) => testHold = closed ? 1 : -1;

    public void TestHands(bool left, bool right) => testHold = left && right ? 2 : left ? 1 : right ? 3 : -1;

    /// <summary>For tests, with TestLook or TestClose: push the move keys one way (zero to stand).</summary>
    public void TestMove(Vector2 move) => testMove = move;

    /// <summary>For tests: run (as Shift held), while it moves.</summary>
    public void TestRun(bool on) => testRun = on;

    /// <summary>For tests: both hands closed and pushing forward (hanging on to a boat's side, that hauls you up).</summary>
    public void TestHaul()
    {
        testHold = 2;
        testMove = new Vector2(0f, 1f);
    }
    bool testRun;

    /// <summary>For tests: when set, a dive writes each frame of itself here.</summary>
    public System.Text.StringBuilder TestTrail;
    int testHold;
    System.Func<Vector3?> testLook;

    // On its own feet: walking, wading, swimming; and climbing aboard a boat taken hold of.
    void Afoot(Vector2 move, bool took)
    {
        LookingAt = null;
        CouldHelp = Pulling = null;
        float dt = GameClock.StepAtMost(0.05f);
        var sea = Sea.Instance;
        if (Diving && Dive(sea, dt)) return;
        if (HangingOn != null && Hang(sea, move, dt)) return;
        float look = Under > 0.05f ? standHeight - 0.05f : 3f;
        float ground = Ground(at, look, out var underfoot), water = -1000f;
        Vector3 flow = Vector3.zero;
        if (sea != null) (water, flow) = sea.Sample(at);
        float depth = water - ground;
        bool aloft = at.y > Mathf.Max(ground + 0.03f, water + headAbove - standHeight);
        bool wasSwimming = Swimming;
        Swimming = Deep(water, ground, depth, dt) && (Swimming || !aloft);
        if (Swimming != wasSwimming)
        {
            SwimChanges++;
            SwitchedWhere = at;
        }
        if (Swimming && !wasSwimming && InAir)
        {
            Wake.Splash(new Vector3(at.x, water, at.z), 0.6f, 0.25f);
            Under = Mathf.Clamp(-rise * 0.12f, 0f, 1f);
            floatAt = water;
        }
        if (Swimming) InAir = false;
        Settle(restPressed, move.magnitude > 0.2f, !Swimming && !InAir && depth < Rest.Wet, () => SitAshore(ground), () => LieAshore(ground));

        // (Running is for dry ground and ankle-deep water; in the water it is a harder stroke.)
        var heading = Quaternion.Euler(0f, yaw, 0f) * new Vector3(move.x, 0f, move.y);
        Going = Swimming || InAir ? 1f : GoingAt(heading, ground, look, underfoot);
        float speed = Hauls * (Swimming ? swimSpeed * (Running && Carrying == 0 ? swimsHard : 1f) * (1f - WashUp.Slowest * Weary)
            : Mathf.Lerp(landSpeed * RunsBy * Going * Rest.Pace(Pose), wadeSpeed, Mathf.InverseLerp(0.15f, 1.1f, depth)));
        if (!InAir) fly = heading * speed;
        var step = fly * dt;
        // (Not up a wall: a step that would climb steeper than it is long is not taken.)
        var next = at + step;
        float nextGround = Ground(next, look);
        // (Nor through a wall of rock, under water: a tunnel's mouth is as wide as it is, and no wider.)
        bool walled = Under > 0.05f && step.sqrMagnitude > 1e-8f && Walled(at + Vector3.up * standHeight, step);
        // (In the air on a jump, a step up no higher than your feet are is taken: onto a rock, a dock.)
        if (!walled && (Swimming || nextGround - ground < Mathf.Max(step.magnitude * 1.5f, 0.02f) || at.y >= nextGround - scramble && InAir)) at = next;
        else nextGround = ground;
        stroke += step.magnitude * (Swimming ? 0.9f : 0.75f);

        moving = Mathf.Lerp(moving, Mathf.Clamp01(move.magnitude), 1f - Mathf.Exp(-dt / 0.25f));
        if (Swimming)
        {
            // Carried a little by the waves' own motion, and floating: the body follows the surface a
            // moment behind (the steadier, the longer), but at the surface the head is never let under.
            at += new Vector3(flow.x, 0f, flow.z) * (carried * dt * Mathf.Exp(-Under / 3f));
            // A boat's hull is solid to a swimmer's head: beside it you are kept off it, under it kept
            // under it (so the view never goes through its planks or its logs).
            var skull = at + Vector3.up * standHeight;
            int near = Physics.OverlapSphereNonAlloc(skull, HullClear, overlaps, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < near; i++)
            {
                var hull = overlaps[i];
                if (hull.attachedRigidbody == null || hull.GetComponentInParent<Boat>() == null) continue;
                var off = skull - hull.ClosestPoint(skull);
                float gap = off.magnitude;
                if (gap >= HullClear) continue;
                if (gap < 0.02f) { Under += 2.5f * dt; continue; } // (inside it: down and out)
                var push = off / gap * (HullClear - gap);
                at += new Vector3(push.x, 0f, push.z);
                if (push.y < 0f) Under += -push.y;
            }
            floatAt = Mathf.Lerp(floatAt, water, 1f - Mathf.Exp(-dt / Mathf.Lerp(0.1f, 1.1f, swimCalm)));
            floatAt = Mathf.Max(floatAt, water - headAbove + 0.05f);
            // Diving: swim forward looking down and you go under, the way you look; looking up, you
            // come up. Let be, the body rises by itself. Out of breath, it comes up whatever you do.
            float down = Mathf.Sin(pitch * Mathf.Deg2Rad) * move.y * swimSpeed;
            if (Under <= 0f && pitch < 25f) down = 0f;      // at the surface: only a real look down dives
            if (Breath <= 0f) down = -1.6f;
            else if (Under > 0f) down -= 0.3f;              // the body floats up
            if (Sinking) down = 1.2f;
            Under = Mathf.Clamp(Under + down * dt, 0f, Mathf.Min(deepest, Mathf.Max(0f, depth - 0.7f)));
            // Under a roof of rock (a tunnel): no higher than it lets you.
            if (Under > 0.05f)
            {
                float eyeNow = floatAt + headAbove - Under;
                int over = Physics.RaycastNonAlloc(new Vector3(at.x, eyeNow, at.z), Vector3.up, hits, 3f, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < over; i++)
                    if (hits[i].rigidbody == null && hits[i].distance < 0.4f) Under += 0.4f - hits[i].distance;
            }
            Breath = Mathf.Clamp01(Breath + (Under > 0.05f ? -dt / breathFor : dt / 3f));
            // (Under water the stroke that went along the view's slope doesn't also go its whole length along the flat.)
            if (Under > 0f) at -= step * (1f - Mathf.Cos(pitch * Mathf.Deg2Rad)) * Mathf.Clamp01(move.y);
            at.y = floatAt + headAbove - Under - standHeight;
            stroke += (Under > 0f ? 0.5f : 0.35f) * (1f - moving) * dt; // still: treading water, or drifting
        }
        else
        {
            // On the ground: up onto it at once; off it on a jump, or over a drop, falling as things fall.
            bool onGround = at.y <= nextGround + 0.03f;
            if (onGround && jumped && depth < 0.5f)
            {
                rise = jumpSpeed;
                var facing = fly.sqrMagnitude > 0.01f ? fly : Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                if (Ahead(at, facing, null, false, out var to, out var deck) == Beyond.Boat)
                    fly = JumpFor(at, to, deck.Root.Body.GetPointVelocity(to));
                JumpedFrom = at;
                JumpTop = at.y;
            }
            if (!onGround || rise > 0f)
            {
                rise = Mathf.Max(rise - 9.81f * dt, -14f);
                at.y += rise * dt;
            }
            if (at.y <= nextGround)
            {
                at.y = nextGround;
                rise = 0f;
            }
            InAir = at.y > nextGround + 0.03f;
            JumpTop = Mathf.Max(JumpTop, at.y);
            if (InAir) TestTrail?.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.00}s feet {1:0.00} {2:0.00} {3:0.00}, ground {4:0.00}, water {5:0.00}; ", GameClock.Time, at.x, at.y, at.z, nextGround, water));
            if (InAir && rise <= 0f)
            {
                var deck = BoatUnder(at + Vector3.up * 1.2f, 1.3f, out var on);
                if (deck != null && on.y >= at.y)
                {
                    Board(deck, on);
                    return;
                }
            }
            floatAt = water;
            Under = 0f;
            Breath = Mathf.Clamp01(Breath + dt / 3f);
        }
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));

        // A boat looked at, within reach: take hold with either hand and you climb aboard there.
        CouldBoard = null;
        var eye = view.transform;
        int n = Physics.SphereCastNonAlloc(eye.position, 0.25f, eye.forward, hits, reach + 0.8f, ~0, QueryTriggerInteraction.Ignore);
        float nearest = float.MaxValue;
        Vector3 where = default;
        for (int i = 0; i < n; i++)
        {
            var b = hits[i].collider.GetComponentInParent<Boat>();
            if (b == null || b.Stowed || hits[i].distance >= nearest) continue;
            nearest = hits[i].distance;
            CouldBoard = b;
            where = hits[i].distance > 0f ? hits[i].point : b.transform.position;
        }
        if (CouldBoard != null && took && Carrying == 0 && !Reaching)
        {
            if (Swimming)
            {
                // From the water: hold of its side, not aboard yet.
                HangingOn = CouldBoard;
                HangAt = CouldBoard.transform.InverseTransformPoint(where);
                Climb = 0f;
                Under = 0f;
            }
            else Board(CouldBoard, where);
        }
    }

    void StandUp()
    {
        Pose = Rest.Pose.Up;
        OnEdge = false;
    }

    void Settle(bool pressed, bool walking, bool free, System.Func<bool> sitHere, System.Func<bool> lieHere)
    {
        bool canLie = Pose == Rest.Pose.Lying || pressed && Pose == Rest.Pose.Sitting && lieHere();
        var next = Rest.Next(Pose, pressed, walking, Running, free, Carrying == 0, canLie);
        if (next == Pose) return;
        if (next == Rest.Pose.Sitting && !Rest.Seated(Pose))
        {
            BodyYaw = yaw;
            OnEdge = sitHere();
        }
        if (next == Rest.Pose.Lying) pitch = Mathf.Min(pitch, Rest.LieLooks);
        Pose = next;
        if (!Rest.Seated(Pose)) OnEdge = false;
    }

    Vector3 Way => Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
    Vector3 HeadBack => Quaternion.Euler(0f, BodyYaw, 0f) * Vector3.back * Rest.HeadAt;

    bool SitAshore(float ground)
    {
        var from = at;
        var way = Way;
        var sea = Sea.Instance;
        float Height(float d)
        {
            var p = from + way * d;
            float g = Ground(p);
            return sea != null ? Mathf.Max(g, sea.HeightAt(p)) : g;
        }
        if (!Rest.EdgeAt(ground, Height, out float seat)) return false;
        at = from + way * seat;
        at.y = Mathf.Max(Ground(at), ground - Rest.Level);
        return true;
    }

    bool LieAshore(float ground)
    {
        var head = at + HeadBack;
        float g = Ground(head), water = Sea.Instance != null ? Sea.Instance.HeightAt(head) : -1000f;
        return Rest.CanLie(ground, g) && water - g < Rest.Wet;
    }

    static bool OnBoard(BoatDesign d, Vector3 local) => Mathf.Abs(local.z) <= d.length * 0.5f && Mathf.Abs(local.x) <= HullShape.HalfWidth(d, local.z);

    bool SitAboard()
    {
        var d = boat.design;
        if (!d.awash) return false;
        var way = Way;
        for (float s = Rest.EdgeStep; s <= Rest.EdgeReach + 1e-4f; s += Rest.EdgeStep)
        {
            if (OnBoard(d, feet + way * s)) continue;
            feet += way * Mathf.Max(0f, s - Rest.EdgeIn);
            feet.y = Floor(d);
            return true;
        }
        return false;
    }

    bool LieAboard()
    {
        var d = boat.design;
        var head = feet + HeadBack;
        return OnBoard(d, head) && Mathf.Abs(head.x) <= HullShape.HalfWidth(d, head.z) * (d.awash ? 0.95f : 0.8f);
    }

    float GoingAt(Vector3 heading, float ground, float look, Collider underfoot)
    {
        if (heading.sqrMagnitude < 1e-6f) return 1f;
        var way = heading.normalized;
        float grade = (Ground(at + way * Footing.Ahead, look) - ground) / Footing.Ahead;
        var xz = new Vector2(at.x, at.z);
        var islands = Islands.Instance;
        if (islands == null) return Footing.Climb(grade);
        return Footing.Underfoot(islands.PlanAt(xz), xz, islands.IsRock(underfoot) ? 1f : 0f) * Footing.Climb(grade);
    }

    bool Deep(float water, float ground, float depth, float dt)
    {
        bool fresh = InAir && at.y > ground + 0.25f || GameClock.Time - settledAt > 0.25f;
        settledWater = fresh ? water : Mathf.Lerp(settledWater, water, 1f - Mathf.Exp(-dt / waterSettles));
        settledAt = GameClock.Time;
        SettledDepth = settledWater - ground;
        if (depth > standHeight + swimMargin) return true;
        return SettledDepth > swimDepth + (Swimming ? -swimMargin : swimMargin);
    }

    // Whether rock stands in the way of a stroke (a face too steep to slide up: a wall, a tunnel's lintel).
    static bool Walled(Vector3 eye, Vector3 step)
    {
        int n = Physics.SphereCastNonAlloc(eye, 0.2f, step.normalized, hits, step.magnitude + 0.3f, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
            if (hits[i].rigidbody == null && hits[i].distance > 0f && Mathf.Abs(hits[i].normal.y) < 0.45f) return true;
        return false;
    }

    // A dive: through the air as a thrown thing goes, head first; into the water with a splash and on
    // down under its own way, which the water takes off it; then it is a swimmer under water. The view
    // looks the way it goes. (False when the dive is over.)
    bool Dive(Sea sea, float dt)
    {
        float water = sea != null ? sea.HeightAt(at) : -1000f;
        float eye = at.y + standHeight;
        if (!diveWet)
        {
            diveSpeed += Vector3.down * (9.81f * dt);
            if (eye <= water)
            {
                diveWet = true;
                Wake.Splash(new Vector3(at.x, water, at.z), 0.7f, 0.3f);
            }
        }
        else diveSpeed *= Mathf.Exp(-dt * 2.6f);
        at += diveSpeed * dt;
        float ground = Ground(at, standHeight - 0.05f);
        if (!diveWet && ground > water && at.y <= ground)
        {
            Diving = false;
            Swimming = false;
            at.y = ground;
            rise = 0f;
            fly = Vector3.zero;
            InAir = false;
            transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
            return false;
        }
        if (at.y < ground + 0.2f - standHeight + 0.9f) { at.y = ground + 1.1f - standHeight; diveSpeed.y = Mathf.Max(diveSpeed.y, 0f); }
        // The view tips over with the body: down as it goes down.
        float going = Mathf.Atan2(-diveSpeed.y, new Vector2(diveSpeed.x, diveSpeed.z).magnitude) * Mathf.Rad2Deg;
        pitch = Mathf.MoveTowards(pitch, Mathf.Clamp(going, -30f, 80f), 160f * dt);
        Swimming = true;
        floatAt = water;
        Under = Mathf.Max(0f, water + headAbove - (at.y + standHeight));
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
        TestTrail?.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.00}s eye {1:0.00} over the water, {2:0.0} m/s, looking {3:0} down{4}; ", GameClock.Time, at.y + standHeight - water, diveSpeed.magnitude, pitch, diveWet ? ", wet" : ""));
        if (diveWet && diveSpeed.magnitude < 0.9f)
        {
            Diving = false;
            return false;
        }
        return true;
    }

    // Hanging on to a boat's side: carried with it, head out of the water. Both hands on it and a push
    // forward hauls you up, slowly; one hand let go and you slip back; both, and you are swimming again.
    // (False when it has let go or is aboard.)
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

    // The ground under a place (an island's, not a boat's): its height, or far below where there is none.
    // (Looked for from a height above the feet: from over the head as a rule, so a step up is found;
    // from the eyes when under water, so the ground under a roof of rock is the floor, not the roof.)
    /// <summary>How near a swimmer's eyes come to a boat's hull (m).</summary>
    const float HullClear = 0.42f;
    static readonly Collider[] overlaps = new Collider[16];

    static float Ground(Vector3 p, float from = 3f) => Ground(p, from, out _);

    static readonly System.Func<Vector3, Vector3> clearOnce = ClearOfHullsOnce;

    static Vector3 ClearOfHulls(Vector3 eye) => ViewClear.Settled(eye, clearOnce);

    static Vector3 ClearOfHullsOnce(Vector3 eye)
    {
        int n = Physics.OverlapSphereNonAlloc(eye, ViewClear.Search, overlaps, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
        {
            var hull = overlaps[i];
            var body = hull.attachedRigidbody;
            if (body == null || (hull is MeshCollider mesh && !mesh.convex) || hull.GetComponentInParent<Boat>() == null) continue;
            var drawn = body.transform;
            var asDrawn = Matrix4x4.TRS(body.position, body.rotation, Vector3.one) * Matrix4x4.TRS(drawn.position, drawn.rotation, Vector3.one).inverse;
            var held = asDrawn * hull.transform.localToWorldMatrix;
            eye = OutOf(hull, held, eye, asDrawn);
            eye = OutOf(hull, held, eye, Matrix4x4.identity);
            eye = OutOf(hull, held, eye, Matrix4x4.Translate(ViewClear.Coming(body.GetPointVelocity(eye), GameClock.Step)));
        }
        return eye;
    }

    static Vector3 OutOf(Collider hull, Matrix4x4 held, Vector3 eye, Matrix4x4 into)
    {
        var at = into.MultiplyPoint3x4(eye);
        var nearest = hull.ClosestPoint(at);
        var outward = Vector3.up;
        float depth = 0f;
        if ((at - nearest).sqrMagnitude < 1e-8f)
        {
            if (hull is MeshCollider mesh && mesh.sharedMesh != null)
            {
                var box = mesh.sharedMesh.bounds;
                outward = held.MultiplyVector(ViewClear.OutOfBox(held.inverse.MultiplyPoint3x4(at), box.min, box.max, out depth));
            }
            else outward = ViewClear.OutOfBox(at, hull.bounds.min, hull.bounds.max, out depth);
        }
        var moved = ViewClear.Out(at, nearest, outward, depth, ViewClear.Clear);
        return eye + into.inverse.MultiplyVector(moved - at);
    }

    static float Ground(Vector3 p, float from, out Collider on)
    {
        int n = Physics.RaycastNonAlloc(new Vector3(p.x, p.y + from, p.z), Vector3.down, hits, 80f, ~0, QueryTriggerInteraction.Ignore);
        float best = -1000f;
        on = null;
        for (int i = 0; i < n; i++)
            if (hits[i].rigidbody == null && hits[i].point.y > best)
            {
                best = hits[i].point.y;
                on = hits[i].collider;
            }
        return best;
    }

    // What the held things do with the move keys; with nothing fixed in hand, walk.
    /// <summary>How near another of the crew may stand (m, flat on the deck), and how fast one steps aside (m/s): B27.</summary>
    public const float Room = 0.45f, SteppingAside = 1f;

    // Nobody stands in anybody: with another of the crew nearer than Room on the same boat, this player
    // steps aside along the line between them, no faster than SteppingAside. Only this player moves (the
    // other's own machine moves the other), and a walk is quicker than the step, so it never blocks a way
    // past. Not with a hand on something fixed (that returns before here).
    void KeepRoom()
    {
        var away = Vector3.zero;
        void From(Vector3 other)
        {
            var d = feet - other;
            d.y = 0f;
            float m = d.magnitude;
            if (m >= Room) return;
            // (Exactly on the spot: aside to whichever side this one's yaw points least, the same way every time.)
            var dir = m > 1e-3f ? d / m : Quaternion.Euler(0f, yaw + 90f, 0f) * Vector3.forward;
            away += dir * (Room - m);
        }
        foreach (var c in boat.Crew)
            if (!ReferenceEquals(c, this) && !(c is NetSailor)) From(c.Place);
        foreach (var o in NetSailor.All)
            if (o != null && !o.IsOwner && !o.InWater && o.OnBoat == boat) From(o.Place);
        if (away.sqrMagnitude > 1e-8f) feet += Vector3.ClampMagnitude(away, SteppingAside * GameClock.Step);
    }

    void Work(Vector2 move)
    {
        Clear();
        bool anchored = false, portOar = false, starboardOar = false;
        var sail = boat.Sail;
        foreach (var h in Holding)
        {
            if (h == null) continue;
            switch (h.grip)
            {
                case Grip.Tiller:
                    HasTiller = true;
                    Steer = move.x;
                    Throttle = h.motor ? move.y : 0f;
                    anchored = true;
                    break;
                case Grip.Oar:
                    if (h.side < 0) portOar = true; else starboardOar = true;
                    anchored = true;
                    break;
                case Grip.Sheet:
                    sail.sheet = Mathf.Clamp(sail.sheet + move.y * 30f * GameClock.Step, sail.minBoom, sail.maxBoom);
                    anchored = true;
                    break;
                case Grip.Halyard:
                    sail.set = Mathf.Clamp01(sail.set + move.y * 0.35f * GameClock.Step);
                    anchored = true;
                    break;
                case Grip.Bucket:
                    Bailing = Mathf.Abs(move.y) > 0.3f;
                    break;
                case Grip.Anchor:
                    Anchoring = move.y;
                    anchored = true;
                    break;
            }
        }
        // Oars: forward rows ahead; with one in each hand, the turn keys pull one side harder.
        float turn = portOar && starboardOar ? move.x : 0f;
        if (portOar) OarPort = Mathf.Clamp(move.y + turn, -1f, 1f);
        if (starboardOar) OarStarboard = Mathf.Clamp(move.y - turn, -1f, 1f);

        // With a hand on something fixed you are held on. (The bucket, the horn and a spar are not fixed.)
        Sliding = false;
        if (anchored) return;
        var d = boat.design;
        if (Rest.Seated(Pose))
        {
            var tipped = boat.transform.InverseTransformDirection(Vector3.down);
            if (surefooted || new Vector2(tipped.x, tipped.z).magnitude <= slipSeated)
            {
                feet.y = Floor(d);
                return;
            }
            StandUp();
        }
        var walked = Vector3.zero;
        if (!Bailing)
        {
            walked = Quaternion.Euler(0f, yaw, 0f) * new Vector3(move.x, 0f, move.y) * (walkSpeed * RunsBy * Rest.Pace(Pose) * GameClock.Step);
            feet += walked;
        }
        KeepRoom();
        // A deck that tips far enough slides you down it, the faster the steeper; and at its edge, over
        // the side (D2: the sign is the heel itself, and the slide before the fall). A hull's sides keep
        // you in until it is steeper still; a raft has none.
        var down = boat.transform.InverseTransformDirection(Vector3.down);
        var slope = new Vector3(down.x, 0f, down.z);
        float steep = slope.magnitude, slipAt = d.awash ? slipRaft : slipHull;
        float half = HullShape.HalfWidth(d, Mathf.Clamp(feet.z, -d.length * 0.42f, d.length * 0.42f)) * (d.awash ? 0.9f : 0.6f);
        if (!surefooted && steep > slipAt)
        {
            Sliding = true;
            feet += slope / steep * (Mathf.Min((steep - slipAt) * 9f, 3.5f) * GameClock.Step);
            bool past = Mathf.Abs(feet.x) > half || Mathf.Abs(feet.z) > d.length * 0.42f;
            if (past && steep > slipAt + (d.awash ? 0f : 0.14f))
            {
                Sliding = false;
                Overboard = GameClock.Time;
                Leave(slope);
                return;
            }
        }
        // Walking on against the boat's edge for a moment takes you over it: a step into the water, or
        // running, a dive. (A moment, so that a brush against the side doesn't.)
        // (At the edge, and still walking outward.)
        float end = d.length * 0.42f;
        var over = new Vector3(Mathf.Abs(feet.x) >= half - 0.005f && walked.x * feet.x > 0f ? Mathf.Sign(feet.x) : 0f, 0f,
            Mathf.Abs(feet.z) >= end - 0.005f && walked.z * feet.z > 0f ? Mathf.Sign(feet.z) : 0f);
        edgePush = over != Vector3.zero && move.magnitude > 0.5f ? edgePush + GameClock.Step : 0f;
        if (edgePush > 0.3f)
        {
            edgePush = 0f;
            var from = boat.transform.TransformPoint(feet);
            var beyond = Ahead(from, boat.transform.TransformDirection(over), boat, true, out var to, out _);
            if (beyond == Beyond.Water)
            {
                Leap(over, Running && Carrying == 0);
                return;
            }
            if (to.y - from.y < 0.4f)
            {
                Leap(over, false);
                return;
            }
        }
        feet.z = Mathf.Clamp(feet.z, -d.length * 0.42f, d.length * 0.42f);
        feet.x = Mathf.Clamp(feet.x, -half, half);
        feet.y = Floor(d);
    }

    float edgePush;

    [Header("Keeping your feet")]
    [Tooltip("How far a deck must tip before you slide on it (the sine of the angle): a raft, and a hull with sides. 0.34 is 20 degrees, 0.5 is 30.")]
    public float slipRaft = 0.34f, slipHull = 0.5f;
    [Tooltip("Sitting or lying on a deck: how far it must tip before it tips you up onto your feet (the sine of the angle).")]
    public float slipSeated = 0.5f;
    [Tooltip("Never slides or falls (for a test's pictures in a gale).")]
    public bool surefooted;
    /// <summary>Sliding down a tipped deck now; and when it last went over the side that way.</summary>
    public bool Sliding { get; private set; }
    public float Overboard { get; private set; } = -100f;

    void Clear()
    {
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
            if (h.HeldBy != null && h.HeldBy != this) continue;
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

    void Grab(int i, Handle h)
    {
        Holding[i] = h;
        h.HeldBy = this;
        // (The painter taken up from its coil: a boat made fast is cast off.)
        if (h.grip == Grip.Painter && boat != null && boat.TiedTo != null) boat.MakeFast(null, 0f);
    }

    void LetGo(int i)
    {
        var h = Holding[i];
        if (h == null) return;
        Holding[i] = null;
        h.HeldBy = null;
        if (h.grip == Grip.Spar && boat != null && PutSpar(h)) return;
        // The painter let go looking at a post within its reach: the boat is made fast there, on a line as long
        // as from the bow to the post now; anywhere else it goes back to its coil at the bow.
        if (h.grip == Grip.Painter && boat != null)
        {
            if (tieTo != null) boat.MakeFast(tieTo, (tieTo.Top - boat.transform.TransformPoint(boat.PainterCleat)).magnitude);
            h.transform.localPosition = h.Rest;
            TieAt = null;
            tieTo = null;
            return;
        }
        // A bucket or a spar is put down where you are.
        if (h.carried && boat != null)
        {
            h.Rest = feet + new Vector3(0.25f, 0.05f, 0.2f);
            h.transform.localPosition = h.Rest;
        }
    }

    // A spar let go where it's needed: on a broken mast's step it's a new mast; across to a boat
    // alongside (where you look) it's a beam lashing the two together. Used, it's gone from the bottom
    // of the boat. Anywhere else it's put down.
    bool PutSpar(Handle spar)
    {
        var eye = view.transform;
        foreach (var b in boat.Root.Craft)
        {
            if (!b.MastBroken) continue;
            var foot = b.MastFoot;
            var to = foot - eye.position;
            if (to.magnitude < reach + 1.5f && Vector3.Angle(eye.forward, to) < 25f) // a spar reaches further than a hand
            {
                b.StepMast();
                Use(spar, "You step the spar: a new mast. Raise the sail on the halyard.");
                return true;
            }
        }
        // The first boat the eye meets past this one.
        var hits = Physics.RaycastAll(eye.position, eye.forward, 8f);
        System.Array.Sort(hits, (x, y) => x.distance.CompareTo(y.distance));
        foreach (var hit in hits)
        {
            var other = hit.collider.GetComponentInParent<Boat>();
            if (other == null || other == boat) continue;
            var (done, said) = Boat.Lash(boat, other);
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

    void LateUpdate()
    {
        using var cost = Cost.Of("Sailor.LateUpdate");
        if (view == null) return;
        float up = boat != null ? eyeHeight : standHeight, settles = 1f - Mathf.Exp(-GameClock.StepAtMost(0.05f) / 0.3f);
        lowered = Mathf.Lerp(lowered, up - Rest.Eyes(Pose, boat != null, up), settles);
        backBy = Mathf.Lerp(backBy, Rest.Back(Pose), settles);
        var headBack = Quaternion.Euler(0f, BodyYaw, 0f) * Vector3.back * backBy;
        if (boat == null)
        {
            // On its own feet: the eyes over them, level; a little sway with each stride or stroke.
            bool dived = Under > 0.05f;
            float sway = Swimming ? 0.035f * Mathf.Sin(stroke * 2.2f) * (dived ? 0.3f : 1f) : 0.02f * Mathf.Abs(Mathf.Sin(stroke * 2.6f));
            var head = ClearOfHulls(transform.position + Vector3.up * (standHeight - lowered + sway) + headBack);
            var facing = Quaternion.Euler(pitch, yaw, Swimming ? 1.2f * Mathf.Sin(stroke * 1.1f) : 0f);
            view.transform.SetPositionAndRotation(head, facing);
            if (restFov > 0f) view.fieldOfView = Mathf.Lerp(view.fieldOfView, restFov, 1f - Mathf.Exp(-GameClock.Step / 0.6f));
            var turned = Quaternion.Euler(0f, yaw, 0f);
            var hand = new Vector3[2];
            if (Swimming)
            {
                // A breaststroke, by how far it has swum: both hands reach ahead together, sweep out and
                // back, and come in under the chest; the legs draw up and kick out behind. Under water
                // the body lies along the way it looks; at the surface it hangs slanting from the head.
                var lie = dived ? Quaternion.Euler(Mathf.Clamp(pitch, -60f, 75f), yaw, 0f) : turned;
                float beat = Mathf.Repeat(stroke * 0.35f, 1f), size = 0.45f + 0.55f * moving;
                // (0 to 0.35 the pull, 0.35 to 0.6 the hands come in, 0.6 to 1 the reach and the glide.)
                Vector3 reach = new(0.07f, -0.24f, 0.62f), wide = new(0.4f, -0.44f, 0.24f), tucked = new(0.12f, -0.46f, 0.24f), across;
                if (beat < 0.35f) across = Vector3.Lerp(reach, wide, Mathf.SmoothStep(0f, 1f, beat / 0.35f));
                else if (beat < 0.6f) across = Vector3.Lerp(wide, tucked, Mathf.SmoothStep(0f, 1f, (beat - 0.35f) / 0.25f));
                else across = Vector3.Lerp(tucked, reach, Mathf.SmoothStep(0f, 1f, (beat - 0.6f) / 0.4f));
                across = Vector3.Lerp(new Vector3(0.22f, -0.32f, 0.4f), across, size);
                for (int i = 0; i < 2; i++) hand[i] = head + lie * new Vector3(i == 0 ? -across.x : across.x, across.y, across.z);
                // The kick: knees drawn up as the hands come in, feet thrown out and together on the reach.
                float drawn = beat < 0.35f ? 0f : beat < 0.6f ? Mathf.SmoothStep(0f, 1f, (beat - 0.35f) / 0.25f) : 1f - Mathf.SmoothStep(0f, 1f, (beat - 0.6f) / 0.25f);
                drawn *= size;
                var hips = head + lie * (dived ? new Vector3(0f, -0.28f, -0.62f) : new Vector3(0f, -0.62f, -0.38f));
                var back = dived ? new Vector3(0f, -0.05f, -1f) : new Vector3(0f, -0.72f, -0.7f).normalized;
                var feet = new Vector3[2];
                for (int i = 0; i < 2; i++)
                {
                    float sgn = i == 0 ? -1f : 1f;
                    feet[i] = hips + lie * (back * Mathf.Lerp(0.86f, 0.45f, drawn) + new Vector3(sgn * Mathf.Lerp(0.1f, 0.34f, drawn), 0f, 0f));
                }
                if (arms != null)
                {
                    arms.Pose(head, lie, hand[0], hand[1], facing);
                    arms.Stand(head, lie, hips, feet[0], feet[1], lie * new Vector3(0f, dived ? -1f : -0.3f, dived ? 0.2f : 1f));
                }
            }
            else
            {
                // Ashore: hands low and ready, the feet under you, striding as you go.
                for (int i = 0; i < 2; i++) hand[i] = head + facing * new Vector3(i == 0 ? -0.24f : 0.24f, -0.3f, 0.45f);
                var hips = head + turned * new Vector3(0f, -0.72f, -0.16f);
                var feet = new Vector3[2];
                for (int i = 0; i < 2; i++)
                {
                    float sgn = i == 0 ? -1f : 1f, swing = stroke * 2.6f + i * Mathf.PI;
                    feet[i] = transform.position + turned * new Vector3(sgn * 0.11f, 0.04f + 0.09f * moving * Mathf.Max(0f, Mathf.Cos(swing)), -0.06f + 0.3f * moving * Mathf.Sin(swing));
                }
                if (arms != null)
                {
                    arms.Pose(head, turned, hand[0], hand[1], facing);
                    arms.Stand(head, turned, hips, feet[0], feet[1], turned * Vector3.forward);
                }
            }
            if (robot != null)
            {
                // Hanging on: the hands that hold are on the boat's side. Diving: head first, the way it goes.
                // Carrying: both hands under what is carried.
                Vector3? Grip(int i) => HangingOn != null && held[i]
                    ? HangingOn.transform.TransformPoint(HangAt) + turned * new Vector3(i == 0 ? -0.2f : 0.2f, 0.03f, 0f)
                    : Carrying != 0 ? head + turned * new Vector3(i == 0 ? -0.32f : 0.32f, -0.8f, 0.7f) : (Vector3?)null;
                // (Hanging on, its own body is kept back and low, out of its own eyes: only the arms come up into the view.)
                // (Swimming too: leaning into its stroke, its shoulders would come up through the view.)
                var from = HangingOn != null ? head - turned * new Vector3(0f, 0.22f, 0.45f) : Swimming && !Diving ? head - turned * new Vector3(0f, 0.3f, 0.5f) : head;
                robot.Pose(from, Body, moving * (Swimming ? swimSpeed : landSpeed * RunsBy * Rest.Pace(Pose)), lowered, Swimming, HangingOn != null ? 0f : pitch, Grip(0), Grip(1), Diving ? DiveWay : (Vector3?)null, Pose, OnEdge);
            }
            return;
        }
        // The eyes: above the feet, the horizon level.
        var fwd = Vector3.ProjectOnPlane(boat.transform.forward, Vector3.up);
        float heading = fwd.sqrMagnitude > 1e-4f ? Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg : 0f;
        // A landing off a crest knocks you down a little: the knees give and come back.
        var root = boat.Root;
        if (root.Slam > 0.8f && GameClock.Time - joltedAt > 0.3f)
        {
            joltedAt = GameClock.Time;
            dipSpeed -= Mathf.Min(root.Slam, 6f) * joltBy;
        }
        if (root.StruckAt > struckSeen)
        {
            struckSeen = root.StruckAt;
            dipSpeed -= Mathf.Min(root.StruckBy, 8f) * joltBy;
        }
        float dt = GameClock.StepAtMost(0.05f);
        dipSpeed += (-dip * 180f - dipSpeed * 16f) * dt;
        dip += dipSpeed * dt;
        var eyes = transform.position + Vector3.up * (eyeHeight - lowered + Mathf.Clamp(dip, -0.35f, 0.1f)) + boat.transform.TransformVector(headBack);
        // The view takes a share of the boat's heel and pitch (all of it would turn the stomach; none
        // and the boat seems to roll under a head that floats), and opens a little with speed.
        var tilt = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, boat.transform.up), rideShare);
        var turn = tilt * Quaternion.Euler(pitch, heading + yaw, 0f);
        view.transform.SetPositionAndRotation(eyes, turn);
        var going = root.Body.linearVelocity; going.y = 0f;
        view.fieldOfView = Mathf.Lerp(view.fieldOfView, restFov + Mathf.Clamp(going.magnitude - 3f, 0f, 9f) * widenBy, 1f - Mathf.Exp(-dt / 0.6f));

        // The hands: on what they hold, or resting in front; a carried thing goes low in front, dipping
        // into the bilge as you bail. The arms follow them.
        var at = new Vector3[2];
        for (int i = 0; i < 2; i++)
        {
            var h = Holding[i];
            if (h != null && h.carried)
            {
                float dip = Bailing ? Mathf.Abs(Mathf.Sin(GameClock.Time * Mathf.PI / boat.Bilge.scoopPeriod)) * 0.4f : 0f;
                var carry = eyes + turn * new Vector3(i == 0 ? -0.15f : 0.15f, -0.55f - dip, 0.5f);
                h.transform.position = carry;
                at[i] = carry + Vector3.up * 0.12f;
            }
            else if (h != null) at[i] = h.transform.position;
            else at[i] = eyes + turn * new Vector3(i == 0 ? -0.24f : 0.24f, -0.24f, 0.5f); // low in view, ready
        }
        if (arms != null)
        {
            var body = Quaternion.Euler(0f, heading + yaw, 0f);
            arms.Pose(eyes, body, at[0], at[1], turn);
            // Kneeling on the deck: the hips over the heels, the knees forward on the boards.
            var deck = transform.position;
            var hips = deck + body * new Vector3(0f, 0.3f, -0.2f) + Vector3.up * Mathf.Clamp(dip, -0.2f, 0.05f);
            arms.Stand(eyes, body, hips, deck + body * new Vector3(-0.13f, 0.06f, -0.42f), deck + body * new Vector3(0.13f, 0.06f, -0.42f), body * new Vector3(0f, -0.25f, 1f));
        }
        if (robot != null)
        {
            // (A hand pulling a crew mate out of the water reaches down to them.)
            Vector3? Hand(int i) => Holding[i] != null ? at[i] : Pulling != null && held[i] ? Pulling.Eyes + Vector3.up * 0.15f : (Vector3?)null;
            robot.Pose(eyes, heading + Body, 0f, RobotBody.EyeHeight - eyeHeight + lowered, false, pitch, Hand(0), Hand(1), null, Pose, OnEdge);
        }
    }
}

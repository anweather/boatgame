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
public partial class Sailor : MonoBehaviour, ICrew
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

    readonly ScriptedIntent scripted = new();
    public ScriptedIntent Scripted => scripted;
    IIntentSource devices;

    public void TestTake(Grip? grip, Vector2 move) => scripted.TakeHold(grip, move);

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

    float dip, dipSpeed, joltedAt, struckSeen, steadyEyes;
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
        Flying = false;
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

    public FreePose FreeArms { get; private set; }
    FreePose? testFree;

    public void TestFree(FreePose? pose) => testFree = pose;

    public bool AimsAtSomething => TieAt.HasValue || LookingAt != null || CouldHelp != null || LooseAt.HasValue || CouldBoard != null;

    Vector3? FreeHand(int i, Vector3 eyes, Quaternion body) => robot != null ? FreeHands.Hand(FreeArms, i, robot.Shoulder(i, eyes, body), body, robot.ArmLength(i) * 0.95f) : null;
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

    public bool Flying { get; private set; }

    public void Fly(bool on)
    {
        if (on == Flying) return;
        Flying = on;
        if (on && boat != null) Leave(Vector3.up, 0.3f);
        HangingOn = null;
        Diving = false;
        Climb = 0f;
        Under = 0f;
        Swimming = false;
        StandUp();
        InAir = true;
        rise = 0f;
        fly = Vector3.zero;
        Debug.Log(on ? "FLY on, from " + at.ToString("F1") : "FLY off, dropping from " + at.ToString("F1"));
    }

    void FlyAbout(Vector2 move, bool up, bool down)
    {
        float dt = GameClock.StepAtMost(0.05f);
        if (boat != null) Leave(Vector3.up, 0.3f);
        at = Flight.Step(at, yaw, pitch, move, up, down, Running, dt);
        moving = Mathf.Lerp(moving, Mathf.Clamp01(move.magnitude), 1f - Mathf.Exp(-dt / 0.25f));
        LookingAt = null;
        CouldHelp = Pulling = null;
        CouldBoard = null;
        Swimming = false;
        InAir = true;
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
    }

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
    public static float Floor(BoatDesign d) => d.awash ? 0.02f : d.deckBelow > 0f ? -d.deckBelow : -d.depth * 0.7f;

    void Update()
    {
        using var cost = Cost.Of("Sailor.Update");
        if (view == null) return;
        devices ??= new DeviceIntent(this);
        var intent = scripted.Take(devices.Read());
        if (intent.take.HasValue && Holding[0] == null && boat != null)
        {
            var want = boat.Handles.Find(h => h.grip == intent.take.Value && h.HeldBy == null);
            if (want != null) Grab(0, want);
        }
        intent = scripted.Hands(intent, Holding[0] != null);
        if (intent.lookAtSet)
        {
            var d = intent.lookAt - view.transform.position;
            float heading = boat != null ? Heading(boat) : 0f;
            yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg - heading;
            pitch = -Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg;
        }
        intent = MenuGate.Gate(intent, PauseMenu.Open);
        var move = Vector2.ClampMagnitude(intent.move, 1f);
        var look = intent.look;
        bool[] hand = { intent.left, intent.right };
        FreeArms = FreeHands.Open(testFree ?? FreeHands.From(intent.right, intent.up), Holding[0] == null && Holding[1] == null && Carrying == 0 && !Digging && HangingOn == null && Pulling == null && !Swimming, AimsAtSomething);
        bool jump = intent.jump, rest = intent.rest;
        Moving = move;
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
            hand = new[] { false, false };
        }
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
        if (Flying)
        {
            FlyAbout(move, intent.jumpHeld, intent.restHeld);
            return;
        }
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
        if (GustThrows()) return;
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

        if (jump && !HasTiller && System.Array.TrueForAll(Holding, h => h == null || h.carried))
        {
            var way = Quaternion.Euler(0f, yaw, 0f) * (move.sqrMagnitude > 0.01f ? new Vector3(move.x, 0f, move.y) : Vector3.forward);
            var probe = feet + way.normalized * 0.7f;
            if ((Within(boat.design, probe) - new Vector3(probe.x, Floor(boat.design), probe.z)).sqrMagnitude > 0.04f)
            {
                var over = boat.transform.TransformDirection(way);
                if (Ahead(transform.position, over, boat, true, out var to, out _) != Beyond.Water) JumpOff(way, to);
                else if (DeepEnoughToDive(transform.position, over)) Leap(way, true);
                else JumpOff(way, Bottom(transform.position, over));
            }
        }
    }

    public void TestJump() => scripted.jump = true;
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
        scripted.Haul(haul);
    }

    public void TestLookAndHold(System.Func<Vector3?> where) => scripted.LookAt(where, true);

    public void TestLook(System.Func<Vector3?> where) => scripted.LookAt(where, false);

    public void TestClose(bool closed) => scripted.Close(closed);

    public void TestHands(bool left, bool right) => scripted.HandsClosed(left, right);

    public void TestMove(Vector2 move) => scripted.move = move;

    float? testDepth;

    public void TestDepth(float? under)
    {
        testDepth = under;
        if (under != null && Sea.Instance != null) floatAt = Sea.Instance.HeightAt(at);
    }

    public void TestRun(bool on) => scripted.run = on;

    public void TestHaul() => scripted.Haul(true);

    public System.Text.StringBuilder TestTrail;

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

    Vector3 LeanedAhead()
    {
        if (robot == null) return Vector3.zero;
        var by = robot.HeadLeanedBy;
        by.y = 0f;
        return by;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("Sailor.LateUpdate");
        if (view == null) return;
        PlaceEyesAndBody();
        PlaceDrawnView();
    }

    public bool ThirdPersonNow => Settings.ThirdPerson;
    public Vector3 DrawnFrom { get; private set; }
    public float DrawnBack => drawnBack;
    float drawnBack;
    const float ViewRound = 0.12f;

    void PlaceDrawnView()
    {
        bool third = ThirdPersonNow;
        if (robot != null) robot.ShowsHead(third);
        var eye = view.transform;
        var eyes = eye.position;
        if (!third)
        {
            DrawnFrom = eyes;
            drawnBack = 0f;
            return;
        }
        float over = ThirdPerson.Allowed(ThirdPerson.Over, OpenTo(eyes, Vector3.up, ThirdPerson.Over + ThirdPerson.Room));
        var pivot = eyes + Vector3.up * over;
        var behind = ThirdPerson.Behind(eye.rotation);
        float open = OpenTo(pivot, behind, ThirdPerson.Back + ThirdPerson.Room);
        var village = Village.Instance;
        if (village != null)
            foreach (var h in village.Huts)
                if (HutPlan.Inside(h, eyes)) open = Mathf.Min(open, ThirdPerson.InRoom(pivot, behind, open, h.middle, h.r - ThirdPerson.Room, h.middle.y + h.wall) + ThirdPerson.Room);
        drawnBack = ThirdPerson.Eased(drawnBack, ThirdPerson.Allowed(ThirdPerson.Back, open), GameClock.FrameTookSeconds);
        var at = pivot + behind * drawnBack;
        var sea = Sea.Instance;
        DrawnFrom = sea != null ? ThirdPerson.OverTheSea(at, sea.HeightAt(at)) : at;
    }

    float OpenTo(Vector3 from, Vector3 way, float most)
    {
        float open = most;
        int n = Physics.SphereCastNonAlloc(from, ViewRound, way, hits, most, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
            if (hits[i].distance > 0f) open = Mathf.Min(open, hits[i].distance);
        if (GameClock.Time - boatsFound > 2f || GameClock.Time < boatsFound)
        {
            boatsFound = GameClock.Time;
            boatsNear = FindObjectsByType<Boat>(FindObjectsSortMode.InstanceID);
        }
        foreach (var b in boatsNear)
            if (b != null && (b.transform.position - from).sqrMagnitude < (most + 30f) * (most + 30f))
                open = Mathf.Min(open, b.SailCut(from, from + way * most) * most);
        return open;
    }

    Boat[] boatsNear = System.Array.Empty<Boat>();
    float boatsFound = -100f;

    void PlaceEyesAndBody()
    {
        float up = boat != null ? eyeHeight : standHeight, settles = 1f - Mathf.Exp(-GameClock.StepAtMost(0.05f) / 0.3f);
        restLowered = up - Rest.Eyes(Pose, boat != null, up);
        lowered = Mathf.Lerp(lowered, restLowered + (boat != null ? lean : 0f), settles);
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
            CarryNow(head, facing);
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
                for (int i = 0; i < 2; i++) hand[i] = Digging ? sandAt[i] : HeldOn(i, head, turned) ?? head + facing * new Vector3(i == 0 ? -0.24f : 0.24f, -0.3f, 0.45f);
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
                Vector3? Grip(int i) => Digging ? sandAt[i] : HangingOn != null && held[i]
                    ? HangingOn.transform.TransformPoint(HangAt) + turned * new Vector3(i == 0 ? -0.2f : 0.2f, 0.03f, 0f)
                    : Swimming ? null : HeldOn(i, head, turned) ?? FreeHand(i, head, Quaternion.Euler(0f, Body, 0f));
                // (Hanging on, its own body is kept back and low, out of its own eyes: only the arms come up into the view.)
                // (Swimming too: leaning into its stroke, its shoulders would come up through the view.)
                var from = HangingOn != null ? head - turned * new Vector3(0f, 0.22f, 0.45f) : Swimming && !Diving ? head - turned * new Vector3(0f, 0.3f, 0.5f) : head;
                robot.Deck = null;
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
        var eyes = transform.position + Vector3.up * (eyeHeight - lowered + Mathf.Clamp(dip, -0.35f, 0.1f)) + boat.transform.TransformVector(headBack) + Swayed();
        bool seated = Rest.Seated(Pose);
        steadyEyes = seated ? Rest.Steady(steadyEyes, eyes.y, GameClock.FrameTookSeconds) : eyes.y;
        eyes.y = steadyEyes;
        // The view takes a share of the boat's heel and pitch (all of it would turn the stomach; none
        // and the boat seems to roll under a head that floats), and opens a little with speed.
        var tilt = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, boat.transform.up), seated ? Rest.TiltShare(rideShare, GameClock.Multiplier) : rideShare);
        var turn = tilt * Quaternion.Euler(pitch, heading + yaw, 0f);
        view.transform.SetPositionAndRotation(eyes + LeanedAhead(), turn);
        var going = root.Body.linearVelocity; going.y = 0f;
        view.fieldOfView = Mathf.Lerp(view.fieldOfView, restFov + Mathf.Clamp(going.magnitude - 3f, 0f, 9f) * widenBy, 1f - Mathf.Exp(-dt / 0.6f));

        // The hands: on what they hold, or resting in front; a carried thing goes low in front, dipping
        // into the bilge as you bail. The arms follow them.
        var at = new Vector3[2];
        var body = Quaternion.Euler(0f, heading + yaw, 0f);
        CarryNow(eyes, turn);
        var loose = new bool[2];
        for (int i = 0; i < 2; i++)
        {
            var h = Holding[i];
            if (h != null && h.carried)
            {
                float dip = boat.BailDip(Bailing);
                var carry = ShoulderOf(eyes, body, i) + body * new Vector3(i == 0 ? 0.06f : -0.06f, -Grips.CarryBelow - dip - Grips.CarryOver, Grips.CarryAhead);
                h.transform.position = carry;
                at[i] = carry + Vector3.up * Grips.CarryOver;
            }
            else if (h != null) at[i] = h.HandAt(ShoulderOf(eyes, body, i), ArmReach(i));
            else if (HeldOn(i, eyes, body) is Vector3 on)
            {
                at[i] = on;
                loose[i] = true;
            }
            else at[i] = eyes + turn * new Vector3(i == 0 ? -0.24f : 0.24f, -0.24f, 0.5f); // low in view, ready
        }
        if (arms != null)
        {
            arms.Pose(eyes, body, at[0], at[1], turn);
            // Kneeling on the deck: the hips over the heels, the knees forward on the boards.
            var deck = transform.position;
            var hips = deck + body * new Vector3(0f, 0.3f, -0.2f) + Vector3.up * Mathf.Clamp(dip, -0.2f, 0.05f);
            arms.Stand(eyes, body, hips, deck + body * new Vector3(-0.13f, 0.06f, -0.42f), deck + body * new Vector3(0.13f, 0.06f, -0.42f), body * new Vector3(0f, -0.25f, 1f));
        }
        if (robot != null)
        {
            // (A hand pulling a crew mate out of the water reaches down to them.)
            Vector3? Hand(int i) => Holding[i] != null || loose[i] ? at[i] : Pulling != null && held[i] ? Pulling.Eyes + Vector3.up * 0.15f : FreeHand(i, eyes, Quaternion.Euler(0f, heading + Body, 0f));
            robot.Deck = boat;
            robot.DeckFloor = Floor(boat.design);
            robot.Pose(eyes, heading + Body, 0f, RobotBody.EyeHeight - eyeHeight + lowered, false, pitch, Hand(0), Hand(1), null, Pose, OnEdge);
        }
    }
}

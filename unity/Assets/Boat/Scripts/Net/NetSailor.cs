using Unity.Netcode;
using UnityEngine;

// A player, shared (D1, D7): each machine runs its own player's sailor (Sailor) and tells the others
// where it is and what it is doing; on every other machine it is a body to see (Arms) and, on the
// host, one of a boat's crew (ICrew: its hand on the tiller, its oars, its bucket), so the host's boat
// answers to it.
//
// Where a sailor is goes by the boat it is on: its place on the deck, not in the world. The boat
// moves under everyone the same (NetBoat), so a crew mate on a pitching deck stands still on it on
// every machine, with nothing to jitter. Off a boat (ashore, swimming) it is a place in the world.
public class NetSailor : NetworkBehaviour, IMate
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    const NetworkVariableWritePermission Mine = NetworkVariableWritePermission.Owner;
    readonly NetworkVariable<NetworkBehaviourReference> aboard = new(default, NetworkVariableReadPermission.Everyone, Mine);
    readonly NetworkVariable<Vector3> place = new(default, NetworkVariableReadPermission.Everyone, Mine);
    readonly NetworkVariable<Vector4> look = new(default, NetworkVariableReadPermission.Everyone, Mine);
    readonly NetworkVariable<Vector4> work = new(default, NetworkVariableReadPermission.Everyone, Mine);
    readonly NetworkVariable<bool> chartUp = new(false, NetworkVariableReadPermission.Everyone, Mine);
    Transform chartShown;
    readonly NetworkVariable<int> hands = new(0, NetworkVariableReadPermission.Everyone, Mine);
    readonly NetworkVariable<Vector2> rest = new(default, NetworkVariableReadPermission.Everyone, Mine);
    readonly NetworkVariable<Vector4> voyage = new(default, NetworkVariableReadPermission.Everyone, Mine);
    readonly NetworkVariable<Vector4> wing = new(default, NetworkVariableReadPermission.Everyone, Mine);
    readonly NetworkVariable<Vector2> climb = new(default, NetworkVariableReadPermission.Everyone, Mine);
    readonly NetworkVariable<Vector4> sandHands = new(default, NetworkVariableReadPermission.Everyone, Mine);
    readonly NetworkVariable<int> sandShut = new(0, NetworkVariableReadPermission.Everyone, Mine);
    public readonly SandHands Sand = new();
    public bool Digging => (sandShut.Value & 1) != 0;
    readonly Vector2[] sandOffsets = new Vector2[2], sandFlat = new Vector2[2];
    readonly Vector3[] sandAt = new Vector3[2];
    readonly Vector3[] shownHands = new Vector3[2], shownFeet = new Vector3[2];
    readonly bool[] sandClosed = new bool[2];
    static readonly System.Collections.Generic.List<SandPatchPlan.Stamp> sandStamps = new();
    readonly NetworkVariable<NetworkBehaviourReference> shoving = new(default, NetworkVariableReadPermission.Everyone, Mine);
    readonly NetworkVariable<bool> heaves = new(default, NetworkVariableReadPermission.Everyone, Mine);
    readonly NetworkVariable<Vector3> shoveForce = new(default, NetworkVariableReadPermission.Everyone, Mine);
    readonly NetworkVariable<Vector3> shoveAt = new(default, NetworkVariableReadPermission.Everyone, Mine);

    readonly NetworkVariable<Unity.Collections.FixedString64Bytes> signIn = new(default, NetworkVariableReadPermission.Everyone, Mine);
    readonly NetworkVariable<int> lasting = new(0, NetworkVariableReadPermission.Everyone, Mine);
    readonly NetworkVariable<Vector4> touch = new(default, NetworkVariableReadPermission.Everyone, Mine);
    readonly NetworkVariable<Vector2> touchKey = new(default, NetworkVariableReadPermission.Everyone, Mine);
    float touchHeard = float.NegativeInfinity, touchHeardKey;
    public Vector3 ReachShown { get; private set; }
    public float ReachShownAt { get; private set; } = float.NegativeInfinity;
    bool touchSeen;

    readonly NetworkVariable<int> wears = new(-1);
    const string LooksKept = "crew.looks";
    int shownAs = -1;

    public int Look => wears.Value >= 0 ? wears.Value : (int)OwnerClientId;

    public int LastingNumber => lasting.Value;

    public string SignInId => signIn.Value.ToString();
    public bool Horn => (hands.Value & 0x40000) != 0;
    public Transform VoiceAnchor
    {
        get
        {
            if (mouth == null)
            {
                mouth = new GameObject("Mouth of player " + OwnerClientId).transform;
                mouth.position = Eyes;
            }
            return mouth;
        }
    }
    Transform mouth;

    public static readonly System.Collections.Generic.List<NetSailor> All = new();
    public int State => UnityEngine.Mathf.RoundToInt(look.Value.w);

    public bool InWater => SailorStates.InWater(State);

    public bool Flying => State == SailorStates.Flying;
    public Vector4? Wing => State == SailorStates.UnderAWing ? wing.Value : null;

    public void PullAboard(Boat boat, Vector3 deckPlace)
    {
        if (boat != null && boat.TryGetComponent(out NetBoat net) && net.IsSpawned) PulledAboardRpc(net, deckPlace);
    }

    public float BodyYawSeen { get; private set; }

    public void HelpUp() => HelpedUpRpc();

    public void Struck(Vector3 stagger, float blow) => StruckRpc(stagger, blow);

    [Rpc(SendTo.Owner)]
    void StruckRpc(Vector3 stagger, float blow, RpcParams rpc = default)
    {
        if (Sailor.Mine != null) Sailor.Mine.TakeBlow(stagger, blow, (int)rpc.Receive.SenderClientId, Who);
    }

    [Rpc(SendTo.Owner)]
    void HelpedUpRpc()
    {
        if (Sailor.Mine != null) Sailor.Mine.HeardHelp();
    }

    [Rpc(SendTo.Owner)]
    void PulledAboardRpc(NetworkBehaviourReference onto, Vector3 deckPlace)
    {
        if (onto.TryGet(out NetBoat net) && Sailor.Mine != null) Sailor.Mine.PulledAboard(net.Boat, net.Boat.transform.TransformPoint(deckPlace));
    }

    Arms body;
    RobotBody robot;
    Vector3 was;
    Boat crewOf;
    Vector3 shown;
    float shownYaw;
    NetworkBehaviourReference shownOn;
    bool placed;
    float shownLow, shownBack;
    Vector3 ridesOn, ridesWithin;
    bool rides;

    public bool HasTiller => (hands.Value & 0x10000) != 0;
    public float Steer => work.Value.x;
    public float Throttle => work.Value.y;
    public float OarPort => work.Value.z;
    public float OarStarboard => work.Value.w;
    public bool Bailing => (hands.Value & 0x20000) != 0;
    public int Carrying => (hands.Value & 0x200000) != 0 ? 1 : (hands.Value & 0x400000) != 0 ? 2 : 0;
    public float LookYaw => look.Value.x;
    public float Anchoring => (hands.Value & 0x80000) != 0 ? 1f : (hands.Value & 0x100000) != 0 ? -1f : 0f;
    public Rest.Pose Pose => Rest.PoseOf(Mathf.RoundToInt(rest.Value.x));
    public Vector4 VoyageTold => voyage.Value;
    public int RestCode => Mathf.RoundToInt(rest.Value.x);
    public bool OnEdge => Rest.EdgeOf(Mathf.RoundToInt(rest.Value.x));
    public float High => Rest.High(Pose);

    public bool Seated => Rest.Seated(Pose);

    public bool AtTheOars => HoldsAnOar(0) && HoldsAnOar(1);

    bool HoldsAnOar(int hand)
    {
        var b = On;
        int index = (hands.Value >> (hand * 8) & 0xFF) - 1;
        return b != null && index >= 0 && index < b.Handles.Count && b.Handles[index].grip == Grip.Oar;
    }

    public string Key => LastingNumber != 0 ? CrewKeys.OfPlayer(LastingNumber) : CrewKeys.Of(0, SignInId, OwnerClientId);

    public string CrewId => Key;

    public bool IsCrewPlace(string saved) => CrewKeys.Is(saved, LastingNumber, SignInId, OwnerClientId);

    Boat On => aboard.Value.TryGet(out NetBoat b) ? b.Boat : null;

    public Boat Aboard => SailorStates.OffEveryBoat(State) ? null : On;

    public Vector3 Where => IsOwner && Sailor.Mine != null ? Sailor.Mine.transform.position : Seen;
    public Boat OnBoat => On;

    public int Who => (int)OwnerClientId;
    public bool HandRaised => FreeHands.FromBits(hands.Value).Raised;
    public bool HandHeldOut => FreeHands.FromBits(hands.Value).Has(FreePose.Ahead);
    public bool BothHeldOut => FreeHands.FromBits(hands.Value).BothAre(FreePose.Ahead);

    public int PurseHand => FreeHands.PurseIn(hands.Value);

    public int BowlHand => FreeHands.BowlIn(hands.Value);

    public Vector3 Palm(int hand, out Vector3 facing)
    {
        if (robot != null) return robot.PalmAt(hand, out facing);
        facing = Vector3.up;
        return Eyes;
    }

    public bool Hips(out Vector3 at, out Quaternion facing)
    {
        at = robot != null ? robot.HipsAt : Eyes;
        facing = robot != null ? Quaternion.Euler(0f, robot.transform.eulerAngles.y, 0f) : Quaternion.identity;
        return robot != null && !InWater;
    }

    public Transform Deck => On != null ? On.transform : null;

    public RobotBody Robot => robot;

    public Handle HandleIn(int i)
    {
        int index = (hands.Value >> (i * 8) & 0xFF) - 1;
        return On != null && index >= 0 && index < On.Handles.Count ? On.Handles[index] : null;
    }
    public Vector3 Place => place.Value;
    public Vector3 Feet => On == null ? place.Value : Eyes - Vector3.up * 1.6f;

    public void PutBack(Boat aboard, Vector3 at, float yaw)
    {
        NetworkBehaviourReference onto = aboard != null && aboard.TryGetComponent(out NetBoat net) && net.IsSpawned ? net : default;
        PutBackRpc(onto, aboard != null, at, yaw);
    }

    public void SharePrint(Vector3 at, Vector3 forward, bool left) => PrintRpc(at, forward, left);

    public void AskOwnRaft(Vector3 feet, Vector2 facing) => OwnRaftRpc(feet, facing);

    [Rpc(SendTo.Server)]
    void OwnRaftRpc(Vector3 feet, Vector2 facing)
    {
        var own = OwnRafts.Instance;
        if (own == null) return;
        var raft = own.Give(Key, feet, facing);
        if (raft != null && raft.TryGetComponent(out NetBoat net)) OwnRaftGivenRpc(net);
    }

    [Rpc(SendTo.Owner)]
    void OwnRaftGivenRpc(NetworkBehaviourReference raft)
    {
        if (raft.TryGet(out NetBoat net) && Sailor.Mine != null) Sailor.Mine.Board(net.Boat);
        Debug.Log("NET OWN RAFT given: " + (net != null ? net.name : "none"));
    }

    [Rpc(SendTo.NotOwner)]
    void PrintRpc(Vector3 at, Vector3 forward, bool left)
    {
        if (Footprints.Instance != null) Footprints.Instance.Remote((int)OwnerClientId, at, forward, left);
    }

    int putAshore;

    [Rpc(SendTo.Owner)]
    void PutBackRpc(NetworkBehaviourReference onto, bool aboard, Vector3 at, float yaw)
    {
        var s = Sailor.Mine;
        if (s == null) return;
        WingHeld.Mine = null;
        if (aboard && onto.TryGet(out NetBoat net))
        {
            putAshore++;
            s.Strand(net.Boat.transform.position, yaw);
            s.Board(net.Boat, net.Boat.transform.TransformPoint(at));
        }
        else
        {
            int put = ++putAshore;
            s.Strand(at, yaw);
            StartCoroutine(HeldAshore.Until(at, yaw, "NET PUT BACK", CrewToCome.LandWaitedFor, () => put == putAshore));
        }
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "NET PUT BACK {0} at ({1:0.00},{2:0.00},{3:0.00})", aboard ? "aboard" : "ashore", at.x, at.y, at.z));
    }

    public Vector3 Eyes { get; private set; }
    public bool Placed => IsOwner || placed;
    public Vector3 Seen { get; private set; }
    public string BoatName => On != null ? On.design.name : Flying ? "(flying)" : InWater ? "(swimming)" : "(ashore)";

    public override void OnNetworkSpawn()
    {
        All.Add(this);
        Crews.Shared.Add(this);
        if (!IsOwner)
        {
            aboard.OnValueChanged += Mustered;
            look.OnValueChanged += Mustered;
            place.OnValueChanged += Mustered;
        }
        if (IsOwner)
        {
            var me = Sailor.Mine;
            if (!IsServer && me != null && me.boat != null)
                me.Board(me.boat, me.boat.transform.TransformPoint(me.Feet + new Vector3(0.55f * (OwnerClientId % 2 == 0 ? -1f : 1f), 0f, 1.1f + 0.5f * (OwnerClientId / 2))));
            var cast = Castaway.Instance;
            if (!IsServer && me != null && me.boat == null && cast != null && cast.Begun && !cast.Done)
                me.Strand(cast.Camp + Quaternion.Euler(0f, me.Yaw, 0f) * Vector3.right * (1.3f * OwnerClientId), me.Yaw);
            return;
        }
        shownAs = Look;
        robot = RobotBody.Make("Crew mate " + OwnerClientId, false, shownAs);
        if (robot != null) robot.Voice = () => VoiceAnchor.childCount > 0 && VoiceAnchor.GetComponentInChildren<VoiceMeter>() is { Speaking: true } heard ? heard.Quick : 0f;
        if (robot != null) return;
        var go = new GameObject("Crew mate " + OwnerClientId);
        go.SetActive(false);
        body = go.AddComponent<Arms>();
        var mine = Sailor.Mine != null ? Sailor.Mine : FindFirstObjectByType<Sailor>();
        if (mine != null)
        {
            body.skin = mine.handMaterial;
            body.sleeve = mine.sleeveMaterial;
        }
        body.wholeHead = true;
        go.SetActive(true);
    }

    public override void OnNetworkDespawn()
    {
        All.Remove(this);
        Crews.Shared.Remove(this);
        aboard.OnValueChanged -= Mustered;
        look.OnValueChanged -= Mustered;
        place.OnValueChanged -= Mustered;
        if (crewOf != null) crewOf.Crew.Remove(this);
        crewOf = null;
        if (body != null) Destroy(body.gameObject);
        if (robot != null) Destroy(robot.gameObject);
        if (mouth != null) Destroy(mouth.gameObject);
        if (chartShown != null) Destroy(chartShown.gameObject);
    }

    void Update()
    {
        using var cost = Cost.Of("NetSailor.Update");
        if (!IsSpawned) return;
        if (IsServer && wears.Value < 0 && LastingNumber != 0) wears.Value = LookKept();
        if (shownAs != Look && (wears.Value >= 0 || shownAs < 0)) Dress();
        if (IsOwner)
        {
            Tell();
            if (Sailor.Mine != null && chartUp.Value != Sailor.Mine.ChartUp) chartUp.Value = Sailor.Mine.ChartUp;
            return;
        }
        ShowChart();
        Muster();
        if (shoving.Value.TryGet(out NetBoat pushed) && pushed.Boat != null && !pushed.Boat.remote)
        {
            if (heaves.Value) pushed.Boat.OnSand.Take(this, new Vector2(shoveForce.Value.x, shoveForce.Value.z));
            else pushed.Boat.Afloat.Shove(this, shoveForce.Value, pushed.Boat.transform.TransformPoint(shoveAt.Value));
        }
    }

    int LookKept()
    {
        var looksKept = CrewLooks.Read(GameFolder.GetString(LooksKept, ""));
        var worn = new System.Collections.Generic.List<int>();
        foreach (var o in All)
            if (o != null && o != this && o.IsSpawned) worn.Add(o.Look);
        int look = looksKept.Of(Key, worn);
        GameFolder.SetString(LooksKept, looksKept.Text());
        GameFolder.SaveSettings();
        Debug.Log($"NET LOOK {Key} wears {look}");
        return look;
    }

    void Dress()
    {
        shownAs = Look;
        if (IsOwner)
        {
            if (Sailor.Mine != null) Sailor.Mine.BodyIs(shownAs);
            else shownAs = -1;
            return;
        }
        if (robot == null) return;
        var was = robot;
        robot = RobotBody.Make("Crew mate " + OwnerClientId, false, shownAs);
        robot.Voice = was.Voice;
        robot.gameObject.SetActive(was.gameObject.activeSelf);
        Destroy(was.gameObject);
    }

    public bool ChartUp => chartUp.Value;

    void ShowChart()
    {
        bool up = chartUp.Value && ChartSheet.Instance != null && ChartSheet.Instance.Material != null;
        if (up && chartShown == null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = "Chart held by " + name;
            Destroy(go.GetComponent<Collider>());
            go.transform.localScale = new Vector3(ChartSheet.Wide, ChartSheet.High, 1f);
            go.GetComponent<MeshRenderer>().sharedMaterial = ChartSheet.Instance.Material;
            chartShown = go.transform;
        }
        if (chartShown == null) return;
        chartShown.gameObject.SetActive(up);
        if (!up) return;
        var way = Quaternion.Euler(0f, LookYaw, 0f);
        chartShown.SetPositionAndRotation(Eyes + way * new Vector3(0f, -0.22f, 0.42f), way * Quaternion.Euler(25f, 180f, 0f));
    }

    void Muster()
    {
        var on = SailorStates.OffEveryBoat(State) ? null : On;
        if (on == crewOf) return;
        if (crewOf != null) crewOf.Crew.Remove(this);
        crewOf = on;
        if (crewOf != null) crewOf.Crew.Add(this);
    }

    void Mustered<T>(T was, T now) => Muster();

    void Tell()
    {
        var s = Sailor.Mine;
        if (s == null || !s.isActiveAndEnabled) return;
        var boat = s.boat;
        var by = boat != null ? boat : s.HangingOn;
        NetworkBehaviourReference on = by != null && by.TryGetComponent(out NetBoat net) && net.IsSpawned ? net : default;
        if (!on.Equals(aboard.Value)) aboard.Value = on;
        var at = boat != null ? s.Feet : s.HangingOn != null ? s.HangAt : s.transform.position;
        if ((at - place.Value).sqrMagnitude > 1e-6f) place.Value = at;
        var l = new Vector4(s.Yaw, s.Pitch, s.Under, SailorStates.Of(s.Flying, s.Diving, s.HangingOn != null, s.Swimming));
        if (WingHeld.Aloft) l.w = SailorStates.UnderAWing;
        if ((l - look.Value).sqrMagnitude > 1e-4f) look.Value = l;
        if (WingHeld.Aloft && (WingHeld.Mine.Told - wing.Value).sqrMagnitude > 1e-6f) wing.Value = WingHeld.Mine.Told;
        var w = new Vector4(s.Steer, s.Throttle, s.OarPort, s.OarStarboard);
        if ((w - work.Value).sqrMagnitude > 1e-6f) work.Value = w;
        NetworkBehaviourReference pushing = s.Shoving != null && s.Shoving.TryGetComponent(out NetBoat shoved) && shoved.IsSpawned ? shoved : default;
        if (!pushing.Equals(shoving.Value)) shoving.Value = pushing;
        if (heaves.Value != s.Heaving) heaves.Value = s.Heaving;
        if (s.Shoving != null)
        {
            if ((s.ShoveForce - shoveForce.Value).sqrMagnitude > (s.Heaving ? 0.01f : 1f)) shoveForce.Value = s.ShoveForce;
            var local = s.Shoving.transform.InverseTransformPoint(s.ShoveAt);
            if ((local - shoveAt.Value).sqrMagnitude > 0.01f) shoveAt.Value = local;
        }
        var c = boat != null && s.OnALadder ? new Vector2(s.Climbing + 1, s.ClimbedTo) : Vector2.zero;
        if ((c - climb.Value).sqrMagnitude > 1e-6f) climb.Value = c;
        var r = new Vector2(SittingTogether.Code(Rest.Code(s.Pose, s.OnEdge)), s.BodyYaw);
        if ((r - rest.Value).sqrMagnitude > 1e-4f) rest.Value = r;
        if (SittingTogether.On)
        {
            var v = SittingTogether.Voyage.Packed();
            if ((v - voyage.Value).sqrMagnitude > 1e-4f) voyage.Value = v;
        }
        int h = 0;
        for (int i = 0; i < 2; i++)
        {
            int index = boat != null && s.Holding[i] != null ? boat.Handles.IndexOf(s.Holding[i]) : -1;
            h |= (index + 1 & 0xFF) << (i * 8);
        }
        if (s.HasTiller) h |= 0x10000;
        if (s.Bailing) h |= 0x20000;
        if (s.Horn) h |= 0x40000;
        if (s.Anchoring > 0.3f) h |= 0x80000;
        if (s.Anchoring < -0.3f) h |= 0x100000;
        if (s.Carrying == 1) h |= 0x200000;
        if (s.Carrying == 2) h |= 0x400000;
        h |= FreeHands.Bits(s.FreeArms) | FreeHands.PurseBits(s.PurseHand) | FreeHands.BowlBits(s.BowlHand);
        if (lasting.Value == 0) lasting.Value = Settings.PlayerNumber;
        if (signIn.Value.IsEmpty && Unity.Services.Core.UnityServices.State == Unity.Services.Core.ServicesInitializationState.Initialized
            && Unity.Services.Authentication.AuthenticationService.Instance.IsSignedIn)
            signIn.Value = Unity.Services.Authentication.AuthenticationService.Instance.PlayerId;
        if (h != hands.Value) hands.Value = h;
        if (s.TouchPoint is { } reach && touchKey.Value.x != s.Touches)
        {
            touch.Value = new Vector4(reach.x, reach.y, reach.z, s.TouchHand);
            touchKey.Value = new Vector2(s.Touches, s.TouchFor);
        }
        var sh = s.Digging ? new Vector4(s.SandOffset(0).x, s.SandOffset(0).y, s.SandOffset(1).x, s.SandOffset(1).y) : Vector4.zero;
        if ((sh - sandHands.Value).sqrMagnitude > 1e-6f) sandHands.Value = sh;
        int shut = s.Digging ? 1 | (s.SandShut(0) ? 2 : 0) | (s.SandShut(1) ? 4 : 0) : 0;
        if (shut != sandShut.Value) sandShut.Value = shut;
        var cam = Camera.main;
        if (cam != null) Eyes = cam.transform.position;
    }

    float steadyEyes;

    void DigAtSand(Vector3 feet, Quaternion body)
    {
        var v = sandHands.Value;
        sandOffsets[0] = new Vector2(v.x, v.y);
        sandOffsets[1] = new Vector2(v.z, v.w);
        sandClosed[0] = (sandShut.Value & 2) != 0;
        sandClosed[1] = (sandShut.Value & 4) != 0;
        Sailor.PlaceSandHands(feet, body, sandOffsets, sandAt, sandFlat);
        var patch = SandPatch.Instance;
        if (patch == null || !patch.Live) return;
        Sand.Step(sandFlat, sandClosed, GameClock.Step, patch.Corner, sandStamps);
        foreach (var s in sandStamps) patch.Touch(s);
        sandStamps.Clear();
    }

    Vector3? Rides(bool ashore)
    {
        if (!ashore || Shared.Rides?.Invoke(place.Value) is not { } now)
        {
            rides = false;
            return null;
        }
        if (rides) was += now.on - ridesOn;
        ridesWithin = rides ? Vector3.Lerp(ridesWithin, now.within, 1f - Mathf.Exp(-GameClock.Step / 0.07f)) : now.within;
        (rides, ridesOn) = (true, now.on);
        return now.on + ridesWithin;
    }

    Vector3 AfterItsGrips(Vector3 eyes, Quaternion bodyTurn)
    {
        var most = Vector3.zero;
        for (int i = 0; i < 2; i++)
        {
            var h = HandleIn(i);
            if (h == null || h.carried) continue;
            float reach = robot.ArmLength(i) * 0.95f;
            var shoulder = robot.Shoulder(i, eyes, bodyTurn);
            var after = Grips.Followed(shoulder, h.HandAt(shoulder, reach), reach);
            if (after.sqrMagnitude > most.sqrMagnitude) most = after;
        }
        return most;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("NetSailor.LateUpdate");
        if (!IsSpawned || IsOwner || (body == null && robot == null)) return;
        var on = On;
        float dt = GameClock.Step;
        if (!placed || !shownOn.Equals(aboard.Value))
        {
            shown = place.Value;
            shownYaw = look.Value.x;
            shownOn = aboard.Value;
            placed = true;
        }
        float k = 1f - Mathf.Exp(-dt / 0.07f);
        shown = Rides(on == null) ?? Vector3.Lerp(shown, place.Value, k);
        shownYaw = Mathf.LerpAngle(shownYaw, look.Value.x, k);

        int state = State;
        bool hangs = state == SailorStates.Hanging && on != null;
        bool flies = state == SailorStates.Flying && on == null;
        bool swims = SailorStates.InWater(state) && (on == null || hangs);
        float under = look.Value.z, pitch = look.Value.y;
        Vector3 feet = on != null ? on.transform.TransformPoint(shown) : shown;
        Seen = feet;
        float yaw = shownYaw;
        if (on != null)
        {
            var fwd = Vector3.ProjectOnPlane(on.transform.forward, Vector3.up);
            yaw += fwd.sqrMagnitude > 1e-4f ? Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg : 0f;
        }
        var turned = Quaternion.Euler(0f, yaw, 0f);
        var facing = Quaternion.Euler(pitch, yaw, 0f);
        var pose = swims || state == 3 ? Rest.Pose.Up : Pose;
        bool edge = OnEdge && pose != Rest.Pose.Up;
        float up = on != null && !ShipWalk.Walks(on.design) ? 1.0f : 1.6f, bodyYaw = pose == Rest.Pose.Lying || edge ? rest.Value.y + (yaw - shownYaw) : yaw;
        BodyYawSeen = bodyYaw;
        float leans = 0f;
        if (robot != null && on != null)
            for (int i = 0; i < 2; i++)
            {
                int index = (hands.Value >> (i * 8) & 0xFF) - 1;
                var h = index >= 0 && index < on.Handles.Count ? on.Handles[index] : null;
                if (h == null || h.carried) continue;
                var shoulder = robot.Shoulder(i, Eyes, Quaternion.Euler(0f, bodyYaw, 0f));
                float restLow = up - Rest.Eyes(pose, true, up);
                leans = Mathf.Max(leans, RobotBody.Leans(robot, shoulder.y + (shownLow - restLow), h.HandAt(shoulder, robot.ArmLength(i) * 0.95f, true).y, robot.ArmLength(i) * 0.95f));
            }
        shownLow = Mathf.Lerp(shownLow, up - Rest.Eyes(pose, on != null, up) + leans, k);
        shownBack = Mathf.Lerp(shownBack, Rest.Back(pose), k);
        var behind = Quaternion.Euler(0f, bodyYaw, 0f) * Vector3.back * shownBack;
        if (on != null) behind = on.transform.TransformVector(Quaternion.Euler(0f, bodyYaw - yaw + shownYaw, 0f) * Vector3.back * shownBack);
        var sway = Vector3.zero;
        int oars = 0;
        for (int i = 0; i < 2 && on != null; i++)
            if (HandleIn(i) is Handle held && held.grip == Grip.Oar)
            {
                sway += held.Sway();
                oars++;
            }
        var eyes = feet + Vector3.up * (up - shownLow) + behind + (oars > 0 ? sway / oars : Vector3.zero);
        steadyEyes = on != null && Rest.Seated(pose) ? Rest.Steady(steadyEyes, eyes.y, GameClock.FrameTookSeconds) : eyes.y;
        eyes.y = steadyEyes;
        Vector3 grip = feet;
        if (hangs)
        {
            float water = theSea.Here ? theSea.HeightAt(grip) : grip.y;
            var outward = grip - on.transform.position;
            outward.y = 0f;
            eyes = new Vector3(grip.x, Mathf.Max(water + 0.16f, grip.y - 0.25f), grip.z) + (outward.sqrMagnitude > 1e-4f ? outward.normalized * 0.4f : Vector3.zero);
            yaw = shownYaw;
            turned = Quaternion.Euler(0f, yaw, 0f);
            facing = Quaternion.Euler(pitch, yaw, 0f);
        }
        else if (robot != null && on != null) eyes += AfterItsGrips(eyes, Quaternion.Euler(0f, bodyYaw, 0f));
        var bent = on != null && !hangs ? BentDown.Asked(Who) : null;
        var bends = BentDown.Moves(eyes, bent);
        eyes += bends;
        Eyes = eyes;
        if (mouth != null) mouth.position = eyes;
        var things = LooseThings.Instance;
        if (things != null) things.CarryFor(this);
        Vector3? HeldLoose(int i, Vector3 shoulder, Quaternion bodyTurn) => things != null && !swims && things.HandOn((int)OwnerClientId, i, LooseGrips.From(shoulder, bodyTurn), out var at) ? Gripped(i, shoulder, bodyTurn, at) : null;
        Vector3 Gripped(int i, Vector3 shoulder, Quaternion bodyTurn, Vector3 at)
        {
            if (robot != null) robot.GraspsLoose(i, (int)OwnerClientId, LooseGrips.From(shoulder, bodyTurn), at);
            return at;
        }

        if (robot != null)
        {
            float going = dt > 1e-4f ? (shown - was).magnitude / dt : 0f;
            var before = was;
            was = shown;
            bool digging = Digging && on == null && !swims;
            if (digging) DigAtSand(feet, Quaternion.Euler(0f, bodyYaw, 0f));
            else Sand.Reset();
            if (!touchSeen || touchKey.Value.x != touchHeardKey)
            {
                touchHeard = touchSeen ? GameClock.Time : float.NegativeInfinity;
                touchHeardKey = touchKey.Value.x;
                touchSeen = true;
            }
            bool callsNow = swims && !hangs && under < 0.05f && WaterCalls.ArmUp(WaterCalls.Calling.Contains((int)OwnerClientId), theSea.Here ? theSea.HeightAt(eyes) - theSea.Level : 0f);
            Vector3? Held(int i)
            {
                if (digging) return robot.DigsAt(i, sandAt[i], Quaternion.Euler(0f, bodyYaw, 0f), sandClosed[i]);
                float since = GameClock.Time - touchHeard;
                if (i == (int)touch.Value.w && since >= 0f && since <= touchKey.Value.y)
                {
                    var reachTurn = Quaternion.Euler(0f, bodyYaw, 0f);
                    ReachShown = Sailor.Reach(i, robot.Shoulder(i, eyes, reachTurn), robot.ArmLength(i) * 0.95f, touch.Value, reachTurn, since, touchKey.Value.y);
                    ReachShownAt = GameClock.Time;
                    return ReachShown;
                }
                int index = (hands.Value >> (i * 8) & 0xFF) - 1;
                var h = on != null && index >= 0 && index < on.Handles.Count ? on.Handles[index] : null;
                if (h != null) robot.GraspsHandle(i, h, Quaternion.Euler(0f, bodyYaw, 0f) * Vector3.right);
                if (h != null && !h.carried) return robot.HandOn(i, h, robot.Shoulder(i, eyes, Quaternion.Euler(0f, bodyYaw, 0f)), false);
                if (h != null && h.HeldBy == null)
                {
                    var bodyTurn = Quaternion.Euler(0f, bodyYaw, 0f);
                    var carry = robot.Shoulder(i, eyes, bodyTurn) + bodyTurn * new Vector3(i == 0 ? 0.06f : -0.06f, -Grips.CarryBelow - on.Rowing.BailDip(Bailing) - Grips.CarryOver, Grips.CarryAhead);
                    h.transform.position = carry;
                    return carry + Vector3.up * Grips.CarryOver;
                }
                var turnedBody = Quaternion.Euler(0f, bodyYaw, 0f);
                if (PurseHand == i || BowlHand == i)
                {
                    robot.OpensPalm(i, OpenPalm.Up(pitch, turnedBody * Vector3.forward), turnedBody);
                    return OpenPalm.Wrist(i, eyes, turnedBody, pitch);
                }
                if (i == 1 && callsNow) return FreeHands.Hand(FreePose.Above, i, robot.Shoulder(i, eyes, turnedBody), turnedBody, turnedBody, robot.ArmLength(i) * 0.95f);
                if (bent is { } low) return Vector3.Lerp(robot.Shoulder(i, eyes, turnedBody) + turnedBody * new Vector3(0f, -0.3f, 0.3f), low.Hand(i), low.share);
                robot.Gestures(i, FreeHands.FromBits(hands.Value).Of(i), turnedBody, Quaternion.Euler(pitch, yaw, 0f), false);
                return HeldLoose(i, robot.Shoulder(i, eyes, turnedBody), turnedBody) ?? FreeHands.Hand(FreeHands.FromBits(hands.Value).Of(i), i, robot.Shoulder(i, eyes, turnedBody), turnedBody, Quaternion.Euler(pitch, yaw, 0f), robot.ArmLength(i) * 0.95f);
            }
            robot.Deck = hangs ? null : on;
            robot.BendsTo(bent?.share ?? 0f);
            robot.Thread(CarriedElse.Now.Wears?.Invoke((int)OwnerClientId) ?? 0f);
            if (ClimbsOn(on, pitch)) return;
            if (on != null) robot.DeckFloor = ShipWalk.Walks(on.design) ? float.NegativeInfinity : Sailor.Floor(on.design);
            if (hangs) for (int i = 0; i < 2; i++) robot.GraspsRung(i, turned * Vector3.right);
            if (hangs) robot.Pose(eyes, yaw, 0f, 0f, true, pitch, grip + turned * new Vector3(-0.2f, 0.03f, 0f), grip + turned * new Vector3(0.2f, 0.03f, 0f));
            else if (Wing is { } under_ && on == null) UnderTheWing(eyes, yaw, pitch, under_);
            else if (flies) robot.Pose(eyes, yaw, 0f, 0f, true, pitch, null, null, going > 1f ? (shown - before) / Mathf.Max(dt, 1e-4f) : turned * new Vector3(0f, -0.15f, 1f), Rest.Pose.Up, false, true);
            else if (state == 3 && going > 0.5f) robot.Pose(eyes, yaw, going, 0f, true, pitch, null, null, (shown - before) / Mathf.Max(dt, 1e-4f));
            else robot.Pose(eyes, bodyYaw, going, (on != null ? RobotBody.EyeHeight - up : 0f) + shownLow - bends.y, swims, pitch, Held(0), Held(1), null, pose, edge);
            return;
        }

        var hand = shownHands;
        hand[0] = hand[1] = Vector3.zero;
        Vector3 hips, knees;
        var foot = shownFeet;
        foot[0] = foot[1] = Vector3.zero;
        if (swims)
        {
            bool dived = under > 0.05f;
            var lie = dived ? Quaternion.Euler(Mathf.Clamp(pitch, -60f, 75f), yaw, 0f) : turned;
            float beat = Mathf.Repeat(GameClock.Time * 0.55f + OwnerClientId * 0.37f, 1f);
            Vector3 reach = new(0.07f, -0.24f, 0.62f), wide = new(0.4f, -0.44f, 0.24f), tucked = new(0.12f, -0.46f, 0.24f), across;
            if (beat < 0.35f) across = Vector3.Lerp(reach, wide, Mathf.SmoothStep(0f, 1f, beat / 0.35f));
            else if (beat < 0.6f) across = Vector3.Lerp(wide, tucked, Mathf.SmoothStep(0f, 1f, (beat - 0.35f) / 0.25f));
            else across = Vector3.Lerp(tucked, reach, Mathf.SmoothStep(0f, 1f, (beat - 0.6f) / 0.4f));
            for (int i = 0; i < 2; i++) hand[i] = eyes + lie * new Vector3(i == 0 ? -across.x : across.x, across.y, across.z);
            float drawn = beat < 0.35f ? 0f : beat < 0.6f ? Mathf.SmoothStep(0f, 1f, (beat - 0.35f) / 0.25f) : 1f - Mathf.SmoothStep(0f, 1f, (beat - 0.6f) / 0.25f);
            hips = eyes + lie * (dived ? new Vector3(0f, -0.28f, -0.62f) : new Vector3(0f, -0.62f, -0.38f));
            var back = dived ? new Vector3(0f, -0.05f, -1f) : new Vector3(0f, -0.72f, -0.7f).normalized;
            for (int i = 0; i < 2; i++) foot[i] = hips + lie * (back * Mathf.Lerp(0.86f, 0.45f, drawn) + new Vector3((i == 0 ? -1f : 1f) * Mathf.Lerp(0.1f, 0.34f, drawn), 0f, 0f));
            knees = lie * new Vector3(0f, dived ? -1f : -0.3f, dived ? 0.2f : 1f);
            turned = lie;
        }
        else
        {
            for (int i = 0; i < 2; i++)
            {
                int index = (hands.Value >> (i * 8) & 0xFF) - 1;
                var held = on != null && index >= 0 && index < on.Handles.Count ? on.Handles[index] : null;
                hand[i] = held != null && !held.carried ? held.transform.position
                    : HeldLoose(i, Sailor.Shoulder(eyes, turned, i), turned) ?? eyes + facing * new Vector3(i == 0 ? -0.24f : 0.24f, -0.3f, 0.45f);
            }
            if (on != null)
            {
                hips = feet + turned * new Vector3(0f, 0.3f, -0.2f);
                foot[0] = feet + turned * new Vector3(-0.13f, 0.06f, -0.42f);
                foot[1] = feet + turned * new Vector3(0.13f, 0.06f, -0.42f);
                knees = turned * new Vector3(0f, -0.25f, 1f);
            }
            else
            {
                hips = eyes + turned * new Vector3(0f, -0.72f, -0.16f);
                foot[0] = feet + turned * new Vector3(-0.11f, 0.04f, -0.06f);
                foot[1] = feet + turned * new Vector3(0.11f, 0.04f, -0.06f);
                knees = turned * Vector3.forward;
            }
        }
        body.Pose(eyes, turned, hand[0], hand[1], facing);
        body.Stand(eyes, turned, hips, foot[0], foot[1], knees);
    }

    public Vector3[] HandsOnRungs { get; } = new Vector3[2];

    public bool OnALadder => climb.Value.x > 0.5f;

    void UnderTheWing(Vector3 eyes, float yaw, float pitch, Vector4 told)
    {
        var (right, up, ahead) = WingFlight.FrameOf(told.z, told.x, told.y);
        for (int i = 0; i < 2; i++) robot.GraspsRung(i, right);
        Vector3 On(int hand) => eyes + WingFlight.InFrame(right, up, ahead, WingSeen.Hand(hand, told.w, 0f));
        robot.Pose(eyes + ahead * WingSeen.BodyAhead, yaw, 0f, 0f, true, pitch, On(0), On(1), ahead, Rest.Pose.Up, false, true);
    }

    bool ClimbsOn(Boat on, float pitch)
    {
        int i = Mathf.RoundToInt(climb.Value.x) - 1;
        if (on == null || i < 0 || i >= ShipClimb.Count || !ShipWalk.Walks(on.design)) return false;
        float at = climb.Value.y;
        var feet = on.transform.TransformPoint(ShipClimb.FeetAt(i, at));
        var eyes = on.transform.TransformPoint(ShipClimb.EyesAt(i, at));
        var facing = ShipClimb.Facing(i);
        var fwd = Vector3.ProjectOnPlane(on.transform.forward, Vector3.up);
        float bodyYaw = (fwd.sqrMagnitude > 1e-4f ? Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg : 0f) + Mathf.Atan2(facing.x, facing.z) * Mathf.Rad2Deg;
        var body = Quaternion.Euler(0f, bodyYaw, 0f);
        for (int h = 0; h < 2; h++)
        {
            var shoulder = on.transform.InverseTransformPoint(robot.Shoulder(h, eyes, body));
            HandsOnRungs[h] = on.transform.TransformPoint(ShipClimb.HandWithin(i, at, h, shoulder, robot.ArmLength(h) * 0.95f));
        }
        Eyes = eyes;
        Seen = feet;
        if (mouth != null) mouth.position = eyes;
        robot.DeckFloor = on.transform.InverseTransformPoint(feet).y;
        for (int h = 0; h < 2; h++) robot.GraspsRung(h, body * Vector3.right);
        robot.Pose(eyes, bodyYaw, 0f, Mathf.Max(0f, RobotBody.EyeHeight - (eyes.y - feet.y)), false, pitch, HandsOnRungs[0], HandsOnRungs[1], null, Rest.Pose.Up, false);
        return true;
    }
}

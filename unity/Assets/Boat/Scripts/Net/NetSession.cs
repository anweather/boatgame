using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;

// Playing together (D1, after the 5e game's NetSession): one player hosts and the others join, on
// Netcode for GameObjects. Two ways to meet: straight to the host's address (the same machine or the
// same network: for testing), or through Unity's Relay with a join code (needs the project linked to
// Unity Cloud). The host runs every boat; each player runs their own body (NetBoat, NetSailor); the
// world's clock is the host's (NetWorld), and the sea, the weather and the islands come out of it and
// the seed the same on every machine, so they are never sent.
//
// Started from the debug panel (HelmHud), or for a test from the command line:
//   -host-local            host on this machine (port 7777)
//   -join-address <ip>     join a host at an address
//   -host-online           host through Relay; the join code is in the panel and the log ("NET JOIN CODE")
//   -join-code <code>      join by code
//   -net-report <file>     write what this machine sees once a second (who is here, where the boats are)
//   -net-film <folder>     a few pictures of what this machine sees, twenty seconds in
//   -net-voice-inject <wav> a recording (48 kHz) played into this machine's voice, for a test with no one to speak
//   -net-test-overboard    once joined, this machine's player goes over the side and hangs on to the boat's side
//   -net-test-pull         (the host) looks at a crew mate in the water and takes hold of them, to pull them aboard
//   -net-test-warp         (the host, begun wrecked) once a crew member has joined: jump ahead to the village, then time 12 times faster, then jump to the storm at sea
//   -net-test-tiller       once joined, this machine's player takes the tiller and puts it hard over
//   -net-test-build        (both, begun wrecked) build the raft together by script and log what each sees (NetBuildTest)
//   -net-test-save         (the host, begun wrecked) once a crew member has joined: save, jump to the open sea, load (B16)
//   -net-test-tie          (both) the host lays the raft bow-on at the dock's head; the joiner takes the painter and makes it fast (B03)
//   -net-test-still        this machine's player stands still, whatever input there is (a pad left plugged in drifts)
//   -net-test-breeze       (the host, begun wrecked) once a crew member has joined: the raft made with both aboard, then laid 40 m off the dock's head, so the first breeze is let go (B35)
//   -net-test-edge         once joined and aboard, this machine's player stands at the starboard edge, hands open (B27: the host's boat should heel to it)
//   -net-test-washup       once joined and aboard, this machine's player is put in the sea 900 m off its boat, far from any shallows, until it washes up (B11); with NetWashUpTest it holds two bundles the host laid on the deck (B57)
//   -net-test-washup-host  (the host) lays three bundles on its boat's deck for the joiner and logs its bundles (B57: NetWashUpTest)
//   -net-test-gust         (both, begun wrecked) the host sails the raft at the dock from 150 m out until the gust breaks its mast, then ties it at the dock's head; the joiner fetches the village's new mast and steps it (B39)
//   -net-test-flax         (both, begun wrecked) the host jumps to the flax; the joiner pulls a bundle ashore and lays it on the raft's deck (B09: NetFlaxTest)
//   -net-test-glass        (the host, begun wrecked) once a crew member has joined: the raft made with both aboard, then the glass sea's skip point pressed four times, 20 s apart: by day, at dusk, at night, by day (B73)
//   -net-test-sail         (both, begun wrecked) the host jumps to the village, hangs twelve bundles, moves the clock on twelve hours and puts the woven sail aboard; the joiner fits it (B10: NetSailTest)
//   -net-test-jump         (both) the host lays the raft alongside the dock's head and ties it; the joiner jumps from it onto the dock and back (B79: NetJumpTest)
//   -net-test-prints       (both) begun wrecked, the joiner walks the beach above the waves and then along the wash; each logs the joiner's footprints it has (B94: NetPrintsTest)
//   -net-test-castles      (both) begun wrecked, the joiner scoops a mound, stamps a castle on it with the wreck's mould and walks into it; each logs the heaps it has (B99: NetCastleTest)
//   -net-test-shelf        (both) aboard off the village, each is set by the shelf of moulds and takes one, then the joiner puts its back (B231: NetShelfTest)
//   -net-test-hands        (both) aboard the raft at sea, the joiner takes and works each thing a hand holds in turn; the host watches, logs how far each of the joiner's hands is from its grip and pictures it (B208: NetHandsTest)
//   -net-test-sand-hands   (both) begun wrecked, the joiner down at the sand digs three handfuls into a wall; the host watches from 3 m; each logs the sand's total and its deepest and highest (B216: NetSandHandsTest)
//   -net-test-rest         (both) aboard the raft at sea, the joiner and then the host sit on its edge, lie back, sit up and stand; each logs and pictures the other's pose (B120: NetRestTest)
//   -net-test-hurry        (both) aboard the raft 600 m off the village, both sit and the game hurries; then the host stands; each logs the multiplier and the raft (B131: NetHurryTest)
//   -net-test-sleep        (both) the host sets 20:00; each takes a hut's bed by look and hand, the joiner first; both lying, the night passes; the host stands
//   -net-test-canoe        (both) the host lets timber and resin go by the canoe yard and moves the clock on to the launch; each logs the step it shows (B153: NetCanoeTest)
//   -net-test-ship         (both) the host lays the ship off the dock and both board it; the host sails it across the wind; each logs the ship (B247: NetShipTest)
//   -net-test-save-boats   (both) the canoe 500 m out with both aboard, the ship and an own raft rigged, things aboard; save, move, load (B335: NetSaveBoatsTest adds itself)
//   -net-version <v>   this machine says it is version v when it joins or hosts (B336: a join on another version is refused)
//   -net-test-washup-far   with -net-test-washup: the joiner finds no shore within reach (WashUp.Reach 1 m: no sea in seed 1 is 12 km from land) (B336)
//   -net-test-skips        (both) the host takes each Debug page place; the crew follows (B336: NetSkipsTest adds itself)
//   -net-test-dock         (three) the host and the first joiner ask for rafts of their own, the second joiner takes one moored at the dock; each logs every own raft's steps frame to frame (B246: NetDockTest)
//   -net-test-haul         (both) off the forest island the two carry a timber log into the water, the host tows it 500 m and jumps off the village, the joiner drags it ashore there; each logs the log and the raft (B152: NetHaulTest)
public class NetSession : MonoBehaviour, IPlayTogether
{
    public const ushort Port = 7777;
    public const int MaxPlayers = 4;

    public static NetSession Instance { get; private set; }

    /// <summary>What is going on, for the panel.</summary>
    public string Status { get; private set; } = "playing alone";
    /// <summary>The code friends join by, when hosting through Relay.</summary>
    public string Code => session?.Code;

    NetworkManager Net => NetworkManager.Singleton;
    UnityTransport Transport => Net != null ? Net.GetComponent<UnityTransport>() : null;
    ISession session;
    string reportFile;
    bool testTiller;
    string filmTo, injectWav;
    bool testOverboard, testPull, testWarp, testEdge, testSave, testStill, testTie, testBreeze, testGust;
    bool testWashUp, testWashUpFar, testGlass;
    int glassStep;
    int gustStep;
    float gustAt;
    int breezeStep;
    int tieStep;
    int saveStep;
    int warpStep;
    float testAt;
    float nextReport;
    double reportedHalf = double.NaN;

    public bool Together => Net != null && Net.IsListening;
    public bool Hosting => Net != null && Net.IsServer;

    void Awake()
    {
        Instance = this;
        Peers.Session = this;
    }

    void OnDestroy()
    {
        if (ReferenceEquals(Peers.Session, this)) Peers.Session = null;
    }

    public string Voice => NetVoice.Instance != null ? NetVoice.Instance.Status : null;

    void IPlayTogether.HostOnline() => _ = HostOnline();

    void IPlayTogether.JoinOnline(string code) => _ = JoinOnline(code);

    void Start()
    {
        var args = Environment.GetCommandLineArgs();
        string Arg(string name)
        {
            int i = Array.IndexOf(args, name);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        }
        reportFile = Arg("-net-report");
        testTiller = Array.IndexOf(args, "-net-test-tiller") >= 0;
        filmTo = Arg("-net-film");
        injectWav = Arg("-net-voice-inject");
        testOverboard = Array.IndexOf(args, "-net-test-overboard") >= 0;
        testPull = Array.IndexOf(args, "-net-test-pull") >= 0;
        testWarp = Array.IndexOf(args, "-net-test-warp") >= 0;
        testEdge = Array.IndexOf(args, "-net-test-edge") >= 0;
        testSave = Array.IndexOf(args, "-net-test-save") >= 0;
        testStill = Array.IndexOf(args, "-net-test-still") >= 0;
        testTie = Array.IndexOf(args, "-net-test-tie") >= 0;
        testBreeze = Array.IndexOf(args, "-net-test-breeze") >= 0;
        testGust = Array.IndexOf(args, "-net-test-gust") >= 0;
        testWashUp = Array.IndexOf(args, "-net-test-washup") >= 0;
        testWashUpFar = Array.IndexOf(args, "-net-test-washup-far") >= 0;
        testGlass = Array.IndexOf(args, "-net-test-glass") >= 0;
        if (Array.IndexOf(args, "-net-test-build") >= 0) gameObject.AddComponent<NetBuildTest>();
        if (Array.IndexOf(args, "-net-test-flax") >= 0) gameObject.AddComponent<NetFlaxTest>();
        if (Array.IndexOf(args, "-net-test-sail") >= 0) gameObject.AddComponent<NetSailTest>();
        if (Array.IndexOf(args, "-net-test-jump") >= 0) gameObject.AddComponent<NetJumpTest>();
        if (Array.IndexOf(args, "-net-test-rest") >= 0) gameObject.AddComponent<NetRestTest>();
        if (Array.IndexOf(args, "-net-test-fly") >= 0) gameObject.AddComponent<NetFlyTest>();
        if (Array.IndexOf(args, "-net-test-hands") >= 0) gameObject.AddComponent<NetHandsTest>();
        if (Array.IndexOf(args, "-net-test-ashore-hands") >= 0) gameObject.AddComponent<NetAshoreHandsTest>();
        if (Array.IndexOf(args, "-net-test-sand-hands") >= 0) gameObject.AddComponent<NetSandHandsTest>();
        if (Array.IndexOf(args, "-net-test-hurry") >= 0) gameObject.AddComponent<NetHurryTest>();
        if (Array.IndexOf(args, "-net-test-own") >= 0) gameObject.AddComponent<NetOwnRaftTest>();
        if (Array.IndexOf(args, "-net-test-moored") >= 0) gameObject.AddComponent<NetOwnRaftTest>().moored = true;
        if (Array.IndexOf(args, "-net-test-dock") >= 0) gameObject.AddComponent<NetDockTest>();
        if (Array.IndexOf(args, "-net-test-haul") >= 0) gameObject.AddComponent<NetHaulTest>();
        if (Array.IndexOf(args, "-net-test-canoe") >= 0) gameObject.AddComponent<NetCanoeTest>();
        if (Array.IndexOf(args, "-net-test-ship") >= 0) gameObject.AddComponent<NetShipTest>();
        if (Array.IndexOf(args, "-net-test-switches") >= 0) gameObject.AddComponent<NetSwitchesTest>();
        if (Array.IndexOf(args, "-net-test-prints") >= 0) gameObject.AddComponent<NetPrintsTest>();
        if (Array.IndexOf(args, "-net-test-castles") >= 0) gameObject.AddComponent<NetCastleTest>();
        if (Array.IndexOf(args, "-net-test-shelf") >= 0) gameObject.AddComponent<NetShelfTest>();
        if (Array.IndexOf(args, "-net-test-torch") >= 0) gameObject.AddComponent<NetTorchTest>();
        if (testWashUp || Array.IndexOf(args, "-net-test-washup-host") >= 0) gameObject.AddComponent<NetWashUpTest>();
        if (Array.IndexOf(args, "-host-local") >= 0) Host();
        else if (Arg("-join-address") != null) Join(Arg("-join-address"));
        else if (Array.IndexOf(args, "-host-online") >= 0) _ = HostOnline();
        else if (Arg("-join-code") != null) _ = JoinOnline(Arg("-join-code"));
    }

    void Prepare()
    {
        Net.NetworkConfig.ConnectionData = NetVersion.Data(GameVersion);
        Net.ConnectionApprovalCallback = (request, response) =>
        {
            string theirs = NetVersion.Of(request.Payload);
            string mismatch = request.ClientNetworkId == Net.LocalClientId ? null : NetVersion.Refusal(GameVersion, theirs);
            response.Approved = mismatch == null && Net.ConnectedClientsIds.Count < MaxPlayers;
            response.CreatePlayerObject = true;
            response.Reason = response.Approved ? null : mismatch ?? "the crew is full";
            if (mismatch != null)
            {
                Status = $"refused a crew member on version {theirs}: this game is version {GameVersion}";
                Debug.Log("NET STATUS " + Status);
            }
        };
        Net.OnClientDisconnectCallback -= Gone;
        Net.OnClientDisconnectCallback += Gone;
    }

    void Gone(ulong id)
    {
        if (Net == null || Net.IsServer || id != Net.LocalClientId) return;
        Status = string.IsNullOrEmpty(Net.DisconnectReason) ? "the host is gone" : Net.DisconnectReason;
        Debug.Log("NET STATUS " + Status);
    }

    public static string GameVersion
    {
        get
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-net-version");
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : Application.version;
        }
    }

    /// <summary>Host on this machine: others join its address.</summary>
    public void Host()
    {
        if (Together) return;
        Prepare();
        Transport.SetConnectionData("0.0.0.0", Port, "0.0.0.0");
        Status = Net.StartHost() ? $"hosting here (port {Port})" : "could not host";
        Debug.Log("NET STATUS " + Status);
    }

    /// <summary>Join a host at an address.</summary>
    public void Join(string address)
    {
        if (Together) return;
        Prepare();
        Transport.SetConnectionData(string.IsNullOrWhiteSpace(address) ? "127.0.0.1" : address.Trim(), Port);
        Status = Net.StartClient() ? $"joining {address}" : "could not join";
        Debug.Log("NET STATUS " + Status);
    }

    // Unity's services, signed in without an account (a new profile each run, so two copies on one
    // machine are two players).
    static async Task SignIn()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            var options = new InitializationOptions();
            options.SetProfile("p" + Guid.NewGuid().ToString("N").Substring(0, 12));
            await UnityServices.InitializeAsync(options);
        }
        if (!AuthenticationService.Instance.IsSignedIn) await AuthenticationService.Instance.SignInAnonymouslyAsync();
    }

    /// <summary>Host through Relay: friends anywhere join by the code.</summary>
    public async Task HostOnline()
    {
        if (Together) return;
        if (!Linked()) return;
        try
        {
            Status = "asking for a join code";
            Prepare();
            await SignIn();
            session = await MultiplayerService.Instance.CreateSessionAsync(new SessionOptions { MaxPlayers = MaxPlayers }.WithRelayNetwork());
            Status = $"hosting: join code {session.Code}";
            Debug.Log("NET JOIN CODE " + session.Code);
            _ = StartVoice();
        }
        catch (Exception e)
        {
            Status = "could not host online: " + Short(e);
            Debug.LogWarning("NET STATUS " + Status);
        }
    }

    /// <summary>Join by a host's code.</summary>
    public async Task JoinOnline(string code)
    {
        if (Together || string.IsNullOrWhiteSpace(code)) return;
        if (!Linked()) return;
        try
        {
            Status = "joining " + code;
            Prepare();
            await SignIn();
            session = await MultiplayerService.Instance.JoinSessionByCodeAsync(code.Trim().ToUpperInvariant());
            Status = "joined " + session.Code;
            _ = StartVoice();
        }
        catch (Exception e)
        {
            Status = "could not join: " + Short(e);
            Debug.LogWarning("NET STATUS " + Status);
        }
    }

    // Relay needs the project linked to Unity Cloud (the Editor's Project Settings, Services), and
    // Relay switched on for it on Unity's dashboard: someone with the account has to do that once.
    bool Linked()
    {
        if (!string.IsNullOrEmpty(Application.cloudProjectId)) return true;
        Status = "online needs the project linked to Unity Cloud (not done yet); Host here works on one network";
        Debug.LogWarning("NET STATUS " + Status);
        return false;
    }

    // Voices, once this machine's own sailor is in the session (NetVoice: one channel a session).
    async Task StartVoice()
    {
        var voice = NetVoice.Instance != null ? NetVoice.Instance : gameObject.AddComponent<NetVoice>();
        for (int i = 0; i < 100 && session != null && (Net == null || Net.LocalClient == null || Net.LocalClient.PlayerObject == null); i++) await Task.Delay(100);
        if (session != null) await voice.Join(session.Id);
        // (A test: a recording stands in for this machine's microphone.)
        if (injectWav != null && voice.Channel != null)
        {
            await Task.Delay(3000);
            voice.Inject(injectWav);
        }
    }

    static string Short(Exception e)
    {
        string m = e.Message ?? e.GetType().Name;
        return m.Length > 110 ? m.Substring(0, 110) + "..." : m;
    }

    /// <summary>Leave the others (a host leaving ends it for everyone).</summary>
    public async void Leave()
    {
        try
        {
            if (NetVoice.Instance != null) await NetVoice.Instance.Leave();
            if (session != null) await session.LeaveAsync();
        }
        catch (Exception) { }
        session = null;
        if (Net != null && Net.IsListening) Net.Shutdown();
        Status = "playing alone";
    }

    int statusAboard = -1;
    bool statusCoded;
    string statusMade;

    void Update()
    {
        using var cost = Cost.Of("NetSession.Update");
        if (Net == null) return;
        if (Net.IsListening && !Net.IsServer && Net.IsConnectedClient && !Status.StartsWith("joined")) Status = "joined";
        if (Net.IsServer && (statusAboard != Net.ConnectedClientsIds.Count || statusCoded != (session != null) || !ReferenceEquals(Status, statusMade)))
        {
            statusAboard = Net.ConnectedClientsIds.Count;
            statusCoded = session != null;
            Status = statusMade = session == null ? $"hosting here (port {Port}), {statusAboard} aboard" : $"hosting: join code {session.Code}, {statusAboard} aboard";
        }
        // (A test: once joined, this machine's player takes the tiller and puts it hard over.)
        if (testTiller && Net.IsConnectedClient && GameClock.Time > 8f && Sailor.Mine != null)
        {
            testTiller = false;
            Sailor.Mine.TestTake(Grip.Tiller, new Vector2(1f, 0f));
        }
        // (A test: once joined, this machine's player goes over the side and takes hold of the boat's side
        // with one hand; and the other machine's looks at it and takes hold of it, to pull it aboard.)
        if (testOverboard && Net.IsConnectedClient && GameClock.Time > 9f && Sailor.Mine != null)
        {
            if (testAt == 0f) { testAt = GameClock.Time; Sailor.Mine.TestLeap(false); }
            else if (GameClock.Time - testAt > 2.5f) { testOverboard = false; Sailor.Mine.TestHang(false); }
        }
        // (A test of tying up together: the host lays the raft by the dock; the joiner, aboard it, makes it fast.)
        if (testTie && Village.Instance != null && Sailor.Mine != null && GameClock.Time > 10f)
        {
            Boat raft = null;
            foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) raft = b;
            var home = IslandPlan.Home(Village.Instance.seed);
            var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y);
            var side = new Vector3(way.z, 0f, -way.x);
            Bollard post = null;
            foreach (var p in Bollard.All) if (p.above > 1f && (post == null || Vector3.Dot(p.Top - Village.Instance.DockHead, side) > 0f)) post = p;
            // (Laid there again every two seconds until the joiner's line is on: untied, it drifts off.)
            if (raft != null && post != null && Net.IsServer && raft.TiedTo == null && GameClock.Time >= testAt && Net.ConnectedClientsIds.Count > 1)
            {
                testAt = GameClock.Time + 2f;
                var at = post.Top + way * 2.2f - side * 0.6f;
                at.y = 0.2f;
                var turn = Quaternion.LookRotation(-way, Vector3.up);
                raft.Body.position = at; raft.Body.rotation = turn; raft.transform.SetPositionAndRotation(at, turn);
                raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
                if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(at, turn);
                raft.Sail.set = 0f;
                if (tieStep++ == 0) Debug.Log("NET TIE the host lays the raft at the dock's head (again every 2 s until it is tied)");
            }
            else if (raft != null && post != null && !Net.IsServer && Net.IsConnectedClient && GameClock.Time > 18f)
            {
                var s = Sailor.Mine;
                if (tieStep == 0) { tieStep = 1; testAt = GameClock.Time; s.TestTake(null, Vector2.zero); s.TestClose(false); }
                else if (tieStep == 1 && GameClock.Time - testAt > 1f) { tieStep = 2; s.TestTake(Grip.Painter, Vector2.zero); }
                else if (tieStep == 2 && GameClock.Time - testAt > 2f) { tieStep = 3; s.TestLookAndHold(() => post.Top); }
                else if (tieStep == 3 && GameClock.Time - testAt > 3f)
                {
                    tieStep = 4;
                    var bow = raft.transform.TransformPoint(raft.PainterCleat);
                    var eye = Camera.main != null ? Camera.main.transform : null;
                    Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET TIE the joiner lets go of the painter looking at post {0}{1}: holding {2}/{3}, aboard {4}, the bow {5:0.0} m from the post, the look {6:0} degrees off it",
                        post.Index, s.TieAt.HasValue ? "" : " (no post in reach!)", s.Holding[0] != null ? s.Holding[0].grip.ToString() : "-", s.Holding[1] != null ? s.Holding[1].grip.ToString() : "-",
                        s.boat != null ? s.boat.design.name : "no", (post.Top - bow).magnitude, eye != null ? Vector3.Angle(eye.forward, post.Top - eye.position) : -1f));
                    s.TestTake(null, Vector2.zero);
                    s.TestClose(false);
                }
            }
        }
        // (A test: this machine's player still, whatever the input.)
        if (testStill && Sailor.Mine != null)
        {
            testStill = false;
            Sailor.Mine.TestLook(() => null);
        }
        // (A test, the host's: with a crew member joined, wrecked, save; jump to the open sea; load.)
        if (testSave && Net.IsServer && Net.ConnectedClientsIds.Count > 1 && Castaway.Instance != null && Castaway.Instance.CanSkip)
        {
            var menu = FindFirstObjectByType<PauseMenu>();
            if (saveStep == 0) { saveStep = 1; testAt = GameClock.Time; }
            else if (saveStep == 1 && GameClock.Time - testAt > 10f)
            {
                saveStep = 2;
                menu.SaveNow();
                Debug.Log("NET SAVE saved at clock " + GameClock.Now.ToString("0.00", CultureInfo.InvariantCulture));
            }
            else if (saveStep == 2 && GameClock.Time - testAt > 16f)
            {
                saveStep = 3;
                Castaway.Instance.SkipToSea();
                Debug.Log("NET SAVE jumped to the open sea at clock " + GameClock.Now.ToString("0.00", CultureInfo.InvariantCulture));
            }
            else if (saveStep == 3 && GameClock.Time - testAt > 26f)
            {
                saveStep = 4;
                menu.LoadNow();
                Debug.Log("NET SAVE loaded at clock " + GameClock.Now.ToString("0.00", CultureInfo.InvariantCulture));
            }
        }
        if (testGlass && Net.IsServer && Net.ConnectedClientsIds.Count > 1 && Castaway.Instance != null && Castaway.Instance.CanSkip && glassStep < 6)
        {
            if (glassStep == 0) { glassStep = 1; testAt = GameClock.Time + 6f; }
            else if (GameClock.Time >= testAt)
            {
                glassStep++;
                testAt = GameClock.Time + (glassStep == 2 ? 10f : 20f);
                if (glassStep == 2)
                {
                    Castaway.Instance.SkipToRaft();
                    Debug.Log("NET GLASS the raft made, both aboard, at clock " + GameClock.Now.ToString("0.00", CultureInfo.InvariantCulture));
                }
                else
                {
                    Castaway.Instance.SkipToGlass();
                    Debug.Log("NET GLASS pressed at clock " + GameClock.Now.ToString("0.00", CultureInfo.InvariantCulture));
                }
            }
        }
        // (A test: once joined and aboard, this machine's player stands at its boat's starboard edge with open hands.)
        if (testWashUp && Net.IsConnectedClient && !Net.IsServer && GameClock.Time > 12f && Sailor.Mine != null && Sailor.Mine.boat != null)
        {
            testWashUp = false;
            var home = IslandPlan.Home(Village.Instance != null ? Village.Instance.seed : 1);
            var at = Sailor.Mine.boat.transform.position + new Vector3(home.villageWay.x, 0f, home.villageWay.y) * 900f - Vector3.up * 1.5f;
            if (testWashUpFar) WashUp.Reach = 1f;
            Sailor.Mine.Strand(at, Sailor.Mine.Yaw);
            Sailor.Mine.TestLook(() => null);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET WASHUP this player is put in the sea at ({0:0.0}, {1:0.0}), 900 m off its boat", at.x, at.z));
        }
        if (testEdge && Net.IsConnectedClient && GameClock.Time > 12f && Sailor.Mine != null && Sailor.Mine.boat != null)
        {
            testEdge = false;
            var b = Sailor.Mine.boat;
            Sailor.Mine.Board(b, b.transform.TransformPoint(new Vector3(HullShape.HalfWidth(b.design, 0f) * 0.85f, 0f, 0f)));
            Sailor.Mine.TestLook(() => null);
            Debug.Log("NET EDGE this player stands at the " + b.design.name + "'s starboard edge");
        }
        // (A test, the host's: with a crew member joined, jump ahead to the village; then hurry time on, to 12 times.)
        if (testWarp && Net.IsServer && Net.ConnectedClientsIds.Count > 1 && Castaway.Instance != null && Castaway.Instance.CanSkip)
        {
            if (warpStep == 0) { warpStep = 1; testAt = GameClock.Time; }
            else if (warpStep == 1 && GameClock.Time - testAt > 8f)
            {
                warpStep = 2;
                Castaway.Instance.SkipToVillage();
                Debug.Log("NET WARP the host jumps to the village");
            }
            else if (warpStep == 2 && GameClock.Time - testAt > 18f)
            {
                warpStep = 3;
                for (int i = 0; i < 4; i++) GameClock.Faster();
                GameClock.SetMultiplier(2f);
                Debug.Log("NET FASTER time at " + GameClock.Speed + " times, the whole game at " + GameClock.Multiplier);
            }
            else if (warpStep == 3 && GameClock.Time - testAt > 28f)
            {
                warpStep = 4;
                GameClock.SpeedNormal();
                GameClock.SetMultiplier(1f);
                Castaway.Instance.SkipToStorm();
                Debug.Log("NET WARP the host jumps to the storm");
            }
        }
        // (A test, the host's: with a crew member joined, the raft made and both aboard it at the building site while
        // the first breeze blows; then laid 40 m off the village's dock's head, where it is let go. B35.)
        if (testBreeze && Net.IsServer && Net.ConnectedClientsIds.Count > 1 && Castaway.Instance != null && Castaway.Instance.CanSkip)
        {
            var c = Castaway.Instance;
            if (breezeStep == 0) { breezeStep = 1; testAt = GameClock.Time; }
            else if (breezeStep == 1 && GameClock.Time - testAt > 6f)
            {
                breezeStep = 2;
                var wreck = IslandPlan.Wreck(Sea.Instance != null ? Sea.Instance.seed : 1);
                c.SkipToRaft();
                c.Place(c.Site + Vector3.up * 0.15f, Quaternion.LookRotation(new Vector3(wreck.villageWay.x, 0f, wreck.villageWay.y), Vector3.up));
                Debug.Log("NET BREEZE the raft made, both aboard, at clock " + GameClock.World.ToString("0.00", CultureInfo.InvariantCulture));
            }
            else if (breezeStep == 2 && GameClock.Time - testAt > 36f)
            {
                breezeStep = 3;
                var home = IslandPlan.Home(Sea.Instance != null ? Sea.Instance.seed : 1);
                var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y);
                var head = new Vector3(home.DockHead.x, 0.2f, home.DockHead.y);
                c.Place(head + way * 40f, Quaternion.LookRotation(-way, Vector3.up));
                Debug.Log("NET BREEZE the raft laid 40 m off the dock's head at clock " + GameClock.World.ToString("0.00", CultureInfo.InvariantCulture));
            }
        }
        if (testGust) TestGust();
        if (testPull && Net.IsServer && GameClock.Time > 24f && Sailor.Mine != null)
        {
            testPull = false;
            Sailor.Mine.TestLookAndHold(() =>
            {
                foreach (var other in NetSailor.All)
                    if (other != null && !other.IsOwner && other.InWater)
                    {
                        if (GameClock.Frame % 60 == 0 && Camera.main != null)
                        {
                            var to = other.Eyes - Camera.main.transform.position;
                            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "NET PULL TRY {0:0.00} m off, {1:0} degrees off the look, looking at {2}, could help {3}, holding {4}/{5}",
                                to.magnitude, Vector3.Angle(Camera.main.transform.forward, to), Sailor.Mine.LookingAt != null ? Sailor.Mine.LookingAt.name : "nothing", Sailor.Mine.CouldHelp != null,
                                Sailor.Mine.Holding[0] != null ? Sailor.Mine.Holding[0].name : "-", Sailor.Mine.Holding[1] != null ? Sailor.Mine.Holding[1].name : "-"));
                        }
                        return other.Eyes;
                    }
                return null;
            });
        }
        // (A test: a few pictures of what this machine sees, twenty seconds in.)
        if (filmTo != null && GameClock.Time > 20f)
        {
            var meter = FindFirstObjectByType<FrameMeter>();
            var hud = FindFirstObjectByType<HelmHud>();
            if (hud != null) hud.show = false;
            if (meter != null) { meter.show = false; meter.Record(filmTo, 1.5f, 2f); }
            filmTo = null;
        }
        if (reportFile != null && (Time.realtimeSinceStartup >= nextReport || GameClock.Multiplier > 1f && System.Math.Floor(GameClock.Now * 2.0) != reportedHalf))
        {
            nextReport = Time.realtimeSinceStartup + 1f;
            reportedHalf = System.Math.Floor(GameClock.Now * 2.0);
            Report();
        }
    }

    void TestGust()
    {
        var c = Castaway.Instance;
        var village = Village.Instance;
        if (c == null || village == null || Sailor.Mine == null) return;
        Boat raft = null;
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b;
        if (raft == null) return;
        var inv = CultureInfo.InvariantCulture;
        var home = IslandPlan.Home(village.seed);
        var toSea = new Vector3(home.villageWay.x, 0f, home.villageWay.y);
        if (Net.IsServer && Net.ConnectedClientsIds.Count > 1 && c.CanSkip)
        {
            if (gustStep == 0) { gustStep = 1; gustAt = GameClock.Time; }
            else if (gustStep == 1 && GameClock.Time - gustAt > 6f)
            {
                gustStep = 2;
                var sky = Sky.Instance;
                var way = new Vector3(sky.breezeToward.x, 0f, sky.breezeToward.y).normalized;
                c.SkipToRaft();
                var at = village.DockHead - way * 150f;
                at.y = 0.2f;
                c.Place(at, Quaternion.LookRotation(way, Vector3.up));
                raft.Sail.set = 1f;
                Sailor.Mine.TestTake(Grip.Tiller, Vector2.zero);
                Debug.Log("NET GUST the raft laid 150 m off the dock's head, both aboard, the sail up, at clock " + GameClock.World.ToString("0.00", inv));
            }
            else if (gustStep == 2 && raft.MastBroken) { gustStep = 3; gustAt = GameClock.Time; }
            else if (gustStep == 3 && GameClock.Time - gustAt > 4f)
            {
                gustStep = 4;
                var side = new Vector3(toSea.z, 0f, -toSea.x);
                Bollard post = null;
                foreach (var p in Bollard.All) if (p.above > 1f && (post == null || Vector3.Dot(p.Top - village.DockHead, side) > 0f)) post = p;
                if (post == null) return;
                var at = post.Top + toSea * 2.2f - side * 0.6f;
                at.y = 0.2f;
                c.Place(at, Quaternion.LookRotation(-toSea, Vector3.up));
                raft.ShowTie(post, 3f);
                Debug.Log("NET GUST the host ties the raft at the dock's head at clock " + GameClock.World.ToString("0.00", inv));
            }
        }
        else if (!Net.IsServer && Net.IsConnectedClient && gustStep == 0 && raft.MastBroken && raft.TiedTo != null)
        {
            gustStep = 1;
            Debug.Log("NET GUST the joiner goes for the village's new mast at clock " + GameClock.World.ToString("0.00", inv));
            StartCoroutine(Probe.Fetch(Sailor.Mine, raft, said => Debug.Log("NET GUST the joiner: " + said), () => false));
        }
    }

    // What this machine sees, a line a second (for a test of two copies: do they agree?).

    void Report()
    {
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.Append(string.Format(inv, "t={0:0.0} {1} listening={2} clients={3} clock={4:0.00} world={5:0.00} hour={6:0.000} times={7:0.0} jumps={8}",
            Time.realtimeSinceStartup, Net.IsServer ? "host" : Net.IsClient ? "client" : "alone", Net.IsListening, Net.IsServer ? Net.ConnectedClientsIds.Count : -1,
            GameClock.Now, GameClock.World, Sky.Instance != null ? Sky.Instance.hour : -1f, GameClock.Multiplier, Castaway.Instance != null ? Castaway.Instance.Jumps : -1));
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
            sb.Append(string.Format(inv, " | {0} at ({1:0.00},{2:0.00},{3:0.00}) water={4:0.00} heading={5:0} rudder={6:0} roll={7:0.0} blade={8:0.0} pennant={9:0.0}/{10:0.0}{11}", b.ownRaft ? b.name : b.design.name, b.transform.position.x, b.transform.position.y, b.transform.position.z,
                Sea.Instance != null ? Sea.Instance.HeightAt(b.transform.position) : 0f, b.transform.eulerAngles.y, b.Rudder != null ? b.Rudder.angle : 0f,
                Mathf.Atan2(b.transform.right.y, b.transform.up.y) * Mathf.Rad2Deg, b.RudderBladeAngle, Mathf.Atan2(b.PennantPoints.x, b.PennantPoints.z) * Mathf.Rad2Deg, Mathf.Asin(Mathf.Clamp(-b.PennantPoints.y, -1f, 1f)) * Mathf.Rad2Deg, b.Stowed ? " stowed" : ""));
        // (The wind the sails feel here, and the first breeze: blowing, let go at a time, or none. B35.)
        if (Sea.Instance != null)
        {
            var w = Sea.Instance.weather;
            var cast = Castaway.Instance;
            double until = cast != null ? cast.BreezeUntil : double.NegativeInfinity;
            sb.Append(string.Format(inv, " | wind toward {0:0.00} at {1:0.000} breeze {2}", Mathf.Repeat(Mathf.Atan2(w.windToward.x, w.windToward.y) * Mathf.Rad2Deg, 360f), w.windStrength,
                double.IsPositiveInfinity(until) ? "blowing" : double.IsNegativeInfinity(until) ? "none" : "until " + until.ToString("0.0", inv)));
        }
        var pace = Pace.Settings;
        sb.Append(string.Format(inv, " | pace day={0:0.###} begins={1:0.###} weather={2:0.###} from={3:0.###} weathertime={4:0.00}", pace.dayMinutes, pace.startHour, pace.weatherPace, pace.weatherStart, Pace.WeatherNow));
        sb.Append(string.Format(inv, " storms every={0:0.###} lasting={1:0.###} signs={2:0.###} quiet={3:0.###}", pace[Storms.StormDays], pace[Storms.StormMinutes], pace[Storms.SignMinutes], pace[Storms.QuietDays]));
        sb.Append(string.Format(inv, " home={0:0.###} fade={1:0.###} homeshare={2:0.###}", pace[Storms.HomeKm], pace[Storms.HomeFadeKm], pace[Storms.HomeShare]));
        sb.Append(" kinds");
        foreach (var setting in WeatherKinds.Settings) sb.Append(' ').Append(setting.name).Append('=').Append(pace[setting].ToString("0.###", inv));
        var sky = Sky.Instance;
        var eye = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
        if (sky != null)
        {
            sb.Append(string.Format(inv, " storm={0:0.0000} stormnow={1:0.0000}", sky.Here.storm,
                WeatherAhead.At(sky.seed, new Vector2(eye.x, eye.z), GameClock.World, pace, sky.HourShift, sky.latitude, new WeatherCells.Systems()).storm));
            sb.Append(string.Format(inv, " calm={0:0.0000}", sky.CalmHere));
            sb.Append(string.Format(inv, " sun={0:0.0} windspeed={1:0.00}", Mathf.Asin(Sky.SunDirection(sky.hour, sky.latitude).y) * Mathf.Rad2Deg, Sea.Instance != null ? Sea.Instance.weather.WindSpeed : -1f));
            sb.Append(string.Format(inv, " fog={0:0.0000} see={1:0.0}", sky.FogHere, sky.SeeHere));
        }
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
            if (b.TiedTo != null)
                sb.Append(string.Format(inv, " | {0} tied to post {1} on {2:0.0} m, {3:0.0} m from it", b.design.name, b.TiedTo.Index, b.TieLength,
                    (b.TiedTo.Top - b.transform.TransformPoint(b.PainterCleat)).magnitude));
        foreach (var s in FindObjectsByType<NetSailor>(FindObjectsSortMode.None))
            sb.Append(string.Format(inv, " | player {0}{1} at ({2:0.00},{3:0.00},{4:0.00}) on {5}", s.OwnerClientId, s.IsOwner ? " (me)" : "", s.Eyes.x, s.Eyes.y, s.Eyes.z, s.BoatName));
        var v = NetVoice.Instance;
        if (v != null) sb.Append(string.Format(inv, " | voice {0} others={1} placed={2} heard={3:0.0000}", v.Channel != null ? "on" : v.Problem ?? "off", v.Others, v.Placed, v.HeardLevel));
        File.AppendAllText(reportFile, sb + "\n");
    }
}

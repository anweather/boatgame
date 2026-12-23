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
//   -net-test-<name>       a two-player test: each names its own switch in its own file (Net/Runs, RunWhenAsked), which this one starts
//   -net-version <v>   this machine says it is version v when it joins or hosts (B336: a join on another version is refused, and one with other switches that make the world: SameWorld)
public class NetSession : MonoBehaviour, IPlayTogether
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const ushort Port = 7777;
    public const int MaxPlayers = 4;

    public static NetSession Instance { get; private set; }

    public string Status { get; private set; } = NetWords.Alone;
    public string Code => session?.Code;
    public string StartsLike { get; private set; }
    public string JoiningTo => joiningTo;

    NetworkManager Net => NetworkManager.Singleton;
    UnityTransport Transport => Net != null ? Net.GetComponent<UnityTransport>() : null;
    ISession session;
    string joiningTo, refused;
    bool wasJoined;
    string reportFile;
    string injectWav;
    float nextReport;
    double reportedHalf = double.NaN;

    static readonly System.Collections.Generic.Dictionary<(string flag, string by), Action<GameObject>> Runs = new();

    public static void RunWhenAsked(string flag, Action<GameObject> add) => Runs[(flag, add.Method.DeclaringType?.FullName)] = add;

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
        var args = CommandLine.Given;
        string Arg(string name)
        {
            int i = Array.IndexOf(args, name);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        }
        reportFile = Arg("-net-report");
        injectWav = Arg("-net-voice-inject");
        foreach (var run in Runs) if (Array.IndexOf(args, run.Key.flag) >= 0) run.Value(gameObject);
        if (Array.IndexOf(args, "-host-local") >= 0) Host();
        else if (Arg("-join-address") != null) Join(Arg("-join-address"));
        else if (Array.IndexOf(args, "-host-online") >= 0) _ = HostOnline();
        else if (Arg("-join-code") != null) _ = JoinOnline(Arg("-join-code"));
    }

    void Prepare()
    {
        refused = StartsLike = null;
        Net.NetworkConfig.ConnectionData = NetVersion.Data(GameVersion, SameWorld.Of(CommandLine.Given));
        Net.NetworkConfig.ClientConnectionBufferTimeout = JoinWait.ApprovalSeconds;
        Transport.DisconnectTimeoutMS = JoinWait.SilenceMs;
        Net.ConnectionApprovalCallback = (request, response) =>
        {
            string theirs = NetVersion.Of(request.Payload);
            string mismatch = request.ClientNetworkId == Net.LocalClientId ? null : NetVersion.Refusal(GameVersion, SameWorld.Started(CommandLine.Given, IslandsSent.Made(Shared.IslandsHere?.Invoke() ?? 0L)), request.Payload);
            response.Approved = mismatch == null && Net.ConnectedClientsIds.Count < MaxPlayers;
            response.CreatePlayerObject = true;
            response.Reason = response.Approved ? null : mismatch ?? NetWords.Full(MaxPlayers);
            if (mismatch != null)
            {
                Status = theirs != GameVersion ? NetWords.VersionRefusedHere(theirs, GameVersion) : NetWords.WorldRefusedHere(SameWorld.Told(mismatch).said);
                Debug.Log("NET STATUS " + Status);
            }
        };
        wasJoined = false;
        Net.OnClientDisconnectCallback -= Gone;
        Net.OnClientDisconnectCallback += Gone;
    }

    void Gone(ulong id)
    {
        if (Net == null || Net.IsServer || id != Net.LocalClientId) return;
        var told = SameWorld.Told(NetWords.FromTheHost(Net.DisconnectReason));
        StartsLike = told.hosts;
        Status = NetWords.Gone(wasJoined, joiningTo, told.said);
        if (!wasJoined && !string.IsNullOrEmpty(told.said)) refused = Status;
        Debug.Log("NET STATUS " + Status);
    }

    public static string GameVersion
    {
        get
        {
            var args = CommandLine.Given;
            int i = Array.IndexOf(args, "-net-version");
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : Application.version;
        }
    }

    public void Host()
    {
        if (Together) return;
        Prepare();
        Transport.SetConnectionData("0.0.0.0", Port, "0.0.0.0");
        hereAddress = LanAddress() ?? "";
        Status = Net.StartHost() ? NetWords.HostingHere(hereAddress.Length > 0 ? hereAddress : null, 1) : NetWords.HostFailed;
        Debug.Log("NET STATUS " + Status);
    }

    public void Join(string address)
    {
        if (Together) return;
        Prepare();
        joiningTo = string.IsNullOrWhiteSpace(address) ? "127.0.0.1" : address.Trim();
        Transport.SetConnectionData(joiningTo, Port);
        Status = Net.StartClient() ? NetWords.Joining(joiningTo) : NetWords.JoinAddressFailed(joiningTo);
        Debug.Log("NET STATUS " + Status);
    }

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

    public async Task HostOnline()
    {
        if (Together) return;
        if (!Linked()) return;
        try
        {
            Status = NetWords.AskingForCode;
            Prepare();
            await SignIn();
            session = await MultiplayerService.Instance.CreateSessionAsync(new SessionOptions { MaxPlayers = MaxPlayers }.WithRelayNetwork());
            Status = NetWords.HostingOnline(session.Code, 1);
            Debug.Log("NET JOIN CODE " + session.Code);
            _ = StartVoice();
        }
        catch (Exception e)
        {
            Status = NetWords.HostOnlineFailed(FailedWhy(e));
            Debug.LogWarning("NET STATUS " + Status + " (" + Short(e) + ")");
        }
    }

    public async Task JoinOnline(string code)
    {
        if (Together || string.IsNullOrWhiteSpace(code)) return;
        if (!Linked()) return;
        try
        {
            joiningTo = code.Trim().ToUpperInvariant();
            Status = NetWords.Joining(joiningTo);
            Prepare();
            await SignIn();
            session = await MultiplayerService.Instance.JoinSessionByCodeAsync(code.Trim().ToUpperInvariant());
            if (await TurnedAway()) return;
            Status = NetWords.Joined(session.Code);
            _ = StartVoice();
        }
        catch (Exception e)
        {
            if (await TurnedAway()) return;
            Status = NetWords.JoinFailed(code, FailedWhy(e), MaxPlayers);
            Debug.LogWarning("NET STATUS " + Status + " (" + Short(e) + ")");
        }
    }

    async Task<bool> TurnedAway()
    {
        if (refused == null) return false;
        var left = session;
        session = null;
        Status = refused;
        try
        {
            if (left != null) await left.LeaveAsync();
        }
        catch (Exception e)
        {
            Debug.LogWarning("NET the session left after a refusal: " + Short(e));
        }
        return true;
    }

    bool Linked()
    {
        if (!string.IsNullOrEmpty(Application.cloudProjectId)) return true;
        Status = NetWords.OnlineNotReady;
        Debug.LogWarning("NET STATUS " + Status);
        return false;
    }

    async Task StartVoice()
    {
        var voice = NetVoice.Instance != null ? NetVoice.Instance : gameObject.AddComponent<NetVoice>();
        for (int i = 0; i < 100 && session != null && (Net == null || Net.LocalClient == null || Net.LocalClient.PlayerObject == null); i++) await Task.Delay(100);
        if (session != null) await voice.Join(session.Id);
        if (injectWav != null && voice.Channel != null)
        {
            await Task.Delay(3000);
            voice.Inject(injectWav);
        }
    }

    static NetWords.Why FailedWhy(Exception e)
    {
        var why = NetWords.WhyFailed(e is SessionException s ? s.Error.ToString() : e.GetType().Name, e.Message);
        return why == NetWords.Why.Other && e.InnerException != null ? FailedWhy(e.InnerException) : why;
    }

    static string LanAddress()
    {
        try
        {
            var found = new System.Collections.Generic.List<string>();
            foreach (var card in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces())
            {
                if (card.OperationalStatus != System.Net.NetworkInformation.OperationalStatus.Up) continue;
                foreach (var a in card.GetIPProperties().UnicastAddresses)
                    if (a.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork) found.Add(a.Address.ToString());
            }
            return NetWords.LanAddress(found);
        }
        catch (Exception e)
        {
            Debug.LogWarning("NET this machine's address not found: " + e.Message);
            return null;
        }
    }

    static string Short(Exception e)
    {
        string m = e.Message ?? e.GetType().Name;
        return m.Length > 110 ? m.Substring(0, 110) + "..." : m;
    }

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
        wasJoined = false;
        Status = NetWords.Alone;
    }

    int statusAboard = -1;
    bool statusCoded;
    string statusMade;
    string hereAddress;

    void Update()
    {
        using var cost = Cost.Of("NetSession.Update");
        if (Net == null) return;
        if (Net.IsListening && !Net.IsServer && Net.IsConnectedClient && !wasJoined)
        {
            wasJoined = true;
            Status = NetWords.Joined(joiningTo);
        }
        if (Net.IsServer && (statusAboard != Net.ConnectedClientsIds.Count || statusCoded != (session != null) || !ReferenceEquals(Status, statusMade)))
        {
            statusAboard = Net.ConnectedClientsIds.Count;
            statusCoded = session != null;
            if (session == null && hereAddress == null) hereAddress = LanAddress() ?? "";
            Status = statusMade = session == null ? NetWords.HostingHere(hereAddress.Length > 0 ? hereAddress : null, statusAboard) : NetWords.HostingOnline(session.Code, statusAboard);
        }
        if (reportFile != null && (GameClock.RealSeconds >= nextReport || GameClock.Multiplier > 1f && System.Math.Floor(GameClock.Now * 2.0) != reportedHalf))
        {
            nextReport = GameClock.RealSeconds + 1f;
            reportedHalf = System.Math.Floor(GameClock.Now * 2.0);
            Report();
        }
    }

    void Report()
    {
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.Append(string.Format(inv, "t={0:0.0} {1} listening={2} clients={3} clock={4:0.00} world={5:0.00} hour={6:0.000} times={7:0.0} jumps={8} here={9:0.000}",
            GameClock.RealSeconds, Net.IsServer ? "host" : Net.IsClient ? "client" : "alone", Net.IsListening, Net.IsServer ? Net.ConnectedClientsIds.Count : -1,
            GameClock.Now, GameClock.World, theSky.Here ? theSky.HourAt(GameClock.World) : -1f, GameClock.Multiplier, Castaway.Instance != null ? Castaway.Instance.Jumps : -1, theSky.Here ? theSky.Hour : -1f));
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
            sb.Append(string.Format(inv, " | {0} at ({1:0.00},{2:0.00},{3:0.00}) water={4:0.00} heading={5:0} rudder={6:0} roll={7:0.0} blade={8:0.0} pennant={9:0.0}/{10:0.0}{11}", b.ownRaft ? b.name : b.design.name, b.transform.position.x, b.transform.position.y, b.transform.position.z,
                theSea.HeightAt(b.transform.position), b.transform.eulerAngles.y, b.Rudder != null ? b.Rudder.angle : 0f,
                Mathf.Atan2(b.transform.right.y, b.transform.up.y) * Mathf.Rad2Deg, b.Look.RudderBladeAngle, Mathf.Atan2(b.Rig.PennantPoints.x, b.Rig.PennantPoints.z) * Mathf.Rad2Deg, Mathf.Asin(Mathf.Clamp(-b.Rig.PennantPoints.y, -1f, 1f)) * Mathf.Rad2Deg, b.Stowed ? " stowed" : ""));
        if (theSea.Here)
        {
            var w = theSea.Weather;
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
        var sky = theSky.InScene;
        var eye = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
        if (sky != null)
        {
            sb.Append(string.Format(inv, " storm={0:0.0000} stormnow={1:0.0000}", sky.Here.storm,
                WeatherAhead.At(sky.seed, World.Of(new Vector2(eye.x, eye.z)), GameClock.World, pace, sky.HourShift, sky.Latitude, new WeatherCells.Systems()).storm));
            sb.Append(string.Format(inv, " calm={0:0.0000}", sky.CalmHere));
            sb.Append(string.Format(inv, " sun={0:0.0} windspeed={1:0.00}", Mathf.Asin(Sky.SunDirection(sky.hour, sky.Latitude).y) * Mathf.Rad2Deg, theSea.Here ? theSea.Weather.WindSpeed : -1f));
            sb.Append(string.Format(inv, " fog={0:0.0000} see={1:0.0}", sky.FogHere, sky.SeeHere));
        }
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
            if (b.Afloat.TiedTo != null)
                sb.Append(string.Format(inv, " | {0} tied to post {1} on {2:0.0} m, {3:0.0} m from it", b.design.name, b.Afloat.TiedTo.Index, b.Afloat.TieLength,
                    (b.Afloat.TiedTo.Top - b.transform.TransformPoint(b.Gear.PainterCleat)).magnitude));
        foreach (var s in FindObjectsByType<NetSailor>(FindObjectsSortMode.None))
            if (s.Placed)
                sb.Append(string.Format(inv, " | player {0}{1} at ({2:0.00},{3:0.00},{4:0.00}) on {5}", s.OwnerClientId, s.IsOwner ? " (me)" : "", s.Eyes.x, s.Eyes.y, s.Eyes.z, s.BoatName));
        var v = NetVoice.Instance;
        if (v != null) sb.Append(string.Format(inv, " | voice {0} others={1} placed={2} heard={3:0.0000}", v.Channel != null ? "on" : v.Problem ?? "off", v.Others, v.Placed, v.HeardLevel));
        File.AppendAllText(reportFile, sb + "\n");
    }
}

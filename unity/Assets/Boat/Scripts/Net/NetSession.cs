using System;
using System.Collections.Generic;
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
    public string StartsLike { get; private set; }
    public string JoiningTo => joiningTo;

    NetworkManager Net => NetworkManager.Singleton;
    UnityTransport Transport => Net != null ? Net.GetComponent<UnityTransport>() : null;
    ISession session;
    string joiningTo, refused;
    bool wasJoined;
    string reportFile;
    string injectWav;
    public const float PennantsEvery = 0.25f;

    public float ReportsEvery { get; set; } = 1f;
    float nextReport;
    double reportedHalf = double.NaN;
    int statusAboard = -1;
    bool statusCoded;
    string statusMade;
    string hereAddress;

    static readonly Dictionary<(string flag, string by), Action<GameObject>> Runs = new();

    public static void RunWhenAsked(string flag, Action<GameObject> add) => Runs[(flag, add.Method.DeclaringType?.FullName)] = add;

    public bool Together => Net != null && Net.IsListening;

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

    bool mutedFirst;

    public bool Muted => NetVoice.Instance != null ? NetVoice.Instance.Muted : mutedFirst;

    public MicIs Mic => NetVoice.Instance == null || !NetVoice.Instance.Hears ? MicIs.Off : NetVoice.Instance.Muted ? MicIs.Muted : MicIs.Open;

    public void ToggleMute()
    {
        if (NetVoice.Instance != null) NetVoice.Instance.ToggleMute();
        else mutedFirst = !mutedFirst;
    }

    void IPlayTogether.HostOnline() => _ = HostOnline();

    void IPlayTogether.JoinOnline(string code) => _ = JoinOnline(code);

    void Start()
    {
        reportFile = GivenAfter("-net-report");
        injectWav = GivenAfter("-net-voice-inject");
        foreach (var run in Runs) if (CommandLine.Has(run.Key.flag)) run.Value(gameObject);
        if (CommandLine.Has("-host-local")) Host();
        else if (GivenAfter("-join-address") != null) Join(GivenAfter("-join-address"));
        else if (CommandLine.Has("-host-online")) _ = HostOnline();
        else if (GivenAfter("-join-code") != null) _ = JoinOnline(GivenAfter("-join-code"));
    }

    void Prepare()
    {
        refused = StartsLike = null;
        Net.NetworkConfig.ConnectionData = NetVersion.Data(GameVersion, SameWorld.Sent(CommandLine.Given));
        Net.NetworkConfig.ClientConnectionBufferTimeout = JoinWait.ApprovalSeconds;
        Transport.DisconnectTimeoutMS = JoinWait.SilenceMs;
        Net.ConnectionApprovalCallback = Approve;
        wasJoined = false;
        Net.OnClientDisconnectCallback -= Gone;
        Net.OnClientDisconnectCallback += Gone;
    }

    void Approve(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
    {
        string theirs = NetVersion.Of(request.Payload);
        string mismatch = request.ClientNetworkId == Net.LocalClientId ? null : NetVersion.Refusal(GameVersion, SameWorld.Started(CommandLine.Given, IslandsSent.Made(Shared.IslandsHere?.Invoke() ?? 0L)), request.Payload);
        response.Approved = mismatch == null && Net.ConnectedClientsIds.Count < MaxPlayers;
        response.CreatePlayerObject = true;
        response.Reason = response.Approved ? null : mismatch ?? NetWords.Full(MaxPlayers);
        if (mismatch != null)
        {
            Say(theirs != GameVersion ? NetWords.VersionRefusedHere(theirs, GameVersion) : NetWords.WorldRefusedHere(SameWorld.Told(mismatch).said));
        }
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

    static string GivenAfter(string flag)
    {
        var args = CommandLine.Given;
        int i = Array.IndexOf(args, flag);
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }

    public static string GameVersion => GivenAfter("-net-version") ?? NetNumber.Named(Application.version);

    void Say(string status)
    {
        Status = status;
        Debug.Log("NET STATUS " + Status);
    }

    void SayFailed(string status, Exception e)
    {
        Status = status;
        Debug.LogWarning("NET STATUS " + Status + " (" + Short(e) + ")");
    }

    public void Host()
    {
        if (Together) return;
        Prepare();
        Transport.SetConnectionData("0.0.0.0", Port, "0.0.0.0");
        hereAddress = LanAddress() ?? "";
        Say(Net.StartHost() ? HostingHere(1) : NetWords.HostFailed);
    }

    public void Join(string address)
    {
        if (Together) return;
        Prepare();
        joiningTo = string.IsNullOrWhiteSpace(address) ? "127.0.0.1" : address.Trim();
        Transport.SetConnectionData(joiningTo, Port);
        Say(Net.StartClient() ? NetWords.Joining(joiningTo) : NetWords.JoinAddressFailed(joiningTo));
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
            await LeavesWhatIsOver();
            Prepare();
            await SignIn();
            session = await MultiplayerService.Instance.CreateSessionAsync(new SessionOptions { MaxPlayers = MaxPlayers }.WithRelayNetwork());
            Status = NetWords.HostingOnline(session.Code, 1);
            Debug.Log("NET JOIN CODE " + session.Code);
            _ = StartVoice();
        }
        catch (Exception e)
        {
            SayFailed(NetWords.HostOnlineFailed(FailedWhy(e)), e);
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
            await LeavesWhatIsOver();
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
            SayFailed(NetWords.JoinFailed(code, FailedWhy(e), MaxPlayers), e);
        }
    }

    async Task LeavesWhatIsOver()
    {
        var over = session;
        var voice = NetVoice.Instance;
        if (!JoinWait.LeavesTheOldFirst(Together, over != null, voice != null && voice.Channel != null)) return;
        session = null;
        if (voice != null) await Task.WhenAny(voice.Leave(), Task.Delay(JoinWait.LeavingMs));
        if (over == null) return;
        try
        {
            var leaving = over.LeaveAsync();
            if (await Task.WhenAny(leaving, Task.Delay(JoinWait.LeavingMs)) == leaving) await leaving;
        }
        catch (Exception e)
        {
            Debug.Log("NET the session that was over could not be left: " + Short(e));
        }
        Debug.Log("NET the session that was over is left, and its voices");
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
        bool first = NetVoice.Instance == null;
        var voice = first ? gameObject.AddComponent<NetVoice>() : NetVoice.Instance;
        if (first && mutedFirst) voice.ToggleMute();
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

    string HostingHere(int playing) => NetWords.HostingHere(hereAddress.Length > 0 ? hereAddress : null, playing);

    static string LanAddress()
    {
        try
        {
            var found = new List<string>();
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
            Status = statusMade = session == null ? HostingHere(statusAboard) : NetWords.HostingOnline(session.Code, statusAboard);
        }
        if (reportFile != null && (GameClock.RealSeconds >= nextReport || GameClock.Multiplier > 1f && Math.Floor(GameClock.Now * 2.0) != reportedHalf))
        {
            nextReport = GameClock.RealSeconds + ReportsEvery;
            reportedHalf = Math.Floor(GameClock.Now * 2.0);
            NetReport.Write(reportFile, Net, theSky, theSea);
        }
    }
}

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
//   -net-voice-inject <wav> a recording (48 kHz) played into this machine's voice, for a test with no one to speak
//   -net-test-*         each two-player test names its own switch where it is written, and NetSession starts
//                          the ones asked for (NetTests, R03); net.mjs lists which each of its modes passes
public class NetSession : MonoBehaviour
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
    string injectWav;
    float nextReport;

    public bool Together => Net != null && Net.IsListening;
    public bool Hosting => Net != null && Net.IsServer;

    void Awake() => Instance = this;

    void Start()
    {
        var args = Environment.GetCommandLineArgs();
        string Arg(string name)
        {
            int i = Array.IndexOf(args, name);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        }
        reportFile = Arg("-net-report");
        injectWav = Arg("-net-voice-inject");
        NetTests.StartAsked(gameObject, args);
        if (Array.IndexOf(args, "-host-local") >= 0) Host();
        else if (Arg("-join-address") != null) Join(Arg("-join-address"));
        else if (Array.IndexOf(args, "-host-online") >= 0) _ = HostOnline();
        else if (Arg("-join-code") != null) _ = JoinOnline(Arg("-join-code"));
    }

    void Prepare()
    {
        Net.ConnectionApprovalCallback = (request, response) =>
        {
            response.Approved = Net.ConnectedClientsIds.Count < MaxPlayers;
            response.CreatePlayerObject = true;
            response.Reason = response.Approved ? null : "the crew is full";
        };
        Net.OnClientDisconnectCallback -= Gone;
        Net.OnClientDisconnectCallback += Gone;
    }

    void Gone(ulong id)
    {
        if (Net != null && !Net.IsServer && id == Net.LocalClientId) Status = string.IsNullOrEmpty(Net.DisconnectReason) ? "the host is gone" : Net.DisconnectReason;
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

    void Update()
    {
        using var cost = Cost.Of("NetSession.Update");
        if (Net == null) return;
        if (Net.IsListening && !Net.IsServer && Net.IsConnectedClient && !Status.StartsWith("joined")) Status = "joined";
        if (Net.IsServer && session == null) Status = $"hosting here (port {Port}), {Net.ConnectedClientsIds.Count} aboard";
        else if (Net.IsServer) Status = $"hosting: join code {session.Code}, {Net.ConnectedClientsIds.Count} aboard";
        if (reportFile != null && Time.realtimeSinceStartup >= nextReport)
        {
            nextReport = Time.realtimeSinceStartup + 1f;
            Report();
        }
    }

    // What this machine sees, a line a second (for a test of two copies: do they agree?).

    void Report()
    {
        var sb = new StringBuilder();
        NetTests.Report(sb);
        File.AppendAllText(reportFile, sb + "\n");
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register()
    {
        NetTests.Reports(100, sb =>
        {
            var net = NetworkManager.Singleton;
            sb.Append(string.Format(CultureInfo.InvariantCulture, "t={0:0.0} {1} listening={2} clients={3} clock={4:0.00} world={5:0.00}",
                Time.realtimeSinceStartup, net.IsServer ? "host" : net.IsClient ? "client" : "alone", net.IsListening, net.IsServer ? net.ConnectedClientsIds.Count : -1,
                GameClock.Now, GameClock.World));
        });
        NetTests.Reports(120, sb => sb.Append(string.Format(CultureInfo.InvariantCulture, " times={0:0.0}", GameClock.Multiplier)));
        NetTests.Reports(600, sb =>
        {
            foreach (var s in FindObjectsByType<NetSailor>(FindObjectsSortMode.None))
                sb.Append(string.Format(CultureInfo.InvariantCulture, " | player {0}{1} at ({2:0.00},{3:0.00},{4:0.00}) on {5}", s.OwnerClientId, s.IsOwner ? " (me)" : "", s.Eyes.x, s.Eyes.y, s.Eyes.z, s.BoatName));
        });
        NetTests.Reports(700, sb =>
        {
            var v = NetVoice.Instance;
            if (v != null) sb.Append(string.Format(CultureInfo.InvariantCulture, " | voice {0} others={1} placed={2} heard={3:0.0000}", v.Channel != null ? "on" : v.Problem ?? "off", v.Others, v.Placed, v.HeardLevel));
        });
    }
}

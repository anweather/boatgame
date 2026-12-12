using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the autopilot peg (B253) and the world's switches (B254) worked by a joiner (T49; tools/make/net.mjs <folder> 120 local switches, the switches guard), on both copies (-net-test-switches; NetSession adds it). Both begin aboard the raft; the host lays it 600 m off the village's dock, facing away from the land, and comes aboard, and the joiner boards it. The joiner then lashes the peg, strikes the gong, makes an offering at the storm shrine, touches the calm stone and lets the peg go, a few seconds apart. Twice a second of the shared clock each copy logs a NET SWITCHES line: the hour, whether the raft is pegged and the heading it holds, and how many times it has heard each switch.
public class NetSwitchesTest : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-switches", go => go.AddComponent<NetSwitchesTest>());
    }

    public const float Lays = 12f, Boards = 16f, Pegs = 22f, Gong = 28f, Storm = 34f, Calm = 40f, LetsGo = 46f;

    double nextLog;
    int step;

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static int Heard(WorldSwitch.Kind k)
    {
        var w = WorldSwitch.Of(k);
        return w != null ? w.Heard : -1;
    }

    void Update()
    {
        using var cost = Cost.Of("NetSwitchesTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        if (Net == null || !Net.IsListening || s == null || raft == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            var p = raft.transform.position;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SWITCHES clock={0:0.0} {1} hour={2:0.00} pegged={3} heading={4:0} holds={5:0} aboard={6} gong={7} storm={8} calm={9} raft=({10:0.0},{11:0.0})",
                System.Math.Round(GameClock.Now * 2.0) / 2.0, host ? "host" : "joiner", theSky.Here ? theSky.Hour : -1f, raft.Helm.Pegged ? 1 : 0, PegPlan.Heading(raft.transform.forward), raft.Helm.PegHeading,
                s.boat == raft ? 1 : 0, Heard(WorldSwitch.Kind.Gong), Heard(WorldSwitch.Kind.Storm), Heard(WorldSwitch.Kind.Calm), p.x, p.z));
        }
        if (host)
        {
            if (step == 0 && GameClock.Time > Lays && Village.Instance != null)
            {
                Lay(raft);
                s.Board(raft, raft.transform.TransformPoint(new Vector3(0f, 0f, 0.6f)));
                step = 1;
            }
            return;
        }
        if (step == 0 && GameClock.Time > Boards)
        {
            s.Board(raft, raft.transform.TransformPoint(new Vector3(0f, 0f, -0.6f)));
            Said("boards the raft");
        }
        else if (step == 1 && GameClock.Time > Pegs)
        {
            raft.Sharing.AskPeg();
            Said("lashes the peg");
        }
        else if (step == 2 && GameClock.Time > Gong) Work(WorldSwitch.Kind.Gong, "strikes the gong");
        else if (step == 3 && GameClock.Time > Storm) Work(WorldSwitch.Kind.Storm, "makes an offering at the storm shrine");
        else if (step == 4 && GameClock.Time > Calm) Work(WorldSwitch.Kind.Calm, "touches the calm stone");
        else if (step == 5 && GameClock.Time > LetsGo)
        {
            raft.Sharing.AskPeg();
            Said("lets the peg go");
        }
    }

    void Work(WorldSwitch.Kind k, string what)
    {
        var w = WorldSwitch.Of(k);
        if (w != null) w.Work();
        Said(what + (w != null ? "" : " (not built)"));
    }

    void Said(string what)
    {
        step++;
        Debug.Log("NET SWITCHES joiner " + what);
    }

    static void Lay(Boat raft)
    {
        var home = IslandPlan.Home(Village.Instance.seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
        var at = Village.Instance.DockHead + way * 600f;
        at.y = 0.2f;
        var turn = Quaternion.LookRotation(way, Vector3.up);
        raft.Afloat.MakeFast(null, 0f);
        raft.Anchor.Stow();
        raft.Sail.set = 0f;
        raft.Body.position = at;
        raft.Body.rotation = turn;
        raft.transform.SetPositionAndRotation(at, turn);
        raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
        raft.Afloat.LayOnSeaAgain();
        if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(at, turn);
        Debug.Log("NET SWITCHES the host lays the raft 600 m off the village's dock, facing away, and comes aboard");
    }
}

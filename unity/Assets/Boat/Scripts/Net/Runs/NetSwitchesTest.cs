using System.Globalization;
using UnityEngine;

// A test of the autopilot peg (B253) and the world's switches (B254) worked by a joiner (T49; tools/make/net.mjs <folder> 120 local switches, the switches guard), on both copies (-net-test-switches; NetSession adds it). Both begin aboard the raft; the host lays it 600 m off the village's dock, facing away from the land, and comes aboard, and the joiner boards it. The joiner then lashes the peg, strikes the gong, makes an offering at the storm shrine, touches the calm stone and lets the peg go, a few seconds apart. Twice a second of the shared clock each copy logs a NET SWITCHES line: the hour, whether the raft is pegged and the heading it holds, and how many times it has heard each switch.
public class NetSwitchesTest : NetRun
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun() => NetSession.RunWhenAsked("-net-test-switches", go => go.AddComponent<NetSwitchesTest>());

    public const float Lays = 12f, Boards = 16f, Pegs = 22f, Gong = 28f, Storm = 34f, Calm = 40f, LetsGo = 46f;

    double nextLog;
    int step;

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
        if (!InSession || s == null || raft == null || HostAlone) return;
        bool host = Net.IsServer;
        if (GameClock.Time > 8f && Due(ref nextLog, EachHalfSecond))
        {
            var p = raft.transform.position;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SWITCHES clock={0:0.0} {1} hour={2:0.00} pegged={3} heading={4:0} holds={5:0} aboard={6} gong={7} storm={8} calm={9} raft=({10:0.0},{11:0.0})",
                ToHalfSecond, Named(host), theSky.Here ? theSky.Hour : -1f, raft.Helm.Pegged ? 1 : 0, PegPlan.Heading(raft.transform.forward), raft.Helm.PegHeading,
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
        var way = RunPlaces.Seaward(Village.Instance.seed);
        var at = Village.Instance.DockHead + way * 600f;
        at.y = RunPlaces.Afloat;
        RunBoats.LayRiding(raft, at, Quaternion.LookRotation(way, Vector3.up));
        Debug.Log("NET SWITCHES the host lays the raft 600 m off the village's dock, facing away, and comes aboard");
    }
}

using System.Globalization;
using System.Text;
using Unity.Netcode;
using UnityEngine;

// A test of flax shared by two players (B09; tools/make/net.mjs <folder> 90 local flax), on both copies (-net-test-flax; NetSession adds it). Both begin wrecked; once the joiner is in, the host jumps to the flax (both aboard the raft off the first island it grows on). The joiner then stands ashore by the stand, pulls a bundle, comes aboard with it and lets it go looking at the deck; the host stands still. Twice a second each copy logs a NET FLAX line: the stand's bundles left, and every bundle's state, holder and place on the raft.
public class NetFlaxTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-flax", go => go.AddComponent<NetFlaxTest>());
    }

    float stepAt, nextLog;
    int step;
    string doing = "waiting for the other";

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    void Update()
    {
        using var cost = Cost.Of("NetFlaxTest.Update");
        var cast = Castaway.Instance;
        var s = Sailor.Mine;
        var things = LooseThings.Instance;
        if (Net == null || !Net.IsListening || cast == null || s == null || things == null || !cast.Begun || cast.Waiting) return;
        bool host = Net.IsServer;
        if (GameClock.Time >= nextLog && step > 0)
        {
            nextLog = GameClock.Time + 0.5f;
            Log(host, things);
        }
        if (GameClock.Time < stepAt) return;
        var isle = Flax.FirstIsland(Village.Instance != null ? Village.Instance.seed : 1);
        Flax.Landing(isle, out var stand, out var water);
        var raft = Raft();
        switch (step)
        {
            case 0:
                if (host ? Net.ConnectedClientsIds.Count < 2 || !cast.CanSkip : !Net.IsConnectedClient) return;
                Next(6f, "both in");
                break;
            case 1:
                if (host)
                {
                    cast.SkipToFlax();
                    s.TestLook(() => null);
                    Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET FLAX the host jumps to the flax at clock {0:0.00}", GameClock.Now));
                }
                Next(10f, "at the flax");
                break;
            case 2:
                if (host || raft == null || s.boat != raft || FlaxStand.All.Count == 0 || Islands.Instance == null || !Islands.Instance.Ready) return;
                {
                    var to = new Vector3(stand.x - water.x, 0f, stand.z - water.z).normalized;
                    var at = stand - to * 1.2f;
                    at.y = isle.Height(new Vector2(at.x, at.z));
                    s.Strand(at, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg);
                    FlaxStand near = null;
                    foreach (var st in FlaxStand.All) if (near == null || (st.transform.position - stand).sqrMagnitude < (near.transform.position - stand).sqrMagnitude) near = st;
                    s.TestLook(() => near.Look);
                }
                Next(1.5f, "ashore by the stand");
                break;
            case 3:
                s.TestClose(true);
                Next(2f, "pulls a bundle");
                break;
            case 4:
                if (things.InHand(0) == null) return;
                s.Board(raft, raft.transform.position);
                s.TestLook(() => raft.transform.TransformPoint(new Vector3(0.35f, 0.1f, 0.9f)));
                s.TestClose(true);
                Next(2f, "aboard with it");
                break;
            case 5:
                s.TestClose(false);
                Next(1f, "lets it go on the deck");
                break;
            case 6:
                s.TestLook(() => null);
                Next(1f, "done: watching");
                break;
        }
    }

    void Next(float seconds, string what)
    {
        step++;
        stepAt = GameClock.Time + seconds;
        doing = what;
        Debug.Log("NET FLAX " + (Net.IsServer ? "host" : "joiner") + " " + what);
    }

    void Log(bool host, LooseThings things)
    {
        var inv = CultureInfo.InvariantCulture;
        var raft = Raft();
        var sb = new StringBuilder();
        int left = -1;
        var isle = Flax.FirstIsland(Village.Instance != null ? Village.Instance.seed : 1);
        if (Flax.Landing(isle, out var stand, out _))
            foreach (var st in FlaxStand.All)
                if ((st.transform.position - stand).sqrMagnitude < 4f) left = st.Left;
        sb.Append(string.Format(inv, "NET FLAX clock={0:0.00} {1} doing={2} | left={3} aboard={4} | bundles", GameClock.Now, host ? "host" : "joiner", doing.Replace(' ', '_'), left, raft != null ? things.Count(LooseKind.Flax, LooseState.Aboard, raft) : -1));
        foreach (var x in things.All)
        {
            if (x == null || !x.OneHanded) continue;
            var p = x.State == LooseState.Aboard ? x.transform.localPosition : x.transform.position;
            sb.Append(string.Format(inv, " {0}:{1}:{2}@{3:0.00},{4:0.00},{5:0.00}", x.Id, x.State, x.State == LooseState.Held ? x.Who : -1, p.x, p.y, p.z));
        }
        Debug.Log(sb.ToString());
    }
}

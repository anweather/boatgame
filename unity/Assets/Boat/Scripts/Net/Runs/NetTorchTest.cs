using System.Globalization;
using System.Text;
using Unity.Netcode;
using UnityEngine;

// A test of a torch with two players (B83; tools/make/net.mjs <folder> 120 local torch), on both copies (-net-test-torch; NetSession adds it). Once the joiner is in, the host moves the hour on to the night. The joiner takes the lit torch from the dock's post, carries it aboard the raft, lets it go over the side (out in the water), takes a spare from the rack by the fire, holds it to the fire (lit) and stands it in the ground. Then the host saves, puts that torch out and moves it, and loads. Twice a second of the shared clock each copy logs a NET TORCH line: every torch's state, place in a holder, flame and where it is.
public class NetTorchTest : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-torch", go => go.AddComponent<NetTorchTest>());
    }

    const int DockTorch = Torches.FirstId, Spare = Torches.FirstId + Torches.OnPosts;

    float stepAt;
    double nextLog;
    int step, hostStep;

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static Torch Find(int id)
    {
        var x = LooseThings.Instance != null ? LooseThings.Instance.Find(id) : null;
        return x != null ? x.GetComponent<Torch>() : null;
    }

    static Vector3 Ground(Vector3 p, int seed)
    {
        p.y = Mathf.Max(IslandPlan.Home(seed).Height(new Vector2(p.x, p.z)), 0f);
        return p;
    }

    static float Yaw(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;

    static Vector3 Flat(Vector3 v) => new(v.x, 0f, v.z);

    void Update()
    {
        using var cost = Cost.Of("NetTorchTest.Update");
        var s = Sailor.Mine;
        var village = Village.Instance;
        var raft = Raft();
        if (Net == null || !Net.IsListening || s == null || village == null || raft == null || Torch.All.Count < Torches.Places) return;
        bool host = Net.IsServer;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            Log(host);
        }
        if (host)
        {
            Host(village);
            return;
        }
        if (GameClock.Time < stepAt || !Net.IsConnectedClient) return;
        Joiner(s, village, raft);
    }

    void Host(Village village)
    {
        if (Net.ConnectedClientsIds.Count < 2 || GameClock.Time < stepAt) return;
        var sky = theSky;
        switch (hostStep)
        {
            case 0:
                if (GameClock.Time < 12f || !sky.Here) return;
                sky.ShiftHour(Mathf.Repeat(22f - sky.Hour, 24f));
                HostNext(2f, "moves the hour on to the night");
                break;
            case 1:
                {
                    var t = Find(Spare);
                    if (t == null || t.Thing.State != LooseState.Stood || t.Thing.Slot >= 0 || !t.Burning) return;
                    FindFirstObjectByType<PauseMenu>().SaveNow();
                    HostNext(3f, "saves");
                }
                break;
            case 2:
                {
                    var t = Find(Spare);
                    LooseThings.Instance.Stand(t.Thing, -1, t.transform.position + Vector3.up * 2f, t.transform.rotation);
                    t.Flame = 0f;
                    HostNext(3f, "puts the spare out and moves it");
                }
                break;
            case 3:
                FindFirstObjectByType<PauseMenu>().LoadNow();
                HostNext(1f, "loads");
                break;
        }
    }

    void Joiner(Sailor s, Village village, Boat raft)
    {
        int seed = village.seed;
        switch (step)
        {
            case 0:
                if (GameClock.Time < 20f || !Torches.LitByTheVillage(theSky.Hour)) return;
                {
                    var t = Find(DockTorch);
                    var p = t.transform.position;
                    var feet = p + Flat(village.DockHead - p).normalized * 0.9f;
                    feet.y = village.DockHead.y;
                    s.Strand(feet, Yaw(Flat(p - feet)));
                    s.TestLook(() => Find(DockTorch).transform.position);
                }
                Next(1.5f, "at the dock's lit torch");
                break;
            case 1:
                s.TestHands(true, false);
                Next(1.5f, "takes it");
                break;
            case 2:
                {
                    s.Board(raft, raft.transform.position);
                    var ahead = raft.transform.position + raft.transform.forward * 8f;
                    s.TestLookAndHold(() => ahead);
                }
                Next(3f, "carries it aboard the raft");
                break;
            case 3:
                {
                    float half = HullShape.HalfWidth(raft.design, 0f);
                    s.Board(raft, raft.transform.TransformPoint(new Vector3(half * 0.95f, 0f, 0f)));
                    var out_ = raft.transform.TransformPoint(new Vector3(half + 12f, 0f, 0f)) + Vector3.up * 0.6f;
                    s.TestLookAndHold(() => out_);
                }
                Next(1.5f, "at the raft's side");
                break;
            case 4:
                s.TestHands(false, false);
                Next(3f, "lets it go over the side");
                break;
            case 5:
                {
                    var t = Find(Spare);
                    var p = t.transform.position;
                    var feet = Ground(p - Flat(p - village.Hearth).normalized * 0.7f, seed);
                    s.Strand(feet, Yaw(Flat(p - feet)));
                    s.TestLook(() => Find(Spare).transform.position);
                }
                Next(1.5f, "at the rack of spares");
                break;
            case 6:
                s.TestHands(true, false);
                Next(1.5f, "takes a spare");
                break;
            case 7:
                {
                    var to = Flat(village.Hearth - s.transform.position).normalized;
                    s.Strand(Ground(village.Hearth - to, seed), Yaw(to));
                    s.TestLookAndHold(() => Village.Instance.Hearth);
                }
                Next(3f, "holds it to the fire");
                break;
            case 8:
                {
                    var away = Flat(village.DockHead - village.Hearth).normalized;
                    var feet = Ground(village.Hearth + away * 5f, seed);
                    s.Strand(feet, Yaw(away));
                    var down = feet + away * 1.4f;
                    s.TestLookAndHold(() => down);
                }
                Next(1.5f, "walks away from the fire");
                break;
            case 9:
                s.TestHands(false, false);
                Next(1f, "stands it in the ground");
                break;
            case 10:
                s.TestLook(() => null);
                Next(1f, "done: watching");
                break;
        }
    }

    void Next(float seconds, string what)
    {
        step++;
        stepAt = GameClock.Time + seconds;
        Debug.Log("NET TORCH the joiner " + what);
    }

    void HostNext(float seconds, string what)
    {
        hostStep++;
        stepAt = GameClock.Time + seconds;
        Debug.Log("NET TORCH the host " + what);
    }

    static void Log(bool host)
    {
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.Append(string.Format(inv, "NET TORCH clock={0:0.0} {1}", System.Math.Round(GameClock.Now * 2.0) / 2.0, host ? "host" : "joiner"));
        var all = new System.Collections.Generic.List<Torch>(Torch.All);
        all.Sort((a, b) => a.Thing.Id.CompareTo(b.Thing.Id));
        foreach (var t in all)
        {
            var p = t.transform.position;
            sb.Append(string.Format(inv, " {0}:{1}:{2}:{3:0.00}:{4:0.00},{5:0.00},{6:0.00}", t.Thing.Id, t.Thing.State, t.Thing.Slot, t.Flame, p.x, p.y, p.z));
        }
        Debug.Log(sb.ToString());
    }
}

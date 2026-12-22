using Unity.Netcode;
using UnityEngine;

public class NetFarTest : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public static readonly Vector3 StormPlace = new(12160f, 0f, 21115f);
    public const double StormOverhead = 111410.0, Ripened = 90.0, Measured = 150.0, Every = 5.0;

    bool swap, laid, settled;
    double nextLog = double.NaN;
    float cpuFrom = float.NaN;
    int framesFrom;
    double processFrom;

    void LogCpu(bool host)
    {
        float now = GameClock.RealSeconds;
        double process = System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;
        if (!float.IsNaN(cpuFrom) && now - cpuFrom >= (float)Every)
        {
            float took = now - cpuFrom;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "NET FAR CPU {0} {1}: {2:0.0} ms a frame, the process {3:0}% of one core, raft run {4}",
                host ? "host" : "joiner", laid || settled ? "apart" : "together", 1000f * took / Mathf.Max(1, GameClock.Frame - framesFrom), 100.0 * (process - processFrom) / took, Raft() is { remote: false } ? "here" : "elsewhere"));
        }
        if (float.IsNaN(cpuFrom) || now - cpuFrom >= (float)Every)
        {
            cpuFrom = now;
            framesFrom = GameClock.Frame;
            processFrom = process;
        }
    }

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        var args = CommandLine.Given;
        if (System.Array.IndexOf(args, "-net-test-far") < 0) return;
        var go = new GameObject("Net far test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetFarTest>().swap = System.Array.IndexOf(args, "-net-test-far-swap") >= 0;
    }

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    void Lay(Boat raft)
    {
        GameClock.MoveWorldTo(Target);
        var at = StormPlace;
        at.y = theSea.Here ? theSea.Level + 0.3f : 0.3f;
        var body = raft.GetComponent<Rigidbody>();
        raft.transform.SetPositionAndRotation(at, Quaternion.identity);
        if (body != null)
        {
            body.position = at;
            body.rotation = Quaternion.identity;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
        if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(at, Quaternion.identity);
        Debug.Log($"NET FAR the host laid the raft at {at:F0} and moved the world's clock to {GameClock.World:F1} s");
    }

    double Target => StormOverhead + Ripened;

    void Update()
    {
        using var cost = Cost.Of("NetFarTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        if (Net == null || !Net.IsListening || s == null || raft == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        bool stormy = host == swap;
        LogCpu(host);
        if (GameClock.Time < 14f) return;
        if (host && !laid)
        {
            laid = true;
            var dock = Village.Instance != null ? Village.Instance.DockHead : Vector3.zero;
            var landing = new[] { LeapPlanned.Flat(StormPlace), LeapPlanned.Flat(dock) };
            if (NetWorld.Instance != null) NetWorld.Instance.LeapPlannedEverywhere(Target, landing, () => Lay(raft));
            else Lay(raft);
        }
        if (!settled && GameClock.World > Target - 30.0 && (raft.transform.position - StormPlace).magnitude < 200f)
        {
            settled = true;
            if (stormy) s.TestTake(Grip.Tiller, Vector2.zero);
            else if (Village.Instance != null) s.Strand(Village.Instance.DockHead + Vector3.up * 0.2f, 0f);
            Debug.Log($"NET FAR {(host ? "host" : "joiner")} {(stormy ? "holds on aboard in the storm" : "stands on the village's dock")}");
            nextLog = System.Math.Ceiling(GameClock.World / Every) * Every;
        }
        if (!settled || double.IsNaN(nextLog) || GameClock.World < nextLog || GameClock.World > Target + Measured + 1.0) return;
        nextLog += Every;
        Log(host, s, raft);
    }

    static void Log(bool host, Sailor s, Boat raft)
    {
        var sea = SeaInScene.Handed.InScene;
        var sky = SkyInScene.Handed;
        var p = raft.transform.position;
        float tilt = Vector3.Angle(raft.transform.up, Vector3.up);
        float bank = sea != null ? sea.Waves.SignificantHeight : 0f;
        float rough = sea != null ? sea.Rough(p) : 1f;
        float storm = sky.Here && sky.HasStorms ? sky.StormAt(new Vector2(p.x, p.z)) : -1f;
        var eye = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
        float water = sea != null ? sea.HeightAt(p) : 0f;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "NET FAR {0} world={1:0.0} raft={2:0.00},{3:0.00},{4:0.00} tilt={5:0.0} water={6:0.00} hsRaft={7:0.00} hsHere={8:0.00} rough={9:0.00} stormAtRaft={10:0.00} eye={11:0},{12:0} aboard={13} remote={14}",
            host ? "host" : "joiner", GameClock.World, p.x, p.y, p.z, tilt, water, bank * rough, bank, rough, storm, eye.x, eye.z, s.Aboard ? 1 : 0, raft.remote ? 1 : 0));
    }
}

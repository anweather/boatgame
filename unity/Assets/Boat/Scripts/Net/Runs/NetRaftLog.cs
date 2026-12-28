using System.Globalization;
using System.IO;
using System.Text;
using Unity.Netcode;
using UnityEngine;

// The raft's place on this copy in every frame with a network tick, as that frame draws her and as she stood in Update before it moved her (was), for setting two copies side by side by the shared clock (B386, #1772; -net-raft-log <file>, off unless asked; tools/make/net.mjs --raft-log).
[DefaultExecutionOrder(1000)]
public class NetRaftLog : NetRun
{
    readonly StringBuilder lines = new();
    string file;
    float flushAt;
    int fixedSteps;
    NetworkTickSystem ticking;
    bool ticked;
    Vector3 was;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        var args = CommandLine.Given;
        int at = System.Array.IndexOf(args, "-net-raft-log");
        if (at < 0 || at + 1 >= args.Length) return;
        var go = new GameObject("Net raft log");
        DontDestroyOnLoad(go);
        go.AddComponent<NetRaftLog>().file = args[at + 1];
        File.WriteAllText(args[at + 1], "");
    }

    void FixedUpdate()
    {
        using var cost = Cost.Of("NetRaftLog.FixedUpdate");
        fixedSteps++;
    }

    void Update()
    {
        using var cost = Cost.Of("NetRaftLog.Update");
        if (ticking == null && Net != null && Net.IsListening && Net.NetworkTickSystem != null)
        {
            ticking = Net.NetworkTickSystem;
            ticking.Tick += OnTick;
        }
        var raft = Raft();
        if (raft != null) was = raft.transform.position;
        if (GameClock.RealSeconds >= flushAt && lines.Length > 0)
        {
            File.AppendAllText(file, lines.ToString());
            lines.Clear();
            flushAt = GameClock.RealSeconds + 1f;
        }
    }

    void OnTick() => ticked = true;

    void LateUpdate()
    {
        using var cost = Cost.Of("NetRaftLog.LateUpdate");
        if (!ticked) return;
        ticked = false;
        var raft = Raft();
        if (raft == null || Net == null) return;
        var p = raft.transform.position;
        var body = raft.Body;
        lines.Append(string.Format(CultureInfo.InvariantCulture, "RAFT real={0:0.000} frame={1} took={2:0.000} fixed={3} clock={4:0.000} server={5} local={6} {7} at ({8:0.000},{9:0.000},{10:0.000}) heading={11:0.00} speed={12:0.000} kinematic={13} resting={14} heardago={15:0.000} was=({16:0.000},{17:0.000},{18:0.000})\n",
            GameClock.RealSeconds, GameClock.Frame, GameClock.FrameTookSeconds, fixedSteps, GameClock.Now, Net.ServerTime.Tick, Net.LocalTime.Tick, Copy,
            p.x, p.y, p.z, raft.transform.eulerAngles.y, body != null ? body.linearVelocity.magnitude : -1f, body != null && body.isKinematic, raft.Afloat.Resting, NetWorld.Instance != null ? NetWorld.Instance.HostHeardAgo : -1.0, was.x, was.y, was.z));
    }

    void OnDestroy()
    {
        if (ticking != null) ticking.Tick -= OnTick;
        if (file != null && lines.Length > 0) File.AppendAllText(file, lines.ToString());
    }
}

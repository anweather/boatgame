using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A fishing line out before a friend joins (B442; tools/make/net.mjs <folder> 110 local linelate, -net-test-line): the host throws the raft's line out alone, the joiner comes 40 s later, logs when its machine first shows the line out, then pulls the coil, which must haul it in on both.
public class NetLineTest : MonoBehaviour
{
    public const float ThrowsAt = 14f, PullsAfterSeen = 3f, PullsAnywayAfter = 15f, ShowsWithin = 6f, HooksAt = 22f;

    static readonly bool Bite = CommandLine.Has("-net-test-line-bite");
    bool hooked;

    bool thrown, pulled;
    float joinedAt = -1f, seenAt = -1f;
    double nextLog;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (!CommandLine.Has("-net-test-line")) return;
        var go = new GameObject("Net line test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetLineTest>();
    }

    void Update()
    {
        using var cost = Cost.Of("NetLineTest.Update");
        var s = Sailor.Mine;
        var lines = TrailedLines.Here;
        if (Net == null || !Net.IsListening || s == null || s.boat == null || lines == null) return;
        bool host = Net.IsServer;
        var line = lines.LineOf(s.boat);
        if (line == null) return;
        float t = GameClock.Time;
        if (host && !thrown && t >= ThrowsAt)
        {
            thrown = true;
            lines.Pull(line.key);
            Debug.Log($"NET LINE the host throws the line out from {line.key}, alone");
        }
        if (Bite && host && thrown && !hooked && t >= HooksAt && line.trailed)
        {
            hooked = true;
            line.core.Hook();
            Debug.Log($"NET LINE a fish takes the host's hook on {line.key}");
        }
        if (!host && !Bite)
        {
            if (joinedAt < 0f) joinedAt = t;
            if (seenAt < 0f && line.trailed)
            {
                seenAt = t;
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LINE the joiner's machine shows the line out {0:0.0} s after it joined (baited={1})", seenAt - joinedAt, line.baited));
            }
            if (!pulled && (seenAt >= 0f && t - seenAt >= PullsAfterSeen || t - joinedAt >= PullsAnywayAfter))
            {
                pulled = true;
                Debug.Log($"NET LINE the joiner pulls the coil, its machine showing the line {(line.trailed ? "out" : "in")}");
                lines.Pull(line.key);
            }
        }
        if (GameClock.Now < nextLog) return;
        nextLog = System.Math.Floor(GameClock.Now + 1.0);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LINE {0} t={1:0.0} {2} trailed={3} baited={4} hooked={6} players={5}", host ? "host" : "joiner", t, line.key, line.trailed, line.baited, host ? Net.ConnectedClientsIds.Count : 0, line.HookedShown));
    }
}

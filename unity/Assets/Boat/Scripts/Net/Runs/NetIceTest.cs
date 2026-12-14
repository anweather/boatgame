using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// A test of the ice broken playing together (W07, D19; tools/make/net.mjs <folder> 70 local ice), on both copies (-net-test-ice; it adds itself). The joiner casts a meteor at the ice wall's face (its cast goes to the keeper, who lands it and sends it to everyone), then the host casts one at the nearest berg before the wall; each copy logs the ice it holds (IceBreaks' text): both must hold the same bite and the same shattered berg. With -net-test-ice-late (W27, net.mjs icelate) the host casts both alone before anyone joins, and the joiner, come later, logs what it holds 5 s after it holds the host's broken ice, or a minute after it joined with none: the host's bites and shatter, sent with the join (NetWorld.IceAskRpc), none struck on its own copy.
public class NetIceTest : MonoBehaviour
{
    const double Begin = 20.0;
    const float WallX = -105952f;

    int step;
    double joinedAt = double.NaN;
    static readonly bool Late = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-ice-late") >= 0;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-ice") < 0) return;
        var go = new GameObject("Net ice test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetIceTest>();
    }

    void Update()
    {
        using var cost = Cost.Of("NetIceTest.Update");
        if (Net == null || !Net.IsListening || !FarFaces.Filled || Meteors.Here == null) return;
        bool host = Net.IsServer;
        if (Late && !host)
        {
            if (double.IsNaN(joinedAt)) joinedAt = GameClock.Now;
            if (step == 0 && (IceBreaks.Bites.Count + IceBreaks.Shatters.Count > 0 && GameClock.Now - joinedAt > 5.0 || GameClock.Now - joinedAt > 60.0))
            {
                Debug.Log($"NET ICE joiner holds {IceBreaks.Bites.Count} bites, {IceBreaks.Shatters.Count} shattered, {IceStrikes.Bitten + IceStrikes.Shattered} struck here: {IceBreaks.Text()}");
                step = 3;
            }
            return;
        }
        if (host && !Late && Net.ConnectedClientsIds.Count < 2 && step == 0) return;
        double t = GameClock.Now - Begin;
        if (t < 0) return;
        int seed = FarFaces.Islands.Seed;
        if (step == 0)
        {
            if (!host || Late)
            {
                var aim = new Vector3(WallX, 30f, IceWall.FaceZ(seed, WallX) - 1f);
                Meteors.Here.Cast(aim + new Vector3(0f, 0f, -90f), aim);
                Debug.Log($"NET ICE the {(host ? "host" : "joiner")} casts at the ice wall's face at ({aim.x:0.0}, {aim.z:0.0})");
            }
            step = 1;
            return;
        }
        if (step == 1 && t > 10.0)
        {
            if (host)
            {
                var list = new List<IceDrift.Piece>();
                var at = new Vector2(WallX + 3000f, IceWall.Line - 1500f);
                double now = GameClock.World + 2.0;
                IceDrift.Near(seed, at, now, 1500f, null, list, IceBreaks.SeenNow(seed, at.x, 2000f, now));
                foreach (var p in list)
                {
                    if (p.kind != IceDrift.Kind.Berg) continue;
                    var aim = new Vector3(IceDrift.XAt(p.u, now), 0f, p.z);
                    Meteors.Here.Cast(aim + new Vector3(0f, 0f, -90f), aim);
                    Debug.Log($"NET ICE the host casts at a berg {p.size:0.0} m across at ({aim.x:0.0}, {aim.z:0.0})");
                    break;
                }
            }
            step = 2;
            return;
        }
        if (step == 2 && t > 22.0)
        {
            Debug.Log($"NET ICE {(host ? "host" : "joiner")} holds {IceBreaks.Bites.Count} bites, {IceBreaks.Shatters.Count} shattered: {IceBreaks.Text()}");
            step = 3;
        }
    }
}

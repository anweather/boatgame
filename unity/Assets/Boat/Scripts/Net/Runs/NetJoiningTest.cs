using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of a joiner playing on while "Joining..." (#1385; tools/make/net.mjs <folder> 90 local joining), on the joiner alone (-net-test-joining; NetSession adds it): net.mjs starts the joiner first and the host 45 s later, so the joiner's client listens for a host that is not there yet. Every 2 s of real time while it is still joining (listening, not the host, the shared world not spawned here) and its gong is made, it strikes the gong as a hand does (WorldSwitch.Work) at most five times, saying who it plays as and whether the strike worked here or threw (before #1385 it counted as crew and sent the strike through a shared world not yet spawned: Netcode's RpcException); once joined it says so with its roles then.
public class NetJoiningTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-joining", go => go.AddComponent<NetJoiningTest>());
    }

    public const float StrikesEvery = 2f;
    public const int StrikesMost = 5;

    float nextStrike;
    int worked, threw;
    bool saidJoined;

    NetworkManager Net => NetworkManager.Singleton;

    static string Roles() => string.Format(CultureInfo.InvariantCulture, "listening={0} joined={1} together={2} crew={3} keeper={4}",
        NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening, Shared.Joined, Shared.Together, Shared.Crew, Shared.Keeper);

    void Update()
    {
        using var cost = Cost.Of("NetJoiningTest.Update");
        if (Net == null || Net.IsServer || !Net.IsListening) return;
        if (Shared.Joined)
        {
            if (saidJoined) return;
            saidJoined = true;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET JOINING joined: {0}; while joining the gong worked here {1} times and threw {2}", Roles(), worked, threw));
            return;
        }
        var gong = WorldSwitch.Of(WorldSwitch.Kind.Gong);
        if (gong == null || worked + threw >= StrikesMost || GameClock.RealSeconds < nextStrike) return;
        nextStrike = GameClock.RealSeconds + StrikesEvery;
        string roles = Roles();
        int heard = gong.Heard;
        try
        {
            gong.Work();
            worked++;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET JOINING the joiner strikes the gong while joining: worked here ({0}), heard {1} before and {2} after", roles, heard, gong.Heard));
        }
        catch (System.Exception e)
        {
            threw++;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET JOINING the joiner strikes the gong while joining: threw {0} ({1}): {2}", e.GetType().Name, roles, e.Message));
        }
    }
}

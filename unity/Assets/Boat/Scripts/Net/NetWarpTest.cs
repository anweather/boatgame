// A two-player test, the host's (-net-test-warp, net.mjs warp; R03 moved it out of NetSession): begun wrecked, once a crew member has joined: jump ahead to the village, then time 12 times faster and the whole game twice, then back to normal and a jump to the storm at sea.
using Unity.Netcode;
using UnityEngine;

public class NetWarpTest : MonoBehaviour
{
    float testAt;
    int warpStep;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register() => NetTests.Add<NetWarpTest>("-net-test-warp");

    void Update()
    {
        using var cost = Cost.Of("NetWarpTest.Update");
        var net = NetworkManager.Singleton;
        if (net == null || !net.IsServer || net.ConnectedClientsIds.Count <= 1 || Castaway.Instance == null || !Castaway.Instance.CanSkip) return;
        if (warpStep == 0) { warpStep = 1; testAt = GameClock.Time; }
        else if (warpStep == 1 && GameClock.Time - testAt > 8f)
        {
            warpStep = 2;
            Castaway.Instance.SkipToVillage();
            Debug.Log("NET WARP the host jumps to the village");
        }
        else if (warpStep == 2 && GameClock.Time - testAt > 18f)
        {
            warpStep = 3;
            for (int i = 0; i < 4; i++) GameClock.Faster();
            GameClock.SetMultiplier(2f);
            Debug.Log("NET FASTER time at " + GameClock.Speed + " times, the whole game at " + GameClock.Multiplier);
        }
        else if (warpStep == 3 && GameClock.Time - testAt > 28f)
        {
            warpStep = 4;
            GameClock.SpeedNormal();
            GameClock.SetMultiplier(1f);
            Castaway.Instance.SkipToStorm();
            Debug.Log("NET WARP the host jumps to the storm");
        }
    }
}

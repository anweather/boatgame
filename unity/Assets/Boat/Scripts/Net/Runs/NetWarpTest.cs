using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// Jumps and hurried time with two players (net.mjs warp, -net-test-warp): once both are in, the host jumps to the village, hurries the game, then jumps to the storm, logging NET WARP and NET FASTER.
public class NetWarpTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-warp", go => go.AddComponent<NetWarpTest>());
    }

    bool on = true;
    float testAt;
    int warpStep;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetWarpTest.Update");
        if (Net == null) return;
        if (on && Net.IsServer && Net.ConnectedClientsIds.Count > 1 && Castaway.Instance != null && Castaway.Instance.CanSkip)
        {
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
}

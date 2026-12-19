using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// The glass pressed with two players (net.mjs glass, -net-test-glass): once both are in, the host makes the raft with both aboard and presses the glass four times, 20 s apart, logging NET GLASS.
public class NetGlassTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-glass", go => go.AddComponent<NetGlassTest>());
    }

    bool on = true;
    float testAt;
    int glassStep;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetGlassTest.Update");
        if (Net == null) return;
        if (on && Net.IsServer && Net.ConnectedClientsIds.Count > 1 && Castaway.Instance != null && Castaway.Instance.CanSkip && glassStep < 6)
        {
            if (glassStep == 0) { glassStep = 1; testAt = GameClock.Time + 6f; }
            else if (GameClock.Time >= testAt)
            {
                glassStep++;
                testAt = GameClock.Time + (glassStep == 2 ? 10f : 20f);
                if (glassStep == 2)
                {
                    Castaway.Instance.SkipToRaft();
                    Debug.Log("NET GLASS the raft made, both aboard, at clock " + GameClock.Now.ToString("0.00", CultureInfo.InvariantCulture));
                }
                else
                {
                    Castaway.Instance.SkipToGlass();
                    Debug.Log("NET GLASS pressed at clock " + GameClock.Now.ToString("0.00", CultureInfo.InvariantCulture));
                }
            }
        }
    }
}

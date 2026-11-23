// A two-player test, the host's (-net-test-glass, net.mjs glass, B73; R03 moved it out of NetSession): begun wrecked, once a crew member has joined: the raft made with both aboard, then the glass sea's skip point pressed four times, 20 s apart: by day, at dusk, at night, by day.
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

public class NetGlassTest : MonoBehaviour
{
    float testAt;
    int glassStep;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register() => NetTests.Add<NetGlassTest>("-net-test-glass");

    void Update()
    {
        using var cost = Cost.Of("NetGlassTest.Update");
        var net = NetworkManager.Singleton;
        if (net == null || !net.IsServer || net.ConnectedClientsIds.Count <= 1 || Castaway.Instance == null || !Castaway.Instance.CanSkip || glassStep >= 6) return;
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

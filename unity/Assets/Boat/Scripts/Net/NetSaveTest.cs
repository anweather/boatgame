// A two-player test, the host's (-net-test-save, net.mjs save, B16; R03 moved it out of NetSession): begun wrecked, once a crew member has joined: save, jump to the open sea, load.
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

public class NetSaveTest : MonoBehaviour
{
    float testAt;
    int saveStep;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register() => NetTests.Add<NetSaveTest>("-net-test-save");

    void Update()
    {
        using var cost = Cost.Of("NetSaveTest.Update");
        var net = NetworkManager.Singleton;
        if (net == null || !net.IsServer || net.ConnectedClientsIds.Count <= 1 || Castaway.Instance == null || !Castaway.Instance.CanSkip) return;
        var menu = FindFirstObjectByType<PauseMenu>();
        if (saveStep == 0) { saveStep = 1; testAt = GameClock.Time; }
        else if (saveStep == 1 && GameClock.Time - testAt > 10f)
        {
            saveStep = 2;
            menu.SaveNow();
            Debug.Log("NET SAVE saved at clock " + GameClock.Now.ToString("0.00", CultureInfo.InvariantCulture));
        }
        else if (saveStep == 2 && GameClock.Time - testAt > 16f)
        {
            saveStep = 3;
            Castaway.Instance.SkipToSea();
            Debug.Log("NET SAVE jumped to the open sea at clock " + GameClock.Now.ToString("0.00", CultureInfo.InvariantCulture));
        }
        else if (saveStep == 3 && GameClock.Time - testAt > 26f)
        {
            saveStep = 4;
            menu.LoadNow();
            Debug.Log("NET SAVE loaded at clock " + GameClock.Now.ToString("0.00", CultureInfo.InvariantCulture));
        }
    }
}

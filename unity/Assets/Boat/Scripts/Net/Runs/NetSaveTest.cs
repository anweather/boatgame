using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// Saving and loading with two players (net.mjs save, -net-test-save): once both are in, the host saves, jumps to the open sea 6 s later and loads 10 s after that, logging NET SAVE.
public class NetSaveTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-save", go => go.AddComponent<NetSaveTest>());
    }

    bool on = true;
    float testAt;
    int saveStep;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetSaveTest.Update");
        if (Net == null) return;
        if (on && Net.IsServer && Net.ConnectedClientsIds.Count > 1 && Castaway.Instance != null && Castaway.Instance.CanSkip)
        {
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
}

using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// Pulling a friend out of the sea (net.mjs pull, -net-test-pull): 24 s in, the host looks at the other player in the water and holds, logging NET PULL TRY.
public class NetPullTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-pull", go => go.AddComponent<NetPullTest>());
    }

    bool on = true;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetPullTest.Update");
        if (Net == null) return;
        if (on && Net.IsServer && GameClock.Time > 24f && Sailor.Mine != null)
        {
            on = false;
            Sailor.Mine.TestLookAndHold(() =>
            {
                foreach (var other in NetSailor.All)
                    if (other != null && !other.IsOwner && other.InWater)
                    {
                        if (GameClock.Frame % 60 == 0 && Camera.main != null)
                        {
                            var to = other.Eyes - Camera.main.transform.position;
                            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "NET PULL TRY {0:0.00} m off, {1:0} degrees off the look, looking at {2}, could help {3}, holding {4}/{5}",
                                to.magnitude, Vector3.Angle(Camera.main.transform.forward, to), Sailor.Mine.LookingAt != null ? Sailor.Mine.LookingAt.name : "nothing", Sailor.Mine.CouldHelp != null,
                                Sailor.Mine.Holding[0] != null ? Sailor.Mine.Holding[0].name : "-", Sailor.Mine.Holding[1] != null ? Sailor.Mine.Holding[1].name : "-"));
                        }
                        return other.Eyes;
                    }
                return null;
            });
        }
    }
}

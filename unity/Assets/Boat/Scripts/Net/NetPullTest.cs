// A two-player test, the host's (-net-test-pull, net.mjs pull; R03 moved it out of NetSession): the host looks at a crew mate in the water (NetOverboardTest) and takes hold of them, to pull them aboard, logging each try.
using Unity.Netcode;
using UnityEngine;

public class NetPullTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register() => NetTests.Add<NetPullTest>("-net-test-pull");

    void Update()
    {
        using var cost = Cost.Of("NetPullTest.Update");
        var net = NetworkManager.Singleton;
        if (net == null || !net.IsServer || GameClock.Time <= 24f || Sailor.Mine == null) return;
        enabled = false;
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

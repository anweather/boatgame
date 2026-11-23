// A two-player test, the joiner's (-net-test-washup, net.mjs washup, B11; R03 moved it out of NetSession): once joined and aboard, this machine's player is put in the sea 900 m off its boat, far from any shallows, until it washes up (NetWashUpTest holds the bundles).
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

public class NetWashUpSwimTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register() => NetTests.Add<NetWashUpSwimTest>("-net-test-washup");

    void Update()
    {
        using var cost = Cost.Of("NetWashUpSwimTest.Update");
        var net = NetworkManager.Singleton;
        if (net == null || !net.IsConnectedClient || net.IsServer || GameClock.Time <= 12f || Sailor.Mine == null || Sailor.Mine.boat == null) return;
        enabled = false;
        var home = IslandPlan.Home(Village.Instance != null ? Village.Instance.seed : 1);
        var at = Sailor.Mine.boat.transform.position + new Vector3(home.villageWay.x, 0f, home.villageWay.y) * 900f - Vector3.up * 1.5f;
        Sailor.Mine.Strand(at, Sailor.Mine.Yaw);
        Sailor.Mine.TestLook(() => null);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET WASHUP this player is put in the sea at ({0:0.0}, {1:0.0}), 900 m off its boat", at.x, at.z));
    }
}

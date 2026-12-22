using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// The joiner put in the sea for the wash-up runs (net.mjs washup and washupfar, -net-test-washup, -net-test-washup-far): 12 s in, the joiner is put in the sea 900 m off its boat (with -far, its wash-up reach cut to 1 m), logging NET WASHUP.
public class NetWashUpPutTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-washup", go => go.AddComponent<NetWashUpPutTest>());
    }

    static readonly bool Far = CommandLine.Has("-net-test-washup-far");

    bool on = true;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetWashUpPutTest.Update");
        if (Net == null) return;
        if (on && Net.IsConnectedClient && !Net.IsServer && GameClock.Time > 12f && Sailor.Mine != null && Sailor.Mine.boat != null)
        {
            on = false;
            var home = IslandPlan.Home(Village.Instance != null ? Village.Instance.seed : 1);
            var at = Sailor.Mine.boat.transform.position + new Vector3(home.villageWay.x, 0f, home.villageWay.y) * 900f - Vector3.up * 1.5f;
            if (Far) WashUp.Reach = 1f;
            Sailor.Mine.Strand(at, Sailor.Mine.Yaw);
            Sailor.Mine.TestLook(() => null);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET WASHUP this player is put in the sea at ({0:0.0}, {1:0.0}), 900 m off its boat", at.x, at.z));
        }
    }
}

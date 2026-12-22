using Unity.Netcode;
using UnityEngine;

// A test of the ship's battened hatch reaching a late joiner (B417; tools/make/net.mjs <folder> 90 local hatchlate), on both copies (-net-test-hatch; NetSession adds it): the host lays the ship at her pier (staying aboard the raft, near where the joiner comes in) and battens her hatch before anyone joins; the joiner, come 40 s later, says whether her hatch is battened on its copy and where its cover lies.
public class NetHatchTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-hatch", go => go.AddComponent<NetHatchTest>());
    }

    public const float BattensAt = 12f, SaysEvery = 2f;

    bool battened;
    float nextSay;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetHatchTest.Update");
        var berth = OwnRafts.Instance;
        if (Net == null || !Net.IsListening || berth == null || berth.ship == null) return;
        var ship = berth.ship;
        bool host = Net.IsServer;
        if (host && !battened && GameClock.Time >= BattensAt)
        {
            battened = true;
            berth.LayShip();
            ship.Gear.Batten(true);
            Debug.Log($"NET HATCH host battens her hatch with {Net.ConnectedClientsIds.Count} player(s) in");
        }
        if (GameClock.Time < nextSay) return;
        nextSay = GameClock.Time + SaysEvery;
        Debug.Log($"NET HATCH {(host ? "host" : "joiner")} at {GameClock.Time:0.0} s: ship {(ship.Stowed ? "stowed" : "laid")}, hatch {(ship.Gear.Battened ? "battened" : "open")}, players {NetSailor.All.Count}");
    }
}

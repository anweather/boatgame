using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the ship's harpoon gun fired by a joiner (B297; tools/make/net.mjs <folder> 90 local harpoon), on both copies (-net-test-harpoon; NetSession adds it): the host lays the ship at her pier; the joiner boards her, takes the gun in the right hand, looks at the sea 25 m off her starboard bow and closes the left hand, then holds the gun while it is wound; each copy says the gun's state, the harpoon's place and the aim every 2 s, and the host says each shot.
public class NetHarpoonTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-harpoon", go => go.AddComponent<NetHarpoonTest>());
    }

    public const float LaysAt = 12f, BoardsAt = 18f, TakesAt = 21f, FiresAt = 24f, SaysEvery = 2f;

    bool laid, boarded, taken, fired, released;
    float nextSay;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetHarpoonTest.Update");
        var berth = OwnRafts.Instance;
        var s = Sailor.Mine;
        if (Net == null || !Net.IsListening || berth == null || berth.ship == null || s == null) return;
        var ship = berth.ship;
        bool host = Net.IsServer;
        float t = GameClock.Time;
        if (host && !laid && t >= LaysAt && Net.ConnectedClientsIds.Count > 1)
        {
            laid = true;
            berth.LayShip();
            Debug.Log("NET HARPOON host lays the ship at her pier");
        }
        if (!host) Joiner(s, ship, t);
        if (t < nextSay) return;
        nextSay = t + SaysEvery;
        var g = ship.Harpoon;
        var at = host ? g.Gun.HarpoonAt : Vector3.zero;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HARPOON {0} at {1:0.0} s: ship {2}, gun {3}, aim {4:0} deg {5:0} up{6}", host ? "host" : "joiner", t, ship.Stowed ? "stowed" : "laid", g.Now, g.Yaw, g.Pitch,
            host && g.Gun.LineOut ? string.Format(CultureInfo.InvariantCulture, ", the harpoon {0:0.0} m out at height {1:0.0}", g.Gun.Out, at.y) : ""));
    }

    void Joiner(Sailor s, Boat ship, float t)
    {
        if (ship.Stowed) return;
        if (!boarded && t >= BoardsAt)
        {
            boarded = true;
            s.Board(ship, ship.transform.TransformPoint(BoatHarpoon.Swivel + new Vector3(-1f, 0f, -1.3f)));
            s.TestStand(BoatHarpoon.Swivel + new Vector3(-1f, -1.1f, -1.3f));
            Debug.Log("NET HARPOON joiner boards the ship by her gun");
        }
        if (boarded && !taken && t >= TakesAt && s.boat == ship)
        {
            taken = true;
            s.TestLook(() => ship.transform.TransformPoint(new Vector3(25f, 0f, 14f)));
            bool took = s.TestGrab(1, Grip.HarpoonGun);
            Debug.Log($"NET HARPOON joiner {(took ? "takes" : "could not take")} the gun");
        }
        if (taken && !fired && t >= FiresAt)
        {
            fired = true;
            s.Scripted.hold = 2;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HARPOON joiner fires at {0:0} deg {1:0} up", ship.Harpoon.Yaw, ship.Harpoon.Pitch));
        }
        if (fired && !released && t >= FiresAt + 0.5f)
        {
            released = true;
            s.Scripted.hold = 3;
        }
    }
}

using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the Debug page's places with two players (B336; tools/make/net.mjs <folder> 150 local skips), on both copies (-net-test-skips; it adds itself once the scene is loaded). Both begin wrecked (the Debug page opens only then); once the joiner is in, the host takes each of the page's places in turn, 12 s apart, and as it takes the next logs a NET SKIPS line: how far the joiner is from it, and the boat each is aboard, as the host has them; the joiner logs where it is and what it is aboard. Before B336 the forest island and the crossing put the host on the canoe and left the crew aboard the raft wherever it lay.
public class NetSkipsTest : MonoBehaviour
{
    public const float Apart = 12f;

    static readonly string[] Places = { "village", "forest", "open sea", "storm", "flax", "glass", "crossing", "village" };

    int step = -1;
    float stepAt;
    double nextLog;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AddWhenAsked()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-skips") >= 0) new GameObject("Net skips test").AddComponent<NetSkipsTest>();
    }

    static void Take(Castaway c, string place)
    {
        switch (place)
        {
            case "village": c.SkipToVillage(); break;
            case "forest": c.SkipToForest(); break;
            case "open sea": c.SkipToOpenSea(); break;
            case "storm": c.SkipToStorm(); break;
            case "flax": c.SkipToFlax(); break;
            case "glass": c.SkipToGlass(); break;
            case "crossing": c.SkipToCrossing(); break;
        }
    }

    void Update()
    {
        using var cost = Cost.Of("NetSkipsTest.Update");
        var s = Sailor.Mine;
        var c = Castaway.Instance;
        if (Net == null || !Net.IsListening || s == null || c == null) return;
        if (!Net.IsServer)
        {
            if (GameClock.Now < nextLog || GameClock.Time < 8f) return;
            nextLog = System.Math.Floor(GameClock.Now + 1.0);
            var p = s.transform.position;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SKIPS joiner at ({0:0.0},{1:0.0}) aboard {2}", p.x, p.z, s.boat != null ? s.boat.name : "nothing"));
            return;
        }
        if (Net.ConnectedClientsIds.Count < 2 || !c.CanSkip || GameClock.Time < 16f || GameClock.Time < stepAt) return;
        if (step >= 0 && step < Places.Length) Say(s, Places[step]);
        step++;
        if (step >= Places.Length)
        {
            stepAt = float.MaxValue;
            Debug.Log("NET SKIPS done");
            return;
        }
        Take(c, Places[step]);
        stepAt = GameClock.Time + Apart;
        Debug.Log("NET SKIPS the host takes the Debug page's " + Places[step]);
    }

    static void Say(Sailor s, string place)
    {
        NetSailor o = null;
        foreach (var x in NetSailor.All) if (x != null && !x.IsOwner) o = x;
        if (o == null) return;
        var a = s.transform.position;
        var b = o.Feet;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SKIPS after {0}: the joiner {1:0.0} m from the host; the host aboard {2}, the joiner aboard {3}",
            place, new Vector2(a.x - b.x, a.z - b.z).magnitude, s.boat != null ? s.boat.name : "nothing", o.OnBoat != null ? o.OnBoat.name : o.InWater ? "nothing (in the water)" : "nothing"));
    }
}

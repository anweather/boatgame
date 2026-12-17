using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// Two players closing a hand on the village's new mast in the same moment (B454; tools/make/net.mjs <folder> 200 local mastrace, -net-test-mast): ten races at shared moments 10 s apart, the joiner letting go 0.6 s after; 2.5 s after each race both machines log who holds it, which must be the host on both.
public class NetMastTest : MonoBehaviour
{
    public const int Races = 10;
    public const double FirstAt = 60.0, Every = 10.0, JoinerLets = 0.6, Before = 0.3, Ready = 0.5, Looked = 2.5, HostLets = 5.0;

    int race;
    int done;
    bool said;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-mast") < 0) return;
        var go = new GameObject("Net mast test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetMastTest>();
    }

    void Update()
    {
        using var cost = Cost.Of("NetMastTest.Update");
        var s = Sailor.Mine;
        var mast = VillageMast.Instance;
        if (Net == null || !Net.IsListening || s == null || mast == null || race >= Races) return;
        bool host = Net.IsServer;
        double begins = FirstAt + race * Every, now = GameClock.World;
        if (now < begins - Ready) return;
        if (done == 0)
        {
            var side = Vector3.Cross(Vector3.up, mast.StandsTurned * Vector3.forward).normalized;
            var stand = mast.transform.position + side * (host ? 1.2f : -1.2f);
            var look = mast.transform.position - stand;
            s.Strand(stand, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
            s.TestClose(true);
            done = -1;
        }
        if (now < begins) return;
        if (done == -1)
        {
            mast.Take();
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MAST race {0} {1} closes a hand on it at {2:0.00} s of the world, state {3}", race, host ? "host" : "joiner", now, mast.State));
            done = 1;
        }
        if (done == 1 && now >= begins + Before && !said)
        {
            said = true;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MAST race {0} {1} before the let-go at +{2:0.0} s: state {3}, held here {4}, afoot {5}, hand {6}", race, host ? "host" : "joiner", now - begins, mast.State, mast.HeldHere, !s.Aboard && !s.Hanging && !s.Diving, s.HandHeld));
        }
        if (done == 1 && now >= begins + JoinerLets)
        {
            if (!host)
            {
                s.TestClose(false);
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MAST race {0} the joiner lets go at {1:0.00} s", race, now));
            }
            done = 2;
        }
        if (done == 2 && now >= begins + Looked)
        {
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MAST race {0} {1} at +{2:0.0} s: state {3}, held here {4}", race, host ? "host" : "joiner", now - begins, mast.State, mast.HeldHere));
            done = 3;
        }
        if (done == 3 && now >= begins + HostLets)
        {
            s.TestClose(false);
            mast.Release();
            race++;
            done = 0;
            said = false;
        }
    }
}

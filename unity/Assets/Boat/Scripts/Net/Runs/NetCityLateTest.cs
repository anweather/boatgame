using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A great city's doors pushed before a friend joins (B453; tools/make/net.mjs <folder> 220 local citylate, -city -net-test-city-late): the host pushes five shut home doors open by hand's push alone, the joiner comes later and logs when its doors are made, and the two machines' CITY DOORS hashes must agree from then.
public class NetCityLateTest : MonoBehaviour
{
    public const int Pushes = 5;
    public const float PushesFrom = 0f, PushEvery = 2f;

    int pushed;
    float nextPush = PushesFrom;
    bool madeSaid;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-city-late") < 0) return;
        var go = new GameObject("Net city late test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetCityLateTest>();
    }

    void Update()
    {
        using var cost = Cost.Of("NetCityLateTest.Update");
        var doors = CityIndoorsShown.Instance;
        if (Net == null || !Net.IsListening || doors == null || !doors.Ready) return;
        if (!Net.IsServer)
        {
            if (madeSaid) return;
            madeSaid = true;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CITYLATE the joiner's doors made at {0:0.0} s of the world", GameClock.World));
            return;
        }
        if (pushed >= Pushes || GameClock.Time < nextPush) return;
        if (Net.ConnectedClientsIds.Count > 1)
        {
            pushed = Pushes;
            Debug.Log("NET CITYLATE FAILED: the joiner came before the host's pushes");
            return;
        }
        nextPush = GameClock.Time + PushEvery;
        foreach (var d in doors.Indoors.doorways)
        {
            if (d.door == null || d.door.keeping != DoorKeeping.Home || !doors.Opens(d.index) || doors.Indoors.Held(d.index)) continue;
            var now = doors.UnderNow(d.index);
            if (now.state != DoorState.Shut || now.Locked || doors.Indoors.Open(d.index, now)) continue;
            bool swung = doors.Push(d.index, doors.DoorwayWorld(d.index, CityWalk.BeforeTheDoor));
            pushed++;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CITYLATE the host pushed doorway {0} at {1:0.0} s of the world, alone: {2}", d.index, GameClock.World, swung && doors.Indoors.Open(d.index, doors.UnderNow(d.index)) ? "open" : "NOT open"));
            return;
        }
    }
}

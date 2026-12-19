using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A great city's doors pushed before a friend joins (B453; tools/make/net.mjs <folder> 260 local citylate, -city -net-test-city-late): the host pushes five shut home doors open by hand's push alone, the joiner comes later and logs when its doors are made, and the two machines' CITY DOORS hashes must agree from then. With -net-test-city-late-away (#1401; net.mjs <folder> 480 local cityawaylate, in the sailing world) the host then flies AwayOff off the quay's end until its city is let go, its swings kept, and stays away; the joiner joins after, lays the city and logs the doors held by a hand as it has them.
public class NetCityLateTest : MonoBehaviour
{
    public const int Pushes = 5;
    public const float PushesFrom = 0f, PushEvery = 2f, AwayOff = 10000f, HeldSaidAfter = 12f, HeldSaidEvery = 10f;

    static readonly bool Away = CommandLine.Has("-net-test-city-late-away");

    int pushed;
    float nextPush = PushesFrom;
    bool madeSaid, gone, letGoSaid;
    float madeAt, heldSaidAt;
    Vector2 awayFrom;
    readonly System.Collections.Generic.List<int> mine = new();

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (!CommandLine.Has("-net-test-city-late")) return;
        var go = new GameObject("Net city late test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetCityLateTest>();
    }

    void Update()
    {
        using var cost = Cost.Of("NetCityLateTest.Update");
        if (Net == null || !Net.IsListening) return;
        if (gone && Net.IsServer)
        {
            if (!letGoSaid && CitiesInWorld.Instance != null && CitiesInWorld.Instance.Laid == null && CityIndoorsShown.Instance == null)
            {
                letGoSaid = true;
                var kept = new System.Text.StringBuilder();
                foreach (int d in mine)
                    if (Shared.DoorsKept.Holds(awayFrom, d, out bool open)) kept.Append(' ').Append(d).Append(open ? ":open" : ":shut");
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CITYLATE the host away, its city let go at {0:0.0} s of the world, {1} swings kept, players {2}; of its pushes kept:{3}", GameClock.World, Shared.DoorsKept.Count, Net.ConnectedClientsIds.Count, kept));
            }
            return;
        }
        var doors = CityIndoorsShown.Instance;
        if (doors == null || !doors.Ready) return;
        if (!Net.IsServer)
        {
            if (!madeSaid)
            {
                madeSaid = true;
                madeAt = GameClock.Time;
                heldSaidAt = madeAt + HeldSaidAfter;
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CITYLATE the joiner's doors made at {0:0.0} s of the world", GameClock.World));
            }
            if (Away && GameClock.Time >= heldSaidAt)
            {
                heldSaidAt = GameClock.Time + HeldSaidEvery;
                var held = new System.Text.StringBuilder();
                foreach (var d in doors.Indoors.doorways)
                    if (d.door != null && doors.Indoors.Held(d.index)) held.Append(' ').Append(d.index).Append(doors.Indoors.Open(d.index, doors.UnderNow(d.index)) ? ":open" : ":shut");
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CITYLATE the joiner's held doors at {0:0.0} s of the world:{1}", GameClock.World, held));
            }
            return;
        }
        if (Away && pushed >= Pushes && !gone)
        {
            var city = CitiesInWorld.Instance != null ? CitiesInWorld.Instance.Laid : null;
            var s = Sailor.Mine;
            if (city == null || s == null) return;
            gone = true;
            awayFrom = city.Centre;
            var seaward = new Vector3(city.Plan.seaward.x, 0f, city.Plan.seaward.y).normalized;
            var far = city.World(new Vector3(city.Plan.quayEnd.x, 0f, city.Plan.quayEnd.y)) + seaward * AwayOff;
            far.y = SeaInScene.Handed.Level + 20f;
            s.Strand(far, 0f);
            s.Fly(true);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CITYLATE the host flies {0:0} m off the quay's end at {1:0.0} s of the world, alone", AwayOff, GameClock.World));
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
            mine.Add(d.index);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CITYLATE the host pushed doorway {0} at {1:0.0} s of the world, alone: {2}", d.index, GameClock.World, swung && doors.Indoors.Open(d.index, doors.UnderNow(d.index)) ? "open" : "NOT open"));
            return;
        }
    }
}

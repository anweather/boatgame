using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of a save that knows its crew again in a later session (B440; tools/make/net.mjs <folder> 70 online crewsave, then <folder> 70 online crewload), on both copies (-net-test-crew; NetSession adds it), each copy keeping its own folder between the two runs so its lasting number is the same. The save run: the host lays the raft off the village's dock and stands on it; the joiner asks for a raft of its own and is put on it, and once it has stood on it 3 s the host saves. The load run (-net-test-crew-load): the host loads that save once the joiner is in. Each copy says every second who it is, what it stands on and where on its deck, and the host what each own raft's owner is.
public class NetCrewTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-crew", go => go.AddComponent<NetCrewTest>());
    }

    static readonly bool Loads = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-crew-load") >= 0;

    public const float Lays = 14f, Asks = 20f, SavesAfter = 3f, LoadsAt = 22f;

    bool laid, asked, saved, loaded;
    double nextLog;
    float mateAboardSince = -1f;

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    void Update()
    {
        using var cost = Cost.Of("NetCrewTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        if (Net == null || !Net.IsListening || s == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        float t = GameClock.Time;
        if (GameClock.Now >= nextLog && t > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now + 1.0);
            Say(host, s);
        }
        if (Loads)
        {
            if (host && !loaded && t >= LoadsAt)
            {
                loaded = true;
                FindFirstObjectByType<PauseMenu>().LoadNow();
                Debug.Log("NET CREW the host loads the save");
            }
            return;
        }
        if (host && !laid && t > Lays && Village.Instance != null && raft != null)
        {
            laid = true;
            Lay(raft);
            s.Board(raft);
        }
        if (!host && !asked && t >= Asks && OwnRafts.Instance != null)
        {
            asked = true;
            OwnRafts.Instance.Ask();
            Debug.Log("NET CREW the joiner asks for a raft of its own");
        }
        if (host && !saved && MateOnOwnRaft()) { if (mateAboardSince < 0f) mateAboardSince = t; }
        else mateAboardSince = -1f;
        if (host && !saved && mateAboardSince >= 0f && t >= mateAboardSince + SavesAfter)
        {
            saved = true;
            FindFirstObjectByType<PauseMenu>().SaveNow();
            Debug.Log("NET CREW the host saves");
            foreach (var c in Crews.Shared)
                if (Crews.Alive(c) && c is IMate m && !m.IsOwner)
                    Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CREW saved {0} on own raft {1} at ({2:0.00}, {3:0.00}) on its deck", m.CrewId, OwnRafts.Aboard(m.OnBoat) + 1, m.Place.x, m.Place.z));
        }
    }

    static bool MateOnOwnRaft()
    {
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c is IMate m && !m.IsOwner && !m.InWater && OwnRafts.Aboard(m.OnBoat) >= 0) return true;
        return false;
    }

    static void Say(bool host, Sailor s)
    {
        string me = OwnRafts.MyKey;
        string on = s.boat == null ? "nothing" : OwnRafts.Aboard(s.boat) >= 0 ? "own raft " + (OwnRafts.Aboard(s.boat) + 1) : s.boat.name;
        var deck = s.boat != null ? s.Feet : Vector3.zero;
        string owners = "";
        var own = OwnRafts.Instance;
        if (host && own != null)
            for (int i = 0; i < 5; i++)
                owners += string.Format(CultureInfo.InvariantCulture, " raft {0} {1};", i + 1, own.Book.OwnerOf(i) ?? "no one's");
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CREW {0} at {1:0.0} s: is {2}, on {3} at ({4:0.00}, {5:0.00}) on its deck{6}", host ? "host" : "joiner", GameClock.Time, me, on, deck.x, deck.z,
            owners.Length > 0 ? "; owners:" + owners : ""));
    }

    static void Lay(Boat raft)
    {
        var home = IslandPlan.Home(Village.Instance.seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
        var at = Village.Instance.DockHead + way * 70f;
        at.y = 0.2f;
        var turn = Quaternion.LookRotation(new Vector3(way.z, 0f, -way.x), Vector3.up);
        raft.Afloat.MakeFast(null, 0f);
        raft.Anchor.Stow();
        raft.Sail.set = 0f;
        raft.Body.position = at;
        raft.Body.rotation = turn;
        raft.transform.SetPositionAndRotation(at, turn);
        raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
        if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(at, turn);
    }
}

using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the shelf of moulds with two players (B231; tools/make/net.mjs <folder> 70 local shelf), on both copies (-net-test-shelf; NetSession adds it). Both begin aboard off the village; each is set by the shelf on the village's beach, looks at a mould on it and takes it by hand, the host first and then the joiner; then the joiner lets its mould go looking at the shelf (back on it). Once a second of the shared clock each copy logs a NET SHELF line: how many moulds lie on the shelf and which mould each player has in hand as it sees it.
public class NetShelfTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-shelf", go => go.AddComponent<NetShelfTest>());
    }

    float stepAt;
    double nextLog;
    int step;
    int target = -1;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetShelfTest.Update");
        var s = Sailor.Mine;
        var things = LooseThings.Instance;
        var v = Village.Instance;
        if (Net == null || !Net.IsListening || s == null || things == null || v == null || !Moulds.Shelved || (Net.IsServer && Net.ConnectedClientsIds.Count < 2)) return;
        bool host = Net.IsServer;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now + 1.0);
            Log(things, host);
        }
        if (GameClock.Time < stepAt) return;
        float from = host ? 16f : 26f;
        switch (step)
        {
            case 0:
                if (GameClock.Time < from) return;
                target = OnShelf(things, host ? 0 : 2);
                if (target < 0) { Next(0f, "finds no mould on the shelf", host); step = 9; return; }
                var at = things.Find(target).transform.position;
                var middle = Middle();
                var out_ = Vector3.Cross(Vector3.up, Moulds.ShelfAt(Moulds.ShelfPlaces - 1) - Moulds.ShelfAt(0)).normalized;
                var hearth = new Vector2(v.Hearth.x, v.Hearth.z);
                var feet = middle + out_ * 1.2f;
                if ((new Vector2(feet.x, feet.z) - hearth).magnitude < (new Vector2(middle.x, middle.z) - hearth).magnitude) feet = middle - out_ * 1.2f;
                feet.y = Mathf.Max(IslandPlan.Home(v.seed).Height(new Vector2(feet.x, feet.z)), 0f);
                var d = at - feet;
                s.Strand(feet, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
                s.TestLookAndHold(() => things.Find(target) != null ? things.Find(target).transform.position : (Vector3?)null);
                Next(1f, "stands by the shelf looking at mould " + target, host);
                break;
            case 1:
                s.TestHands(false, false);
                Next(0.5f, "opens its hand", host);
                break;
            case 2:
                s.TestHands(true, false);
                Next(1.5f, "closes its hand on it" + (s.Reaching ? ", reaching" : ", not reaching") + string.Format(CultureInfo.InvariantCulture, " {0:0.00} m from it", (things.Find(target).transform.position - Camera.main.transform.position).magnitude), host);
                break;
            case 3:
                if (host) { Next(0f, "holds it", host); step = 9; return; }
                var free = Moulds.ShelfAt(Moulds.ShelfPlaces - 1);
                s.TestLookAndHold(() => free);
                Next(1f, "looks at the shelf's free place", host);
                break;
            case 4:
                s.TestHands(false, false);
                Next(1f, "lets it go", host);
                step = 9;
                break;
        }
    }

    void Next(float wait, string what, bool host)
    {
        stepAt = GameClock.Time + wait;
        step++;
        Debug.Log("NET SHELF the " + (host ? "host " : "joiner ") + what);
    }

    static Vector3 Middle()
    {
        var m = Vector3.zero;
        for (int i = 0; i < Moulds.ShelfPlaces; i++) m += Moulds.ShelfAt(i);
        return m / Moulds.ShelfPlaces;
    }

    static int OnShelf(LooseThings things, int place)
    {
        foreach (var x in things.All)
            if (x != null && x.IsMould && x.State == LooseState.Free && (x.transform.position - Moulds.ShelfAt(place)).magnitude < 0.05f) return x.Id;
        return -1;
    }

    static void Log(LooseThings things, bool host)
    {
        int on = 0;
        for (int i = 0; i < Moulds.ShelfPlaces; i++) if (OnShelf(things, i) >= 0) on++;
        string Held(NetSailor o)
        {
            foreach (var x in things.All)
                if (x != null && x.IsMould && x.State == LooseState.Held && x != things.InHand(0) && x != things.InHand(1) && (x.transform.position - o.Eyes).magnitude < 1.5f) return x.Id.ToString(CultureInfo.InvariantCulture);
            return "none";
        }
        var mine = things.InHand(0);
        string other = "none";
        foreach (var o in NetSailor.All)
            if (o != null && o.IsSpawned && !o.IsOwner) other = Held(o);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SHELF clock={0} {1} sees {2} on the shelf; its own hand {3}, the other's {4}", System.Math.Round(GameClock.Now), host ? "host" : "joiner", on, mine != null && mine.IsMould ? mine.Id.ToString(CultureInfo.InvariantCulture) : "none", other));
    }
}

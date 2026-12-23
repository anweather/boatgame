using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of a coconut taken from under a palm with two players (#1559; tools/make/net.mjs <folder> 70 local coconuts), on both copies (-net-test-coconuts; NetSession adds it). Both begin aboard off the village and stand by the same nut, the one nearest the dock's head; the joiner closes a hand on it, holds it a while and lets it go. Each second both say whether it is counted under its palm, whether it is drawn there, and which nut each player holds or lies where (NET NUTS lines), which reports.mjs holds against each other.
public class NetNutsTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-coconuts", go => go.AddComponent<NetNutsTest>());
    }

    float stepAt;
    double nextLog;
    int step;
    bool found;
    CoconutsLying.Nut nut;
    Vector3 at;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetNutsTest.Update");
        var s = Sailor.Mine;
        var things = LooseThings.Instance;
        var v = Village.Instance;
        if (Net == null || !Net.IsListening || s == null || things == null || v == null || Islands.Instance == null || (Net.IsServer && Net.ConnectedClientsIds.Count < 2)) return;
        if (!found && !Find(v)) return;
        bool host = Net.IsServer;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now + 1.0);
            Log(things, host);
        }
        if (GameClock.Time < stepAt) return;
        switch (step)
        {
            case 0:
                if (GameClock.Time < 16f) return;
                Stand(s, v, host ? 3f : 1f);
                Next(4f, "stands by the nut", host);
                break;
            case 1:
                if (host) return;
                s.TestHands(true, false);
                Next(6f, "closes a hand on it", host);
                break;
            case 2:
                s.TestLook(() => at + Vector3.up * 0.5f);
                Next(1f, "looks up", host);
                break;
            case 3:
                s.TestHands(false, false);
                Next(1f, "lets it go", host);
                break;
        }
    }

    bool Find(Village v)
    {
        CoconutsLying.Begin(v.seed);
        long home = Flax.Island(IslandPlan.Home(v.seed));
        float best = float.MaxValue;
        foreach (var n in CoconutsLying.All)
        {
            float away = (n.at - v.DockHead).sqrMagnitude;
            if (n.Island != home || away >= best) continue;
            best = away;
            nut = n;
            at = n.at + Vector3.up * (CarriedParts.NutSize * 0.38f);
            found = true;
        }
        return found;
    }

    void Stand(Sailor s, Village v, float off)
    {
        var to = at - v.Hearth;
        to.y = 0f;
        to.Normalize();
        var feet = at - to * off;
        feet.y = IslandPlan.Home(v.seed).Height(new Vector2(feet.x, feet.z));
        s.Strand(feet, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg);
        s.TestLook(() => at);
    }

    void Next(float wait, string what, bool host)
    {
        stepAt = GameClock.Time + wait;
        step++;
        Debug.Log("NET NUTS the " + (host ? "host " : "joiner ") + what);
    }

    void Log(LooseThings things, bool host)
    {
        var inv = CultureInfo.InvariantCulture;
        string seen = "none";
        foreach (var x in things.All)
            if (x != null && x.IsCoconut) seen = string.Format(inv, "{0}:{1}:{2}@{3:0.00},{4:0.00},{5:0.00}", x.Id, x.State, x.State == LooseState.Held ? x.Who : -1, x.transform.position.x, x.transform.position.y, x.transform.position.z);
        Debug.Log(string.Format(inv, "NET NUTS clock={0} {1} left={2} drawn={3} nut={4}", System.Math.Round(GameClock.Now), host ? "host" : "joiner", nut.Left, nut.drawn != null && nut.drawn.activeSelf ? 1 : 0, seen));
    }
}

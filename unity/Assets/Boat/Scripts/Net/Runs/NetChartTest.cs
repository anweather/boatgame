using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the crew's chart with two players (H11; tools/make/net.mjs <folder> 90 local chart), on both copies (-net-test-chart; it adds itself). Each is set before the village's lectern (the host on its left, the joiner on its right), looks at the chart and, once the aim ring is on it, closes a hand to take it up; both hold it. Each copy logs each second its chart's text (a hash and its length), its islands and redraws, whether it holds the chart and whether it sees the other holding it (NET CHART), so the tool can say both had the same chart at the same moments.
public class NetChartTest : MonoBehaviour
{
    double nextLog;
    int step, release;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-chart") < 0) return;
        var go = new GameObject("Net chart test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetChartTest>();
    }

    void Update()
    {
        using var cost = Cost.Of("NetChartTest.Update");
        var s = Sailor.Mine;
        var chart = CrewChart.Instance;
        var sheet = ChartSheet.Instance;
        var lectern = GameObject.Find("Village chart");
        if (Net == null || !Net.IsListening || s == null || chart == null || sheet == null || lectern == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now + 1.0);
            bool otherHolds = false;
            foreach (var o in Object.FindObjectsByType<NetSailor>(FindObjectsSortMode.None)) if (!o.IsOwner && o.ChartUp) otherHolds = true;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CHART clock={0:0} {1} hash={2:X8} length={3} islands={4} redraws={5} held={6} other={7}",
                System.Math.Round(GameClock.Now), host ? "host" : "joiner", Hash(chart.Text), chart.Text.Length, chart.Chart.islands.Count, chart.Redraws, sheet.Held, otherHolds));
        }
        if (release > 0 && --release == 0) s.TestClose(false);
        var top = lectern.transform.Find("Chart");
        if (step == 0 && GameClock.Time > (host ? 14f : 18f))
        {
            var side = Vector3.Cross(Vector3.up, top.forward).normalized;
            var stand = top.position + Vector3.ProjectOnPlane(-top.up, Vector3.up).normalized * 0.9f + side * (host ? -0.4f : 0.4f);
            stand.y = top.position.y - ChartSheet.LecternHigh + 0.05f;
            var d = top.position - stand;
            d.y = 0f;
            s.Strand(stand, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
            s.TestMove(Vector2.zero);
            var at = top.position;
            s.TestLook(() => at);
            step = 1;
            return;
        }
        if (step == 1 && s.LooseAt != null)
        {
            s.TestClose(true);
            release = 4;
            step = 2;
            Debug.Log("NET CHART the " + (host ? "host" : "joiner") + " takes the chart up");
        }
    }

    static uint Hash(string text)
    {
        uint h = 2166136261;
        foreach (char c in text) h = (h ^ c) * 16777619;
        return h;
    }
}

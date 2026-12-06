using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the valley isle's chemistry with two players (I26c; tools/make/net.mjs <folder> 90 local valley), on both copies (-net-test-valley): both fly to the isle's landing, the host a little inland of the joiner; 24 s in, the host lights the meadow nearest it; each copy logs every 5 s what its chemistry holds (NET VALLEY): the host its steps, cell hash, burning cells, chunks awake and characters, the joiner that it has no world (only the host steps it; its cells are not sent yet, I27).
public class NetValleyTest : MonoBehaviour
{
    public const float Inland = 30f, Apart = 8f, Over = 20f, LightAt = 24f, Every = 5f;

    double nextLog;
    int step;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-valley") < 0) return;
        var go = new GameObject("Net valley test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetValleyTest>();
    }

    void Update()
    {
        using var cost = Cost.Of("NetValleyTest.Update");
        var s = Sailor.Mine;
        if (Net == null || !Net.IsListening || s == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        var shown = ValleyChemShown.Instance;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now + Every);
            Log(host, shown);
        }
        int seed = Village.Instance != null ? Village.Instance.seed : 1;
        var plan = IslandPlan.Valley(seed);
        if (plan == null) return;
        var shore = IslandPlan.ValleyShore(plan);
        var inward = -IslandPlan.Compass(IslandPlan.ValleyLanding);
        if (step == 0 && GameClock.Time > (host ? 12f : 14f))
        {
            var at = shore + inward * (host ? Inland : Inland - Apart);
            s.Fly(true);
            s.Strand(new Vector3(at.x, plan.Height(at) + Over, at.y), Mathf.Atan2(inward.x, inward.y) * Mathf.Rad2Deg);
            s.TestMove(Vector2.zero);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET VALLEY the {0} flies to the valley isle's landing, ({1:0}, {2:0})", host ? "host" : "joiner", at.x, at.y));
            step = 1;
            return;
        }
        if (step == 1 && host && GameClock.Time > LightAt && shown != null && shown.Valley != null)
        {
            var (x, y) = shown.Valley.CellOf(shore + inward * Inland);
            if (shown.Valley.MeadowNear(x, y, out var meadow))
            {
                int lit = 0;
                shown.Deed(() => lit = shown.Valley.Light(meadow.x, meadow.y));
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET VALLEY the host lights the meadow at cell {0},{1}: {2} cells alight", meadow.x, meadow.y, lit));
            }
            step = 2;
        }
    }

    static void Log(bool host, ValleyChemShown shown)
    {
        if (host && shown != null && shown.Valley != null)
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET VALLEY clock={0:0} host steps={1} hash={2} burning={3} awake={4} kept={5} characters={6} rng={7} dice={8}",
                System.Math.Round(GameClock.Now), shown.Steps, shown.Valley.Hash(), shown.Look.BurningCount, shown.Valley.Awake, shown.Valley.KeptByFire, shown.Characters, shown.Valley.Rng, shown.Valley.DiceSites()));
        else
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET VALLEY clock={0:0} {1} world={2}", System.Math.Round(GameClock.Now), host ? "host" : "joiner", shown == null ? "no chemistry here" : shown.Valley == null ? "none" : "made"));
    }
}

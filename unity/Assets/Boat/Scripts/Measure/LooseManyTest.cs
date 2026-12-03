using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// A measure of many things left on land (L17; -loose-many in a build started aboard, alone): once the islands are raised, 200 bundles of flax are let go in rows on the village's beach; after 25 s for them to come to rest, the frame times over 15 s and how many lie still (kinematic) are logged as a LOOSE MANY line, and the game quits.
public class LooseManyTest : MonoBehaviour
{
    const int Many = 200;
    const float Settle = 25f, Measure = 15f;

    float laidAt = -1f;
    readonly List<float> frames = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-loose-many") < 0) return;
        var go = new GameObject("Loose many test");
        DontDestroyOnLoad(go);
        go.AddComponent<LooseManyTest>();
    }

    void Update()
    {
        using var cost = Cost.Of("LooseManyTest.Update");
        var things = LooseThings.Instance;
        var village = Village.Instance;
        if (things == null || village == null || Islands.Instance == null || !Islands.Instance.Ready || GameClock.Time < 10f) return;
        if (laidAt < 0f)
        {
            var home = IslandPlan.Home(village.seed);
            var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
            var across = Vector3.Cross(Vector3.up, way);
            var from = new Vector3(home.dockFrom.x, 0f, home.dockFrom.y) - way * 8f;
            for (int i = 0; i < Many; i++)
            {
                var at = from + across * ((i % 20) - 10f) * 1.5f - way * (i / 20) * 1.5f;
                at.y = home.Height(new Vector2(at.x, at.z)) + 0.5f;
                var x = things.MakeNew(LooseKind.Flax, at, Quaternion.Euler(0f, i * 37f, 0f));
                things.DropAt(x, at, x.transform.rotation, Vector3.zero);
            }
            laidAt = GameClock.Time;
            Debug.Log("LOOSE MANY 200 bundles of flax let go on the village's beach");
            return;
        }
        float since = GameClock.Time - laidAt;
        if (since < Settle) return;
        if (since < Settle + Measure)
        {
            frames.Add(GameClock.FrameTookSeconds * 1000f);
            return;
        }
        frames.Sort();
        float sum = 0f;
        foreach (float f in frames) sum += f;
        int still = 0, bundles = 0;
        foreach (var x in things.All)
            if (x != null && x.Kind == LooseKind.Flax && x.State == LooseState.Free) { bundles++; if (x.Body.isKinematic) still++; }
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "LOOSE MANY {0} bundles lying, {1} still: {2} frames, mean {3:0.00} ms, median {4:0.00} ms, 95th {5:0.00} ms, worst {6:0.00} ms", bundles, still, frames.Count, sum / frames.Count, frames[frames.Count / 2], frames[(int)(frames.Count * 0.95f)], frames[frames.Count - 1]));
        Application.Quit();
        enabled = false;
    }
}

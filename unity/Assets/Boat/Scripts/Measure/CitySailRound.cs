using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The raft carried once round a great city's island at a steady speed, the player aboard looking at the city, and the frames on the way (CITY SAIL).
public static class CitySailRound
{
    const float Off = 200f, Speed = 12f, WithNoIsland = 900f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static IEnumerator Sail(CityScene c)
    {
        var raft = CityBoats.Raft;
        var s = Sailor.Mine;
        if (raft == null || s == null) yield break;
        float sea = SeaInScene.Handed.Level;
        var island = CityWalk.IslandOf(c);
        float round = island != null ? island.half + Off : WithNoIsland, whole = 2f * Mathf.PI * round, travelled = 0f;
        s.Board(raft, raft.transform.position + Vector3.up * 0.3f);
        raft.Body.isKinematic = true;
        float start = Mathf.Atan2(raft.transform.position.z - c.Centre.y, raft.transform.position.x - c.Centre.x);
        var ms = new List<float>();
        Cost.Report();
        int hitchesBefore = c.Hitches.Count;
        while (travelled < whole)
        {
            yield return null;
            ms.Add(GameClock.FrameTookSeconds * 1000f);
            travelled += Speed * GameClock.Step;
            float a = start + travelled / round;
            var at = new Vector3(c.Centre.x + Mathf.Cos(a) * round, sea + 0.2f, c.Centre.y + Mathf.Sin(a) * round);
            raft.Body.position = at;
            raft.transform.SetPositionAndRotation(at, Quaternion.LookRotation(new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a))));
            s.TestLook(() => new Vector3(c.Centre.x, sea + 20f, c.Centre.y));
        }
        raft.Body.isKinematic = false;
        ms.Sort();
        Debug.Log(string.Format(Inv, "CITY SAIL round the island {0:0} m off its middle at {1:0} m/s, {2:0} m: {3} frames, the middle {4:0.0} ms, the 99th percentile {5:0.0} ms, the worst {6:0.0} ms, over 16.6 ms {7:0.0}%, frames over 33 ms {8}", round, Speed, whole, ms.Count, ms[ms.Count / 2], ms[(int)(ms.Count * 0.99f)], ms[ms.Count - 1], 100f * ms.FindAll(x => x > 16.6f).Count / ms.Count, c.Hitches.Count - hitchesBefore));
        var costs = Cost.Report().Split('\n');
        Debug.Log("CITY SAIL costs: " + string.Join("\n", costs, 0, Mathf.Min(costs.Length, 14)));
        Debug.Log("CITY SAIL done");
    }
}

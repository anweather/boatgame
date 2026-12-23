// The sea's height over each hole in a boat's hull (#1674): every broken or burnt-through hull patch's place gathered and the sea asked once for them all, in the boat's own frame; asked again at the same moment for the same holes it gives the answer it has, so her leak and the water spurting in share one asking.
using System.Collections.Generic;
using UnityEngine;

public sealed class SeaOverHoles
{
    readonly Patches set;
    readonly int[] hull;
    readonly float[] over;
    readonly List<int> asked = new(), now = new();
    Vector3[] places = new Vector3[64];
    float[] heights = new float[64];
    double askedAt = double.NaN;

    public SeaOverHoles(Patches set, int[] hull)
    {
        this.set = set;
        this.hull = hull;
        over = new float[set.Count];
    }

    public List<int> Holes => asked;

    public float Over(int patch) => over[patch];

    public void Ask(double moment, System.Func<int, bool> harms, System.Func<Vector3, Vector3> toWorld, System.Action<Vector3[], int, float[]> seaHeightsAt)
    {
        now.Clear();
        foreach (int i in hull)
            if (harms(i)) now.Add(i);
        if (moment == askedAt && Same()) return;
        askedAt = moment;
        asked.Clear();
        asked.AddRange(now);
        int n = asked.Count;
        if (n == 0) return;
        if (places.Length < n)
        {
            places = new Vector3[n * 2];
            heights = new float[places.Length];
        }
        for (int k = 0; k < n; k++) places[k] = toWorld(set.PlaceOf(asked[k]));
        seaHeightsAt(places, n, heights);
        for (int k = 0; k < n; k++) over[asked[k]] = set.PlaceOf(asked[k]).y + heights[k] - places[k].y;
    }

    bool Same()
    {
        if (now.Count != asked.Count) return false;
        for (int k = 0; k < now.Count; k++)
            if (now[k] != asked[k]) return false;
        return true;
    }
}

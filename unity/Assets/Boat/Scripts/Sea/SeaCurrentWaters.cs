using System.Collections.Generic;
using UnityEngine;

// The sea's steady currents round a place (W18, from W15's SeaCurrents): the streams down the wind belts and the channels between the islands within Gather of it, gathered again once the place has moved MoveBy (as the whirlpools are), the last Places gatherings kept; every hull's sample of the sea adds their water's motion (SeaSampler in play, OpenSea in the core), so a boat with no sail or oars is carried at the current's speed, gathered and read at world places (a shifted city's scene, F38), the same on every machine, fixed by the seed and the pace's belts.
public sealed class SeaCurrentWaters
{
    public const float Gather = 6000f, MoveBy = 1500f;
    public const int Places = 4;

    public SeaCurrents now;
    readonly SeaCurrents[] sets = new SeaCurrents[Places];
    readonly int[] seeds = { int.MinValue, int.MinValue, int.MinValue, int.MinValue };
    readonly Vector2[] gathered = new Vector2[Places];
    readonly List<IslandSeen> near = new();
    readonly List<(Vector2 centre, float radius)> isles = new();
    int next;
    readonly bool fixedSet;

    public SeaCurrentWaters() { }

    public SeaCurrentWaters(SeaCurrents set)
    {
        now = set;
        fixedSet = true;
    }

    public void Around(int worldSeed, Vector2 xz)
    {
        if (fixedSet) return;
        xz = World.Of(xz);
        var belts = WindBelts.For(worldSeed, Pace.Settings);
        for (int k = 0; k < Places; k++)
            if (seeds[k] == worldSeed && sets[k] != null && sets[k].belts == belts && World.Distance(gathered[k], xz) < MoveBy)
            {
                now = sets[k];
                return;
            }
        near.Clear();
        IslandsSeen.NearInWorld(worldSeed, xz, Gather, near);
        isles.Clear();
        foreach (var p in near) isles.Add((p.centre, p.radius * Mathf.Sqrt(Mathf.Max(1f, p.stretch))));
        int n = next;
        next = (next + 1) % Places;
        sets[n] = new SeaCurrents(belts, isles);
        seeds[n] = worldSeed;
        gathered[n] = xz;
        now = sets[n];
    }

    public void AddFlow(Vector3[] places, int n, Vector3[] velocity)
    {
        if (now == null || n <= 0) return;
        float reach = 0f;
        for (int i = 1; i < n; i++) reach = Mathf.Max(reach, Mathf.Max(Mathf.Abs(places[i].x - places[0].x), Mathf.Abs(places[i].z - places[0].z)));
        bool streamNear = now.StreamWithin(World.Of(new Vector2(places[0].x, places[0].z)), reach);
        if (!streamNear && now.channels.Count == 0) return;
        for (int i = 0; i < n; i++)
        {
            var f = now.At(World.Of(new Vector2(places[i].x, places[i].z)), streamNear);
            velocity[i] += new Vector3(f.x, 0f, f.y);
        }
    }

    public Vector3 Flow(Vector3 at)
    {
        if (now == null) return Vector3.zero;
        var f = now.At(World.Of(new Vector2(at.x, at.z)));
        return new Vector3(f.x, 0f, f.y);
    }
}

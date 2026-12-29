using System.Collections.Generic;
using UnityEngine;

// The living land of an island told as what is kept with it (#1807, GrownLand), with nothing left of the planner: what grows where, how close it is grazed, the great old trees, and the herds' tracks. What a city's people change in it afterwards is LivingChanged's.
public static class LivingTold
{
    public const float TrackLeast = 0.26f, TrackEach = 0.06f, TrackMost = 0.5f, TreeSunk = 0.35f;

    public static GrownLand Of(LivingLand living)
    {
        var land = living.Land;
        var to = new GrownLand { wide = land.wide, cell = land.cell, from = land.from, seed = living.Seed, grows = new byte[land.v.Length], left = new byte[land.v.Length], grazed = new byte[land.v.Length] };
        for (int c = 0; c < to.grows.Length; c++)
        {
            to.grows[c] = (byte)living.grows[c];
            to.left[c] = 255;
            to.grazed[c] = GrownLand.Grazes(living.herds.v[c]);
        }
        foreach (var t in living.trees) to.stood.Add(Tree(t, living.Seed));
        foreach (var t in living.beasts.tracks) to.tracks.Add(new GrownTrack { line = new List<Vector2>(t.line), half = Mathf.Min(TrackMost, TrackLeast + TrackEach * t.trod) });
        return to;
    }

    static LivingStood Tree(GreatTree t, int seed)
    {
        int x = Mathf.RoundToInt(t.at.x), y = Mathf.RoundToInt(t.at.y);
        return new LivingStood { kind = IslandPlant.Oak, shape = (byte)(Seeded.Unit(seed, x, y, 1825) * 3f), at = t.at, size = t.size, high = t.size, turn = Seeded.Unit(seed, x, y, 1826) * 360f, stem = t.stem, crown = t.crown, sunk = TreeSunk };
    }
}

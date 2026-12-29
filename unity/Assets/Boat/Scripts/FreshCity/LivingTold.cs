using System.Collections.Generic;
using UnityEngine;

// The living land of an island told as what is kept with it (#1807, GrownLand), with nothing left of the planner: what grows where, how close it is grazed, the great old trees, and the herds' tracks. What a city's people change in it afterwards is LivingChanged's.
public static class LivingTold
{
    public const float TrackLeast = 0.26f, TrackEach = 0.06f, TrackMost = 0.5f, TreeSunk = 0.35f;

    public static GrownLand Of(LivingLand living)
    {
        var left = new float[living.grows.Length];
        System.Array.Fill(left, 1f);
        var to = new GrownLand(living.Land, living.Seed, living.grows, left, Grazed(living));
        to.stood.AddRange(Trees(living));
        to.tracks.AddRange(Tracks(living));
        return to;
    }

    public static float[] Grazed(LivingLand living) => System.Array.ConvertAll(living.herds.v, GrownLand.Grazes);

    public static List<LivingStood> Trees(LivingLand living) => living.trees.FindAll(t => !t.stoodAlready).ConvertAll(t => Tree(t, living.Seed));

    public static List<GrownTrack> Tracks(LivingLand living) => living.beasts.tracks.ConvertAll(t => new GrownTrack { line = new List<Vector2>(t.line), half = Mathf.Min(TrackMost, TrackLeast + TrackEach * t.trod) });

    static LivingStood Tree(GreatTree t, int seed)
    {
        int x = Mathf.RoundToInt(t.at.x), y = Mathf.RoundToInt(t.at.y);
        return new LivingStood { old = true, kind = t.kind, shape = (byte)(Seeded.Unit(seed, x, y, 1825) * t.shapes), at = t.at, size = t.size, high = t.size, turn = Seeded.Unit(seed, x, y, 1826) * 360f, stem = t.stem, crown = t.crown, sunk = TreeSunk };
    }
}

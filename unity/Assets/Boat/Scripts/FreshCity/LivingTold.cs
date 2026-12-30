using System.Collections.Generic;
using UnityEngine;

// The living land of an island told as what is kept with it (#1807, GrownLand), with nothing left of the planner: what grows where, how close it is grazed, the great old trees, and the herds' tracks. What a city's people change in it afterwards is LivingChanged's.
public static class LivingTold
{
    public const float TrackLeast = 0.26f, TrackEach = 0.06f, TrackMost = 0.5f, TreeSunk = 0.35f;
    public const int StonesAtOne = 22;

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

    public static List<LivingStood> Trees(LivingLand living) => Stood(living);

    static List<LivingStood> Stood(LivingLand living)
    {
        var all = living.trees.FindAll(t => !t.stoodAlready).ConvertAll(t => Tree(t, living.Seed));
        if (living.life.RoundTheOld is { } ring)
            foreach (var t in living.trees) Ringed(living, t.at, ring, all);
        if (living.life.KeepsMark is not { } mark) return all;
        foreach (var b in living.beasts.Of(living.life.KeepsClear))
            for (int k = 0; k < StonesAtOne; k++)
            {
                float U(int salt) => Seeded.Unit(living.Seed, Mathf.RoundToInt(b.at.x), Mathf.RoundToInt(b.at.y) * 31 + k, salt);
                float a = U(1861) * Mathf.PI * 2f, r = living.life.KeepsRound * Mathf.Sqrt(U(1862)), size = Mathf.Lerp(mark.small, mark.large, U(1863));
                all.Add(new LivingStood { kind = mark.kind, shape = (byte)(U(1864) * mark.shapes), at = b.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r, size = size, high = size, turn = U(1865) * 360f, stem = mark.stem, sunk = size * mark.sunk });
            }
        return all;
    }

    public static List<GrownTrack> Tracks(LivingLand living) => living.beasts.tracks.ConvertAll(t => new GrownTrack { line = new List<Vector2>(t.line), half = Mathf.Min(TrackMost, TrackLeast + TrackEach * t.trod) });

    static void Ringed(LivingLand living, Vector2 at, PeoplePlant ring, List<LivingStood> all)
    {
        int many = Mathf.RoundToInt(2f * Mathf.PI * ring.rows / ring.apart);
        for (int k = 0; k < many; k++)
        {
            float U(int salt) => Seeded.Unit(living.Seed, Mathf.RoundToInt(at.x) + k, Mathf.RoundToInt(at.y), salt);
            float a = (k + 0.5f * U(1866)) * 2f * Mathf.PI / many, r = ring.rows + (U(1867) - 0.5f) * 1.1f, size = Mathf.Lerp(ring.small, ring.large, U(1868));
            all.Add(new LivingStood { old = true, kind = ring.kind, shape = (byte)(U(1869) * ring.shapes), at = at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r, size = size, high = size, turn = U(1870) * 360f, stem = ring.stem, sunk = ring.sunk });
        }
    }

    static LivingStood Tree(GreatTree t, int seed)
    {
        int x = Mathf.RoundToInt(t.at.x), y = Mathf.RoundToInt(t.at.y);
        return new LivingStood { old = true, kind = t.kind, shape = (byte)(Seeded.Unit(seed, x, y, 1825) * t.shapes), at = t.at, size = t.size, high = t.size, turn = Seeded.Unit(seed, x, y, 1826) * 360f, stem = t.stem, crown = t.crown, sunk = TreeSunk };
    }
}

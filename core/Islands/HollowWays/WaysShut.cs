using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Whether the ways' rock is whole and all of it that can be seen is shown: looks sent out on every side from eyes that are none of the places WaysSeen was made from; one that meets nothing has gone through a hole in the rock (but by the sea cave, the slit and the cove, which are open), and one that meets a cube the eye is not shown would see the dark behind it. A hole a thing could fall through is one that looks a finger's width to each side of it go through as well; the rest are cracks no wider than a hair between two finenesses.
public sealed class WaysShut
{
    public long looks, holes, unseen, falls;
    public readonly List<(Vector3 from, Vector3 way)> where = new(), fell = new();

    static bool Wide(RayTree tree, Vector3 from, Vector3 way, int[] stack)
    {
        const float finger = 0.02f;
        foreach (var off in new[] { Vector3.right, Vector3.left, Vector3.forward, Vector3.back })
            if (tree.Met(from + off * finger, way, 400f, false, stack, out _, out _, out _) >= 0) return false;
        return true;
    }

    public WaysShut(HollowWays ways, WaysKept kept, int eyes, int each, int salt = 5)
    {
        var (at, tris, piece) = WaysLit.Solid(kept);
        int bed = kept.rock.Sum(p => p.bed.tris.Length / 3);
        var tree = new RayTree(at.ToArray(), tris.ToArray());
        var from = new List<Vector3>();
        for (int i = 0; from.Count < eyes && i < eyes * 40; i++)
        {
            var p = kept.seen.at[(int)(GorgeNoise.Hash(i, 1, salt, 7) * (kept.seen.at.Length - 1))] + new Vector3(GorgeNoise.Hash(i, 2, salt, 7) * 3f - 1.5f, GorgeNoise.Hash(i, 3, salt, 7) * 1.2f - 0.6f, GorgeNoise.Hash(i, 4, salt, 7) * 3f - 1.5f);
            var w = HollowWays.ToWays(p);
            if (ways.rock.Air(w.x, w.y, w.z) > 0.15f && tree.Free(p, (HollowWays.ToHall(w) - p).normalized, 0.1f, new int[RayTree.Deepest])) from.Add(p);
        }
        LowWork.For(0, from.Count, i =>
        {
            var stack = new int[RayTree.Deepest];
            var shown = new bool[kept.rock.Count];
            lock (kept.seen) kept.seen.From(from[i], shown);
            var w = HollowWays.ToWays(from[i]);
            bool open = w.x < 60f && w.z > -40f || w.z < -40f && w.x < 0f || w.x > 300f;
            long lost = 0, hidden = 0, dropped = 0;
            for (int r = 0; r < each; r++)
            {
                float y = 1f - 2f * (r + 0.5f) / each, flat = Mathf.Sqrt(1f - y * y), a = r * 2.39996f + 0.37f * i;
                var way = new Vector3(Mathf.Cos(a) * flat, y, Mathf.Sin(a) * flat);
                int met = tree.Met(from[i], way, 400f, false, stack, out _, out _, out _);
                if ((met < 0 || met >= piece.Count + bed) && !open)
                {
                    lost++;
                    if (way.y < -0.7f && Wide(tree, from[i], way, stack))
                    {
                        dropped++;
                        lock (fell) fell.Add((w, HollowWays.TurnedToWays(way)));
                    }
                    lock (where) if (where.Count < 400) where.Add((w, HollowWays.TurnedToWays(way)));
                }
                if (met >= 0 && met < piece.Count && !shown[piece[met]]) hidden++;
            }
            lock (where) (looks, holes, unseen, falls) = (looks + each, holes + lost, unseen + hidden, falls + dropped);
        });
    }
}

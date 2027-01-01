// The home island's broken rock as it is seen from near (CliffsLater), kept on the disk whole (brief 655): every start of the game begins beside it, and to skin it again out of the rock's own file cost a quarter of a minute of one core each time. Home's alone: another island's is made as one comes to it, and all of them together would push the islands' own files out of their room.
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class CliffsLaterKept
{
    public static string Print(IslandPlan plan, IReadOnlyList<CliffKey> keys)
    {
        if (!WorkKept.On || plan.planted?.home == null) return null;
        var print = WorkKept.Print("home's rock from near", plan);
        print.Add(keys.Count);
        foreach (var key in keys) print.Add(new[] { key.level, key.x, key.y, key.z });
        return print.Said();
    }

    public static BrokenCliffsStep.Handed[] Read(string print, IReadOnlyList<CliffKey> keys)
    {
        if (print == null) return null;
        var all = new BrokenCliffsStep.Handed[keys.Count];
        return WorkKept.Read(print, r =>
        {
            for (int k = 0; k < all.Length; k++) all[k] = Taken(r, keys[k]);
        }) ? all : null;
    }

    static BrokenCliffsStep.Handed Taken(BinaryReader r, CliffKey key)
    {
        var one = new BrokenCliffsStep.Handed { key = key, rock = new CliffPacked(r.TakeApart<CliffPiece.Corner>(), r.TakeShortSteps()) };
        if (r.ReadBoolean()) (one.turf, one.turfTris) = (r.TakeApart<GroundStep.Packed>(), r.TakeShortSteps());
        one.solid = new CliffSolid { key = key, at = r.TakeApart<Vector3>(), tris = r.TakeSteps(), stones = new List<CliffStone>() };
        var ends = r.Take<Vector3>();
        (one.lo, one.hi, one.solid.lo, one.solid.hi) = (ends[0], ends[1], ends[2], ends[3]);
        return one;
    }

    public static void Keep(string print, IReadOnlyList<BrokenCliffsStep.Handed> all)
    {
        if (print == null) return;
        foreach (var one in all)
            if (one?.solid == null || one.solid.stones.Count > 0 || one.madeTurf != null || one.core.corners != null) return;
        RockKept.Write(print, w =>
        {
            foreach (var one in all) Put(w, one);
        });
    }

    static void Put(BinaryWriter w, BrokenCliffsStep.Handed one)
    {
        w.PutApart(one.rock.corners);
        w.PutSteps(one.rock.tris);
        w.Write(one.turfTris != null);
        if (one.turfTris != null)
        {
            w.PutApart(one.turf);
            w.PutSteps(one.turfTris);
        }
        w.PutApart(one.solid.at);
        w.PutSteps(one.solid.tris);
        w.Put(new[] { one.lo, one.hi, one.solid.lo, one.solid.hi });
    }
}

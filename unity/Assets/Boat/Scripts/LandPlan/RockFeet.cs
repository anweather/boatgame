// What an island's broken rock knows of its foot and its brink before a stone of it is asked for (brief 572): how near steep ground each point lies, how hard the rock is cut there, its crests and brows, the stone fallen at the foot and the floor under it, which squares of the grid it takes and where each fresh scar comes to rest. Worked out in one long pass on one core; kept with the rock (RockWorked, LandKept) and taken from there by an island one comes back to.
using System;
using UnityEngine;

public sealed class RockFeet
{
    public RareGrid much, crest, brow, brinks, under;
    public float[] heap, foot;
    public bool[] hole;
    public int[] footAt, rests;
}

public sealed partial class BrokenCliffs
{
    RockFeet FeetTold()
    {
        var before = new float[n * n];
        for (int k = 0; k < before.Length; k++) before[k] = HeapAt(k);
        for (int k = 0; k < filled.Length; k++) before[filled[k]] = unfilled[k];
        var told = new RockFeet { much = much, crest = crest, brow = brow, brinks = brinks, under = under, heap = before, hole = FirstHoles(), rests = new int[scars.all.Count] };
        for (int k = 0; k < told.rests.Length; k++) told.rests[k] = scars.all[k].Rests;
        fallen.Tell(told);
        return told;
    }

    bool[] FirstHoles()
    {
        var first = (bool[])hole.Clone();
        foreach (int k in opened) first[k] = false;
        return first;
    }

    void Take(RockFeet from)
    {
        (much, crest, brow, brinks, under) = (from.much, from.crest, from.brow, from.brinks, from.under);
        Array.Copy(from.heap, heaping, heaping.Length);
        Array.Copy(from.hole, hole, hole.Length);
        fallen.Take(from);
        for (int k = 0; k < from.rests.Length; k++) scars.all[k].Rests = from.rests[k];
        foreach (bool one in hole)
            if (one) holes++;
    }

    void FindFeet(bool ownBrow, bool[] covered)
    {
        int q = n - 1;
        var near = Feet();
        crest = new RareGrid(layers?.masses != null ? NoLoneSpires(Crests(near)) : Crests(near), 0f);
        if (ownBrow) brow = new RareGrid(near, 99f);
        foreach (var s in scars.all) s.Rests = RestsAt(s);
        for (int j = 0; j < q; j++)
            for (int i = 0; i < q; i++)
            {
                int k = j * n + i;
                if (covered != null && covered[j * q + i]) continue;
                hole[j * q + i] = Mathf.Min(Mathf.Min(near[k], near[k + 1]), Mathf.Min(near[k + n], near[k + n + 1])) < 1f || Heaped(k) || Heaped(k + 1) || Heaped(k + n) || Heaped(k + n + 1) || fallen.Over(i * step - half, j * step - half, step);
                if (hole[j * q + i]) holes++;
            }
    }
}

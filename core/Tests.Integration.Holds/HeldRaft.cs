// Where a raft goes in and does not come out again (brief 619): the water of a place in the columns of HeldPlaces, at rest and with a swell's crest under her. There is no tide, and what floats in by its own way floats out by it; so she is held only where a crest lifts her over a bar, a reef or a sill into water that is shut in when the sea lies flat, or where a crest pins her under something. Asked with a round as wide as she is broad, which turns freely.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class HeldRaft
{
    public const float Half = 1.2f, Draws = 0.35f, Stands = 0.9f, Crest = 0.6f, Least = 6f;

    readonly HeldPlaces on;
    readonly int reach;
    public readonly List<(Vector3 at, float area)> held = new();
    public readonly float sailed;

    public HeldRaft(HeldPlaces on)
    {
        this.on = on;
        reach = Mathf.CeilToInt(Half / on.asked.cell);
        bool[] calm = Floats(0f), high = Floats(Crest);
        bool[] out_ = FromTheSea(calm), in_ = FromTheSea(high);
        sailed = in_.Count(b => b) * on.asked.cell * on.asked.cell;
        var seen = new bool[calm.Length];
        for (int c = 0; c < calm.Length; c++)
        {
            if (seen[c] || !calm[c] || out_[c] || !in_[c]) continue;
            var pool = Together(c, calm, seen);
            float area = pool.Count * on.asked.cell * on.asked.cell;
            if (area >= Least) held.Add((on.MiddleOf(pool[pool.Count / 2]), area));
        }
        held.Sort((a, b) => b.area.CompareTo(a.area));
    }

    bool[] Floats(float lifted)
    {
        var free = new bool[on.wide * on.deep];
        for (int c = 0; c < free.Length; c++) free[c] = on.FreeAfloat(c, lifted, Draws, Stands);
        var fits = new bool[free.Length];
        System.Threading.Tasks.Parallel.For(0, on.deep, j =>
        {
            for (int i = 0; i < on.wide; i++) fits[j * on.wide + i] = Round(free, i, j);
        });
        return fits;
    }

    bool Round(bool[] free, int i, int j)
    {
        for (int z = -reach; z <= reach; z++)
            for (int x = -reach; x <= reach; x++)
            {
                if ((x * x + z * z) * on.asked.cell * on.asked.cell > Half * Half || i + x < 0 || j + z < 0 || i + x >= on.wide || j + z >= on.deep) continue;
                if (!free[(j + z) * on.wide + i + x]) return false;
            }
        return true;
    }

    bool[] FromTheSea(bool[] fits)
    {
        var been = new bool[fits.Length];
        for (int c = 0; c < fits.Length; c++)
            if (fits[c] && !been[c] && on.Edge(c)) Together(c, fits, been);
        return been;
    }

    List<int> Together(int from, bool[] fits, bool[] seen)
    {
        var all = new List<int> { from };
        seen[from] = true;
        for (int at = 0; at < all.Count; at++)
            foreach (int o in new[] { all[at] - 1, all[at] + 1, all[at] - on.wide, all[at] + on.wide })
            {
                if (o < 0 || o >= fits.Length || Math.Abs(o % on.wide - all[at] % on.wide) > 1 || seen[o] || !fits[o]) continue;
                seen[o] = true;
                all.Add(o);
            }
        return all;
    }

    public string Said() => $"  a raft: {sailed:0} m2 of water she comes to, {held.Count} pools a swell lifts her into and the calm shuts" + string.Concat(held.Take(8).Select(h => $"\n    ({h.at.x:0.0}, {h.at.z:0.0}) {h.area:0} m2"));
}

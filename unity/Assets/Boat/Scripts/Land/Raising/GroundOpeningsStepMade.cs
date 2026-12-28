using System.Collections.Generic;
using UnityEngine;

// An island's openings (brief 407: a cave's mouth, a hole in a hill), the half the core holds: the squares of the grid each takes out of the ground (Hole, asked by GroundStep) and the finer ground laid in them (GroundPatch), painted as the island's ground is.
public sealed partial class GroundOpeningsStep : RaisingStep
{
    public sealed partial class Made
    {
        public List<GroundPatch> patches;
        public Vector4[][] looks, overs;
    }

    public override int MakeOrder => 1;
    public override int RaiseOrder => 1;

    public static System.Func<int, int, bool> Hole(RaisedIsland island)
    {
        if (island.plan.made is not ICutGround cut || cut.Openings.Count == 0) return null;
        var g = island.Of<Made>();
        var patches = g.patches = new List<GroundPatch>();
        foreach (var o in cut.Openings) patches.Add(GroundPatch.Of(o, island.heights, island.n, island.step, island.plan.half));
        return (i, j) =>
        {
            foreach (var p in patches) if (p.Holds(i, j)) return true;
            return false;
        };
    }

    public override void Make(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.patches == null) return;
        g.looks = new Vector4[g.patches.Count][];
        g.overs = new Vector4[g.patches.Count][];
        for (int k = 0; k < g.patches.Count; k++)
        {
            var p = g.patches[k];
            Vector4[] looks = g.looks[k] = new Vector4[p.verts.Length], overs = g.overs[k] = new Vector4[p.verts.Length];
            for (int c = 0; c < p.verts.Length; c++)
            {
                looks[c] = MadeLooks.Drawn(island.plan.made, new Vector2(p.verts[c].x, p.verts[c].z), out bool water, out overs[c]);
                if (water) p.colors[c].a = 0f;
            }
        }
    }
}

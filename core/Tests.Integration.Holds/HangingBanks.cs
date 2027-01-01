// The banks of an island's brooks that hang in the air over its cut rock (brief 694): the squares of the ground's fine skin that stand over a square the rock took the place of, by how far a corner of the skin is above the rock under it, joined to sheets where they touch; and the brooks' own water, how far it runs over nothing.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class HangingBanks
{
    public const float Hangs = 1f, ByABrook = 7f, OnTheSea = 0.3f;

    public sealed class Sheet
    {
        public int squares;
        public float most;
        public Vector3 at;
        public bool byABrook;
    }

    public readonly List<Sheet> sheets = new();
    public readonly Dictionary<int, float> hung = new();

    public HangingBanks(RaisedIsland island)
    {
        if (island.fine is not { } fine || island.Of<BrokenCliffsStep.Made>().rock is not { } rock) return;
        int n = island.n;
        float half = island.plan.half, step = island.step;
        var brooks = (island.plan.made as BrookGround)?.land;
        var worst = new Dictionary<int, Vector3>();
        for (int t = 0; t < fine.tris.Length; t += 3)
        {
            var at = (fine.verts[fine.tris[t]] + fine.verts[fine.tris[t + 1]] + fine.verts[fine.tris[t + 2]]) / 3f;
            int i = Mathf.FloorToInt((at.x + half) / step), j = Mathf.FloorToInt((at.z + half) / step), cell = j * n + i;
            if (!rock.Hole(i, j)) continue;
            float by = at.y - rock.TopAt(at.x, at.z);
            if (by <= Hangs || hung.TryGetValue(cell, out float had) && had >= by) continue;
            (hung[cell], worst[cell]) = (by, at);
        }
        var left = new HashSet<int>(hung.Keys);
        while (left.Count > 0)
        {
            var some = new List<int> { left.Min() };
            left.Remove(some[0]);
            for (int k = 0; k < some.Count; k++)
                for (int d = 0; d < 9; d++)
                    if (left.Remove(some[k] + (d % 3 - 1) + (d / 3 - 1) * n)) some.Add(some[k] + (d % 3 - 1) + (d / 3 - 1) * n);
            int most = some.OrderByDescending(c => hung[c]).First();
            sheets.Add(new Sheet { squares = some.Count, most = hung[most], at = worst[most], byABrook = some.Exists(c => Near(brooks, worst[c])) });
        }
        sheets.Sort((a, b) => b.most.CompareTo(a.most));
    }

    static bool Near(BrookLand brooks, Vector3 at) => brooks != null && brooks.brooks.Exists(b => b.steps.Any(s => (s.at - new Vector2(at.x, at.z)).magnitude < s.half + ByABrook));

    public static List<(int brook, int from, int to, float most)> WaterInTheAir(BrookLand brooks, IBrokenRock rock, float least)
    {
        var all = new List<(int, int, int, float)>();
        for (int b = 0; brooks != null && rock != null && b < brooks.brooks.Count; b++)
        {
            var steps = brooks.brooks[b].steps;
            for (int from = 0; from < steps.Length; from++)
            {
                float most = 0f;
                int to = from;
                for (; to < steps.Length && Over(steps[to], rock) is var by && by > least; to++) most = Mathf.Max(most, by);
                if (to > from) all.Add((b, from, to, most));
                from = to;
            }
        }
        return all;
    }

    public static float Over(in BrookStep s, IBrokenRock rock) => rock.InHole(s.at.x, s.at.y) && (s.level > OnTheSea || rock.TopAt(s.at.x, s.at.y) > 0f) ? s.level - s.deep - rock.TopAt(s.at.x, s.at.y) : 0f;
}

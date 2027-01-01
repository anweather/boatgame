// An island's great outcrops, laid after all its other rocks (684): they share between them the triangles its other rocks left of what all of them had before 667, so no island is dearer than it was and an island with few great ones has richer ones; and each knows its neighbours, so that nobody is kept between two.
using System.Collections.Generic;
using UnityEngine;

static class GreatRocks
{
    internal static bool Stays(IslandPlan plan, Vector3 at, Vector3 size, System.Func<Vector2, bool> broken) => !(broken != null && broken(new Vector2(at.x, at.z)) || plan.Places != null && plan.Places.Clears(new Vector2(at.x, at.z), Mathf.Max(size.x, size.z) * 0.5f));

    internal static void Lay(IslandRocks.Made made, System.Func<IslandRocks.Rock, bool> stays, System.Func<Vector2, float> ground, List<Vector3> verts, List<int> tris)
    {
        var great = new List<int>();
        var feet = new[] { new CragFeet(), new CragFeet() };
        int left = 0;
        for (int k = 0; k < made.rocks.Count; k++)
        {
            var r = made.rocks[k];
            if (!stays(r)) continue;
            left += RockCrag.Before(r.kind) - r.count / 3;
            if (CragBlocks.Is(r.kind, r.size)) great.Add(k);
        }
        for (int k = 0; k < great.Count; k++)
        {
            var r = made.rocks[great[k]];
            r.first = verts.Count;
            var beside = made.rocks.FindAll(o => o.count > 0 && (new Vector2(o.at.x - r.at.x, o.at.z - r.at.z)).magnitude < 1.6f * r.size.x + o.size.x);
            r.told = CragBlocks.Lay(r, beside, feet, Mathf.Min(RockCrag.GreatBudget, left / (great.Count - k)), ground, verts, tris);
            r.count = verts.Count - r.first;
            left -= r.count / 3;
            made.rocks[great[k]] = r;
        }
    }
}

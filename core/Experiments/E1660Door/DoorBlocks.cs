// The great fallen blocks at the Evening Door's foot (#1660): a few, old, as big as houses, lying in the shallow water a stone's throw from the wall in twos and threes, their heads above the sea so that they are seen and broken upon; none in the way in, by the arch, the way up or the village.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class DoorBlocks
{
    const int Groups = 26, KeyFrom = 95000000;
    const float Apart = 46f, Deepest = -7f, LeastHead = 2.2f, MostHead = 8.5f, WaysOff = 34f, SeawayOff = 74f;

    public static List<RockPiece> Of(DoorField field, DoorHeaps heaps)
    {
        var may = new List<(float turn, Vector2 at, Vector2 off, int key)>();
        for (int j = -150; j <= 150; j++)
            for (int i = -150; i <= 150; i++)
            {
                var p = new Vector3(i * 4f, 4f, j * 4f);
                if (Mathf.Abs(field.Old(p)) > 2f || p.x > 60f || field.big.Kept(p.x, p.z) < WaysOff) continue;
                var n = field.Out(p, 5f);
                if (Mathf.Abs(n.y) > 0.6f) continue;
                int key = (j + 200) * 500 + i;
                may.Add((Seeded.Unit(DoorBake.Seed, 17500, key), new Vector2(p.x, p.z), new Vector2(n.x, n.z).normalized, key));
            }
        var chosen = new List<Vector2>();
        var all = new List<RockPiece>();
        foreach (var (_, at, off, key) in may.OrderBy(m => m.turn).ThenBy(m => m.key))
        {
            if (chosen.Count >= Groups) break;
            if (chosen.Any(c => (c - at).magnitude < Apart)) continue;
            float U(int what) => Seeded.Unit(DoorBake.Seed, 17501 + what, key);
            int many = U(0) < 0.4f ? 1 : U(0) < 0.75f ? 2 : 4, laid = 0;
            for (int k = 0; k < many; k++)
            {
                float W(int what) => Seeded.Unit(DoorBake.Seed, 17510 + 16 * k + what, key);
                var to = at + off * (7f + 19f * W(0)) + new Vector2(-off.y, off.x) * ((W(1) - 0.5f) * 13f * many);
                float bed = Mathf.Max(field.big.Height(to.x, to.y), heaps.Level(new Vector3(to.x, 99f, to.y)));
                if (bed < Deepest || bed > 3f || Mathf.Abs(to.y - DoorIsland.DoorNorth) < SeawayOff && to.x < 40f) continue;
                float tall = Mathf.Lerp(LeastHead, MostHead, W(2) * W(2)) * (k == 0 ? 1f : 0.65f) - Mathf.Min(bed, 0f);
                int shape = 3 * (int)(W(3) * 11.99f);
                float across = 0f;
                foreach (var c in DoorStones.All[shape].Corners()) across = Mathf.Max(across, (c - DoorStones.Middle(shape)).magnitude);
                float size = tall / (1.25f * across);
                var p = DoorStones.Of(shape, DoorStones.Volume(shape) * size * size * size);
                (p.leaf, p.winter, p.at) = (shape, 1, new Vector3(to.x, bed + 0.9f * p.round, to.y));
                p.turn = Quaternion.AngleAxis(360f * W(4), Vector3.up) * Quaternion.AngleAxis(38f * W(5), Vector3.right);
                all.Add(p);
                laid++;
            }
            if (laid > 0) chosen.Add(at);
        }
        return all;
    }
}

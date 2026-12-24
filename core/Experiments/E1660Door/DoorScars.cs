// The Evening Door's fresh scars (#1661): chosen as every island's are (FreshScars), from the stretches of its ring some forty metres long, for the Door is the same in every world: never by the arch, over the way in, the way up or the village. Each is a stepped hollow in the wall, a bare cone of its own stone below it, and blocks flung far out.
using System.Collections.Generic;
using UnityEngine;

public sealed class DoorScars
{
    const int OneIn = 14, Each = 1900;
    const float HeapPast = 9f;
    const float LooksAt = 24f, WaysOff = 34f, ArchOff = 104f;

    readonly DoorField field;
    public readonly FreshScars found;
    public readonly List<string> said = new();

    public DoorScars(DoorField field)
    {
        this.field = field;
        var sums = new SortedDictionary<(int, int), (Vector3 at, Vector3 way, int count)>();
        for (int j = -138; j <= 138; j++)
            for (int i = -138; i <= 138; i++)
            {
                var p = new Vector3(i * 4f, LooksAt, j * 4f);
                float f = field.Old(p);
                if (Mathf.Abs(f) > 2.4f) continue;
                var n = field.Out(p, 4f);
                if (Mathf.Abs(n.y) > 0.5f) continue;
                n.y = 0f;
                int side = (int)((Mathf.Atan2(n.z, n.x) + 3.15f) / 1.6f);
                var key = (Mathf.FloorToInt(p.z / FreshScars.Stretch) * 8 + side, Mathf.FloorToInt(p.x / FreshScars.Stretch));
                sums.TryGetValue(key, out var had);
                sums[key] = (had.at + p, had.way + n.normalized, had.count + 1);
            }
        var places = new List<FreshScars.Place>();
        foreach (var ((j, i), sum) in sums)
        {
            if (sum.count < 4) continue;
            Vector3 o = sum.way.normalized, at = sum.at / sum.count, foot = OnTheFace(new Vector3(at.x, 3f, at.z), o);
            float top = field.big.Height(at.x - 14f * o.x, at.z - 14f * o.z), bed = field.big.Height(foot.x + 10f * o.x, foot.z + 10f * o.z);
            foot.y = Mathf.Clamp(field.big.Height(foot.x + 3f * o.x, foot.z + 3f * o.z), 0f, 12f);
            bool may = !DoorBig.ByAStack(new Vector2(at.x, at.z)) && !(at.x < -185f && Mathf.Abs(at.z - DoorIsland.DoorNorth) < ArchOff) && bed < 9f;
            for (int k = 0; k < 4 && may; k++) may = field.big.Kept(foot.x + 10f * k * o.x, foot.z + 10f * k * o.z) > WaysOff - 6f * k;
            float cracked = 0.75f + 0.5f * Shaping.Noise(at.x / 60f, at.z / 60f, 1731);
            said.Add($"{at} outward {o} top {top:0} foot {foot} bed {bed:0} cracked {cracked:0.00} kept {field.big.Kept(foot.x, foot.z):0} {may}");
            places.Add(new FreshScars.Place(j * 4096 + i, foot, o, top - foot.y, cracked, bed < -0.8f ? 1f : 0.5f, may));
        }
        found = new FreshScars(DoorBake.Seed, places, (p, up) => OnTheFace(new Vector3(p.foot.x, p.foot.y + up, p.foot.z), p.outward), OneIn);
    }

    Vector3 OnTheFace(Vector3 p, Vector3 outward)
    {
        for (int k = 0; k < 24; k++) p -= outward * Mathf.Clamp(field.Old(p), -4f, 4f);
        return p;
    }

    public float Hollow(Vector3 p, float old)
    {
        int x = Mathf.FloorToInt(p.x * FreshScar.Unit), y = Mathf.FloorToInt(p.y * FreshScar.Unit), z = Mathf.FloorToInt(p.z * FreshScar.Unit);
        foreach (var s in found.By(p.x, p.z))
            if (s.Bite(x, y, z, out _) is > 0 and var bite) return bite / (float)FreshScar.Unit + old;
        return -99f;
    }

    public float Heap(float x, float z)
    {
        float most = -99f;
        foreach (var s in found.By(x, z))
        {
            s.Below(x, z, out float along, out float outside);
            float aside = Mathf.Max(0f, Mathf.Abs(along + 2.5f * Shaping.Noise(outside / 6f, s.key & 63, 1734)) - 0.3f * s.wide), off = (1f + 0.22f * Shaping.Noise(x / 7f, z / 7f, 1735)) * Mathf.Sqrt(aside * aside + (outside - 2f) * (outside - 2f));
            most = Mathf.Max(most, s.foot.y + s.HeapTall - 0.66f * off + 1.1f * Shaping.Rough(new Vector2(x, z), 4.5f, 3, 1732));
        }
        return most;
    }

    public bool Fresh(Vector3 p) => found.Cut(p);

    public bool Heaped(Vector3 p) => Heap(p.x, p.z) > -9f && found.Heaped(p.x, p.z);

    public List<RockPiece> Strewn()
    {
        var some = new List<RockPiece>();
        for (int n = 0; n < found.all.Count; n++)
            for (int k = 0; k < Each; k++)
            {
                var s = found.all[n];
                int key = 70000000 + n * 10000 + k, shape = DoorStones.Shape(key);
                float U(int what) => Seeded.Unit(DoorBake.Seed, 17400 + what, key);
                bool heaped = k % 7 != 0;
                float outside = 1f + (heaped ? s.HeapOut + 1f : FreshScar.BlocksTo - 2f) * U(0), along = (U(1) - 0.5f) * (heaped ? s.wide + HeapPast : s.wide + 0.6f * outside), big = U(2) * U(2);
                var at = s.foot + s.outward * outside + new Vector3(-s.outward.z, 0f, s.outward.x) * along;
                float level = Mathf.Max(Heap(at.x, at.z), field.big.Height(at.x, at.z));
                if (level < -8f) continue;
                var p = DoorStones.Of(shape, heaped ? 0.1f + (0.4f + 0.11f * outside) * big * U(7) : 0.3f + (2f + 0.45f * outside) * big);
                (p.leaf, p.winter, p.at) = (shape, 40, new Vector3(at.x, level + 0.4f * p.round, at.z));
                p.turn = Quaternion.AngleAxis(360f * U(3), new Vector3(U(4) - 0.5f, U(5) - 0.5f, U(6) - 0.5f).normalized);
                some.Add(p);
            }
        return some;
    }
}

// A stretch of an island's broken cliffs asked as it is drawn from close by (#1660): its finest pieces read back as cubes, and how many stones of them have no hold; and its fallen stones, and whether each lies on that skin.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class IsleStanding
{
    public const float Cell = 0.5f, Beside = 12f;
    public readonly List<(int cubes, Vector3 at)> fell = new();
    public StonesLie lie;
    public int jutting;
    public readonly List<RestingStone> stones = new();
    public readonly SkinBed bed = new();

    public IsleStanding(BrokenCliffs of, Vector3 middle, float half, int tall = 256)
    {
        float size = BrokenSkin.Size(Cell);
        var keys = new List<CliffKey>();
        foreach (var (x, y, z) in BrokenSkin.Chunks(of, Cell))
            if (Mathf.Abs((x + 0.5f) * size - middle.x) < half + size && Mathf.Abs((z + 0.5f) * size - middle.z) < half + size) keys.Add(new CliffKey(CliffKey.Finest, x, y, z));
        var skins = new (Vector3[] at, int[] tris, StoneFace[] faces)[keys.Count];
        Parallel.For(0, keys.Count, k => skins[k] = CliffPiece.Skin(of, keys[k], out _));
        var lo = new Vector3(Mathf.Floor(middle.x - half) + 0.0023f, Mathf.Floor(middle.y) - 8f + 0.0011f, Mathf.Floor(middle.z - half) + 0.0017f);
        int wide = Mathf.RoundToInt(2f * half / Cell);
        var cubes = new SkinCubes(lo, wide, tall, wide, Cell);
        foreach (var s in skins)
        {
            cubes.Add(s.at, s.tris);
            bed.Add(s.at, s.tris);
        }
        var hold = new RockHold(wide, tall, wide);
        hold.Fall(cubes.Grid(), Cell);
        jutting = hold.Jutting;
        foreach (var (count, at) in hold.fell)
            if (Mathf.Min(Mathf.Min(at.x, wide - at.x), Mathf.Min(Mathf.Min(at.z, wide - at.z), tall - at.y)) * Cell > Beside) fell.Add((count, lo + at * Cell));
        for (int k = 0; k < keys.Count; k++)
            foreach (var s in CliffPiece.StonesDrawn(of, keys[k], skins[k].at, skins[k].tris))
                if (Mathf.Abs(s.at.x - middle.x) < half && Mathf.Abs(s.at.z - middle.z) < half) stones.Add(Resting(s));
        lie = StonesLie.Of(stones, (x, z, from) => Mathf.Max(bed.Under(x, z, from), of.InHole(x, z) || of.Drawn(x, z) > from ? SkinBed.Nothing : of.Drawn(x, z)));
    }

    public static RestingStone Resting(in CliffStone s)
    {
        var r = RestingStone.Of(CliffStones.Cut[s.shape], Vector3.zero, s.size);
        (r.at, r.right, r.up, r.ahead) = (s.at, s.right, s.up, s.ahead);
        return r;
    }

    public string Said => $"{fell.Count} stones without a hold, {fell.Sum(f => f.cubes) * Cell * Cell * Cell:0} m3, the largest {(fell.Count > 0 ? fell.Max(f => f.cubes) : 0) * Cell * Cell * Cell:0.0} m3; of {lie}";
}

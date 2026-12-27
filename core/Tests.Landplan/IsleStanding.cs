// A stretch of an island's broken cliffs asked as it is drawn from close by (#1660): its rock at the finest as cubes, and its skin read back as cubes (with some slack, for a skin rounds a neck of stone thinner; not at its rim, where the island's own ground goes on, nor of either outside the hole, where that ground is what is drawn), and how many stones of each have no hold; and its fallen stones, and whether each lies on that skin.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class IsleStanding
{
    public const float Cell = 0.5f, Beside = 12f, Rounded = 1.3f, RimWide = 4f;
    public readonly List<(int cubes, Vector3 at)> fell = new();
    public StonesLie lie;
    public readonly List<(int cubes, Vector3 at)> seen = new();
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
        void Ask(ulong[] grid, float share, List<(int, Vector3)> into)
        {
            hold.Fall(grid, Cell, share);
            foreach (var (count, at) in hold.fell)
                if (Mathf.Min(Mathf.Min(at.x, wide - at.x), Mathf.Min(Mathf.Min(at.z, wide - at.z), tall - at.y)) * Cell > Beside) into.Add((count, lo + at * Cell));
        }
        Ask(Rock(of, lo, wide, tall), 1f, fell);
        fell.RemoveAll(f => !of.InHole(f.at.x, f.at.z));
        Ask(cubes.Grid(), Rounded, seen);
        seen.RemoveAll(f => Rim(of, f.at));
        for (int k = 0; k < keys.Count; k++)
            foreach (var s in CliffPiece.StonesDrawn(of, keys[k], skins[k].at, skins[k].tris))
                if (Mathf.Abs(s.at.x - middle.x) < half && Mathf.Abs(s.at.z - middle.z) < half) stones.Add(Resting(s));
        lie = StonesLie.Of(stones, (x, z, from) => Mathf.Max(bed.Under(x, z, from), of.InHole(x, z) || of.Drawn(x, z) > from ? SkinBed.Nothing : of.Drawn(x, z)));
    }

    static bool Rim(BrokenCliffs of, Vector3 at)
    {
        for (int k = 0; k < 9; k++)
            if (!of.InHole(at.x + (k % 3 - 1) * RimWide, at.z + (k / 3 - 1) * RimWide)) return true;
        return false;
    }

    static ulong[] Rock(BrokenCliffs of, Vector3 lo, int wide, int tall)
    {
        int words = tall / 64, x0 = Mathf.RoundToInt(lo.x / Cell), y0 = Mathf.RoundToInt(lo.y / Cell), z0 = Mathf.RoundToInt(lo.z / Cell);
        var grid = new ulong[wide * wide * words];
        var held = of.Hold(Cell);
        Parallel.For(0, wide, () => new BrokenCliffs.Seen(), (z, state, eye) =>
        {
            for (int x = 0; x < wide; x++)
                for (int y = 0; y < tall; y++)
                    if (held.Stands(x0 + x, y0 + y, z0 + z, eye)) grid[(z * wide + x) * words + (y >> 6)] |= 1UL << (y & 63);
            return eye;
        }, _ => { });
        return grid;
    }

    public static RestingStone Resting(in CliffStone s)
    {
        var r = RestingStone.Of(CliffStones.Cut[s.shape], Vector3.zero, s.size);
        (r.at, r.right, r.up, r.ahead) = (s.at, s.right, s.up, s.ahead);
        return r;
    }

    public string Said => $"{fell.Count} stones without a hold, {fell.Sum(f => f.cubes) * Cell * Cell * Cell:0} m3, the largest {(fell.Count > 0 ? fell.Max(f => f.cubes) : 0) * Cell * Cell * Cell:0.0} m3, and {seen.Count} of {seen.Sum(f => f.cubes) * Cell * Cell * Cell:0.0} m3 in the skin as drawn; of {lie}";
}

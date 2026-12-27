// The Evening Door's rock asked as it is drawn (#1660): its skin at one fineness read back as metre cubes, and which stones of it have no hold; and its fallen stones, and whether each lies on that skin and the ground beside it. A piece of over 500 m3 counts only if it hangs however the cubes are laid: a pinhole read into sound stone once hung the whole arch, at one laying of four.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class DoorStanding
{
    public static StonesLie Lying(DoorRock rock, EveningDoorIsle isle) => StonesLie.Of(rock.stones.Select(s => Resting(rock, s)).ToList(), Bed(rock, isle));

    public static System.Func<float, float, float, float> Bed(DoorRock rock, EveningDoorIsle isle)
    {
        int n = new IslandPlan { half = EveningDoorPlace.Half }.GridPoints(out float step);
        const float Half = EveningDoorPlace.Half;
        var heights = new float[n * n];
        for (int k = 0; k < heights.Length; k++) heights[k] = isle.Height(new Vector2(k % n * step - Half, k / n * step - Half));
        var door = new DoorCliffs(rock, heights, n, step, Half);
        var skin = new SkinBed();
        foreach (var c in rock.cubes) skin.Add(c.levels[0].at, c.levels[0].tris);
        return (x, z, from) =>
        {
            float ground = door.InHole(x, z) ? SkinBed.Nothing : door.Drawn(x, z);
            return Mathf.Max(skin.Under(x, z, from), ground > from ? SkinBed.Nothing : ground);
        };
    }

    public static RestingStone Resting(DoorRock rock, in DoorRockStone s)
    {
        var corners = System.Array.ConvertAll(rock.shapes[s.shape], c => c);
        var faces = rock.shapeFaces[s.shape];
        var ways = new List<Vector3>();
        var past = new List<float>();
        float size = s.size;
        for (int k = 0; k < corners.Length; k++) corners[k] *= size;
        for (int t = 0; t < faces.Length; t += 3)
        {
            var n = Vector3.Cross(corners[faces[t + 1]] - corners[faces[t]], corners[faces[t + 2]] - corners[faces[t]]);
            if (n.sqrMagnitude < 1e-12f) continue;
            n = n.normalized;
            if (ways.Any(w => Vector3.Dot(w, n) > 0.99999f)) continue;
            ways.Add(n);
            past.Add(corners.Max(c => Vector3.Dot(c, n)));
        }
        return new RestingStone(corners, ways.ToArray(), past.ToArray()) { at = s.at, right = s.turn * Vector3.right, up = s.turn * Vector3.up, ahead = s.turn * Vector3.forward };
    }

    const int Tile = 128, Margin = 32, Low = -16, Tall = 384;

    public const int Crumb = 4;
    const int Great = 500;
    static readonly Vector3[] Laid = { new(0.0137f, 0.5f, 0.0171f), new(0.2713f, 0.5f, 0.2371f), new(0.1137f, 0.5f, 0.0171f) };

    public static List<(int cubes, Vector3 at)> Fallen(DoorRock rock, int level)
    {
        var all = new List<(int, Vector3)>[100];
        Parallel.For(0, all.Length, k =>
        {
            int i = k % 10 - 5, j = k / 10 - 5;
            all[k] = Fallen(rock, level, i, j, Laid[0]).Where(f => f.at.x >= i * Tile && f.at.x < (i + 1) * Tile && f.at.z >= j * Tile && f.at.z < (j + 1) * Tile).ToList();
            if (!all[k].Any(f => f.Item1 > Great)) return;
            var again = Laid.Skip(1).Select(laid => Fallen(rock, level, i, j, laid)).ToList();
            all[k].RemoveAll(f => f.Item1 > Great && again.Any(some => !some.Any(o => o.cubes > f.Item1 / 2)));
        });
        return all.SelectMany(a => a).ToList();
    }

    static List<(int cubes, Vector3 at)> Fallen(DoorRock rock, int level, int i, int j, Vector3 laid)
    {
        Vector3 lo = new Vector3(i * Tile - Margin, Low, j * Tile - Margin) + laid, hi = lo + new Vector3(Tile + 2 * Margin, Tall, Tile + 2 * Margin);
        var near = rock.cubes.Where(c => c.lo.x < hi.x && c.hi.x > lo.x && c.lo.z < hi.z && c.hi.z > lo.z).ToList();
        if (near.Count == 0) return new List<(int, Vector3)>();
        var cubes = new SkinCubes(lo, Tile + 2 * Margin, Tall, Tile + 2 * Margin, 1f);
        foreach (var c in near) cubes.Add(c.levels[level].at, c.levels[level].tris);
        var hold = new RockHold(cubes.nx, cubes.ny, cubes.nz);
        hold.Fall(cubes.Grid(), 1f);
        return hold.fell.ConvertAll(f => (f.cubes, lo + f.middle));
    }
}

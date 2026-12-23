// The Evening Door's ring as chunks to be streamed (#1660): the cubes of DoorRock joined by eights at their two coarser skins, so the ring far off is few draws, the coarsest kept with the island; a block's finer skin gives way to its own cubes, and a cube to its own finest, by DoorRock's distances (what is columns finer for longer).
using System.Collections.Generic;
using UnityEngine;

public sealed class DoorChunks : RockChunks
{
    public const float Lets = 1.15f;
    public const int BlocksTo = 1;

    readonly DoorRock rock;
    readonly CliffKey[] block;
    readonly Dictionary<CliffKey, List<int>> cubes = new();
    readonly Dictionary<CliffKey, (Vector3 lo, Vector3 hi, bool columns)> blocks = new();

    public DoorChunks(DoorRock rock)
    {
        this.rock = rock;
        block = new CliffKey[rock.cubes.Count];
        for (int k = 0; k < block.Length; k++)
        {
            var c = rock.cubes[k];
            block[k] = BlockOf(c);
            if (!cubes.TryGetValue(block[k], out var some))
            {
                cubes[block[k]] = some = new List<int>();
                blocks[block[k]] = (c.lo, c.hi, c.columns);
            }
            some.Add(k);
            var b = blocks[block[k]];
            blocks[block[k]] = (Vector3.Min(b.lo, c.lo), Vector3.Max(b.hi, c.hi), b.columns || c.columns);
        }
        for (int level = 0; level <= BlocksTo; level++)
        {
            var keys = new List<CliffKey>(cubes.Count);
            foreach (var b in cubes.Keys) keys.Add(new CliffKey(level, b.x, b.y, b.z));
            List(level, keys);
        }
        for (int level = BlocksTo + 1; level < CliffKey.Levels; level++)
        {
            var keys = new List<CliffKey>(block.Length);
            for (int k = 0; k < block.Length; k++) keys.Add(new CliffKey(level, k, 0, 0));
            List(level, keys);
        }
    }

    public static CliffKey BlockAt(Vector3 p)
    {
        const float Wide = 2f * DoorRock.Cube;
        return new CliffKey(0, Mathf.FloorToInt(p.x / Wide), Mathf.FloorToInt((p.y + DoorRock.Under) / Wide), Mathf.FloorToInt(p.z / Wide));
    }

    static CliffKey BlockOf(DoorRockCube c)
    {
        var s = c.levels[0];
        return BlockAt(s.Faces > 0 ? (s.at[s.tris[0]] + s.at[s.tris[1]] + s.at[s.tris[2]]) / 3f : Vector3.zero);
    }

    public IReadOnlyList<int> CubesOf(CliffKey key) => key.level <= BlocksTo ? cubes[Coarsest(key)] : new[] { key.x };

    static CliffKey Coarsest(CliffKey key) => new(0, key.x, key.y, key.z);

    public CliffKey Block(int cube) => block[cube];

    public static int Fineness(CliffKey key) => DoorRock.Levels - 1 - key.level;

    public override int KeptTo => 0;

    public override bool Solids => false;

    public override CliffKey Over(CliffKey key) => key.level == BlocksTo + 1 ? new CliffKey(BlocksTo, block[key.x].x, block[key.x].y, block[key.x].z) : new CliffKey(key.level - 1, key.x, key.y, key.z);

    public override float Away(CliffKey key, Vector3 eye)
    {
        if (key.level > BlocksTo) return DoorRock.Off(rock.cubes[key.x], eye);
        var (lo, hi, _) = blocks[Coarsest(key)];
        return (Vector3.Max(lo, Vector3.Min(hi, eye)) - eye).magnitude;
    }

    public override float Within(CliffKey key) => DoorRock.FinerWithin(key.level <= BlocksTo ? blocks[Coarsest(key)].columns : key.level == BlocksTo + 1 ? blocks[block[key.x]].columns : rock.cubes[key.x].columns, Fineness(key));

    public override float Till(CliffKey key) => Within(key) * Lets;
}

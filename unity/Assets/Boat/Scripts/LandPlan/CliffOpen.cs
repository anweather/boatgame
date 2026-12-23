// How open to the sky and the light a place on an island's broken cliffs lies (#1660): the rock as a grid of 2 m, a block made when it is first asked, looked through in a few set ways from the place, so a gully, a roof and the foot of a block are darker. The same at every fineness of the skin, so a chunk that changes its fineness does not change its light.
using System.Collections.Generic;
using UnityEngine;

public sealed class CliffOpen
{
    const int Side = 16, Ways = 14;
    const float Cell = 2f, Least = 0.22f;
    static readonly float[] Steps = { 2.6f, 5.2f, 9f };

    readonly BrokenCliffs of;
    readonly Dictionary<(int, int, int), ulong[]> blocks = new();
    static readonly Vector3[] ways = Spread();

    public CliffOpen(BrokenCliffs of) => this.of = of;

    static Vector3[] Spread()
    {
        var all = new Vector3[Ways];
        for (int k = 0; k < Ways; k++)
        {
            float y = 1f - 2f * (k + 0.5f) / Ways, a = k * 2.39996f, r = Mathf.Sqrt(1f - y * y);
            all[k] = new Vector3(r * Mathf.Cos(a), y, r * Mathf.Sin(a));
        }
        return all;
    }

    ulong[] Block(int x, int y, int z)
    {
        lock (blocks)
            if (blocks.TryGetValue((x, y, z), out var known)) return known;
        var made = new ulong[Side * Side * Side / 64];
        var seen = new BrokenCliffs.Seen();
        int unit = Mathf.RoundToInt(Cell * BrokenCliffs.Unit);
        for (int k = 0; k < Side; k++)
            for (int i = 0; i < Side; i++)
            {
                int gx = x * Side + i, gz = z * Side + k;
                float px = gx * Cell, pz = gz * Cell, ground = of.Ground(px, pz), heap = of.Heap(px, pz);
                var spare = of.Spare(px, pz);
                for (int j = 0; j < Side; j++)
                {
                    int gy = y * Side + j;
                    float up = gy * Cell;
                    if (up >= ground && up >= heap || of.At(gx * unit, gy * unit, gz * unit, ground, heap, spare, seen, out _) == RockSide.Air) continue;
                    int bit = (k * Side + i) * Side + j;
                    made[bit >> 6] |= 1ul << (bit & 63);
                }
            }
        lock (blocks) blocks[(x, y, z)] = made;
        return made;
    }

    public sealed class Eye
    {
        internal (int, int, int) key = (int.MinValue, 0, 0);
        internal ulong[] block;
    }

    bool Rock(Vector3 p, Eye eye)
    {
        int x = Mathf.RoundToInt(p.x / Cell), y = Mathf.RoundToInt(p.y / Cell), z = Mathf.RoundToInt(p.z / Cell);
        var key = (x >> 4, y >> 4, z >> 4);
        if (key != eye.key)
        {
            eye.block = Block(key.Item1, key.Item2, key.Item3);
            eye.key = key;
        }
        int bit = ((z & 15) * Side + (x & 15)) * Side + (y & 15);
        return (eye.block[bit >> 6] >> (bit & 63) & 1ul) != 0;
    }

    public float At(Vector3 p, Vector3 n, Eye eye)
    {
        float sum = 0f, all = 0f;
        foreach (var way in ways)
        {
            float facing = Vector3.Dot(way, n);
            if (facing < 0.08f) continue;
            float weight = facing * (0.65f + 0.35f * way.y), seen = 1f;
            all += weight;
            for (int s = 0; s < Steps.Length; s++)
            {
                if (!Rock(p + n * 0.9f + way * Steps[s], eye)) continue;
                seen = 0.7f * s / Steps.Length;
                break;
            }
            sum += weight * seen;
        }
        return all > 0f ? Mathf.Max(Least, sum / all) : 1f;
    }

    public int Held
    {
        get
        {
            lock (blocks) return blocks.Count * Side * Side * Side / 8;
        }
    }
}

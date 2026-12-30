// Clefts of an island's broken cliffs choked with fallen rock (#1770): where one would drop in and not get out again the bottom is filled with loose stone, level as far as its round and falling away beyond it. Each is a place, the height it is filled to and its round, found by core/Experiments/E1770 (worn-chokes) and told to BrokenCliffs with what is spared.
using System.Collections.Generic;
using UnityEngine;

public sealed class ChokedClefts
{
    public const float Lies = 0.75f, RunsOut = 2.5f, Square = 8f;

    public readonly Vector4[] all;
    readonly Dictionary<(int, int), List<Vector4>> near = new();

    public ChokedClefts(Vector4[] all)
    {
        this.all = all;
        foreach (var c in all) Lie(c, c.w + RunsOut);
    }

    void Lie(Vector4 c, float reach)
    {
        for (int j = Mathf.FloorToInt((c.z - reach) / Square); j <= Mathf.FloorToInt((c.z + reach) / Square); j++)
            for (int i = Mathf.FloorToInt((c.x - reach) / Square); i <= Mathf.FloorToInt((c.x + reach) / Square); i++)
                if (near.TryGetValue((i, j), out var some)) some.Add(c);
                else near[(i, j)] = new List<Vector4> { c };
    }

    public float At(float x, float z)
    {
        float most = BrokenCliffs.NoHeap;
        if (!near.TryGetValue((Mathf.FloorToInt(x / Square), Mathf.FloorToInt(z / Square)), out var some)) return most;
        foreach (var c in some)
        {
            float dx = x - c.x, dz = z - c.z, off = Mathf.Sqrt(dx * dx + dz * dz) - c.w;
            if (off < RunsOut) most = Mathf.Max(most, c.y - Lies * Mathf.Max(0f, off));
        }
        return most;
    }
}

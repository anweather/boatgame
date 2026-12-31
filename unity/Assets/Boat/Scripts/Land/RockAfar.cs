// An island's broken cliffs as its far shape knows them before the island is raised (643): how much higher or lower the broken rock stands than the ground drawn, on the far shape's own lattice, so the stacks, the notches and the ledges are there from the start, no far tree stands where the rock has none, and the far cliffs wear the light their stone has. Only the rock's first laying is asked (BrokenCliffs, fromAfar); how far each place lies behind the face is kept for the island's own rock, which takes it over where the ground is the same (Lent).
using System.Collections.Generic;
using UnityEngine;

public sealed class RockAfar : IRockAfar
{
    public const int Points = 161;
    public const float RisesAsRock = 0.62f, RisesAsTurf = 0.3f, GrownOver = 0.12f;

    readonly float[] off = new float[Points * Points], wall = new float[Points * Points], tops = new float[Points * Points];
    readonly bool[] broken = new bool[Points * Points];
    readonly float half, every;
    readonly Color stone, turf;
    readonly Dictionary<Vector2, bool> refused = new();
    readonly BrokenCliffs.Seen seen = new();
    BrokenCliffs first;

    public RockAfar(BrokenCliffs cliffs, float half, CliffLook look, string rock)
    {
        (first, this.half, every) = (cliffs, half, half * 2f / (Points - 1));
        (stone, turf) = (Color.Lerp(look.StoneAfar * LightOf(rock), look.TurfAfar, GrownOver), look.TurfAfar);
        LowWork.For(0, Points, j => Topped(cliffs, j));
        for (int k = 0; k < wall.Length; k++)
            if (broken[k]) wall[k] = Mathf.InverseLerp(RisesAsTurf, RisesAsRock, SteepestBeside(k % Points, k / Points));
    }

    void Topped(BrokenCliffs cliffs, int j)
    {
        var mine = new BrokenCliffs.Seen();
        for (int i = 0; i < Points; i++)
        {
            float x = i * every - half, z = j * every - half, drawn = cliffs.Drawn(x, z);
            int k = j * Points + i;
            broken[k] = cliffs.InHole(x, z);
            tops[k] = broken[k] ? cliffs.TopFromAfar(x, z, mine) : drawn;
            off[k] = tops[k] - drawn;
        }
    }

    float SteepestBeside(int i, int j)
    {
        float Rises(int a, int b) => a < 0 || b < 0 || a >= Points || b >= Points ? 0f : Mathf.Abs(tops[b * Points + a] - tops[j * Points + i]) / every;
        return Mathf.Max(Mathf.Max(Rises(i - 1, j), Rises(i + 1, j)), Mathf.Max(Rises(i, j - 1), Rises(i, j + 1)));
    }

    static float LightOf(string rock) => rock == RockKind.Sandstone.name ? 0.62f : rock == RockKind.Granite.name ? 0.8f : rock == RockKind.Chalk.name ? 0.8f : 1.3f;

    public BrokenCliffs Lent()
    {
        lock (refused)
        {
            var lent = first;
            first = null;
            return lent;
        }
    }

    bool Cell(Vector2 local, out int k, out float u, out float v)
    {
        float x = (local.x + half) / every, z = (local.y + half) / every;
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(z);
        (k, u, v) = (j * Points + i, x - i, z - j);
        return i >= 0 && j >= 0 && i < Points - 1 && j < Points - 1;
    }

    float Between(float[] of, Vector2 local) => Cell(local, out int k, out float u, out float v) ? Mathf.Lerp(Mathf.Lerp(of[k], of[k + 1], u), Mathf.Lerp(of[k + Points], of[k + Points + 1], u), v) : 0f;

    public float Off(Vector2 local) => Between(off, local);

    public bool Broken(Vector2 local) => Cell(local, out int k, out _, out _) && (broken[k] || broken[k + 1] || broken[k + Points] || broken[k + Points + 1]);

    public bool Refuses(Vector2 local)
    {
        if (!Broken(local)) return false;
        lock (refused)
        {
            if (refused.TryGetValue(local, out bool known)) return known;
            float by = first is { } cliffs ? cliffs.InHole(local.x, local.y) ? cliffs.TopFromAfar(local.x, local.y, seen) - cliffs.Drawn(local.x, local.y) : 0f : Off(local);
            return refused[local] = Mathf.Abs(by) > BrokenCliffs.ChangedBy;
        }
    }

    public float Share(Vector2 local) => Between(wall, local);

    public Color Over(Vector2 local, Color ground)
    {
        if (!Broken(local)) return ground;
        var c = Color.Lerp(turf, stone, Share(local));
        c.a = 1f;
        return c;
    }
}

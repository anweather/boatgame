// An island's broken cliffs as its far shape knows them before the island is raised (643): how high the broken rock stands, on the far shape's own lattice, so the stacks, the notches and the ledges are there from the start, no far tree stands where the rock has none, and the far cliffs wear the light their stone has. Only the rock's first laying is asked (BrokenCliffs, fromAfar), and it is let go once the island lays its own.
using System.Collections.Generic;
using UnityEngine;

public sealed class RockAfar : IRockAfar
{
    public const int Cells = 160, FinestTimes = 4;
    public const float FinerTo = 6f;
    public const float RisesAsRock = 0.62f, RisesAsTurf = 0.3f, GrownOver = 0.12f;

    readonly float[] share, wall, tops;
    readonly bool[] broken;
    readonly float half, every;
    readonly Color stone, turf;
    readonly Vector3[] masses;
    readonly Dictionary<Vector2, bool> refused = new();
    readonly BrokenCliffs.Seen seen = new();
    readonly int points;
    BrokenCliffs first;

    public int Finer { get; }

    public Color Ledge => turf;

    readonly SplitRock parted;

    public System.Func<Vector3, uint> Masses()
    {
        var kept = new MassesKept();
        return at => parted == null ? 0u : parted.MassOf(at.x, at.y, at.z, kept);
    }

    public RockAfar(BrokenCliffs cliffs, float half, CliffLook look, string rock)
    {
        Finer = cliffs.layers?.masses == null ? 1 : Mathf.Clamp(Mathf.RoundToInt(half * 2f / Cells / FinerTo), 1, FinestTimes);
        points = Cells * Finer + 1;
        (first, this.half, every) = (cliffs, half, half * 2f / (points - 1));
        (share, wall, tops, broken) = (new float[points * points], new float[points * points], new float[points * points], new bool[points * points]);
        (stone, turf) = (Color.Lerp(look.StoneAfar * LightOf(rock), look.TurfAfar, GrownOver), cliffs.layers?.masses == null ? look.TurfAfar : new Color(look.turf.x, look.turf.y, look.turf.z));
        if (cliffs.layers?.masses != null) masses = new Vector3[points * points];
        LowWork.For(0, points, j => Topped(cliffs, j));
        parted = cliffs.layers?.masses;
        if (parted != null) LowWork.For(0, points, j => Shaded(parted, look, LightOf(cliffs.layers.page), j, masses));
        for (int k = 0; k < wall.Length; k++)
            if (broken[k]) wall[k] = Mathf.InverseLerp(RisesAsTurf, RisesAsRock, SteepestBeside(k % points, k / points));
    }

    void Topped(BrokenCliffs cliffs, int j)
    {
        var mine = new BrokenCliffs.Seen();
        for (int i = 0; i < points; i++)
        {
            float x = i * every - half, z = j * every - half, drawn = cliffs.Drawn(x, z);
            int k = j * points + i;
            broken[k] = cliffs.InHole(x, z);
            tops[k] = broken[k] ? cliffs.TopFromAfar(x, z, mine) : drawn;
            share[k] = broken[k] ? 1f : 0f;
        }
    }

    const float UnderTheTop = 4f;

    void Shaded(SplitRock parted, CliffLook look, float light, int j, Vector3[] into)
    {
        var kept = new MassesKept();
        var plain = new Vector3(look.StoneAfar.r, look.StoneAfar.g, look.StoneAfar.b);
        for (int i = 0; i < points; i++)
            if (broken[j * points + i]) into[j * points + i] = light * parted.ColourAfar(plain, i * every - half, tops[j * points + i] - UnderTheTop, j * every - half, kept);
    }

    static float LightOf(LayerPage page) => page == LayerPage.SandstoneBeds ? 0.42f : page == LayerPage.GraniteLumps ? 0.8f : page == LayerPage.DoleriteMasses ? 0.85f : 1.3f;

    float SteepestBeside(int i, int j)
    {
        float Rises(int a, int b) => a < 0 || b < 0 || a >= points || b >= points ? 0f : Mathf.Abs(tops[b * points + a] - tops[j * points + i]) / every;
        return Mathf.Max(Mathf.Max(Rises(i - 1, j), Rises(i + 1, j)), Mathf.Max(Rises(i, j - 1), Rises(i, j + 1)));
    }

    static float LightOf(string rock) => rock == RockKind.Sandstone.name ? 0.62f : rock == RockKind.Granite.name ? 0.8f : rock == RockKind.Chalk.name ? 0.8f : 1.3f;

    public void LetGo()
    {
        lock (refused) first = null;
    }

    bool Cell(Vector2 local, out int k, out float u, out float v)
    {
        float x = (local.x + half) / every, z = (local.y + half) / every;
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(z);
        (k, u, v) = (j * points + i, x - i, z - j);
        return i >= 0 && j >= 0 && i < points - 1 && j < points - 1;
    }

    float Between(float[] of, Vector2 local) => Cell(local, out int k, out float u, out float v) ? Mathf.Lerp(Mathf.Lerp(of[k], of[k + 1], u), Mathf.Lerp(of[k + points], of[k + points + 1], u), v) : 0f;

    public float Stands(Vector2 local, float ground) => Between(share, local) is > 0f and var rock ? Mathf.Lerp(ground, Between(tops, local), rock) : ground;

    public bool Broken(Vector2 local) => Cell(local, out int k, out _, out _) && (broken[k] || broken[k + 1] || broken[k + points] || broken[k + points + 1]);

    public bool Refuses(Vector2 local)
    {
        if (!Broken(local)) return false;
        lock (refused)
        {
            if (refused.TryGetValue(local, out bool known)) return known;
            float by = first is { } cliffs ? cliffs.InHole(local.x, local.y) ? cliffs.TopFromAfar(local.x, local.y, seen) - cliffs.Drawn(local.x, local.y) : 0f : Between(share, local);
            return refused[local] = Mathf.Abs(by) > BrokenCliffs.ChangedBy;
        }
    }

    public float Share(Vector2 local) => Between(wall, local);

    Color MassAt(Vector2 local)
    {
        int i = Mathf.Clamp(Mathf.RoundToInt((local.x + half) / every), 0, points - 1), j = Mathf.Clamp(Mathf.RoundToInt((local.y + half) / every), 0, points - 1);
        var c = masses[j * points + i];
        return c == Vector3.zero ? stone : new Color(c.x, c.y, c.z);
    }

    public Color Over(Vector2 local, Color ground)
    {
        if (!Broken(local)) return ground;
        var c = Color.Lerp(turf, masses == null ? stone : Color.Lerp(MassAt(local), turf, GrownOver), Share(local));
        c.a = 1f;
        return c;
    }
}

// An island's broken cliffs as its far shape knows them before the island is raised (643): how high the broken rock stands, on the far shape's own lattice, so the stacks, the notches and the ledges are there from the start, no far tree stands where the rock has none, and the far cliffs wear the light their stone has. Where the rock falls steeply between two points of the lattice, both are moved to its rim (657), so that a tower with two or three points across keeps its broad head and its upright sides. Only the rock's first laying is asked (BrokenCliffs, fromAfar); what the finished island spares of it, its ways and its footpath, is told once these are known (Spares), and the rock is let go once the island has laid its own.
using System.Collections.Generic;
using UnityEngine;

public sealed class RockAfar : IRockAfar
{
    public const int Cells = 160, FinestTimes = 4;
    public const float FinerTo = 6f;
    public const float RisesAsRock = 0.62f, RisesAsTurf = 0.3f, GrownOver = 0.12f;
    public const float Falls = 4f, Lip = 0.45f, MovesMost = 0.4f, Folded = 0.08f, Unfolds = 0.6f, Around = 0.2f, Upper = 0.7f, Uneven = 3f;
    const int Turns = 6, Halvings = 2;
    const float Tile = BrokenCliffs.BlockWide, UnderTheTop = 4f;

    readonly float[] share, wall, tops, across, along;
    readonly bool[] broken;
    readonly Vector2[] aside;
    readonly Vector3[] masses;
    readonly int points;
    readonly float half, every, light;
    readonly Color stone, turf;
    readonly Vector3 plain;
    readonly SplitRock parted;
    readonly Dictionary<Vector2, bool> refused = new();
    BrokenCliffs.Seen seen = new();
    BrokenCliffs first;
    bool spared, letGo;

    public int Finer { get; }

    public Color Ledge => turf;

    public const float EvenedWhenRound = 13f;

    public float Evened => parted is { Rounded: true } ? EvenedWhenRound : 0f;

    public System.Func<Vector3, uint> Masses()
    {
        var kept = new MassesKept();
        return at => parted == null ? 0u : parted.MassOf(at.x, at.y, at.z, kept);
    }

    public RockAfar(BrokenCliffs cliffs, float half, CliffLook look, string rock)
    {
        parted = cliffs.layers?.masses;
        Finer = parted == null ? 1 : Mathf.Clamp(Mathf.RoundToInt(half * 2f / Cells / FinerTo), 1, FinestTimes);
        points = Cells * Finer + 1;
        (first, this.half, every) = (cliffs, half, half * 2f / (points - 1));
        int all = points * points;
        (share, wall, tops, across, along) = (new float[all], new float[all], new float[all], new float[all], new float[all]);
        (broken, aside) = (new bool[all], new Vector2[all]);
        (stone, turf) = (Color.Lerp(look.StoneAfar * LightOf(rock), look.TurfAfar, GrownOver), parted == null ? look.TurfAfar : new Color(look.turf.x, look.turf.y, look.turf.z));
        if (parted != null) (masses, plain, light) = (new Vector3[all], new Vector3(look.StoneAfar.r, look.StoneAfar.g, look.StoneAfar.b), LightOf(cliffs.layers.page));
        Found(cliffs, null);
    }

    void Found(BrokenCliffs cliffs, bool[] anew)
    {
        int tiles = Mathf.CeilToInt(half * 2f / Tile) + 1;
        LowWork.For(0, tiles * tiles, k => Topped(cliffs, k % tiles, k / tiles, anew));
        var middles = (float[])tops.Clone();
        LowWork.For(1, points - 1, j => Headed(cliffs, middles, j, anew));
        LowWork.For(0, points - 1, j => Rimmed(cliffs, j, anew));
        ToTheRims();
        if (parted != null) LowWork.For(0, points, j => Shaded(j, anew));
        for (int k = 0; k < wall.Length; k++)
            if (broken[k]) wall[k] = Mathf.InverseLerp(RisesAsTurf, RisesAsRock, SteepestBeside(k % points, k / points));
    }

    static float Stood(BrokenCliffs cliffs, BrokenCliffs.Seen mine, float x, float z) => cliffs.InHole(x, z) ? cliffs.TopFromAfar(x, z, mine) : cliffs.Drawn(x, z);

    (int from, int till) Of(int tile)
    {
        int first = Mathf.FloorToInt(-half / Tile);
        return (Mathf.Max(0, Mathf.CeilToInt(((first + tile) * Tile + half) / every)), Mathf.Min(points, Mathf.CeilToInt(((first + tile + 1) * Tile + half) / every)));
    }

    void Topped(BrokenCliffs cliffs, int tileX, int tileZ, bool[] anew)
    {
        var mine = new BrokenCliffs.Seen(true);
        var (left, right) = Of(tileX);
        var (low, high) = Of(tileZ);
        for (int j = low; j < high; j++)
            for (int i = left; i < right; i++)
            {
                int k = j * points + i;
                if (anew != null && !anew[k]) continue;
                float x = i * every - half, z = j * every - half;
                broken[k] = cliffs.InHole(x, z);
                tops[k] = Stood(cliffs, mine, x, z);
                share[k] = broken[k] ? 1f : 0f;
            }
    }

    void Headed(BrokenCliffs cliffs, float[] middles, int j, bool[] anew)
    {
        var mine = new BrokenCliffs.Seen(true);
        for (int i = 1; i < points - 1; i++)
        {
            int k = j * points + i;
            if (!broken[k] || anew != null && !anew[k] || Mathf.Max(Mathf.Max(Off(k - 1), Off(k + 1)), Mathf.Max(Off(k - points), Off(k + points))) < Uneven) continue;
            float x = i * every - half, z = j * every - half;
            float most = tops[k];
            for (int corner = 0; corner < 4; corner++) most = Mathf.Max(most, Stood(cliffs, mine, x + (corner % 2 * 2 - 1) * Around * every, z + (corner / 2 * 2 - 1) * Around * every));
            tops[k] = Mathf.Lerp(tops[k], most, Upper);

            float Off(int beside) => Mathf.Abs(middles[k] - middles[beside]);
        }
    }

    void Rimmed(BrokenCliffs cliffs, int j, bool[] anew)
    {
        var mine = new BrokenCliffs.Seen(true);
        for (int i = 0; i < points - 1; i++)
        {
            int k = j * points + i;
            if (anew == null || anew[k] || anew[k + 1]) across[k] = Rim(cliffs, mine, k, k + 1, 1f, 0f);
            if (anew == null || anew[k] || anew[k + points]) along[k] = Rim(cliffs, mine, k, k + points, 0f, 1f);
        }
    }

    float Rim(BrokenCliffs cliffs, BrokenCliffs.Seen mine, int a, int b, float x, float z)
    {
        if (!broken[a] && !broken[b] || Mathf.Abs(tops[a] - tops[b]) < Falls) return -1f;
        float middle = (tops[a] + tops[b]) * 0.5f, from = 0f, to = 1f;
        for (int k = 0; k < Halvings; k++)
        {
            float t = (from + to) * 0.5f;
            if (Stood(cliffs, mine, (a % points + x * t) * every - half, (a / points + z * t) * every - half) > middle == tops[a] > middle) from = t;
            else to = t;
        }
        return (from + to) * 0.5f;
    }

    void ToTheRims()
    {
        for (int j = 1; j < points - 1; j++)
            for (int i = 1; i < points - 1; i++)
            {
                int k = j * points + i;
                aside[k] = new Vector2(Toward(across[k]) - Toward(across[k - 1] < 0f ? -1f : 1f - across[k - 1]), Toward(along[k]) - Toward(along[k - points] < 0f ? -1f : 1f - along[k - points])) * every;
            }
        for (int turn = 0; turn < Turns && Unfolded(turn == Turns - 1 ? 0f : Unfolds); turn++) { }
    }

    static float Toward(float rim) => rim < 0f ? 0f : Mathf.Clamp(rim - Lip, 0f, MovesMost);

    bool Unfolded(float left)
    {
        var folds = new bool[points * points];
        bool any = false;
        Vector2 At(int k) => new Vector2(k % points, k / points) * every + aside[k];
        void Asked(int a, int b, int c)
        {
            Vector2 u = At(b) - At(a), v = At(c) - At(a);
            if (u.x * v.y - u.y * v.x < Folded * every * every) folds[a] = folds[b] = folds[c] = any = true;
        }
        for (int j = 0; j < points - 1; j++)
            for (int i = 0; i < points - 1; i++)
            {
                int a = j * points + i, c = a + points;
                Asked(a, a + 1, c);
                Asked(a + 1, c + 1, c);
            }
        for (int k = 0; k < folds.Length; k++)
            if (folds[k]) aside[k] *= left;
        return any;
    }

    float SteepestBeside(int i, int j)
    {
        float Rises(int a, int b) => a < 0 || b < 0 || a >= points || b >= points ? 0f : Mathf.Abs(tops[b * points + a] - tops[j * points + i]) / every;
        return Mathf.Max(Mathf.Max(Rises(i - 1, j), Rises(i + 1, j)), Mathf.Max(Rises(i, j - 1), Rises(i, j + 1)));
    }

    void Shaded(int j, bool[] anew)
    {
        var kept = new MassesKept();
        for (int k = j * points; k < (j + 1) * points; k++)
            if (broken[k] && (anew == null || anew[k])) masses[k] = light * parted.ColourAfar(plain, k % points * every - half, tops[k] - UnderTheTop, j * every - half, kept);
    }

    static float LightOf(LayerPage page) => page == LayerPage.SandstoneBeds ? 0.42f : page == LayerPage.GraniteLumps ? 0.8f : page == LayerPage.DoleriteMasses ? 0.85f : 1.3f;

    static float LightOf(string rock) => rock == RockKind.Sandstone.name ? 0.62f : rock == RockKind.Granite.name ? 0.8f : rock == RockKind.Chalk.name ? 0.8f : 1.3f;

    static List<KeptRound> SparedOn(IslandPlan plan, int worldSeed)
    {
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        return CliffsHanded.Of(plan, worldSeed, heights, n, step, new List<Vector2>(), PalmGroves.Place(plan, worldSeed).ConvertAll(p => p.Foot))?.kept;
    }

    public void Spares(IslandPlan finished, int worldSeed)
    {
        lock (refused)
        {
            if (spared) return;
            spared = true;
            if (SparedOn(finished, worldSeed) is { Count: > 0 } rounds)
            {
                first.SpareToo(rounds);
                seen = new BrokenCliffs.Seen();
                refused.Clear();
                Found(first, Beside(rounds));
            }
            if (letGo) first = null;
        }
    }

    bool[] Beside(List<KeptRound> rounds)
    {
        var anew = new bool[points * points];
        foreach (var r in rounds)
        {
            float reach = first.SparesTo(r) + every * Around;
            for (int j = Mathf.Max(0, Mathf.CeilToInt((r.z - reach + half) / every)); j <= Mathf.Min(points - 1, Mathf.FloorToInt((r.z + reach + half) / every)); j++)
                for (int i = Mathf.Max(0, Mathf.CeilToInt((r.x - reach + half) / every)); i <= Mathf.Min(points - 1, Mathf.FloorToInt((r.x + reach + half) / every)); i++) anew[j * points + i] = broken[j * points + i];
        }
        return anew;
    }

    public void LetGo()
    {
        lock (refused)
        {
            letGo = true;
            if (spared) first = null;
        }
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

    public Vector2 Aside(Vector2 local) => Cell(local, out int k, out float u, out float v) ? Vector2.Lerp(Vector2.Lerp(aside[k], aside[k + 1], u), Vector2.Lerp(aside[k + points], aside[k + points + 1], u), v) : Vector2.zero;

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

using UnityEngine;

// Where on a big island people come: within ByAWay of its ways, its trails, its landings and its sites, and within ByTheShore of the water, on a coarse grid. What grows low is planted whole there and one in eight elsewhere (IslandPlanting), so an island of 5 km2 does not hold a million ferns nobody sees; its trees stand everywhere, and the woods look as they did from the sea. An island under ThinnedFrom in radius is planted whole.
public sealed class BusyGround
{
    public const float ThinnedFrom = 600f, ByAWay = 45f, ByTheShore = 80f, LeftElsewhere = 0.125f, Cell = 8f;

    readonly float[] away;
    readonly int m;
    readonly float half;

    public BusyGround(PlantedIsland planted, System.Func<Vector2, float> height, float half)
    {
        this.half = half;
        m = Mathf.CeilToInt(half * 2f / Cell) + 1;
        away = new float[m * m];
        for (int k = 0; k < away.Length; k++) away[k] = height(new Vector2(-half + k % m * Cell, -half + k / m * Cell)) < 0f ? ByAWay - ByTheShore : float.MaxValue;
        foreach (var l in planted.lines)
        {
            var way = l.b - l.a;
            int parts = Mathf.Max(1, Mathf.CeilToInt(way.magnitude / Cell));
            for (int s = 0; s <= parts; s++) From(l.a + way * (s / (float)parts), -l.half);
        }
        foreach (var r in planted.rounds) From(r.at, -r.reach);
        Spread();
    }

    void From(Vector2 p, float far)
    {
        int i = Mathf.RoundToInt((p.x + half) / Cell), j = Mathf.RoundToInt((p.y + half) / Cell);
        if (i >= 0 && j >= 0 && i < m && j < m) away[j * m + i] = Mathf.Min(away[j * m + i], far);
    }

    void Spread()
    {
        const float slant = Cell * 1.41421f;
        for (int j = 0; j < m; j++)
            for (int i = 0; i < m; i++)
            {
                if (i > 0) Nearer(i, j, -1, 0, Cell);
                if (j == 0) continue;
                Nearer(i, j, 0, -1, Cell);
                if (i > 0) Nearer(i, j, -1, -1, slant);
                if (i < m - 1) Nearer(i, j, 1, -1, slant);
            }
        for (int j = m - 1; j >= 0; j--)
            for (int i = m - 1; i >= 0; i--)
            {
                if (i < m - 1) Nearer(i, j, 1, 0, Cell);
                if (j == m - 1) continue;
                Nearer(i, j, 0, 1, Cell);
                if (i > 0) Nearer(i, j, -1, 1, slant);
                if (i < m - 1) Nearer(i, j, 1, 1, slant);
            }
    }

    void Nearer(int i, int j, int dx, int dy, float step) => away[j * m + i] = Mathf.Min(away[j * m + i], away[(j + dy) * m + i + dx] + step);

    public bool At(Vector2 p)
    {
        int i = Mathf.Clamp(Mathf.RoundToInt((p.x + half) / Cell), 0, m - 1), j = Mathf.Clamp(Mathf.RoundToInt((p.y + half) / Cell), 0, m - 1);
        return away[j * m + i] <= ByAWay;
    }
}

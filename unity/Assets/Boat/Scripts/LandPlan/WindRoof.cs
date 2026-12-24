using UnityEngine;

// What the wind's cushions roof over on one island (#1745, WindCushion), on a 2 m grid: a tree that would stand wholly under its neighbours' crowns is not laid (Hides), and a gap in a wood is a place no crown reaches with one close by (Gap), where a low tree is laid to close the roof. An open meadow is no gap.
public sealed class WindRoof
{
    const float Cell = 2f;
    const byte Near = 1, Under = 2;

    readonly byte[] cells;
    readonly int n;
    readonly float half;

    public WindRoof(float half)
    {
        this.half = half;
        n = Mathf.CeilToInt(half * 2f / Cell) + 1;
        cells = new byte[n * n];
    }

    int Of(float x) => Mathf.Clamp(Mathf.FloorToInt((x + half) / Cell), 0, n - 1);

    public void Lay(Vector2 p, float reach)
    {
        float over = reach * 0.85f, near = reach + WindCushion.FillReach;
        for (int j = Of(p.y - near); j <= Of(p.y + near); j++)
            for (int i = Of(p.x - near); i <= Of(p.x + near); i++)
            {
                float x = (i + 0.5f) * Cell - half - p.x, y = (j + 0.5f) * Cell - half - p.y, d = x * x + y * y;
                if (d < near * near) cells[j * n + i] |= d < over * over ? (byte)(Near | Under) : Near;
            }
    }

    public bool Gap(Vector2 p) => cells[Of(p.y) * n + Of(p.x)] == Near;

    public bool Over(Vector2 p) => (cells[Of(p.y) * n + Of(p.x)] & Under) != 0;

    public bool Hides(Vector2 p, float reach) => Covered(p, reach) >= WindCushion.HiddenFrom;

    public float Covered(Vector2 p, float reach)
    {
        int all = 0, under = 0;
        for (int j = Of(p.y - reach); j <= Of(p.y + reach); j++)
            for (int i = Of(p.x - reach); i <= Of(p.x + reach); i++)
            {
                float x = (i + 0.5f) * Cell - half - p.x, y = (j + 0.5f) * Cell - half - p.y;
                if (x * x + y * y > reach * reach) continue;
                all++;
                if ((cells[j * n + i] & Under) != 0) under++;
            }
        return all == 0 ? 1f : under / (float)all;
    }
}

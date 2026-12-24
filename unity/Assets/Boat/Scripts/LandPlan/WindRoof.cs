using UnityEngine;

// What the wind's cushions roof over on one island (#1745, WindCushion), on a 2 m grid: a tree that would stand wholly under its neighbours' crowns is not laid (Hides), and nothing low is laid under a crown (Over).
public sealed class WindRoof
{
    const float Cell = 2f;

    readonly bool[] under;
    readonly int n;
    readonly float half;

    public WindRoof(float half)
    {
        this.half = half;
        n = Mathf.CeilToInt(half * 2f / Cell) + 1;
        under = new bool[n * n];
    }

    int Of(float x) => Mathf.Clamp(Mathf.FloorToInt((x + half) / Cell), 0, n - 1);

    public void Lay(Vector2 p, float reach)
    {
        float over = reach * 0.85f;
        for (int j = Of(p.y - over); j <= Of(p.y + over); j++)
            for (int i = Of(p.x - over); i <= Of(p.x + over); i++)
            {
                float x = (i + 0.5f) * Cell - half - p.x, y = (j + 0.5f) * Cell - half - p.y;
                if (x * x + y * y < over * over) under[j * n + i] = true;
            }
    }

    public bool Over(Vector2 p) => under[Of(p.y) * n + Of(p.x)];

    public bool Hides(Vector2 p, float reach) => Covered(p, reach) >= WindCushion.HiddenFrom;

    public float Covered(Vector2 p, float reach)
    {
        int all = 0, hidden = 0;
        for (int j = Of(p.y - reach); j <= Of(p.y + reach); j++)
            for (int i = Of(p.x - reach); i <= Of(p.x + reach); i++)
            {
                float x = (i + 0.5f) * Cell - half - p.x, y = (j + 0.5f) * Cell - half - p.y;
                if (x * x + y * y > reach * reach) continue;
                all++;
                if (under[j * n + i]) hidden++;
            }
        return all == 0 ? 1f : hidden / (float)all;
    }
}

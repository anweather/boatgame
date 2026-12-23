using UnityEngine;

// An island laid out on a grid from its shape (D26): heights and grounds at even steps over the square the island reaches across, for the island sheet, the far shape and the counts (land area, highest point, beach length) that the checks and the census read.
public sealed class IslandDraft
{
    public const int MostCells = 241;

    public readonly IslandShape shape;
    public readonly int cells;
    public readonly float step, reach;
    public readonly float[] heights;
    public readonly IslandGround[] grounds;

    public IslandDraft(IslandShape shape, int most = MostCells)
    {
        this.shape = shape;
        reach = shape.recipe.Reach;
        cells = most;
        step = 2f * reach / (cells - 1);
        heights = new float[cells * cells];
        grounds = new IslandGround[cells * cells];
        for (int j = 0; j < cells; j++)
            for (int i = 0; i < cells; i++)
            {
                var p = At(i, j);
                float h = heights[j * cells + i] = shape.Height(p, out float inland, out bool lake);
                grounds[j * cells + i] = shape.GroundAt(p, h, inland, lake, Mathf.Max(1f, step * 0.5f));
            }
    }

    public Vector2 At(int i, int j) => new Vector2(-reach + i * step, -reach + j * step);

    public float CellArea => step * step;

    public int Count(IslandGround g)
    {
        int n = 0;
        foreach (var x in grounds)
            if (x == g) n++;
        return n;
    }

    public float LandArea
    {
        get
        {
            int n = 0;
            foreach (var g in grounds)
                if (g >= IslandGround.Beach) n++;
            return n * CellArea;
        }
    }

    public float Highest
    {
        get
        {
            float most = float.MinValue;
            foreach (var h in heights) most = Mathf.Max(most, h);
            return most;
        }
    }

    public bool LandAtTheEdge
    {
        get
        {
            for (int k = 0; k < cells; k++)
                if (heights[k] > 0f || heights[(cells - 1) * cells + k] > 0f || heights[k * cells] > 0f || heights[k * cells + cells - 1] > 0f) return true;
            return false;
        }
    }
}

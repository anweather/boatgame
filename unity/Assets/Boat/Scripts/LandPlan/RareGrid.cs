// A grid's numbers of which nearly all are the one quiet number (what broken rock keeps of an island's cells: nine in ten of a big island's have no steep ground near), kept in runs of Run cells and only where a run has something else to say; read by its cell's number, as the array it was made from.
using System.Collections.Generic;

public sealed class RareGrid
{
    const int Shift = 6, Run = 1 << Shift, Within = Run - 1;

    readonly float[][] runs;
    readonly float quiet;

    public RareGrid(int cells, float quiet)
    {
        this.quiet = quiet;
        runs = new float[(cells + Within) >> Shift][];
    }

    public RareGrid(float[] all, float quiet) : this(all.Length, quiet)
    {
        for (int k = 0; k < all.Length; k++)
        {
            if (all[k] == quiet) continue;
            int r = k >> Shift, first = r << Shift;
            var run = runs[r] = new float[Run];
            for (int c = 0; c < Run; c++) run[c] = first + c < all.Length ? all[first + c] : quiet;
            k = first + Within;
        }
    }

    public RareGrid(int cells, float quiet, int[] at, float[] all) : this(cells, quiet)
    {
        for (int k = 0; k < at.Length; k++)
        {
            var run = runs[at[k]] = new float[Run];
            for (int c = 0; c < Run; c++) run[c] = all[k * Run + c];
        }
    }

    public const int Row = Run;

    public int Cells => runs.Length * Run;

    public float Quiet => quiet;

    public int[] Told(out float[] all)
    {
        var at = new List<int>();
        for (int r = 0; r < runs.Length; r++)
            if (runs[r] != null) at.Add(r);
        all = new float[at.Count * Run];
        for (int k = 0; k < all.Length; k++) all[k] = runs[at[k / Run]][k % Run];
        return at.ToArray();
    }

    public float[] Whole(int cells)
    {
        var all = new float[cells];
        for (int k = 0; k < cells; k++) all[k] = this[k];
        return all;
    }

    public float this[int k] => runs[k >> Shift] is { } run ? run[k & Within] : quiet;
}

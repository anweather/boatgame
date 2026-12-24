// A grid's numbers of which nearly all are the one quiet number (what broken rock keeps of an island's cells: nine in ten of a big island's have no steep ground near), kept in runs of Run cells and only where a run has something else to say; read by its cell's number, as the array it was made from.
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

    public float this[int k] => runs[k >> Shift] is { } run ? run[k & Within] : quiet;
}

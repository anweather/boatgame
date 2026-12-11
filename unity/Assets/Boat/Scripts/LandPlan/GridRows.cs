// An island's grid, or its list of places tried, worked out a row at a time across the machine's cores (C158): each row is written only by its own worker, and the plan's shape is safe to read from several at once, so what is made is the same as made on one thread, which Serially does.
public static class GridRows
{
    public const int FewestToSplit = 64;

    [System.ThreadStatic] static bool oneThread;

    public static void Each(int rows, System.Action<int> row)
    {
        if (rows < FewestToSplit || oneThread)
        {
            for (int j = 0; j < rows; j++) row(j);
            return;
        }
        System.Threading.Tasks.Parallel.For(0, rows, row);
    }

    public static T Serially<T>(System.Func<T> work)
    {
        bool was = oneThread;
        oneThread = true;
        try { return work(); }
        finally { oneThread = was; }
    }
}

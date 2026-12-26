// The cells of a grid taken lowest first, the lower number first of two as high (#1770): a heap of whole numbers, a cell's height and its place in one.
public sealed class LowestFirst
{
    const double Places = 2097152.0;
    readonly double[] held;

    public LowestFirst(int most) => held = new double[most + 1];

    public int Count { get; private set; }

    public void Clear() => Count = 0;

    public void Push(double height, int cell)
    {
        double key = height * Places + cell;
        int k = Count++;
        while (k > 0)
        {
            int up = (k - 1) >> 1;
            if (held[up] <= key) break;
            held[k] = held[up];
            k = up;
        }
        held[k] = key;
    }

    public int Pop()
    {
        double top = held[0], last = held[--Count];
        int k = 0;
        while (true)
        {
            int l = k * 2 + 1;
            if (l >= Count) break;
            if (l + 1 < Count && held[l + 1] < held[l]) l++;
            if (held[l] >= last) break;
            held[k] = held[l];
            k = l;
        }
        held[k] = last;
        return (int)(top - System.Math.Floor(top / Places) * Places);
    }
}

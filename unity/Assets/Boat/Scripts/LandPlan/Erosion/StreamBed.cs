// One stream's bed as stations two metres apart, from its head to its mouth or to the stream it joins (#1770): where it lies in 256ths of a metre from the grid's corner, how high its bed and the floor beside it, half its breadth, half its valley floor's, how it bends (256 the sharpest, over nought the left bank outside), how steep it falls in 256ths, and the ground in square metres that drains through it.
public sealed class StreamBed
{
    public const int Apart = 512;
    public int many, into = -1;
    public int[] x, y, bed, bank, half, floor, bend, slope;
    public double[] water;

    public StreamBed Longer(System.Collections.Generic.List<int> onX, System.Collections.Generic.List<int> onY, int down)
    {
        int more = onX.Count, last = many - 1;
        int[] With(int[] was, System.Func<int, int> then)
        {
            var to = new int[many + more];
            System.Array.Copy(was, to, many);
            for (int k = 0; k < more; k++) to[many + k] = then(k);
            return to;
        }
        var ran = new double[many + more];
        System.Array.Copy(water, ran, many);
        for (int k = 0; k < more; k++) ran[many + k] = water[last];
        return new StreamBed
        {
            many = many + more, into = into, water = ran, x = With(x, k => onX[k]), y = With(y, k => onY[k]), bed = With(bed, k => System.Math.Min(bed[last], down)), bank = With(bank, k => bank[last]),
            half = With(half, k => half[last] + half[last] * k / (2 * more)), floor = With(floor, k => floor[last]), bend = With(bend, k => 0), slope = With(slope, k => 1)
        };
    }
}

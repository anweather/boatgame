// One stream's bed as stations two metres apart, from its head to its mouth or to the stream it joins (#1770): where it lies in 256ths of a metre from the grid's corner, how high its bed and the floor beside it, half its breadth, half its valley floor's, how it bends (256 the sharpest, over nought the left bank outside), how steep it falls in 256ths, and the ground in square metres that drains through it.
public sealed class StreamBed
{
    public const int Apart = 512;
    public int many, into = -1;
    public int[] x, y, bed, bank, half, floor, bend, slope;
    public double[] water;
}

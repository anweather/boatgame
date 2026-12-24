// The room a chart is drawn in (H10): the sheet's pixels, the sea known on it, the grids its islands are measured on and the picture's bytes, kept by whoever draws again and again so that a drawing asks for no new memory. A picture drawn in a room is good until the next is drawn there.
public sealed class ChartRoom
{
    public float[] pixels, known, between, heights, levels;
    public byte[] rgb;

    public static float[] Sized(ref float[] kept, int size)
    {
        if (kept == null || kept.Length != size) kept = new float[size];
        return kept;
    }

    public static byte[] Sized(ref byte[] kept, int size)
    {
        if (kept == null || kept.Length != size) kept = new byte[size];
        return kept;
    }

    public static float[] AtLeast(ref float[] kept, int size)
    {
        if (kept == null || kept.Length < size) kept = new float[size + size / 4];
        return kept;
    }
}

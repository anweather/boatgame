using UnityEngine;

// The lines an island's streams run along, as plain numbers kept with the island (IslandsKept) and not as the wear that made them (#1819): every station two metres from the one before it, from a stream's head to its mouth, with half its breadth, how high its bed lies and how high its banks stand over it, how steep it falls and how it bends (over nought the left bank is outside). Read by MadeGround for the gravel beside the water (-gravel-streams); nothing of the ground's shape comes from it.
public sealed class StreamRuns
{
    public int[] first;
    public float[] x, z, half, bed, bank, slope, bend;

    public int Many => x.Length;

    public static StreamRuns Of(StreamBeds beds, Vector2 from)
    {
        int many = 0;
        foreach (var s in beds.all) many += s.many;
        var runs = new StreamRuns { first = new int[beds.all.Count], x = new float[many], z = new float[many], half = new float[many], bed = new float[many], bank = new float[many], slope = new float[many], bend = new float[many] };
        int n = 0;
        for (int which = 0; which < beds.all.Count; which++)
        {
            var s = beds.all[which];
            runs.first[which] = n;
            for (int k = 0; k < s.many; k++, n++)
            {
                (runs.x[n], runs.z[n], runs.half[n]) = (from.x + s.x[k] / 256f, from.y + s.y[k] / 256f, s.half[k] / 256f);
                (runs.bed[n], runs.bank[n]) = (s.bed[k] / (float)WaterCuts.One, s.bank[k] / (float)WaterCuts.One);
                (runs.slope[n], runs.bend[n]) = (s.slope[k] / 256f, s.bend[k] / 256f);
            }
        }
        return runs;
    }
}

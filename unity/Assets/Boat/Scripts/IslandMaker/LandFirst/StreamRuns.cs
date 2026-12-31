using System.Collections.Generic;
using UnityEngine;

// The lines an island's streams run along, as plain numbers kept with the island (IslandsKept) and not as the wear that made them (#1819): every station two metres from the one before it, from a stream's head to its mouth, with half its breadth, how high its bed lies and how high its banks stand over it, how steep it falls and how it bends (over nought the left bank is outside). Read by MadeGround for the gravel beside the water (-gravel-streams); nothing of the ground's shape comes from it. On an island not made land first the same lines are worked out from its river works when they are asked for (On): the streams from its lakes, down its valleys and through its gorges, and those an old land wore (#1770), all in their own beds; one that falls over a lip is two, and the fall between them is not a stream.
public sealed class StreamRuns
{
    public int[] first;
    public float[] x, z, half, bed, bank, slope, bend;

    public int Many => x.Length;

    public StreamRuns Moved(System.Func<Vector2, Vector2> to)
    {
        var moved = new StreamRuns { first = first, x = new float[Many], z = new float[Many], half = half, bed = bed, bank = bank, slope = slope, bend = bend };
        for (int k = 0; k < Many; k++)
        {
            var at = to(new Vector2(x[k], z[k]));
            (moved.x[k], moved.z[k]) = (at.x, at.y);
        }
        return moved;
    }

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

    public const float Every = 2f, BankLeast = 0.3f, BankMost = 1.2f, BendsBy = 1.64f;
    const int BendsOver = 4;

    public static StreamRuns On(IReadOnlyList<RiverWork> rivers)
    {
        var first = new List<int>();
        var at = new List<Vector2>();
        var said = new List<Vector4>();
        foreach (var r in rivers)
        {
            var river = r.plan.river;
            bool begins = true;
            for (int k = 1; k < river.Count; k++)
            {
                if (k - 1 == r.plan.falls)
                {
                    begins = true;
                    continue;
                }
                RiverPoint a = river[k - 1], b = river[k];
                float far = (b.at - a.at).magnitude;
                if (far < 0.01f) continue;
                if (begins) first.Add(at.Count);
                int parts = Mathf.Max(1, Mathf.RoundToInt(far / Every));
                for (int p = begins ? 0 : 1; p <= parts; p++)
                {
                    float t = p / (float)parts, bed = Mathf.Lerp(a.bed, b.bed, t);
                    at.Add(Vector2.Lerp(a.at, b.at, t));
                    said.Add(new Vector4(Mathf.Lerp(a.halfWidth, b.halfWidth, t), bed, Mathf.Clamp(Mathf.Lerp(a.ground, b.ground, t) - bed, BankLeast, BankMost), Mathf.Max(a.bed - b.bed, 0f) / far));
                }
                begins = false;
            }
        }
        int many = at.Count;
        if (many == 0) return null;
        var runs = new StreamRuns { first = first.ToArray(), x = new float[many], z = new float[many], half = new float[many], bed = new float[many], bank = new float[many], slope = new float[many], bend = new float[many] };
        for (int s = 0, k = 0; s < first.Count; s++)
            for (int from = first[s], to = s + 1 < first.Count ? first[s + 1] : many; k < to; k++)
            {
                (runs.x[k], runs.z[k], runs.half[k], runs.bed[k], runs.bank[k], runs.slope[k]) = (at[k].x, at[k].y, said[k].x, said[k].y, said[k].z, said[k].w);
                Vector2 came = (at[k] - at[Mathf.Max(k - BendsOver, from)]).normalized, goes = (at[Mathf.Min(k + BendsOver, to - 1)] - at[k]).normalized;
                runs.bend[k] = Mathf.Clamp(-(came.x * goes.y - came.y * goes.x) * BendsBy, -1f, 1f);
            }
        return runs;
    }
}

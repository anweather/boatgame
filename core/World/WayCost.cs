// What a frame of making way costs (#149, PeopleMakeWay): a town's people crowded to a hundred and fifty round four players who walk through them, timed frame by frame, and what it allocates; the people's own clock left out by a stand-in that costs nothing.
using System;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

public sealed class WayCost
{
    public double mean, worst, busiest;
    public long bytes;
    public int asked;

    sealed class Square : IWayPeople
    {
        public int Count => 150;

        readonly Vector3[] middle = new Vector3[150], way = new Vector3[150];
        readonly float[] turn = new float[150];
        readonly WayWho[] who = new WayWho[150];

        public Square()
        {
            for (int i = 0; i < Count; i++)
            {
                float a = i * 2.39996f, r = 1.6f * MathF.Sqrt(i + 1f), heads = i * 1.7f;
                bool goes = i % 3 != 0;
                middle[i] = new Vector3(40f + MathF.Cos(a) * r, 0f, 40f + MathF.Sin(a) * r);
                way[i] = goes ? new Vector3(MathF.Sin(heads), 0f, MathF.Cos(heads)) * 20f : Vector3.zero;
                turn[i] = heads * Mathf.Rad2Deg;
                who[i] = !goes ? i % 2 == 0 ? WayWho.Stander : WayWho.Sitter : i % 10 == 1 ? WayWho.Loaded : i % 5 == 1 ? WayWho.Walker | WayWho.Child : WayWho.Walker;
            }
        }

        public WayStood At(int i, float t)
        {
            float u = t * 0.05f + i * 0.13f;
            u -= 2f * (int)(u * 0.5f);
            bool goes = i % 3 != 0;
            return new WayStood { at = middle[i] + way[i] * MathF.Abs(u - 1f), turn = turn[i] + (u > 1f || !goes ? 0f : 180f), walks = goes, who = who[i] };
        }
    }

    public static WayGround Open(int metres = 80, Func<int, int, bool> shut = null)
    {
        int n = (int)(metres / WayGround.Cell);
        return WayGround.Of(Enumerable.Range(0, n * n).Where(k => shut == null || !shut(k % n, k / n)).ToDictionary(k => (k % n, k / n), _ => 0f));
    }

    public static WayCost Of(int frames = 1800)
    {
        var folk = new Square();
        var way = new PeopleMakeWay(3, folk.Count, Open());
        var clock = new Vector3[folk.Count];
        var players = new WayPlayer[4];
        var took = new double[frames];
        var cost = new WayCost();
        const float dt = 1f / 60f;
        for (int f = -2400; f < frames; f++)
        {
            float t = 100f + f * dt;
            for (int i = 0; i < clock.Length; i++) clock[i] = folk.At(i, t).at;
            for (int p = 0; p < 4; p++)
            {
                float a = t * 0.12f + p * 1.6f;
                players[p] = new WayPlayer { at = new Vector3(40f + MathF.Cos(a) * (4f + 2f * p), 0f, 40f + MathF.Sin(a) * (4f + 2f * p)), going = new Vector2(-MathF.Sin(a), MathF.Cos(a)) * (0.12f * (4f + 2f * p)) };
            }
            long had = GC.GetAllocatedBytesForCurrentThread(), from = Stopwatch.GetTimestamp();
            way.Step(folk, clock, t, dt, players, 4);
            long until = Stopwatch.GetTimestamp();
            if (f < 0) continue;
            cost.bytes += GC.GetAllocatedBytesForCurrentThread() - had;
            took[f] = (until - from) * 1000.0 / Stopwatch.Frequency;
            cost.asked = Math.Max(cost.asked, way.Asked);
        }
        Array.Sort(took);
        cost.mean = took.Average();
        cost.worst = took[^1];
        cost.busiest = took[(int)(frames * 0.99)];
        return cost;
    }

    public override string ToString() => $"{asked} of 150 people asked by four players: {mean:0.000} ms a frame, {busiest:0.000} ms in the busiest hundredth, {worst:0.000} at the worst; {bytes} bytes allocated";
}

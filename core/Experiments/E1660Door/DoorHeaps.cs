// The slopes of old broken stone along the ring's foot (#1660): every fall of the centuries runs down the outside of the rock to where the ground is gentle or the sea is, and a share of it stays there; what lies in one place stands in a cone at the slope such stone keeps, so the heaps are highest under the gullies and run together along the wall; the slope is stones all through, the islands' own (LandPlan/HeapStone), larger.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public sealed class DoorHeaps
{
    const float Steep = 0.68f, Stays = 0.055f, Tallest = 17f;
    readonly float[] level = new float[DoorBig.Side * DoorBig.Side];

    public DoorHeaps(DoorBig big, IEnumerable<(Vector3 at, float volume)> falls)
    {
        var lies = new Dictionary<(int, int), (Vector2 at, float volume)>();
        foreach (var (at, volume) in falls)
        {
            var p = new Vector2(at.x, at.z);
            float h = big.Height(p.x, p.y);
            for (int k = 0; k < 160; k++)
            {
                const float e = 3f;
                var down = new Vector2(big.Height(p.x - e, p.y) - big.Height(p.x + e, p.y), big.Height(p.x, p.y - e) - big.Height(p.x, p.y + e)) / (2f * e);
                float steep = down.magnitude;
                if (h < -3f || steep < 0.5f) break;
                p += down / steep * 2f;
                h = big.Height(p.x, p.y);
            }
            if (Mathf.Abs(p.y - DoorIsland.DoorNorth) < 66f && p.x < 40f || big.Kept(p.x, p.y) < 14f || h > 40f) continue;
            var cell = (Mathf.FloorToInt(p.x / 11f), Mathf.FloorToInt(p.y / 11f));
            lies.TryGetValue(cell, out var had);
            float all = had.volume + volume * Stays;
            lies[cell] = ((had.at * had.volume + p * (volume * Stays)) / all, all);
        }
        var cones = new List<Vector4>();
        foreach (var (at, volume) in lies.Values)
        {
            float tall = Mathf.Min(Tallest, Mathf.Pow(6f * volume * Steep * Steep / 3.14f, 0.3333f));
            if (tall > 1.2f) cones.Add(new Vector4(at.x, Mathf.Max(big.Height(at.x, at.y), -6f) + tall, at.y, tall));
        }
        cones.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.z.CompareTo(b.z));
        Array.Fill(level, -99f);
        Parallel.For(0, DoorBig.Side, j =>
        {
            for (int i = 0; i < DoorBig.Side; i++)
            {
                var p = DoorBig.At(i, j);
                float most = -99f;
                foreach (var c in cones)
                {
                    float d = Mathf.Sqrt((p.x - c.x) * (p.x - c.x) + (p.y - c.z) * (p.y - c.z));
                    if (d < c.w / Steep * 2.4f) most = Mathf.Max(most, c.y - Steep * d);
                }
                if (most > -90f) most += Mathf.Min(1.1f, 0.12f * most + 0.5f) * Shaping.Rough(p, 8f, 3, 1695);
                float now = big.now[j * DoorBig.Side + i];
float fan = DoorBig.FanAt(p);
                level[j * DoorBig.Side + i] = fan > -40f && Mathf.Abs(now - fan) < 0.5f ? Mathf.Max(most, now + 0.35f) : most;
            }
        });
    }

    public float Level(Vector3 p)
    {
        float l = DoorBig.Of(level, p.x, p.z);
        return l < -8f || Mathf.Abs(l - p.y) > 4f ? l : l + Larger * StoneAt(p).up;
    }

    const float Larger = 1.8f;

    public static HeapStone StoneAt(Vector3 p) => HeapStone.At(p.x / Larger, p.z / Larger, 0.5f);
}

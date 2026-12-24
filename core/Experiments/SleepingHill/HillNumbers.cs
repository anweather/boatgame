// The sleeping hills in numbers (brief 407): how big, how high, how steep, how much is cliff, and over the greatest one's caves how much rock.
using System;
using UnityEngine;

public static class HillNumbers
{
    public static void Say(int seed)
    {
        foreach (var size in new[] { HillSize.Great, HillSize.Middle, HillSize.Small })
        {
            var hill = new SleepingHill(seed, size);
            const float Step = 12f;
            int land = 0, steep = 0, cliff = 0, asked = 0, flat = 0;
            float top = 0f, west = 0f, east = 0f, south = 0f, north = 0f;
            for (float y = -hill.reach; y <= hill.reach; y += Step)
                for (float x = -hill.reach; x <= hill.reach; x += Step)
                {
                    var p = new Vector2(x, y);
                    float h = hill.Height(p);
                    asked++;
                    if (h <= 0f) continue;
                    land++;
                    top = Mathf.Max(top, h);
                    (west, east, south, north) = (Mathf.Min(west, x), Mathf.Max(east, x), Mathf.Min(south, y), Mathf.Max(north, y));
                    float slope = hill.Slope(p);
                    if (slope > 0.5f) steep++;
                    if (slope > IslandShape.CliffSlope) cliff++;
                    if (h > 0.85f * hill.peak && slope < 0.15f) flat++;
                }
            Console.WriteLine($"{size}: {east - west:0} by {north - south:0} m (west {west:0} east {east:0} south {south:0} north {north:0}), {top:0} m high, {land * Step * Step / 1e6:0.00} km2, over 27 degrees {100f * steep / land:0.0}%, cliff {100f * cliff / land:0.0}%, flat top {flat * Step * Step / 1e6:0.00} km2; tarn at {hill.lakeLevel:0.0} m; {hill.sinks.Count} holes, {hill.valleys.Count} valleys that end, {hill.springs.Count} springs");
        }
        var great = new SleepingHill(seed, HillSize.Great);
        var hall = new HollowSolid();
        float least = 1e9f;
        Vector2 where = default;
        for (float z = -118f; z <= 160f; z += 3f)
            for (float x = -160f; x <= 160f; x += 3f)
            {
                var c = hall.At(x, z);
                if (c.wall < 0f || new Vector2(x - HollowSun.Mouth.x, z - HollowSun.Mouth.z).magnitude < 26f || z < -110f) continue;
                float over = great.Height(HillCape.Hall + new Vector2(x, z)) - c.roof;
                if (over < least) (least, where) = (over, new Vector2(x, z));
            }
        Console.WriteLine($"over the hall at least {least:0.0} m of rock, at {where}");
        var ways = new HollowWays();
        for (float wz = -160f; wz <= 180f; wz += 20f)
        {
            string row = $"z {wz,5:0}:";
            for (float wx = -200f; wx <= 440f; wx += 20f) row += $"{great.Height(HillCape.OnIsland(wx, wz)),5:0}";
            Console.WriteLine(row);
        }
        float thin = 1e9f;
        Vector3 at = default;
        foreach (var passage in ways.whole.net.passages)
            foreach (var q in passage.points)
            {
                if (q.at.x < 4f || passage.name is "the slit" or "the lake's water" || q.at.x < -55f || passage.name == BlackRiver.Main && q.at.x < -50f) continue;
                float over = great.Height(HillCape.OnIsland(q.at.x, q.at.z)) - q.at.y - q.high;
                if (over < thin) (thin, at) = (over, q.at);
            }
        Console.WriteLine($"over the ways at least {thin:0.0} m of rock, at {at}");
        Console.WriteLine($"sea cave mouth ground {great.Height(HillCape.OnIsland(-13f, -4f)):0.0}, strand 20 m out {great.Height(HillCape.OnIsland(-35f, -4f)):0.0}, bar {great.Height(HillCape.OnIsland(HillCape.BarX, HillCape.CoveZ)):0.0}, cove bed {great.Height(HillCape.OnIsland(-120f, -95f)):0.0}, gate cove {great.Height(HillCape.OnIsland(409f, -230f)):0.0}, hole {great.Height(HillCape.Pins[0].at):0.0}, slit {great.Height(HillCape.Pins[1].at):0.0}");
    }
}

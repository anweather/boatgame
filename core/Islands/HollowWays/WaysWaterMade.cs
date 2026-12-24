using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The water of the two ways laid out for the game (WaysWater): over every place an arm of the river, a pool or a rill reaches, a net of corners half a metre apart in tiles; and past the cove's mouth a stand-in for the open sea it drinks from.
public static class WaysWaterMade
{
    const float Net = 0.5f, Tile = 16f, Under = -0.45f;
    const int Cells = (int)(Tile / Net);

    public static List<WaysWater> Of(HollowWays ways)
    {
        var made = new ConcurrentBag<((float, float, float) key, WaysWater water)>();
        var asked = new HashSet<(int i, int k, int kind)>();
        foreach (var p in ways.rock.net.passages.Where(p => p.flow > 0f))
            foreach (var q in p.points)
                for (int i = -2; i <= 2; i++)
                    for (int k = -2; k <= 2; k++) asked.Add((Mathf.FloorToInt(q.at.x / Tile) + i, Mathf.FloorToInt(q.at.z / Tile) + k, p.name == BlackRiver.FallPool ? 1 : 0));
        for (int i = -1; i <= 3; i++)
            for (int k = -2; k <= 1; k++) asked.Add((i, k, 2));
        for (int i = 14; i <= 16; i++)
            for (int k = 8; k <= 10; k++) asked.Add((i, k, 3));
        LowWork.For(0, asked.Count, n =>
        {
            var a = asked.ElementAt(n);
            if (Tiled(ways, a.i * Tile, a.k * Tile, a.kind) is { } w) made.Add(((a.kind, w.foot.x, w.foot.z), w));
        });
        var all = made.OrderBy(m => m.key).Select(m => m.water).ToList();
        all.AddRange(ways.rock.net.passages.Where(p => p.rill > 0f).Select(Rill));
        all.Add(Sea());
        return all;
    }

    static bool River(HollowWays ways, float x, float z, int kind, out RiverPlace here, out float level)
    {
        here = default;
        level = 0f;
        for (float y = kind == 1 ? BlackRiver.Pool : 4f; y >= (kind == 1 ? BlackRiver.Pool : 0f); y -= 1f)
        {
            if (!ways.run.At(x, y, z, out here) || ways.run.arms[here.passage].name == "the lake's water" || here.level < -4f != (kind == 1)) continue;
            level = ways.run.Level(x, y, z);
            return true;
        }
        return false;
    }

    static WaysWater Tiled(HollowWays ways, float x0, float z0, int kind)
    {
        var rock = ways.rock;
        float still = kind == 2 ? HollowWayIn.WaterLevel : 0.12f;
        var place = new Dictionary<(int, int, int), int>();
        var corners = new List<WaterCorner>();
        var tris = new List<int>();
        var foot = HollowWays.ToHall(new Vector3(x0 + Tile * 0.5f, kind == 1 ? BlackRiver.Pool : 0f, z0 + Tile * 0.5f));
        foot = new Vector3(Mathf.Round(foot.x * 100f), Mathf.Round(foot.y * 100f), Mathf.Round(foot.z * 100f)) / 100f;
        float Air(float x, float y, float z) => rock.Air(x, y, z);
        int Corner(int i, int k, int arm)
        {
            if (place.TryGetValue((i, k, arm), out int n)) return n;
            float x = x0 + i * Net, z = z0 + k * Net, level = still, white = 0f, over = 0f, along = 0f;
            var flow = Vector2.zero;
            if (kind < 2 && River(ways, x, z, kind, out _, out level))
            {
                ways.run.On(arm, x, z, out var here);
                flow = ways.run.Current(x, level, z);
                (over, along) = (Mathf.Clamp(here.off, -60f, 60f), here.along);
                white = White(ways, x, z, level, flow);
            }
            float bed = 0f;
            while (bed < 4f && Air(x, level - bed, z) > 0.02f) bed += 0.2f;
            var goes = HollowWays.TurnedToHall(new Vector3(flow.x, 0f, flow.y));
            corners.Add(new WaterCorner { at = HollowWays.ToHall(new Vector3(x, level, z)) - foot, uv = new Vector4(over, along, bed, Mathf.Clamp(Air(x, level + 0.4f, z), 0f, 2.2f) * (kind < 2 ? 1.6f : 1f)), more = new Vector4(goes.x, goes.z, white, flow.magnitude < 0.05f ? 1f : 0f) });
            return place[(i, k, arm)] = corners.Count - 1;
        }
        for (int k = 0; k < Cells; k++)
            for (int i = 0; i < Cells; i++)
            {
                float x = x0 + (i + 0.5f) * Net, z = z0 + (k + 0.5f) * Net, level = still;
                int arm = 0;
                if (kind < 2)
                {
                    if (!River(ways, x, z, kind, out var here, out level) || x > 329f || Mathf.Abs(here.off) > 60f || ways.run.arms[here.passage].name == BlackRiver.Loud && here.along > ways.run.LongOf(here.passage) - 0.7f) continue;
                    arm = here.passage;
                }
                else if (kind == 2 && (x < WaysMade.WestEnd || x > 49.5f) || kind == 3 && (x < 232f || x > 262f || z < 144.5f || z > 166f)) continue;
                if (Air(x, level, z) < Under && Air(x + 0.4f, level, z) < 0f && Air(x - 0.4f, level, z) < 0f && Air(x, level, z + 0.4f) < 0f && Air(x, level, z - 0.4f) < 0f) continue;
                int a = Corner(i, k, arm), b = Corner(i + 1, k, arm), c = Corner(i, k + 1, arm), d = Corner(i + 1, k + 1, arm);
                tris.AddRange(new[] { a, c, b, b, c, d });
            }
        return tris.Count == 0 ? null : new WaysWater { foot = foot, corners = corners.ToArray(), tris = tris.ToArray() };
    }

    static float White(HollowWays ways, float x, float z, float level, Vector2 flow)
    {
        float white = ways.run.White(x, level, z);
        foreach (var s in ways.rock.net.stones)
        {
            if (s.kind != CaveStoneKind.Block || Mathf.Abs(s.at.y - level) > s.half.y + 0.6f) continue;
            float dx = x - s.at.x, dz = z - s.at.z, m = Mathf.Max(flow.magnitude, 0.01f), along = (dx * flow.x + dz * flow.y) / m, aside = Mathf.Abs(dx * flow.y - dz * flow.x) / m;
            float wake = along > 0f ? along / (s.half.x * 5f) : -along / (s.half.x * 1.8f);
            white = Mathf.Max(white, Mathf.Clamp01(m - 0.5f) * Mathf.Clamp01(1.25f - Mathf.Sqrt(wake * wake + aside * aside / (s.half.x * s.half.x * 2.2f))));
        }
        return white;
    }

    static WaysWater Rill(WornPassage p)
    {
        var foot = HollowWays.ToHall(p.points[p.points.Length / 2].at);
        foot = new Vector3(Mathf.Round(foot.x), Mathf.Round(foot.y), Mathf.Round(foot.z));
        var corners = new WaterCorner[p.points.Length * 2];
        var tris = new int[(p.points.Length - 1) * 6];
        float along = 0f;
        for (int i = 0; i < p.points.Length; i++)
        {
            Vector3 a = p.points[Mathf.Max(0, i - 1)].at, b = p.points[Mathf.Min(p.points.Length - 1, i + 1)].at, way = new Vector3(b.x - a.x, 0f, b.z - a.z).normalized, side = new(way.z, 0f, -way.x);
            if (b.y > a.y) way = -way;
            var goes = HollowWays.TurnedToHall(way) * 0.45f;
            if (i > 0) along += Vector3.Distance(p.points[i - 1].at, p.points[i].at);
            for (int k = 0; k < 2; k++)
            {
                float over = (k == 0 ? -0.62f : 0.62f) * p.points[i].wide;
                corners[i * 2 + k] = new WaterCorner { at = HollowWays.ToHall(p.points[i].at + Vector3.up * p.rill + side * over) - foot, uv = new Vector4(over, along, 0.08f, 0.5f), more = new Vector4(goes.x, goes.z, 0f, 0f) };
            }
            if (i == 0) continue;
            int t = (i - 1) * 6, v = i * 2 - 2;
            (tris[t], tris[t + 1], tris[t + 2], tris[t + 3], tris[t + 4], tris[t + 5]) = (v, v + 2, v + 1, v + 1, v + 2, v + 3);
        }
        return new WaysWater { foot = foot, corners = corners, tris = tris };
    }

    static WaysWater Sea()
    {
        var foot = HollowWays.ToHall(new Vector3(-136f, BlackRiver.Sea, -96f));
        foot = new Vector3(Mathf.Round(foot.x), foot.y, Mathf.Round(foot.z));
        WaterCorner At(float x, float z) => new() { at = HollowWays.ToHall(new Vector3(x, BlackRiver.Sea, z)) - foot, uv = new Vector4(0f, 0f, 4f, 2f), more = new Vector4(0f, 0f, 0f, 1f) };
        return new WaysWater { foot = foot, corners = new[] { At(-700f, -700f), At(-124f, -700f), At(-700f, 500f), At(-124f, 500f) }, tris = new[] { 0, 2, 1, 1, 2, 3 } };
    }
}

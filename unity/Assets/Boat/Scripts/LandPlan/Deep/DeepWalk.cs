// Whether the first quarter of the city under the sea can be lived in (brief 316): a body swims from the reef's top through the open water, in at every house's doors to every room; no house stands in another; and there is room all along the three currents. What is wrong, in words; nothing when all is well.
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class DeepWalk
{
    public static List<string> Wrong(DeepField f)
    {
        var wrong = new ConcurrentBag<string>();
        const float g = 1f;
        int nx = Mathf.RoundToInt(DeepRock.Hi.x - DeepRock.Lo.x), ny = 76, nz = 144;
        var seen = new bool[nx * ny * nz];
        var next = new Queue<(int, int, int)>();
        void See(int i, int j, int k)
        {
            if (i < 0 || j < 0 || k < 0 || i >= nx || j >= ny || k >= nz || seen[(k * ny + j) * nx + i]) return;
            if (f.Off(DeepRock.Lo + new Vector3(i, j, k) * g) < 0.36f) return;
            seen[(k * ny + j) * nx + i] = true;
            next.Enqueue((i, j, k));
        }
        See(Mathf.RoundToInt(-30f - DeepRock.Lo.x), 72, 40);
        while (next.Count > 0)
        {
            var (i, j, k) = next.Dequeue();
            See(i - 1, j, k); See(i + 1, j, k); See(i, j - 1, k); See(i, j + 1, k); See(i, j, k - 1); See(i, j, k + 1);
        }
        bool Reached(Vector3 p)
        {
            var q = (p - DeepRock.Lo) / g;
            return seen[(Mathf.Clamp(Mathf.RoundToInt(q.z), 0, nz - 1) * ny + Mathf.Clamp(Mathf.RoundToInt(q.y), 0, ny - 1)) * nx + Mathf.Clamp(Mathf.RoundToInt(q.x), 0, nx - 1)];
        }
        LowWork.For(0, f.homes.Length, h => Rooms(f, h, Reached, wrong));
        LowWork.For(0, f.homes.Length, h => Stands(f, h, wrong));
        foreach (var l in f.town.currents.lines)
            for (int i = 0; i < l.at.Length; i++)
                if (f.Off(l.at[i]) < 0.75f) wrong.Add($"{l.name}: {f.Off(l.at[i]):0.00} m of room at {i} ({l.at[i].x:0.0},{l.at[i].y:0.0},{l.at[i].z:0.0}), home {f.Homes(l.at[i], out int w):0.0} {(w >= 0 ? f.homes[w].home.who : "")}");
        return wrong.OrderBy(x => x).ToList();
    }

    static void Rooms(DeepField f, int h, System.Func<Vector3, bool> reached, ConcurrentBag<string> wrong)
    {
        var o = f.homes[h].home;
        const float s = 0.16f;
        for (int r = 0; r < o.rooms.Count; r++)
        {
            var from = o.World(o.rooms[r]);
            if (f.Off(from) < 0.3f) { wrong.Add($"{o.kind} {h} ({o.who}): room {r} is stopped up, {f.Off(from):0.00} (rock {f.Rock(from):0.00})"); continue; }
            var been = new HashSet<(int, int, int)> { (0, 0, 0) };
            var q = new Queue<(int, int, int)>(been);
            bool out_ = false;
            while (q.Count > 0 && been.Count < 500000 && !out_)
            {
                var (i, j, k) = q.Dequeue();
                foreach (var c in new[] { (i - 1, j, k), (i + 1, j, k), (i, j - 1, k), (i, j + 1, k), (i, j, k - 1), (i, j, k + 1) })
                {
                    if (!been.Add(c)) continue;
                    var p = from + new Vector3(c.Item1, c.Item2, c.Item3) * s;
                    if (f.Off(p) < 0.3f) continue;
                    if (f.Homes(p, out _) > 1.2f && f.Rock(p) > 0.9f && reached(p)) { out_ = true; break; }
                    q.Enqueue(c);
                }
            }
            if (!out_) wrong.Add($"{o.kind} {h} ({o.who}): no way in to room {r} at {from.x:0.0},{from.y:0.0},{from.z:0.0} ({been.Count} places seen)");
        }
    }

    static void Stands(DeepField f, int h, ConcurrentBag<string> wrong)
    {
        for (int o = 0; o < f.homes.Length; o++)
        {
            if (o == h || (f.homes[h].home.at - f.homes[o].home.at).magnitude > 24f) continue;
            var k = f.homes[h];
            int inside = 0;
            for (int i = 0; i < k.d.Length; i += 3)
            {
                if (k.d[i] > -0.05f) continue;
                var p = k.home.World(k.lo + new Vector3(i % k.nx, i / k.nx % k.ny, i / k.nx / k.ny) * DeepField.Fine);
                if (f.homes[o].At(f.homes[o].home.Local(p)) < -0.05f) inside++;
            }
            if (inside > 6 && o > h) wrong.Add($"{k.home.kind} {h} ({k.home.who}) stands in {f.homes[o].home.kind} {o} ({f.homes[o].home.who})");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// A town's ground for its people to step aside on (#149, WayGround) made from the town as it is drawn: every triangle of its buildings, stems, stalls, fences and boats that a body would meet between the knee and the crown shuts the squares it is in and those a shoulder away, a floor nobody can step up to from the ways shuts itself, and so does the water. Of the town in the caps, the stilt quarter and the home village; for any other, its plan, its ways and its floor are enough.
public static class TownWayGround
{
    public const float Beside = 5f, Knee = 0.34f, Crown = 1.66f, Shoulder = 0.12f, StepUp = 0.3f, OverWater = 0.05f;
    const float Cell = WayGround.Cell, Fine = 0.1f;

    public static WayGround OfCaps(Func<float, float, float, float> stands = null)
    {
        var ground = TestGrounds.Use(CapLanding.Key);
        var plan = TestGroundVillages.Plan(CapLanding.Key);
        var lines = new List<(Vector2[] line, float half)>();
        foreach (var w in CapLanding.Plan.ways) lines.Add((w.line, w.half));
        return Of(plan, ground.Height, lines, Over(CapLanding.HeightAt, stands), ground.Water);
    }

    static Func<float, float, float> Over(Func<float, float, float> floor, Func<float, float, float, float> stands) => stands == null ? floor : (x, z) => stands(x, z, floor(x, z));

    public static WayGround OfStilts(Func<float, float, float, float> stands = null)
    {
        var ground = TestGrounds.Use(StiltQuarter.Key);
        var plan = TestGroundVillages.Plan(StiltQuarter.Key);
        return Of(plan, ground.Height, plan.ways, Over((x, z) => plan.DeckAt(new Vector2(x, z)), stands), ground.Water);
    }

    public static WayGround OfHome(HomeVillagePlan plan, float water)
    {
        var lines = new List<(Vector2[] line, float half)>();
        foreach (var w in plan.ways) lines.Add((w.line, 1f));
        return Of(HomeVillageMade.Settlement(plan), plan.Ground, lines, (x, z) => HomeVillageAlive.Ground(plan, new Vector2(x, z)), water);
    }

    public static WayGround Of(SettlementPlan plan, Func<float, float, float> height, IReadOnlyList<(Vector2[] line, float half)> ways, Func<float, float, float> floor, float water)
    {
        var floors = new Dictionary<(int x, int z), float>();
        var starts = new List<(int x, int z)>();
        foreach (var (line, half) in ways)
            for (int k = 1; k < line.Length; k++)
            {
                float far = Vector2.Distance(line[k - 1], line[k]);
                for (float d = 0f; d <= far; d += Cell)
                {
                    var p = Vector2.Lerp(line[k - 1], line[k], far > 0f ? d / far : 0f);
                    starts.Add(At(p));
                    if (((int)(d / Cell) & 3) != 0) continue;
                    int reach = Mathf.CeilToInt((half + Beside) / Cell);
                    var (cx, cz) = At(p);
                    for (int x = cx - reach; x <= cx + reach; x++)
                        for (int z = cz - reach; z <= cz + reach; z++) floors.TryAdd((x, z), 0f);
                }
            }
        var cells = new (int x, int z)[floors.Count];
        floors.Keys.CopyTo(cells, 0);
        var highs = new float[cells.Length];
        _ = floor(starts[0].x * Cell, starts[0].z * Cell);
        Parallel.For(0, cells.Length, i => highs[i] = floor((cells[i].x + 0.5f) * Cell, (cells[i].z + 0.5f) * Cell));
        for (int i = 0; i < cells.Length; i++) floors[cells[i]] = highs[i];
        var shut = new HashSet<(int x, int z)>();
        foreach (var v in Drawn(plan, height)) Shuts(v, floors, shut);
        var stood = new Dictionary<(int x, int z), float>();
        var open = new Queue<(int x, int z)>();
        bool Free((int x, int z) c, out float y) => floors.TryGetValue(c, out y) && y > water + OverWater && !shut.Contains(c);
        foreach (var c in starts)
            if (Free(c, out float y) && stood.TryAdd(c, y)) open.Enqueue(c);
        while (open.Count > 0)
        {
            var (x, z) = open.Dequeue();
            float from = stood[(x, z)];
            for (int k = 0; k < 4; k++)
            {
                var c = (x + (k == 0 ? 1 : k == 1 ? -1 : 0), z + (k == 2 ? 1 : k == 3 ? -1 : 0));
                if (!Free(c, out float y) || Mathf.Abs(y - from) > StepUp || !stood.TryAdd(c, y)) continue;
                open.Enqueue(c);
            }
        }
        return WayGround.Of(stood);
    }

    static (int x, int z) At(Vector2 p) => (Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell));

    static IEnumerable<List<Vector3>> Drawn(SettlementPlan plan, Func<float, float, float> height)
    {
        var mesh = QuarterPieces.Village(plan, height);
        foreach (var s in mesh.skins)
        {
            var v = new List<Vector3>(s.triangles.Count);
            foreach (int i in s.triangles) v.Add(s.vertices[i]);
            yield return v;
        }
    }

    static void Shuts(List<Vector3> v, Dictionary<(int x, int z), float> floors, HashSet<(int x, int z)> shut)
    {
        for (int t = 0; t + 2 < v.Count; t += 3)
        {
            Vector3 a = v[t], ab = v[t + 1] - a, ac = v[t + 2] - a;
            var middle = At(new Vector2(a.x + (ab.x + ac.x) / 3f, a.z + (ab.z + ac.z) / 3f));
            float longest = Mathf.Max(ab.magnitude, Mathf.Max(ac.magnitude, (ab - ac).magnitude));
            if (longest < 3f && floors.TryGetValue(middle, out float under) && (Mathf.Min(a.y, Mathf.Min(a.y + ab.y, a.y + ac.y)) > under + Crown + 2f || Mathf.Max(a.y, Mathf.Max(a.y + ab.y, a.y + ac.y)) < under - 2f)) continue;
            int n = Mathf.Max(1, Mathf.CeilToInt(longest / Fine));
            for (int i = 0; i <= n; i++)
                for (int j = 0; j <= n - i; j++)
                {
                    var p = a + ab * (i / (float)n) + ac * (j / (float)n);
                    for (int x = Mathf.FloorToInt((p.x - Shoulder) / Cell); x <= Mathf.FloorToInt((p.x + Shoulder) / Cell); x++)
                        for (int z = Mathf.FloorToInt((p.z - Shoulder) / Cell); z <= Mathf.FloorToInt((p.z + Shoulder) / Cell); z++)
                            if (floors.TryGetValue((x, z), out float y) && p.y > y + Knee && p.y < y + Crown) shut.Add((x, z));
                }
        }
    }
}

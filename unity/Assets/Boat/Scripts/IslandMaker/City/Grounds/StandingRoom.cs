using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Where a body has room to stand in a village (#578), read off the shapes the village is drawn from and its ground: the floor under a place is the ground or the deck over it, or, where a village hangs on a cliff or rides on ships, a way and nothing but a way (onlyOn); it is dry and near level, nothing drawn stands between the knee and the head within a body's reach, no stone lies there and no tree grows, it is in nobody's house, and one can walk out of it (a ring of stones round a fire or a well is no place to stand). Asked by OrdinaryDay before it puts anybody anywhere, and, as an IUnderfoot, for the ways of its people and for what is dry when it rains (#595): under what is drawn between Low and High over the floor, or well under a tree's crown.
public sealed class StandingRoom : IUnderfoot
{
    public const float Cell = 0.2f, Body = 0.34f, Knee = 0.32f, Head = 1.8f, DryBy = 0.12f, Steepest = 0.3f;

    readonly SettlementPlan plan;
    readonly ITestGround ground;
    readonly HashSet<Vector2Int> stands = new(), over = new();
    readonly List<(Vector2 at, float reach)> crowns = new();

    readonly (Vector3[] line, float half)[] ways;

    public StandingRoom(SettlementPlan plan, ITestGround ground, IEnumerable<(string name, Vector3[] line, float half)> onlyOn = null)
    {
        (this.plan, this.ground) = (plan, ground);
        ways = onlyOn?.Where(w => w.line.Length > 1).Select(w => (w.line, w.half)).ToArray();
        if (ground.Scatter() is { } lying)
        {
            foreach (var s in lying.stones)
                if (s.size >= StoneFrom) Round(new Vector2(s.at.x, s.at.z), s.size * 0.42f, s.at.y + s.size * s.flat * 0.5f);
            foreach (var t in lying.trees)
            {
                Round(new Vector2(t.foot.x, t.foot.z), Trunk, float.PositiveInfinity);
                if (t.Living && t.height > TallTree) crowns.Add((new Vector2(t.foot.x, t.foot.z), t.crown * UnderACrown));
            }
        }
        if (ground.Built() is not { } built) return;
        foreach (var s in built.skins) Take(s.vertices, s.triangles);
        Take(built.thatch.vertices, built.thatch.triangles);
    }

    public const int MostOfNine = 6;
    public const float Low = 1.9f, High = 8f, TallTree = 4f, UnderACrown = 0.6f, Walks = 0.3f;
    const float StoneFrom = 0.22f, StoneOver = 0.14f, Trunk = 0.22f;

    void Round(Vector2 at, float radius, float top)
    {
        var c = Of(at);
        if (top - FloorOf(c) < StoneOver) return;
        int n = Mathf.CeilToInt(radius / Cell);
        for (int j = -n; j <= n; j++)
            for (int i = -n; i <= n; i++)
                if (new Vector2(i, j).magnitude * Cell <= radius) stands.Add(c + new Vector2Int(i, j));
    }

    static Vector2Int Of(Vector2 p) => new(Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell));

    public float Floor(Vector2 p) => ways != null ? OnAWay(p) : Mathf.Max(ground.Height(p.x, p.y), plan.DeckAt(p));

    float OnAWay(Vector2 p)
    {
        float best = float.NaN, least = float.PositiveInfinity;
        foreach (var (line, half) in ways)
            for (int i = 1; i < line.Length; i++)
            {
                Vector2 a = new(line[i - 1].x, line[i - 1].z), b = new Vector2(line[i].x, line[i].z) - a;
                float t = Mathf.Clamp01(Vector2.Dot(p - a, b) / Mathf.Max(1e-5f, b.sqrMagnitude)), off = (p - a - b * t).magnitude;
                if (off > half || off >= least) continue;
                (best, least) = (Mathf.Lerp(line[i - 1].y, line[i].y, t), off);
            }
        return best;
    }

    readonly Dictionary<Vector2Int, float> floors = new();

    float FloorOf(Vector2Int c)
    {
        if (!floors.TryGetValue(c, out float y)) floors[c] = y = Floor(new Vector2((c.x + 0.5f) * Cell, (c.y + 0.5f) * Cell));
        return y;
    }

    void Take(List<Vector3> at, List<int> triangles)
    {
        for (int t = 0; t < triangles.Count; t += 3) Take(at[triangles[t]], at[triangles[t + 1]] - at[triangles[t]], at[triangles[t + 2]] - at[triangles[t]]);
    }

    void Take(Vector3 a, Vector3 b, Vector3 c)
    {
        int m = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(b.magnitude, c.magnitude) / (Cell * 0.8f)), 1, 160);
        for (int i = 0; i < m; i++)
            for (int j = 0; i + j < m; j++)
            {
                var p = a + b * ((i + 0.4f) / m) + c * ((j + 0.4f) / m);
                var cell = Of(new Vector2(p.x, p.z));
                bool taken = stands.Contains(cell);
                if (taken && over.Contains(cell)) continue;
                float up = p.y - FloorOf(cell);
                if (!taken && up is > Knee and < Head) stands.Add(cell);
                else if (up is >= Low and < High) over.Add(cell);
            }
    }

    public float? Stands(Vector2 at, float near) => Floor(at) is var y && !float.IsNaN(y) && Mathf.Abs(y - near) < Low && Free(at, Walks) ? y : null;

    public bool Dry(Vector2 at, float floor)
    {
        var c = Of(at);
        int covered = 0;
        for (int k = 0; k < 9; k++)
            if (over.Contains(c + new Vector2Int(k % 3 - 1, k / 3 - 1))) covered++;
        return covered >= MostOfNine && over.Contains(c) || crowns.Exists(t => (t.at - at).sqrMagnitude < t.reach * t.reach);
    }

    bool Above(Vector2 p, float floor) => floor > ground.Water + DryBy && floor > ground.WaterAt(p.x, p.y) + DryBy;

    static bool Within(SettlementBuilding b, Vector2 p) => Vector2.Dot(p - b.at, b.front) is var ahead && Mathf.Abs(ahead) < b.deep * 0.5f + 0.1f && Mathf.Abs(Vector2.Dot(p - b.at, b.Across)) < b.wide * 0.5f + 0.1f;

    public bool Free(Vector2 p, float body = Body)
    {
        float floor = Floor(p);
        if (float.IsNaN(floor) || !Above(p, floor) || plan.buildings.Exists(b => Within(b, p))) return false;
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI * 0.25f;
            if (!(Mathf.Abs(Floor(p + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * body) - floor) <= Steepest)) return false;
        }
        int n = Mathf.CeilToInt(body / Cell);
        var c = Of(p);
        for (int j = -n; j <= n; j++)
            for (int i = -n; i <= n; i++)
                if (stands.Contains(c + new Vector2Int(i, j)) && new Vector2((c.x + i + 0.5f) * Cell - p.x, (c.y + j + 0.5f) * Cell - p.y).magnitude < body + Cell * 0.3f) return false;
        return body < Body || WaysOut(p) >= LeastWaysOut;
    }

    const int LeastWaysOut = 4;
    const float OutsideOf = 1.2f;

    int WaysOut(Vector2 p)
    {
        int out_ = 0;
        for (int k = 0; k < 12; k++)
        {
            var way = new Vector2(Mathf.Sin(k * Mathf.PI / 6f), Mathf.Cos(k * Mathf.PI / 6f));
            float m = Body;
            while (m < OutsideOf && !stands.Contains(Of(p + way * m))) m += Cell * 0.5f;
            if (m >= OutsideOf) out_++;
        }
        return out_;
    }

    public Vector2? Near(Vector2 want, float reach, Func<Vector2, bool> also = null, float body = Body)
    {
        for (float r = 0f; r <= reach; r += 0.25f)
        {
            int round = Mathf.Max(1, Mathf.CeilToInt(2f * Mathf.PI * r / 0.35f));
            for (int k = 0; k < round; k++)
            {
                float a = 2f * Mathf.PI * k / round;
                var p = want + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
                if (Free(p, body) && (also == null || also(p))) return p;
            }
        }
        return null;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The chalk quarter held as a town (the make-a-place checklist): its ways and squares as one net of steps a metre apart, how far each home walks to fresh water, a green, the market, its work and the landing, and who walks where at dawn, noon and dusk, added up on the net, so the plan's faults show as numbers and as a map.
public sealed class ChalkTown
{
    public static readonly Vector2[] Water = { new(270.8f, 317.5f), new(307.2f, 231.6f), new(325.6f, 288.6f), new(249.8f, 268f), new(238.6f, 362.6f), new(281.1f, 312.1f), new(347f, 434.4f) };

    static readonly Dictionary<string, string> Works = new()
    {
        ["fisher"] = ChalkQuarter.Quay, ["net maker"] = ChalkQuarter.Quay, ["sawyer"] = ChalkQuarter.TheLoft, ["apprentices"] = ChalkQuarter.TheLoft, ["caulker"] = ChalkQuarter.TheTar, ["steam box man"] = ChalkQuarter.TheSmithy, ["trenail maker"] = ChalkQuarter.TheLoft, ["master framer"] = ChalkQuarter.TheLoft, ["rope walker"] = ChalkQuarter.TheSmithy, ["shipmaster"] = ChalkQuarter.Quay,
        ["weaver"] = ChalkQuarter.TheLooms, ["spinner"] = ChalkQuarter.TheLooms, ["cloth merchant"] = ChalkQuarter.TheHall, ["wool merchant"] = ChalkQuarter.TheHall, ["wool grader"] = ChalkQuarter.TheHall, ["bell keeper"] = ChalkQuarter.TheHall, ["carter"] = ChalkQuarter.TheStore, ["shearer"] = ChalkQuarter.TheHall, ["shepherd"] = ChalkQuarter.DownGate, ["horse scourer"] = ChalkQuarter.DownGate, ["lamp lighter"] = ChalkQuarter.MarketHill,
    };

    public readonly ChalkQuarterPlan plan;
    public readonly List<Vector2> at = new();
    public readonly List<string> on = new();
    readonly List<List<(int to, float far)>> next = new();

    public ChalkTown(ChalkQuarterPlan plan)
    {
        this.plan = plan;
        void Join(int a, int b)
        {
            float d = Vector2.Distance(at[a], at[b]);
            next[a].Add((b, d));
            next[b].Add((a, d));
        }
        int Put(Vector2 p, string name)
        {
            at.Add(p);
            on.Add(name);
            next.Add(new());
            return at.Count - 1;
        }
        foreach (var w in plan.ways)
        {
            int n = Mathf.CeilToInt(w.Length), last = -1;
            for (int k = 0; k <= n; k++)
            {
                int i = Put(w.At(w.Length * k / n).at, w.name);
                if (last >= 0) Join(last, i);
                last = i;
            }
        }
        foreach (var s in plan.squares)
        {
            int c = Put(s.at, s.name);
            for (int i = 0; i < c; i++) if (on[i] != s.name && s.Off(at[i]) < 1.2f) Join(c, i);
        }
        int all = at.Count;
        for (int i = 0; i < all; i++)
            for (int j = i + 1; j < all; j++)
                if (on[i] != on[j] && Vector2.Distance(at[i], at[j]) < Mathf.Max(Half(i), Half(j)) + 0.6f) Join(i, j);
    }

    float Half(int i) => plan.ways.Find(w => w.name == on[i])?.half ?? 0f;

    public int Nearest(Vector2 p)
    {
        int best = 0;
        for (int i = 1; i < at.Count; i++) if ((at[i] - p).sqrMagnitude < (at[best] - p).sqrMagnitude) best = i;
        return best;
    }

    public (float[] far, int[] back) From(int start)
    {
        var far = Enumerable.Repeat(float.MaxValue, at.Count).ToArray();
        var back = Enumerable.Repeat(-1, at.Count).ToArray();
        far[start] = 0f;
        var todo = new WayFinder.Heap();
        todo.Push(start, 0f);
        while (todo.Count > 0)
        {
            int i = todo.Pop(out float d);
            if (d > far[i]) continue;
            foreach (var (j, l) in next[i])
                if (d + l < far[j])
                {
                    far[j] = d + l;
                    back[j] = i;
                    todo.Push(j, d + l);
                }
        }
        return (far, back);
    }

    public static Vector2 Front(SettlementBuilding b) => b.at + b.front * (b.deep * 0.5f + 0.6f);

    public Vector2 Work(SettlementBuilding b)
    {
        if (!Works.TryGetValue(b.household.use, out var w)) return Front(b);
        if (w == ChalkQuarter.Quay) return new Vector2(272f, 217f);
        if (w == ChalkQuarter.MarketHill) return plan.Square(w).at;
        return w == ChalkQuarter.DownGate ? plan.Way(ChalkQuarter.GateLane).At(99f).at : Front(plan.Named(w));
    }

    public IEnumerable<(SettlementBuilding home, float water, float green, float market, float work, float landing)> Walks()
    {
        foreach (var h in plan.buildings.Where(h => h.people > 0))
        {
            var from = Front(h.building);
            int start = Nearest(from);
            var (far, _) = From(start);
            float own = Vector2.Distance(from, at[start]);
            float To(Vector2 p) { int i = Nearest(p); return own + far[i] + Vector2.Distance(at[i], p); }
            var work = Work(h.building);
            yield return (h.building, Water.Min(To), plan.greens.Min(g => To(g.at) - Mathf.Min(g.reach.x, g.reach.y)), To(plan.Square(ChalkQuarter.MarketHill).at), work == from ? 0f : To(work), To(new Vector2(299f, 216f)));
        }
    }

    public float[] Flow(PlaceHour hour)
    {
        var used = new float[at.Count];
        foreach (var h in plan.buildings.Where(h => h.people > 0))
        {
            var (far, back) = From(Nearest(Front(h.building)));
            void Go(Vector2 to, float many)
            {
                for (int i = Nearest(to); i >= 0; i = back[i]) used[i] += many;
            }
            var b = h.building;
            Vector2 market = plan.Square(ChalkQuarter.MarketHill).at, green = plan.greens.OrderBy(g => far[Nearest(g.at)]).First().at, water = Water.OrderBy(w => far[Nearest(w)]).First(), inn = Front(plan.Named(ChalkQuarter.TheInn));
            float grown = Mathf.Min(2f, h.people), children = h.people - grown;
            switch (hour)
            {
                case PlaceHour.Dawn: Go(Work(b), grown); Go(water, 1f); break;
                case PlaceHour.Noon: Go(market, 1.5f); Go(green, children); if (b.household.standing != Standing.Low) Go(Front(plan.Named(ChalkQuarter.TheHall)), 0.4f); break;
                default: Go(inn, 0.7f); Go(Work(b), grown * 0.6f); Go(water, 0.6f); break;
            }
        }
        return used;
    }
}

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// How the home village is walked: the shortest way between two places along the plan's ways, the trodden round of the fire and the dock (Walk, in metres); the places every home needs (Places: the spring, the children's green, the fire, the stall, the dock's foot, each with the farthest it may be); and how many people pass along each stretch of the ways at a time of day (Flow), from where each household wakes, works, plays and sits of an evening.
public static class HomeVillageWalks
{
    const float Meets = 1.7f;

    sealed class Net
    {
        public readonly List<Vector2> at = new();
        public readonly List<List<(int to, float far)>> next = new();

        public int Add(Vector2 p)
        {
            at.Add(p);
            next.Add(new List<(int, float)>());
            return at.Count - 1;
        }

        public void Join(int a, int b)
        {
            float d = (at[a] - at[b]).magnitude;
            next[a].Add((b, d));
            next[b].Add((a, d));
        }

        HashSet<int> Reached(int from)
        {
            var reached = new HashSet<int> { from };
            var open = new Stack<int>();
            open.Push(from);
            while (open.Count > 0)
                foreach (var (to, _) in next[open.Pop()])
                    if (reached.Add(to)) open.Push(to);
            return reached;
        }

        (float off, int to) NearestOutside(int from, HashSet<int> reached)
        {
            (float off, int to) best = (float.MaxValue, -1);
            for (int j = 0; j < at.Count; j++)
                if (!reached.Contains(j) && (at[from] - at[j]).sqrMagnitude is var off && off < best.off) best = (off, j);
            return best;
        }

        public void JoinsWhatIsCutOff()
        {
            for (var reached = Reached(0); reached.Count < at.Count; reached = Reached(0))
            {
                int from = -1;
                (float off, int to) best = (float.MaxValue, -1);
                foreach (int i in reached)
                    if (NearestOutside(i, reached) is var near && near.off < best.off) (from, best) = (i, near);
                Join(from, best.to);
            }
        }

        public int Nearest(Vector2 p)
        {
            int best = 0;
            for (int i = 1; i < at.Count; i++)
                if ((at[i] - p).sqrMagnitude < (at[best] - p).sqrMagnitude) best = i;
            return best;
        }

        public (float far, List<int> line) Way(Vector2 a, Vector2 b)
        {
            int from = Nearest(a), to = Nearest(b);
            var far = Enumerable.Repeat(float.MaxValue, at.Count).ToArray();
            var was = Enumerable.Repeat(-1, at.Count).ToArray();
            var open = new SortedSet<(float, int)> { (0f, from) };
            far[from] = 0f;
            while (open.Count > 0)
            {
                var (d, i) = open.Min;
                open.Remove(open.Min);
                if (i == to) break;
                foreach (var (j, l) in next[i])
                    if (d + l < far[j])
                    {
                        open.Remove((far[j], j));
                        far[j] = d + l;
                        was[j] = i;
                        open.Add((far[j], j));
                    }
            }
            var line = new List<int>();
            for (int i = to; i >= 0; i = was[i]) line.Add(i);
            return (far[to] + (at[from] - a).magnitude + (at[to] - b).magnitude, line);
        }
    }

    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<HomeVillagePlan, Net> known = new();

    static Net Of(HomeVillagePlan plan) => known.GetValue(plan, Joined);

    static Net Joined(HomeVillagePlan plan)
    {
        var n = new Net();
        var owner = new List<int>();
        void Line(IReadOnlyList<Vector2> line, int own)
        {
            int was = -1;
            foreach (var p in line)
            {
                int i = n.Add(p);
                owner.Add(own);
                if (was >= 0) n.Join(was, i);
                was = i;
            }
        }
        int k = 0;
        foreach (var w in plan.ways) Line(w.line, k++);
        foreach (var w in plan.site.keptWays) Line(w.Where(p => (p - plan.site.middle).magnitude < 60f).Prepend(plan.site.middle + (w[0] - plan.site.middle).normalized * (HomeVillage.FireRing + 0.2f)).ToList(), k++);
        Line(Enumerable.Range(0, 25).Select(i => plan.site.middle + HomeVillageSite.Compass(15f * i) * (HomeVillage.FireRing + 0.2f)).ToList(), k++);
        Line(Enumerable.Range(0, 9).Select(i => plan.site.dockFrom + plan.site.toSea * (i * 2.2f - 0.5f)).ToList(), k++);
        for (int i = 0; i < n.at.Count; i++)
            for (int j = i + 1; j < n.at.Count; j++)
                if (owner[i] != owner[j] && (n.at[i] - n.at[j]).magnitude < Meets) n.Join(i, j);
        n.JoinsWhatIsCutOff();
        return n;
    }

    public static float Walk(HomeVillagePlan plan, Vector2 a, Vector2 b) => Of(plan).Way(a, b).far;

    public static List<Vector2> Line(HomeVillagePlan plan, Vector2 a, Vector2 b)
    {
        var n = Of(plan);
        var way = n.Way(a, b).line;
        var line = new List<Vector2> { b };
        foreach (int i in way) line.Add(n.at[i]);
        line.Add(a);
        line.Reverse();
        return line;
    }

    public static List<(string what, Vector2 at, float most)> Places(HomeVillagePlan plan) => new()
    {
        ("the spring", plan.site.At(HomeVillageWorks.SpringAt.x, HomeVillageWorks.SpringAt.y), 80f),
        ("the children's green", plan.site.At(HomeVillageWorks.GreenAt.x, HomeVillageWorks.GreenAt.y), 90f),
        ("the fire", plan.site.middle, 50f),
        ("the stall", plan.site.At(HomeVillageWorks.StallAt.x - 2f, HomeVillageWorks.StallAt.y), 80f),
        ("the dock's foot", plan.Piece(HomePieceKind.Landing).at, 80f),
    };

    static Vector2 WorkOf(HomeVillagePlan plan, HomeHut h) => h.household.trade switch
    {
        HomeTrade.Fisher => h.index == HomeVillageData.FisherFamily ? plan.shore[0].at : plan.site.dockFrom + plan.site.toSea * 10f,
        HomeTrade.Weaver => plan.Piece(HomePieceKind.Loom).at + plan.site.toSea * 2f,
        HomeTrade.Boatwright => plan.Piece(HomePieceKind.CanoeYard).at,
        HomeTrade.Grower => plan.site.At(1f, -17.2f),
        _ => h.DoorOut,
    };

    public static List<(Vector2 a, Vector2 b, int people)> Flow(HomeVillagePlan plan, PlaceHour hour)
    {
        var n = Of(plan);
        var passed = new Dictionary<(int, int), int>();
        void Go(Vector2 a, Vector2 b, int people)
        {
            var line = n.Way(a, b).line;
            for (int i = 1; i < line.Count; i++)
            {
                var key = (Mathf.Min(line[i], line[i - 1]), Mathf.Max(line[i], line[i - 1]));
                passed[key] = (passed.TryGetValue(key, out int was) ? was : 0) + people;
            }
        }
        var places = Places(plan);
        Vector2 spring = places[0].at, green = places[1].at, fire = places[2].at, stall = places[3].at, dock = places[4].at;
        foreach (var h in plan.huts.Where(h => h.form != HomeForm.Shed))
        {
            var hh = h.household;
            int up = hh.grown + hh.old;
            switch (hour)
            {
                case PlaceHour.Dawn:
                    Go(h.DoorOut, spring, 1);
                    Go(h.DoorOut, WorkOf(plan, h), Mathf.Max(1, hh.grown));
                    break;
                case PlaceHour.Noon:
                    if (hh.children > 0) Go(h.DoorOut, green, hh.children);
                    Go(WorkOf(plan, h), stall, 1);
                    Go(dock, fire, 1);
                    Go(h.DoorOut, spring, 1);
                    break;
                default: Go(h.DoorOut, fire, up + hh.children); break;
            }
        }
        return passed.Select(p => (n.at[p.Key.Item1], n.at[p.Key.Item2], p.Value)).ToList();
    }
}

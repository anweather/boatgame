// The great stairs of a city walked from foot to top and past it (709, `stairs <world>/<city>`): from where a main street begins, by steps of a foot alone and never a jump, over everything solid as the game lays it, and how far along each such street one comes, with the place where it ends if it does.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class StairsWalked : WalkedColumns
{
    const float Beside = 4.5f, Steps = 0.36f, Near = 1.2f;

    public StairsWalked(Asked asked) : base(asked) { }

    public string Along(IReadOnlyList<Vector3> line)
    {
        var at = new List<Vector3>();
        for (int k = 1; k < line.Count; k++)
            for (float t = 0f; t < 1f; t += 0.5f / Mathf.Max(0.5f, (line[k] - line[k - 1]).magnitude)) at.Add(Vector3.Lerp(line[k - 1], line[k], t));
        at.Add(line[^1]);
        int NearestTo(Vector3 p)
        {
            int best = 0;
            float least = float.MaxValue;
            for (int i = 0; i < at.Count; i++)
                if (new Vector2(at[i].x - p.x, at[i].z - p.z).sqrMagnitude is var far && far < least) (best, least) = (i, far);
            return best;
        }
        int Start(Vector3 p) => CellsRound(p, Near).SelectMany(c => Enumerable.Range(first[c], first[c + 1] - first[c])).Where(k => fits[k] && Mathf.Abs(High(k) - p.y) < Near).OrderBy(k => (new Vector3(X(cellOf[k]), High(k), Z(cellOf[k])) - p).sqrMagnitude).DefaultIfEmpty(-1).First();
        int from = Start(at[0]);
        if (from < 0) return "nowhere to stand at its foot";
        var seen = new HashSet<int> { from };
        var todo = new Queue<int>(seen);
        int most = 0, last = from;
        while (todo.TryDequeue(out int k))
        {
            int along = NearestTo(new Vector3(X(cellOf[k]), 0f, Z(cellOf[k])));
            if (along > most) (most, last) = (along, k);
            foreach (int g in Goings(k))
            {
                float rise = High(g) - High(k), x = X(cellOf[g]), z = Z(cellOf[g]);
                if (rise > Steps || rise < -1f || Mathf.Abs(x - X(cellOf[k])) > asked.cell * 1.5f || Mathf.Abs(z - Z(cellOf[k])) > asked.cell * 1.5f) continue;
                var on = at[NearestTo(new Vector3(x, 0f, z))];
                if ((new Vector2(on.x - x, on.z - z)).magnitude < Beside && Mathf.Abs(on.y - High(g)) < 2.5f && seen.Add(g)) todo.Enqueue(g);
            }
        }
        return most >= at.Count - 3 ? $"whole, {at.Count * 0.5f:0} m, {at[0].y:0.0} to {at[^1].y:0.0} m up" : $"ENDS after {most * 0.5f:0} of {at.Count * 0.5f:0} m, at ({X(cellOf[last]):0.0}, {High(last):0.0}, {Z(cellOf[last]):0.0})";
    }

    public static void Ask(int world, string kind)
    {
        var w = IslandWorld.Current;
        var asked = HeldTowns.City(world, kind, 0.25f);
        asked.each = (many, one) => System.Threading.Tasks.Parallel.For(0, many, one);
        var walked = new StairsWalked(asked);
        var all = IslandLayout.All(world, w.HandMade(world));
        var sites = WorldSites.Make(world, all);
        var placed = all.First(p => sites.cityKeys.Contains(p.key) && sites.ThemeOf(p.key).id == kind);
        var plan = IslandMaker.Settle(((MadeGround)HeldAsked.Plan(world, placed.key.ToString()).made).shape, sites.GrantOf(placed), sites.OrderOf(placed)).city;
        foreach (var s in plan.streets.Where(s => s.rank == RoadRank.Major && s.way.points.Count > 1))
            foreach (bool back in new[] { false, true })
                Console.WriteLine($"{world}/{kind} {s.name}{(back ? ", back" : "")}: {walked.Along(back ? s.way.points.AsEnumerable().Reverse().ToList() : s.way.points)}");
    }
}

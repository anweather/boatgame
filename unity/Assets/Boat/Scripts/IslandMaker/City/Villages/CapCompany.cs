using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The town in the caps' people put in each other's company: whoever stands alone out of doors (not walking a way, nor seated, at work or at play) is brought beside the nearest other who does, in twos and now and then threes, a step apart on level ground clear of every wall, and turned to face them; those already with somebody are left as they are.
public static class CapCompany
{
    const float Alone = 2.3f, Fetch = 16f, Apart = 0.92f;

    public static List<CapFolk> Gathered(List<CapFolk> folk, CapLandingPlan plan)
    {
        var all = folk.Select(f => f.pose == CapPose.Walk && CapStroll.Of(f, plan) == null ? new CapFolk(f.at, f.turn, CapPose.Stand, f.child, f.number) : f).ToList();
        bool Walks(CapFolk f) => CapStroll.Of(f, plan) != null;
        var walks = all.Select(Walks).ToArray();
        var lone = Enumerable.Range(0, all.Count).Where(i => all[i].pose == CapPose.Stand && !walks[i] && all[i].at.y < CapLanding.HeightAt(all[i].at.x, all[i].at.z) + 0.6f && !Enumerable.Range(0, all.Count).Any(j => j != i && !walks[j] && Off(all[i].at, all[j].at) < Alone)).ToList();
        while (lone.Count > 1)
        {
            int a = lone[0];
            lone.RemoveAt(0);
            int most = all[a].number % 3 == 0 ? 2 : 1;
            var company = new List<int> { a };
            foreach (int b in lone.OrderBy(j => Off(all[a].at, all[j].at)).Take(most).ToList())
            {
                if (Off(all[a].at, all[b].at) > Fetch) break;
                if (Beside(all, company, plan) is not { } at) break;
                all[b] = new CapFolk(at, all[b].turn, CapPose.Stand, all[b].child, all[b].number);
                company.Add(b);
                lone.Remove(b);
            }
            if (company.Count < 2) continue;
            var middle = company.Aggregate(Vector3.zero, (sum, i) => sum + all[i].at) / company.Count;
            foreach (int i in company)
            {
                var to = middle - all[i].at;
                all[i] = new CapFolk(all[i].at, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, CapPose.Stand, all[i].child, all[i].number);
            }
        }
        return all;
    }

    static float Off(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

    static Vector3? Beside(List<CapFolk> all, List<int> company, CapLandingPlan plan)
    {
        var a = all[company[0]].at;
        for (int k = 0; k < 12; k++)
        {
            float way = (all[company[0]].turn + 30f * ((k + 1) / 2) * (k % 2 == 0 ? 1f : -1f)) * Mathf.Deg2Rad;
            var p = new Vector2(a.x + Mathf.Sin(way) * Apart, a.z + Mathf.Cos(way) * Apart);
            float high = CapLanding.HeightAt(p.x, p.y);
            if (Mathf.Abs(high - a.y) > 0.22f || plan.OffWalls(p) < 0.7f || plan.OffPlaces(p) < 0.35f) continue;
            var at = new Vector3(p.x, high, p.y);
            if (company.Skip(1).Any(i => Off(all[i].at, at) < 0.8f)) continue;
            return at;
        }
        return null;
    }
}

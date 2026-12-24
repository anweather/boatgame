using System.Collections.Generic;
using UnityEngine;

// How much of a great city's streets is fronted (C51): the metres of each side of a street that have a building or a made thing within FrontedWithin of their edge, by the streets' rank, on the lanes of houses and along the way from the quay to the market; and how many houses stand on a street.
public static class CityFronted
{
    public const float FrontedWithin = 3f;
    public const int HouseLaneHouses = 4;

    public static int HousesOn(CityPlan plan, CityStreet s)
    {
        int n = 0;
        foreach (var p in plan.plots) if (p.street == s && (p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse)) n++;
        return n;
    }

    public static float HalfWidthAt(CityPlan plan, Vector2 at)
    {
        float best = float.MaxValue, half = 0f;
        foreach (var s in plan.streets)
        {
            float d = s.way.Nearest(at, out _);
            if (d < best) { best = d; half = s.way.halfWidth; }
        }
        return half;
    }

    static Vector3 Of(List<(Vector2 mid, Vector2 front, float wide, float deep)> made, CityStreet s)
    {
        var line = new List<Vector2>();
        foreach (var q in s.way.points) line.Add(new Vector2(q.x, q.z));
        return Of(made, line, _ => s.way.halfWidth);
    }

    static Vector3 Of(List<(Vector2 mid, Vector2 front, float wide, float deep)> made, List<Vector2> line, System.Func<Vector2, float> half)
    {
        float left = 0f, right = 0f, all = 0f;
        for (int i = 0; i + 1 < line.Count; i++)
        {
            var a = line[i];
            var b = line[i + 1];
            float len = (b - a).magnitude;
            if (len < 1e-3f) continue;
            var dir = (b - a) / len;
            var n = new Vector2(-dir.y, dir.x);
            var m = (a + b) * 0.5f;
            float h = half(m);
            all += len;
            for (int sd = -1; sd <= 1; sd += 2)
            {
                var edge = m + n * (sd * h);
                bool hit = false;
                foreach (var k in made)
                {
                    float reach = (k.wide + k.deep) * 0.5f + FrontedWithin;
                    if ((k.mid - edge).sqrMagnitude > reach * reach) continue;
                    if (Vector2.Dot(k.mid - m, n * sd) <= 0f) continue;
                    if (CityBlocks.Distance(k, edge) <= FrontedWithin) { hit = true; break; }
                }
                if (!hit) continue;
                if (sd < 0) right += len; else left += len;
            }
        }
        return new Vector3(left, right, all);
    }

    public static string Said(List<(Vector2 mid, Vector2 front, float wide, float deep)> made, CityPlan plan)
    {
        var sb = new System.Text.StringBuilder();
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        foreach (RoadRank rank in System.Enum.GetValues(typeof(RoadRank)))
        {
            var sum = Vector3.zero;
            foreach (var s in plan.streets) if (s.rank == rank) sum += Of(made, s);
            sb.Append(string.Format(inv, "{0} {1:0} m, fronted {2:0}% (left {3:0}%, right {4:0}%); ", rank, sum.z, sum.z > 0f ? 50f * (sum.x + sum.y) / sum.z : 0f, sum.z > 0f ? 100f * sum.x / sum.z : 0f, sum.z > 0f ? 100f * sum.y / sum.z : 0f));
        }
        var lanes = Vector3.zero;
        foreach (var s in plan.streets)
        {
            if (s.rank == RoadRank.Major || HousesOn(plan, s) < HouseLaneHouses) continue;
            lanes += Of(made, s);
        }
        sb.Append(string.Format(inv, "streets and lanes with {0} houses or more on them {1:0} m, fronted {2:0}%; ", HouseLaneHouses, lanes.z, lanes.z > 0f ? 50f * (lanes.x + lanes.y) / lanes.z : 0f));
        var net = new CityNetwork(plan);
        var route = net.Route(net.Nearest(plan.quay), net.Nearest(plan.market));
        var f = Of(made, route, q => HalfWidthAt(plan, q));
        sb.Append(string.Format(inv, "the way from the quay to the market {0:0} m, fronted left {1:0}%, right {2:0}%", f.z, f.z > 0f ? 100f * f.x / f.z : 0f, f.z > 0f ? 100f * f.y / f.z : 0f));
        return sb.ToString();
    }
}

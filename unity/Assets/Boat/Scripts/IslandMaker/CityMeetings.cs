using System.Collections.Generic;
using UnityEngine;

// Where a city's major roads meet (C97): the spots where three arms or more leave, found from the roads' ends and crossings, the bearing of each arm, and the radius a place there wants so that its roads part before its edge.
public static class CityMeetings
{
    public const float Gather = 24f, ArmsOut = 14f, ArmMerge = 12f, SquareLeast = 60f, Pad = 1.5f, MostRadius = 30f, LeastPart = 0.1f;

    public sealed class Arm
    {
        public CityStreet street;
        public float bearing;
    }

    public sealed class Meeting
    {
        public Vector2 at;
        public float spread, degrees = 360f;
        public bool atMarket;
        public readonly List<Arm> arms = new();
        public CityArea place;
        public float NarrowestHalves => Halves(this);
    }

    public static List<CityStreet> Majors(CityPlan plan) => plan.streets.FindAll(s => s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge && s.way.points.Count > 1);

    public static List<Meeting> Find(CityPlan plan) => Find(plan, Majors(plan));

    public static List<Meeting> Find(CityPlan plan, List<CityStreet> majors)
    {
        var lines = majors.ConvertAll(CityStreetCrossings.Line);
        var spots = new List<Vector2>();
        for (int i = 0; i < majors.Count; i++)
            for (int j = 0; j < majors.Count; j++)
            {
                if (i == j) continue;
                float both = majors[i].way.halfWidth + majors[j].way.halfWidth + CityRoads.JoinWithin;
                foreach (var e in new[] { lines[i][0], lines[i][lines[i].Count - 1] })
                {
                    float d = CityStreetCrossings.Nearest(lines[j], e, out _, out var foot);
                    if (d <= both) spots.Add((e + foot) * 0.5f);
                }
                if (j > i)
                    foreach (var (at, _) in CityStreetCrossings.Crossings(lines[i], lines[j])) spots.Add(at);
            }
        float marketReach = plan.marketRadius + CityMajors.MarketReach;
        var market = new List<Vector2>();
        var rest = new List<Vector2>();
        foreach (var p in spots) ((p - plan.market).magnitude <= marketReach ? market : rest).Add(p);
        var found = new List<Meeting>();
        var atMarket = new Meeting { at = plan.market, atMarket = true, spread = plan.marketRadius };
        ReadArms(atMarket, majors, lines, plan.marketRadius + ArmsOut);
        if (atMarket.arms.Count >= 3) found.Add(atMarket);
        var used = new bool[rest.Count];
        for (int k = 0; k < rest.Count; k++)
        {
            if (used[k]) continue;
            var group = new List<Vector2> { rest[k] };
            used[k] = true;
            for (int g = 0; g < group.Count; g++)
                for (int o = 0; o < rest.Count; o++)
                    if (!used[o] && (rest[o] - group[g]).magnitude <= Gather) { used[o] = true; group.Add(rest[o]); }
            var mid = Vector2.zero;
            foreach (var p in group) mid += p;
            mid /= group.Count;
            float spread = 0f;
            foreach (var p in group) spread = Mathf.Max(spread, (p - mid).magnitude);
            var m = new Meeting { at = mid, spread = spread };
            ReadArms(m, majors, lines, spread + ArmsOut);
            if (m.arms.Count >= 3) found.Add(m);
        }
        foreach (var m in found) m.place = m.atMarket ? null : CityPlaces.PlaceAt(plan, m.at);
        return found;
    }

    public static Meeting MeetingAt(List<CityStreet> streets, Vector2 at)
    {
        var m = new Meeting { at = at };
        ReadArms(m, streets, streets.ConvertAll(CityStreetCrossings.Line), ArmsOut);
        return m;
    }

    internal static void ReadArms(Meeting m, List<CityStreet> majors, List<List<Vector2>> lines, float radius)
    {
        var bearings = new List<(float bearing, CityStreet street)>();
        for (int i = 0; i < majors.Count; i++)
        {
            var line = lines[i];
            if (CityStreetCrossings.Nearest(line, m.at, out _, out _) > m.spread + majors[i].way.halfWidth + CityRoads.JoinWithin) continue;
            for (int k = 1; k < line.Count; k++)
            {
                float d0 = (line[k - 1] - m.at).magnitude, d1 = (line[k] - m.at).magnitude;
                if (d0 < radius == d1 < radius) continue;
                float t = Mathf.Abs(d1 - d0) > 1e-5f ? (radius - d0) / (d1 - d0) : 0.5f;
                var p = Vector2.Lerp(line[k - 1], line[k], Mathf.Clamp01(t)) - m.at;
                bearings.Add((Mathf.Atan2(p.y, p.x) * Mathf.Rad2Deg, majors[i]));
            }
        }
        bearings.Sort((a, b) => a.bearing.CompareTo(b.bearing));
        foreach (var (bearing, street) in bearings)
        {
            if (m.arms.Exists(a => Mathf.Abs(Mathf.DeltaAngle(a.bearing, bearing)) < Mathf.Atan2(ArmMerge, radius) * Mathf.Rad2Deg)) continue;
            m.arms.Add(new Arm { street = street, bearing = bearing });
        }
        m.arms.Sort((a, b) => a.bearing.CompareTo(b.bearing));
        for (int k = 0; k < m.arms.Count && m.arms.Count > 1; k++)
        {
            var next = m.arms[(k + 1) % m.arms.Count];
            float gap = Mathf.Repeat(next.bearing - m.arms[k].bearing, 360f);
            m.degrees = Mathf.Min(m.degrees, gap);
        }
    }

    internal static float Halves(Meeting m)
    {
        float most = 0f;
        foreach (var a in m.arms) most = Mathf.Max(most, a.street.way.halfWidth);
        return most;
    }

    public static float RadiusFor(Meeting m)
    {
        float widest = Halves(m);
        float r = Mathf.Max(2f * widest, m.spread + widest);
        for (int k = 0; k < m.arms.Count; k++)
        {
            var a = m.arms[k];
            var b = m.arms[(k + 1) % m.arms.Count];
            float gap = Mathf.Repeat(b.bearing - a.bearing, 360f);
            if (gap >= SquareLeast) continue;
            float half = Mathf.Max(LeastPart, Mathf.Sin(gap * 0.5f * Mathf.Deg2Rad));
            r = Mathf.Max(r, (a.street.way.halfWidth + b.street.way.halfWidth) / (2f * half) + Pad);
        }
        return Mathf.Min(r, MostRadius);
    }
}

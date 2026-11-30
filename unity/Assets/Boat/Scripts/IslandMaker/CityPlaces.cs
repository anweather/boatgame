using System.Collections.Generic;
using UnityEngine;

// Where a great city's main roads meet, and the place each meeting is (C97, the user: "how do main roads join together and why ... the places where they join should probably be places of commerce or markets"): a meeting is where three or more arms of major road leave one spot (Find: the ends and crossings of the major roads gathered within Gather, the arms read where the roads leave a circle ArmsOut past them); the market holds those round it, and every other is laid as a place (a CityArea of kind Place, named, with its use from the city's guide), a disc sized to the roads: twice the widest road's half at least, and where two arms part under SquareLeast degrees out to where their edges part, so no wedge of road is left; the houses and open plots in it are taken off (none else: a works, a shop, a green or the great building shrinks it), its furniture stood off the arms.
public static class CityPlaces
{
    public const string Kind = "place";
    public const string Well = "well", Stalls = "stalls", Yard = "yard";
    public const float Gather = 24f, ArmsOut = 14f, ArmMerge = 12f, SquareLeast = 60f, Pad = 1.5f, MostRadius = 30f, LeastPart = 0.1f;
    public const float QuayWithin = 60f, GreatWithin = 45f, FurnitureOut = 0.62f;
    public const int NameSalt = 600;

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

    public static bool IsPlace(CityArea a) => a.kind == Kind;

    public static CityArea PlaceAt(CityPlan plan, Vector2 p) => plan.areas.Find(a => IsPlace(a) && (a.at - p).magnitude <= a.radius);

    public static List<CityStreet> Majors(CityPlan plan) => plan.streets.FindAll(s => s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge && s.way.points.Count > 1);

    public static List<Meeting> Find(CityPlan plan)
    {
        var majors = Majors(plan);
        var lines = majors.ConvertAll(CityStreetSurface.Line);
        var spots = new List<Vector2>();
        for (int i = 0; i < majors.Count; i++)
            for (int j = 0; j < majors.Count; j++)
            {
                if (i == j) continue;
                float both = majors[i].way.halfWidth + majors[j].way.halfWidth + CityLayouts.JoinWithin;
                foreach (var e in new[] { lines[i][0], lines[i][lines[i].Count - 1] })
                {
                    float d = CityStreetSurface.Nearest(lines[j], e, out _, out var foot);
                    if (d <= both) spots.Add((e + foot) * 0.5f);
                }
                if (j > i)
                    foreach (var (at, _) in CityStreetSurface.Crossings(lines[i], lines[j])) spots.Add(at);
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
        foreach (var m in found) m.place = m.atMarket ? null : PlaceAt(plan, m.at);
        return found;
    }

    static void ReadArms(Meeting m, List<CityStreet> majors, List<List<Vector2>> lines, float radius)
    {
        var bearings = new List<(float bearing, CityStreet street)>();
        for (int i = 0; i < majors.Count; i++)
        {
            var line = lines[i];
            if (CityStreetSurface.Nearest(line, m.at, out _, out _) > m.spread + majors[i].way.halfWidth + CityLayouts.JoinWithin) continue;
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

    static float Halves(Meeting m)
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

    public sealed class Said
    {
        public int places, housesOff, openOff, shrunk, grown, named;
        public readonly List<string> lines = new();

        public override string ToString() => $"{places} places where the main roads meet, {housesOff} houses and {openOff} open plots taken off for them, {shrunk} shrunk for a building they may not take, {grown} grown where a meeting narrowed";
    }

    public static Said Lay(CityWork w, Said said = null)
    {
        var plan = w.plan;
        said ??= new Said();
        foreach (var m in Find(plan))
        {
            if (m.place != null)
            {
                if (RadiusFor(m) <= m.place.radius + 0.01f) continue;
                plan.areas.Remove(m.place);
                said.places--;
                said.grown++;
                Put(w, said, m, m.place.at, RadiusFor(m), m.place.use, m.place.name);
                continue;
            }
            if (!m.atMarket)
            {
                Put(w, said, m, m.at, RadiusFor(m), UseOf(plan, m, plan.great));
                continue;
            }
            for (int k = 0; k < m.arms.Count; k++)
            {
                var a = m.arms[k];
                var b = m.arms[(k + 1) % m.arms.Count];
                float gap = Mathf.Repeat(b.bearing - a.bearing, 360f);
                if (gap >= SquareLeast) continue;
                float half = Mathf.Max(LeastPart, Mathf.Sin(gap * 0.5f * Mathf.Deg2Rad));
                float parted = (a.street.way.halfWidth + b.street.way.halfWidth) / (2f * half) + Pad;
                if (parted <= plan.marketRadius) continue;
                float mid = a.bearing + gap * 0.5f, x = (plan.marketRadius + parted) * 0.5f;
                var at = plan.market + new Vector2(Mathf.Cos(mid * Mathf.Deg2Rad), Mathf.Sin(mid * Mathf.Deg2Rad)) * x;
                if (PlaceAt(plan, at) != null) continue;
                float r = Mathf.Max((parted - plan.marketRadius) * 0.5f + Pad, x * half + Mathf.Max(a.street.way.halfWidth, b.street.way.halfWidth));
                Put(w, said, m, at, Mathf.Min(r, MostRadius), Stalls);
            }
        }
        return said;
    }

    static void Put(CityWork w, Said said, Meeting m, Vector2 at, float r, string use, string name = null)
    {
        var plan = w.plan;
        float least = 2f * Halves(m), wanted = r;
        foreach (var p in plan.plots)
        {
            if (p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse) continue;
            float off = RectOff(p.at, p.front, p.width, p.depth, at);
            if (off < r) r = Mathf.Max(least, off);
        }
        foreach (var a in plan.areas)
            if (a.width > 0f && a.depth > 0f)
            {
                float off = RectOff(a.at, a.front, a.width, a.depth, at);
                if (off < r) r = Mathf.Max(least, off);
            }
        if (r < wanted - 0.01f) said.shrunk++;
        foreach (var p in plan.plots.ToArray())
            if ((p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse) && RectOff(p.at, p.front, p.width, p.depth, at) < r)
            {
                w.Unplace(p);
                said.housesOff++;
            }
        said.openOff += plan.open.RemoveAll(p => RectOff(p.at, p.front, p.width, p.depth, at) < r);
        var place = new CityArea { kind = Kind, at = at, radius = r, use = use, name = name ?? w.Name(NameSalt + said.named++, WordOf(use)) };
        plan.areas.Add(place);
        w.MarkCircle(at, r, CityWork.Kept);
        said.places++;
        said.lines.Add($"{place.name} ({use}) at {at.x - plan.market.x:0},{at.y - plan.market.y:0}, {r:0.0} m: {m.arms.Count} arms, the narrowest {m.degrees:0} degrees{(m.atMarket ? ", at the market's mouth" : "")}{(name != null ? ", grown" : "")}");
    }

    public static void Reserve(CityWork w)
    {
        foreach (var m in Find(w.plan))
            if (!m.atMarket) w.MarkCircle(m.at, RadiusFor(m), CityWork.Kept);
    }

    static string UseOf(CityPlan plan, Meeting m, CityPlot great)
    {
        if ((m.at - plan.quay).magnitude <= QuayWithin) return Stalls;
        if (great != null && RectOff(great.at, great.front, great.width, great.depth, m.at) <= GreatWithin) return Yard;
        return Well;
    }

    public static string WordOf(string use) => use == Stalls ? "Square" : use == Yard ? "Yard" : "Well";

    public static float RectOff(Vector2 at, Vector2 front, float width, float depth, Vector2 p)
    {
        var f = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        var side = new Vector2(f.y, -f.x);
        var o = p - at;
        float x = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(o, side)) - width * 0.5f), y = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(o, f)) - depth * 0.5f);
        return Mathf.Sqrt(x * x + y * y);
    }

    public static List<(string kind, Vector2 at, Vector2 facing)> FurnitureOf(CityPlan plan, CityArea place)
    {
        var things = new List<(string, Vector2, Vector2)>();
        var arms = new List<float>();
        foreach (var m in Find(plan))
            if (m.place == place)
                foreach (var a in m.arms) arms.Add(a.bearing);
        arms.Sort();
        var gaps = new List<(float mid, float size)>();
        for (int k = 0; k < arms.Count; k++)
        {
            float a = arms[k], b = arms[(k + 1) % arms.Count];
            float gap = arms.Count == 1 ? 360f : Mathf.Repeat(b - a, 360f);
            gaps.Add((a + gap * 0.5f, gap));
        }
        if (gaps.Count == 0) gaps.Add((90f, 360f));
        gaps.Sort((x, y) => y.size.CompareTo(x.size));
        Vector2 Out(float bearing, float share) => place.at + new Vector2(Mathf.Cos(bearing * Mathf.Deg2Rad), Mathf.Sin(bearing * Mathf.Deg2Rad)) * place.radius * share;
        if (place.use == Well)
        {
            var at = Out(gaps[0].mid, FurnitureOut * 0.7f);
            things.Add(("well-head", at, Vector2.up));
            var toward = (place.at - at).sqrMagnitude > 1e-4f ? (place.at - at).normalized : Vector2.up;
            things.Add(("trough", at + new Vector2(toward.y, -toward.x) * 2.4f, toward));
        }
        else
            foreach (var (mid, size) in gaps)
            {
                if (size < SquareLeast) continue;
                var at = Out(mid, FurnitureOut);
                things.Add((place.use == Stalls ? "stall" : "bench", at, (place.at - at).normalized));
            }
        return things;
    }
}

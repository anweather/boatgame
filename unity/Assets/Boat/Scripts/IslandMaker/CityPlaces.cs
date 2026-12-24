using System.Collections.Generic;
using UnityEngine;

// Where a great city's main roads meet, and the place each meeting is (C97, the user: "how do main roads join together and why ... the places where they join should probably be places of commerce or markets"): a meeting is where three or more arms of major road leave one spot (Find: the ends and crossings of the major roads gathered within Gather, the arms read where the roads leave a circle ArmsOut past them); the market holds those round it, and every other is laid as a place (a CityArea of kind Place, named, with its use from the city's guide), a disc sized to the roads: twice the widest road's half at least, and where two arms part under SquareLeast degrees out to where their edges part, so no wedge of road is left; the houses and open plots in it are taken off (none else: a works, a shop, a green or the great building shrinks it), its furniture stood off the arms.
public static class CityPlaces
{
    public const string Kind = "place";
    public const string Well = "well", Stalls = "stalls", Yard = "yard", Shrined = "shrine", Gate = "gate", Sarsen = "sarsen";
    public const float Gather = 24f, ArmsOut = 14f, ArmMerge = 12f, SquareLeast = 60f, Pad = 1.5f, MostRadius = 30f, LeastPart = 0.1f;
    public const float QuayWithin = 60f, GreatWithin = 45f, FurnitureOut = 0.62f;
    public const float JoinApart = 45f, JoinEndClear = 30f, JoinStep = 4f, PlaceLean = 0.8f;
    public const int UnforkPasses = 12, UnforkTries = 8;
    public const float GateYard = 12f, GateLeast = 8f, GateBack = 4f, ShrineOut = 0.4f, ShrineBench = 3f;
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

    public static List<Meeting> Find(CityPlan plan) => Find(plan, Majors(plan));

    public static List<Meeting> Find(CityPlan plan, List<CityStreet> majors)
    {
        var lines = majors.ConvertAll(CityStreetSurface.Line);
        var spots = new List<Vector2>();
        for (int i = 0; i < majors.Count; i++)
            for (int j = 0; j < majors.Count; j++)
            {
                if (i == j) continue;
                float both = majors[i].way.halfWidth + majors[j].way.halfWidth + CityRoads.JoinWithin;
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

    public static Meeting MeetingAt(List<CityStreet> streets, Vector2 at)
    {
        var m = new Meeting { at = at };
        ReadArms(m, streets, streets.ConvertAll(CityStreetSurface.Line), ArmsOut);
        return m;
    }

    static void ReadArms(Meeting m, List<CityStreet> majors, List<List<Vector2>> lines, float radius)
    {
        var bearings = new List<(float bearing, CityStreet street)>();
        for (int i = 0; i < majors.Count; i++)
        {
            var line = lines[i];
            if (CityStreetSurface.Nearest(line, m.at, out _, out _) > m.spread + majors[i].way.halfWidth + CityRoads.JoinWithin) continue;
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

    public sealed class Joiner
    {
        readonly CityPlan plan;
        readonly List<CityStreet> majors;
        readonly List<List<Vector2>> lines;
        readonly List<Meeting> meetings;
        readonly Meeting market;

        public Joiner(CityPlan plan)
        {
            this.plan = plan;
            majors = Majors(plan);
            lines = majors.ConvertAll(CityStreetSurface.Line);
            meetings = Find(plan);
            market = meetings.Find(m => m.atMarket);
            if (market == null)
            {
                market = new Meeting { at = plan.market, atMarket = true, spread = plan.marketRadius };
                ReadArms(market, majors, lines, plan.marketRadius + ArmsOut);
            }
        }

        public bool FromTheMarket(Vector2 to)
        {
            var d = to - plan.market;
            float bearing = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            return market.arms.TrueForAll(a => Mathf.Abs(Mathf.DeltaAngle(a.bearing, bearing)) >= SquareLeast);
        }

        public List<Vector2> From(Vector2 from, System.Predicate<CityStreet> among = null, int most = 12, bool toMarket = true)
        {
            var found = new List<(float cost, Vector2 at)>();
            void Place(Meeting m, Vector2 edge)
            {
                var d = from - m.at;
                if (d.sqrMagnitude < 1f) return;
                float bearing = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
                foreach (var a in m.arms)
                {
                    float gap = Mathf.Abs(Mathf.DeltaAngle(a.bearing, bearing));
                    if (gap >= SquareLeast) continue;
                    float parted = (a.street.way.halfWidth + plan.Rules.majorHalf) / (2f * Mathf.Max(LeastPart, Mathf.Sin(gap * 0.5f * Mathf.Deg2Rad)));
                    if (!m.atMarket || parted > plan.marketRadius) return;
                }
                found.Add(((from - edge).magnitude * PlaceLean, edge));
            }
            if (toMarket && (among == null || market.arms.Exists(a => among(a.street))))
                Place(market, plan.market + (from - plan.market).normalized * plan.marketRadius);
            foreach (var m in meetings)
                if (!m.atMarket && (among == null || m.arms.Exists(a => among(a.street)))) Place(m, m.at);
            float apart = plan.marketRadius + CityMajors.MarketReach;
            for (int i = 0; i < majors.Count; i++)
            {
                if (among != null && !among(majors[i])) continue;
                var line = lines[i];
                foreach (bool first in new[] { true, false })
                {
                    var end = first ? line[0] : line[line.Count - 1];
                    var before = first ? line[1] : line[line.Count - 2];
                    var d = from - end;
                    if (d.sqrMagnitude < 1f || Vector2.Dot(d.normalized, (end - before).normalized) < 0f || (end - plan.market).magnitude < apart) continue;
                    bool dead = true;
                    for (int j = 0; j < lines.Count && dead; j++)
                        if (j != i && CityStreetSurface.Nearest(lines[j], end, out _, out _) <= majors[i].way.halfWidth + majors[j].way.halfWidth + CityRoads.JoinWithin + Gather) dead = false;
                    if (dead) found.Add((d.magnitude, end));
                }
                float run = 0f, length = 0f, next = JoinEndClear;
                for (int k = 1; k < line.Count; k++) length += (line[k] - line[k - 1]).magnitude;
                for (int k = 1; k < line.Count - 1; k++)
                {
                    run += (line[k] - line[k - 1]).magnitude;
                    if (run < next || run > length - JoinEndClear) continue;
                    next = run + JoinStep;
                    var q = line[k];
                    var d = from - q;
                    if (d.sqrMagnitude < 1f) continue;
                    var t = (line[k + 1] - line[k - 1]).normalized;
                    if (Mathf.Abs(Vector2.Dot(d.normalized, t)) > Mathf.Cos(SquareLeast * Mathf.Deg2Rad)) continue;
                    if ((q - plan.market).magnitude < apart || meetings.Exists(m => (m.at - q).magnitude < JoinApart + m.spread)) continue;
                    found.Add((d.magnitude, q));
                }
            }
            found.Sort((a, b) => a.cost.CompareTo(b.cost));
            var kept = new List<Vector2>();
            foreach (var (_, at) in found)
            {
                if (kept.Count >= most) break;
                if (kept.Exists(k => (k - at).magnitude < JoinStep * 2f) || !Clear(from, at)) continue;
                kept.Add(at);
            }
            return kept;
        }

        bool Clear(Vector2 from, Vector2 to)
        {
            var seg = new List<Vector2> { from, to };
            foreach (var line in lines)
                foreach (var (at, _) in CityStreetSurface.Crossings(seg, line))
                    if ((at - to).magnitude > Gather) return false;
            float run = (to - from).magnitude;
            for (float t = 0f; t < run - (Gather + ArmsOut); t += JoinStep)
            {
                var p = from + (to - from) * (t / run);
                for (int i = 0; i < lines.Count; i++)
                    if (CityStreetSurface.Nearest(lines[i], p, out _, out _) < 2f * majors[i].way.halfWidth + CityRoads.JoinWithin) return false;
            }
            return true;
        }

        public static bool Square(List<Vector2> line, Vector2 at, Vector2 toward)
        {
            CityStreetSurface.Nearest(line, at, out int seg, out _);
            var t = (line[Mathf.Min(seg + 1, line.Count - 1)] - line[seg]).normalized;
            var d = (toward - at).normalized;
            return Mathf.Abs(Vector2.Dot(d, t)) <= Mathf.Cos(SquareLeast * Mathf.Deg2Rad);
        }
    }

    public static int Sharp(List<Meeting> meetings)
    {
        int n = 0;
        foreach (var m in meetings)
            for (int k = 0; k < m.arms.Count; k++)
                if (Mathf.Repeat(m.arms[(k + 1) % m.arms.Count].bearing - m.arms[k].bearing, 360f) < SquareLeast) n++;
        return n;
    }

    static CityStreet SharpJoin(CityWork w, List<Meeting> meetings, HashSet<CityStreet> tried, out Vector2 far)
    {
        far = default;
        foreach (var m in meetings)
            for (int k = 0; k < m.arms.Count; k++)
            {
                var a = m.arms[k];
                var b = m.arms[(k + 1) % m.arms.Count];
                if (Mathf.Repeat(b.bearing - a.bearing, 360f) >= SquareLeast) continue;
                foreach (var s in new[] { b.street, a.street })
                {
                    if (!w.joining.Contains(s) || tried.Contains(s)) continue;
                    var first = CityStreetEnds.End(s, true);
                    var last = CityStreetEnds.End(s, false);
                    float reach = m.spread + ArmsOut;
                    bool endsHere = (first - m.at).magnitude <= reach || (last - m.at).magnitude <= reach;
                    if (!endsHere) continue;
                    far = (first - m.at).magnitude > (last - m.at).magnitude ? first : last;
                    return s;
                }
            }
        return null;
    }

    public static int Unfork(CityWork w, System.Action<Vector2, Vector2> lay)
    {
        var plan = w.plan;
        var tried = new HashSet<CityStreet>();
        int moved = 0;
        for (int pass = 0; pass < UnforkPasses; pass++)
        {
            var meetings = Find(plan);
            int sharp = Sharp(meetings);
            var s = SharpJoin(w, meetings, tried, out var far);
            if (System.Environment.GetEnvironmentVariable("DBG") != null) { System.Console.WriteLine($"DBG unfork pass {pass} sharp {sharp} joining {w.joining.Count} s {(s == null ? "none" : CityStreetEnds.End(s, true) - plan.market + " " + (CityStreetEnds.End(s, false) - plan.market))}"); foreach (var m in meetings) System.Console.WriteLine($"DBG   meet {m.at - plan.market} {string.Join(",", m.arms.ConvertAll(a => $"{a.bearing:0}{(w.joining.Contains(a.street) ? "j" : "")}:{plan.streets.IndexOf(a.street)}"))}"); foreach (var st in plan.streets) if (st.rank == RoadRank.Major) System.Console.WriteLine($"DBG   major #{plan.streets.IndexOf(st)} {st.name} {CityStreetEnds.End(st, true) - plan.market} -> {CityStreetEnds.End(st, false) - plan.market} {(w.joining.Contains(st) ? "joining" : "")}"); }
            if (s == null) break;
            int at = plan.streets.IndexOf(s);
            plan.streets.RemoveAt(at);
            bool done = false;
            foreach (var to in new Joiner(plan).From(far, null, UnforkTries))
            {
                int before = plan.streets.Count;
                if ((to - far).magnitude >= CityPlans.LeastStreet) lay(to, far);
                bool reaches = plan.streets.Exists(x => x.rank == RoadRank.Major && x.kind != CityStreetKind.Bridge && x.way.Nearest(far, out _) <= x.way.halfWidth + CityRoads.FrontWithin);
                if (plan.streets.Count > before && reaches && CityRoads.MajorGroups(plan).Count <= 1 && Sharp(Find(plan)) < sharp)
                {
                    for (int k = before; k < plan.streets.Count; k++) w.joining.Add(plan.streets[k]);
                    w.joining.Remove(s);
                    moved++;
                    done = true;
                    break;
                }
                while (plan.streets.Count > before) plan.streets.RemoveAt(plan.streets.Count - 1);
            }
            if (done) continue;
            plan.streets.Insert(at, s);
            tried.Add(s);
        }
        return moved;
    }

    public sealed class Said
    {
        public int places, housesOff, openOff, shrunk, grown, named, gates, merged;
        public readonly List<string> lines = new();

        public override string ToString() => $"{places} places where the main roads meet, {housesOff} houses and {openOff} open plots taken off for them, {shrunk} shrunk for a building they may not take, {grown} grown where a meeting narrowed, {gates} gates' yards{(merged > 0 ? $", {merged} squares merged into another they overlapped" : "")}";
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

    public static float Room(CityPlan plan, Meeting m, Vector2 at, float r)
    {
        float least = 2f * Halves(m);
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
        return r;
    }

    public static CityArea Put(CityWork w, Said said, Meeting m, Vector2 at, float r, string use, string name = null)
    {
        var plan = w.plan;
        float wanted = r;
        r = Room(plan, m, at, r);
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
        return place;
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

    public static string WordOf(string use) => use == Stalls ? "Square" : use == Yard ? "Yard" : use == Shrined ? "Shrine" : use == Gate ? "Gate" : use == Sarsen ? "Stone" : "Well";

    public static bool Hallow(CityPlan plan)
    {
        if (!plan.theme.Rules.wellShrine) return false;
        var wells = plan.areas.FindAll(a => IsPlace(a) && a.use == Well);
        if (wells.Count < 2) return false;
        var sacred = plan.plots.Find(p => p.type.role == BuildingRole.Sacred);
        var toward = sacred != null ? sacred.at : plan.great != null ? plan.great.at : plan.market;
        wells.Sort((a, b) => (a.at - toward).sqrMagnitude.CompareTo((b.at - toward).sqrMagnitude));
        var shrine = wells[0];
        shrine.use = Shrined;
        shrine.name = Renamed(shrine.name, WordOf(Shrined));
        plan.places?.lines.Add($"{shrine.name} ({Shrined}) at {shrine.at.x - plan.market.x:0},{shrine.at.y - plan.market.y:0}, {shrine.radius:0.0} m: the well nearest the {(sacred != null ? "sacred ground" : "great building")}");
        return true;
    }

    public static string Renamed(string name, string word)
    {
        int cut = name.LastIndexOf(' ');
        return (cut > 0 ? name.Substring(0, cut) : name) + " " + word;
    }

    public static int GateYards(CityWork w)
    {
        var plan = w.plan;
        if (!plan.theme.Rules.gateYards || plan.wall == null) return 0;
        int laid = 0;
        foreach (var g in plan.wall.gates)
        {
            CityStreet road = null;
            foreach (var s in g.streets)
                if (road == null || s.rank < road.rank) road = s;
            if (road == null) continue;
            float r = GateYard;
            var inward = -g.outward.normalized;
            var at = g.at + inward * (r + GateBack);
            foreach (var p in plan.plots) r = Mathf.Min(r, RectOff(p.at, p.front, p.width, p.depth, at));
            foreach (var p in plan.open) r = Mathf.Min(r, RectOff(p.at, p.front, p.width, p.depth, at));
            foreach (var a in plan.areas)
                r = Mathf.Min(r, a.width > 0f && a.depth > 0f ? RectOff(a.at, a.front, a.width, a.depth, at) : (a.at - at).magnitude - a.radius);
            r = Mathf.Min(r, (plan.market - at).magnitude - plan.marketRadius);
            if (r < GateLeast) continue;
            var yard = new CityArea { kind = Kind, at = at, radius = r, use = Gate, name = w.Name(NameSalt + 50 + laid, WordOf(Gate)) };
            plan.areas.Add(yard);
            plan.places?.lines.Add($"{yard.name} ({Gate}) at {at.x - plan.market.x:0},{at.y - plan.market.y:0}, {r:0.0} m: inside the gate of {road.name ?? "a " + road.rank.ToString().ToLowerInvariant() + " road"}");
            laid++;
        }
        return laid;
    }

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
        if (arms.Count == 0)
        {
            var streets = plan.streets.FindAll(s => s.kind != CityStreetKind.Bridge && s.way.points.Count > 1);
            var round = new Meeting { at = place.at, spread = place.radius };
            ReadArms(round, streets, streets.ConvertAll(CityStreetSurface.Line), place.radius + 1f);
            foreach (var a in round.arms) arms.Add(a.bearing);
        }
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
        if (place.use == Shrined)
        {
            var at = Out(gaps[0].mid, ShrineOut);
            var toward = (place.at - at).sqrMagnitude > 1e-4f ? (place.at - at).normalized : Vector2.up;
            things.Add(("censer", at, toward));
            var side = new Vector2(toward.y, -toward.x);
            things.Add(("bench", at + side * ShrineBench, -side));
            things.Add(("bench", at - side * ShrineBench, side));
        }
        else if (place.use == Sarsen)
        {
            things.Add((CitySquares.Stone, place.at, Vector2.up));
            foreach (var (mid, size) in gaps)
            {
                if (size < SquareLeast) continue;
                var at = Out(mid, FurnitureOut);
                things.Add(("bench", at, (place.at - at).normalized));
            }
        }
        else if (place.use == Well || place.use == Gate)
        {
            var at = Out(gaps[0].mid, FurnitureOut * 0.7f);
            var toward = (place.at - at).sqrMagnitude > 1e-4f ? (place.at - at).normalized : Vector2.up;
            things.Add(place.use == Well ? ("well-head", at, Vector2.up) : ("bench", at, toward));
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

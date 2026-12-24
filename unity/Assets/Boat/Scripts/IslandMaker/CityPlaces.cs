using System.Collections.Generic;
using UnityEngine;

// Where a great city's main roads meet, and the place each meeting is (C97, the user: "how do main roads join together and why ... the places where they join should probably be places of commerce or markets"): a meeting is where three or more arms of major road leave one spot (Find: the ends and crossings of the major roads gathered within Gather, the arms read where the roads leave a circle ArmsOut past them); the market holds those round it, and every other is laid as a place (a CityArea of kind Place, named, with its use from the city's guide), a disc sized to the roads: twice the widest road's half at least, and where two arms part under SquareLeast degrees out to where their edges part, so no wedge of road is left; the houses and open plots in it are taken off (none else: a works, a shop, a green or the great building shrinks it), its furniture stood off the arms.
public static class CityPlaces
{
    public const string Kind = "place";
    public const string Well = "well", Stalls = "stalls", Yard = "yard", Shrined = "shrine", Gate = "gate", Sarsen = "sarsen";
    public const float QuayWithin = 60f, GreatWithin = 45f;
    public const float GateYard = 12f, GateLeast = 8f, GateBack = 4f;
    public const int NameSalt = 600;

    public static bool IsPlace(CityArea a) => a.kind == Kind;

    public static CityArea PlaceAt(CityPlan plan, Vector2 p) => plan.areas.Find(a => IsPlace(a) && (a.at - p).magnitude <= a.radius);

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
        foreach (var m in CityMeetings.Find(plan))
        {
            if (m.place != null)
            {
                if (CityMeetings.RadiusFor(m) <= m.place.radius + 0.01f) continue;
                plan.areas.Remove(m.place);
                said.places--;
                said.grown++;
                Put(w, said, m, m.place.at, CityMeetings.RadiusFor(m), m.place.use, m.place.name);
                continue;
            }
            if (!m.atMarket)
            {
                Put(w, said, m, m.at, CityMeetings.RadiusFor(m), UseOf(plan, m, plan.great));
                continue;
            }
            for (int k = 0; k < m.arms.Count; k++)
            {
                var a = m.arms[k];
                var b = m.arms[(k + 1) % m.arms.Count];
                float gap = Mathf.Repeat(b.bearing - a.bearing, 360f);
                if (gap >= CityMeetings.SquareLeast) continue;
                float half = Mathf.Max(CityMeetings.LeastPart, Mathf.Sin(gap * 0.5f * Mathf.Deg2Rad));
                float parted = (a.street.way.halfWidth + b.street.way.halfWidth) / (2f * half) + CityMeetings.Pad;
                if (parted <= plan.marketRadius) continue;
                float mid = a.bearing + gap * 0.5f, x = (plan.marketRadius + parted) * 0.5f;
                var at = plan.market + new Vector2(Mathf.Cos(mid * Mathf.Deg2Rad), Mathf.Sin(mid * Mathf.Deg2Rad)) * x;
                if (PlaceAt(plan, at) != null) continue;
                float r = Mathf.Max((parted - plan.marketRadius) * 0.5f + CityMeetings.Pad, x * half + Mathf.Max(a.street.way.halfWidth, b.street.way.halfWidth));
                Put(w, said, m, at, Mathf.Min(r, CityMeetings.MostRadius), Stalls);
            }
        }
        return said;
    }

    public static float Room(CityPlan plan, CityMeetings.Meeting m, Vector2 at, float r)
    {
        float least = 2f * CityMeetings.Halves(m);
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

    public static CityArea Put(CityWork w, Said said, CityMeetings.Meeting m, Vector2 at, float r, string use, string name = null)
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
        foreach (var m in CityMeetings.Find(w.plan))
            if (!m.atMarket) w.MarkCircle(m.at, CityMeetings.RadiusFor(m), CityWork.Kept);
    }

    static string UseOf(CityPlan plan, CityMeetings.Meeting m, CityPlot great)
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
}

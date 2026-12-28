using System.Collections.Generic;
using UnityEngine;

// What a great city lays on the water (#1785): a hull at its own waterline, a sunk one awash and a raft on the sea (Rides); a jetty at the height of the bank it is entered from, as high as JettyHighest over the sea (Jetty); whether a plot of a city of lashed hulls lies over water deep enough to float in (Lashed); and that city's walkways, planks on tarred floats along the plan's ways at the plan's height, wherever the sea is under them, narrow, no two alike and never quite straight (Walkways), with a board from each door out to them (Boardings) and more hulls moored where the water between is free (Moored).
public static class CityAfloat
{
    public const float LashedUnder = 0.5f, Awash = 0.4f, JettyHighest = 3f, WalkPiece = 6f, WalkLeast = 0.5f;

    public static bool Lashed(string city, float ground, float sea) => city != null && ground < sea - LashedUnder && KitBuildings.City(city) is { Lashed: true };

    public static float Rides(KitRecipe r, float sea) => r.Rides ? sea - r.waterline : r.role is BuildingRole.PoorHouse or BuildingRole.Sacred ? sea - Awash : sea;

    public static float Jetty(KitRecipe r, float sea, IEnumerable<Vector2> corners, Vector3 corner, Vector2 front, bool mirrored, System.Func<Vector2, float> ground)
    {
        float low = float.MaxValue;
        foreach (var c in corners) low = Mathf.Min(low, ground(c));
        float at = Mathf.Max(sea, low);
        foreach (var d in r.doors) at = Mathf.Max(at, Mathf.Min(sea + JettyHighest, KitDoorstep.AtTheDoor(r, d, corner, front, mirrored, ground)));
        return at;
    }

    public static List<CityBlocks.Laid> Walkways(CityPlan plan, System.Func<Vector2, float> ground, float sea, CityUnderfoot underfoot = null)
    {
        var laid = new List<CityBlocks.Laid>();
        var city = CityThemes.KitOf(plan.theme);
        bool decks = CityDecks.Afloat(plan);
        System.Func<Vector2, bool> decked = p => decks && (p - plan.market).magnitude < plan.marketRadius + CityDecks.Beyond - 1f;
        foreach (var street in plan.streets)
        {
            if (street.kind == CityStreetKind.Walkway || decks && street.kind == CityStreetKind.Main) Run(laid, city, street.way.points, street.way.halfWidth * 2f, ground, sea, decked, underfoot);
        }
        return laid;
    }

    const int WaySalt = 6141;

    static float Own(Vector3 p, int salt) => Seeded.Unit(Mathf.RoundToInt(p.x * 4f), Mathf.RoundToInt(p.z * 4f), WaySalt + salt);

    static List<(Vector3 at, Vector2 way)> Paced(List<Vector3> line, float every)
    {
        float all = 0f;
        for (int i = 1; i < line.Count; i++) all += new Vector2(line[i].x - line[i - 1].x, line[i].z - line[i - 1].z).magnitude;
        var paced = new List<(Vector3, Vector2)>();
        if (all < WalkLeast) return paced;
        int n = Mathf.Max(1, Mathf.CeilToInt(all / every)), at = 1;
        float gone = 0f;
        for (int k = 0; k <= n; k++)
        {
            float want = all * k / n, run = 0f;
            for (; at < line.Count; at++)
            {
                run = new Vector2(line[at].x - line[at - 1].x, line[at].z - line[at - 1].z).magnitude;
                if (gone + run >= want - 1e-3f || at == line.Count - 1) break;
                gone += run;
            }
            var p = Vector3.Lerp(line[at - 1], line[at], run > 1e-4f ? (want - gone) / run : 1f);
            var way = new Vector2(line[at].x - line[at - 1].x, line[at].z - line[at - 1].z);
            paced.Add((p, way.sqrMagnitude > 1e-8f ? way.normalized : Vector2.up));
        }
        return paced;
    }

    static void Run(List<CityBlocks.Laid> laid, KitCity city, List<Vector3> line, float wide, System.Func<Vector2, float> ground, float sea, System.Func<Vector2, bool> decked, CityUnderfoot underfoot)
    {
        var paced = Paced(line, WalkPiece);
        for (int k = 1; k < paced.Count; k++)
        {
            float narrow = Mathf.Min(wide, Mathf.Lerp(WalkNarrow, WalkWide, Own(paced[(k - 1) / 2 * 2].at, 1)));
            Vector3 from = Swayed(paced, k - 1), to = Swayed(paced, k), mid = (from + to) * 0.5f;
            if ((to - from).magnitude <= WalkLeast * 0.5f || ground(new Vector2(mid.x, mid.z)) > sea - LashedUnder || decked(new Vector2(mid.x, mid.z))) continue;
            laid.Add(Piece(city, from, to, narrow, sea, 0f));
            underfoot?.Add(new Vector2(from.x, from.z), new Vector2(to.x, to.z), narrow * 0.5f, mid.y);
        }
    }

    static Vector3 Swayed(List<(Vector3 at, Vector2 way)> paced, int k)
    {
        var (at, way) = paced[k];
        return k == 0 || k == paced.Count - 1 ? at : at + new Vector3(-way.y, 0f, way.x) * ((Own(at, 2) - 0.5f) * WalkNarrow * 1.3f);
    }

    public const float WalkNarrow = 1.2f, WalkWide = 2.5f, WalkLap = 0.35f, BoardWide = 1f, BoardOver = 0.02f, BoardLongest = 9f;

    static CityBlocks.Laid Piece(KitCity city, Vector3 from, Vector3 to, float wide, float sea, float over)
    {
        var flat = new Vector2(to.x - from.x, to.z - from.z);
        float run = flat.magnitude, each = run + WalkLap;
        var front = new Vector2(-flat.y, flat.x) / run;
        var side = new Vector2(front.y, -front.x);
        var mid = (from + to) * 0.5f;
        var corner = new Vector2(mid.x, mid.z) + side * (each * 0.5f) + front * (wide * 0.5f);
        return new CityBlocks.Laid(city.walkway(each, wide, mid.y - sea + over), new Vector3(corner.x, sea, corner.y), CityBlocks.Facing(front), false);
    }

    public static List<CityBlocks.Laid> Boardings(CityPlan plan, List<CityBlocks.Laid> kits, System.Func<Vector2, float> ground, float sea)
    {
        var laid = new List<CityBlocks.Laid>();
        var city = CityThemes.KitOf(plan.theme);
        foreach (var k in kits)
        {
            if (k.plot?.street == null || k.recipe.doors.Count == 0 || k.plot.street.kind != CityStreetKind.Walkway) continue;
            var back = k.turn * Vector3.forward;
            var front = new Vector2(-back.x, -back.z);
            var door = KitOnGround.Placed(k.recipe, k.corner, front, k.mirrored, k.recipe.doors[0].at.x, 0.2f);
            float off = k.plot.street.way.Nearest(door, out float high);
            if (off < 0.6f || off > BoardLongest || ground(door) > sea - LashedUnder) continue;
            var to = door + front * off;
            laid.Add(Piece(city, new Vector3(door.x, high, door.y), new Vector3(to.x, high, to.y), BoardWide, sea, BoardOver));
        }
        return laid;
    }

    public const float MooredEvery = 7f, MooredOff = 0.5f, MooredClear = 0.35f, MarketBasin = 76f, MooredShare = 0.65f;
    public const int MooredDeep = 3, MooredMost = 1100;

    public static List<CityBlocks.Laid> Moored(CityPlan plan, List<(Vector2 mid, Vector2 front, float wide, float deep)> made, List<(Vector2 mid, Vector2 front, float wide, float deep)> kept, System.Func<Vector2, float> ground, float sea)
    {
        var laid = new List<CityBlocks.Laid>();
        var city = CityThemes.KitOf(plan.theme);
        if (city.moored == null) return laid;
        var taken = new List<(Vector2 mid, Vector2 front, float wide, float deep)>(made);
        taken.AddRange(kept);
        taken.Add((plan.market, Vector2.up, MarketBasin, MarketBasin));
        var beside = new List<(Vector3 on, Vector2 way)>();
        foreach (var street in plan.streets)
            if (street.kind == CityStreetKind.Walkway) beside.AddRange(Paced(street.way.points, MooredEvery));
        for (int k = 0; k < beside.Count * MooredDeep * 2 && laid.Count < MooredMost; k++)
        {
            var (on, way) = beside[k / (MooredDeep * 2)];
            if (Berthed(city, new Vector2(on.x, on.z), way, k % (MooredDeep * 2), taken, plan, ground, sea) is { } hull) laid.Add(hull);
        }
        return laid;
    }

    static CityBlocks.Laid? Berthed(KitCity city, Vector2 at, Vector2 way, int berth, List<(Vector2 mid, Vector2 front, float wide, float deep)> taken, CityPlan plan, System.Func<Vector2, float> ground, float sea)
    {
        int row = berth / 2, seed = Mathf.FloorToInt(Seeded.Unit(Mathf.RoundToInt(at.x * 4f), Mathf.RoundToInt(at.y * 4f), WaySalt + 5 + berth) * 1e6f);
        if (Seeded.Unit(seed, WaySalt + 2) > MooredShare) return null;
        var r = city.moored(seed);
        bool end = Seeded.Unit(seed, WaySalt) < 0.3f && row == 0;
        Vector2 out_ = new Vector2(-way.y, way.x) * (berth % 2 == 0 ? -1f : 1f), front = end ? -out_ : Seeded.Unit(seed, WaySalt + 1) < 0.5f ? way : -way;
        float off = WalkWide * 0.5f + MooredOff + (end ? r.depth : r.frontage) * 0.5f + row * (r.frontage + MooredOff);
        var place = (mid: at + out_ * off, front, wide: r.frontage, deep: r.depth);
        if (ground(place.mid) > sea - r.waterline - 0.5f || !Free(place, taken, plan)) return null;
        taken.Add(place);
        var side = new Vector2(front.y, -front.x);
        var corner = place.mid + side * (place.wide * 0.5f) + front * (place.deep * 0.5f);
        return new CityBlocks.Laid(r, new Vector3(corner.x, Rides(r, sea), corner.y), CityBlocks.Facing(front), false);
    }

    static bool Free((Vector2 mid, Vector2 front, float wide, float deep) p, List<(Vector2 mid, Vector2 front, float wide, float deep)> taken, CityPlan plan)
    {
        var side = new Vector2(p.front.y, -p.front.x);
        float reach = Mathf.Max(p.wide, p.deep);
        var near = taken.FindAll(k => (k.mid - p.mid).magnitude < reach + Mathf.Max(k.wide, k.deep));
        for (float u = -0.5f; u <= 0.51f; u += 0.5f)
            for (float v = -0.5f; v <= 0.51f; v += 0.125f)
            {
                var q = p.mid + side * (p.wide * u) + p.front * (p.deep * v);
                if (near.Exists(k => CityBlocks.Distance(k, q) < MooredClear) || plan.streets.Exists(s => s.way.Nearest(q, out _) < WalkWide * 0.5f + MooredClear * 0.5f)) return false;
            }
        return true;
    }
}

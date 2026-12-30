using System.Collections.Generic;
using UnityEngine;

// The singers who have come home with a crew, living in the home village (behind -song-in-pieces): each has a mat in a house with room, a place on the ground at the fire, and a day's work beside the thing they brought, which stands where it is of use: the hens about the growers' hut, the seedlings by the taro, the bell by the landing, the moulds and a keel in the canoe yard, the hive near the flame tree, the salt by the reef fishers' fire, the reed at the loom, the net at the net rack, the fire pot by the old folk's hut. Every place is looked for from that place's own middle outward: dry, level, clear of houses, ways, things and the villagers' own places, and with nothing in the way of the walk there (Places). Their day is made of the same stays as everybody's (Stays), begins where they came ashore on the day they come, and rain and a storm send them in; in fog the bell founder stands by the bell and rings it.
public sealed class GuestPlace
{
    public string kind;
    public SingersThing brings;
    public int hut;
    public Vector2 door, fire, work, thing;
    public float fireTurn, workTurn, thingTurn;
    public Posture posture;
    public string[] acts;
}

public static class HomeGuests
{
    public const float Rises = 5.9f, WorksFrom = 6.4f, NoonFrom = 12.1f, NoonTo = 13.6f, StaysByTheFireFrom = 16.5f, FireFrom = 18.1f, FireTo = 20.6f, Clear = 0.75f, ThingClear = 0.8f, Beside = 1.25f, Reaches = 22f, Level = 0.45f, DryOver = 0.7f, FogFrom = 5f, FogTo = 21f, Ambles = 1.1f, SitsApart = 0.85f;
    public const int MostInAHut = 2;

    public static Vector3 On(HomeVillagePlan plan, Vector2 at) => new(at.x, HomeVillageAlive.Ground(plan, at), at.y);

    static readonly (Vector2 at, float round)[] made =
    {
        (HomeVillageWorks.Tree, 2f), (HomeVillageWorks.Board, 1.2f), (HomeVillageWorks.StallAt, 2.4f), (HomeVillageWorks.OldBench, 1.4f), (HomeVillageWorks.SpringAt, 2.4f), (HomeVillageWorks.GreenAt, 1.6f), (HomeVillageWorks.Cook, 1.6f),
    };

    static (Vector2 near, Posture posture, string[] acts) Work(HomeVillagePlan plan, TalkTown town, SingersThing brings)
    {
        Vector2 Hut(int k) => plan.huts[k].DoorOut;
        Vector2 Spot(string building, Vector2 otherwise) => town.spots.Find(s => s.building == building)?.at ?? otherwise;
        var fire = plan.site.middle;
        return brings switch
        {
            SingersThing.Hens => (Hut(HomeVillageData.Kept), Posture.Stand, new[] { "sweeping", "hands on the hips", "listening" }),
            SingersThing.Seedlings => (Spot(TalkTowns.TaroGround, Hut(HomeVillageData.Kept)), Posture.Squat, new[] { "digging", "rubbing the hands", "hands on the knees" }),
            SingersThing.Bell => (plan.Piece(HomePieceKind.Landing).at, Posture.Stand, new[] { "hands on the hips", "listening", "pointing the way" }),
            SingersThing.Moulds => (Spot("canoe yard", Hut(HomeVillageData.Boatwright)), Posture.Stand, new[] { "scraping a hull", "hands on the hips", "hammering" }),
            SingersThing.Bees => (plan.site.At(HomeVillageWorks.Tree.x, HomeVillageWorks.Tree.y), Posture.Stand, new[] { "listening", "shading the eyes", "picking fruit" }),
            SingersThing.Salt => (Hut(HomeVillageData.ReefFamily), Posture.Squat, new[] { "turning fish", "rubbing the hands", "hands on the knees" }),
            SingersThing.Reed => (Spot(TalkTowns.TheLoom, fire), Posture.Floor, new[] { "twisting cord", "plaiting a basket", "hands in the lap" }),
            SingersThing.Net => (Spot(TalkTowns.ANetRack, Hut(HomeVillageData.FisherPair)), Posture.Floor, new[] { "twisting cord", "hands on the knees", "leaning back" }),
            _ => (Hut(HomeVillageData.Elders), Posture.Squat, new[] { "rubbing the hands", "hands on the knees" }),
        };
    }

    public static bool InTheSailHouse(HomeVillagePlan plan, Vector2 p, float r)
    {
        var off = plan.site.Local(p) - plan.site.Local(plan.Piece(HomePieceKind.Loom).at);
        return Mathf.Abs(off.x) < HomeVillageKit.SailsWide * 0.5f + r && Mathf.Abs(off.y) < HomeVillageKit.SailsDeep * 0.5f + r;
    }

    static bool Free(HomeVillagePlan plan, Vector2 p, float r, List<(Vector2 at, float round)> taken, bool byTheFire = false, bool atTheLoom = false)
    {
        if (!atTheLoom && InTheSailHouse(plan, p, r)) return false;
        foreach (var h in plan.huts)
            if (h.Outside(p) < r + 0.35f || (h.DoorOut - p).magnitude < r + 0.6f) return false;
        foreach (var x in plan.pieces)
            if (x.kind != HomePieceKind.Dock && x.kind != HomePieceKind.Shelter && x.Outside(p) < (byTheFire ? 0.3f : r)) return false;
        foreach (var x in plan.shore)
            if (x.Outside(p) < r) return false;
        foreach (var x in plan.things)
            if (!x.inside && !x.under && (x.at - p).magnitude < Mathf.Max(x.half.x, x.half.y) + r * 0.7f) return false;
        foreach (var w in plan.ways)
            if (w.Distance(p) < w.wide * 0.5f + (byTheFire ? 0.2f : r * 0.6f)) return false;
        foreach (var (drawn, round) in made)
            if ((drawn == HomeVillageWorks.OldBench ? HomeLived.Bench(plan) : drawn) is var at && (plan.site.At(at.x, at.y) - p).magnitude < round + r) return false;
        foreach (var h in HomePosts.All)
            if (!h.ring && (HomePosts.At(plan, h) - p).magnitude < (byTheFire ? SitsApart : r + 0.4f)) return false;
        foreach (var (at, round) in taken)
            if ((at - p).magnitude < round + r) return false;
        if (byTheFire && Mathf.Abs((p - plan.site.middle).magnitude - HomePosts.RingRadius) < 0.6f) return false;
        float ground = plan.Ground(p);
        if (ground < DryOver) return false;
        for (int k = 0; k < 8; k++)
            if (Mathf.Abs(plan.Ground(p + HomeVillageSite.Compass(k * 45f) * r) - ground) > Level * Mathf.Max(0.6f, r)) return false;
        return true;
    }

    public static bool WayIsClear(HomeVillagePlan plan, IReadOnlyList<Vector2> way, float pad = 0.1f, int but = -1)
    {
        for (int i = 1; i < way.Count; i++)
        {
            int parts = Mathf.CeilToInt((way[i] - way[i - 1]).magnitude / 0.25f);
            for (int k = 0; k <= parts; k++)
            {
                var p = Vector2.Lerp(way[i - 1], way[i], k / (float)Mathf.Max(1, parts));
                foreach (var h in plan.huts)
                    if (h.index != but && h.form != HomeForm.Shed && h.Outside(p) < pad) return false;
            }
        }
        return true;
    }

    static Vector2? Find(Vector2 near, float from, System.Func<Vector2, bool> good)
    {
        for (float r = from; r <= Reaches; r += 0.5f)
            for (int k = 0; k < 24; k++)
            {
                var p = near + HomeVillageSite.Compass(k * 15f + r * 40f) * r;
                if (good(p)) return p;
            }
        return null;
    }

    static float Toward(Vector2 from, Vector2 to) => Mathf.Atan2(to.x - from.x, to.y - from.y) * Mathf.Rad2Deg;

    public static List<GuestPlace> Places(HomeVillageAlive home, IReadOnlyList<string> kinds)
    {
        var plan = home.plan;
        var town = home.Folk.town;
        var routes = home.Folk.routes;
        var fire = plan.site.middle;
        var taken = new List<(Vector2, float)>();
        var all = new List<GuestPlace>();
        var full = new Dictionary<int, int>();
        foreach (string kind in kinds)
        {
            var (near, posture, acts) = Work(plan, town, Singers.Of(kind).brings);
            var g = new GuestPlace { kind = kind, brings = Singers.Of(kind).brings, posture = posture, acts = acts };
            g.fire = Find(fire, 2.4f, p => Free(plan, p, 0.4f, taken, true)) ?? fire + plan.site.toSea * 5.4f;
            taken.Add((g.fire, SitsApart * 0.5f));
            g.fireTurn = Toward(g.fire, fire);
            g.hut = HutFor(plan, near, full, h => WayIsClear(plan, routes.Walk(g.fire, h.DoorOut, true), 0f));
            full[g.hut] = full.TryGetValue(g.hut, out int n) ? n + 1 : 1;
            g.door = plan.huts[g.hut].DoorOut;
            bool Reached(Vector2 p) => WayIsClear(plan, routes.Walk(g.fire, p, true), 0f) && WayIsClear(plan, routes.Walk(p, g.fire, true), 0f) && WayIsClear(plan, routes.Walk(g.door, p, true), 0f);
            bool weaves = g.brings == SingersThing.Reed;
            g.work = Find(near, 1f, p => Free(plan, p, Clear, taken, false, weaves) && Reached(p)) ?? near;
            taken.Add((g.work, Clear));
            g.thing = Find(g.work, Beside, p => (p - g.work).magnitude < Beside + 1.2f && Free(plan, p, ThingClear * 0.8f, taken, false, weaves)) ?? g.work + (near - g.work).normalized * Beside;
            taken.Add((g.thing, ThingClear));
            g.workTurn = Toward(g.work, g.thing);
            g.thingTurn = Toward(g.thing, g.work);
            all.Add(g);
        }
        return all;
    }

    static int HutFor(HomeVillagePlan plan, Vector2 near, Dictionary<int, int> full, System.Func<HomeHut, bool> reached)
    {
        int best = HomeVillageData.Kept;
        float least = float.PositiveInfinity;
        foreach (var h in plan.huts)
        {
            if (h.form == HomeForm.Shed || full.TryGetValue(h.index, out int n) && n >= MostInAHut || !reached(h)) continue;
            float room = h.wide * h.deep * (h.Round ? 0.785f : 1f) / (h.household.Mats + (full.TryGetValue(h.index, out int g) ? g : 0) + 1);
            float cost = (h.DoorOut - near).magnitude - 14f * Mathf.Min(room, 4f);
            if (cost >= least) continue;
            least = cost;
            best = h.index;
        }
        return best;
    }

    public static string PlaceOf(GuestPlace g) => "guest " + g.kind;

    static LivePost Post(HomeVillagePlan plan, Vector2 at, float turn, Posture posture, string place, string circle, float steady, params string[] acts) =>
        new() { at = new Vector3(at.x, HomeVillageAlive.Ground(plan, at), at.y), heading = HomeVillageSite.Compass(turn), posture = posture, place = place, circle = circle, steady = steady, acts = acts, speaks = true };

    static void InFog(DaySky sky, System.Func<float, float> seconds, List<(float from, LivePost post, Vector2 at)> places, LivePost work, GuestPlace g)
    {
        for (int h = (int)FogFrom; h < (int)FogTo; h++)
        {
            if (sky.signs[h] != TalkSign.Fog) continue;
            float from = seconds(h), to = seconds(h + 1);
            var after = places.FindLast(p => p.from <= to);
            places.RemoveAll(p => p.from >= from && p.from <= to);
            places.Add((from, work, g.work));
            if (after.post != null) places.Add((to, after.post, after.at));
        }
        places.Sort((a, b) => a.from.CompareTo(b.from));
        for (int k = places.Count - 1; k > 0; k--)
            if (places[k].post == places[k - 1].post) places.RemoveAt(k);
    }

    public static LivePost ByTheFire(HomeVillagePlan plan, GuestPlace g) => Post(plan, g.fire, g.fireTurn, Posture.Floor, "fire", "guests", 0f, "hands in the lap", "hands on the knees");

    public static void Stays(HomeVillageAlive home, GuestPlace g, LivePerson one, DaySky sky, float cameAt = float.NegativeInfinity, Vector2? cameFrom = null)
    {
        var plan = home.plan;
        var routes = home.Folk.routes;
        float S(float hour) => home.SecondsAt(hour);
        var work = Post(plan, g.work, g.workTurn, g.posture, PlaceOf(g), null, 0.6f, g.acts);
        var fire = Post(plan, g.fire, g.fireTurn, Posture.Floor, "fire", "guests", 0f, "hands in the lap", "hands on the knees", "leaning back", "eating");
        var places = new List<(float from, LivePost post, Vector2 at)> { (S(WorksFrom), work, g.work), (S(NoonFrom), fire, g.fire), (S(NoonTo), work, g.work), (S(FireFrom), fire, g.fire) };
        if (sky != null && g.brings == SingersThing.Bell) InFog(sky, S, places, work, g);
        one.stays.Clear();
        var at = g.door;
        float free = S(Rises);
        if (cameFrom is { } shore)
        {
            at = shore;
            free = cameAt;
            float hour = home.HourAt(cameAt);
            bool toTheFire = hour is > StaysByTheFireFrom or < Rises or >= NoonFrom and < NoonTo;
            places.RemoveAll(p => p.from <= cameAt || toTheFire && hour > StaysByTheFireFrom);
            places.Insert(0, toTheFire ? (cameAt, fire, g.fire) : (cameAt, work, g.work));
        }
        float sleeps = S(FireTo);
        for (int k = 0; k < places.Count; k++)
        {
            var (from, post, to) = places[k];
            var way = routes.Walk(at, to, true);
            float takes = HomeVillageAlive.Way(plan, way, 0f, Ambles).to, earliest = one.stays.Count > 0 ? one.stays[one.stays.Count - 1].from + 1f : free;
            var walk = HomeVillageAlive.Way(plan, way, Mathf.Max(earliest, from - takes), Ambles);
            if (one.stays.Count > 0) one.stays[one.stays.Count - 1].to = walk.from;
            one.stays.Add(walk);
            float until = k + 1 < places.Count ? places[k + 1].from : Mathf.Max(sleeps, walk.to + 60f);
            one.stays.Add(new LiveStay { from = walk.to, to = Mathf.Max(until, walk.to + 1f), post = post });
            at = to;
            free = one.stays[one.stays.Count - 1].to;
        }
        one.stays.Add(HomeVillageAlive.Way(plan, routes.Walk(at, g.door, true), free, Ambles));
        if (sky != null) HomeVillageAlive.Rained(plan, home.crowd, one, g.door, sky, home.secondsAnHour);
    }
}

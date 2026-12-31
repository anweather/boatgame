// The people and animals of one world's made islands and great cities looked at over a whole day by plain sums, as VillageOverADay looks at home's: at every half hour who stands in a wall, in the sea or off the ground, and who walks through a house; a city's people at the hours they are out.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class PlacesOverADay
{
    const int Day = 3;
    const float InAWall = 0.1f, ThroughAWall = -0.15f, Dry = 0.05f, OffTheGround = 0.45f, ADoorway = 1.1f, Every = 0.3f, BesideTheWater = 1.2f, ALook = 0.1f, BoatComes = 11f, BoatOff = 280f;

    static readonly float hour = (float)(PeopleSettings.Default.daySeconds / 24.0);

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    public static (List<DayFault> faults, int looked) Islands(int seed, int most, long? one = null)
    {
        var found = new List<DayFault>();
        int looked = 0;
        var world = AsAPlayerStarts.Tell(new IslandWorld());
        var placed = IslandLayout.All(seed, world.HandMade(seed));
        var sites = WorldSites.Make(seed, placed);
        var home = world.Home(seed).centre;
        var source = MadeIslands.Use(world);
        foreach (var kind in placed.Where(p => !sites.cityKeys.Contains(p.key)).Where(p => one == null ? Only == null || Only.Contains(p.key.ToString()) : p.key == one).GroupBy(p => p.recipe.biome.id).OrderBy(g => g.Key))
        {
            int here = 0;
            foreach (var p in kind.OrderBy(o => World.Distance(o.centre, home)).Take(most * 3))
            {
                if (here == most) break;
                source.Only = p.key;
                var plans = new List<IslandPlan>();
                source.In(seed, p.i, p.j, plans);
                if (plans.Count != 1 || plans[0].laid is not HomesLand land || land.places.Count == 0) continue;
                here++;
                foreach (var laid in land.places)
                {
                    looked++;
                    Place(found, $"{kind.Key} {p.key}, {laid.home.Said}", laid, plans[0].centre + land.corner);
                }
            }
        }
        return (found, looked);
    }

    static readonly HashSet<string> Only = Environment.GetEnvironmentVariable("ISLES") is { } some ? new HashSet<string>(some.Split(',')) : null;

    static void Place(List<DayFault> found, string what, HomesLaid laid, Vector2 at)
    {
        var said = new HashSet<(string, string)>();
        void Bad(string kind, string who, string how)
        {
            if (said.Add((kind, who))) found.Add(new DayFault(kind, $"{what}: {who}", how));
        }
        var alive = new HomesAlive(laid, at, StartedWorld.rows, StartedWorld.frames, hour, null, Day);
        alive.NightLaid();
        foreach (var one in alive.life.people)
        {
            for (int half = 0; half < 48; half++)
            {
                float t = half * 0.5f * hour;
                var n = alive.life.Now(one, t);
                if (!n.seen || n.walks || n.stay.Walks || n.stay.post.abed) continue;
                var here = Flat(n.at);
                string where = FormattableString.Invariant($"{n.stay.post.place} at {half * 0.5f:0.0} h, {here - at}");
                float ground = alive.High(here);
                if (n.at.y < Dry) Bad("somebody in the sea", one.name, where);
                if (Mathf.Abs(n.at.y - ground) > OffTheGround) Bad("somebody off the ground", one.name, $"{n.at.y - ground:0.0} m, {where}");
                if (!n.stay.post.roofed && laid.houses.Find(h => h.Outside(here - at) < InAWall) is { } house) Bad("somebody in a wall", one.name, $"{house.lot.called}, {where}");
            }
            foreach (var s in one.stays)
                if (s.Walks) Walks(alive, laid, at, one, s, Bad);
        }
        if (alive.Boat(BoatComes * hour, BoatOff))
            foreach (int who in alive.greeters)
                foreach (var s in alive.life.people[who].stays)
                    if (s.Walks) Walks(alive, laid, at, alive.life.people[who], s, Bad);
        var beasts = new FarmBeasts(laid, at, Day, hour);
        for (int k = 0; k < beasts.all.Count; k++) Treads(beasts, k, at, Bad);
    }

    static void Walks(HomesAlive alive, HomesLaid laid, Vector2 at, LivePerson one, LiveStay s, Action<string, string, string> bad)
    {
        Faces(alive, laid, at, one, s, bad);
        for (int i = 1; i < s.path.Length; i++)
        {
            Vector3 a = s.path[i - 1], b = s.path[i];
            int parts = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / Every));
            for (int k = 0; k <= parts; k++)
            {
                var p = Vector3.Lerp(a, b, k / (float)parts);
                var here = Flat(p);
                string where = FormattableString.Invariant($"{s.going} from {s.from / hour:0.0} h, {here - at}");
                if (p.y < Dry) bad("a way through the sea", one.name, where);
                var house = laid.houses.Find(h => h.Outside(here - at) < ThroughAWall);
                if (house != null && one.index < alive.life.people.Count && (alive.DoorOf(one.index) - here).magnitude > ADoorway && !Within(s, house, at)) bad("a way through a house", one.name, $"{house.lot.called}, {where}");
                if (house == null && Mathf.Abs(p.y - alive.High(here)) > OffTheGround && (alive.DoorOf(one.index) - here).magnitude > ADoorway * 2f) bad("a way off the ground", one.name, $"{p.y - alive.High(here):0.0} m, {where}");
            }
        }
    }

    static void Faces(HomesAlive alive, HomesLaid laid, Vector2 at, LivePerson one, LiveStay s, Action<string, string, string> bad)
    {
        var door = alive.DoorOf(one.index);
        for (int i = 1; i < s.path.Length; i++)
        {
            Vector2 a = Flat(s.path[i - 1]), b = Flat(s.path[i]);
            int parts = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / ALook));
            for (int k = 1; k <= parts; k++)
            {
                Vector2 p = Vector2.Lerp(a, b, (k - 1f) / parts), q = Vector2.Lerp(a, b, k / (float)parts);
                float rise = alive.High(q) - alive.High(p);
                if (Mathf.Abs(rise) > OffTheGround && (door - q).magnitude > ADoorway * 2f) bad("a way over a bank's face", one.name, FormattableString.Invariant($"{rise:0.0} m, {s.going} from {s.from / hour:0.0} h, {q - at}"));
            }
        }
    }

    static bool Within(LiveStay s, HomesHouse house, Vector2 at) => house.Outside(Flat(s.path[0]) - at) < 0f || house.Outside(Flat(s.path[^1]) - at) < 0f;

    static void Treads(FarmBeasts beasts, int k, Vector2 at, Action<string, string, string> bad)
    {
        var b = beasts.all[k];
        string name = $"{b.kind} {k}";
        foreach (var s in b.day.stays)
            foreach (var p in s.path)
            {
                var here = Flat(p);
                string where = FormattableString.Invariant($"from {s.from / hour:0.0} h, {here - at}");
                if (p.y < Dry) bad("an animal in the sea", name, where);
                if (Mathf.Abs(p.y - beasts.big.height(here)) > 0.6f && !s.leaps && !s.perched) bad("an animal off the ground", name, where);
                if (!beasts.big.Free(here) && (beasts.big.Nearest(here) - here).magnitude > 0.3f) bad("an animal where nobody can stand", name, where);
            }
    }

    public static List<(string city, int people, int seen, int walls, int sea, int stood, List<string> some)> Cities(int seed, HashSet<string> seen)
    {
        var all = new List<(string, int, int, int, int, int, List<string>)>();
        var world = AsAPlayerStarts.Tell(new IslandWorld());
        var placed = IslandLayout.All(seed, world.HandMade(seed));
        var sites = WorldSites.Make(seed, placed);
        foreach (int key in sites.cityKeys)
        {
            if (!seen.Add(sites.ThemeOf(key).id)) continue;
            var p = placed.Find(o => o.key == key);
            all.Add(City(seed, key, $"{sites.ThemeOf(key).id} {sites.NameOf(key)}", IslandsKept.Settled(seed, p.key, p.recipe, sites.GrantOf(p), sites.OrderOf(p))));
        }
        return all;
    }

    static (string, int, int, int, int, int, List<string>) City(int seed, int key, string name, (IslandShape shape, IslandSites sites) laid)
    {
        var (shape, plan) = (laid.shape, laid.sites.city);
        var town = TalkTowns.From(seed, key, plan);
        TalkTowns.Land(town, shape);
        var crowd = new CityCrowd(new Folk(town));
        crowd.Day(Day);
        int seen = 0;
        var some = new List<string>();
        var bad = new Dictionary<string, HashSet<int>> { ["wall"] = new(), ["sea"] = new(), ["stood"] = new() };
        bool OverWater(Vector2 at) => shape.Height(at, out _, out bool lake) is var h && (h < Dry || lake);
        bool OnBoards(Vector2 at) => town.ground.boards?.Invoke(at) == true || town.ground.decks.Exists(d => (d.at - at).magnitude < d.radius) || plan.streets.Exists(s => OnStreet(s, at)) || (CityPaving.QuayLine(plan) is var (from, to) && HomeWay.Segment(at, from, to) < CityPaving.QuayWide * 0.5f + BesideTheWater);
        for (int half = 0; half < 48; half++)
            foreach (var f in crowd.Everyone(Day, half * 0.5f))
            {
                if (!f.Shown) continue;
                seen++;
                var wall = town.ground.buildings.Find(b => b.Holds(f.at, -0.1f));
                bool wet = OverWater(f.at) && !OnBoards(f.at);
                if (wall != null && bad["wall"].Add(f.who.index) || wet && bad["sea"].Add(f.who.index))
                    if (some.Count < 6) some.Add(FormattableString.Invariant($"{f.who.name} {f.pose} {(wall != null ? "in the " + wall.what : "in the water")} at {half * 0.5f:0.0} h, {f.at - plan.market}"));
                if (!f.pose.ToString().StartsWith("Walk") && (wall != null || wet)) bad["stood"].Add(f.who.index);
            }
        return (name, crowd.folk.people.Count, seen, bad["wall"].Count, bad["sea"].Count, bad["stood"].Count, some);
    }

    static bool OnStreet(CityStreet s, Vector2 at)
    {
        for (int k = 1; k < s.way.points.Count; k++)
            if (HomeWay.Segment(at, new Vector2(s.way.points[k - 1].x, s.way.points[k - 1].z), new Vector2(s.way.points[k].x, s.way.points[k].z)) < s.way.halfWidth + 0.5f) return true;
        return false;
    }
}

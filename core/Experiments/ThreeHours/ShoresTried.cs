// `three-hours ashore <folder> <world> [isles]`: whoever sails along set down at every landing a raft can come to in a world (docs/work/reviews/somebody-comes-along-third): the isles nearest home and the nearest of every kind of land, each made as the game makes it with its rocks and its trees, the raft run in from the open sea at each landing and at every 20 degrees besides, and where they then step ashore by the first rule (Landing) and by the search (StepsAshore): in a rock, in the water, on what nobody can stand on, or well; how many stay aboard and why.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class ShoresTried
{
    const float Draws = 0.42f, Tall = 1.62f;

    public sealed class Isle
    {
        public string land;
        public IslandPlan plan;
        public RaisedIsland raised;
        public RoomAshore room;

        public LiveVillage village;

        public float High(Vector2 p) => village?.High(p) ?? plan.Standing(p);

        public float Room(Vector2 p) => village != null && village.Walled(p) ? -1f : room.At(p);
    }

    static string Walls()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
            if (Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", WallSets.FolderName) is var at && Directory.Exists(at)) return at;
        throw new DirectoryNotFoundException(WallSets.FolderName);
    }

    public static void Begins()
    {
        IslandWorld.Use(new IslandWorld());
        IslandPlantsSwitch.On = BrokenCliffsStep.On = true;
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Walls();
    }

    public static Isle Made(int seed, KnownIsles.Isle isle)
    {
        var source = MadeIslands.Use(IslandWorld.Current);
        source.Only = isle.placed.key;
        var found = new List<IslandPlan>();
        source.In(seed, isle.placed.i, isle.placed.j, found);
        var raised = new RaisedIsland(found[0], seed);
        foreach (var step in RaisingStep.ByMake)
            if (step is GroundStep or BrokenCliffsStep or PalmsStep or FlaxStep or RocksStep or IslandPlantsStep) step.Make(raised);
        return new Isle { land = isle.biome, plan = found[0], raised = raised, room = new RoomAshore(raised) };
    }

    public static IEnumerable<float> Landings(Isle isle) => IslandCheck.Landings(p => isle.High(isle.plan.centre + p), p => MadeGround.GroundOf(isle.plan.made.GroundAt(p)), isle.plan.half * 1.3f).Select(l => l.bearing);

    static Vector2 Compass(float a) => new(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));

    public static Vector2? RunIn(Isle isle, float bearing)
    {
        var way = Compass(bearing);
        for (float d = isle.plan.half * 1.45f; d > 5f; d -= 0.5f)
        {
            var at = isle.plan.centre + way * d;
            for (int k = -2; k <= 2; k++)
                if (isle.High(at - way * 2f + new Vector2(way.y, -way.x) * (k * 0.6f)) > -Draws) return at + way * 0.5f;
        }
        return null;
    }

    public static Vector2? RunOut(Isle isle, float bearing)
    {
        var way = Compass(bearing);
        float shore = isle.plan.half * 1.45f;
        while (shore > 5f && isle.High(isle.plan.centre + way * shore) < 0f) shore -= 1f;
        for (float d = shore; d < isle.plan.half * 1.45f; d += 0.5f)
        {
            var at = isle.plan.centre + way * d;
            bool floats = isle.High(at) < -Draws && isle.room.At(at) > 1.4f;
            for (int k = -2; k <= 2 && floats; k++)
                for (int along = 0; along <= 3; along++) floats &= isle.High(at + way * (along * 2f - 1f) + new Vector2(way.y, -way.x) * (k * 0.6f)) < -Draws;
            if (floats && Enumerable.Range(1, 8).All(k => isle.High(at + way * k) < -Draws)) return at;
        }
        return null;
    }

    public static StepsAshore Search(Isle isle, Vector2 at, Vector2 heading, float sea = 0f)
    {
        var steps = new StepsAshore(isle.High, isle.Room, sea, Tall, at);
        steps.Find(heading, PassengerSeats.HalfWide, PassengerSeats.HalfLong, PassengerAlive.RaftHigh, (isle.plan.centre - at).normalized);
        return steps;
    }

    public static string Faults(Isle isle, Vector2 p, float sea = 0f)
    {
        float high = isle.High(p), x = isle.High(p + Vector2.right * 0.4f) - isle.High(p - Vector2.right * 0.4f), z = isle.High(p + Vector2.up * 0.4f) - isle.High(p - Vector2.up * 0.4f), slope = new Vector2(x, z).magnitude / 0.8f;
        return isle.room.At(p) < 0.25f ? "in a rock or a trunk" : high < sea + 0.1f ? "in the water" : slope > 0.75f ? "on a slope nobody stands on" : null;
    }

    static string WayFaults(Isle isle, ShoreWay way)
    {
        for (int i = 2; i < way.points.Count; i++)
            for (int k = 0; k <= 10; k++)
                if (isle.room.At(Vector2.Lerp(way.points[i - 1].at, way.points[i].at, k / 10f)) < 0.15f) return "through a rock or a trunk";
        return null;
    }

    public static void Villages(int seed)
    {
        Begins();
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        NearIsleHanded.HandInLaid(IslandWorld.Current);
        var walk = new Walk(seed, 2, false, false, true);
        var (home, near) = walk.BothVillages();
        foreach (var (name, village, plan, asks, theirs, toSea) in new[]
        {
            ("home", (LiveVillage)home, IslandPlan.Home(seed), PassengerPlaces.AsksAt(PassengerShores.Home, home.plan, null, default), PassengersKept.MeetsThem(0, PassengerShores.Home), home.plan.site.toSea),
            ("near", near, IslandPlan.NearIsle(seed), PassengerPlaces.AsksAt(PassengerShores.Near, null, near.Plan, near.Isle), PassengersKept.MeetsThem(1, PassengerShores.Near), near.Plan.site.toSea),
        })
        {
            var raised = new RaisedIsland(plan, seed);
            foreach (var step in RaisingStep.ByMake)
                if (step is GroundStep or BrokenCliffsStep or PalmsStep or FlaxStep or RocksStep or IslandPlantsStep) step.Make(raised);
            var isle = new Isle { land = name, plan = plan, raised = raised, room = new RoomAshore(raised), village = village };
            var counts = new Dictionary<string, int>();
            var ask = new Vector2(asks.x, asks.z);
            var tried = Enumerable.Range(0, 120).Select(k => k * 3f).Select(b => (what: $"{b:0}", at: RunOut(isle, b), heading: -Compass(b))).Where(t => t.at is { } p && (p - ask).magnitude < SameLand).ToList();
            var side = new Vector2(toSea.y, -toSea.x);
            if (name == "home")
                foreach (float s in new[] { -1f, 1f })
                    foreach (float along in new[] { -1f, 2f, 5f })
                        tried.Add(($"the dock {s:0} {along:0}", ask + side * (s * (1.2f + 1.45f) - PassengerPlaces.ToTheSide * 1f) - toSea * along, toSea));
            foreach (var (what, at, heading) in tried)
            {
                var steps = Search(isle, at.Value, heading);
                var back = new StepsAshore(isle.High, isle.Room, 0f, Tall, at.Value);
                bool comes = back.Find(heading, PassengerSeats.HalfWide, PassengerSeats.HalfLong, PassengerAlive.RaftHigh, -toSea, ask);
                string how = steps.Up == null ? $"stays aboard: {steps.Why}" : Faults(isle, steps.Up.To) ?? WayFaults(isle, steps.Up) ?? "well";
                var d = village.DoorOf(theirs);
                if (how == "well") how = Walks(village, steps.Up.To, d) ?? how;
                counts[how] = counts.GetValueOrDefault(how) + 1;
                if (!comes && (at.Value - ask).magnitude < 60f) counts["whoever asks cannot get to her"] = counts.GetValueOrDefault("whoever asks cannot get to her") + 1;
                if (how != "well" && counts[how] < 4 || what.StartsWith("the dock")) Console.WriteLine($"  {name} {what}: {how}, {(comes ? $"and {back.Up.Lasts(1.1f):0} s to her" : $"cannot get to her: {back.Why}")}, {(at.Value - ask).magnitude:0} m from where one asks, {string.Join(" ", steps.Up?.points.Select(p => p.how.ToString()) ?? Array.Empty<string>())}");
            }
            Console.WriteLine($"VILLAGE {seed} {name} {tried.Count} places: {string.Join(", ", counts.OrderBy(c => c.Key).Select(l => $"{l.Key} {l.Value}"))}");
        }
    }

    const float SameLand = 450f;

    static StepsAshore OffTheShip(Isle isle, Vector2 at, Vector2 heading, Vector2 ask, Vector2 inland, float tall, bool toHer)
    {
        var g = new PassengerScene { railed = true, raft = new ShipNow { there = true, at = new Vector3(at.x, -ShipPlan.Waterline, at.y), turn = Quaternion.LookRotation(new Vector3(heading.x, 0f, heading.y), Vector3.up) } };
        foreach (float side in new[] { -1f, 1f })
        {
            var seat = Array.Find(PassengerSeats.OnTheShip, p => p.x * side > 0f);
            var steps = PassengerWays.Searched(isle.High, isle.Room, 0f, tall, g, seat, inland, toHer ? ask : null);
            if (steps.Up != null || side > 0f) return steps;
        }
        return null;
    }

    public static void Ships(int seed)
    {
        foreach (var (name, isle, plan, asks, toSea) in BothMade(seed))
        {
            var ask = new Vector2(asks.x, asks.z);
            var lies = new List<(string what, Vector2 at, Vector2 heading)>();
            int shore = name == "home" ? PassengerShores.Home : PassengerShores.Near;
            var own = CanoeFinds.Canoe(plan, shore);
            var beach = CanoeFinds.On(plan, shore, shore == PassengerShores.Near ? isle.plan.centre : Vector2.zero, isle.High, isle.Room, 0f);
            Console.WriteLine($"CANOE {seed} {name} home over the water: {(CanoeFinds.OverTheWater(beach, own, shore, 0, 60f) is { } far_ ? $"{far_.Sand:0} m of sand, {far_.Reaches:0} s till she is out of sight" : "NO WAY")}");
            if (name == "home")
            {
                var site = plan.site;
                var m = OwnRaftPlan.ShipMooring(site.dockFrom, site.toSea, site.dockLength, ShipPlan.Length, ShipPlan.Breadth, ShipPlan.Draft, isle.High, 0f);
                lies.Add(("at her mooring", m.at, m.facing));
            }
            for (int a = -75; a <= 75; a += 15)
            {
                var way = (Vector2)(Quaternion.Euler(0f, 0f, a) * toSea);
                for (float d = 8f; d < 260f; d += 2f)
                    if (OwnRaftPlan.DeepAlongside(ask + way * d, new Vector2(way.y, -way.x), way, ShipPlan.Length, ShipPlan.Breadth, isle.High, -OwnRaftPlan.ShipDeep(ShipPlan.Draft)))
                    {
                        lies.Add(($"off the shore at {a}", ask + way * d, new Vector2(way.y, -way.x)));
                        break;
                    }
            }
            foreach (var (what, at, heading) in lies)
            {
                float far = (at - ask).magnitude;
                var off = OffTheShip(isle, at, heading, ask, -toSea, Tall, false);
                var back = OffTheShip(isle, at, heading, ask, -toSea, Tall, true);
                Console.WriteLine($"SHIP {seed} {name} {what}: {far:0} m from where one asks, {(far < PassengerPlaces.ShipWithin ? "lies there" : "TOO FAR to be there")}; ashore {(off.Up == null ? $"no: {off.Why}" : $"{off.Up.Lasts(1.1f):0} s {string.Join(" ", off.Up.points.Select(p => p.how).Distinct())}")}; aboard {(back.Up == null ? $"no: {back.Why}" : $"{back.Up.Lasts(1.1f):0} s")}; by the canoe {(CanoeFinds.ToTheShip(beach, own, shore, 0, 60f, new ShipNow { there = true, at = new Vector3(at.x, -ShipPlan.Waterline, at.y), turn = Quaternion.LookRotation(new Vector3(heading.x, 0f, heading.y), Vector3.up) }) is { } c ? $"{c.Reaches:0} s" : "NO WAY")}");
            }
        }
    }

    public static void ShipsAtIsles(int seed, int nearest)
    {
        Begins();
        var isles = new KnownIsles(seed, PaceSettings.Default);
        var home = IslandPlan.Home(seed).centre;
        var byFar = isles.isles.Where(i => i.placed != null).OrderBy(i => World.Distance(home, i.centre)).ToList();
        var counts = new Dictionary<string, int>();
        foreach (var known in byFar.Take(nearest).Concat(byFar.GroupBy(i => i.biome).Select(g => g.First()).Where(i => World.Distance(home, i.centre) < 60000f)).Distinct())
        {
            var isle = Made(seed, known);
            string line = "";
            foreach (float bearing in Landings(isle))
            {
                var way = Compass(bearing);
                float shore = isle.plan.half * 1.45f;
                while (shore > 5f && isle.High(isle.plan.centre + way * shore) < 0f) shore -= 1f;
                float d = shore + 6f;
                while (d < shore + 400f && !OwnRaftPlan.DeepAlongside(isle.plan.centre + way * d, new Vector2(way.y, -way.x), way, ShipPlan.Length, ShipPlan.Breadth, isle.High, -(ShipPlan.Draft + OwnRaftPlan.ShipUnderKeel))) d += 2f;
                var steps = OffTheShip(isle, isle.plan.centre + way * d, new Vector2(way.y, -way.x), default, -way, Tall, false);
                string how = steps.Up != null ? "ashore" : steps.Why.ToString();
                counts[how] = counts.GetValueOrDefault(how) + 1;
                line += $" {d - shore:0} m {how};";
            }
            Console.WriteLine($"SHIPISLE {seed} {known.biome}:{line}");
        }
        Console.WriteLine($"SHIPISLES {seed}: {string.Join(", ", counts.Select(c => $"{c.Key} {c.Value}"))}");
    }

    public static void Canoes(int seed)
    {
        foreach (var (name, isle, plan, asks, toSea) in BothMade(seed))
        {
            var off = name == "near" ? isle.plan.centre : Vector2.zero;
            foreach (var s in plan.shore) Console.WriteLine($"{seed} {name} {s.kind} '{s.name}' hut {s.hut} at {(s.at + off - new Vector2(asks.x, asks.z)).magnitude:0} m, ground {isle.High(s.at + off):0.0}, turn {s.turn:0} long {s.lng:0.0} up {s.upturned} side {Vector2.Dot(s.at + off - new Vector2(asks.x, asks.z), new Vector2(toSea.y, -toSea.x)):0} sea {Vector2.Dot(s.at + off - new Vector2(asks.x, asks.z), toSea):0}");
        }
    }

    static IEnumerable<(string name, Isle isle, HomeVillagePlan plan, Vector3 asks, Vector2 toSea)> BothMade(int seed)
    {
        Begins();
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        NearIsleHanded.HandInLaid(IslandWorld.Current);
        var (home, near) = new Walk(seed, 2, false, false, true).BothVillages();
        foreach (var (name, village, land, plan, asks) in new[]
        {
            ("home", (LiveVillage)home, IslandPlan.Home(seed), home.plan, PassengerPlaces.AsksAt(PassengerShores.Home, home.plan, null, default)),
            ("near", near, IslandPlan.NearIsle(seed), near.Plan, PassengerPlaces.AsksAt(PassengerShores.Near, null, near.Plan, near.Isle)),
        })
        {
            var raised = new RaisedIsland(land, seed);
            foreach (var step in RaisingStep.ByMake)
                if (step is GroundStep or BrokenCliffsStep or PalmsStep or FlaxStep or RocksStep or IslandPlantsStep) step.Make(raised);
            yield return (name, new Isle { land = name, plan = land, raised = raised, room = new RoomAshore(raised), village = village }, plan, asks, plan.site.toSea);
        }
    }

    static string Walks(LiveVillage village, Vector2 from, Vector2 to)
    {
        var way = PassengerAlive.WayUp(village, new Vector3(from.x, village.High(from), from.y), new Vector3(to.x, village.High(to), to.y));
        for (int i = 1; i < way.Length; i++)
        {
            float far = new Vector2(way[i].x - way[i - 1].x, way[i].z - way[i - 1].z).magnitude;
            for (int k = 0; k <= 8; k++)
            {
                var p = Vector3.Lerp(way[i - 1], way[i], k / 8f);
                if (village.High(new Vector2(p.x, p.z)) < -0.4f) return $"then through deep water";
            }
            if (far > 0.3f && Mathf.Abs(way[i].y - way[i - 1].y) > 0.9f * far + 0.5f) return "then up what nobody walks";
        }
        return null;
    }

    public static void Prints(int seed, int nearest)
    {
        Begins();
        var isles = new KnownIsles(seed, PaceSettings.Default);
        var home = IslandPlan.Home(seed).centre;
        var byFar = isles.isles.Where(i => i.placed != null).OrderBy(i => World.Distance(home, i.centre)).ToList();
        var which = byFar.Take(nearest).Concat(byFar.GroupBy(i => i.biome).Select(g => g.First()).Where(i => World.Distance(home, i.centre) < 60000f)).Distinct().ToList();
        var was = new Dictionary<string, int>();
        var now = new Dictionary<string, int>();
        void Counts(Dictionary<string, int> into, string what) => into[what] = into.GetValueOrDefault(what) + 1;
        foreach (var known in which)
        {
            var isle = Made(seed, known);
            var bearings = Enumerable.Range(0, 18).Select(k => k * 20f).Concat(Landings(isle)).ToList();
            var line = new Dictionary<string, int>();
            int tried = 0;
            foreach (float bearing in bearings)
            {
                bool landing = ++tried > 18;
                if ((tried % 2 == 0 ? RunIn(isle, bearing) : RunOut(isle, bearing)) is not { } at) continue;
                bool old = LandsAsBefore.Landing(isle.High, at, isle.plan.centre, WantKind.Fetch, out var lands, out var does);
                Counts(was, old ? Faults(isle, lands) ?? Faults(isle, does) ?? "well" : "stays aboard, and says nothing");
                var steps = Search(isle, at, -Compass(bearing));
                string how = steps.Up == null ? $"stays aboard: {steps.Why}" : Faults(isle, steps.Up.To) ?? WayFaults(isle, steps.Up) ?? steps.on.Select(w => WayFaults(isle, w)).FirstOrDefault(f => f != null) ?? steps.on.Select(w => Faults(isle, w.To)).FirstOrDefault(f => f != null) ?? "well";
                Counts(now, how);
                Counts(line, how);
                if (how != "well" && (landing || line[how] < 3)) Console.WriteLine($"  {(landing ? "LANDING" : "")} {bearing:0}: {how}; {string.Join(" ", Enumerable.Range(1, 16).Select(k => isle.High(at - Compass(bearing) * (k * 5f)).ToString("0.0")))}");
            }
            Console.WriteLine($"ISLE {seed} {known.biome} {World.Distance(home, known.centre) / 1000f:0.0} km, {isle.plan.half:0} m: {string.Join(", ", line.Select(l => $"{l.Key} {l.Value}"))}");
        }
        Console.WriteLine($"WORLD {seed} before: {string.Join(", ", was.OrderBy(w => w.Key).Select(l => $"{l.Key} {l.Value}"))}");
        Console.WriteLine($"WORLD {seed} after: {string.Join(", ", now.OrderBy(w => w.Key).Select(l => $"{l.Key} {l.Value}"))}");
    }
}

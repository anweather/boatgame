using System;
using System.Collections.Generic;
using UnityEngine;

// The village the island people raise on their new island (S09, D8): the same households as the starting village's (HomeVillageData: who, their trade, the size and make of their home) laid by the starting village's own maker (HomeVillage) from a layout found on the ground it is handed, which it knows only by its marks: the fire's place, the landing, and what is taken there already (the island's sites and its own footpaths). In order: the hearth on the levellest ground by the fire's mark; the way to the landing kept open; the board, the stall and the loom's shelter by the hearth; each home as near as may be to where it stood round the old fire, where the ground is level enough and its door need cross no wall, all over the storm's reach; then the shore: the camp, the canoe yard, the shed, the canoes and racks; and a place for each of the village's works, a way worn only to those that were paid for. The first homes are raised in haste and a little smaller than what was lost, the last a little bigger (Size). Then it is walked (Faults) and laid again without the place at fault. What finds no room is in leftOut.
public sealed class NewVillagePlan
{
    public HomeVillagePlan village;
    public NewCamp camp;
    public IReadOnlyList<HomeHutPlace> places;
    public int works, tries;
    public Vector2? seenFrom;
    public readonly List<string> leftOut = new(), faults = new();

    public SettlementPlan Settlement => NearVillage.Settlement(village, NewVillage.Key);
}

public static class NewVillage
{
    public const string Key = "new-village";
    public const float KeepWithin = NewHomeRules.VillageRound, HearthWithin = 24f, HearthRound = 9f, LowestHome = NewHomeRules.LowestGround, ShoreWithin = 78f, LandingClear = 4f, WayHalf = 1.4f;
    public const float HomesApart = 2.6f, RingRound = 7.4f, MostStep = 0.3f, MostCut = 0.5f, MostWall = 1.2f, SteepestWay = 0.7f;
    public const int MostTries = 60, Shed = HomeVillageData.Shed, Works = 6;
    public const float CampBanned = 4f, CampBannedCosts = 1000f;
    public const float ClimbsEasy = 0.35f, ClimbCosts = 12f;
    public const float Nearer = 0.8f;
    public const float QuayLong = 24f, QuayHalfWide = 2f, HeadlandFrom = 60f, HeadlandTo = 520f, HeadlandSea = 90f;
    public const float PathEvery = 4f;
    public const int HeadlandOpen = 3;

    static readonly HomePieceKind[] works = { HomePieceKind.Smokehouse, HomePieceKind.LoomHouse, HomePieceKind.SignalFire, HomePieceKind.Longhouse, HomePieceKind.ShipwrightsShed, HomePieceKind.Quay };
    static readonly float[] turns = { 0f, 25f, -25f, 50f, -50f, 75f, -75f, 100f, -100f };

    public const float First = 0.9f, Last = 1.06f;

    public static float Size(int hut)
    {
        var order = VillageRising.Order(HomeVillageData.Huts);
        return Mathf.Lerp(First, Last, order.IndexOf(hut) / (order.Count - 1f));
    }

    public static HomePieceKind WorkPiece(int work) => works[work];

    public static int WorkOf(HomePieceKind kind) => Array.IndexOf(works, kind);

    public static ISettlementGround Ground(NewHome home) => Ground(home.shape, home.worldSeed, home.landing.shore, home.ground.fire, home.sites);

    public static ISettlementGround Ground(IslandShape shape, int seed, Vector2 landing, Vector2 fire, IslandSites sites = null, Func<Vector2, float> taken = null)
    {
        var marks = new SiteMarks().Point(NearVillage.Fire, fire).Point(NearVillage.Landing, landing);
        float round = Mathf.Max(KeepWithin, HeadlandTo) + 30f;
        var bounds = new SettlementBounds(Vector2.Min(landing, fire) - Vector2.one * round, Vector2.Max(landing, fire) + Vector2.one * round);
        var paths = Paths(shape, bounds);
        marks.Field(SpotFinder.Taken, (x, z) =>
        {
            var p = new Vector2(x, z);
            float least = taken?.Invoke(p) ?? float.MaxValue;
            if (sites != null)
                foreach (var s in sites.sites)
                    if (s.type.work != SiteWork.Gorge) least = Mathf.Min(least, (s.at - p).magnitude - s.type.radius);
            foreach (var (a, b, half) in paths) least = Mathf.Min(least, HomeWay.Segment(p, a, b) - half);
            return least;
        });
        return new ShapedSettlementGround(shape, seed, bounds, null, marks);
    }

    static List<(Vector2 a, Vector2 b, float half)> Paths(IslandShape shape, SettlementBounds bounds)
    {
        var paths = new List<(Vector2, Vector2, float)>();
        foreach (var way in shape.ways)
        {
            int from = 0;
            for (int k = 1; k < way.points.Count; k++)
            {
                Vector2 a = new(way.points[from].x, way.points[from].z), b = new(way.points[k].x, way.points[k].z);
                if ((b - a).magnitude < PathEvery && k < way.points.Count - 1) continue;
                if (bounds.Holds(a) || bounds.Holds(b)) paths.Add((a, b, way.halfWidth));
                from = k;
            }
        }
        return paths;
    }

    public static NewVillagePlan Lay(ISettlementGround ground, int paidWorks = 0)
    {
        var banned = new List<Vector2>[HomeVillageData.Huts.Length + 1];
        for (int i = 0; i < banned.Length; i++) banned[i] = new List<Vector2>();
        NewVillagePlan best = null;
        for (int tries = 1; tries <= MostTries; tries++)
        {
            var plan = new Laying(ground, paidWorks, banned).Lay();
            plan.tries = tries;
            if (best == null || plan.faults.Count < best.faults.Count) best = plan;
            if (plan.faults.Count == 0) break;
            int at = AtFault(plan);
            if (at >= 0) banned[at].Add(plan.village.huts[at].at);
            else if (ThroughTheCamp(plan) != null) banned[^1].Add(plan.camp.fire);
            else break;
        }
        return best;
    }

    static string ThroughTheCamp(NewVillagePlan plan) => plan.village.ways.Find(w => w.kind != HomeWayKind.Shore && w.Distance(plan.camp.fire) <= NewCamp.SailsOut)?.name;

    static int AtFault(NewVillagePlan plan)
    {
        foreach (var f in Walked(plan.village))
            if (f.hut >= 0 && f.hut != Shed) return f.hut;
        foreach (var (hut, kind, _) in plan.village.missed)
            if (hut >= 0 && hut != Shed && kind == ThingKind.SleepingMat) return hut;
        return -1;
    }

    public static List<(Vector2 a, Vector2 b, int hut)> Walls(HomeVillagePlan plan)
    {
        var walls = new List<(Vector2, Vector2, int)>();
        foreach (var w in plan.works.walls)
            walls.Add((w.from, w.to, plan.pads.Find(p => (p.pad.centre - plan.works.Pads[w.pad].centre).sqrMagnitude < 1e-4f).hut));
        foreach (var h in plan.huts)
        {
            if (h.form == HomeForm.Shed) continue;
            const int n = 24;
            Vector2 On(int k)
            {
                if (h.Round) return h.at + HomeVillageSite.Compass(k * 360f / n) * h.Radius;
                float u = 4f * k / n;
                int side = (int)u % 4;
                float t = u - (int)u - 0.5f;
                return h.World(side switch { 0 => new Vector2(t * h.wide, -0.5f * h.deep), 1 => new Vector2(0.5f * h.wide, t * h.deep), 2 => new Vector2(-t * h.wide, 0.5f * h.deep), _ => new Vector2(-0.5f * h.wide, -t * h.deep) });
            }
            for (int k = 0; k < n; k++) walls.Add((On(k), On(k + 1), h.index));
        }
        return walls;
    }

    public static List<(int hut, string what)> Walked(HomeVillagePlan plan)
    {
        var found = new List<(int, string)>();
        var walls = Walls(plan);
        foreach (var w in plan.ways)
        {
            var walked = WaysThroughWalls.Walked(w.line);
            string wrong = null;
            int hut = w.hut;
            for (int k = 1; k < walked.Count && wrong == null; k++)
            {
                if (w.kind != HomeWayKind.Shore && plan.Ground(walked[k]) < HomeVillage.WaterEdge * 0.5f) wrong = "in the water";
                foreach (var (a, b, of) in walls)
                    if (WaysThroughWalls.Crosses(walked[k - 1], walked[k], a, b, out _))
                    {
                        wrong = $"through a wall of {plan.huts[of].name}";
                        hut = of;
                        break;
                    }
            }
            if (wrong == null && w.kind != HomeWayKind.Shore && WornNet.Steepest(w.line, plan.Ground) > SteepestWay) wrong = "too steep to walk";
            if (wrong != null) found.Add((hut, $"{w.name}: {wrong}"));
        }
        return found;
    }

    sealed class Laying
    {
        readonly ISettlementGround ground;
        readonly SpotFinder spots;
        readonly List<Vector2>[] banned;
        readonly NewVillagePlan plan = new();
        readonly List<HomePiece> pieces = new();
        readonly HomeVillageSite site;
        readonly Vector2 mark, landing;

        public Laying(ISettlementGround ground, int paidWorks, List<Vector2>[] banned)
        {
            this.ground = ground;
            this.banned = banned;
            spots = new SpotFinder(ground);
            mark = ground.Marks.PointOf(NearVillage.Fire);
            landing = ground.Marks.PointOf(NearVillage.Landing);
            plan.works = paidWorks;
            var hearth = Hearth();
            site = HomeVillageSite.Of(ground.Seed, hearth, landing - hearth, ground.Height(hearth.x, hearth.y), 0f, landing, 0f, ground.Height);
            site.windBlows = -ground.Weather;
        }

        Vector2 Hearth() => spots.Find(new SpotFinder.Want { wish = mark, around = mark, within = HearthWithin, round = HearthRound, lowest = LowestHome, mostFall = 4f }, out var at) ? at : mark;

        public NewVillagePlan Lay()
        {
            float f = site.Facing;
            spots.Hold(site.middle, RingRound);
            var trail = spots.Trail(site.middle, landing) ?? new[] { site.middle, landing };
            for (int k = 1; k < trail.Length; k++) spots.HoldLane(trail[k - 1], trail[k], WayHalf);
            spots.Hold(landing, LandingClear);
            Common(f);
            var huts = Homes();
            WorksInTheVillage();
            var shore = Shore(huts);
            plan.places = huts;
            var layout = new HomeVillageLayout(huts, shore.ToArray(), _ => pieces, shed: Shed, ledTo: Led, trail: spots.Trail);
            plan.village = HomeVillage.Lay(site, layout);
            foreach (var h in plan.village.huts)
                if (h.floor < HomeVillagePlan.LeastFloorOverSea) plan.faults.Add($"{h.name}'s floor at the sea");
            foreach (var p in plan.village.pads)
                if (p.wall > HomeVillagePlan.MostPadWall) plan.faults.Add($"{p.name}'s pad wall {p.wall:0.0} m high");
            foreach (var (hut, kind, why) in plan.village.missed)
                if (kind == ThingKind.SleepingMat) plan.faults.Add($"no room for a mat in {plan.village.huts[hut].name}");
                else plan.leftOut.Add($"{why} ({plan.village.huts[hut].name})");
            foreach (var (_, what) in Walked(plan.village)) plan.faults.Add(what);
            if (ThroughTheCamp(plan) is { } name) plan.faults.Add($"{name}: through the camp");
            return plan;
        }

        bool Led(HomePieceKind kind)
        {
            if (HomeVillage.WorkPlace(kind)) return true;
            int work = WorkOf(kind);
            return work >= 0 && (plan.works & 1 << work) != 0 && kind is not (HomePieceKind.SignalFire or HomePieceKind.Quay);
        }

        void Put(HomePieceKind kind, string name, Vector2 at, Vector2 half, float turn, float keep, float hold = 0f)
        {
            pieces.Add(new HomePiece(kind, name, at, half, turn, keep));
            if (hold > 0f) spots.Hold(at, hold);
        }

        void Common(float f)
        {
            Put(HomePieceKind.Fire, "the fire", site.middle, new Vector2(0.9f, 0.9f), f, 1.2f);
            for (int i = 0; i < 4; i++)
            {
                float a = f + HomeVillageSite.LogsTurn + i * 90f;
                Put(HomePieceKind.Seat, "a log seat", site.middle + HomeVillageSite.Compass(a) * HomeVillageSite.LogOut, new Vector2(0.2f, HomeVillageSite.LogHalf), HomeVillageSite.LogLies(a), 0.6f);
            }
            Put(HomePieceKind.Bench, "the bench", site.middle + site.Side * HomeVillageSite.BenchOut, new Vector2(1.1f, 1.1f), f, 0.8f);
            Put(HomePieceKind.Gong, "the gong", site.middle - site.Side * HomeVillageSite.GongOut + site.toSea * HomeVillageSite.GongToSea, new Vector2(0.15f, 0.85f), f, 0.6f);
            Put(HomePieceKind.TorchRack, "the torch rack", site.middle - site.toSea * HomeVillageSite.TorchRackBack, new Vector2(1.15f, 0.15f), f, 0.6f);
            Put(HomePieceKind.Landing, "the landing", landing + (site.middle - landing).normalized * 2f, new Vector2(1.5f, 1.5f), f, 0f);
            Near(HomePieceKind.Shelter, "the loom's shelter", -site.toSea * 9f, new Vector2(HomeVillageSite.ShelterHalfAcross + 0.4f, HomeVillageSite.ShelterHalfAlong + 0.4f), 0.8f, 3.4f);
            if (Has(HomePieceKind.Shelter, out var shelter)) Put(HomePieceKind.Loom, "the loom", shelter.at, new Vector2(0.9f, 0.5f), shelter.turn, 0.4f);
            Near(HomePieceKind.AskBoard, "the ask board", site.toSea * 12f - site.Side * 8.5f, new Vector2(0.8f, 0.15f), 0.8f, 2f);
            Near(HomePieceKind.Stall, "the stall", site.toSea * 12.5f + site.Side * 5.5f, new Vector2(1.5f, 0.9f), 0.8f, 2.7f);
        }

        bool Has(HomePieceKind kind, out HomePiece piece)
        {
            piece = pieces.Find(p => p.kind == kind);
            return pieces.Exists(p => p.kind == kind);
        }

        void Near(HomePieceKind kind, string name, Vector2 off, Vector2 half, float keep, float round)
        {
            var wish = site.middle + off;
            if (Spot(wish, wish, round, 0.4f, 0f, 14f, LowestHome, 1.4f, out var at)) Put(kind, name, at, half, site.Facing, keep, round);
            else plan.leftOut.Add($"{name}: no level ground near the fire");
        }

        bool Spot(Vector2 wish, Vector2 around, float round, float gap, float from, float within, float lowest, float mostFall, out Vector2 at, float highest = 60f, Func<Vector2, float> also = null) =>
            spots.Find(new SpotFinder.Want { wish = wish, around = around, round = round, gap = gap, from = from, within = within, lowest = lowest, highest = highest, mostFall = mostFall, also = also }, out at);

        HomeHutPlace[] Homes()
        {
            var huts = (HomeHutPlace[])HomeVillageData.Huts.Clone();
            for (int i = 0; i < huts.Length; i++)
            {
                if (i == Shed) continue;
                var h = huts[i];
                if (i == HomeVillageData.Kept) h = new HomeHutPlace("the growers' hut", h.form, h.walls, 15f, 11f, 7f, 7f, 0f, h.trade, h.grown, h.old, h.children, h.who);
                float round = Mathf.Max(h.wide, h.deep) * 0.5f + HomeVillage.Apron, turn = 0f;
                var wish = site.At(h.u * Nearer, h.v * Nearer);
                bool found = false;
                var at = Vector2.zero;
                for (int loose = 0; loose < 3 && !found; loose++)
                    found = spots.Find(new SpotFinder.Want
                    {
                        wish = wish, around = mark, round = round, gap = HomesApart * (loose < 2 ? 1f : 0.5f), within = KeepWithin - round + (loose == 2 ? 15f : 0f), lowest = LowestHome, mostFall = 1.1f + 0.9f * loose, banned = banned[i],
                        also = p => Door(h, i, p, out _),
                    }, out at);
                if (!found)
                {
                    plan.leftOut.Add($"{h.name}: no ground for it");
                    plan.faults.Add($"{h.name} has no ground");
                    at = wish;
                }
                Door(h, i, at, out turn);
                var l = site.Local(at);
                float size = Size(i);
                huts[i] = new HomeHutPlace(h.name, h.form, h.walls, l.x, l.y, h.wide * size, h.deep * size, turn, h.trade, h.grown, h.old, h.children, h.who);
                spots.Hold(at, round);
            }
            return huts;
        }

        float Door(HomeHutPlace h, int i, Vector2 at, out float turn)
        {
            turn = 0f;
            float least = float.MaxValue, side = Mathf.Max(h.wide, h.deep) + 2f * HomeVillage.Apron;
            foreach (float t in turns)
            {
                var tried = new HomeHutPlace(h.name, h.form, h.walls, 0f, 0f, h.wide, h.deep, t, h.trade, h.grown, h.old, h.children, h.who);
                var pad = new EarthPad(at, side, side, HomeVillage.DoorTo(site, tried, i, at), 0f);
                float sum = 0f, lo = float.MaxValue, hi = float.MinValue, frontLo = float.MaxValue, frontHi = float.MinValue;
                for (int a = -2; a <= 2; a++)
                    for (int b = -2; b <= 2; b++)
                    {
                        float g = spots.Height(pad.World(new Vector2(a * 0.25f * side, b * 0.25f * side)));
                        sum += g / 25f;
                        lo = Mathf.Min(lo, g);
                        hi = Mathf.Max(hi, g);
                        if (b < 2) continue;
                        frontLo = Mathf.Min(frontLo, g);
                        frontHi = Mathf.Max(frontHi, g);
                    }
                bool stilts = h.walls == HomeWalls.Woven;
                float cost = Mathf.Abs(t) * 0.012f;
                if (!stilts) cost += 8f * (Mathf.Max(0f, sum - frontLo - MostStep) + Mathf.Max(0f, frontHi - sum - MostCut) + Mathf.Max(0f, sum - lo - MostWall));
                if (cost >= least) continue;
                least = cost;
                turn = t;
            }
            return least;
        }

        void WorksInTheVillage()
        {
            Work(1, "the loom house", site.At(HomeVillageData.Huts[HomeVillageData.Weaver].u, -26f), mark, 4.2f, KeepWithin + 20f, 1.6f, new Vector2(3.2f, 2.4f), 1f);
            Work(3, "the longhouse", site.At(-8f, -34f), mark, 7.4f, KeepWithin + 40f, 2.6f, new Vector2(6.5f, 2.8f), 1f);
        }

        void Work(int work, string name, Vector2 wish, Vector2 around, float round, float within, float mostFall, Vector2 half, float keep, float lowest = LowestHome, float highest = 60f, bool toSea = false)
        {
            if (!Spot(wish, around, round, 1f, 0f, within, lowest, mostFall, out var at, highest, Climb))
            {
                plan.leftOut.Add($"{name}: no ground for it");
                return;
            }
            var look = toSea ? Seaward(at) : (work == 0 ? landing : site.middle) - at;
            Put(WorkPiece(work), name, at, half, Mathf.Atan2(look.x, look.y) * Mathf.Rad2Deg, keep, round);
        }

        float Climb(Vector2 at)
        {
            var way = site.middle - landing;
            var to = landing + way * Mathf.Clamp(Vector2.Dot(at - landing, way) / way.sqrMagnitude, 0f, 1f);
            float run = (to - at).magnitude, most = 0f;
            for (float t = 2f; t <= run; t += 2f) most = Mathf.Max(most, Mathf.Abs(spots.Height(Vector2.Lerp(at, to, t / run)) - spots.Height(Vector2.Lerp(at, to, (t - 2f) / run))) / 2f);
            return Mathf.Max(0f, most - ClimbsEasy) * ClimbCosts;
        }

        Vector2 Seaward(Vector2 at)
        {
            const float d = 6f;
            var g = new Vector2(spots.Height(at + Vector2.right * d) - spots.Height(at - Vector2.right * d), spots.Height(at + Vector2.up * d) - spots.Height(at - Vector2.up * d));
            return g.sqrMagnitude < 1e-4f ? site.toSea : -g.normalized;
        }

        List<HomeShorePlace> Shore(HomeHutPlace[] huts)
        {
            Camp(huts);
            var list = new List<HomeShorePlace>();
            Vector2 Along(float off) => landing + site.Side * off;
            var shed = HomeVillageData.Huts[Shed];
            bool shedStands = false;
            var at = landing;
            for (int loose = 0; loose < 3 && !shedStands; loose++) shedStands = Spot(Along(24f), landing, 5f, 0.5f, 0f, ShoreWithin + 15f * loose, 1.7f, 2.2f + 1.2f * loose, out at, 6f + 3f * loose, Climb);
            if (shedStands)
            {
                var look = Seaward(at);
                var l = site.Local(at);
                huts[Shed] = new HomeHutPlace(shed.name, shed.form, shed.walls, l.x, l.y, shed.wide, shed.deep, Mathf.Atan2(look.x, look.y) * Mathf.Rad2Deg - site.Facing, shed.trade, 0, 0, 0, shed.who);
                spots.Hold(at, 5f);
                list.Add(new HomeShorePlace(HomeShoreKind.Canoe, "the boatwright's finished canoe, in the shed", l.x, l.y, 6.6f, Shed));
            }
            else
            {
                plan.leftOut.Add("the canoe shed: no ground for it");
                plan.faults.Add("no ground for the canoe shed");
            }
            if (Spot(Along(32f), landing, HomeVillageSite.YardRadius, 0.5f, 0f, ShoreWithin, 1f, 2.6f, out at, 5f, Climb)) Put(HomePieceKind.CanoeYard, "the canoe yard", at, Vector2.one * HomeVillageSite.YardRadius, site.Facing, 0.5f, HomeVillageSite.YardRadius);
            else plan.leftOut.Add("the canoe yard: no ground for it");
            foreach (var s in HomeVillageData.Shore)
            {
                if (s.hut == HomeVillageData.Boatwright) continue;
                bool canoe = s.kind == HomeShoreKind.Canoe;
                float round = s.lng * 0.5f + (canoe ? 0.4f : 0.2f);
                if (Spot(Along(-14f), landing, round, 0.4f, 0f, ShoreWithin, canoe ? 1.2f : 1.7f, 2f, out at, canoe ? 3.4f : 5f, p => canoe ? Mathf.Abs(spots.Height(p) - 2f) : 0f))
                {
                    var l = site.Local(at);
                    list.Add(new HomeShorePlace(s.kind, s.name.Replace(" above the bay", " above the beach").Replace(" by the dock", " by the landing"), l.x, l.y, s.lng, -1, s.upturned, s.alongShore));
                    spots.Hold(at, round);
                }
                else plan.leftOut.Add($"{s.name}: no beach for it");
            }
            Work(0, "the smokehouse", Along(-10f) - site.toSea * 16f, landing, 2.6f, ShoreWithin, 1.2f, new Vector2(1.6f, 1.6f), 0.8f);
            Work(4, "the shipwright's shed", Along(44f), landing, 7.6f, ShoreWithin + 30f, 4.5f, new Vector2(3.2f, 6.8f), 0.8f, 1.4f, 9f, true);
            Work(2, Headland(), 2.2f);
            var out_ = landing + site.toSea * (QuayLong * 0.5f);
            Put(HomePieceKind.Quay, "the quay", out_, new Vector2(QuayHalfWide, QuayLong * 0.5f), site.Facing, 0f);
            return list;
        }

        void Work(int work, Vector2? at, float round)
        {
            if (at is { } p) Put(WorkPiece(work), "the signal fire", p, Vector2.one * 1.1f, site.Facing, 0.8f, round);
            else plan.leftOut.Add("the signal fire: no headland near the landing");
        }

        Vector2? Headland()
        {
            Vector2? best = null;
            float most = float.MinValue;
            for (float d = HeadlandFrom; d <= HeadlandTo; d += 20f)
                for (float a = 0f; a < 360f; a += 10f)
                {
                    var p = landing + HomeVillageSite.Compass(a) * d;
                    float h = spots.Height(p);
                    if (h < LowestHome || h - d * 0.03f <= most || !spots.Free(p, 3f) || !spots.Stands(p, 2.2f, LowestHome, 200f, out float fall) || fall > 2f) continue;
                    int sea = 0;
                    for (int k = 0; k < 12; k++)
                        if (spots.Height(p + HomeVillageSite.Compass(k * 30f) * HeadlandSea) < 0f) sea++;
                    if (sea < HeadlandOpen) continue;
                    most = h - d * 0.03f;
                    best = p;
                }
            return best;
        }

        void Camp(HomeHutPlace[] huts)
        {
            bool found = false;
            var at = landing;
            for (int loose = 0; loose < 4 && !found; loose++)
                found = Spot(landing - site.toSea * 14f - site.Side * 16f, landing, NewCamp.Round, 0.3f, 0f, ShoreWithin + 10f * loose, NewCamp.TideLine, 1.6f + 1.2f * loose, out at, also: p => banned[^1].Exists(b => (b - p).magnitude < CampBanned) ? CampBannedCosts : 0f);
            if (!found)
            {
                plan.faults.Add("no ground for the camp by the landing");
                at = landing - site.toSea * 14f;
            }
            var sea = Seaward(at);
            plan.camp = NewCamp.Pitch(at, Mathf.Atan2(sea.x, sea.y) * Mathf.Rad2Deg, huts);
            spots.Hold(at, NewCamp.Round);
        }
    }
}

// The wind-set village experiment's entry (#1247): e1247 <folder> lays the starting village of thirty seeds as the game does and set to its belt's steady wind, prints how many ridges lie across the wind, how the doors and woodpiles lie, what a reader who takes the doors for the lee would say, what of it shows from a boat 150 m off and how steady the wind at the village is, and draws the pictures of two seeds in opposite belts.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class E1247Program
{
    public const int Seeds = 30, Wide = 1000, High = 170, InReturn = 1, InTrade = 5;
    public const float Off = 150f, RaftEye = 2f, ShipEye = 4.5f, Zoom = 1f, DrawnZoom = 1.35f;
    const int DoorId = 1000, WallId = 2000, PileId = 3000;

    public static int Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1247";
        Directory.CreateDirectory(folder);
        var sites = new HomeSite[Seeds];
        System.Threading.Tasks.Parallel.For(0, Seeds, i => sites[i] = new HomeSite(i + 1));
        var today = sites.Select(s => HomeVillageTrial.Lay(s.site, null)).ToArray();
        var turned = sites.Select(s => HomeVillageTrial.Lay(s.site, s.windFrom)).ToArray();
        bool same = sites.Zip(today).All(p => Same(HomeVillage.Lay(p.First.site), p.Second));
        Console.WriteLine($"with no wind the trial lays the game's village, hut for hut and thing for thing, on all {Seeds} seeds: {same}");
        Console.WriteLine($"in a trade belt (wind from 70): seeds {string.Join(", ", sites.Where(s => s.trade).Select(s => s.seed))}; the rest in a return belt (from 250)");
        Table("today", sites, today);
        Table("set to the wind", sites, turned);
        foreach (int seed in new[] { InReturn, InTrade })
        {
            Tell(sites[seed - 1], today[seed - 1], "today");
            Tell(sites[seed - 1], turned[seed - 1], "set to the wind");
        }
        Steady(sites);
        var rows = new List<VillageSheet>();
        var plans = new List<VillageSheet>();
        foreach (int seed in new[] { InReturn, InTrade })
        {
            foreach (var plan in new[] { today[seed - 1], turned[seed - 1] }) rows.Add(VillageSheet.Beside(View(sites[seed - 1], plan, RaftEye, DrawnZoom, true).sheet));
            plans.Add(VillageSheet.Beside(Plan(sites[seed - 1], today[seed - 1]), Plan(sites[seed - 1], turned[seed - 1])));
        }
        VillageSheet.Above(rows.ToArray()).Save(Path.Combine(folder, "from-the-water.png"));
        VillageSheet.Above(plans.ToArray()).Save(Path.Combine(folder, "plans.png"));
        return 0;
    }

    static bool Same(HomeVillagePlan a, HomeVillagePlan b) => a.huts.Count == b.huts.Count && a.things.Count == b.things.Count &&
        a.huts.Zip(b.huts).All(p => p.First.at == p.Second.at && p.First.doorTo == p.Second.doorTo && p.First.floor == p.Second.floor) &&
        a.things.Zip(b.things).All(p => p.First.at == p.Second.at && p.First.kind == p.Second.kind && p.First.turn == p.Second.turn);

    static float Off90(float bearing, float from) => Mathf.Abs(Mathf.DeltaAngle(bearing, from));

    static bool Across(HomeHut h, float windFrom)
    {
        float ridge = h.doorTo + 90f, across = windFrom + 90f;
        float d = Off90(ridge, across);
        return Mathf.Min(d, 180f - d) <= 30f;
    }

    static float Said(IEnumerable<HomeHut> huts)
    {
        var sum = Vector2.zero;
        foreach (var h in huts) sum += h.Front;
        return HomeSite.Bearing(-sum);
    }

    static IEnumerable<HomeHut> Homes(HomeVillagePlan p) => p.huts.Where(h => h.form != HomeForm.Shed);

    static bool ToTheFire(HomeVillagePlan p, HomeHut h) => Off90(h.doorTo, HomeSite.Bearing(p.site.middle - h.at)) <= 45f;

    static void Table(string title, HomeSite[] sites, HomeVillagePlan[] plans)
    {
        var all = sites.Zip(plans).ToList();
        int longs = 0, across = 0, homes = 0, fire = 0, lee = 0, piles = 0, sheltered = 0, windward = 0, rightAll = 0, rightLong = 0, nearAll = 0, nearLong = 0, seenNone = 0, tradeRight = 0, tradeAll = 0;
        var said = new Dictionary<bool, int> { [true] = 0, [false] = 0 };
        foreach (var (s, p) in all)
        {
            foreach (var h in p.huts.Where(h => h.form == HomeForm.Long)) { longs++; if (Across(h, s.windFrom)) across++; }
            foreach (var h in Homes(p)) { homes++; if (ToTheFire(p, h)) fire++; if (Off90(h.doorTo, s.windFrom + 180f) <= 45f) lee++; }
            foreach (var t in p.things.Where(t => t.kind == ThingKind.Woodpile && p.huts[t.hut].Round))
            {
                piles++;
                float off = Off90(HomeSite.Bearing(t.at - p.huts[t.hut].at), s.windFrom + 180f);
                if (off <= 60f) sheltered++;
                if (off >= 120f) windward++;
            }
            float a = Off90(Said(Homes(p)), s.windFrom), l = Off90(Said(p.huts.Where(h => h.form == HomeForm.Long)), s.windFrom);
            if (a < 90f) rightAll++;
            if (a <= 45f) nearAll++;
            if (l < 90f) rightLong++;
            if (l <= 45f) nearLong++;
            var seen = SeenDoors(s, p, RaftEye);
            if (seen.Count == 0) seenNone++;
            else if (Off90(Said(seen.Select(k => p.huts[k.hut])), s.windFrom) < 90f) said[s.trade]++;
            if (s.trade) { tradeAll++; if (a < 90f) tradeRight++; }
        }
        Console.WriteLine();
        Console.WriteLine($"{title}, {all.Count} seeds");
        Console.WriteLine($"  long houses with their ridge within 30 degrees of across the wind: {across} of {longs} ({100f * across / longs:0}%)");
        Console.WriteLine($"  homes with their door within 45 degrees of the fire: {fire} of {homes} ({100f * fire / homes:0}%); within 45 of dead leeward: {lee} ({100f * lee / homes:0}%)");
        Console.WriteLine($"  round huts' woodpiles in the wind's lee (within 60 degrees): {sheltered} of {piles}; on the windward side: {windward}");
        Console.WriteLine($"  a reader who takes the doors' mean way for the lee, all homes seen from above: right half of the compass {rightAll} of {all.Count} ({tradeRight} of the {tradeAll} in a trade belt), within 45 degrees {nearAll}; long houses only: {rightLong}, {nearLong}");
        Console.WriteLine($"  the same reader on a raft 150 m off, counting only doors that show: right half on {said[false]} of {all.Count - tradeAll} in a return belt and {said[true]} of {tradeAll} in a trade belt; no door to be seen on {seenNone}");
        Console.WriteLine($"  things not laid {plans.Sum(p => p.missed.Count)}, plan faults {plans.Sum(p => p.Faults().Count)}, ways {plans.Average(p => p.ways.Sum(w => w.Length)):0} m a village, canoe shed at {plans.Average(p => (p.huts[HomeVillageData.Shed].at - p.huts[HomeVillageData.Boatwright].at).magnitude):0.0} m from its house and in its lee (within 60) on {all.Count(x => Off90(HomeSite.Bearing(x.Second.huts[HomeVillageData.Shed].at - x.Second.huts[HomeVillageData.Boatwright].at), x.First.windFrom + 180f) <= 60.1f)}");
    }

    static List<(int hut, int pixels)> SeenDoors(HomeSite s, HomeVillagePlan plan, float eye)
    {
        var count = View(s, plan, eye, Zoom, false).Counted();
        var seen = new List<(int, int)>();
        foreach (var h in Homes(plan))
            if (count.TryGetValue(DoorId + h.index, out int n) && n >= 12) seen.Add((h.index, n));
        return seen;
    }

    static void Tell(HomeSite s, HomeVillagePlan plan, string what)
    {
        Console.WriteLine();
        Console.WriteLine($"seed {s.seed}, {what}: steady wind from {s.windFrom:0}, the sea lies to {HomeSite.Bearing(s.site.toSea):0}");
        foreach (float eye in new[] { RaftEye, ShipEye })
        {
            var count = View(s, plan, eye, Zoom, false).Counted();
            Console.WriteLine($"  from {(eye == RaftEye ? "the raft" : "the ship")} 150 m off, pixels of a 1080 line screen: " + string.Join("; ", plan.huts.Select(h => $"{h.name} {count.GetValueOrDefault(WallId + h.index)} door {count.GetValueOrDefault(DoorId + h.index)}")));
        }
        foreach (var h in plan.huts) Console.WriteLine($"  {h.name,-26} door to {Mathf.Repeat(h.doorTo, 360f),4:0}, {Off90(h.doorTo, s.windFrom + 180f),4:0} off the lee, {Off90(h.doorTo, HomeSite.Bearing(s.site.middle - h.at)),4:0} off the fire{(h.form == HomeForm.Long ? Across(h, s.windFrom) ? ", ridge across the wind" : ", ridge not across" : "")}");
        foreach (var f in plan.Faults()) Console.WriteLine("  fault: " + f);
        Console.WriteLine($"  said by all doors: wind from {Said(Homes(plan)):0}; by the doors seen from the raft: {string.Join(", ", SeenDoors(s, plan, RaftEye).Select(d => plan.huts[d.hut].name))} {Said(SeenDoors(s, plan, RaftEye).Select(d => plan.huts[d.hut])):0}");
    }

    static void Steady(HomeSite[] all)
    {
        const int Days = 20, ADay = 12, Each = 4;
        var sites = all.Where(s => s.trade).Take(Each).Concat(all.Where(s => !s.trade).Take(Each)).ToArray();
        var pace = PaceSettings.Default;
        var counts = new int[sites.Length, 5];
        System.Threading.Tasks.Parallel.For(0, sites.Length, i =>
        {
            var s = sites[i];
            var systems = new WeatherCells.Systems();
            for (int k = 0; k < Days * ADay; k++)
            {
                var m = WeatherAhead.At(s.seed, s.OffTheWater(Off), k * pace.DaySeconds / ADay, pace, 0f, 15f, systems);
                float off = Off90(HomeSite.Bearing(-m.wind), s.windFrom), own = Off90(HomeSite.Bearing(-m.own), s.windFrom);
                if (off <= 45f) counts[i, 0]++;
                if (off < 90f) counts[i, 1]++;
                if (off > 135f) counts[i, 2]++;
                if (own <= 45f) counts[i, 3]++;
                if (own < 90f) counts[i, 4]++;
            }
        });
        Console.WriteLine();
        Console.WriteLine($"how steady the steady wind is, 150 m off the village, {Days} days, every other hour, share of the hours, seeds {string.Join(", ", sites.Select(s => s.seed))}");
        void Row(string name, Func<HomeSite, bool> pick)
        {
            var some = Enumerable.Range(0, sites.Length).Where(i => pick(sites[i])).ToList();
            string Share(int k) => $"{100f * some.Sum(i => counts[i, k]) / (some.Count * Days * ADay):0}%";
            Console.WriteLine($"  {name,-22} within 45 degrees of the belt's {Share(0)}, within 90 {Share(1)}, against it (over 135) {Share(2)}; with the land and sea breeze left out {Share(3)}, {Share(4)}");
        }
        Row("return belt seeds", s => !s.trade);
        Row("trade belt seeds", s => s.trade);
        foreach (int seed in new[] { InReturn, InTrade }) Row($"seed {seed}", s => s.seed == seed);
    }

    static readonly Color Thatch = new(0.62f, 0.52f, 0.33f), Reed = new(0.56f, 0.45f, 0.28f), Dark = new(0.07f, 0.05f, 0.04f), Post = new(0.3f, 0.22f, 0.14f), Hull = new(0.4f, 0.26f, 0.14f);

    static VillageEye View(HomeSite s, HomeVillagePlan plan, float eyeHigh, float zoom, bool drawn)
    {
        var from = s.OffTheWater(Off);
        var side = s.site.Side;
        var at = s.site.middle + side * 1f;
        var eye = new VillageEye(new Vector3(from.x, eyeHigh, from.y), new Vector3(at.x, 4.5f, at.y), Wide, High, zoom);
        var lo = s.site.middle - new Vector2(75f, 75f);
        eye.Ground(new VillageLand(lo, lo + new Vector2(150f, 150f), drawn ? 1f : 2.5f, (x, z) => plan.Ground(x, z)), (p, y) =>
            y < 1.4f ? new Color(0.85f, 0.79f, 0.6f) : Color.Lerp(new Color(0.36f, 0.5f, 0.24f), new Color(0.6f, 0.48f, 0.34f), drawn ? plan.Bare(p) : 0f));
        foreach (var p in PalmsOf(s))
        {
            float g = s.site.Ground(p.Foot + s.island.centre);
            eye.Palm(p.Foot + s.island.centre, p.Crown + s.island.centre, g, p.height, p.crown);
        }
        foreach (var h in plan.huts)
        {
            eye.thing = WallId + h.index;
            float foot = h.raise == HomeRaise.Stilts || h.form == HomeForm.Shed ? h.floor - 0.15f : h.groundLow - 0.2f;
            if (h.Round) eye.Hut(h.at, h.Radius, foot, h.floor + h.eaves, h.floor + h.peak, Reed, Thatch);
            else if (h.form == HomeForm.Long) eye.House(h.at, h.Front, h.wide, h.deep, foot, h.floor + h.wall, h.floor + h.peak, Reed, Thatch);
            else
            {
                float eaves = HomeVillage.ShedEaves(h), over = h.wide * 0.5f + 0.3f, along = h.deep * 0.5f + 0.4f;
                Vector2 a = h.at + h.Front * along, b = h.at - h.Front * along;
                Vector3 V(Vector2 p, float y) => new(p.x, y, p.y);
                for (int w = -1; w <= 1; w += 2) eye.Quad(V(a + h.Across * (over * w), eaves), V(b + h.Across * (over * w), eaves), V(b, eaves + h.peak - h.wall), V(a, eaves + h.peak - h.wall), Thatch);
            }
            for (int k = 0; k < h.posts.Count; k++) eye.Box(h.posts[k], h.Front, 0.22f, 0.22f, plan.Ground(h.posts[k]) - 0.1f, plan.Ground(h.posts[k]) + h.postsHigh[k], Post);
            if (h.form == HomeForm.Shed) continue;
            eye.thing = DoorId + h.index;
            eye.Upright(h.Door + h.Front * (h.Round ? 0.08f : 0.05f), h.Front, HomeVillageSite.HutDoorWide, h.floor + 0.05f, h.floor + 1.75f, Dark);
            eye.thing = 0;
            if (h.raise == HomeRaise.Stilts) eye.Quad(V3(h.Door - h.Across * 0.3f, h.floor), V3(h.Door + h.Across * 0.3f, h.floor), V3(h.stepFoot + h.Across * 0.3f, h.stepFootHigh), V3(h.stepFoot - h.Across * 0.3f, h.stepFootHigh), Post);
        }
        foreach (var c in plan.shore.Where(c => c.kind == HomeShoreKind.Canoe)) eye.Boat(c.at, c.Along, c.lng, 0.7f, c.ground, 0.6f, c.upturned, Hull, Hull * 0.6f);
        foreach (var t in plan.things.Where(t => t.kind == ThingKind.Woodpile))
        {
            eye.thing = PileId + t.hut;
            eye.Box(t.at, t.Front, t.half.x * 2f, t.half.y * 2f, t.y, t.y + 1f, new Color(0.5f, 0.32f, 0.16f));
        }
        eye.thing = 0;
        eye.Box(s.site.dockFrom + s.site.toSea * (s.site.dockLength * 0.5f), s.site.toSea, HomeVillageSite.DockWide, s.site.dockLength, HomeVillageSite.DeckUp - 0.2f, HomeVillageSite.DeckUp, Post);
        return eye;
    }

    static Vector3 V3(Vector2 p, float y) => new(p.x, y, p.y);

    static readonly Dictionary<int, List<PalmGroves.Palm>> palms = new();

    static List<PalmGroves.Palm> PalmsOf(HomeSite s)
    {
        if (!palms.TryGetValue(s.seed, out var list)) palms[s.seed] = list = PalmGroves.Place(s.island, s.seed);
        return list;
    }

    static VillageSheet Plan(HomeSite s, HomeVillagePlan plan)
    {
        const float Scale = 6f, Half = 50f;
        int n = (int)(Half * 2f * Scale);
        var pic = new VillageSheet(n, n);
        var mid = s.site.At(-3f, 10f);
        Vector2 To(Vector2 p) => new((p.x - mid.x + Half) * Scale, n - (p.y - mid.y + Half) * Scale);
        System.Threading.Tasks.Parallel.For(0, n, y =>
        {
            for (int x = 0; x < n; x++)
            {
                var p = mid + new Vector2((x + 0.5f) / Scale - Half, (n - y - 0.5f) / Scale - Half);
                float g = plan.Ground(p);
                var c = g < 0f ? new Color(0.25f, 0.45f, 0.58f) : g < 1.4f ? new Color(0.85f, 0.79f, 0.6f) : Color.Lerp(new Color(0.42f, 0.56f, 0.3f), new Color(0.66f, 0.55f, 0.4f), plan.Bare(p));
                if (Mathf.Floor(g) != Mathf.Floor(plan.Ground(p + Vector2.up / Scale)) || Mathf.Floor(g) != Mathf.Floor(plan.Ground(p + Vector2.right / Scale))) c *= 0.85f;
                pic.Set(x, y, c);
            }
        });
        foreach (var h in plan.huts)
        {
            var hut = h;
            for (float x = -5f; x <= 5f; x += 0.08f)
                for (float y = -5f; y <= 5f; y += 0.08f)
                {
                    var p = h.at + new Vector2(x, y);
                    float o = hut.Outside(p);
                    if (o > 0f) continue;
                    var q = To(p);
                    bool ridge = !h.Round && h.form == HomeForm.Long && Mathf.Abs(hut.Local(p).y) < 0.18f || h.form == HomeForm.Shed && Mathf.Abs(hut.Local(p).x) < 0.18f;
                    pic.Set((int)q.x, (int)q.y, o > -0.25f || ridge ? new Color(0.25f, 0.17f, 0.1f) : h.form == HomeForm.Round ? new Color(0.9f, 0.8f, 0.5f) : h.form == HomeForm.Long ? new Color(0.95f, 0.65f, 0.35f) : new Color(0.75f, 0.72f, 0.65f));
                }
            if (h.form == HomeForm.Shed) continue;
            var d0 = To(h.Door);
            var d1 = To(h.Door + h.Front * 2.4f);
            pic.Line(d0.x, d0.y, d1.x, d1.y, 1.6f, new Color(0.75f, 0.05f, 0.05f));
        }
        foreach (var t in plan.things.Where(t => t.kind == ThingKind.Woodpile)) { var q = To(t.at); pic.Dot(q.x, q.y, 5f, new Color(0.35f, 0.18f, 0.05f)); }
        var f = To(s.site.middle);
        pic.Dot(f.x, f.y, 6f, new Color(1f, 0.45f, 0.05f));
        var toward = -HomeVillageSite.Compass(s.windFrom);
        Vector2 tail = new(70f - toward.x * 45f, 70f + toward.y * 45f), tip = new(70f + toward.x * 45f, 70f - toward.y * 45f), wing = new(toward.y, toward.x);
        pic.Line(tail.x, tail.y, tip.x, tip.y, 3f, Color.white);
        var back = new Vector2(-toward.x, toward.y) * 18f;
        pic.Polygon(new[] { tip - back * 0.6f, tip + back + new Vector2(wing.x, wing.y) * 12f, tip + back - new Vector2(wing.x, wing.y) * 12f }, Color.white);
        return pic;
    }
}

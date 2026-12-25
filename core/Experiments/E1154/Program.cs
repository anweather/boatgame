// The village laid twice experiment's entry (#1154): e1154 <folder> lays the coastal village as made, turned and mirrored, and re-dressed two ways, looks at each from its landing and from 200 m off the water, tells how much of what is seen changes (walls, roofs, yard things, outlines, the land itself), sets the cheap shape changes and a truly different village beside it, and draws the pictures.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class E1154Program
{
    public const int Wide = 1100, High = 300, Islands = 12, Second = 2;
    public const float Told = 0.1f;
    static readonly Vector2 Shore = new(262f, 104f), OffWater = Shore + HomeVillageSite.Compass(200f) * 200f, Landing = new(284.5f, 101f);

    static readonly Func<float, float, float> Height = (x, z) => TestGrounds.Of(CoastalVillage.Key).Height(x, z), Water = (x, z) => TestGrounds.Of(CoastalVillage.Key).WaterAt(x, z);

    sealed class Seen
    {
        public VillageEye eye;
        public bool mirrored;

        public int Thing(int x, int y) => eye.shows[y * Wide + (mirrored ? Wide - 1 - x : x)];

        public Color At(int x, int y) => eye.sheet.Get(mirrored ? Wide - 1 - x : x, y);
    }

    static VillageLand land, flipped;

    static Seen Look(SettlementPlan v, List<YardThing> yard, bool mirrored, bool landing, bool lit)
    {
        Vector2 from = landing ? Landing : OffWater, at = landing ? new Vector2(276f, 165f) : new Vector2(290f, 150f);
        if (mirrored) { from = SecondLaying.Flip(from); at = SecondLaying.Flip(at); }
        float H(float x, float z) => mirrored ? Height(2f * SecondLaying.Middle - x, z) : Height(x, z);
        float up = landing ? H(from.x, from.y) + 1.7f : 2f;
        var eye = new VillageEye(new Vector3(from.x, up, from.y), new Vector3(at.x, landing ? 5f : 7f, at.y), Wide, High, 1f) { lit = lit };
        if (mirrored) eye.sun = new Vector3(0.55f, 0.75f, -0.35f).normalized;
        eye.thing = 0;
        eye.Ground(mirrored ? flipped : land, (p, y) => y < 2.6f ? new Color(0.68f, 0.62f, 0.52f) : new Color(0.42f, 0.53f, 0.28f));
        var state = new VillageState();
        foreach (var (b, heading, over) in v.boats) state.boats.Add(new DrawnBoat(b, HomeVillageSite.Compass(heading), 4.8f, 1.5f, over));
        VillageDrawn.Bounds(eye, v, H);
        VillageDrawn.Buildings(eye, v, state);
        VillageDrawn.Things(eye, v, yard, state, H);
        return new Seen { eye = eye, mirrored = mirrored };
    }

    static List<YardThing> Yard(SettlementPlan v, int island, Dressing how, bool mirrored)
    {
        float Mirror(float x) => mirrored ? 2f * SecondLaying.Middle - x : x;
        return YardPlan.Lay(SecondLaying.Yard(v, island, how, (x, z) => Height(Mirror(x), z), (x, z) => Water(Mirror(x), z)));
    }

    public static int Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1154";
        Directory.CreateDirectory(folder);
        var made = TestGroundVillages.Plan(CoastalVillage.Key);
        land = new VillageLand(new Vector2(-60f, -20f), new Vector2(460f, 420f), 2f, Height);
        flipped = new VillageLand(new Vector2(-60f, -20f), new Vector2(460f, 420f), 2f, (x, z) => Height(2f * SecondLaying.Middle - x, z));
        var first = Yard(made, 0, Dressing.AsMade, false);
        var kept = YardPlan.Lay(YardSites.Of(YardSites.Coastal));
        Console.WriteLine($"as made, the yards are the game's own, thing for thing: {first.Count == kept.Count && first.Zip(kept).All(p => p.First.at == p.Second.at && p.First.kind == p.Second.kind)} ({first.Count} things)");
        Doors(made);

        var views = new[] { ("from the landing", true), ("from 200 m off the water", false) };
        foreach (var (where, landing) in views)
        {
            var a = Look(made, first, false, landing, false);
            Console.WriteLine();
            Console.WriteLine($"{where}: {Count(a, Shown.Building)} pixels of buildings, {Of(a, Shown.Building).Count()} of {made.buildings.Count} seen; the outline against the sky is the land's on {LandLine(a):0}% of the picture's width and a building's on {BuildingLine(a):0}%");
            Compare("turned and mirrored only", a, made, first, SecondLaying.Lay(made, 0, Dressing.AsMade, true), 0, Dressing.AsMade, true, landing);
            foreach (var how in new[] { Dressing.OneMix, Dressing.IslandsOwn })
                Across(how == Dressing.OneMix ? "re-dressed, one mix" : "re-dressed, the island's own", a, made, first, how, landing);
            var plan = TestGroundVillages.Coastal;
            var own = SecondLaying.Lay(made, Second, Dressing.IslandsOwn, false);
            var biggest = Of(a, Shown.Building).OrderByDescending(k => k.Value).First().Key % VillageDrawn.Step;
            string big = made.buildings[biggest].household.name;
            var shapes = new (string name, SettlementPlan v)[]
            {
                ("+ the biggest house dropped", SecondLaying.Without(own, h => h.household.name == big)),
                ("+ the three works at the cove dropped", SecondLaying.Without(own, h => h.household.name is "South Cellar" or "East Cellar" or "Boat House")),
                ("+ the cellar row dropped", SecondLaying.Without(own, h => h.household.name.StartsWith("Cellar Row"))),
                ("+ houses slid along their lanes", SecondLaying.Slid(own, plan, Second, Height)),
            };
            foreach (var (name, v) in shapes)
            {
                var b = Look(v, new List<YardThing>(), false, landing, false);
                Console.WriteLine($"  {name,-38} buildings' outline kept {100f * Overlap(a, b):0}%{(name.Contains("biggest") ? $" ({big})" : "")}{(name.Contains("slid") ? $", {SecondLaying.Overlaps(v)} houses standing in one another ({SecondLaying.Overlaps(made)} as made, joined ones)" : "")}");
            }
        }
        Another();

        foreach (var (where, landing) in views)
        {
            var rows = new List<VillageSheet> { Look(made, first, false, landing, true).eye.sheet };
            foreach (var how in new[] { Dressing.AsMade, Dressing.OneMix, Dressing.IslandsOwn })
            {
                var v = SecondLaying.Lay(made, Second, how, true);
                rows.Add(Look(v, Yard(v, Second, how, true), true, landing, true).eye.sheet);
            }
            var slid = SecondLaying.Lay(SecondLaying.Without(SecondLaying.Slid(made, TestGroundVillages.Coastal, Second, Height), h => h.household.name is "South Cellar" or "East Cellar" or "Boat House"), Second, Dressing.IslandsOwn, true);
            rows.Add(Look(slid, new List<YardThing>(), true, landing, true).eye.sheet);
            VillageSheet.Above(rows.Select(r => VillageSheet.Beside(r)).ToArray()).Save(Path.Combine(folder, landing ? "from-the-landing.png" : "from-200m.png"));
        }
        return 0;
    }

    static void Doors(SettlementPlan made)
    {
        var v = SecondLaying.Lay(made, 0, Dressing.AsMade, true);
        var off = made.buildings.Zip(v.buildings).Select(p => Vector2.Distance(SecondLaying.Flip(VillageDrawn.Door(p.First)), VillageDrawn.Door(p.Second))).ToList();
        Console.WriteLine($"mirrored, a door drawn from its house's own seed lands {off.Average():0.0} m on average ({off.Max():0.0} at most) from where the mirrored house's door should be: {off.Count(d => d > 0.5f)} of {off.Count} over half a metre off");
    }

    static IEnumerable<KeyValuePair<int, int>> Of(Seen s, Shown kind) => s.eye.Counted().Where(k => k.Key / VillageDrawn.Step == (int)kind);

    static int Count(Seen s, Shown kind) => Of(s, kind).Sum(k => k.Value);

    static bool Building(int thing) => thing / VillageDrawn.Step is (int)Shown.Building or (int)Shown.Door;

    static float Overlap(Seen a, Seen b)
    {
        int both = 0, either = 0;
        for (int y = 0; y < High; y++)
            for (int x = 0; x < Wide; x++)
            {
                bool p = Building(a.Thing(x, y)), q = Building(b.Thing(x, y));
                if (p && q) both++;
                if (p || q) either++;
            }
        return both / (float)Mathf.Max(1, either);
    }

    static float LandLine(Seen s) => Line(s, false);

    static float BuildingLine(Seen s) => Line(s, true);

    static float Line(Seen s, bool building)
    {
        int n = 0, all = 0;
        for (int x = 0; x < Wide; x++)
            for (int y = 0; y < High; y++)
            {
                int t = s.Thing(x, y);
                if (t / VillageDrawn.Step == (int)Shown.Smoke) continue;
                var c = s.At(x, y);
                if (t == 0 && c.b > c.g && c.b > 0.7f) continue;
                all++;
                if (Building(t) == building) n++;
                break;
            }
        return 100f * n / Mathf.Max(1, all);
    }

    static float Apart(Color a, Color b) => Mathf.Max(Mathf.Abs(a.r - b.r), Mathf.Max(Mathf.Abs(a.g - b.g), Mathf.Abs(a.b - b.b)));

    static (float outline, float recoloured, Color mean, Color meanWas) Measure(Seen a, Seen b)
    {
        int n = 0, changed = 0;
        Vector3 was = Vector3.zero, now = Vector3.zero;
        for (int y = 0; y < High; y++)
            for (int x = 0; x < Wide; x++)
            {
                if (!Building(a.Thing(x, y)) || !Building(b.Thing(x, y))) continue;
                Color p = a.At(x, y), q = b.At(x, y);
                n++;
                if (Apart(p, q) > Told) changed++;
                was += new Vector3(p.r, p.g, p.b);
                now += new Vector3(q.r, q.g, q.b);
            }
        was /= Mathf.Max(1, n);
        now /= Mathf.Max(1, n);
        return (Overlap(a, b), changed / (float)Mathf.Max(1, n), new Color(now.x, now.y, now.z), new Color(was.x, was.y, was.z));
    }

    static void Compare(string name, Seen a, SettlementPlan made, List<YardThing> first, SettlementPlan v, int island, Dressing how, bool mirrored, bool landing)
    {
        var b = Look(v, Yard(v, island, how, mirrored), mirrored, landing, false);
        var (outline, recoloured, mean, was) = Measure(a, b);
        Console.WriteLine($"  {name,-38} buildings' outline kept {100f * outline:0}%, {100f * recoloured:0}% of their pixels another colour, the village's mean colour moved {Apart(mean, was):0.00}");
        var laid = Yard(v, island, how, mirrored);
        if (landing) Console.WriteLine($"  {"",-38} yard things not where the first village has one of the kind: {laid.Count(t => !first.Any(f => f.kind == t.kind && Vector2.Distance(SecondLaying.Flip(f.at), t.at) < 1f))} of {laid.Count}");
    }

    static void Across(string name, Seen a, SettlementPlan made, List<YardThing> first, Dressing how, bool landing)
    {
        var got = new (float outline, float recoloured, float moved, float walls, float roofs, float both)[Islands];
        System.Threading.Tasks.Parallel.For(0, Islands, i =>
        {
            var v = SecondLaying.Lay(made, i + 1, how, true);
            var b = Look(v, new List<YardThing>(), true, landing, false);
            var (outline, recoloured, mean, was) = Measure(a, b);
            var pairs = made.buildings.Zip(v.buildings).ToList();
            got[i] = (outline, recoloured, Apart(mean, was), pairs.Count(p => p.First.walling != p.Second.walling) / (float)pairs.Count, pairs.Count(p => p.First.roof != p.Second.roof) / (float)pairs.Count, pairs.Count(p => p.First.roof != p.Second.roof && p.First.walling != p.Second.walling) / (float)pairs.Count);
        });
        Console.WriteLine($"  {name,-38} buildings' outline kept {100f * got.Average(g => g.outline):0}%, {100f * got.Average(g => g.recoloured):0}% of their pixels another colour ({100f * got.Min(g => g.recoloured):0} to {100f * got.Max(g => g.recoloured):0} over {Islands} islands), the village's mean colour moved {got.Average(g => g.moved):0.00} ({got.Min(g => g.moved):0.00} to {got.Max(g => g.moved):0.00}); walls changed on {100f * got.Average(g => g.walls):0}%, roofs {100f * got.Average(g => g.roofs):0}%, both {100f * got.Average(g => g.both):0}%");
        if (!landing) return;
        var yards = new int[Islands];
        System.Threading.Tasks.Parallel.For(0, Islands, i =>
        {
            var v = SecondLaying.Lay(made, i + 1, how, true);
            var laid = Yard(v, i + 1, how, true);
            yards[i] = laid.Count(t => !first.Any(f => f.kind == t.kind && Vector2.Distance(SecondLaying.Flip(f.at), t.at) < 1f));
        });
        Console.WriteLine($"  {"",-38} yard things not where the first village has one of the kind: {yards.Average():0} of about {first.Count}");
    }

    static void Another()
    {
        var made = TestGroundVillages.Plan(CoastalVillage.Key);
        var other = TestGroundVillages.Plan(FjordVillage.Key);
        Vector2 Mid(SettlementPlan v) => new(v.buildings.Average(h => h.at.x), v.buildings.Average(h => h.at.y));
        float Across(SettlementPlan v) => v.buildings.Max(h => Vector2.Distance(h.at, Mid(v)));
        string Told(SettlementPlan v) => $"{v.buildings.Count} buildings, {v.buildings.Count(h => h.eaves > 4f)} tall, {100f * v.buildings.Count(h => h.roof == CityLooks.Slate) / v.buildings.Count:0}% slate, {100f * v.buildings.Count(h => h.walling is VillageWalling.Log or VillageWalling.Plank or VillageWalling.RubbleAndLog) / v.buildings.Count:0}% wood, {Across(v):0} m to the farthest";
        Console.WriteLine();
        Console.WriteLine($"for scale, the coastal village: {Told(made)}; the fjord's, a village truly another: {Told(other)}");
    }
}

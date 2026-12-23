// The storm-ready village experiment's entry (#1153): e1153 <folder> lays the coastal test ground's village as it stands by day and readied for a storm, looks at both from 100, 250 and 500 m off on the best line in from the sea, counts what each change alters on the screen and how big it stands, tells how long before a storm the sky already shows it, and draws the pairs.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class E1153Program
{
    public const int Wide = 1100, High = 260;
    public const float RaftEye = 2f, ShipEye = 4.5f, Told = 0.06f;
    static readonly float[] Offs = { 100f, 250f, 500f };
    static readonly Vector2 Middle = new(290f, 150f), Shore = new(262f, 104f);

    static readonly Func<float, float, float> Height = (x, z) => TestGrounds.Of(CoastalVillage.Key).Height(x, z);

    public static int Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1153";
        Directory.CreateDirectory(folder);
        var plan = TestGroundVillages.Coastal;
        var village = TestGroundVillages.Plan(CoastalVillage.Key);
        var yard = YardPlan.Lay(YardSites.Of(YardSites.Coastal));
        var land = new VillageLand(new Vector2(-60f, -20f), new Vector2(460f, 420f), 2f, Height);
        var worn = new WornLines(village.ways);
        var everyday = StormReady.Everyday(plan);
        var hauled = StormReady.Hauled(plan, everyday, Height);
        Said(village, yard, everyday, hauled);

        VillageEye Look(Vector2 from, float eyeHigh, VillageState state, float zoom)
        {
            var eye = new VillageEye(new Vector3(from.x, eyeHigh, from.y), new Vector3(Middle.x, 7f, Middle.y), Wide, High, zoom);
            eye.Ground(land, (p, y) => y < 2.6f ? new Color(0.68f, 0.62f, 0.52f) : Color.Lerp(new Color(0.4f, 0.52f, 0.27f), new Color(0.6f, 0.5f, 0.36f), worn.Worn(p.x, p.y)));
            VillageDrawn.Bounds(eye, village, Height);
            VillageDrawn.Buildings(eye, village, state);
            VillageDrawn.Things(eye, village, yard, state, Height);
            return eye;
        }

        VillageState State(bool boats, bool lines, bool gear, bool doors, bool smoke)
        {
            var s = new VillageState { washing = !lines, gear = !gear, doorsOpen = !doors, smokeAll = smoke };
            s.boats.AddRange(boats ? hauled : everyday);
            return s;
        }

        var today = State(false, false, false, false, false);
        var ready = State(true, true, true, true, true);
        float best = -1f, way = 0f;
        for (float bearing = 170f; bearing <= 280f; bearing += 10f)
        {
            float least = float.MaxValue;
            foreach (float off in Offs)
            {
                var from = Shore + HomeVillageSite.Compass(bearing) * off;
                if (Height(from.x, from.y) > -0.5f) { least = 0f; continue; }
                var n = Look(from, RaftEye, today, 1f).Counted();
                float share = n.Where(k => k.Key >= VillageDrawn.Step).Sum(k => k.Value) * off * off;
                least = Mathf.Min(least, share);
            }
            if (least > best) { best = least; way = bearing; }
        }
        Console.WriteLine($"the best line in, by how much of the village shows at its worst distance: from {way:0} degrees off the shore at {Shore.x:0},{Shore.y:0}");

        foreach (float eyeHigh in new[] { RaftEye, ShipEye })
        {
            var seen = new List<string>();
            for (float bearing = 170f; bearing <= 280f; bearing += 10f)
            {
                var from = Shore + HomeVillageSite.Compass(bearing) * Offs[0];
                if (Height(from.x, from.y) > -0.5f) continue;
                var n = Look(from, eyeHigh, today, 1f).Counted().Where(k => k.Key / VillageDrawn.Step == (int)Shown.Washing).ToList();
                seen.Add($"{bearing:0}: {n.Count} ({n.Sum(k => k.Value)} px)");
            }
            Console.WriteLine($"washing lines seen 100 m off from {(eyeHigh == RaftEye ? "the raft" : "the ship")} on every bearing with water under it: {string.Join(", ", seen)}");
        }

        var changes = new (string name, VillageState state)[]
        {
            ("boats hauled and turned", State(true, false, false, false, false)),
            ("washing in, lines bare", State(false, true, false, false, false)),
            ("nets, floats, pots in", State(false, false, true, false, false)),
            ("doors shut", State(false, false, false, true, false)),
            ("those four together", State(true, true, true, true, false)),
            ("smoke from every chimney", State(false, false, false, false, true)),
        };
        foreach (float eyeHigh in new[] { RaftEye, ShipEye })
            foreach (float off in Offs)
            {
                var from = Shore + HomeVillageSite.Compass(way) * off;
                var a = Look(from, eyeHigh, today, 1f);
                var n = a.Counted();
                Console.WriteLine();
                Console.WriteLine($"from {(eyeHigh == RaftEye ? "the raft" : "the ship")}, {off:0} m off the shore ({Vector2.Distance(from, Middle):0} m from the village's middle): {n.Where(k => k.Key / VillageDrawn.Step == (int)Shown.Building).Sum(k => k.Value)} pixels of buildings, {n.Keys.Count(k => k / VillageDrawn.Step == (int)Shown.Building)} of {village.buildings.Count} seen, {n.Keys.Count(k => k / VillageDrawn.Step == (int)Shown.Boat)} of {everyday.Count} boats, {n.Keys.Count(k => k / VillageDrawn.Step == (int)Shown.Washing)} of {yard.Count(t => t.kind == ThingKind.Washline)} washing lines, a metre is {VillageEye.GameFocal / Vector2.Distance(from, Middle):0.0} pixels");
                foreach (var (name, state) in changes)
                {
                    var (pixels, spots, wide, high) = Changed(a.sheet, Look(from, eyeHigh, state, 1f).sheet);
                    Console.WriteLine($"  {name,-26} {pixels,5} pixels changed, in {spots,2} spots, the biggest {wide} by {high}");
                }
            }

        var rows = new List<VillageSheet>();
        foreach (float off in Offs)
        {
            var from = Shore + HomeVillageSite.Compass(way) * off;
            rows.Add(Look(from, RaftEye, today, 1f).sheet);
            rows.Add(Look(from, RaftEye, State(true, true, true, true, false), 1f).sheet);
            rows.Add(Look(from, RaftEye, ready, 1f).sheet);
        }
        for (int i = 0; i < rows.Count; i += 3) VillageSheet.Above(rows.Skip(i).Take(3).Select(r => VillageSheet.Beside(r)).ToArray()).Save(Path.Combine(folder, $"from-{Offs[i / 3]:0}m.png"));
        Signs();
        return 0;
    }

    static void Said(SettlementPlan village, List<YardThing> yard, List<DrawnBoat> everyday, List<DrawnBoat> hauled)
    {
        var doors = village.buildings.Where(h => !h.AFrame).ToList();
        Console.WriteLine($"by day: {everyday.Count(b => !b.keelUp)} boats on the shingle and {everyday.Count(b => b.keelUp)} old ones keel up already; {yard.Count(t => t.kind == ThingKind.Washline)} washing lines; {yard.Count(t => t.kind is ThingKind.NetHeap or ThingKind.NetFloat or ThingKind.CrabPot or ThingKind.FishBasket or ThingKind.Oar)} pieces of gear in the yards and {village.things.Count(t => t.kind is QuarterThing.Pot or QuarterThing.NetHeap or QuarterThing.Basket or QuarterThing.Crate or QuarterThing.Coil or QuarterThing.Oars)} laid by the plan; doors the game leaves open {doors.Count(VillageDrawn.StandsOpen)} of {doors.Count}; chimneys {village.buildings.Count(h => h.chimney)}, smoking {village.buildings.Count(h => VillageDrawn.Smokes(h, false))}");
        var open = everyday.Where(b => !b.keelUp).OrderByDescending(b => b.length).ToList();
        var turned = hauled.Skip(everyday.Count(b => b.keelUp)).ToList();
        for (int i = 0; i < open.Count; i++)
            Console.WriteLine($"  a boat of {open[i].length:0.0} m from {Height(open[i].at.x, open[i].at.y):0.0} m over the sea to {Height(turned[i].at.x, turned[i].at.y):0.0}, {Vector2.Distance(open[i].at, turned[i].at):0} m{(turned[i].keelUp ? "" : ": NO ROOM, left where it lay")}");
    }

    static (int pixels, int spots, int wide, int high) Changed(VillageSheet a, VillageSheet b)
    {
        var diff = new bool[a.width * a.height];
        int pixels = 0;
        for (int y = 0; y < a.height; y++)
            for (int x = 0; x < a.width; x++)
            {
                var p = a.Get(x, y);
                var q = b.Get(x, y);
                float d = Mathf.Max(Mathf.Abs(p.r - q.r), Mathf.Max(Mathf.Abs(p.g - q.g), Mathf.Abs(p.b - q.b)));
                if (d < Told) continue;
                diff[y * a.width + x] = true;
                pixels++;
            }
        int spots = 0, most = 0, wide = 0, high = 0;
        var stack = new Stack<int>();
        for (int k = 0; k < diff.Length; k++)
        {
            if (!diff[k]) continue;
            int x0 = int.MaxValue, x1 = -1, y0 = int.MaxValue, y1 = -1, n = 0;
            stack.Push(k);
            diff[k] = false;
            while (stack.Count > 0)
            {
                int c = stack.Pop(), x = c % a.width, y = c / a.width;
                n++;
                x0 = Math.Min(x0, x);
                x1 = Math.Max(x1, x);
                y0 = Math.Min(y0, y);
                y1 = Math.Max(y1, y);
                for (int j = Math.Max(0, y - 1); j <= Math.Min(a.height - 1, y + 1); j++)
                    for (int i = Math.Max(0, x - 1); i <= Math.Min(a.width - 1, x + 1); i++)
                        if (diff[j * a.width + i]) { diff[j * a.width + i] = false; stack.Push(j * a.width + i); }
            }
            if (n >= 4) spots++;
            if (n <= most) continue;
            most = n;
            wide = x1 - x0 + 1;
            high = y1 - y0 + 1;
        }
        return (pixels, spots, wide, high);
    }

    static void Signs()
    {
        var pace = PaceSettings.Default;
        var found = new List<(double first, double grey, double towers)>();
        var lines = new string[4];
        System.Threading.Tasks.Parallel.For(0, 4, i =>
        {
            int seed = i + 1;
            var place = World.Near(World.HomeCentre + new Vector2(20000f, -9000f), World.HomeCentre);
            var storms = WeatherAhead.Storms(seed, place, 3600.0, 6 * 3600.0, pace, 20.0);
            foreach (var s in storms)
            {
                if (double.IsNaN(s.arrives)) continue;
                var at = WeatherAhead.SignsBefore(seed, place, s.arrives, pace, 1800.0, 20.0);
                lock (found) found.Add(((s.arrives - at.First) / 60.0, (s.arrives - at.mid) / 60.0, (s.arrives - at.towers) / 60.0));
            }
            lines[i] = $"seed {seed}: {storms.Count} storms in 6 hours of play";
        });
        double Mid(IEnumerable<double> all)
        {
            var l = all.Where(v => !double.IsNaN(v)).OrderBy(v => v).ToList();
            return l.Count == 0 ? double.NaN : l[l.Count / 2];
        }
        Console.WriteLine();
        Console.WriteLine($"the sky's own warning at a place 22 km from home: {string.Join("; ", lines)}");
        Console.WriteLine($"  of {found.Count} storms, minutes before the storm (the middle one): the first sign {Mid(found.Select(f => f.first)):0.0}, the grey veil {Mid(found.Select(f => f.grey)):0.0}, the towers {Mid(found.Select(f => f.towers)):0.0}; storms with no sign at all {found.Count(f => double.IsNaN(f.first))}");
    }
}

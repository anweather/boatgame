// The fjord town's homes as they are furnished (FjordHomes): who lives in each, what is only theirs, the places to sleep, what it wants and does not hold, its triangles inside, and for one home by name where its things and its people are; fjord-homes [name].
using System;
using System.Linq;

[PlaceTool("fjord-homes")]
public static class FjordHomesTool
{
    public static int Run(string[] args)
    {
        var place = PlaceList.Find(FjordTown.Key);
        int all = 0, most = 0, wanting = 0;
        foreach (var b in place.Plan.buildings.Where(b => FjordHomes.Furnishes(b) && b.kit != null && (args.Length < 2 || b.household.name == args[1])))
        {
            var who = FjordHousehold.Of(b.household.name);
            var r = FjordTownKit.Make(b, CottageDress.Below(b, place.Ground.Height));
            int inside = r.grown.Where(g => g.within).Sum(g => g.triangles.Count / 3) + r.within.Sum(s => s.tris);
            var wants = r.storeys.SelectMany(s => s.wanting).ToList();
            foreach (var l in r.Leaves.Where(l => l.opens < 80f))
            {
                float clear = Math.Min(l.ClearTo(l.Near(r)), KitLeaf.Most);
                l.Reached(out var from, out var to);
                Console.WriteLine($"grown lets it to {l.GrownClearTo(KitLeaf.GrownNear(r, from, to)):0}, its door at {r.doors[0].at}");
                l.opens = clear;
                l.Bounds(clear, out var lo, out var hi);
                wants.Add($"its door opens to {clear:0} hinged {(l.side > 0 ? "left" : "right")} (first {TimberParts.FirstHinge(r.seed)}), then meets {l.FirstHit(l.Near(r), clear + KitLeaf.Step) ?? "nothing"}; it lies {lo} to {hi}, in the rooms {string.Join(" ", r.rooms.Where(q => hi.x > q.lo.x - 0.3f && lo.x < q.hi.x + 0.3f && hi.z > q.lo.z - 0.3f && lo.z < q.hi.z + 0.3f).Select(q => $"{q.lo} {q.hi}"))}");
            }
            all += inside;
            most = Math.Max(most, inside);
            wanting += wants.Count;
            Console.WriteLine($"{b.household.name}, {b.kit} {b.wide:0.0} x {b.deep:0.0}, eaves {b.eaves:0.0}, rise {b.rise:0.0}: {who.living}, {who.people} people, {r.rests.Where(q => q.lying).Sum(q => q.takes)} beds, {r.storeys.Count} rooms, {r.ladders.Count} ladders, {inside} triangles; {who.own}{string.Concat(wants.Select(w => $"\n    WANTS {w}"))}");
            if (args.Length > 1) foreach (var q in r.rooms) Console.WriteLine($"  a clear room {q.lo} to {q.hi}");
            if (args.Length > 1) foreach (var s in r.storeys) Console.WriteLine($"  {s.lo} to {s.hi}: {string.Join(", ", s.stands.Select(q => $"{q.what} {q.at.x:0.0},{q.at.z:0.0}"))}");
            if (args.Length > 1)
            {
                var (corner, turn) = MadePlace.Upright(b);
                foreach (var hour in new[] { PlaceHour.Dawn, PlaceHour.Noon, PlaceHour.Dusk })
                    foreach (var p in FjordFolk.Of(hour).Where(p => p.home == b.household.name))
                    {
                        var q = UnityEngine.Quaternion.Inverse(turn) * (p.person.at - corner);
                        Console.WriteLine($"  {hour} {p.does}: {q.x:0.0},{q.y:0.0},{q.z:0.0} facing {p.person.turn - b.Turn:0}");
                    }
            }
        }
        Console.WriteLine($"{all} triangles in all, {most} at most, {wanting} things wanted");
        return 0;
    }
}

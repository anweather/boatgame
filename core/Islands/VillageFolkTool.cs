// The villages' people counted (#578, OrdinaryDay): `village-folk <key ...>` prints, for each village and hour, how many are out, at what, and how many have nobody within three metres of them; with `eyes` first, where to stand to see most of them at once by day and at supper, as views for the kit bench (`village-folk eyes <key ...>`), and where to stand before its supper and before those who wait for the rain to be over (`village-folk supper <key ...>`: the eye, what it looks at, the fire).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class VillageFolkTool
{
    public static int Run(string[] args)
    {
        if (args.Length > 1 && args[1] == "eyes") return Eyes(args.Skip(2).ToArray());
        if (args.Length > 1 && args[1] == "supper") return Supper(args.Skip(2).ToArray());
        foreach (string key in args.Skip(1))
        {
            var place = PlaceList.Find(key);
            Console.WriteLine($"{key}: {place.Plan.buildings.Count} buildings, {place.Plan.buildings.Count(b => b.household.lived)} lived in, {place.Plan.boats.Count} boats, {place.Plan.racks.Count} racks, {place.Plan.things.Count} things");
            foreach (PlaceHour hour in Enum.GetValues(typeof(PlaceHour)))
            {
                var all = place.folk(hour).ToList();
                Console.WriteLine($"  {hour}: {all.Count} out, {all.Count(p => all.Count(o => (o.at - p.at).magnitude < 3f) == 1)} alone; " + string.Join(", ", all.GroupBy(p => place.wears(p).act ?? p.pose.ToString()).OrderByDescending(g => g.Count()).Select(g => $"{g.Count()} {g.Key}")));
                var clock = System.Diagnostics.Stopwatch.StartNew();
                var (runs, dry) = place.inTheRain(hour);
                var waits = Enumerable.Range(0, all.Count).Where(i => runs[i] is { open: false, indoors: false }).Select(i => runs[i].path[^1]).Concat(Enumerable.Range(0, all.Count).Where(i => dry[i]).Select(i => all[i].at)).ToList();
                var ways = runs.Where(r => r is { open: false, indoors: false }).Select(r => FootWays.Metres(r.path)).ToList();
                Console.WriteLine($"    in the rain: {ways.Count} run {(ways.Count > 0 ? ways.Average() : 0f):0} m, at most {ways.DefaultIfEmpty(0f).Max():0}, {dry.Count(d => d)} dry already, {runs.Count(r => r is { open: true })} get up, {runs.Count(r => r is { indoors: true })} go in at a door, {all.Count - runs.Count(r => r != null) - dry.Count(d => d)} go on; {waits.Count(w => waits.Count(o => (o - w).magnitude < RainRuns.Together) == 1)} of {waits.Count} wait alone ({clock.Elapsed.TotalSeconds:0.0} s)");
                clock.Restart();
                var visits = all.Select(place.lives).Where(p => p.visit != null).ToList();
                if (visits.Count > 0) Console.WriteLine($"    {visits.Count(v => v.visit.way != null)} of {visits.Count} have a way to a door, {visits.Where(v => v.visit.way != null).Select(v => FootWays.Metres(v.visit.way)).DefaultIfEmpty(0f).Average():0} m ({clock.Elapsed.TotalSeconds:0.0} s)");
                if (all.Count > 0) Console.WriteLine("    " + string.Join(" ", all.Take(8).Select(p => FormattableString.Invariant($"{p.at.x:0.0}:{p.at.z:0.0}:{p.at.y:0.0}"))));
            }
            foreach (var s in place.suppers()) Console.WriteLine(FormattableString.Invariant($"  supper: {s.kind} at {s.at.x:0.0}:{s.at.z:0.0}:{s.at.y:0.0} turned {s.turn:0}, {s.round:0.0} round"));
        }
        return 0;
    }

    static int Eyes(string[] keys)
    {
        foreach (string key in keys)
        {
            var place = PlaceList.Find(key);
            var room = new StandingRoom(place.Plan, place.Ground, key is "hulk-landing" or "rookery-landing" ? place.Heights : null);
            foreach (var hour in new[] { PlaceHour.Noon, PlaceHour.Dusk })
            {
                var all = place.folk(hour).ToList();
                var best = all.SelectMany(p => Enumerable.Range(0, 24).SelectMany(k => new[] { 4f, 5f, 6.5f }.Select(r => (at: new Vector2(p.at.x, p.at.z), eye: new Vector2(p.at.x + r * Mathf.Sin(k * Mathf.PI / 12f), p.at.z + r * Mathf.Cos(k * Mathf.PI / 12f)))))).Where(v => room.Free(v.eye) && Mathf.Abs(room.Floor(v.eye) - room.Floor(v.at)) < 1f).OrderByDescending(v => Seen(room, all, v.eye, v.at)).First();
                float Over(Vector2 p) => room.Floor(p) - Mathf.Max(place.Plan.DeckAt(p), place.Ground.Water, place.Ground.Height(p.x, p.y));
                float floor = Over(best.eye), to = Over(best.at);
                Console.WriteLine(FormattableString.Invariant($"{{\"name\": \"{key}-{hour.ToString().ToLowerInvariant()}\", \"key\": \"{key}\", \"eye\": [{best.eye.x:0.00}, {floor + 1.6f:0.00}, {best.eye.y:0.00}], \"at\": [{best.at.x:0.00}, {to + 1.0f:0.00}, {best.at.y:0.00}], \"hour\": \"{hour.ToString().ToLowerInvariant()}\"}}"));
            }
        }
        return 0;
    }

    static int Supper(string[] keys)
    {
        foreach (string key in keys)
        {
            var place = PlaceList.Find(key);
            var room = new StandingRoom(place.Plan, place.Ground, key is "hulk-landing" or "rookery-landing" ? place.Heights : null);
            float Over(Vector2 p) => room.Floor(p) - Mathf.Max(place.Plan.DeckAt(p), place.Ground.Water, place.Ground.Height(p.x, p.y));
            var all = place.folk(PlaceHour.Dusk).ToList();
            var fire = place.suppers().First(s => s.kind == SupperKind.Fire).at;
            var middle = place.suppers()[0].at;
            void Say(string what, Vector2 at, IEnumerable<Vector3> seen, float from, float to, Vector2? out_ = null)
            {
                var people = seen.ToList();
                var eye = Enumerable.Range(0, 36).SelectMany(k => new[] { from, (from + to) * 0.5f, to }.Select(r => at + new Vector2(Mathf.Sin(k * Mathf.PI / 18f), Mathf.Cos(k * Mathf.PI / 18f)) * r)).Where(e => room.Free(e) && Mathf.Abs(room.Floor(e) - room.Floor(at)) < 1.2f && (out_ is not { } way || Vector2.Dot((e - at).normalized, way) > 0.6f)).OrderByDescending(e => people.Count(p => new Vector2(p.x, p.z) is var q && (q - e).magnitude > 2f && Enumerable.Range(1, 10).All(i => i / 11f * (q - e).magnitude > (q - e).magnitude - 0.8f || room.Free(Vector2.Lerp(e, q, i / 11f), 0.1f))) - 0.1f * (e - at).magnitude).Select(e => (Vector2?)e).FirstOrDefault();
                if (eye is { } best) Console.WriteLine(FormattableString.Invariant($"{key} {what} {best.x:0.00},{Over(best) + 1.55f:0.00},{best.y:0.00} {at.x:0.00},{Over(at) + 0.8f:0.00},{at.y:0.00} {fire.x:0.00},{fire.y + 0.5f:0.00},{fire.z:0.00} {people.Count}"));
            }
            Say("supper", new Vector2(middle.x, middle.z), all.Where(p => (p.at - middle).magnitude < 4f).Select(p => p.at), 3.6f, 5.4f);
            foreach (var (name, hour) in new[] { ("rain", PlaceHour.Dusk), ("noonrain", PlaceHour.Noon) })
            {
                var runs = place.inTheRain(hour).runs.Where(r => r is { open: false, indoors: false }).ToList();
                if (runs.Count == 0) continue;
                var most = runs.OrderByDescending(r => runs.Count(o => (o.path[^1] - r.path[^1]).magnitude < 2.4f) - 0.01f * (r.path[^1] - fire).magnitude).First();
                var some = runs.Where(o => (o.path[^1] - most.path[^1]).magnitude < 2.4f).ToList();
                var at = some.Aggregate(Vector3.zero, (t, o) => t + o.path[^1]) / some.Count;
                float a = most.faces * Mathf.Deg2Rad;
                Say(name, new Vector2(at.x, at.z), some.Select(o => o.path[^1]), 3.6f, 5.2f, new Vector2(Mathf.Sin(a), Mathf.Cos(a)));
            }
        }
        return 0;
    }

    static float Seen(StandingRoom room, List<PlacePerson> all, Vector2 eye, Vector2 at)
    {
        float sum = 0f;
        foreach (var p in all)
        {
            Vector2 to = new Vector2(p.at.x, p.at.z) - eye;
            float far = to.magnitude;
            if (Mathf.Abs(p.at.y - room.Floor(eye)) > 1f && far < 15f || Mathf.Abs(p.at.y - room.Floor(at)) > 1f && far < 15f || far > 26f || far < 2.5f || Vector2.Angle(to, at - eye) > 38f) continue;
            bool clear = Enumerable.Range(1, 12).All(i => i / 13f * far > far - 0.7f || room.Free(eye + to * (i / 13f), 0.1f));
            if (clear) sum += 1f / Mathf.Max(3f, far);
        }
        return sum;
    }
}

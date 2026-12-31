// The villages' people counted (#578, OrdinaryDay): `village-folk <key ...>` prints, for each village and hour, how many are out, at what, and how many have nobody within three metres of them; with `eyes` first, where to stand to see most of them at once by day and at supper, as views for the kit bench (`village-folk eyes <key ...>`).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class VillageFolkTool
{
    public static int Run(string[] args)
    {
        if (args.Length > 1 && args[1] == "eyes") return Eyes(args.Skip(2).ToArray());
        foreach (string key in args.Skip(1))
        {
            var place = PlaceList.Find(key);
            Console.WriteLine($"{key}: {place.Plan.buildings.Count} buildings, {place.Plan.buildings.Count(b => b.household.lived)} lived in, {place.Plan.boats.Count} boats, {place.Plan.racks.Count} racks, {place.Plan.things.Count} things");
            foreach (PlaceHour hour in Enum.GetValues(typeof(PlaceHour)))
            {
                var all = place.folk(hour).ToList();
                Console.WriteLine($"  {hour}: {all.Count} out, {all.Count(p => all.Count(o => (o.at - p.at).magnitude < 3f) == 1)} alone; " + string.Join(", ", all.GroupBy(p => place.wears(p).act ?? p.pose.ToString()).OrderByDescending(g => g.Count()).Select(g => $"{g.Count()} {g.Key}")));
                if (all.Count > 0) Console.WriteLine("    " + string.Join(" ", all.Take(8).Select(p => FormattableString.Invariant($"{p.at.x:0.0}:{p.at.z:0.0}:{p.at.y:0.0}"))));
            }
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

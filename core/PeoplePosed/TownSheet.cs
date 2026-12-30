// The people of a town kept in a file, for a sheet (#566): so many of one hour as the town puts them, today's plain figures (PersonBody) or in their own clothes (TownDress), each in their own pose, set side by side in rows since the town round them is not drawn.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class TownSheet
{
    public static int Write(string key, string how, string to)
    {
        var place = PlaceList.All.First(p => p.key == key);
        string city = TownDress.Of(key);
        var folk = place.folk(PlaceHour.Noon).Concat(place.folk(PlaceHour.Dusk)).GroupBy(p => p.pose).SelectMany(g => g.Take(4)).Where(p => p.pose != PlacePose.Sleep && p.pose != PlacePose.Swim).OrderBy(p => p.number * 7919 % 101).Take(12).ToList();
        var corners = new List<(Vector3 at, Vector3 way, Color32 colour)>();
        var set = folk.Select((p, i) => new PlacePerson(new Vector3((i % 6 - 2.5f) * 0.95f + i / 6 * 0.45f - 0.22f, i / 6 * 0.42f + (PlacePerson.Seated(p.pose) ? 0.43f : 0f), i / 6 * 1.15f), 180f + 25f * Mathf.Sin(i * 2.4f), p.pose, p.number, p.tall, p.cloth, p.old, p.dress)).ToList();
        int counted;
        if (how == "today")
        {
            foreach (var p in set)
            {
                var skins = new PersonSkins();
                place.body(p, skins, p.pose is PlacePose.Walk or PlacePose.Carry ? 1f : float.NaN);
                foreach (var s in skins.all.Values)
                    foreach (int t in s.triangles) corners.Add((s.vertices[t], s.normals[t], s.colour));
            }
            counted = corners.Count / 3;
        }
        else
        {
            var w = new CityWardrobe(File.ReadAllBytes(CityFolkPosed.Kept(city)));
            var asked = set.Select((p, i) => TownDress.Asked(p, place, p.pose is PlacePose.Walk or PlacePose.Carry, TownDress.Who(p, false) + 1000003 * i)).ToList();
            var cuts = TownDress.Cuts(w, new[] { asked });
            for (int i = 0; i < asked.Count; i++)
            {
                var p = asked[i];
                p.cut = cuts[p.who];
                asked[i] = p;
            }
            var now = new List<FolkNow>();
            new CityFolk(w).Now(asked, 3.0, new Vector3(0f, 1.6f, -3f), now);
            var posed = new CityFolkPosed(w, true);
            foreach (var f in now)
            {
                posed.Lay(f, FolkLevel.Near, (a, n, c) => corners.Add((a, n, c)));
                Console.WriteLine($"  {w.builds[f.build].outfit}: {f.now.act.name}");
            }
            counted = posed.triangles;
        }
        CitySheet.Kept(to, corners);
        Console.WriteLine($"{key} {how}: {counted} triangles, {counted / Mathf.Max(1, set.Count)} each");
        return 0;
    }
}

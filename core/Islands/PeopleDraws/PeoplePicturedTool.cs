// The island tool's `people-pictured <folder>` (#607): the triangles of the people and their things at three places as they were drawn before (CityFolkPosed, person by person) and as the card is handed them now (CrowdRead), a village's supper from its fire and from 11, 25 and 60 m, the same village under its eaves in the rain and a great city's market, for tools/people-draws/pictures.py to draw beside each other.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

[PlaceTool("people-pictured")]
public static class PeoplePicturedTool
{
    static readonly Vector3 wind = new(0.62f, 0f, 0.4f);

    public static int Run(string[] args)
    {
        string folder = args[1];
        Directory.CreateDirectory(folder);
        var views = new List<string>();
        foreach (string key in args.Length > 2 ? args.Skip(2).ToArray() : new[] { "supper", "eaves", "city" })
        {
            var p = PeoplePlace.Of(key);
            var packed = new CityPacked(p.wardrobe, p.towns);
            var posed = new CityFolkPosed(p.wardrobe, p.towns);
            Vector3 at = p.eye + p.ahead, back = -p.ahead.normalized;
            foreach (float metres in key == "supper" ? new[] { p.ahead.magnitude, 11f, 25f, 60f } : new[] { p.ahead.magnitude })
            {
                p.eye = at + back * metres + (metres > 8f ? Vector3.up * (0.12f * metres) : Vector3.zero);
                p.ahead = at - p.eye;
                string name = key + (metres > 8f && key == "supper" ? "-" + metres.ToString("0", CultureInfo.InvariantCulture) : "");
                Kept(Path.Combine(folder, name + ".before"), Before(p, posed), at);
                Kept(Path.Combine(folder, name + ".now"), Now(p, packed), at);
                Vector3 eye = p.eye - at;
                views.Add(FormattableString.Invariant($"{name} {eye.x} {eye.y} {eye.z} {(metres > 8f && key == "supper" ? 2f * Mathf.Atan(2.6f / metres) * Mathf.Rad2Deg : 60f)} {p.toLight.x} {p.toLight.y} {p.toLight.z}"));
            }
        }
        File.WriteAllLines(Path.Combine(folder, "views.txt"), views);
        Console.WriteLine(string.Join("\n", views));
        return 0;
    }

    static List<(Vector3 at, Vector3 way, Color32 colour)> Before(PeoplePlace p, CityFolkPosed posed)
    {
        var all = new List<(Vector3, Vector3, Color32)>();
        (posed.wind, posed.clock) = (wind, 0.0);
        int near = 0;
        foreach (var f in p.now)
        {
            float metres = (f.now.at - p.eye).magnitude;
            if (metres > SmallLevels.PeopleShownTo) continue;
            var level = CityFolk.LevelOf(metres, near, null);
            if (level == FolkLevel.Near) near++;
            posed.Lay(f, level, (a, n, c) => all.Add((a, n, c)), level == FolkLevel.Near ? new FolkFace(f.who).Step(400.0, f.now.act.speaks, f.now.act.look == FaceShape.Blink) : default);
        }
        for (int k = 0; k < p.suppers.Count; k++)
        {
            var turn = Quaternion.Euler(0f, p.laidAt[k].turn, 0f);
            for (int i = 0; i < p.suppers[k].points.Count; i++) all.Add((p.laidAt[k].at + turn * p.suppers[k].points[i], turn * p.suppers[k].normals[i], p.suppers[k].colours[i]));
        }
        return all;
    }

    static List<(Vector3 at, Vector3 way, Color32 colour)> Now(PeoplePlace p, CityPacked packed)
    {
        var drapes = new CloakBake[packed.outfits.Length];
        var laid = PeopleDrawsTool.Laid(p, packed, p.Sight, drapes);
        var pages = packed.outfits.Select(o => o.bake).ToArray();
        var all = new CrowdRead(laid.people, pages, packed.colours, packed.wide).Of(CrowdSet.Picture);
        all.AddRange(new CrowdRead(laid.nearest, pages, packed.colours, packed.wide).Of(CrowdSet.Picture, true));
        all.AddRange(new CrowdRead(laid.cloaks, pages, packed.cloakColours, CloakSheet.Squares, drapes) { wind = wind }.Of(CrowdSet.Picture));
        all.AddRange(CrowdRead.Of(laid.things));
        return all;
    }

    static void Kept(string to, List<(Vector3 at, Vector3 way, Color32 colour)> corners, Vector3 middle)
    {
        using var b = new BinaryWriter(File.Create(to));
        b.Write(corners.Count);
        foreach (var (a, n, c) in corners)
        {
            var o = a - middle;
            foreach (float v in new[] { o.x, o.y, o.z, n.x, n.y, n.z }) b.Write(v);
            foreach (byte v in new[] { c.r, c.g, c.b, (byte)255 }) b.Write(v);
        }
    }
}

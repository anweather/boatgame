// The island tool's `people-handed <folder> [supper eaves]` (#607): all the card is handed for the people of a place, as files, with where C# says each corner comes to (CrowdRead), so that the crowd's own shader can be asked the same (tools/people-draws/shader.mjs). A line of the list a crowd: its name, its shader's words, corners, rows, pages and their size, the picture of colours.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

[PlaceTool("people-handed")]
public static class PeopleHandedTool
{
    static readonly Vector3 wind = new(0.62f, 0f, 0.4f);
    const float Clock = 3.7f;

    public static int Run(string[] args)
    {
        string folder = args[1];
        Directory.CreateDirectory(folder);
        var list = new List<string>();
        foreach (string key in args.Length > 2 ? args.Skip(2).ToArray() : new[] { "supper", "eaves" })
        {
            var p = PeoplePlace.Of(key);
            var packed = new CityPacked(p.wardrobe, p.towns);
            var drapes = new CloakBake[packed.outfits.Length];
            var laid = PeopleDrawsTool.Laid(p, packed, default, drapes);
            var pages = packed.outfits.Select(o => o.bake).ToArray();
            void Say(string name, string words, CrowdTogether crowd, bool faces, CloakBake[] cloaks)
            {
                if (crowd.Drawn(CrowdSet.Picture).count == 0) return;
                var read = new CrowdRead(crowd, pages, cloaks != null ? packed.cloakColours : packed.colours, cloaks != null ? CloakSheet.Squares : packed.wide, cloaks) { wind = wind, clock = Clock };
                var (corners, face) = read.Handed(faces);
                File.WriteAllBytes(Path.Combine(folder, name + ".corners"), MemoryMarshal.AsBytes(corners.AsSpan()).ToArray());
                if (faces) File.WriteAllBytes(Path.Combine(folder, name + ".faces"), MemoryMarshal.AsBytes(face.AsSpan()).ToArray());
                File.WriteAllBytes(Path.Combine(folder, name + ".rows"), MemoryMarshal.AsBytes(crowd.rows.AsSpan()).ToArray());
                var books = cloaks != null ? cloaks.Select(c => c == null ? (new ushort[0], 0, 0) : (c.flat, c.Width, c.Count)).ToArray() : pages.Select(b => (b.halves, b.Width, b.rows)).ToArray();
                int wide = books.Max(b => b.Item2), high = books.Max(b => b.Item3);
                var book = new ushort[wide * high * books.Length * 4];
                for (int k = 0; k < books.Length; k++)
                    for (int row = 0; row < books[k].Item3; row++) Array.Copy(books[k].Item1, row * books[k].Item2 * 4, book, (k * high + row) * wide * 4, books[k].Item2 * 4);
                File.WriteAllBytes(Path.Combine(folder, name + ".book"), MemoryMarshal.AsBytes(book.AsSpan()).ToArray());
                var want = read.Corners(CrowdSet.Picture, faces).SelectMany(c => new[] { c.Key, c.Value.at.x, c.Value.at.y, c.Value.at.z, c.Value.way.x, c.Value.way.y, c.Value.way.z, 0f }).ToArray();
                File.WriteAllBytes(Path.Combine(folder, name + ".want"), MemoryMarshal.AsBytes(want.AsSpan()).ToArray());
                list.Add(string.Join(" ", name, words, corners.Length, crowd.Rows, wide, high, books.Length));
            }
            Say(key + "-people", "NONE", laid.people, false, null);
            Say(key + "-nearest", "CROWD_FACE", laid.nearest, true, null);
            Say(key + "-cloaks", "CROWD_CLOAK", laid.cloaks, false, drapes);
        }
        list.Add(string.Format(CultureInfo.InvariantCulture, "wind {0} {1} {2} {3}", wind.x, wind.y, wind.z, Clock));
        File.WriteAllLines(Path.Combine(folder, "list.txt"), list);
        Console.WriteLine(string.Join("\n", list));
        return 0;
    }
}

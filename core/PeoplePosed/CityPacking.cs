// A great city's people packed into the one file the game reads (#562, CityWardrobe): its outfits from People/Cities, the figures whole from a folder city_game.py wrote; the hat laid over the hair, a load on the head made the hat of whoever carries one, the fingers half shut and a small smile put into the figures, and the two lighter figures made of the crowd's own (PersonLess).
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using UnityEngine;

public static class CityPacking
{
    const float Curl = 0.7f, Smiles = 0.35f;
    const int NearMost = 4100, MiddleMost = 1250;

    static PersonShape Faced(PersonShape to, PersonShape from)
    {
        foreach (string face in FolkFace.Shapes)
            if (from.shapes.TryGetValue(face, out var moved)) to.shapes[face] = moved;
        return to;
    }

    public static PersonShape Lively(PersonShape shape, PersonFrame frame)
    {
        var points = (Vector3[])shape.points.Clone();
        if (shape.parts.Contains(PersonPiece.Hat)) shape.Moved(points, PersonShape.UnderHat, 1f);
        shape.Moved(points, "Smile", Smiles);
        var pose = new PersonPose(frame);
        for (int b = PersonBones.FirstFinger; b < PersonBones.Count; b++)
        {
            int side = PersonBones.SideOf(b), row = (b - PersonBones.FirstFinger) / 2;
            pose.turned[b] = PersonTurns.About(Vector3.Cross(frame.points[side], frame.faces[side]).normalized, Curl * (row >= 12 ? 0.35f : row % 3 == 0 ? 1.15f : row % 3 == 1 ? 1.35f : 0.9f));
        }
        points = shape.Laid(pose.Solve(), points);
        var seated = new Vector3[points.Length];
        shape.Moved(seated, PersonShape.Seated, 1f);
        return new PersonShape(shape.name, points, shape.bones, shape.weights, shape.corners, shape.planes, shape.colours, Loaded(shape), seated);
    }

    static PersonPiece[] Loaded(PersonShape s)
    {
        if (s.parts.Contains(PersonPiece.Hat)) return s.parts;
        float High(int f) => (s.points[s.corners[f * 3]].y + s.points[s.corners[f * 3 + 1]].y + s.points[s.corners[f * 3 + 2]].y) / 3f;
        float crown = Enumerable.Range(0, s.Triangles).Where(f => s.parts[f] == PersonPiece.Skin).Max(High) - 0.03f;
        return s.parts.Select((part, f) => part == PersonPiece.Rest && High(f) > crown ? PersonPiece.Hat : part).ToArray();
    }

    public static byte[] From(string people, string near, string city)
    {
        string own = Path.Combine(people, "Cities");
        var lines = File.ReadAllLines(Path.Combine(own, "people.txt"));
        var bodies = new StringBuilder();
        bool ours = false;
        foreach (string l in File.ReadLines(Path.Combine(own, "bodies.txt")))
        {
            if (l.StartsWith("body ")) ours = l.StartsWith("body " + city + "-");
            if (ours) bodies.Append(l).Append('\n');
        }
        var frames = PersonFrame.Read(bodies.ToString());
        using var all = new MemoryStream();
        using (var small = new DeflateStream(all, CompressionLevel.SmallestSize, true))
        using (var w = new BinaryWriter(small, Encoding.UTF8))
        {
            void Bytes(byte[] b)
            {
                w.Write(b.Length);
                w.Write(b);
            }
            w.Write(city);
            string stuff = File.ReadLines(Path.Combine(own, "stuffs.txt")).First(l => l.StartsWith(city + "\t"));
            var stuffs = new CityCloaks(stuff);
            w.Write(stuff);
            w.Write(string.Join("\n", lines.Where((l, i) => i == 0 || l.Split('\t')[2].StartsWith(city + "-"))));
            w.Write(bodies.ToString());
            var moves = CityActs.All.Concat(CityActs.InTowns).Select(a => a.move).Where(m => m != null).Append("Stand").Append("Hark").Distinct().OrderBy(m => m, StringComparer.Ordinal).ToArray();
            w.Write(moves.Length);
            var kept = new PersonMoves();
            foreach (string m in moves)
            {
                w.Write(m);
                byte[] move = File.ReadAllBytes(Path.Combine(people, "Moves", m + ".bytes"));
                kept.Add(m, move);
                Bytes(move);
            }
            var names = Directory.GetFiles(own, city + "-*.bytes").Select(Path.GetFileNameWithoutExtension).OrderBy(n => n, StringComparer.Ordinal).ToArray();
            w.Write(names.Length);
            foreach (string name in names)
            {
                PersonShape Read(string folder, bool close) => PersonFeet.Mend(Lively(new PersonShape(name, File.ReadAllBytes(Path.Combine(folder, name + ".bytes"))), frames[name]), frames[name], close);
                var middle = Read(own, false);
                var whole = Faced(Read(near, true), new PersonShape(name, File.ReadAllBytes(Path.Combine(near, name + ".bytes"))));
                bool loaded = !new PersonShape(name, File.ReadAllBytes(Path.Combine(own, name + ".bytes"))).parts.Contains(PersonPiece.Hat);
                whole = PersonLess.Near(PersonSeen.Of(whole, frames[name], kept), frames[name], NearMost);
                middle = PersonLess.Of(PersonSeen.Of(middle, frames[name], kept), MiddleMost);
                var cloak = PersonCloak.Of(middle, frames[name], kept);
                w.Write(name);
                foreach (var s in new[] { whole, middle, PersonLess.Of(middle, CityWardrobe.Less), PersonLess.Afar(middle, frames[name], loaded), PersonLess.Of(PersonCloak.Over(middle, cloak, loaded, stuffs, Array.IndexOf(names, name)), CityWardrobe.Less) }) Bytes(s.Bytes());
                w.Write(loaded);
                Bytes(cloak.Bytes());
                var clad = new CityWardrobe.Build { name = name, frame = frames[name], cloak = cloak };
                clad.shapes[(int)FolkLevel.Middle] = middle;
                foreach (var s in new[] { whole, middle })
                {
                    var under = CloakUnder.Hidden(clad, kept, s);
                    Bytes(CloakUnder.Bits(CloakUnder.Hooded(clad, s, under)));
                    Bytes(CloakUnder.Bits(under));
                }
            }
        }
        return all.ToArray();
    }
}

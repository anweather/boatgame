// The fisher's file (Crossing/Rocks/SeaFolk) put together from the people's own: the fisher's two figures, that body's lines of bodies.txt, the moves Stand and Hark, and the rows of people.txt that wear the figure.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

public static class FisherPacked
{
    static byte[] Packed(IReadOnlyDictionary<string, byte[]> parts)
    {
        var into = new MemoryStream();
        using var to = new BinaryWriter(into);
        to.Write(parts.Count);
        foreach (var part in parts)
        {
            to.Write(part.Key);
            to.Write(part.Value.Length);
            to.Write(part.Value);
        }
        to.Flush();
        return into.ToArray();
    }

    public static void Write(string root)
    {
        string people = Path.Combine(root, "unity/Assets/Boat/People"), into = Path.Combine(root, "unity/Assets/Resources", SeaFolk.File + ".bytes");
        var bodies = File.ReadAllLines(Path.Combine(people, "bodies.txt")).SkipWhile(l => !l.StartsWith("body fisher ")).ToList();
        int end = bodies.FindIndex(1, l => l.StartsWith("body "));
        var rows = File.ReadAllLines(Path.Combine(people, "people.txt"));
        var kept = rows.Where((l, i) => i == 0 || l.Split('\t')[2] == "fisher");
        byte[] Text(IEnumerable<string> lines) => Encoding.ASCII.GetBytes(string.Join("\n", lines));
        var parts = new Dictionary<string, byte[]>
        {
            [SeaFolk.Near] = File.ReadAllBytes(Path.Combine(people, "Whole/fisher.bytes")),
            [SeaFolk.Far] = File.ReadAllBytes(Path.Combine(people, "Crowd/fisher.bytes")),
            [SeaFolk.Bodies] = Text(end < 0 ? bodies : bodies.Take(end)),
            [SeaFolk.People] = Text(kept),
        };
        foreach (string move in new[] { "Stand", "Hark" }) parts[SeaFolk.MoveMark + move] = File.ReadAllBytes(Path.Combine(people, "Moves", move + ".bytes"));
        File.WriteAllBytes(into, Packed(parts));
        var folk = new SeaFolk(File.ReadAllBytes(into));
        foreach (bool near in new[] { true, false })
        {
            var body = new FisherBody(folk, 7, near);
            Console.WriteLine($"a body {(near ? "near" : "far")}: {body.tris.Length / 3} triangles, {body.Corners} corners");
        }
        Console.WriteLine($"{into}: {new FileInfo(into).Length} bytes, {new SeaFolk(File.ReadAllBytes(into)).rows.All.Count} people");
    }
}

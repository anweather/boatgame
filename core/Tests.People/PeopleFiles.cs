// The people's own files as the tests read them: the moves, the bodies and the rows the game ships, and what the Python they come from got for them (core/Tests.People/python, written by docs/design/studies/149-figures/people/making/ingame.py).
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using NUnit.Framework;
using UnityEngine;

public static class PeopleFiles
{
    static string root;
    static PersonMoves moves;
    static Dictionary<string, PersonFrame> frames;

    public static string Root
    {
        get
        {
            if (root != null) return root;
            var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (d != null && !Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
            return root = d?.FullName ?? throw new DirectoryNotFoundException("unity/Assets/Boat/People");
        }
    }

    public static string Shipped(params string[] parts) => Path.Combine(Root, "unity", "Assets", "Boat", "People", Path.Combine(parts));

    public static string Python(string name) => Path.Combine(Root, "core", "Tests.People", "python", name);

    public static PersonMoves Moves
    {
        get
        {
            if (moves != null) return moves;
            var all = new PersonMoves();
            foreach (var f in Directory.GetFiles(Shipped("Moves"), "*.bytes")) all.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
            return moves = all;
        }
    }

    static readonly Dictionary<string, PersonShape> shapes = new();

    public static PersonShape Shape(string build)
    {
        lock (shapes) return shapes.TryGetValue(build, out var s) ? s : shapes[build] = new PersonShape(build, File.ReadAllBytes(Shipped("Crowd", build + ".bytes")));
    }

    public static Dictionary<string, PersonFrame> Frames => frames ??= PersonFrame.Read(File.ReadAllText(Shipped("bodies.txt")));

    public static IEnumerable<float[]> Lines(string file, string kind, int skip)
    {
        foreach (var line in File.ReadLines(Python(file)))
        {
            var w = line.Split(' ');
            if (w[0] != kind) continue;
            var v = new float[w.Length - skip];
            for (int i = 0; i < v.Length; i++) v[i] = float.Parse(w[i + skip], CultureInfo.InvariantCulture);
            yield return v;
        }
    }

    public static Vector3 V(BinaryReader r) => new(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());

    public static Quaternion Q(BinaryReader r) => PersonTurns.Whole(new Quaternion(r.ReadInt16(), r.ReadInt16(), r.ReadInt16(), r.ReadInt16()));

    public static float LoudAt(float t)
    {
        t += 0.0071f;
        return Mathf.Max(0f, Mathf.Sin(t * 17f) * 0.5f + 0.45f) * (t % 3f < 2f ? 1f : 0f) * (t > 4f && t < 5f ? 0.35f : 1f);
    }

    public static Vector2 WayAt(float t) => t < 1.01f ? Vector2.zero : t < 3.01f ? new Vector2(0.9f, 0.1f) : t < 6.01f ? new Vector2(-0.7f, -0.25f) : t < 8.01f ? new Vector2(1.6f, 0.5f) : new Vector2(0.1f, 0f);
}

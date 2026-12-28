// The flame a crew leaves with the people under the sea, for the deep bench's pictures (D67): with BENCH_BROUGHT naming a file of lines `<name> <x> <up> <z> <x> <up> <z> <words>` (the reef's own metres, a z written e9.6 being so far out from the wall there, the words BroughtPictured's) those are the eyes drawn, each with its things laid as one more piece of the quarter, a warm lamp at each lit glass, and the diving bell hanging at the first roofs with its air. Without the file nothing is other than it was.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class BroughtDeep
{
    static readonly string file = Environment.GetEnvironmentVariable("BENCH_BROUGHT");
    static readonly Dictionary<string, string> words = new();
    static readonly System.Text.RegularExpressions.Regex OutFromTheWall = new(@"([-\d.]+)/([-\d.]+)/e([-\d.]+)");

    static readonly DeepEyes.Eye[] eyes = file == null ? System.Array.Empty<DeepEyes.Eye>() : File.ReadAllLines(file).Where(l => l.Trim().Length > 0).Select(l =>
    {
        var w = l.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        float N(int i) => w[i][0] == 'e' ? DeepRock.Edge(N(i - 2)) + float.Parse(w[i].Substring(1), CultureInfo.InvariantCulture) : float.Parse(w[i], CultureInfo.InvariantCulture);
        if (w.Length > 7) words[w[0]] = OutFromTheWall.Replace(w[7], m => FormattableString.Invariant($"{m.Groups[1].Value}/{m.Groups[2].Value}/{DeepRock.Edge(float.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture)) + float.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture)}"));
        return new DeepEyes.Eye(w[0], new Vector3(N(1), N(2), N(3)), new Vector3(N(4), N(5), N(6)));
    }).ToArray();

    public static IEnumerable<DeepEyes.Eye> Or(IEnumerable<DeepEyes.Eye> usual) => file == null ? usual : eyes;

    static IEnumerable<Vector3> Flames() => At("glass", BroughtThings.GlassFlame);

    static IEnumerable<Vector3> At(string thing, Vector3 over) => words.Values.SelectMany(v => v.Split('+')).Where(w => w.StartsWith(thing + ":")).Select(w =>
    {
        var n = Array.ConvertAll(w.Split(':')[1].Split('/'), s => float.Parse(s, CultureInfo.InvariantCulture));
        return new Vector3(n[0], n[1], n[2]) + over;
    }).Distinct();

    public static DeepKept Lit(DeepKept kept)
    {
        if (file == null || eyes.Length == 0) return kept;
        kept.lamps = kept.lamps.Concat(Flames().Select(f => (f, new Vector3(1.7f, 0.72f, 0.2f))).Concat(At("points", Vector3.zero).Select(f => (f, new Vector3(1.1f, 1f, 0.5f))))).ToArray();
        var ride = new DeepRide();
        kept.solid.bells = kept.solid.bells.Append(ride.Air).ToArray();
        return kept;
    }

    public static DeepPiece In(DeepKept kept, DeepEyes.Eye e)
    {
        if (!words.TryGetValue(e.name, out var said)) return null;
        var d = BroughtPictured.Of(said, "PeakFolk");
        var corners = new List<DeepCorner>();
        var faces = new List<int>();
        var flames = Flames().ToArray();
        void Corner(Vector3 at, Vector3 way, Color32 colour)
        {
            var near = Beside(kept, at);
            float warm = flames.Sum(f => Mathf.Max(0f, Vector3.Dot(way, (f - at).normalized) * 0.7f + 0.3f) * 0.12f / (0.05f + (f - at).sqrMagnitude));
            byte Lit(byte was, float share) => (byte)Mathf.Clamp(was + 255f * share * warm, 0f, 255f);
            near = new Color32(Lit(near.r, 0.9f), Lit(near.g, 0.45f), Lit(near.b, 0.16f), near.a);
            corners.Add(new DeepCorner { at = at, way = DeepCorner.Way(way), colour = colour, light = near, what = new Color32(0, 0, 0, 0) });
        }
        foreach (var s in d.things)
        {
            Color32 c = KitMesh.ColourOf(s.look);
            int from = corners.Count;
            for (int i = 0; i < s.vertices.Count; i++) Corner(s.vertices[i], s.normals[i], c);
            faces.AddRange(s.triangles.Select(t => from + t));
        }
        foreach (var (at, way, colour) in d.people)
        {
            faces.Add(corners.Count);
            Corner(at, way, colour);
        }
        return new DeepPiece { corners = corners.ToArray(), faces = faces.ToArray() };
    }

    static Color32 Beside(DeepKept kept, Vector3 at)
    {
        var l = kept.AirAt(at);
        if (kept.solid.AirAt(at, out _)) l = new Vector4(0.42f, 0.2f, 0.09f, 0.12f);
        byte Of(float v) => (byte)Mathf.Clamp(Mathf.Sqrt(Mathf.Max(0f, v) * 0.25f) * 255f, 0f, 255f);
        return new Color32(Of(l.x), Of(l.y), Of(l.z), (byte)Mathf.Clamp(l.w * 255f, 0f, 255f));
    }
}

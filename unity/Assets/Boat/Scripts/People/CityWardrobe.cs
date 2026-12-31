using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using UnityEngine;

// One great city's people as the game keeps them (#562), read whole from one small file (Resources/CityFolk/<city>): its outfits (People/Cities), each as five figures, whole for close by, the crowd's own, one of Less triangles for across a square, one of a few for farther off, and one of Less triangles with its rain cloak on; how each is built, with the cloak they put on in the rain and which faces of the two nearest figures still show under it, its hood up or down; and the moves they need. Made by core/PeoplePosed (`city-kept`, CityPacking), never by hand. Of each outfit there are Looks people, in other skins and hair and in the dyes of their city (Dyes: a place has its colours, a person their own; whoever has a trade keeps one garment of its colour), the first Better of them in good cloth and the rest in cloth that is worn and faded.
public enum FolkLevel { Near, Middle, Less, Far, Cloaked }

public sealed class CityWardrobe
{
    public const string Flag = "-city-clothes", Folder = "CityFolk";
    public static bool On { get; } = CommandLine.Has(Flag);

    public const int Levels = 5, Looks = 8, Better = 5, Less = 430;
    const float Worn = 0.9f;

    static readonly (string theme, string own)[] named = { ("cliff", "rookery"), ("caps", "cap") };

    public static readonly string[] Cities = { "salt", "bone", "rookery", "hulks", "chalk", "cone", "giant", "stilt", "cap", "peak", "hollow", "fjord", "home" };

    public static string Of(string theme)
    {
        foreach (var (t, own) in named)
            if (t == theme) return own;
        return Array.IndexOf(Cities, theme) >= 0 ? theme : null;
    }

    public sealed class Build
    {
        public string name, outfit;
        public PersonFrame frame;
        public PersonAge age;
        public bool loaded, broad, hatted, caped;
        public float sole;
        public PersonShape cloak;
        public readonly int[][][] shows = new int[2][][];

        public int[] Shows(int level, bool hood) => shows[level][hood ? 0 : 1];

        public static int[] Read(byte[] hidden, int faces) => Enumerable.Range(0, faces).Where(f => (hidden[f / 8] >> f % 8 & 1) == 0).ToArray();
        public readonly PersonShape[] shapes = new PersonShape[Levels];
        public readonly PersonRow[] looks = new PersonRow[Looks];
    }

    public readonly string city;
    public readonly PeopleRows rows;
    public readonly CityCloaks cloaks;
    public readonly PersonMoves moves = new();
    public readonly List<Build> builds = new();

    public CityWardrobe(byte[] kept)
    {
        using var small = new DeflateStream(new MemoryStream(kept), CompressionMode.Decompress);
        using var r = new BinaryReader(small, Encoding.UTF8);
        city = r.ReadString();
        cloaks = new CityCloaks(r.ReadString());
        rows = new PeopleRows(r.ReadString(), "");
        var frames = PersonFrame.Read(r.ReadString());
        for (int n = r.ReadInt32(); n > 0; n--) moves.Add(r.ReadString(), r.ReadBytes(r.ReadInt32()));
        for (int n = r.ReadInt32(); n > 0; n--)
        {
            var b = new Build { name = r.ReadString() };
            b.outfit = b.name.Substring(city.Length + 1);
            b.frame = frames[b.name];
            b.caped = cloaks.Caped(b.outfit);
            b.age = rows.Model(b.name).Age;
            for (int l = 0; l < Levels; l++) b.shapes[l] = new PersonShape(b.name, r.ReadBytes(r.ReadInt32()));
            b.loaded = r.ReadBoolean();
            b.cloak = new PersonShape(b.name + " cloak", r.ReadBytes(r.ReadInt32()));
            for (int l = 0; l < b.shows.Length; l++) b.shows[l] = new[] { Build.Read(r.ReadBytes(r.ReadInt32()), b.shapes[l].Triangles), Build.Read(r.ReadBytes(r.ReadInt32()), b.shapes[l].Triangles) };
            b.hatted = b.shapes[(int)FolkLevel.Middle].parts.Contains(PersonPiece.Hat);
            b.broad = !b.loaded && Broad(b.shapes[(int)FolkLevel.Middle]);
            b.sole = -b.shapes[(int)FolkLevel.Near].points.Min(p => p.y);
            builds.Add(b);
        }
        foreach (var b in builds)
            for (int k = 0; k < Looks; k++) b.looks[k] = Look(b, k);
    }

    const float BroadHat = 0.19f;

    public static bool Broad(PersonShape s)
    {
        var hat = Enumerable.Range(0, s.corners.Length).Where(c => s.parts[c / 3] == PersonPiece.Hat).Select(c => s.points[s.corners[c]]).ToArray();
        return hat.Length > 0 && (hat.Max(p => p.x) - hat.Min(p => p.x)) * 0.5f > BroadHat;
    }

    static float U(int a, int b) => Seeded.Unit(a, b, 5620);

    PersonRow Look(Build b, int k)
    {
        int n = builds.IndexOf(b) * Looks + k;
        var own = rows.All.Where(p => p.model == b.name).ToArray();
        var from = own[k % own.Length];
        if (k == 0 || k < own.Length && b.age != PersonAge.Child) return from;
        var o = PersonKin.Another(from, n);
        var other = rows.All[(int)(U(n, 1) * rows.All.Count) % rows.All.Count];
        o.skin = PersonKin.Another(other, n + 71).skin;
        if (b.age != PersonAge.Old) o.hair = rows.All.Where(p => p.Age != PersonAge.Old).ToArray() is var young ? young[(int)(U(n, 2) * young.Length) % young.Length].hair : o.hair;
        o.iris = other.iris;
        var (up, down) = Dyes(b, k, o);
        (o.upper, o.lower) = (up, down);
        float Light(float u) => k < Better ? Mathf.Lerp(0.93f, 1.12f, u) : Mathf.Lerp(0.64f, Worn - 0.01f, u);
        o.upper = Shaded(o.upper, Light(U(n, 3)), U(n, 5));
        o.lower = Shaded(o.lower, Light(U(n, 4)), U(n, 6));
        o.crew = Shaded(o.crew, Light(U(n, 7)), U(n, 8)).Value;
        return o;
    }

    Color32[] dyes;

    (Color32? upper, Color32? lower) Dyes(Build b, int k, PersonRow o)
    {
        dyes ??= rows.All.SelectMany(p => new[] { p.upper, p.lower, p.crew }).Where(c => c.HasValue).Select(c => c.Value).Distinct().ToArray();
        if (dyes.Length < 3) return (o.upper, o.lower);
        var own = Apart(dyes, (int)(U(builds.IndexOf(b), 9) * dyes.Length));
        bool both = b.age == PersonAge.Child, top = both || k % 2 == 0;
        return (o.upper.HasValue && top ? own[k % own.Length] : o.upper, o.lower.HasValue && (both || !top) ? own[(k + own.Length / 2) % own.Length] : o.lower);
    }

    static Color32[] Apart(Color32[] of, int first)
    {
        var taken = new List<Color32> { of[first] };
        while (taken.Count < Mathf.Min(Looks, of.Length)) taken.Add(of.Where(c => !taken.Contains(c)).OrderByDescending(c => taken.Min(t => Off(t, c))).First());
        return taken.ToArray();
    }

    public static float Off(Color32 a, Color32 b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b);

    public static float Off(PersonRow a, PersonRow b) => Off(a.upper ?? a.crew, b.upper ?? b.crew) + Off(a.lower ?? a.crew, b.lower ?? b.crew);

    static Color32? Shaded(Color32? of, float light, float warm)
    {
        if (of is not { } c) return null;
        float by = light, w = Mathf.Lerp(-0.07f, 0.07f, warm);
        float grey = (c.r + c.g + c.b) / 3f, faded = light < Worn ? 0.22f : 0f;
        byte Lit(byte v, float more) => (byte)Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(v, grey, faded) * by * (1f + more)), 0, 250);
        return new Color32(Lit(c.r, w), Lit(c.g, 0f), Lit(c.b, -w), 255);
    }
}

// A city's own people in the bench's pictures of it (BENCH_CAST names a folder of <city>.cast files, written by docs/design/studies/149-figures/people/making/cast.py): each person a place says is given one of the city's twelve, by age, by what they carry and by who stands near already, posed as the place says, painted from one small picture. Without BENCH_CAST the bench's one person is drawn.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public sealed class Cast
{
    const int Side = 512;

    sealed class Figure
    {
        public int who, flags;
        public string pose, trade;
        public Vector3[] points, normals, glows;
        public int[] colours;
    }

    static readonly Dictionary<string, string> cityOf = new() { ["salt"] = "salt", ["bone"] = "bone", ["rookery"] = "rookery", ["hulk"] = "hulks", ["chalk"] = "chalk", ["cone"] = "cone", ["giant"] = "giant", ["stilt"] = "stilt", ["cap"] = "cap", ["home"] = "home" };

    readonly List<Figure> figures = new();
    readonly Scene.GroundPainting painting;
    readonly List<(Vector3 at, int who)> placed = new();
    public readonly List<Vector3> glows = new();

    public static Cast For(string place)
    {
        var folder = Environment.GetEnvironmentVariable("BENCH_CAST");
        if (folder == null) return null;
        var city = cityOf.FirstOrDefault(c => place.StartsWith(c.Key)).Value;
        var path = city == null ? null : Path.Combine(folder, city + ".cast");
        return path != null && File.Exists(path) ? new Cast(path) : null;
    }

    Cast(string path)
    {
        using var r = new BinaryReader(File.OpenRead(path));
        int colours = r.ReadInt32(), many = r.ReadInt32();
        painting = new Scene.GroundPainting { name = "groundpeople", size = Side, across = 1f, pixels = new Color[Side * Side] };
        for (int i = 0; i < colours; i++) painting.pixels[i] = new Color(r.ReadByte() / 255f, r.ReadByte() / 255f, r.ReadByte() / 255f);
        Vector3 V() => new(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
        for (int i = 0; i < many; i++)
        {
            int letters = r.ReadUInt16(), faces = r.ReadInt32(), lights = r.ReadInt32();
            var w = Encoding.ASCII.GetString(r.ReadBytes(letters)).Split(' ');
            var f = new Figure { who = int.Parse(w[0]), pose = w[1], flags = int.Parse(w[2]), trade = w[3], points = new Vector3[faces * 3], normals = new Vector3[faces * 3], colours = new int[faces], glows = new Vector3[lights] };
            for (int k = 0; k < faces * 3; k++) f.points[k] = V();
            for (int k = 0; k < faces * 3; k++) f.normals[k] = V();
            for (int k = 0; k < faces; k++) f.colours[k] = r.ReadInt32();
            for (int k = 0; k < lights; k++) f.glows[k] = V();
            figures.Add(f);
        }
    }

    static string Pose(PlacePerson p) => p.pose switch
    {
        PersonPose.Walk or PersonPose.Carry or PersonPose.Pole => "walk",
        PersonPose.Sit or PersonPose.Swing => "sit",
        PersonPose.Mend => p.Young ? "sit" : "mend",
        PersonPose.Floor => "floor",
        PersonPose.Squat => "squat",
        PersonPose.Work => p.Young ? "squat" : "work",
        PersonPose.Reach => p.Young ? "wave" : "reach",
        PersonPose.Give => p.Young ? "talk" : "give",
        PersonPose.Wave => "wave",
        PersonPose.Play or PersonPose.Run => p.Young ? "run" : "walk",
        _ => p.number % 3 == 0 ? "talk" : "stand",
    };

    public void Draw(PlacePerson p, Func<string, Scene.Plain> skin)
    {
        if (p.pose == PersonPose.Swim) return;
        string pose = Pose(p);
        bool laden = p.pose is PersonPose.Carry or PersonPose.Pole;
        int age = p.Young ? 1 : p.old ? 2 : 0;
        var may = figures.Where(f => f.pose == pose && (f.flags & 3) == age).ToList();
        if (may.Count == 0) may = figures.Where(f => f.pose == pose).ToList();
        if (laden && may.Any(f => (f.flags & 4) != 0)) may = may.Where(f => (f.flags & 4) != 0).ToList();
        float Off(Figure f) => placed.Where(q => q.who == f.who).Select(q => (q.at - p.at).magnitude).DefaultIfEmpty(40f).Min();
        var one = may.OrderByDescending(f => Mathf.Min(40f, Off(f)) + ((f.who * 7 + p.number * 5) % 12) * 0.8f).First();
        placed.Add((p.at, one.who));
        var turn = Quaternion.Euler(0f, p.turn, 0f);
        var s = skin("people of the city");
        s.painted = painting;
        for (int f = 0; f < one.colours.Length; f++)
        {
            int c = one.colours[f];
            var uv = new Vector2((c % Side + 0.5f) / Side, (c / Side + 0.5f) / Side);
            Vector3 P(int k) => p.at + turn * one.points[f * 3 + k];
            Vector3 N(int k) => turn * one.normals[f * 3 + k];
            s.Face(P(0), P(1), P(2), N(0), N(1), N(2));
            for (int k = 0; k < 3; k++) s.own.Add(uv);
        }
        foreach (var g in one.glows) glows.Add(p.at + turn * g);
    }
}

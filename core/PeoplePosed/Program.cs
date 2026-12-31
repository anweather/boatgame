// The people's own moves and life played with no Unity, for pictures of them (#149): "film <film.txt> <bodies.txt> <out>" plays each actor of a film (their moves in order, where they look, how loud they speak, what they feel, a line a step, written by making/beside.py) and writes every bone's turn, the hips and the face of every step; "game <bodies.txt> <out>" lays people on the game's own poses (GamePoses); "city-kept <near shapes> <cities>" packs the cities' people for the game (CitySheet); "city-sheet <city> <today|now|less|far> <out>" lays twelve of them; "castle-sheet <folder> <out>" twelve of the castle town's (CastleSheet); "acts <bodies.txt> <shapes> <out> <act:person:second:seat ...>" lays a villager's acts on people as triangles (ActsShown).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public static class Program
{
    static float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    public static string People
    {
        get
        {
            var d = new DirectoryInfo(AppContext.BaseDirectory);
            while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
            return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People");
        }
    }

    public static PersonMoves Moves()
    {
        var all = new PersonMoves();
        foreach (var f in Directory.GetFiles(Path.Combine(People, "Moves"), "*.bytes")) all.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        return all;
    }

    public static void Write(BinaryWriter w, PersonPose pose, float[] face)
    {
        foreach (var q in pose.whole)
        {
            w.Write(q.x);
            w.Write(q.y);
            w.Write(q.z);
            w.Write(q.w);
        }
        w.Write(pose.hips.x);
        w.Write(pose.hips.y);
        w.Write(pose.hips.z);
        foreach (float f in face) w.Write(f);
    }

    public static int Main(string[] args)
    {
        if (args.Length == 4 && args[0] == "film")
        {
            Film(File.ReadAllLines(args[1]), PersonFrame.Read(File.ReadAllText(args[2])), args[3]);
            return 0;
        }
        if (args.Length == 3 && args[0] == "game")
        {
            GamePoses.Write(PersonFrame.Read(File.ReadAllText(args[1])), Moves(), args[2]);
            return 0;
        }
        if (args.Length >= 5 && args[0] == "acts")
        {
            ActsShown.Write(PersonFrame.Read(File.ReadAllText(args[1])), Moves(), args[2], args[3], args[4..]);
            return 0;
        }
        if (args.Length == 3 && args[0] == "city-kept") return CitySheet.Keep(args[1], args[2].Split(','));
        if (args.Length == 4 && args[0] == "city-sheet") return CitySheet.Write(args[1], args[2], args[3]);
        if (args.Length == 4 && args[0] == "town-sheet") return TownSheet.Write(args[1], args[2], args[3]);
        if (args.Length == 1 && args[0] == "less") return LessKept.Write();
        if (args.Length is 3 or 4 && args[0] == "castle-sheet") return CastleSheet.Write(args[1], args[2], args.Length == 4 ? args[3] : "near");
        Console.Error.WriteLine("peopleposed acts <bodies.txt> <shapes> <out> <act:person:second:seat ...> | film <film.txt> <bodies.txt> <out> | game <bodies.txt> <out>");
        return 1;
    }

    sealed class Acted
    {
        public readonly List<(float start, string move, float fade, float from, float pace)> plan = new();
        public MovePlayer player = new();
        public PersonLife life;
        public PersonPose pose;
        public float t;
        public int step;
    }

    static void Film(string[] lines, Dictionary<string, PersonFrame> bodies, string to)
    {
        var moves = Moves();
        var actors = new List<Acted>();
        float[] felt = new float[PersonFace.InMoves], face = new float[PersonFace.Count];
        using var w = new BinaryWriter(File.Create(to));
        foreach (var line in lines)
        {
            var p = line.Split(' ');
            if (p[0] == "actor") actors.Add(new Acted { pose = new PersonPose(bodies[p[1]]), life = new PersonLife(int.Parse(p[2]), F(p[3])) });
            else if (p[0] == "plays") actors[^1].plan.Add((F(p[1]), p[2], F(p[3]), F(p[4]), F(p[5])));
            else if (p[0] == "step")
            {
                var a = actors[int.Parse(p[1])];
                float dt = F(p[2]);
                a.t += dt;
                while (a.step < a.plan.Count && (a.step == 0 || a.t >= a.plan[a.step].start))
                {
                    var (start, move, fade, from, pace) = a.plan[a.step++];
                    a.player.Play(moves[move], fade, from, pace, a.t - start - dt);
                }
                a.player.Step(dt);
                a.life.Step(dt, new Vector2(F(p[3]), F(p[4])), F(p[5]));
                a.pose.FromWhole(a.player.Now.whole, a.player.Now.hips * a.pose.frame.hip).Stoop();
                a.life.Lay(a.pose, a.player.Move.standsFree);
                a.player.Reach(a.pose, true, true);
                Array.Copy(a.player.Now.face, felt, felt.Length);
                for (int i = 6; i + 1 < p.Length; i += 2) felt[(int)Enum.Parse<FaceShape>(p[i])] = F(p[i + 1]);
                PersonFace.Together(felt, a.player.Now.gaze, a.life, face);
                Write(w, a.pose, face);
            }
        }
    }
}

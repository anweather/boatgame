// No stone in the air (#1660): `e1660stands door <folder of rock.bin>` says at each fineness how many stones of the Evening Door's drawn rock have no hold and how its fallen stones lie; `stand <walls> <seed:key,...>` the same of a stretch of an island round its tallest face; `see <walls> <seed:key> <out folder> <name:eye x,y,z,look x,y,z,lens,reach/...>` draws places on an island as the game would lay them out; `eyes <walls> <seed:key>` gives three such eyes of its tallest face: from a boat, close in and at the foot.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class E1660StandsProgram
{
    public static int Main(string[] args)
    {
        switch (args[0])
        {
            case "door": return Door(args[1]);
            case "stand": return Stand(args[1], args[2]);
            case "see": return See(args[1], args[2], args[3], args[4]);
            case "eyes": return Eyes(args[1], args[2]);
            default: throw new ArgumentException(args[0]);
        }
    }

    static int Door(string folder)
    {
        var rock = DoorRock.Read(folder);
        for (int level = 0; level < DoorRock.Levels; level++)
        {
            var fell = DoorStanding.Fallen(rock, level);
            int Over(int m3) => fell.Count(f => f.cubes > m3);
            Console.WriteLine($"fineness {level}: {fell.Count} stones without a hold, {fell.Sum(f => f.cubes)} m3; over 1 m3 {Over(1)}, over 4 {Over(4)}, over 20 {Over(20)}, over 100 {Over(100)}, over 1000 {Over(1000)}");
            foreach (var f in fell.OrderByDescending(f => f.cubes).Take(6)) Console.WriteLine($"   {f.cubes} m3 at {f.at}");
        }
        var said = DoorStanding.Lying(rock, EveningDoorHanded.Read(folder, rock));
        Console.WriteLine($"{said}");
        foreach (var f in said.faults.OrderByDescending(f => f.round).Take(12)) Console.WriteLine($"   {f.what}, {f.round:0.0} m round, at {f.at}");
        return 0;
    }

    static BrokenCliffs Broken(string walls, BrokenCliffsIsle isle) => new(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(walls, isle.Rock), isle.kept);

    static int Stand(string walls, string which)
    {
        foreach (string one in which.Split(','))
        {
            var isle = new BrokenCliffsIsle(one);
            var of = Broken(walls, isle);
            var foot = CliffFaces.Tallest(isle, of).foot;
            var s = new IsleStanding(of, foot, 64f);
            Console.WriteLine($"{isle.name} {isle.Rock} at {foot}: {s.Said}");
            foreach (var f in s.fell.OrderByDescending(f => f.cubes).Take(4)) Console.WriteLine($"   {f.cubes * 0.125f:0.0} m3 at {f.at}");
            foreach (var f in s.lie.faults.OrderByDescending(f => f.round).Take(8)) Console.WriteLine($"   {f.what}, {f.round:0.0} m round, at {f.at}");
        }
        return 0;
    }

    static int Eyes(string walls, string which)
    {
        var isle = new BrokenCliffsIsle(which);
        var of = Broken(walls, isle);
        var f = CliffFaces.Tallest(isle, of);
        var side = new Vector3(-f.outward.z, 0f, f.outward.x);
        string Of(string name, Vector3 at, Vector3 look, float lens, float reach) => FormattableString.Invariant($"{name}:{at.x:0.0},{at.y:0.0},{at.z:0.0},{look.x:0.0},{look.y:0.0},{look.z:0.0},{lens},{reach}");
        Vector3 On(Vector3 p) => new(p.x, Mathf.Max(0f, of.TopAt(p.x, p.z)) + 1.6f, p.z);
        var middle = f.foot + Vector3.up * f.tall * 0.42f;
        Console.WriteLine(string.Join("/", Of("boat", f.foot + f.outward * 150f + side * 30f + Vector3.up * 3.2f, middle, 58f, 700f), Of("close", f.foot + f.outward * 40f + Vector3.up * 3f, middle + Vector3.up * f.tall * 0.2f, 74f, 400f), Of("foot", On(f.foot + f.outward * 9f - side * 12f), f.foot + side * 14f + Vector3.up * 2f, 74f, 300f)));
        return 0;
    }

    static int See(string walls, string which, string folder, string eyes)
    {
        var rock = new IslandCliffs(Broken(walls, new BrokenCliffsIsle(which)));
        Directory.CreateDirectory(folder);
        foreach (string one in eyes.Split('/'))
        {
            var part = one.Split(':');
            var v = part[1].Split(',').Select(t => float.Parse(t, CultureInfo.InvariantCulture)).ToArray();
            var eye = new Vector3(v[0], v[1], v[2]);
            new IsleSeen(rock, eye, v[7]).Draw(eye, new Vector3(v[3], v[4], v[5]), v[6], 960, Path.Combine(folder, part[0] + ".png"));
            Console.WriteLine(part[0]);
        }
        return 0;
    }
}

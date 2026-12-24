// The three islands the old song could end on (#1625): `e1625 numbers <island>` prints an island walked in numbers; `e1625 above <island> <folder>` writes its map as raw colours with its marks beside it for by-hand.py; `e1625 across <island> <x> <z> <x> <z>` prints the ground along a line; `e1625 place <island> <seeds>` finds where in every world it could stand; `e1625 file <island> <folder>` holds it as the game's island file and reads it back; `e1625 isle door <folder>` writes the Evening Door as play reads it (the file to EveningDoorPlace.Half, and its arch); `e1625 land <island> <folder> <eye x> <up> <z> <at x> <up> <z> ["ship people:x,z ..."]` writes what the sea bench draws for one eye: the ground, what grows, the falls, the ship and the sea's bed.
using System;
using System.Globalization;
using UnityEngine;

public static class E1625Program
{
    static float Number(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    public static int Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("e1625 numbers|above|across|place|file|isle|land <sail|sisters|door> [folder] ...");
            return 2;
        }
        var island = SongIsland.Of(args[1]).Made();
        switch (args[0])
        {
            case "numbers":
                Console.Write(Walked.Numbers(island));
                return 0;
            case "above":
                Console.Write(Walked.Numbers(island));
                AboveMap.Write(island, args[2]);
                return 0;
            case "place":
                Placed.Find(island, int.Parse(args[2], CultureInfo.InvariantCulture));
                return 0;
            case "across":
                for (float t = 0f; t <= 1.001f; t += 0.05f)
                {
                    var p = Vector2.Lerp(new Vector2(Number(args[2]), Number(args[3])), new Vector2(Number(args[4]), Number(args[5])), t);
                    Console.Write($"({p.x:0},{p.y:0}) {island.Surface(p):0}  ");
                }
                return 0;
            case "file":
                IslandHeld.Write(island, args[2]);
                return 0;
            case "isle":
                IslandHeld.Write(island, args[2], Mathf.RoundToInt(2f * EveningDoorPlace.Half / SongIsland.Cell));
                ArchHeld.Write(island, args[2]);
                return 0;
            case "land":
                new LandDrawn(island, new Vector3(Number(args[3]), Number(args[4]), Number(args[5])), new Vector3(Number(args[6]), Number(args[7]), Number(args[8])), args.Length > 9 ? args[9] : "").Write(args[2]);
                return 0;
        }
        return 2;
    }
}

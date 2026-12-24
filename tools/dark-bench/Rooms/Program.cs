// How much of the day comes into the rooms people live in, by the game's own sums (LaidLight, DarkBox, EyeOpens): in hundredths of the light out of doors at a face three metres from a window, a table, a corner, the floor under a window and under an open door, first as by night (as it all was), then as laid by day, then as the eye that has opened sees both; and the seconds each place takes to lay. Usage: tools/dark-bench/README.md.
using System;
using UnityEngine;

public static class Program
{
    static void Told(string name, Func<LaidPlace> made, Func<DarkBox> boxed, params (string what, Vector3 at, Vector3 way)[] asked)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var box = boxed();
        double seconds = clock.Elapsed.TotalSeconds;
        var laid = new LaidLight(made()).Of(Array.ConvertAll(asked, a => a.at), Array.ConvertAll(asked, a => a.way));
        Console.WriteLine(FormattableString.Invariant($"\n{name}: laid in {seconds:0.0} s\n| place | the light laid, as it was | by day | what the eye had | what it has |\n|---|---|---|---|---|"));
        for (int i = 0; i < asked.Length; i++)
        {
            var open = asked[i].at + asked[i].way * 0.3f;
            box.Sum(null);
            float was = box.At(open).sky, had = was * EyeOpens.Wanted(1f, was, 0f);
            box.Sum(null, 1f);
            float now = box.At(open).sky, has = now * EyeOpens.Wanted(1f, now, 0f, box.Lived(open) ? 1f : 0f);
            Console.WriteLine(FormattableString.Invariant($"| {asked[i].what} | {100f * laid[i].sky:0.0} | {100f * laid[i].day:0.0} | {100f * had:0} | {100f * has:0} |"));
        }
    }

    public static void Main()
    {
        Vector3 up = Vector3.up, daub = new(0.42f, 0.35f, 0.26f);
        var openings = new[] { new DarkOpening { at = new Vector3(0f, 0f, 4.94f), wide = 1f, high = 1.9f }, new DarkOpening { at = new Vector3(-3.74f, 0f, -2f), wide = 0.9f, low = 1.05f, high = 1.85f }, new DarkOpening { at = new Vector3(3.74f, 0f, -2f), wide = 0.9f, low = 1.05f, high = 1.85f } };
        Told("A home of 7.5 by 10 m, a door and two windows", () => DarkRoom.Laid(Vector3.zero, 0f, 3.74f, 4.94f, 2.56f, openings, daub), () => DarkRoom.Box(new Vector4(0f, 0f, 0f, 1f), new Vector4(3.74f, 2.56f, 4.94f, 0f), openings),
            ("a face 3 m from a window", new Vector3(-0.74f, 1.55f, -2f), Vector3.left), ("the table", new Vector3(-0.74f, 0.75f, -2f), up), ("the corner", new Vector3(-3.4f, 1.2f, -4.6f), Vector3.right), ("the floor under a window", new Vector3(-2.9f, 0.02f, -2f), up), ("the floor in the open door", new Vector3(0f, 0.02f, 4.4f), up));
        var door = new[] { new DarkOpening { at = new Vector3(0f, 0f, 2.6f), wide = 1f, high = 1.85f } };
        Told("A round hut, a door alone", () => DarkRoom.Laid(Vector3.zero, 0f, 2.6f, 0f, 3.2f, door, daub), () => DarkRoom.Box(new Vector4(0f, 0f, 0f, 1f), new Vector4(2.6f, 3.2f, -1f, 0f), door),
            ("a face 3 m from the door", new Vector3(0f, 1.55f, -0.4f), Vector3.forward), ("the back wall", new Vector3(0f, 1.2f, -2.3f), Vector3.forward), ("the floor in the door", new Vector3(0f, 0.02f, 2f), up));
        var ship = new ShipDress { sailsSet = false };
        Told("The ship", () => ShipMadeDark.Place(ship), () => ShipMadeDark.Laid(ship),
            ("stern room, a face 3 m from the windows", new Vector3(0.6f, 0.8f, -10.8f), Vector3.back), ("stern room, a corner", new Vector3(2f, 0.8f, -9f), Vector3.back), ("lower deck, a face by the hatch", new Vector3(1.1f, -1.2f, -4f), Vector3.forward), ("lower deck, a face forward", new Vector3(1.1f, -1.2f, 4.35f), Vector3.back), ("the hold", new Vector3(0f, -3.4f, 6f), up * 0.01f));
    }
}

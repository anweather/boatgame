// Twelve of the castle town's people laid in two rows for a sheet (#562, making/city_sheet.py draws it) from a folder of its files (Resources/CastleFolk, or the same as it was), near figures at what the town's plan has them do, their hair under their hats, with what they hold: who each is by the town's own cast (CastleCast).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class CastleSheet
{
    static readonly (CastleRole role, string act)[] twelve =
    {
        (CastleRole.Woman, "a jar on the head, standing"), (CastleRole.Man, "talking, standing"), (CastleRole.Woman, "hands on the hips, standing"), (CastleRole.Guard, CastleFolk.Guarding), (CastleRole.Woman, "carrying a basket"), (CastleRole.Old, "listening, standing"),
        (CastleRole.Man, "sweeping"), (CastleRole.Woman, "talking, standing"), (CastleRole.Child, "hailing, standing"), (CastleRole.Smith, "hammering"), (CastleRole.Woman, CastleFolk.Walking), (CastleRole.Noble, "listening, standing"),
    };

    public static int Write(string folder, string to, string how = "near")
    {
        var lighter = new LighterFolk(File.ReadAllBytes(Path.Combine(CityFolkPosed.Root, "unity", "Assets", "Resources", LighterFolk.File + ".bytes")));
        var rows = new PeopleRows(File.ReadAllText(Path.Combine(folder, "people.txt")), "");
        var frames = PersonFrame.Read(File.ReadAllText(Path.Combine(folder, "bodies.txt")));
        var acting = new PersonActing(Program.Moves());
        var corners = new List<(Vector3 at, Vector3 way, Color32 colour)>();
        for (int i = 0; i < twelve.Length; i++)
        {
            var (role, act) = twelve[i];
            var (row, hat) = CastleCast.Row(rows, new CastlePerson { role = role, act = act }, i * 3 + 1);
            var person = rows.All[row];
            var shape = how == "less" ? lighter.Of(person.model).Value.less : new PersonShape(person.model, File.ReadAllBytes(Path.Combine(folder, how == "far" ? "Far" : "Near", person.model + ".bytes")));
            var a = PersonActs.Of(act);
            var pose = acting.Lay(new PersonPose(frames[person.model]), a, a.once ? 0.5f * acting.SecondsOf(a) : 0.2f * i);
            var moved = (Vector3[])shape.points.Clone();
            if (hat) shape.Moved(moved, PersonShape.UnderHat, 1f);
            var laid = shape.Laid(pose, moved);
            var normals = shape.CornerNormals(laid);
            var colours = rows.Squares(person, shape);
            var foot = new Vector3((i % 6 - 2.5f) * 0.95f + (i / 6) * 0.45f - 0.22f, i / 6 * 0.42f + (how == "far" ? 0.015f : lighter.SoleOf(person.model)), i / 6 * 1.15f);
            var by = Quaternion.LookRotation(new Vector3(0.35f * Mathf.Sin(i * 2.4f), 0f, -1f));
            for (int c = 0; c < shape.corners.Length; c++)
                if (hat || shape.parts[c / 3] is not (PersonPiece.Hat or PersonPiece.Band)) corners.Add((foot + by * laid[shape.corners[c]], by * normals[c], colours[shape.squares[c / 3]]));
            foreach (var (thing, other) in new[] { (a.thing, false), (a.other, true), (role == CastleRole.Guard ? PersonThing.Kettle : PersonThing.None, false) })
            {
                if (thing == PersonThing.None) continue;
                var (at, turn) = PersonThings.At(thing, pose, a, other);
                var held = PersonThings.Of(thing);
                for (int k = 0; k < held.points.Count; k++) corners.Add((foot + by * (at + turn * held.points[k] * pose.frame.share), by * (turn * held.normals[k]), held.colours[k]));
            }
            Console.WriteLine($"  {role} as {person.model}{(hat ? ", hat on" : "")}: {act}");
        }
        CitySheet.Kept(to, corners);
        Console.WriteLine($"castle: {corners.Count / 3} triangles, {corners.Count / 36} each");
        return 0;
    }
}

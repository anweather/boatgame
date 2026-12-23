// A villager's acts (PersonActs) laid on people with no Unity, as triangles for a picture: each a person's shape on the act's pose at a second of it, on a seat of the height asked, with what they hold; and in numbers how far the soles and the lowest of the body are from the ground and the seat.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public static class ActsShown
{
    public static void Write(Dictionary<string, PersonFrame> frames, PersonMoves moves, string shapes, string to, string[] wanted)
    {
        var acting = new PersonActing(moves);
        using var w = new BinaryWriter(File.Create(to));
        var face = new float[PersonFace.Count];
        foreach (var said in wanted)
        {
            var q = said.Split(':');
            var act = PersonActs.Of(q[0]);
            var shape = new PersonShape(q[1], File.ReadAllBytes(Path.Combine(shapes, q[1] + ".bytes")));
            var pose = new PersonPose(frames[q[1]]);
            float t = float.Parse(q[2], CultureInfo.InvariantCulture), seat = float.Parse(q[3], CultureInfo.InvariantCulture);
            acting.Lay(pose, act, t, seat);
            acting.Face(act, t, face, out _);
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var colours = new List<Color32>();
            Drawn(shape, pose, face, false, points, normals, colours);
            Things(pose, act, points, normals, colours);
            if (act.Seated) Add(new HeldShape().Tube(new Vector3(-0.35f, seat - 0.2f, -0.02f), new Vector3(0.35f, seat - 0.2f, -0.02f), 0.2f, 0.2f, 12, new Color32(115, 87, 64, 255)), Vector3.zero, Quaternion.identity, 1f, points, normals, colours);
            w.Write(points.Count);
            foreach (var p in points) Write(w, p);
            foreach (var n in normals) Write(w, n);
            foreach (var c in colours)
            {
                w.Write(c.r);
                w.Write(c.g);
                w.Write(c.b);
            }
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0}: soles {1:0.0} and {2:0.0} cm off the ground", said, (pose.at[PersonBones.Foot(0)].y - pose.frame.Ankle(0)) * 100f, (pose.at[PersonBones.Foot(1)].y - pose.frame.Ankle(1)) * 100f));
        }
    }

    static void Write(BinaryWriter w, Vector3 v)
    {
        w.Write(v.x);
        w.Write(v.y);
        w.Write(v.z);
    }

    public static void Drawn(PersonShape shape, PersonPose pose, float[] face, bool hat, List<Vector3> points, List<Vector3> normals, List<Color32> colours)
    {
        var moved = (Vector3[])shape.points.Clone();
        for (int i = 0; i < face.Length; i++) shape.Moved(moved, PersonFace.Names[i], face[i]);
        shape.Moved(moved, PersonShape.Seated, PersonShape.SeatedShare(pose));
        if (hat) shape.Moved(moved, PersonShape.UnderHat, 1f);
        var laid = shape.Laid(pose, moved);
        var n = shape.CornerNormals(laid);
        for (int f = 0; f < shape.Triangles; f++)
        {
            if (!hat && shape.parts[f] is PersonPiece.Hat or PersonPiece.Band) continue;
            for (int k = 0; k < 3; k++)
            {
                points.Add(laid[shape.corners[f * 3 + k]]);
                normals.Add(n[f * 3 + k]);
                colours.Add(shape.colours[f]);
            }
        }
    }

    public static void Things(PersonPose pose, PersonAct act, List<Vector3> points, List<Vector3> normals, List<Color32> colours)
    {
        foreach (bool other in new[] { false, true })
        {
            var t = other ? act.other : act.thing;
            if (t == PersonThing.None) continue;
            var (at, turn) = PersonThings.At(t, pose, act, other);
            if (t == PersonThing.Net) Add(PersonThings.NetOver(pose), Vector3.zero, Quaternion.identity, 1f, points, normals, colours);
            else Add(PersonThings.Of(t), at, turn, pose.frame.share, points, normals, colours);
        }
    }

    static void Add(HeldShape s, Vector3 at, Quaternion turn, float size, List<Vector3> points, List<Vector3> normals, List<Color32> colours)
    {
        for (int i = 0; i < s.points.Count; i++)
        {
            points.Add(at + turn * s.points[i] * size);
            normals.Add(turn * s.normals[i]);
            colours.Add(s.colours[i]);
        }
    }
}

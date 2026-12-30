using System.Collections.Generic;
using System.Text;
using UnityEngine;

// A person's body as plain numbers, read from a small file (People/Crowd/<name>.bytes, the far figure, written by making/crowd_shapes.py; the near figure in the same form for pictures only): points in the arms-out stance each on up to four bones, faces with their colour, the part of a person it is a colour of and the flat plane they lie in, and the shapes that move the points before the bones do (Seated, the face). Laid on a pose here for pictures and tests; the crowd's own mesh is CrowdMesh.
public enum PersonPiece { Rest, Skin, Hair, Upper, Lower, Iris, Dye, Hat, Band }

public sealed class PersonShape
{
    public const string Stamp = "BPS1", Seated = "Seated", UnderHat = "UnderHat";
    public const float LiesUnder = 0.35f, Grain = 8192f, MoveGrain = 32768f;

    public readonly string name;
    public readonly Vector3[] points;
    public readonly byte[] bones, weights;
    public readonly int[] corners, planes;
    public readonly Color32[] colours;
    public readonly PersonPiece[] parts;
    public readonly int[] squares;
    public readonly List<(Color32 colour, PersonPiece part)> painted = new();
    public readonly Dictionary<string, (int[] of, Vector3[] by)> shapes = new();

    public int Triangles => corners.Length / 3;

    PersonShape(PersonShape of)
    {
        (name, painted) = (of.name, of.painted);
        points = new Vector3[0];
        bones = weights = new byte[0];
        corners = planes = squares = new int[0];
        colours = new Color32[0];
        parts = new PersonPiece[0];
    }

    public PersonShape Bare() => new(this);

    public PersonShape(string name, Vector3[] points, byte[] bones, byte[] weights, int[] corners, int[] planes, Color32[] colours, PersonPiece[] parts, Vector3[] seated)
    {
        (this.name, this.points, this.bones, this.weights, this.corners, this.planes, this.colours, this.parts) = (name, points, bones, weights, corners, planes, colours, parts);
        squares = new int[parts.Length];
        Paint();
        var of = new List<int>();
        for (int i = 0; i < seated.Length; i++)
            if (seated[i].sqrMagnitude > 2e-8f) of.Add(i);
        if (of.Count > 0) shapes[Seated] = (of.ToArray(), of.ConvertAll(i => seated[i]).ToArray());
    }

    void Paint()
    {
        var known = new Dictionary<(int, PersonPiece), int>();
        for (int i = 0; i < squares.Length; i++)
        {
            var key = (colours[i].r << 16 | colours[i].g << 8 | colours[i].b, parts[i]);
            if (known.TryGetValue(key, out squares[i])) continue;
            known[key] = squares[i] = painted.Count;
            painted.Add((colours[i], parts[i]));
        }
    }

    public byte[] Bytes()
    {
        using var all = new System.IO.MemoryStream();
        using var w = new System.IO.BinaryWriter(all);
        w.Write(Encoding.ASCII.GetBytes(Stamp));
        w.Write((ushort)points.Length);
        w.Write((ushort)Triangles);
        w.Write((byte)shapes.Count);
        void Put(Vector3 v, float grain)
        {
            for (int k = 0; k < 3; k++) w.Write((short)Mathf.Clamp(Mathf.RoundToInt(v[k] * grain), -32767, 32767));
        }
        foreach (var p in points) Put(p, Grain);
        w.Write(bones);
        w.Write(weights);
        foreach (int c in corners) w.Write((ushort)c);
        foreach (var c in colours) w.Write(new[] { c.r, c.g, c.b });
        foreach (var p in parts) w.Write((byte)p);
        foreach (int p in planes) w.Write((ushort)p);
        foreach (var (title, (of, by)) in shapes)
        {
            w.Write((byte)title.Length);
            w.Write(Encoding.ASCII.GetBytes(title));
            w.Write((ushort)of.Length);
            foreach (int i in of) w.Write((ushort)i);
            foreach (var v in by) Put(v, MoveGrain);
        }
        w.Flush();
        return all.ToArray();
    }

    public PersonShape(string name, byte[] d)
    {
        this.name = name;
        if (d.Length < 9 || Encoding.ASCII.GetString(d, 0, 4) != Stamp) throw new System.FormatException(name + " is not a person's shape");
        int count = System.BitConverter.ToUInt16(d, 4), faces = System.BitConverter.ToUInt16(d, 6), moved = d[8], at = 9;
        points = new Vector3[count];
        for (int i = 0; i < count; i++) points[i] = Read(d, ref at, Grain);
        bones = Bytes(d, ref at, count * 4);
        weights = Bytes(d, ref at, count * 4);
        corners = new int[faces * 3];
        for (int i = 0; i < corners.Length; i++, at += 2) corners[i] = System.BitConverter.ToUInt16(d, at);
        colours = new Color32[faces];
        for (int i = 0; i < faces; i++, at += 3) colours[i] = new Color32(d[at], d[at + 1], d[at + 2], 255);
        parts = new PersonPiece[faces];
        for (int i = 0; i < faces; i++) parts[i] = (PersonPiece)d[at++];
        planes = new int[faces];
        for (int i = 0; i < faces; i++, at += 2) planes[i] = System.BitConverter.ToUInt16(d, at);
        squares = new int[faces];
        Paint();
        for (int m = 0; m < moved; m++)
        {
            int letters = d[at++];
            string title = Encoding.ASCII.GetString(d, at, letters);
            at += letters;
            int n = System.BitConverter.ToUInt16(d, at);
            at += 2;
            var of = new int[n];
            var by = new Vector3[n];
            for (int i = 0; i < n; i++, at += 2) of[i] = System.BitConverter.ToUInt16(d, at);
            for (int i = 0; i < n; i++) by[i] = Read(d, ref at, MoveGrain);
            shapes[title] = (of, by);
        }
        if (at != d.Length) throw new System.FormatException(name + " ends at " + at + " of " + d.Length);
    }

    static Vector3 Read(byte[] d, ref int at, float grain)
    {
        var v = new Vector3(System.BitConverter.ToInt16(d, at), System.BitConverter.ToInt16(d, at + 2), System.BitConverter.ToInt16(d, at + 4)) / grain;
        at += 6;
        return v;
    }

    static byte[] Bytes(byte[] d, ref int at, int n)
    {
        var b = new byte[n];
        System.Array.Copy(d, at, b, 0, n);
        at += n;
        return b;
    }

    public void Moved(Vector3[] into, string shape, float share)
    {
        if (share == 0f || !shapes.TryGetValue(shape, out var s)) return;
        for (int i = 0; i < s.of.Length; i++) into[s.of[i]] += s.by[i] * share;
    }

    public static float SeatedShare(PersonPose p)
    {
        float up = -1f;
        var trunk = p.whole[PersonBones.Hips] * Vector3.up;
        var upright = trunk.y < LiesUnder ? trunk : Vector3.up;
        for (int s = 0; s < 2; s++) up = Mathf.Max(up, Vector3.Dot((p.at[PersonBones.Shin(s)] - p.at[PersonBones.Thigh(s)]).normalized, upright));
        return Mathf.Clamp01((up + 0.85f) / 0.6f);
    }

    public Vector3[] Laid(PersonPose pose, Vector3[] moved)
    {
        var laid = new Vector3[points.Length];
        for (int i = 0; i < laid.Length; i++)
        {
            var sum = Vector3.zero;
            for (int k = i * 4; k < i * 4 + 4; k++)
                if (weights[k] > 0) sum += (pose.at[bones[k]] + pose.whole[bones[k]] * (moved[i] - pose.frame.joints[bones[k]])) * (weights[k] / 255f);
            laid[i] = sum;
        }
        return laid;
    }

    const float Finely = 1e6f;

    public Vector3[] CornerNormals(Vector3[] laid)
    {
        var sums = new Dictionary<(int, int), Vector3>();
        var flat = new Vector3[Triangles];
        for (int f = 0; f < flat.Length; f++)
        {
            Vector3 a = laid[corners[f * 3]], b = laid[corners[f * 3 + 1]], c = laid[corners[f * 3 + 2]];
            flat[f] = Vector3.Cross(b - a, c - a);
            for (int k = 0; k < 3; k++)
            {
                var key = (corners[f * 3 + k], planes[f]);
                sums[key] = (sums.TryGetValue(key, out var was) ? was : Vector3.zero) + flat[f];
            }
        }
        var normals = new Vector3[corners.Length];
        for (int i = 0; i < normals.Length; i++) normals[i] = (sums[(corners[i], planes[i / 3])] * Finely).normalized;
        return normals;
    }
}

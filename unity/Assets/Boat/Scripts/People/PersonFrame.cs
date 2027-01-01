using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// A person's own body as numbers, read from People/bodies.txt (written by making/ingame.py): where each joint is as they stand with their arms out, feet at nothing and facing ahead, the places a hand goes to (the eye, the mouth, the ear, the brow, the chest, the belly), and each palm: its middle, where a bar held in it would run, the way it faces and the way its fingers point.
public enum BodyMark { Eye, Mouth, Ear, Brow, Chest, Belly, Crown }

public sealed class PersonFrame
{
    public const int MarkCount = 7;

    public readonly string name;
    public readonly float height, share, hip, stoop;
    public readonly bool child;
    public readonly Vector3[] joints = new Vector3[PersonBones.Count];
    public readonly Vector3[] markAt = new Vector3[MarkCount];
    public readonly int[] markOn = new int[MarkCount];
    public readonly Vector3[] palm = new Vector3[2], bar = new Vector3[2], faces = new Vector3[2], points = new Vector3[2];
    public readonly Dictionary<int, Vector3> tips = new();
    public float finger;
    public string told;

    PersonFrame(string[] w)
    {
        name = w[1];
        height = F(w[2]);
        share = F(w[3]);
        hip = F(w[4]);
        stoop = F(w[5]);
        child = w[6] == "child";
    }

    public Vector3 EyeAt => joints[PersonBones.Head] + new Vector3(0f, markAt[(int)BodyMark.Eye].y, markAt[(int)BodyMark.Eye].z);

    public float EyeHeight => EyeAt.y;

    public float Ankle(int side) => joints[PersonBones.Foot(side)].y;

    public float ArmLength(int side) => Apart(PersonBones.UpperArm(side), PersonBones.LowerArm(side)) + Apart(PersonBones.LowerArm(side), PersonBones.Hand(side));

    public float LegLength(int side) => Apart(PersonBones.Thigh(side), PersonBones.Shin(side)) + Apart(PersonBones.Shin(side), PersonBones.Foot(side));

    public float Apart(int a, int b) => (joints[a] - joints[b]).magnitude;

    static float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    static Vector3 V(string[] w, int at) => new(F(w[at]), F(w[at + 1]), F(w[at + 2]));

    public static Dictionary<string, PersonFrame> Read(string text)
    {
        var all = new Dictionary<string, PersonFrame>();
        PersonFrame f = null;
        var told = new System.Text.StringBuilder();
        void Told()
        {
            if (f != null) f.told = told.ToString();
            told.Clear();
        }
        foreach (var line in text.Split('\n'))
        {
            var w = line.Trim().Split(' ');
            if (w[0] == "body")
            {
                Told();
                all[w[1]] = f = new PersonFrame(w);
            }
            told.Append(line.Trim()).Append('\n');
            if (w[0] == "body") continue;
            if (w[0] == "joint") f.joints[PersonBones.Of(w[1])] = V(w, 2);
            else if (w[0] == "mark")
            {
                int m = (int)System.Enum.Parse(typeof(BodyMark), w[1], true);
                f.markOn[m] = PersonBones.Of(w[2]);
                f.markAt[m] = V(w, 3);
            }
            else if (w[0] == "palm") f.palm[Side(w[1])] = V(w, 2);
            else if (w[0] == "grip")
            {
                int s = Side(w[1]);
                f.bar[s] = V(w, 2);
                f.faces[s] = V(w, 5).normalized;
                f.points[s] = V(w, 8).normalized;
                f.finger = F(w[11]);
            }
            else if (w[0] == "tip") f.tips[PersonBones.Of(w[2])] = V(w, 3);
        }
        Told();
        return all;
    }

    static int Side(string q) => q == "l" ? 0 : 1;
}

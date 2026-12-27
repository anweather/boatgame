using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The town in the caps' people as plain shapes for CapFolkShown: a few of them in one lot, each corner's place across the small palette of their colours said beside it, at one moment of a stride or standing; and who is left out for a film's eye, those standing or walking who would come nearer to it than Keep at the same height.
public sealed class CapFolkLaid
{
    public const float Keep = 1.6f, EyeHigh = 1.65f, SameFloor = 1.6f;
    public static readonly string[] Looks = CapPerson.Colours.Keys.ToArray();

    public readonly List<Vector3> vertices = new(), normals = new();
    public readonly List<Vector2> uvs = new();
    public readonly List<int> triangles = new();

    public static Color ColourAt(int i) => CapPerson.Colours[Looks[i]];

    public CapFolkLaid() { }

    public static CapFolkLaid Abed(IEnumerable<CapSleeper> sleepers)
    {
        var all = new CapFolkLaid();
        foreach (var s in sleepers)
        {
            var (at, turn) = CapNights.Lying(s);
            all.Add(new CapFolk(Vector3.zero, 0f, CapPose.Stand, s.child, s.number), float.NaN, at, turn);
        }
        return all;
    }

    public CapFolkLaid(IEnumerable<CapFolk> folk, float step)
    {
        foreach (var f in folk) Add(f, step, f.at, Quaternion.Euler(0f, f.turn, 0f));
    }

    void Add(CapFolk f, float step, Vector3 at, Quaternion turn)
    {
        foreach (var g in CapPerson.Of(f, step).grown)
        {
            int first = vertices.Count;
            var u = new Vector2((Array.IndexOf(Looks, g.look) + 0.5f) / Looks.Length, 0.5f);
            foreach (var p in g.vertices)
            {
                vertices.Add(at + turn * p);
                uvs.Add(u);
            }
            foreach (var p in g.normals) normals.Add(turn * p);
            foreach (int i in g.triangles) triangles.Add(first + i);
        }
    }

    public static bool Clear(CapFolk f, CapStroll stroll, IReadOnlyList<Vector4> eyes)
    {
        if (eyes == null) return true;
        foreach (var e in eyes)
        {
            var at = stroll == null ? f.at : stroll.At(e.w).at;
            if (Mathf.Abs(at.y + EyeHigh - e.y) <= SameFloor && new Vector2(at.x - e.x, at.z - e.z).magnitude <= Keep) return false;
        }
        return true;
    }
}

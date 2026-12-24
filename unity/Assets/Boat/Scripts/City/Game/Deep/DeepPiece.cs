using System.Runtime.InteropServices;
using UnityEngine;

// One piece of the city under the sea ready for the card (brief 361): a corner's record in the order Unity lays a vertex (its place, its way, its colour, then the light laid in it and what it is made of), its faces, how many of them a body meets, and the boxes of the table of sight it lies in.
[StructLayout(LayoutKind.Sequential)]
public struct DeepCorner
{
    public Vector3 at;
    public uint way;
    public Color32 colour, light, what;

    public static uint Way(Vector3 n) => Eighth(n.x) | Eighth(n.y) << 8 | Eighth(n.z) << 16;

    static uint Eighth(float v) => (byte)(sbyte)Mathf.RoundToInt(Mathf.Clamp(v, -1f, 1f) * 127f);
}

public sealed class DeepPiece
{
    public DeepPart part;
    public int home;
    public bool alone;
    public Vector3 lo, hi;
    public DeepCorner[] corners;
    public int[] faces, boxes;
    public int met;

    public bool Meets => met > 0 && (part == DeepPart.Rock || part == DeepPart.HomeMid || alone && part == DeepPart.RockFar);

    public Vector3 Middle => (lo + hi) * 0.5f;

    public static DeepPiece Of(DeepMesh from, DeepSight sight)
    {
        var m = from.InOrder();
        var p = new DeepPiece { part = m.part, home = m.home, alone = m.alone, met = from.met < 0 ? m.faces.Count : from.met, corners = new DeepCorner[m.at.Count], faces = m.faces.ToArray(), lo = Vector3.one * 1e6f, hi = Vector3.one * -1e6f };
        var boxes = new System.Collections.Generic.SortedSet<int>();
        for (int i = 0; i < p.corners.Length; i++)
        {
            var l = m.light[i];
            p.corners[i] = new DeepCorner { at = m.at[i], way = DeepCorner.Way(m.out_[i]), colour = m.colour[i], light = l, what = new Color32(m.stuff[i].stuff, m.stuff[i].gives, 0, 255) };
            p.lo = Vector3.Min(p.lo, m.at[i]);
            p.hi = Vector3.Max(p.hi, m.at[i]);
            boxes.Add(sight.Of(m.at[i]));
        }
        p.boxes = new int[boxes.Count];
        boxes.CopyTo(p.boxes);
        return p;
    }
}

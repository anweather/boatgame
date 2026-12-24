using System.Collections.Generic;
using UnityEngine;

// One cell of a kept town (TownCell), written and read again in Splits parts so that a machine's cores share it: its near shapes, its rooms and glows, then its far shapes and what a body meets.
public static class TownCellKept
{
    public const int Splits = 3;
    static readonly TownPart[][] Split = { new[] { TownPart.Near }, new[] { TownPart.Rooms, TownPart.Glows, TownPart.Fringe, TownPart.Bare }, new[] { TownPart.FarGlows, TownPart.Plain, TownPart.Skyline } };

    public static void Write(TownPacked w, TownCell c, int split, Dictionary<string, int> looks)
    {
        if (split == 0)
        {
            w.Say(c.at.x);
            w.Say(c.at.y);
            TownWords.V(w, c.foot);
        }
        foreach (var part in Split[split])
        {
            w.Say(c.Of(part).Count);
            foreach (var s in c.Of(part))
            {
                w.Say(looks[s.look]);
                w.Say(s.soft.Count > 0 ? s.soft[0].from : -1);
                w.Shape(s.vertices, s.normals, s.uvs, s.triangles);
            }
        }
        if (split == Splits - 1) w.Shape(c.solid, null, null, c.solidTriangles);
    }

    public static void Read(TownPacked.Read r, TownCell c, int split, string[] looks)
    {
        if (split == 0)
        {
            c.at = new Vector2Int(r.Int(), r.Int());
            c.foot = r.V();
        }
        foreach (var part in Split[split])
        {
            int n = r.Int();
            for (int i = 0; i < n; i++)
            {
                var s = new KitMesh.Skin(looks[r.Int()]);
                int soft = r.Int();
                r.Shape(out var corners, out var normals, out var uvs, out var triangles);
                s.vertices.AddRange(corners);
                s.normals.AddRange(normals);
                if (uvs != null) s.uvs.AddRange(uvs);
                s.triangles.AddRange(triangles);
                if (soft >= 0) s.soft.Add((soft, triangles.Length));
                c.Of(part).Add(s);
            }
        }
        if (split == Splits - 1) r.Shape(out c.solid, out _, out _, out c.solidTriangles);
    }
}

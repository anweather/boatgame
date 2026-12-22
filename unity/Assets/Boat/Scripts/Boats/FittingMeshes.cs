using System.Collections.Generic;
using UnityEngine;

// The boats' fittings' meshes (C180, BoatFittings): each kind made once and shared, at unit size in the frame of the Unity primitive it takes the place of (BoatLook.Round, Part), so every part scaled as before keeps its place; which kind a part takes is by its name.
public static class FittingMeshes
{
    static readonly Dictionary<BoatFittings.Kind, Mesh> made = new();

    public static Mesh Of(BoatFittings.Kind kind)
    {
        if (made.TryGetValue(kind, out var mesh) && mesh != null) return mesh;
        var s = BoatFittings.Make(kind);
        mesh = new Mesh { name = BoatFittings.NameOf(kind), hideFlags = HideFlags.DontSave };
        mesh.SetVertices(s.verts);
        mesh.SetNormals(s.normals);
        mesh.SetUVs(0, s.uvs);
        mesh.SetTriangles(s.tris, 0);
        mesh.RecalculateBounds();
        made[kind] = mesh;
        return mesh;
    }

    public static BoatFittings.Kind ForRound(string name) => name switch
    {
        "Coil" or "Painter coil" => BoatFittings.Kind.Coil,
        "Pail" => BoatFittings.Kind.Pail,
        "Peg" or "Mouthpiece" => BoatFittings.Kind.Peg,
        "Horn" => BoatFittings.Kind.Horn,
        _ => BoatFittings.Kind.Pole,
    };

    public static BoatFittings.Kind ForPart(string name) => name switch
    {
        "Cleat" => BoatFittings.Kind.Cleat,
        "Line" => BoatFittings.Kind.Hank,
        "Cloth" => BoatFittings.Kind.Pennant,
        _ => BoatFittings.Kind.Block,
    };
}

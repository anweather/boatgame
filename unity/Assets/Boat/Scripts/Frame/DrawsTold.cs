using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// A thing drawn many at a time saying what it draws, when somebody counts (#1647, DrawsByKind); else it costs one look at a flag.
public static class DrawsTold
{
    public static void Tell(string kind, in RenderParams rp, Mesh mesh, int part, int copies, Bounds? where = null)
    {
        if (!DrawsByKind.Listening || mesh == null) return;
        var box = where ?? rp.worldBounds;
        DrawsByKind.Tell(kind, box.min, box.max, rp.shadowCastingMode != ShadowCastingMode.ShadowsOnly, rp.shadowCastingMode != ShadowCastingMode.Off, mesh.GetIndexCount(part) / 3 * (long)copies, Passes(rp.material));
    }

    public static void Tell(string kind, in RenderParams rp, Mesh mesh, int part, List<Matrix4x4> places)
    {
        if (!DrawsByKind.Listening || mesh == null || places.Count == 0) return;
        var box = new Bounds(places[0].MultiplyPoint3x4(mesh.bounds.center), Vector3.zero);
        foreach (var place in places) box.Encapsulate(new Bounds(place.MultiplyPoint3x4(mesh.bounds.center), mesh.bounds.size));
        Tell(kind, rp, mesh, part, places.Count, box);
    }

    public static int Passes(Material look) => (Asked(look, "UniversalForward") ? 1 : 0) + (look != null && look.renderQueue <= (int)RenderQueue.GeometryLast && look.FindPass("DepthNormals") >= 0 && Asked(look, "DepthNormals") ? 1 : 0);

    public static bool Shades(Material look) => Asked(look, "ShadowCaster");

    static bool Asked(Material look, string pass) => look == null || look.GetShaderPassEnabled(pass);
}

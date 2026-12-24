using System.Collections.Generic;
using UnityEngine;

// The plain shapes a building without a recipe is drawn in (C39): a box, a flat quad to the way it faces, a face and a triangle added to a skin, a footprint's corners, and a roof pitched along the frontage or flat.
public static class CityBlockSkin
{
    public const float RoofPitch = 0.55f;

    public static bool FlatRoof(CityPlot p) => p.type.role == BuildingRole.Great || p.type.role == BuildingRole.Market;

    internal static IEnumerable<Vector2> Corners(Vector2 mid, Vector2 side, Vector2 front, float w, float d)
    {
        yield return mid - side * (w * 0.5f) - front * (d * 0.5f);
        yield return mid + side * (w * 0.5f) - front * (d * 0.5f);
        yield return mid + side * (w * 0.5f) + front * (d * 0.5f);
        yield return mid - side * (w * 0.5f) + front * (d * 0.5f);
    }

    internal static void Roof(CityBlocks.Skin roofs, CityPlot p, Vector2 mid, Vector2 side, Vector2 front, float w, float d, float top)
    {
        if (FlatRoof(p))
        {
            Box(roofs, new Vector3(mid.x, top + 0.2f, mid.y), side, front, w + 0.4f, 0.4f, d + 0.4f);
            return;
        }
        float ridge = top + d * 0.5f * RoofPitch;
        var e = 0.3f;
        Vector3 P(Vector2 at, float y) => new Vector3(at.x, y, at.y);
        var l0 = mid - side * (w * 0.5f + e) - front * (d * 0.5f + e);
        var r0 = mid + side * (w * 0.5f + e) - front * (d * 0.5f + e);
        var l1 = mid - side * (w * 0.5f + e) + front * (d * 0.5f + e);
        var r1 = mid + side * (w * 0.5f + e) + front * (d * 0.5f + e);
        var lm = mid - side * (w * 0.5f + e);
        var rm = mid + side * (w * 0.5f + e);
        Face(roofs, P(l0, top), P(r0, top), P(rm, ridge), P(lm, ridge));
        Face(roofs, P(r1, top), P(l1, top), P(lm, ridge), P(rm, ridge));
        Tri(roofs, P(l1, top), P(l0, top), P(lm, ridge));
        Tri(roofs, P(r0, top), P(r1, top), P(rm, ridge));
    }

    internal static void Box(CityBlocks.Skin k, Vector3 c, Vector2 side, Vector2 front, float w, float h, float d)
    {
        var x = new Vector3(side.x, 0f, side.y) * (w * 0.5f);
        var z = new Vector3(front.x, 0f, front.y) * (d * 0.5f);
        var y = Vector3.up * (h * 0.5f);
        Face(k, c - x - z - y, c + x - z - y, c + x - z + y, c - x - z + y);
        Face(k, c + x + z - y, c - x + z - y, c - x + z + y, c + x + z + y);
        Face(k, c - x + z - y, c - x - z - y, c - x - z + y, c - x + z + y);
        Face(k, c + x - z - y, c + x + z - y, c + x + z + y, c + x - z + y);
        Face(k, c - x - z + y, c + x - z + y, c + x + z + y, c - x + z + y);
    }

    internal static void Quad(CityBlocks.Skin k, Vector3 foot, Vector2 side, float w, float h, Vector2 facing)
    {
        var x = new Vector3(side.x, 0f, side.y) * (w * 0.5f);
        var a = foot + x;
        var b = foot - x;
        var f = new Vector3(facing.x, 0f, facing.y);
        if (Vector3.Dot(Vector3.Cross(b - a, Vector3.up), f) > 0f) (a, b) = (b, a);
        Face(k, a, b, b + Vector3.up * h, a + Vector3.up * h);
    }

    static void Face(CityBlocks.Skin k, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        int i = k.vertices.Count;
        k.vertices.Add(a); k.vertices.Add(b); k.vertices.Add(c); k.vertices.Add(d);
        k.triangles.Add(i); k.triangles.Add(i + 2); k.triangles.Add(i + 1);
        k.triangles.Add(i); k.triangles.Add(i + 3); k.triangles.Add(i + 2);
    }

    static void Tri(CityBlocks.Skin k, Vector3 a, Vector3 b, Vector3 c)
    {
        int i = k.vertices.Count;
        k.vertices.Add(a); k.vertices.Add(b); k.vertices.Add(c);
        k.triangles.Add(i); k.triangles.Add(i + 2); k.triangles.Add(i + 1);
    }
}

// A corner of an island's rocks near the eye as it lies on the card (697), its fields in the order Unity lays them: place, way out, colour (its green how far the nearest inner corner is), then its stone's colour (1), its nearest edges as halves (2, RockEdges) and its lichen (3). The farther shapes have no edges and keep RocksStep's own corner.
using System.Runtime.InteropServices;
using UnityEngine;

[StructLayout(LayoutKind.Sequential)]
public struct NearRockCorner
{
    public Vector3 position, normal;
    public Color color;
    public Vector4 look;
    public ushort edge0, edge1, edge2, turns;
    public Vector4 lichen;

    public const int Bytes = 80;

    public static NearRockCorner[] Of(RocksStep.Level of, System.Func<float, ushort> half)
    {
        var made = new NearRockCorner[of.verts.Length];
        for (int k = 0; k < made.Length; k++)
        {
            var e = of.edges[k];
            made[k] = new NearRockCorner
            {
                position = of.verts[k], normal = of.normals[k], color = new Color(of.colors[k].r, of.inner[k], of.colors[k].b, of.colors[k].a), look = of.looks != null ? of.looks[k] : default, lichen = of.lichens[k],
                edge0 = half(e.x), edge1 = half(e.y), edge2 = half(e.z), turns = half(e.w),
            };
        }
        return made;
    }
}

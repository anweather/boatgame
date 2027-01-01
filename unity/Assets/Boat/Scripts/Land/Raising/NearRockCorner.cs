// A corner of an island's rocks near the eye as it lies on the card (697), its fields in the order Unity lays them: place, way out in four small numbers as RockCorner has it, colour (its green how far the nearest inner corner is, its alpha also how far the stone turns at the third and fourth edge), then its stone's colour with how far it turns at the first two in the fourth number (1), its nearest edges as halves (2, RockEdges) and its lichen as halves (3). The farther shapes have no edges and keep RocksStep's own corner.
using System.Runtime.InteropServices;
using UnityEngine;

[StructLayout(LayoutKind.Sequential)]
public struct NearRockCorner
{
    public Vector3 position;
    public uint normal;
    public Color color;
    public Vector4 look;
    public uint edgesXY, edgesZW, lichenXY, lichenZW;

    public const int Bytes = 64;

    public static Vector4 Look(Vector4 stone, Vector2 turns) => new(stone.x, stone.y, stone.z, stone.w + 2f * turns.x);

    public static Color Colour(Color told, float inner, Vector2 turns) => new(told.r, inner, told.b, told.a + 2f * turns.y);

    public static NearRockCorner[] Of(RocksStep.Level of)
    {
        var made = new NearRockCorner[of.verts.Length];
        for (int k = 0; k < made.Length; k++)
        {
            var e = of.edges[k];
            var packed = RockCorner.Of(of.verts[k], of.normals[k], of.colors[k], of.lichens[k]);
            made[k] = new NearRockCorner
            {
                position = packed.position, normal = packed.normal, lichenXY = packed.lichenXY, lichenZW = packed.lichenZW,
                color = Colour(of.colors[k], of.inner[k], of.turns[k]), look = Look(of.looks != null ? of.looks[k] : default, of.turns[k]),
                edgesXY = RockCorner.Halves(e.x, e.y), edgesZW = RockCorner.Halves(e.z, e.w),
            };
        }
        return made;
    }
}

using System.Runtime.InteropServices;
using UnityEngine;

// What a corner of the crowd's one mesh is on the card (#607, CrowdTogether), its fields in the order Unity lays them: place, way out, square of the colours and whether it is of the hat, its two bones, their share and whose row it goes by, and how far it moves when seated; and beside it, for the nearest few alone, how far it moves for each of the face's shapes. A corner of a thing in a hand or on the ground (HeldTogether) is a place, a way out and a colour.
[StructLayout(LayoutKind.Sequential)]
public struct CrowdCorner
{
    public Vector3 at, way;
    public Vector2 square;
    public Vector4 bones, seated;
}

[StructLayout(LayoutKind.Sequential)]
public struct CrowdFaceCorner
{
    public Vector4 lids, opens, rounds;
}

[StructLayout(LayoutKind.Sequential)]
public struct HeldCorner
{
    public Vector3 at, way;
    public Vector2 square;
}

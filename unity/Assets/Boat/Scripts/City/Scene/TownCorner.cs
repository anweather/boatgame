using System.Runtime.InteropServices;
using UnityEngine;

// A town's corner as it is handed whole to the graphics card where light was laid on it (TownDrawn): its fields in the order Unity lays them, place, way out, paint.
[StructLayout(LayoutKind.Sequential)]
public struct TownCorner
{
    public const int Bytes = 32;

    public Vector3 at, way;
    public Vector2 uv;
}

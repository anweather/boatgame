using System.Collections.Generic;
using UnityEngine;

// The box round the plants of one draw, from where each stands and the box of its mesh, with room for the wind: a draw that throws shadows is made again for every part of the sun's shadow and for each of a fire's six faces, and only its box lets the engine leave out those it does not reach.
public static class PlantBox
{
    public const float Sways = 0.15f, Spare = 0.5f;

    public static (Vector3 low, Vector3 high) Round(List<Matrix4x4> places, Vector3 c, Vector3 e)
    {
        float lx = float.MaxValue, ly = float.MaxValue, lz = float.MaxValue, hx = float.MinValue, hy = float.MinValue, hz = float.MinValue;
        for (int i = 0; i < places.Count; i++)
        {
            var m = places[i];
            float x = m.m00 * c.x + m.m01 * c.y + m.m02 * c.z + m.m03, y = m.m10 * c.x + m.m11 * c.y + m.m12 * c.z + m.m13, z = m.m20 * c.x + m.m21 * c.y + m.m22 * c.z + m.m23;
            float ex = Mathf.Abs(m.m00) * e.x + Mathf.Abs(m.m01) * e.y + Mathf.Abs(m.m02) * e.z, ey = Mathf.Abs(m.m10) * e.x + Mathf.Abs(m.m11) * e.y + Mathf.Abs(m.m12) * e.z, ez = Mathf.Abs(m.m20) * e.x + Mathf.Abs(m.m21) * e.y + Mathf.Abs(m.m22) * e.z;
            float room = Spare + Sways * 2f * Mathf.Max(ex, Mathf.Max(ey, ez));
            lx = Mathf.Min(lx, x - ex - room);
            ly = Mathf.Min(ly, y - ey - room);
            lz = Mathf.Min(lz, z - ez - room);
            hx = Mathf.Max(hx, x + ex + room);
            hy = Mathf.Max(hy, y + ey + room);
            hz = Mathf.Max(hz, z + ez + room);
        }
        return places.Count > 0 ? (new Vector3(lx, ly, lz), new Vector3(hx, hy, hz)) : (Vector3.zero, Vector3.zero);
    }
}

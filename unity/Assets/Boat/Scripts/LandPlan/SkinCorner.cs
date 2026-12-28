using System;
using UnityEngine;

// Where the faces of a rock meet inside one small cube, for the skins laid over rock (RockSkin, BrokenSkin): the place nearest all the planes that cross the cube's edges, drawn toward the middle of the crossings the more, the softer it is asked.
public static class SkinCorner
{
    public static Vector3 Of(Span<Vector3> hits, Span<Vector3> slopes, int count, float soft)
    {
        var mass = Vector3.zero;
        for (int k = 0; k < count; k++) mass += hits[k];
        mass /= count;
        float xx = soft, yy = soft, zz = soft, xy = 0f, xz = 0f, yz = 0f, bx = 0f, by = 0f, bz = 0f;
        for (int k = 0; k < count; k++)
        {
            var n = slopes[k];
            float d = Vector3.Dot(n, hits[k] - mass);
            xx += n.x * n.x;
            yy += n.y * n.y;
            zz += n.z * n.z;
            xy += n.x * n.y;
            xz += n.x * n.z;
            yz += n.y * n.z;
            bx += n.x * d;
            by += n.y * d;
            bz += n.z * d;
        }
        float a = yy * zz - yz * yz, b = xz * yz - xy * zz, c = xy * yz - xz * yy, det = xx * a + xy * b + xz * c;
        if (!(Mathf.Abs(det) > 1e-9f)) return mass;
        float e = xx * zz - xz * xz, f = xy * xz - xx * yz, g = xx * yy - xy * xy;
        return mass + new Vector3(a * bx + b * by + c * bz, b * bx + e * by + f * bz, c * bx + f * by + g * bz) / det;
    }
}

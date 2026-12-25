// Which boxes of a stand the eye has in its picture and how far each is (#1647): all of them in one loop of plain sums over their corners. Asked of the engine box by box (Bounds.ClosestPoint, GeometryUtility.TestPlanesAABB), the thousand squares of an island's plants took a good part of a millisecond in every frame. A plane is its way inward and its distance, as the engine's; a box touching one is in.
using System;
using UnityEngine;

public sealed class BoxesSeen
{
    const int Planes = 6;

    readonly float[] planes = new float[Planes * 4];
    public float[] Away { get; private set; } = Array.Empty<float>();
    public bool[] InPicture { get; private set; } = Array.Empty<bool>();

    public void Plane(int k, Vector3 inward, float distance)
    {
        planes[k * 4] = inward.x;
        planes[k * 4 + 1] = inward.y;
        planes[k * 4 + 2] = inward.z;
        planes[k * 4 + 3] = distance;
    }

    public void Look(Vector3 eye, Vector3[] lo, Vector3[] hi, int count)
    {
        if (Away.Length < count)
        {
            Away = new float[count];
            InPicture = new bool[count];
        }
        float[] away = Away;
        bool[] seen = InPicture;
        float ex = eye.x, ey = eye.y, ez = eye.z;
        for (int k = 0; k < count; k++)
        {
            Vector3 low = lo[k], high = hi[k];
            float lx = low.x, ly = low.y, lz = low.z, hx = high.x, hy = high.y, hz = high.z;
            float dx = ex < lx ? lx - ex : ex > hx ? ex - hx : 0f, dy = ey < ly ? ly - ey : ey > hy ? ey - hy : 0f, dz = ez < lz ? lz - ez : ez > hz ? ez - hz : 0f;
            away[k] = Mathf.Sqrt(dx * dx + dy * dy + dz * dz);
            bool inside = true;
            for (int p = 0; p < planes.Length && inside; p += 4)
            {
                float a = planes[p], b = planes[p + 1], c = planes[p + 2];
                inside = a * (a > 0f ? hx : lx) + b * (b > 0f ? hy : ly) + c * (c > 0f ? hz : lz) + planes[p + 3] >= 0f;
            }
            seen[k] = inside;
        }
    }
}

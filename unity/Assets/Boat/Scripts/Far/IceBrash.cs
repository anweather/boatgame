using System.Collections.Generic;
using UnityEngine;

// The brash before the ice wall (W06, unity/docs/sky-and-light.md "Drifting ice"): a field of broken ice packed on the water along the face's foot, thickest against the face and thinning to Out off it, in streaks the current and the wind draw along the wall; laid as a band whose columns follow the face's bays and headlands round the eye, its chips drawn by Boat/IceBrash from each place's distance off the face (Cover), the same on every machine (D2); the near band's points rise and fall on the sea's own swell.
public static class IceBrash
{
    public const float Out = 700f, Each = 10f, Reach = 1200f, MoveBy = 200f, Off = 4f, RideWithin = 140f, RingRideWithin = 700f;
    public const float Packed = 0.75f, Thin = 0.03f, Falls = 160f;

    public static readonly float[] Rows = { 0f, 4f, 9f, 15f, 22f, 30f, 40f, 52f, 66f, 82f, 100f, 122f, 148f, 178f, 214f, 256f, 304f, 360f, 424f, 496f, 576f, 662f, 700f };

    public static float Cover(float off) => off < 0f || off > Out ? 0f : Thin + (Packed - Thin) * Mathf.Exp(-off / Falls) * Mathf.Clamp01((Out - off) / 80f);

    public static int Columns => Mathf.RoundToInt(2f * Reach / Each) + 1;

    public static void Band(int seed, float middle, List<Vector3> points, List<Vector2> uv, List<int> triangles)
    {
        points.Clear();
        uv.Clear();
        triangles.Clear();
        int columns = Columns, rows = Rows.Length;
        float from = Mathf.Round(middle / Each) * Each - Reach;
        for (int i = 0; i < columns; i++)
        {
            float x = from + i * Each;
            float face = IceWall.FaceZ(seed, x);
            for (int j = 0; j < rows; j++)
            {
                float off = Off + Rows[j];
                points.Add(new Vector3(x, 0f, face - off));
                uv.Add(new Vector2(off, 0f));
            }
        }
        for (int i = 1; i < columns; i++)
            for (int j = 1; j < rows; j++)
            {
                int a = (i - 1) * rows + j - 1, b = i * rows + j - 1;
                triangles.Add(a); triangles.Add(a + 1); triangles.Add(b);
                triangles.Add(b); triangles.Add(a + 1); triangles.Add(b + 1);
            }
    }
}

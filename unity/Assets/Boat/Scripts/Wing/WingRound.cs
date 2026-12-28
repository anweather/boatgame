using UnityEngine;

// The round the white of a cloud is drawn on (brief 412, WingWhite), plain: a box's six faces drawn out onto a ball, seen from within, so that it covers every way one looks with few corners.
public static class WingRound
{
    const int Each = 6;

    const int Row = Each + 1;
    static readonly Vector3[] Ways = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };

    public static void Laid(out Vector3[] at, out int[] triangles)
    {
        at = new Vector3[Ways.Length * Row * Row];
        triangles = new int[Ways.Length * Each * Each * 6];
        for (int c = 0; c < at.Length; c++) at[c] = Corner(c / (Row * Row), c / Row % Row, c % Row);
        for (int q = 0; q < triangles.Length / 6; q++)
        {
            int a = q / (Each * Each) * Row * Row + q / Each % Each * Row + q % Each, b = a + Row;
            (triangles[6 * q], triangles[6 * q + 1], triangles[6 * q + 2]) = (a, a + 1, b);
            (triangles[6 * q + 3], triangles[6 * q + 4], triangles[6 * q + 5]) = (b, a + 1, b + 1);
        }
    }

    static Vector3 Corner(int face, int i, int j)
    {
        Vector3 n = Ways[face], u = Mathf.Abs(n.y) > 0.5f ? Vector3.right : Vector3.up, v = Vector3.Cross(n, u);
        return (n + u * (2f * i / Each - 1f) + v * (2f * j / Each - 1f)).normalized;
    }
}

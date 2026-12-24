using System.Collections.Generic;
using UnityEngine;

// The ice wall's face as mesh data round a place along it (W03): columns FineStep apart near and Step apart further, each of Rows rows from under the water over the sea-cut notch, the towers, the cornice and the snow behind (ColumnAt), pushed back where it is bitten (Dented), its normals, and how far each point lies sheltered from the light (Shelter).
public static class IceStrip
{
    public const float Step = 20f, FineStep = 2.5f, Span = 32000f;
    public const float ShelterReach = 45f;
    static readonly float[] FaceShares = { 0.12f, 0.22f, 0.32f, 0.42f, 0.52f, 0.62f, 0.72f, 0.82f, 0.92f };

    public static float StripMiddle(float x, float held) => Mathf.Abs(World.Toward(held, x)) < IceWall.MoveBy ? held : Mathf.Round(x / Step) * Step;

    public const int Rows = 20, SnowRow = 14;

    static int CoarseColumns => Mathf.RoundToInt((Span - IceWall.FineHalf) / Step);

    static int FineColumns => Mathf.RoundToInt(2f * IceWall.FineHalf / FineStep);

    public static int Columns => 2 * CoarseColumns + FineColumns + 1;

    public static float ColumnX(float middle, int c)
    {
        int coarse = CoarseColumns, fine = FineColumns;
        if (c < coarse) return middle - Span + c * Step;
        if (c < coarse + fine) return middle - IceWall.FineHalf + (c - coarse) * FineStep;
        return middle + IceWall.FineHalf + (c - coarse - fine) * Step;
    }

    public static int ColumnOf(float middle, float x)
    {
        int coarse = CoarseColumns, fine = FineColumns;
        float off = World.Toward(middle, x);
        if (off < -IceWall.FineHalf) return Mathf.Clamp(Mathf.FloorToInt((off + Span) / Step), 0, coarse - 1);
        if (off < IceWall.FineHalf) return coarse + Mathf.Clamp(Mathf.RoundToInt((off + IceWall.FineHalf) / FineStep), 0, fine - 1);
        return Mathf.Min(Columns - 1, coarse + fine + Mathf.CeilToInt((off - IceWall.FineHalf) / Step));
    }

    public static void Strip(int seed, float middle, List<Vector3> points, List<Vector2> uv, List<Vector2> look, List<int> triangles, System.Func<float, float> dent = null)
    {
        points.Clear();
        uv.Clear();
        look.Clear();
        triangles.Clear();
        int columns = Columns;
        var outward = new float[Rows];
        var up = new float[Rows];
        var set = new float[Rows];
        for (int c = 0; c < columns; c++)
        {
            float x = ColumnX(middle, c);
            float face = IceWall.FaceZ(seed, x);
            float shade = ColumnAt(seed, x, outward, up, set);
            float d = dent != null ? dent(x) : 0f;
            for (int row = 0; row < Rows; row++)
            {
                points.Add(new Vector3(x, up[row], Dented(face, outward[row], d, row)));
                uv.Add(new Vector2(x, row));
                look.Add(new Vector2(set[row], shade));
            }
            if (c == 0) continue;
            int a0 = (c - 1) * Rows, b0 = c * Rows;
            for (int row = 0; row + 1 < Rows; row++)
            {
                triangles.Add(a0 + row); triangles.Add(a0 + row + 1); triangles.Add(b0 + row);
                triangles.Add(b0 + row); triangles.Add(a0 + row + 1); triangles.Add(b0 + row + 1);
            }
        }
    }

    public static float ColumnAt(int seed, float x, float[] outward, float[] up, float[] set)
    {
        int faceRows = FaceShares.Length;
        float baseHigh = IceWall.Height(seed, x);
        var piece = IceWall.PieceAt(seed, x);
        int b = piece.block;
        int tower = IceWall.TowerAt(seed, x);
        float stand = IceWall.TowerStep * (2f * IceWall.Unit(seed, tower, IceWall.TowerSalt + 1) - 1f) * (1f - piece.crevasse);
        bool tiered = IceWall.Unit(seed, tower, IceWall.TowerSalt + 2) < 0.4f;
        float tierAt = 0.35f + 0.35f * IceWall.Unit(seed, tower, IceWall.TowerSalt + 3), tierBack = 5f + 5f * IceWall.Unit(seed, tower, IceWall.TowerSalt + 4);
        float high = IceWall.TopAt(seed, x, piece) + IceWall.TowerTop * (2f * IceWall.Unit(seed, tower, IceWall.TowerSalt + 5) - 1f) * (1f - piece.crevasse);
        float bulk = IceWall.Bulk * (0.75f * IceWall.Smooth(seed, x, 320f, IceWall.PieceSalt + 8) + 0.3f * (2f * IceWall.Unit(seed, b, IceWall.PieceSalt + 4) - 1f)), lean = -5f + 17f * IceWall.Unit(seed, b, IceWall.PieceSalt + 5), cornice = 1f + 2.5f * IceWall.Unit(seed, b, IceWall.PieceSalt + 6);
        float notch = 6f + 8f * (0.5f + 0.5f * IceWall.Smooth(seed, x, IceWall.NotchCell, IceWall.NotchSalt));
        float rough = 1.5f * IceWall.Smooth(seed, x, 7f, IceWall.NotchSalt + 1);
        float low = IceWall.Open(piece, 0f);
        outward[0] = 14f; up[0] = -14f; set[0] = 0f;
        outward[1] = -low; up[1] = -0.5f; set[1] = low;
        outward[2] = -notch - low; up[2] = 0.6f; set[2] = low + notch;
        outward[3] = -0.8f * notch - low; up[3] = 7f; set[3] = low + notch;
        outward[4] = 0.3f * bulk - 0.5f - low + rough + 0.5f * stand; up[4] = 11f; set[4] = low;
        for (int f = 0; f < faceRows; f++)
        {
            float share = FaceShares[f], open = IceWall.Open(piece, share);
            outward[5 + f] = bulk + 4.5f * (2f * IceWall.Unit(seed, b, IceWall.PieceSalt + 10 + f) - 1f) + lean * share * share - open + rough + stand - (tiered && share > tierAt ? tierBack : 0f);
            up[5 + f] = 11f + (high - 11f) * share;
            set[5 + f] = open;
        }
        int top = 5 + faceRows;
        float r = piece.recess, shift = stand - (tiered ? tierBack : 0f), overhang = cornice * 1.8f;
        outward[top] = bulk + lean * 0.85f - 1.5f - r + shift; up[top] = high - 3f - 2f * IceWall.Unit(seed, b, IceWall.PieceSalt + 9); set[top] = r;
        outward[top + 1] = bulk + lean + overhang - r + shift; up[top + 1] = high - 0.6f; set[top + 1] = r;
        outward[top + 2] = bulk + lean + overhang * 0.4f - r + shift; up[top + 2] = high + 1.6f; set[top + 2] = r;
        outward[top + 3] = -45f - r; up[top + 3] = Mathf.Lerp(high, baseHigh * 1.02f, 0.5f); set[top + 3] = 0f;
        outward[top + 4] = -140f; up[top + 4] = baseHigh * 1.06f; set[top + 4] = 0f;
        outward[top + 5] = -900f; up[top + 5] = baseHigh * 1.18f; set[top + 5] = 0f;
        return IceWall.Unit(seed, b, IceWall.PieceSalt + 7);
    }

    public static int FaceRowsTop => 5 + FaceShares.Length + 2;

    static readonly float[] BackGaps = { 12f, 50f, 200f };

    public static float Dented(float face, float outward, float dent, int row)
    {
        float z = face - outward;
        if (dent <= 0f) return z;
        int back = row - FaceRowsTop - 1;
        if (back < 0) return z + dent;
        return Mathf.Max(z, face + dent + BackGaps[Mathf.Min(back, BackGaps.Length - 1)]);
    }

    public static void Placed(int seed, float x, float dent, float[] outward, float[] up, float[] set, Vector3[] into, int at)
    {
        float face = IceWall.FaceZ(seed, x);
        ColumnAt(seed, x, outward, up, set);
        for (int row = 0; row < Rows; row++) into[at + row] = new Vector3(x, up[row], Dented(face, outward[row], dent, row));
    }

    public static void Normals(Vector3[] points, int columns, int from, int to, Vector3[] normals)
    {
        from = Mathf.Max(0, from);
        to = Mathf.Min(columns - 1, to);
        for (int c = from; c <= to; c++)
            for (int row = 0; row < Rows; row++) normals[c * Rows + row] = Vector3.zero;
        for (int c = Mathf.Max(1, from); c <= Mathf.Min(columns - 1, to + 1); c++)
        {
            int a0 = (c - 1) * Rows, b0 = c * Rows;
            for (int row = 0; row + 1 < Rows; row++)
            {
                Face(points, normals, a0 + row, a0 + row + 1, b0 + row, from * Rows, (to + 1) * Rows);
                Face(points, normals, b0 + row, a0 + row + 1, b0 + row + 1, from * Rows, (to + 1) * Rows);
            }
        }
        for (int c = from; c <= to; c++)
            for (int row = 0; row < Rows; row++) normals[c * Rows + row] = normals[c * Rows + row].normalized;
    }

    static void Face(Vector3[] points, Vector3[] normals, int i, int j, int k, int lo, int hi)
    {
        var n = Vector3.Cross(points[j] - points[i], points[k] - points[i]).normalized;
        if (i >= lo && i < hi) normals[i] += n;
        if (j >= lo && j < hi) normals[j] += n;
        if (k >= lo && k < hi) normals[k] += n;
    }

    public static void Shelter(List<Vector3> points, List<Vector3> shelter)
    {
        shelter.Clear();
        int columns = points.Count / Rows;
        for (int c = 0; c < columns; c++)
            for (int row = 0; row < Rows; row++) shelter.Add(ShelterAt(points, columns, c, row));
    }

    public static Vector3 ShelterAt(IReadOnlyList<Vector3> points, int columns, int c, int row)
    {
        int top = FaceRowsTop;
        if (row < 1 || row > top) return Vector3.zero;
        var p = points[c * Rows + row];
        float left = 0f, right = 0f, above = 0f;
        for (int k = c - 1; k >= 0; k--)
        {
            var q = points[k * Rows + row];
            float apart = p.x - q.x;
            if (apart > ShelterReach) break;
            left = Mathf.Max(left, (p.z - q.z) / Mathf.Max(apart, 0.5f));
        }
        for (int k = c + 1; k < columns; k++)
        {
            var q = points[k * Rows + row];
            float apart = q.x - p.x;
            if (apart > ShelterReach) break;
            right = Mathf.Max(right, (p.z - q.z) / Mathf.Max(apart, 0.5f));
        }
        for (int r = row + 1; r <= top; r++)
        {
            var q = points[c * Rows + r];
            float rise = q.y - p.y;
            if (rise > 0.5f) above = Mathf.Max(above, (p.z - q.z) / rise);
        }
        return new Vector3(Mathf.Min(left, 4f), Mathf.Min(right, 4f), Mathf.Min(above, 4f));
    }
}

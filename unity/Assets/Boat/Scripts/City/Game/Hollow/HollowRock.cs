using UnityEngine;

// The hollow's rock as the game draws and stands on it (-hollow), kept in its file: cubes of it at two finenesses, every corner in the broken cliffs' own record (CliffPiece.Corner: how white the stone is there, its tone, how open it lies, its way out), with the laid light's sixteen bytes a corner beside it, and the lake's bed, which is stood on and under black water never drawn; and its stone's colours as light.
public sealed class HollowSkinPart
{
    public Vector3[] at = System.Array.Empty<Vector3>(), way = System.Array.Empty<Vector3>();
    public Vector2[] made = System.Array.Empty<Vector2>();
    public int[] tris = System.Array.Empty<int>();
    public LaidCorner[] light = System.Array.Empty<LaidCorner>();

    public bool Empty => tris.Length == 0;

    static byte Byte(float v) => (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(v));

    public CliffPiece.Corner[] Corners()
    {
        var all = new CliffPiece.Corner[at.Length];
        for (int i = 0; i < all.Length; i++)
        {
            var (white, tone) = HollowRock.Paint(made[i].x);
            all[i] = new CliffPiece.Corner { at = at[i], look = new Color32(Byte(white), Byte(tone), 0, Byte(made[i].y)), way = new Color32(Byte(way[i].x * 0.5f + 0.5f), Byte(way[i].y * 0.5f + 0.5f), Byte(way[i].z * 0.5f + 0.5f), 255) };
        }
        return all;
    }
}

public sealed class HollowRockPiece
{
    public Vector3 foot;
    public HollowSkinPart near = new(), far = new(), bed = new();

    public (Vector3[] at, int[] tris) Stood()
    {
        if (foot.y - HollowRock.Cube * 0.5f > HollowRock.StoodTo) return (System.Array.Empty<Vector3>(), System.Array.Empty<int>());
        var at = new Vector3[near.at.Length + bed.at.Length];
        near.at.CopyTo(at, 0);
        bed.at.CopyTo(at, near.at.Length);
        var tris = new int[near.tris.Length + bed.tris.Length];
        near.tris.CopyTo(tris, 0);
        for (int i = 0; i < bed.tris.Length; i++) tris[near.tris.Length + i] = near.at.Length + bed.tris[i];
        return (at, tris);
    }
}

public static class HollowRock
{
    public const float Cube = 48f, PavedWhite = 0.62f, StoodTo = 62f;
    public static readonly (Vector2 low, Vector2 high) Lake = (new Vector2(-164f, -190f), new Vector2(172f, 62f));

    public static readonly Vector4 Old = new(0.215f, 0.2f, 0.19f, 1f), Dark = new(0.09f, 0.083f, 0.078f, 1f), White = new(0.5f, 0.47f, 0.41f, 1f), Soft = new(0.3f, 0.27f, 0.23f, 1f), Turf = new(0.05f, 0.05f, 0.045f, 1f);

    public static (float white, float tone) Paint(float made) => made > 0.5f ? (Mathf.Lerp(PavedWhite, 0.8f, 2f * made - 1f), 0.72f) : (2f * made, 0.4f + 0.3f * made);

    public static Vector3 Colour(float made) => Vector3.Lerp(new Vector3(Old.x, Old.y, Old.z), new Vector3(White.x, White.y, White.z), Paint(made).white);
}

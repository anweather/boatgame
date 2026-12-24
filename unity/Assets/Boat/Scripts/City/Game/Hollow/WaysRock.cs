using UnityEngine;

// The rock of the two ways to the city in the cave (-hollow-ways) as the game draws it and stands on it, kept in their file: cubes of it, finer where it is narrow, each corner with what the cave's own shader (City/Game/Shaders/CaveRock.shader) asks of it: how white, wet, open and worn by hands it is, how the water went over it, how much mud it kept and how high it lies over the water; and the bed under black water, stood on and never drawn. All of it lies in the hall's own metres (HollowPlan), so that no light has to be turned.
public struct WaysCorner
{
    public Vector3 at;
    public Color32 look, way, work;
}

public sealed class WaysPart
{
    public Vector3[] at = System.Array.Empty<Vector3>(), way = System.Array.Empty<Vector3>();
    public Color32[] look = System.Array.Empty<Color32>(), work = System.Array.Empty<Color32>();
    public int[] tris = System.Array.Empty<int>();
    public LaidCorner[] light = System.Array.Empty<LaidCorner>();

    public bool Empty => tris.Length == 0;

    static byte Half(float v) => (byte)Mathf.RoundToInt(127.5f + 127.5f * Mathf.Clamp(v, -1f, 1f));

    public WaysCorner[] Corners()
    {
        var all = new WaysCorner[at.Length];
        for (int i = 0; i < all.Length; i++) all[i] = new WaysCorner { at = at[i], look = look[i], way = new Color32(Half(way[i].x), Half(way[i].y), Half(way[i].z), 255), work = work[i] };
        return all;
    }
}

public sealed class WaysPiece
{
    public Vector3 foot;
    public float size;
    public WaysPart near = new(), far = new(), bed = new();
    public WaysCorner[] nearCorners, farCorners;
    public (Vector3[] at, int[] tris) stood;

    public void Readied() => (nearCorners, farCorners, stood) = (near.Corners(), far.Corners(), Stood());

    public void Handed() => (near, far, bed, nearCorners, farCorners, stood) = (new(), new(), new(), null, null, default);

    public (Vector3[] at, int[] tris) Stood()
    {
        var at = new Vector3[near.at.Length + bed.at.Length];
        for (int i = 0; i < at.Length; i++) at[i] = i < near.at.Length ? near.at[i] : bed.at[i - near.at.Length];
        var tris = new int[near.tris.Length + bed.tris.Length];
        for (int i = 0; i < near.tris.Length; i++) tris[i] = near.tris[i];
        for (int i = 0; i < bed.tris.Length; i++) tris[near.tris.Length + i] = near.at.Length + bed.tris[i];
        return (at, tris);
    }
}

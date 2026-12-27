using UnityEngine;

// One plant of the island flora's new kinds (F60, docs/design/studies/island-flora/) as numbers, as the beach's and inland's planners give theirs: its kind, its foot on the island (local to the plan's centre), its size in metres (across, high, along), its turn in degrees, which of its kind's shapes it is, and its trunk's radius for a tree a sailor cannot walk through (0 for none), and how far its top has been bent by the wind (lean, its share of the height, 0 where nothing leans).
public struct FloraPiece
{
    public FloraKind kind;
    public Vector3 at, size;
    public float turn, trunk;
    public int shape;
    public Vector2 lean;

    public Matrix4x4 Stood(Vector3 at)
    {
        var m = Matrix4x4.TRS(at, Quaternion.Euler(0f, turn, 0f), size);
        m.m01 += lean.x * size.y;
        m.m21 += lean.y * size.y;
        return m;
    }


    public Vector2 Local => new Vector2(at.x, at.z);
    public float Reach => 0.5f * Mathf.Max(size.x, size.z);
}

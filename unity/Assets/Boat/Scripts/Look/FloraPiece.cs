using UnityEngine;

// One plant of the island flora's new kinds (F60, docs/design/studies/island-flora/) as numbers, as the beach's and inland's planners give theirs: its kind, its foot on the island (local to the plan's centre), its size in metres (across, high, along), its turn in degrees, which of its kind's shapes it is, and its trunk's radius for a tree a sailor cannot walk through (0 for none).
public struct FloraPiece
{
    public FloraKind kind;
    public Vector3 at, size;
    public float turn, trunk;
    public int shape;

    public Vector2 Local => new Vector2(at.x, at.z);
    public float Reach => 0.5f * Mathf.Max(size.x, size.z);
}

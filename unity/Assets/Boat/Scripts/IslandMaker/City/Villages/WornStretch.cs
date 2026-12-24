using UnityEngine;

// One stretch of a worn way (WornNet): how many doors it carries, and so how wide and how worn it is.
public sealed class WornStretch
{
    public readonly Vector2[] line;
    public readonly int carried;
    public readonly bool fromDoor, toEnd;

    public WornStretch(Vector2[] line, int carried, bool fromDoor, bool toEnd)
    {
        this.line = line;
        this.carried = carried;
        this.fromDoor = fromDoor;
        this.toEnd = toEnd;
    }

    public const float HalfLeast = 0.45f, HalfADoor = 0.22f, HalfMost = 1.2f, WearLeast = 0.45f, WearADoor = 0.15f;

    public float Half => Mathf.Min(HalfMost, HalfLeast + HalfADoor * Mathf.Sqrt(carried));
    public float Wear => Mathf.Min(1f, WearLeast + WearADoor * Mathf.Sqrt(carried));

    public float Length
    {
        get
        {
            float l = 0f;
            for (int i = 1; i < line.Length; i++) l += Vector2.Distance(line[i - 1], line[i]);
            return l;
        }
    }

    public WornPath AsPath(PathGround ground, int seed) => WornPath.Along(line, Half, Wear, ground, seed);
}

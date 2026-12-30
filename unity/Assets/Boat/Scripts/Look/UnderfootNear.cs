using UnityEngine;

// Which pieces of an island's ground are drawn with what lies near the eye compiled in (#1709): a piece whose nearest point is within Within, let go past Till, so that standing on the line changes nothing. The shader's own look is gone at FloorTo metres (Underfoot.hlsl), short of Within by more than the eye moves between two looks, so both materials show the same picture where one takes over from the other, and what is farther pays nothing for it. A cell with a gravel stream in it (GravelFine) wears its own near material StreamsFurther metres more, for a stream is seen from far off; of two islands with streams so near the eye the nearer draws them, and gives them up only to one nearer still by StreamsKept (StreamsTake). Where the water's dirt stays (LeftFine) the near material is worn LeftFurther metres more, for the finer edges of a stream and its gravel are seen from far off.
public static class UnderfootNear
{
    public const float FloorTo = 42f, Within = 46f, Till = 54f, LooksPast = 1f, StreamsFurther = 250f, StreamsKept = 10f;

    public static bool StreamsTake(float away, bool held, bool another, float anothers) => away < Till + StreamsFurther && (held || !another || away < anothers - StreamsKept);

    public const float LeftFurther = 170f;

    public static bool At(float away, bool was, float further = 0f) => away - further < (was ? Till : Within);

    public static float Away(Vector3 eye, Vector3 lo, Vector3 hi) => (Vector3.Max(lo, Vector3.Min(hi, eye)) - eye).magnitude;
}

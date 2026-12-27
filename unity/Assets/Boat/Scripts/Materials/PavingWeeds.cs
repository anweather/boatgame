using UnityEngine;

// How near the weeds in paving (PavingGrowth) are drawn (#1769): each has a distance of its own at which it is gone, never farther than where it is FewDots dots tall on the screen nor than Farthest, and for most a good deal nearer by its rank, so that they grow fewer all the way out and end at no line; over the last Sinks of its way each shrinks into its joint instead of going out at once. LevelAt is which of its plant's shapes it wears, the whole one only while it is near for its size. Dot is the angle one dot of the screen takes, in radians.
public static class PavingWeeds
{
    public const float FewDots = 9f, Farthest = 38f, SoonestShare = 0.16f, Sinks = 0.3f, WholeTo = 5f, LowTo = 22f, Tall = 0.32f, Moved = 0.4f;

    public static float DotOf(float fieldOfView, float dotsHigh) => 2f * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Max(1f, dotsHigh);

    public static float ReachOf(float size, float rank, float dot) => Mathf.Min(Farthest, size * Tall / (FewDots * dot)) * Mathf.Lerp(SoonestShare, 1f, rank * rank * rank);

    public static float Shown(float size, float rank, float away, float dot)
    {
        float reach = ReachOf(size, rank, dot), t = Mathf.Clamp01((reach - away) / (Sinks * reach));
        return t * (2f - t);
    }

    public static int LevelAt(float size, float away) => away < WholeTo * size ? 0 : away < LowTo * size ? 1 : 2;
}

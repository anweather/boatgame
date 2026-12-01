using UnityEngine;

// The surf as it is drawn (F45): the sea's shader holds one island's bed at a time and draws that island's surf by a share that comes in across the island's hand-over from its far shape (Reach.FarLeft, F40) and moves over time, so a shore's surf never switches on or off in a frame; a nearer island's bed takes the shader's place only once the drawn one's surf has gone out.

public sealed class SurfShown
{
    public const float FadeSeconds = 1f, NearerBy = 25f;

    public float Share { get; private set; }

    public static float ByDistance(IslandPlan plan, float away) => 1f - Reach.FarLeft(plan, away);

    public static bool Takes(float drawnAway, float otherAway) => otherAway < drawnAway - NearerBy;

    public bool Step(bool drawnWanted, float wantedShare, float seconds)
    {
        float by = Mathf.Max(seconds, 0f) / FadeSeconds;
        if (!drawnWanted)
        {
            Share = Mathf.Max(0f, Share - by);
            return Share <= 0f;
        }
        Share = Mathf.MoveTowards(Share, Mathf.Clamp01(wantedShare), by);
        return false;
    }

    public void Gone() => Share = 0f;

    public void Snap(float share) => Share = Mathf.Clamp01(share);
}

using UnityEngine;

// A hand down at the sand, as it is drawn (453: "the hands playing with the sand animation is not very good"): open, its palm lies flat on the sand over the place it works, the fingers ahead and a little inward; closing, it scoops, the fingers curling as it turns its palm toward the other hand and comes up with its handful. Before, the wrist was put on the sand and the hand hung from it as it did while standing, its fingers in the ground.
public static class SandHandLaid
{
    public const float ClosesIn = 0.16f, PalmAhead = 0.085f, PalmOver = 0.028f, Lifted = 0.075f, Scoop = 0.034f, Curls = 0.85f;

    public readonly struct Laid
    {
        public readonly Vector3 wrist, fingers, palm;
        public readonly float curl;

        public Laid(Vector3 wrist, Vector3 fingers, Vector3 palm, float curl) => (this.wrist, this.fingers, this.palm, this.curl) = (wrist, fingers, palm, curl);
    }

    public static float Closing(float share, bool shut, float dt) => Mathf.MoveTowards(share, shut ? 1f : 0f, dt / ClosesIn);

    public static Laid On(int i, Vector3 sand, Quaternion body, float share)
    {
        float side = i == 0 ? -1f : 1f, s = Mathf.SmoothStep(0f, 1f, share);
        var fingers = (body * new Vector3(-side * Mathf.Lerp(0.22f, 0.45f, s), Mathf.Lerp(-0.06f, -0.3f, s), 1f)).normalized;
        var palm = Vector3.ProjectOnPlane(body * new Vector3(-side * s, Mathf.Lerp(-1f, -0.15f, s), 0f), fingers).normalized;
        var over = sand + Vector3.up * (PalmOver + Lifted * s);
        return new Laid(over - fingers * PalmAhead, fingers, palm, Curls * s);
    }
}

using System.Collections.Generic;
using UnityEngine;

// The lights a grass fire's front casts (I26b): up to FrontLightsHeld of the fire lights' slots held at places along its feet, the first the nearest to the eye and each next one the farthest from those held, and the front's far glow at their middle; let go when nothing burns.
public sealed class ValleyFrontLights
{
    const int FrontLightsHeld = 3;
    const float FrontLightUp = 1.2f, FrontReach = 30f, FrontBrightEach = 11f, FrontBrightMost = 34f, FrontLightWide = 3f;
    static readonly Color FrontGlow = new(1f, 0.42f, 0.12f);
    static readonly int[] FrontSlots = { FireLights.Valley, 6, 7 };
    Vector4 farHeld;
    public readonly Vector3[] spots = new Vector3[FrontLightsHeld];
    public int Held { get; private set; }

    public void Hold(int burning, List<Vector3> feet)
    {
        int held = 0;
        if (burning > 0 && feet.Count > 0)
        {
            var cam = Camera.main;
            var eye = cam != null ? cam.transform.position : feet[0];
            for (; held < FrontLightsHeld; held++)
            {
                Vector3 best = Vector3.zero;
                float bestScore = float.MinValue;
                foreach (var p in feet)
                {
                    float score = held == 0 ? -(p - eye).sqrMagnitude : float.MaxValue;
                    for (int s = 0; s < held; s++) score = Mathf.Min(score, (p - spots[s]).sqrMagnitude);
                    if (score > bestScore) { bestScore = score; best = p; }
                }
                if (held > 0 && bestScore < 36f) break;
                spots[held] = best;
            }
            float each = Mathf.Min(FrontBrightEach + burning * 0.04f, FrontBrightMost) / Mathf.Sqrt(held);
            for (int s = 0; s < held; s++) FireLights.Hold(FrontSlots[s], spots[s] + Vector3.up * FrontLightUp, FrontReach, FrontGlow, each, FrontLightWide);
            Held = held;
            var mid = Vector3.zero;
            for (int s = 0; s < held; s++) mid += spots[s];
            farHeld = new Vector4(mid.x / held, mid.y / held + 1f, mid.z / held, Mathf.Min(1f + burning * 0.002f, 4f));
            FireLooks.Far = farHeld;
        }
        else if (farHeld.w > 0f)
        {
            if (FireLooks.Far == farHeld) FireLooks.Far = Vector4.zero;
            farHeld = Vector4.zero;
        }
        if (held == 0) Held = 0;
        for (int s = held; s < FrontLightsHeld; s++) FireLights.Drop(FrontSlots[s]);
    }
}

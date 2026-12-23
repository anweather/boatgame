using System.Linq;
using UnityEngine;

// The young long-neck's own gait (K44): its feet fall corner to corner, so the same steps are an amble when it dawdles and a trot when it runs to keep up.
public static class LongNeckGaits
{
    public static readonly Gait Calf = new() { stride = 2.35f, down = 0.54f, lift = 0.36f, phase = new[] { 0f, 0.5f, 0.46f, 0.96f }, hip = Gait.LongNeck.hip.Select(h => h * LongNeckBody.CalfSize).ToArray() };
}

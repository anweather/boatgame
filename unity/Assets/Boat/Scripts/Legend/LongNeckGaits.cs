using System.Linq;
using UnityEngine;

// The young long-neck's own two gaits (K44): it walks as its mother does with a shorter leg, and trots, its feet falling corner to corner, to keep up. Aside is how far from its mother's own line it goes, so its feet stay put on hers.
public static class LongNeckGaits
{
    public static readonly Gait Calf = Of(Gait.LongNeck.phase, 1.9f, 0.62f, 0.32f, 0f);

    public static Gait Walk(float aside) => Of(Gait.LongNeck.phase, 1.9f, 0.62f, 0.32f, aside);

    public static Gait Trot(float aside) => Of(new[] { 0f, 0.5f, 0.5f, 0f }, 2.9f, 0.42f, 0.42f, aside);

    static Gait Of(float[] phase, float stride, float down, float lift, float aside) =>
        new() { stride = stride, down = down, lift = lift, phase = phase, hip = Gait.LongNeck.hip.Select(h => new Vector2(h.x * LongNeckBody.CalfSize + aside, h.y * LongNeckBody.CalfSize)).ToArray() };
}

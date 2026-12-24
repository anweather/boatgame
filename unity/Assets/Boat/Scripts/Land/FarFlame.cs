using UnityEngine;

// A fire or a lamp that stands somewhere and is seen from far as a point (LidLampsFar.Others): where, how strong in candles, from which distance its own near drawing gives over to the point, and how far it is asked for at all. One under the water is seen as the seas over it that it lights, so it stands as high as their crests (LitWater).
public struct FarFlame
{
    public const float Farthest = 30000f, OilOnTheLip = 60f, LampAtTheGate = 4f, UnderTheSea = 1.5f;

    public static float LitWater(float seas) => seas * OverTheSeas.CrestShare + OverTheSeas.Soft;

    public Vector3 at;
    public float candles, from, to;
}

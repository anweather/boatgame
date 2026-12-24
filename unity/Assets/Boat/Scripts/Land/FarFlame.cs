using UnityEngine;

// A fire or a lamp that stands somewhere and is seen from far as a point (LidLampsFar.Others): where, how strong in candles, from which distance its own near drawing gives over to the point, and how far it is asked for at all.
public struct FarFlame
{
    public const float Farthest = 30000f;

    public Vector3 at;
    public float candles, from, to;
}

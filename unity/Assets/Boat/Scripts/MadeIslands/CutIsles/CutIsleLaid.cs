using UnityEngine;

// What the rock, its pieces and its far shape ask of the island cut in two (ILayeredIsle, brief 421): its red bands, thin turf on the wedged stone, and fine rock round the stone, up the ravine and at the landing.
public sealed partial class CutIsle : ILayeredIsle
{
    public const float NearWay = 45f, RoundTheStone = 34f, NearLanding = 130f;

    float ILayeredIsle.Half => half;
    float ILayeredIsle.Highest => peak;
    CliffLook ILayeredIsle.Look => CliffLook.Banded(tint);
    float ILayeredIsle.Tone(Vector3 p) => StoneLayers.Bands(LevelAt(p.x, p.y) + 1.2f * Lumps(p.x / 60f, 0f, p.z / 60f, 40), seed);
    float ILayeredIsle.Soil(Vector3 p) => (Wedged(p) > -1f ? 0.2f : 0.66f) + 0.34f * Lumps(p.x / 7f, 0f, p.z / 7f, 42);
    float ILayeredIsle.Shaded(Vector3 p) => 0f;
    bool ILayeredIsle.Walled(Vector2 p, float ground, float top) => System.Array.Exists(stacks, o => (o.at - p).magnitude < o.round * 1.5f + 6f) || Off(p) > -10f && ground < top - 3f;
    bool ILayeredIsle.Fine(Vector3 middle, float round) => (middle - stone).magnitude < RoundTheStone + round;
    bool ILayeredIsle.Finer(Vector2 middle, float round) => ravine.Near(middle).off <= NearWay + round || cleft.Near(middle).off <= NearWay + round || (middle - landing).magnitude <= NearLanding + round;
}

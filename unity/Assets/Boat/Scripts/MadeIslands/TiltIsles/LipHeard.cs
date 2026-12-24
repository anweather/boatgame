using UnityEngine;

// What one hears at an edge that ends in the air (brief 441), as plain sums: the wind in each ear by which way the head is turned, loudest in an ear the wind strikes from a little before it and least in the ear that lies behind the head; and the surf far below, of which nothing comes up to the meadow until the head is over the edge, and then all of it at once. Ears and wind in the world's metres, gains from nought to one.
public sealed class LipHeard
{
    public const float Faint = 1.5f, Full = 17f, FromBefore = 35f, Behind = 0.12f, OverFrom = 0.25f, OverWhole = 0.2f, HeardTo = 420f;

    readonly ILip edge;
    readonly LipWind wind;

    public LipHeard(ILip edge, LipWind wind) => (this.edge, this.wind) = (edge, wind);

    public (float left, float right) Wind(Vector3 head, float looks, Vector2 open)
    {
        var air = wind.At(head, open);
        float blows = new Vector2(air.x, air.z).magnitude, loud = Mathf.Clamp01((blows - Faint) / (Full - Faint)), from = blows < 0.01f ? 0f : IslandShape.Bearing(new Vector2(-air.x, -air.z));
        float Ear(float side) => loud * Mathf.Lerp(Behind, 1f, 0.5f + 0.5f * Mathf.Cos((from - looks - side * (90f - FromBefore)) * Mathf.Deg2Rad));
        return (Ear(-1f), Ear(1f));
    }

    public float Surf(Vector3 head)
    {
        var flat = new Vector2(head.x, head.z);
        float behind = edge.Behind(flat), over = 1f - TiltIsle.Smooth(-OverWhole, OverFrom, behind);
        return over * Mathf.Clamp01(1f - head.y / HeardTo);
    }
}

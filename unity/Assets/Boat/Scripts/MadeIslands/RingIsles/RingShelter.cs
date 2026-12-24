using UnityEngine;

// The dry floor by the landing of the ring with one gap (brief 440): a low cliff of lava that hangs over it, and at its back the smooth wall into which each crew that waited out a storm there has scratched its boat (WaitedWall). Across runs along the wall, in goes from the beach into the rock. Metres from the island's middle.
public sealed class RingShelter
{
    public const float Half = 21f, Thick = 27f, Tall = 14f, RoomHalf = 11f, RoomDeep = 8.5f, RoomFront = 5.2f, RoomBack = 3.1f, FromTheWater = 27f, PadRound = 25f;

    readonly RingIsle isle;
    public readonly float bearing, floor;
    public readonly Vector2 front, across, in_;

    public RingShelter(RingIsle isle, float bearing)
    {
        this.isle = isle;
        this.bearing = bearing;
        in_ = IslandShape.Compass(bearing);
        across = new Vector2(in_.y, -in_.x);
        front = in_ * (isle.EdgeAt(bearing) + FromTheWater);
        floor = 2.9f;
    }

    public (float u, float w) In(Vector2 p) => (Vector2.Dot(p - front, across), Vector2.Dot(p - front, in_));

    public Vector3 OnTheWall(float u, float up)
    {
        var p = front + across * u + in_ * RoomDeep;
        return new Vector3(p.x, floor + up, p.y);
    }

    public float Pad(Vector2 p, float ground)
    {
        var (u, w) = In(p);
        float off = Mathf.Max(Mathf.Abs(u) - RoomHalf - 1f, Mathf.Max(-w - 7f, w - RoomDeep - 1f));
        if (off > PadRound) return ground;
        float t = Mathf.Clamp01(off / PadRound);
        return Mathf.Lerp(floor, ground, t * t * (3f - 2f * t));
    }

    public float Rock(Vector3 p)
    {
        var (u, w) = In(new Vector2(p.x, p.z));
        float up = p.y - floor;
        if (Mathf.Abs(u) > Half + 20f || w < -20f || w > Thick + 20f || up > Tall + 20f) return -8f;
        float worn = 1.5f * isle.Lumps(p.x / 9f, p.y / 6f, p.z / 9f, 30) + 0.5f * isle.Lumps(p.x / 2.6f, p.y / 1.6f, p.z / 2.6f, 31);
        float side = Half - Mathf.Abs(u) - 0.35f * Mathf.Max(up, 0f), brow = w + 1.8f * Mathf.Clamp01(up / 9f) - 3.2f * Mathf.Clamp01((up - 9f) / 5f), top = Tall - 0.16f * Mathf.Abs(u + 5f) + 0.1f * w - up, block = Mathf.Min(Mathf.Min(side, brow), Mathf.Min(Thick - w, top)) + worn;
        float roof = Mathf.Lerp(RoomFront, RoomBack, Mathf.Clamp01(w / RoomDeep)), room = Mathf.Max(Mathf.Max(Mathf.Abs(u) - RoomHalf, up - roof + 0.35f * isle.Lumps(p.x / 3f, 0f, p.z / 3f, 32) * Mathf.Clamp01((RoomDeep - w) / 2f)), w - RoomDeep);
        return Mathf.Min(block, room);
    }
}

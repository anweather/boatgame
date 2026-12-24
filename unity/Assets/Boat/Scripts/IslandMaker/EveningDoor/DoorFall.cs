// The place of the Evening Door's fall (#1707): the stream's lip in the rock, the edge it has worn where the wall drops sheer, the pool under it, the hollow behind the water with its dry floor, and the way that goes in on the bay's side, behind the water and out by the stream. The rock is carved to these (core/Experiments/E1660Door/DoorFallCarved.cs) and the water is laid by them.
using UnityEngine;

public static class DoorFall
{
    public static readonly Vector3 Head = EveningDoorIsle.FallLip, Edge = new(134.5f, 71f, 217f);
    public const float PoolLevel = 7.1f, Floor = 8.5f, StreamWide = 3.4f, Lands = 9.5f, HollowHalf = 13f, HollowDeep = 7f, HollowHigh = 12f, PoolNear = 7.5f, PoolFar = 13.5f, WayHalf = 1.6f;

    public static readonly Vector2 Out = (new Vector2(Edge.x, Edge.z) - new Vector2(Head.x, Head.z)).normalized, Across = new(-Out.y, Out.x);

    public static readonly Vector2 LandsAt = new Vector2(Edge.x, Edge.z) + Out * Lands, PoolMiddle = EveningDoorIsle.Pool;

    public static readonly Vector2[] Way =
    {
        new(168f, 151f), new(156f, 157f), new(146f, 165f), new(137f, 170.5f), new(129f, 169.2f), new(121.5f, 168.3f), new(113f, 170.8f), new(106.8f, 177f), new(104.8f, 186f), new(107f, 195.5f), new(113f, 205f), new(121f, 214f), new(128f, 218.5f), new(135f, 219f), new(140.5f, 215.5f), new(143f, 209f), new(143.8f, 200f), new(144.5f, 190f),
    };

    public static Vector2 Along(Vector2 p)
    {
        var off = p - new Vector2(Edge.x, Edge.z);
        return new Vector2(Vector2.Dot(off, Across), Vector2.Dot(off, Out));
    }

    public static float ToPool(Vector2 p)
    {
        var way = PoolMiddle - LandsAt;
        float t = Mathf.Clamp01(Vector2.Dot(p - LandsAt, way) / way.sqrMagnitude);
        return (p - LandsAt - way * t).magnitude - Mathf.Lerp(PoolNear, PoolFar, t);
    }

    public static float ToWay(Vector2 p)
    {
        float off = float.MaxValue;
        for (int k = 1; k < Way.Length; k++) off = Mathf.Min(off, HomeWay.Segment(p, Way[k - 1], Way[k]));
        return off;
    }

    public static float ToOutlet(Vector2 p) => HomeWay.Segment(p, EveningDoorIsle.Stream[0], EveningDoorIsle.Stream[1]);

    public static bool Grows(Vector2 p) => (p - LandsAt).sqrMagnitude > 60f * 60f || ToPool(p) > 2.5f && ToWay(p) > 2.6f && (p - LandsAt).magnitude > 17f;

    public static float Hollow(Vector3 p)
    {
        var at = Along(new Vector2(p.x, p.z));
        float side = Mathf.Abs(at.x) / HollowHalf, into = -at.y;
        if (side >= 1f || into > HollowDeep || into < -8f) return -9f;
        float deep = HollowDeep * (1f - side * side), t = Mathf.Clamp01(into / HollowDeep);
        float roof = Floor + HollowHigh * (1f - side * side) * (1f - 0.55f * t);
        return Mathf.Min(0.7f * (roof - p.y), Mathf.Min(deep - into, Mathf.Min(HollowHalf - Mathf.Abs(at.x), Mathf.Min(p.y - Floor, into + 8f))));
    }
}

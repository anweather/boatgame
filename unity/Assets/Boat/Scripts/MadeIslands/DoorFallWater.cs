// The Evening Door's fall as water is laid by it (#1707): the place the rock is carved to (DoorFall) told as a stream's lip, way, width and pool (FallPlace), for FallingWater to follow.
public static class DoorFallWater
{
    public const float Flow = 1.9f, PoolReach = 30f, Back = 12f, Above = 4.6f;

    public static FallPlace Place() => new()
    {
        lip = DoorFall.Head + new UnityEngine.Vector3(-DoorFall.Out.x * Back, Above, -DoorFall.Out.y * Back), lands = DoorFall.LandsAt, way = DoorFall.Out, wide = DoorFall.StreamWide, flow = Flow, level = DoorFall.PoolLevel, pool = (DoorFall.LandsAt + DoorFall.PoolMiddle) * 0.5f, poolReach = PoolReach,
        toPool = DoorFall.ToPool, stream = EveningDoorIsle.Stream, streamWide = 2f * EveningDoorIsle.StreamHalf,
    };
}

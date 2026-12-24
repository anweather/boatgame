using UnityEngine;

// How the city under the sea lies in the world (brief 361): turned half about, so that its wall, which looks along its own z, looks to the south where the game's sun stands at noon; a place in its own metres and in the world's, a way, and a look's degrees.
public readonly struct DeepTurned
{
    public const float Half = 180f;

    public readonly Vector3 corner;

    public DeepTurned(Vector3 corner) => this.corner = corner;

    public Vector3 Own(Vector3 world) => Way(world - corner);

    public Vector3 World(Vector3 own) => corner + Way(own);

    public static Vector3 Way(Vector3 way) => new(-way.x, way.y, -way.z);

    public static float Look(float yaw) => yaw + Half;
}

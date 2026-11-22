using UnityEngine;

// Flying about, a debug way of getting places (B243): the move goes where you look, jump held rises, rest held sinks, the run goes faster; nothing is in the way, not the sea and not the land. Plain C#, built in the core.
public static class Flight
{
    public const float Speed = 12f, Fast = 60f;

    public static Vector3 Way(float yaw, float pitch, Vector2 move, bool rise, bool sink)
    {
        var look = Quaternion.Euler(pitch, yaw, 0f);
        var way = look * new Vector3(move.x, 0f, move.y) + Vector3.up * ((rise ? 1f : 0f) - (sink ? 1f : 0f));
        return Vector3.ClampMagnitude(way, 1f);
    }

    public static Vector3 Step(Vector3 at, float yaw, float pitch, Vector2 move, bool rise, bool sink, bool fast, float dt) =>
        at + Way(yaw, pitch, move, rise, sink) * ((fast ? Fast : Speed) * dt);
}

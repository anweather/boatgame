using UnityEngine;

// The one lamp whose light is in the sea (Shaders/SeaLamp.hlsl): the nearest raft's, held by RaftLamp each frame it burns within Seen metres of the eye on a dark night, and dropped when it is out or far. Sea.cs hands it to the shader and picks the variant that has it (SeaLooks.AllStarsLamp).
public static class SeaLamp
{
    public const float Seen = 60f;

    static readonly Vector4[] held = new Vector4[1];

    public static Vector4 Held => held[0];

    public static bool Lit => Held.w > 0f;

    public static void Hold(Vector3 at, float bright) => held[0] = new Vector4(at.x, at.y, at.z, bright);

    public static void Drop() => held[0] = Vector4.zero;
}

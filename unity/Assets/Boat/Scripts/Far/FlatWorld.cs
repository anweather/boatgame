using UnityEngine;

// A flat world (B175, IWorldShape): nothing drawn lower for being far, no horizon but the air's, the same wrap; the shaders are told no bend, and a shell for the clouds far wider than the earth's so the sky still has one.
public sealed class FlatWorld : IWorldShape
{
    public const float CloudShell = 64000000f;

    public float Radius => float.PositiveInfinity;

    public float Drop(float distance, float height) => 0f;

    public float Horizon(float height) => float.PositiveInfinity;

    public float HorizonDip(float height) => 0f;

    public float Wrap(float x) => World.Wrap(x);

    public Vector2 Offset(Vector2 from, Vector2 to) => World.Offset(from, to);

    public Vector4 ForShaders => new Vector4(0f, CloudShell, 1f, 0f);
}

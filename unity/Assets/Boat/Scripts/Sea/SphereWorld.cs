using UnityEngine;

// A world that is a ball (B175, IWorldShape): a point d away is drawn d^2 / 2R lower, the horizon from a height h is sqrt(2 R h) away, and the shaders are told 1 / R (the bend) and R (the clouds' shell).
public sealed class SphereWorld : IWorldShape
{
    readonly float radius;

    public SphereWorld(float radius) => this.radius = radius;

    public float Radius => radius;

    public float Drop(float distance, float height) => distance * distance / (2f * radius);

    public float Horizon(float height) => Mathf.Sqrt(2f * radius * Mathf.Max(0f, height));

    public float HorizonDip(float height) => Mathf.Sqrt(2f * Mathf.Max(height, WorldShapes.LowestEye) / radius);

    public float Wrap(float x) => World.Wrap(x);

    public Vector2 Offset(Vector2 from, Vector2 to) => World.Offset(from, to);

    public Vector4 ForShaders => new Vector4(1f / radius, radius, 1f, 0f);
}

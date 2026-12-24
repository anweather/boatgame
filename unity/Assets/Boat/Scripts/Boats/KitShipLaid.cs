using System.Collections.Generic;
using UnityEngine;
using static BuiltParts;

// What is laid of the ship's parts as ShipParts works them out: the parts themselves and the shapes a walker meets (floors, walls and rails, openings), each file of her parts adding its own.
public sealed class KitShipLaid
{
    const float Inset = 0.008f;

    public readonly List<Part> parts = new();
    public readonly List<ShipParts.Floor> floors = new();
    public readonly List<ShipParts.Wall> walls = new();
    public readonly List<ShipParts.Opening> openings = new();

    public void Add(Kind kind, KitLook look, Shape shape, Vector3 at, Vector3 size, Quaternion turn, string owner) =>
        parts.Add(new Part(kind, look, shape, at, size, turn, owner));

    public void Between(Kind kind, KitLook look, Shape shape, Vector3 a, Vector3 b, float wide, float high, string owner, Vector3 up, bool inset = false)
    {
        if (inset) { wide -= Inset; high -= Inset; }
        var along = b - a;
        if (along.sqrMagnitude < 1e-6f) return;
        var way = along.normalized;
        if (Mathf.Abs(Vector3.Dot(way, up.normalized)) > 0.99f) up = Mathf.Abs(way.z) < 0.9f ? Vector3.forward : Vector3.right;
        Add(kind, look, shape, (a + b) * 0.5f, new Vector3(wide, high, along.magnitude), Quaternion.LookRotation(way, up), owner);
    }

    public static IEnumerable<(float z0, float z1)> Steps(float from, float to, float step)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt((to - from) / step));
        for (int i = 0; i < n; i++) yield return (from + (to - from) * i / n, from + (to - from) * (i + 1) / n);
    }
}

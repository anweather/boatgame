using System.Collections.Generic;
using UnityEngine;

// The rows of a city of hulks bent as the swell's crests are (#1794): a place in the pack is told by how far it lies along its row (u, metres to the side, measured at the row's own reach) and by its z, and every ship points at the crests' common point, so each lies bows to the swell where she is. The flagship lies in the middle, where the bend is nothing.
public sealed class HulkFan
{
    public readonly float reach;
    readonly Vector2 mid = HulkLanding.FlagAt;

    public HulkFan(float reach) => this.reach = reach;

    float Round(float z) => reach + z - mid.y;

    public float Angle(float u, float z) => u / Round(z);

    public Vector2 At(float angle, float z) => new(mid.x + Round(z) * Mathf.Sin(angle), mid.y - reach + Round(z) * Mathf.Cos(angle));

    public (float angle, float z) Of(Vector2 at)
    {
        var from = at - new Vector2(mid.x, mid.y - reach);
        return (Mathf.Atan2(from.x, from.y), from.magnitude - reach + mid.y);
    }

    public Vector2 Aft(float angle) => new(Mathf.Sin(angle), Mathf.Cos(angle));

    public Vector2 Side(float angle) => new(Mathf.Cos(angle), -Mathf.Sin(angle));

    public Vector2[] Row(float u0, float u1, float z)
    {
        int parts = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(u1 - u0) / 11f));
        var line = new List<Vector2>();
        for (int k = 0; k <= parts; k++) line.Add(At(Angle(Mathf.Lerp(u0, u1, k / (float)parts), z), z));
        return line.ToArray();
    }

    public Vector2[] Across(float angle, float z0, float z1) => new[] { At(angle, z0), At(angle, z1) };
}

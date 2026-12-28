// The lamps and torches in hands in a dark place: each falls by the square of the distance and is gone at its reach, and one of them alone throws a shadow round about, the nearest to the eye, kept until another is clearly nearer so that the shadow does not leap from one friend to the next. The shader's sum is the same (Dark/Shaders/DarkPlaces.hlsl, HandLampOne).
using System.Collections.Generic;
using UnityEngine;

public sealed class HandLamps
{
    public const int Most = 8;
    public const float Wide = 0.12f, Nearer = 0.75f, ShadowWithin = 14f, Wrap = 0.12f;

    public struct Lamp
    {
        public int who;
        public Vector3 at;
        public float reach;
        public Vector3 colour;
    }

    public readonly Vector4[] at = new Vector4[Most], of = new Vector4[Most];

    public int Count { get; private set; }
    public int Shadowed { get; private set; } = -1;
    public Vector4 ShadowedAt { get; private set; }

    public static float Falls(float far2, float reach)
    {
        float share = far2 / (reach * reach), edge = Mathf.Clamp01(1f - share * share);
        return edge * edge / (far2 + Wide * Wide);
    }

    public void Take(List<Lamp> all, Vector3 eye)
    {
        all.Sort((p, q) => (p.at - eye).sqrMagnitude.CompareTo((q.at - eye).sqrMagnitude));
        Count = Mathf.Min(all.Count, Most);
        for (int i = 0; i < Most; i++)
        {
            at[i] = i < Count ? new Vector4(all[i].at.x, all[i].at.y, all[i].at.z, all[i].reach) : Vector4.zero;
            of[i] = i < Count ? new Vector4(all[i].colour.x, all[i].colour.y, all[i].colour.z, 0f) : Vector4.zero;
        }
        int kept = -1;
        float near = Count > 0 ? (all[0].at - eye).magnitude : float.MaxValue;
        for (int i = 0; i < Count; i++)
            if (all[i].who == Shadowed && near > (all[i].at - eye).magnitude * Nearer && (all[i].at - eye).magnitude < ShadowWithin) kept = i;
        if (kept < 0 && near < ShadowWithin) kept = 0;
        Shadowed = kept < 0 ? -1 : all[kept].who;
        ShadowedAt = kept < 0 ? Vector4.zero : at[kept];
        if (kept >= 0) of[kept].w = 1f;
    }
}

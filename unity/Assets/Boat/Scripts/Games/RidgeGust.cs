// A gust that can be seen coming: a front that walks over the drop at a steady pace, so that nets, kites and cloud each fill as it reaches them and whoever watches them knows it seconds before it is felt. It is begun by what somebody does, never by chance. Metres are counted along the wind, nought where the rope is.
using UnityEngine;

public sealed class RidgeGust
{
    public const float From = -66f, Speed = 9.5f, Long = 40f, Rises = 7f, Seen = 13f;

    public float front = float.MaxValue;
    public int many;

    public bool Blows => front < Long + Rises;

    public void Begin()
    {
        if (Blows) return;
        front = From;
        many++;
    }

    public void Step(float dt)
    {
        if (Blows) front += Speed * dt;
    }

    public float At(float along)
    {
        if (!Blows) return 0f;
        float past = front - along;
        return Mathf.Clamp01(past / Rises) * Mathf.Clamp01((Long - past) / (Long * 0.45f));
    }

    public float Here => At(0f);

    public bool Coming => Blows && front > -Seen && front < Long * 0.7f;
}
